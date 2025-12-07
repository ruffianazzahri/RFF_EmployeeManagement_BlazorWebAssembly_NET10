using Microsoft.EntityFrameworkCore;
using RFF_EmployeeManagement.Shared.Models;
using System;


namespace RFF_EmployeeManagement.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : base(options) { }

        public DbSet<Employee> Employees => Set<Employee>();
    }
}
