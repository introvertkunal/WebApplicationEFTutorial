using Microsoft.EntityFrameworkCore;
using WebApplicationEFTutorial.Models;

namespace WebApplicationEFTutorial.Context
{
    public class CompanyContext : DbContext 
    {

        public CompanyContext(DbContextOptions<CompanyContext> options) : base(options)
        {

        }

        public DbSet<Employee> Employees { get; set; }
    }
}
