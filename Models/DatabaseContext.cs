
using Microsoft.EntityFrameworkCore;
using MVC_lab.Models;
using MVC_lab.Models.Entities;
namespace MVC_lab.Models

{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
        {
        }
        public DbSet<Product> Products { get; set; }

    }
}
