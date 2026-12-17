namespace Shop;

public class ShopPriceHistory
{
    public int ProductId { get; set; }
    public DateTime? ValidFrom { get; set; }
    public decimal Price { get; set; }
}

public class ShopCoupon
{
    public string Code { get; set; } = "";
    public decimal Discount { get; set; }
}
