using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// MVC + controllers
builder.Services.AddControllersWithViews();

// Dependency Injection replacement for Unity
// Register application services
builder.Services.AddScoped<MVC5_Testing_1.ModelAccess.IDepartmentAccess, MVC5_Testing_1.ModelAccess.DepartmentAccess>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Endpoint routing equivalent of RouteConfig.Default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();