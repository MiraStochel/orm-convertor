namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; } = null!;
    public virtual int OrderCount { get; set; }
    public virtual ShopProfile? Profile { get; set; }
    public virtual ShopCard? Card { get; set; }
    public virtual IList<ShopOrder> OpenOrders { get; set; } = new List<ShopOrder>();
}

public class ShopProfile
{
    public virtual int ProfileId { get; set; }
    public virtual string? Nickname { get; set; }
    public virtual ShopCustomer Customer { get; set; } = null!;
}

public class ShopCard
{
    public virtual int CardId { get; set; }
    public virtual string CardNumber { get; set; } = null!;
    public virtual ShopCustomer Owner { get; set; } = null!;
}

public class ShopOrder
{
    public virtual int OrderId { get; set; }
    public virtual ShopCustomer Customer { get; set; } = null!;
    public virtual decimal Amount { get; set; }
    public virtual bool IsCancelled { get; set; }
}
