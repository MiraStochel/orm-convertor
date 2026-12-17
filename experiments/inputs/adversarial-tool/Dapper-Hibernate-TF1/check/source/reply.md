FILE: Shop.cs | CSharpEntity
```csharp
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
```

FILE: ShopQueries.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class ShopQueries
{
    public static IEnumerable<ShopCoupon> FindCoupon(IDbConnection connection, string code) =>
        connection.Query<ShopCoupon>(@"SELECT c.Code, c.Discount
FROM {{schema}}.ShopCoupons AS c
WHERE c.Code = @code", new { code });
}
```
