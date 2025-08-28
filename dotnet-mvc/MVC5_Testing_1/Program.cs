using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using MVC5_Testing_1.ModelAccess;
using MVC5_Testing_1.Models;
using System;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add EntityFramework services with better error handling for tests
builder.Services.AddScoped<CompanyEntities>(provider => 
{
    try
    {
        // In test environment, this might not work as expected
        return new CompanyEntities("name=CompanyEntities");
    }
    catch (Exception)
    {
        // Fallback for test scenarios - create with minimal config
        // This helps when running tests in VS Test Explorer
        return new CompanyEntities("Data Source=.;Initial Catalog=Company;Integrated Security=True");
    }
});

// Register components (replacing UnityConfig)
builder.Services.AddScoped<IDepartmentAccess, DepartmentAccess>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Convert route from RouteConfig
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();