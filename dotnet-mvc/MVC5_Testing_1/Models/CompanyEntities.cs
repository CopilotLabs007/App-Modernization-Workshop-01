using System;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;

namespace MVC5_Testing_1.Models
{
    public partial class CompanyEntities : DbContext
    {
        public CompanyEntities(string connectionString)
            : base(connectionString)
        {
        }
    
    
        public virtual DbSet<Department> Departments { get; set; }
        public virtual DbSet<Employee> Employees { get; set; }
        public virtual DbSet<EmployeeInfo> EmployeeInfoes { get; set; }
    }
}