namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; } = null!;
    public virtual ShopProfile? Profile { get; set; }
}

public class ShopProfile
{
    public virtual int CustomerId { get; set; }
    public virtual string? Nickname { get; set; }
    public virtual ShopCustomer Customer { get; set; } = null!;
}

public class ShopProduct
{
    public virtual int ProductId { get; set; }
    public virtual string Name { get; set; } = null!;
    public virtual byte[]? Version { get; set; }
}

public class ShopUser
{
    public virtual int UserId { get; set; }
    public virtual string Key { get; set; } = null!;
    public virtual string Login { get; set; } = null!;
}

public class ShopItem
{
    public virtual int ItemId { get; set; }
    public virtual string Code { get; set; } = null!;
}
