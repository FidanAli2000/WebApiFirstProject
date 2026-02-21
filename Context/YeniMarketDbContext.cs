using Microsoft.EntityFrameworkCore;
using WepApiFirstProject.Entities;

namespace WepApiFirstProject.Context
{
    public class YeniMarketDbContext: DbContext
    {
        public YeniMarketDbContext(DbContextOptions<YeniMarketDbContext> options) : base(options)
        {
        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

    }
}
