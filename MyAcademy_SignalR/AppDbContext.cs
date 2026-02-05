using Microsoft.EntityFrameworkCore;
using MyAcademy_SignalR.Models;

namespace MyAcademy_SignalR
{
    public class AppDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public AppDbContext(DbContextOptions options) : base(options)
        {
            
        }
    }
}
