FILE: Shop.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public enum PurchaseState
{
    OPEN,
    SHIPPED,
    CLOSED
}

[Table("Client", Schema = "{{schema}}")]
public class ShopClient
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ClientId { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = null!;
}

[Table("ShopCarriers", Schema = "{{schema}}")]
public class ShopCarrier
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CarrierId { get; set; }

    [MaxLength(50)]
    public string Name { get; set; } = null!;
}

[Table("ShopPurchases", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(PurchaseId))]
public class ShopPurchase
{
    public int CompanyId { get; set; }

    public int PurchaseId { get; set; }

    [Column(TypeName = "varchar(16)")]
    public PurchaseState State { get; set; }

    [Precision(10, 2)]
    public decimal Total { get; set; }
}

[Table("ShopShipments", Schema = "{{schema}}")]
public class ShopShipment
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ShipmentId { get; set; }

    [Column("Carrier_CarrierId")]
    public int CarrierId { get; set; }

    [ForeignKey(nameof(CarrierId))]
    public ShopCarrier Carrier { get; set; } = null!;

    public int PurchaseRef { get; set; }

    public int CompanyRef { get; set; }

    [ForeignKey("CompanyRef,PurchaseRef")]
    public ShopPurchase Purchase { get; set; } = null!;
}
```

FILE: ShopQueries.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class ShopQueries
{
    public static IQueryable FindShipmentCarriers(DbContext ctx) =>
        ctx.Set<ShopShipment>().Select(s => new { s.ShipmentId, CarrierName = s.Carrier.Name });

    public static IQueryable FindPurchasesInState(DbContext ctx, PurchaseState state) =>
        ctx.Set<ShopPurchase>().Where(p => p.State == state).Select(p => new { p.CompanyId, p.PurchaseId, p.Total });

    public static IQueryable FindClients(DbContext ctx) =>
        ctx.Set<ShopClient>().Select(c => new { c.ClientId, c.Name });

    public static IQueryable FindShipmentPurchases(DbContext ctx) =>
        ctx.Set<ShopShipment>().Select(s => new { s.ShipmentId, s.Purchase.CompanyId, s.Purchase.PurchaseId, s.Purchase.Total });
}
```
