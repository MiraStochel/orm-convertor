FILE: Shop.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("Group", Schema = "{{schema}}")]
public class Group
{
    public int GroupId { get; set; }

    [MaxLength(50)]
    public string Name { get; set; } = null!;
}

[Table("User", Schema = "{{schema}}")]
public class User
{
    public int UserId { get; set; }

    [MaxLength(50)]
    public string Login { get; set; } = null!;

    public int GroupId { get; set; }

    public Group Group { get; set; } = null!;
}

[Table("Order", Schema = "{{schema}}")]
public class Order
{
    public int OrderId { get; set; }

    public int UserId { get; set; }

    public User User { get; set; } = null!;

    [Column("Unit Price")]
    [Precision(10, 2)]
    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }
}

[Table("Setting", Schema = "{{schema}}")]
public class Setting
{
    [Key]
    [MaxLength(50)]
    public string Key { get; set; } = null!;

    [MaxLength(200)]
    public string? Value { get; set; }
}

[Table("Products", Schema = "{{schema}}")]
public class Product
{
    public int ProductId { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [Timestamp]
    public byte[] Version { get; set; } = null!;
}
```

FILE: ShopQueries.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class ShopQueries
{
    public static object FindOrdersOfGroup(DbContext ctx, string groupName) =>
        ctx.Set<Order>()
            .Where(o => o.User.Group.Name == groupName)
            .Select(o => new { o.OrderId, o.User.Login })
            .ToList();

    public static object FindSettingValue(DbContext ctx, string key) =>
        ctx.Set<Setting>()
            .Where(s => s.Key == key)
            .Select(s => new { s.Key, s.Value })
            .ToList();

    public static object FindLineAmounts(DbContext ctx) =>
        ctx.Set<Order>()
            .Select(o => new { o.OrderId, Amount = o.UnitPrice * o.Quantity })
            .ToList();

    public static object FindProductVersions(DbContext ctx) =>
        ctx.Set<Product>()
            .Select(p => new { p.ProductId, p.Version })
            .ToList();
}
```
