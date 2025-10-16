using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObjects
{
    public class HrmDbContext : DbContext
    {

        public HrmDbContext() { }
        public HrmDbContext(DbContextOptions<HrmDbContext> options) : base(options) { }

        public DbSet<Company> Companies { get; set; }
        public DbSet<Employee> Employees { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(GetConnectionString());
            }
        }

        private string GetConnectionString()
        {
            IConfiguration config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json").Build();
            return config["ConnectionStrings:DefaultConnectionString"];
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed Companies (≥ 5)
            modelBuilder.Entity<Company>().HasData(
                new Company { Id = 1, Name = "Alpha Corp", Address = "Hanoi", IsDeleted = false },
                new Company { Id = 2, Name = "Beta Ltd", Address = "Ho Chi Minh", IsDeleted = false },
                new Company { Id = 3, Name = "Gamma Co", Address = "Da Nang", IsDeleted = false },
                new Company { Id = 4, Name = "Delta Inc", Address = "Hai Phong", IsDeleted = false },
                new Company { Id = 5, Name = "Epsilon LLC", Address = "Can Tho", IsDeleted = false }
            );

            // Seed Employees (≥ 30)
            var employees = new List<Employee>();
            int empId = 1;
            for (int companyId = 1; companyId <= 5; companyId++)
            {
                for (int i = 1; i <= 6; i++)
                {
                    employees.Add(new Employee
                    {
                        Id = empId++,
                        FullName = $"Employee {companyId}-{i}",
                        Email = $"employee{companyId}{i}@company{companyId}.com",
                        Salary = 1000 + (i * 500),
                        CompanyId = companyId,
                        IsDeleted = false
                    });
                }
            }
            modelBuilder.Entity<Employee>().HasData(employees);
        }
    }
}
