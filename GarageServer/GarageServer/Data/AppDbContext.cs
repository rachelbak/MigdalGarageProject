using GarageServer.Models;
using Microsoft.EntityFrameworkCore;

namespace GarageServer.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Garage> Garages { get; set; }
    }
}