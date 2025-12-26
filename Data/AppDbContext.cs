using Microsoft.EntityFrameworkCore;
using MySqlDemo.Models;

namespace MySqlDemo.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<Product> Products => Set<Product>();
}
