FILE: ShopClient.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Client", Schema = "{{schema}}")]
public class ShopClient
{
    [Key]
    public int ClientId { get; set; }

    [Required]
    [Column("Name")]
    [StringLength(100)]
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
    public int CarrierId { get; set; }

    [Required]
    [Column("Name")]
    [StringLength(50)]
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

namespace Shop;

[Table("ShopPurchases", Schema = "{{schema}}")]
public class ShopPurchase
{
    [Key]
    public int CompanyId { get; set; }

    [Key]
    public int PurchaseId { get; set; }

    [Required]
    [Column("State")]
    [StringLength(16)]
    public string State { get; set; } = null!;

    [Column("Total", TypeName = "decimal(10,2)")]
    public decimal Total { get; set; }
}
```

FILE: ShopShipment.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopShipment", Schema = "{{schema}}")]
public class ShopShipment
{
    [Key]
    public int ShipmentId { get; set; }

    [Column("Carrier_CarrierId")]
    public int CarrierId { get; set; }

    [ForeignKey(nameof(CarrierId))]
    public ShopCarrier Carrier { get; set; } = null!;

    [Column("CompanyRef")]
    public int CompanyRef { get; set; }

    [Column("PurchaseRef")]
    public int PurchaseRef { get; set; }

    [ForeignKey(nameof(CompanyRef), nameof(PurchaseRef))]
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

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPurchasesInStateQuery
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

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindClientsQuery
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

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindShipmentPurchasesQuery
{
    public static IQueryable FindShipmentPurchases(DbContext ctx)
    {
        return ctx.Set<ShopShipment>()
            .Select(s => new
            {
                ShipmentId = s.ShipmentId,
                CompanyId = s.Purchase.CompanyId,
                PurchaseId = s.Purchase.PurchaseId,
                Total = s.Purchase.Total
            });
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic) - the assistant answering this request",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The placeholder {{schema}} is written literally inside the [Table] attributes and is replaced by the caller before compilation.",
    "EF Core maps an enumeration property to its underlying numeric store type and no value converter can be attached through attributes alone (the caller adds none). ShopPurchase.State is therefore mapped as a string property (same name, same column, [Required] + [StringLength(16)]), which reads and writes the same VARCHAR(16) rows. FindPurchasesInState still takes PurchaseState state and converts it with ToString() into a captured local so EF Core turns it into a query parameter; no projection exposes State, so no output is affected.",
    "The nested ShopPurchase.Key class is not translated: EF Core expresses a composite key with [Key] on each key property, and a public nested class could otherwise be picked up by the caller's entity registration. The equals/hashCode of that class have no EF Core counterpart.",
    "The composite key is declared with [Key] on both CompanyId and PurchaseId rather than with [PrimaryKey] of Microsoft.EntityFrameworkCore, because the exact shape of [PrimaryKey] was not specified and repeated [Key] is EF Core's standard attribute way to declare a composite key.",
    "ShopShipment carries three extra scalar properties for the foreign-key columns (CarrierId mapped to Carrier_CarrierId, CompanyRef, PurchaseRef): EF Core needs CLR properties for relationship columns and attributes cannot declare shadow properties. The navigations Carrier and Purchase are bound to them with [ForeignKey] (the composite one lists the properties in the order of the principal key CompanyId, PurchaseId, matching the database constraint).",
    "Both relationships are required (non-nullable int foreign-key properties and non-nullable navigations), so EF Core emits INNER JOINs for s.Carrier and s.Purchase, which matches the JPQL 'join' (inner join).",
    "Every query returns a projection with an anonymous type whose members carry the JPQL select aliases, and the methods return the non-generic IQueryable, since an anonymous projection type cannot be named.",
    "A member cannot carry the same name as its enclosing type (CS0542), so each query method named after its file sits in a public static class named '<File>Query'.",
    "PurchaseState.java is translated to PurchaseState.cs; an enum is not a class, so the caller's registration of public classes leaves it out. It is only used as the parameter type of FindPurchasesInState.",
    "Total is mapped with [Column(TypeName = \"decimal(10,2)\")] to mirror the declared precision and scale; only reads happen, so this affects nothing but the parameter metadata.",
    "No SQL text files were needed: all four queries are expressed in LINQ, so no SqlQuery file is provided.",
    "No tool, link, repository, file or external context was used; everything comes from this message and prior knowledge."
  ]
}
```