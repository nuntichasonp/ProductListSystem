using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using products_list_api.Model;

namespace products_list_api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products => Set<Product>();
    }
}
