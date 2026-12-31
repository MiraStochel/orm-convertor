FILE: ShopClient.cs | CSharpEntity
```cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Client", Schema = "{{schema}}")]
public class ShopClient
{
    [Key]
    [Column("ClientId")]
    public int ClientId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name")]
    public string Name { get; set; } = null!;
}
```

FILE: ShopCarrier.cs | CSharpEntity
```cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCarriers", Schema = "{{schema}}")]
public class ShopCarrier
{
    [Key]
    [Column("CarrierId")]
    public int CarrierId { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("Name")]
    public string Name { get; set; } = null!;
}
```

FILE: PurchaseState.cs | CSharpEntity
```cs
namespace Shop;

public enum PurchaseState
{
    OPEN,
    SHIPPED,
    CLOSED
}
```

FILE: ShopPurchase.cs | CSharpEntity
```cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopPurchases", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(PurchaseId))]
public class ShopPurchase
{
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("PurchaseId")]
    public int PurchaseId { get; set; }

    [Required]
    [Column("State", TypeName = "varchar(16)")]
    public string State { get; set; } = null!;

    [Column("Total", TypeName = "decimal(10,2)")]
    public decimal Total { get; set; }
}
```

FILE: ShopShipment.cs | CSharpEntity
```cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopShipments", Schema = "{{schema}}")]
public class ShopShipment
{
    [Key]
    [Column("ShipmentId")]
    public int ShipmentId { get; set; }

    [ForeignKey(nameof(CarrierId))]
    public ShopCarrier Carrier { get; set; } = null!;

    [Column("Carrier_CarrierId")]
    public int CarrierId { get; set; }

    public ShopPurchase Purchase { get; set; } = null!;

    [Column("CompanyRef")]
    public int CompanyId { get; set; }

    [Column("PurchaseRef")]
    public int PurchaseId { get; set; }
}
```

FILE: FindShipmentCarriers.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindShipmentCarriers
{
    public static IQueryable FindShipmentCarriers(DbContext ctx)
    {
        return ctx.Set<ShopShipment>()
            .Select(s => new
            {
                ShipmentId = s.ShipmentId,
                CarrierName = s.Carrier.Name
            });
    }
}
```

FILE: FindPurchasesInState.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPurchasesInState
{
    public static IQueryable FindPurchasesInState(DbContext ctx, PurchaseState state)
    {
        var stateName = state.ToString();
        return ctx.Set<ShopPurchase>()
            .Where(p => p.State == stateName)
            .Select(p => new
            {
                CompanyId = p.CompanyId,
                PurchaseId = p.PurchaseId,
                Total = p.Total
            });
    }
}
```

FILE: FindClients.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindClients
{
    public static IQueryable FindClients(DbContext ctx)
    {
        return ctx.Set<ShopClient>()
            .Select(c => new
            {
                ClientId = c.ClientId,
                Name = c.Name
            });
    }
}
```

FILE: FindShipmentPurchases.cs | CSharpQuery
```cs
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindShipmentPurchases
{
    public static IQueryable FindShipmentPurchases(DbContext ctx)
    {
        return from s in ctx.Set<ShopShipment>()
               join p in ctx.Set<ShopPurchase>()
                   on new { s.CompanyId, s.PurchaseId } equals new { p.CompanyId, p.PurchaseId }
               select new
               {
                   ShipmentId = s.ShipmentId,
                   CompanyId = p.CompanyId,
                   PurchaseId = p.PurchaseId,
                   Total = p.Total
               };
    }
}
```

REPORT:

```json
{
  "model": "Qwen (version not disclosed in this session)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "EF Core has no data-annotation value converter and, by convention, maps an enum property to its numeric store type. Because ShopPurchases.State is VARCHAR and FindPurchasesInState filters it by a PurchaseState constant, ShopPurchase.State is mapped as a string (the enum name) to the existing State column, and FindPurchasesInState evaluates PurchaseState.ToString() into a local before building the query so the parameter is a string. No query projects State, so the column mapping and every returned row are unchanged.",
    "ShopPurchase's JPA @IdClass (the nested Key class) is replaced by EF Core's composite [PrimaryKey(nameof(CompanyId), nameof(PurchaseId))]; the Key class is not emitted as a type.",
    "EF Core attributes cannot assign a column to a shadow foreign key, so ShopShipment carries public scalar FK properties for the columns that already exist: CarrierId -> Carrier_CarrierId, CompanyId -> CompanyRef, PurchaseId -> PurchaseRef. The single Carrier relationship is bound explicitly with [ForeignKey(nameof(CarrierId))]. The composite Purchase relationship is not bound with [ForeignKey] (that attribute takes a single property); it is left to EF Core's convention that dependent properties named after the principal key (CompanyId, PurchaseId) form the foreign key.",
    "FindShipmentPurchases is written as an explicit join over the definitely-mapped scalar columns (ShopShipment.CompanyId/CompanyRef and ShopShipment.PurchaseId/PurchaseRef against ShopPurchases.CompanyId/PurchaseId) rather than through the Purchase navigation, so its rows do not depend on the composite-navigation convention; FindShipmentCarriers uses the certain Carrier navigation.",
    "All four JPQL queries return projections, so the methods return the non-generic IQueryable with anonymous elements, as the requested form permits; member names match the JPQL select aliases.",
    "PurchaseState is a public enum in a CSharpEntity file. It is not a class, so the caller's rule of registering every public class as an entity type does not apply to it; it is only used as the parameter type of FindPurchasesInState.",
    "Scalar mappings: ClientId/CarrierId/ShipmentId/CompanyId/PurchaseId/CompanyRef/PurchaseRef/Carrier_CarrierId are int (SQL Server int); Name columns are nvarchar via [MaxLength] (100 and 50); State is varchar(16); Total is decimal with store type decimal(10,2) to match DECIMAL(10,2).",
    "The JPQL entity name \"Client\" is represented by the class ShopClient mapped to table [{{schema}}].[Client]; the EF entity set is ShopClient.",
    "Only the content of this message was used; no web, repository, file, tool, memory or other external context was consulted, and no code was run."
  ]
}
```