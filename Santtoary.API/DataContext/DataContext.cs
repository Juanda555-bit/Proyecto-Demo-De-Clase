using Microsoft.EntityFrameworkCore;
using Santtooary.Shared.Entidades;

namespace Santtooary.API.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Artist> Artists { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Design> Designs { get; set; }
        public DbSet<InventoryItem> InventoryItems { get; set; }
        public DbSet<User> Users { get; set; }
    }
}