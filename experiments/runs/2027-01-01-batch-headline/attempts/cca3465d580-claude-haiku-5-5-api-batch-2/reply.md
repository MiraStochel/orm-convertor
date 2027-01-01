FILE: ShopClient.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Client", Schema = "{{schema}}")]
public class ShopClient
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ClientId")]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CarrierId")]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("PurchaseId")]
    public int PurchaseId { get; set; }

    [Required]
    [MaxLength(16)]
    [Column("State")]
    public string State { get; set; } = null!;

    [Column("Total", TypeName = "decimal(10,2)")]
    public decimal Total { get; set; }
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ShipmentId")]
    public int ShipmentId { get; set; }

    [Column("Carrier_CarrierId")]
    public int CarrierCarrierId { get; set; }

    [ForeignKey("CarrierCarrierId")]
    public ShopCarrier Carrier { get; set; } = null!;

    [Column("CompanyRef")]
    public int CompanyRef { get; set; }

    [Column("PurchaseRef")]
    public int PurchaseRef { get; set; }

    [ForeignKey("CompanyRef,PurchaseRef")]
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
        string name = state.ToString();
        return ctx.Set<ShopPurchase>()
            .Where(p => p.State == name)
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
  "model": "Claude (Anthropic), large language model; exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "PurchaseState is stored as text in the column State (Enumerated STRING). Entity Framework Core cannot map an enum to nvarchar without a value converter, and converters are not allowed, so ShopPurchase.State is a string holding the constant name (OPEN, SHIPPED, CLOSED). FindPurchasesInState takes the enum and compares state.ToString() with it; the enum itself is in PurchaseState.cs, whose role is given as CSharpEntity.",
    "The entity name 'Client' with no table name in @Table maps to the table named Client in {{schema}}, as Hibernate derives the table name from the entity name.",
    "The @Table of ShopClient has only a schema, so the table name is the entity name Client; the C# class keeps the name ShopClient.",
    "Hibernate's default join column names are used: Carrier_CarrierId for the carrier (attribute name plus referenced column name), and the explicit names PurchaseRef and CompanyRef for the purchase.",
    "Foreign key properties CarrierCarrierId, CompanyRef and PurchaseRef are added to ShopShipment because Entity Framework Core needs the scalar columns; the navigations Carrier and Purchase are kept and marked with ForeignKey.",
    "The composite foreign key lists CompanyRef before PurchaseRef, which matches the order of the composite primary key [PrimaryKey(nameof(CompanyId), nameof(PurchaseId))] of ShopPurchase.",
    "The nested class ShopPurchase.Key is not translated: its role (the composite identifier) is replaced by the [PrimaryKey] attribute, and a public nested class would otherwise be registered as an entity type.",
    "Integer identifiers are mapped to int, and Hibernate's assigned identifiers are mapped with DatabaseGeneratedOption.None, so Entity Framework Core creates no identity.",
    "Integer and BigDecimal are mapped to int and decimal; Total is decimal(10,2), matching precision 10 and scale 2.",
    "Non-nullable strings are marked [Required] and mapped with the length from the input as [MaxLength].",
    "The joins are inner joins, because both Hibernate associations are non-optional (optional = false) and Entity Framework Core translates required navigations in projections to inner joins.",
    "The queries have no OrderBy, because the input has none; the rows are compared as sets, not in order.",
    "The query classes are named FindShipmentCarriersQuery, FindPurchasesInStateQuery, FindClientsQuery and FindShipmentPurchasesQuery, because a class cannot have the same name as its method.",
    "The queries return IQueryable (non-generic), because each returns an anonymous projection.",
    "No SqlQuery file is needed, because all four queries are written in LINQ."
  ]
}
```