using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public enum OrderState
{
    Open = 1,
    Shipped = 2,
    Closed = 3
}

public class Customer
{
    public int CustomerId { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = null!;

    public CustomerProfile? Profile { get; set; }
}

public class CustomerProfile
{
    [Key]
    [ForeignKey(nameof(Customer))]
    public int CustomerId { get; set; }

    [MaxLength(50)]
    public string Nickname { get; set; } = null!;

    public Customer Customer { get; set; } = null!;
}

public class Order
{
    public int OrderId { get; set; }

    public Customer? Buyer { get; set; }

    public OrderState State { get; set; }

    [Precision(10, 2)]
    public decimal Total { get; set; }
}
