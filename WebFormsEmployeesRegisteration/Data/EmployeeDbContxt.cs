using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using WebFormsEmployeesRegisteration.Models;

namespace WebFormsEmployeesRegisteration.Data
{
    public class EmployeeDbContext : DbContext
    {
        // Name must match connectionStrings key in Web.config
        public EmployeeDbContext() : base("EmployeeDbContext")
        {
            // Use migrations or initializer as you like.
            // Database.SetInitializer(new CreateDatabaseIfNotExists<EmployeeDbContext>());
        }

        public DbSet<Employee> Employees { get; set; }

        // Optional: override OnModelCreating for fluent API
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Example: modelBuilder.Entity<Employee>().Property(e => e.FirstName).IsRequired().HasMaxLength(100);
        }
    }
}