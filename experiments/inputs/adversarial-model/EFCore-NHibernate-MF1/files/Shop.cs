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
