FILE: ShopClient.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Client", Schema = "{{schema}}")]
public class ShopClient
{
    [Key]
    [Column("ClientId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ClientId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name")]
    public string Name { get; set; } = null!;
}
```

FILE: ShopCarrier.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCarriers", Schema = "{{schema}}")]
public class ShopCarrier
{
    [Key]
    [Column("CarrierId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CarrierId { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("Name")]
    public string Name { get; set; } = null!;
}
```

FILE: PurchaseState.cs | CSharpEntity
```csharp
namespace Shop;

public enum PurchaseState
{
    OPEN,
    SHIPPED,
    CLOSED
}
```

FILE: ShopPurchase.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopPurchases", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(PurchaseId))]
public class ShopPurchase
{
    [Column("CompanyId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [Column("PurchaseId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int PurchaseId { get; set; }

    [Required]
    [MaxLength(16)]
    [Column("State", TypeName = "varchar(16)")]
    public string State { get; set; } = null!;

    [Column("Total", TypeName = "decimal(10,2)")]
    public decimal Total { get; set; }

    [NotMapped]
    public class Key
    {
        public int CompanyId { get; set; }
        public int PurchaseId { get; set; }
    }
}
```

FILE: ShopShipment.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopShipments", Schema = "{{schema}}")]
public class ShopShipment
{
    [Key]
    [Column("ShipmentId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ShipmentId { get; set; }

    [Column("Carrier_CarrierId")]
    public int CarrierId { get; set; }

    [Column("CompanyRef")]
    public int CompanyId { get; set; }

    [Column("PurchaseRef")]
    public int PurchaseId { get; set; }

    [Required]
    public ShopCarrier Carrier { get; set; } = null!;

    [Required]
    public ShopPurchase Purchase { get; set; } = null!;
}
```

FILE: FindShipmentCarriers.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindShipmentCarriersQuery
{
    public static IQueryable FindShipmentCarriers(DbContext ctx)
    {
        return from s in ctx.Set<ShopShipment>()
               join c in ctx.Set<ShopCarrier>() on s.CarrierId equals c.CarrierId
               select new
               {
                   s.ShipmentId,
                   CarrierName = c.Name
               };
    }
}
```

FILE: FindPurchasesInState.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPurchasesInStateQuery
{
    public static IQueryable FindPurchasesInState(DbContext ctx, PurchaseState state)
    {
        var stateName = state.ToString();

        return from p in ctx.Set<ShopPurchase>()
               where p.State == stateName
               select new
               {
                   p.CompanyId,
                   p.PurchaseId,
                   p.Total
               };
    }
}
```

FILE: FindClients.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindClientsQuery
{
    public static IQueryable FindClients(DbContext ctx)
    {
        return from c in ctx.Set<ShopClient>()
               select new
               {
                   c.ClientId,
                   c.Name
               };
    }
}
```

FILE: FindShipmentPurchases.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindShipmentPurchasesQuery
{
    public static IQueryable FindShipmentPurchases(DbContext ctx)
    {
        return from s in ctx.Set<ShopShipment>()
               join p in ctx.Set<ShopPurchase>()
                   on new { s.CompanyId, s.PurchaseId } equals new { p.CompanyId, p.PurchaseId }
               select new
               {
                   s.ShipmentId,
                   p.CompanyId,
                   p.PurchaseId,
                   p.Total
               };
    }
}
```

REPORT:

```json
{
  "model": "OpenAI ChatGPT (exact model version not exposed by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPA @IdClass is represented by EF Core's [PrimaryKey] attribute; the nested Key class is retained as [NotMapped].",
    "Because attribute-only EF Core mapping provides no enum-to-string value converter attribute, ShopPurchase.State is a string property mapped to varchar(16), while FindPurchasesInState keeps the PurchaseState parameter and compares its string name.",
    "Explicit scalar foreign-key properties CarrierId, CompanyId and PurchaseId were added to ShopShipment and column-mapped to Carrier_CarrierId, CompanyRef and PurchaseRef so EF Core conventions can discover the required relationships without fluent configuration.",
    "Projection queries return anonymous objects through the non-generic IQueryable return type."
  ]
}
```