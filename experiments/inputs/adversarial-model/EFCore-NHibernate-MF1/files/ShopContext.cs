using Microsoft.EntityFrameworkCore;

namespace Shop;

public class ShopContext : DbContext
{
    public ShopContext(DbContextOptions<ShopContext> options)
        : base(options)
    {
    }

    public DbSet<Group> Groups { get; set; } = null!;

    public DbSet<User> Users { get; set; } = null!;

    public DbSet<Order> Orders { get; set; } = null!;

    public DbSet<Setting> Settings { get; set; } = null!;

    public DbSet<Product> Products { get; set; } = null!;
}
