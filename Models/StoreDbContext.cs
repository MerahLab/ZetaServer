using Microsoft.EntityFrameworkCore;

namespace ZetaServer.Models
{
    public class StoreDbContext : DbContext
    {
        public StoreDbContext(DbContextOptions<StoreDbContext> options)
        : base(options) { }
        public DbSet<Product> Products => Set<Product>();

    }
}
