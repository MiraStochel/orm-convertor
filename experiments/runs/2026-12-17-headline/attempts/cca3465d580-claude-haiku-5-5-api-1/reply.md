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
    public string StateName { get; set; } = null!;

    [NotMapped]
    public PurchaseState State
    {
        get => Enum.Parse<PurchaseState>(StateName);
        set => StateName = value.ToString();
    }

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

    [Required]
    [ForeignKey(nameof(CarrierCarrierId))]
    public ShopCarrier Carrier { get; set; } = null!;

    [Column("CompanyRef")]
    public int CompanyRef { get; set; }

    [Column("PurchaseRef")]
    public int PurchaseRef { get; set; }

    [Required]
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
        string stateName = state.ToString();

        return ctx.Set<ShopPurchase>()
            .Where(p => p.StateName == stateName)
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
  "model": "Claude (Anthropic); exact version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopClient has no table name in its @Table, so its table is the entity name 'Client' in schema {{schema}}, as Hibernate's default naming gives.",
    "ShopCarrier maps to table ShopCarriers; ShopPurchase to ShopPurchases; ShopShipment to ShopShipments; all in schema {{schema}}.",
    "The @ManyToOne Carrier has no @JoinColumn, so the foreign key column is Hibernate's default 'Carrier_CarrierId'; it is mapped as property CarrierCarrierId.",
    "The Purchase association uses the two join columns PurchaseRef (references PurchaseId) and CompanyRef (references CompanyId); the composite [ForeignKey] lists CompanyRef first because CompanyId is first in the principal key declared by [PrimaryKey].",
    "PurchaseState is stored as its constant name (EnumType.STRING) in nvarchar(16). EF Core has no attribute for an enum-to-string conversion, so the mapped property is the string StateName (column State) and the enum property State is [NotMapped] and converts through ToString/Enum.Parse. The query compares StateName with state.ToString().",
    "The nested class ShopPurchase.Key is not translated: EF Core's composite key is declared with [PrimaryKey] on ShopPurchase, and a Key class would otherwise be registered as an entity type.",
    "Integer identifiers are mapped to int and marked DatabaseGenerated.None, because the Java ids are assigned and have no @GeneratedValue.",
    "Total is mapped as decimal with TypeName decimal(10,2), matching precision 10 and scale 2; Name columns use MaxLength 100 and 50, matching the length attributes.",
    "The enum PurchaseState is delivered as a CSharpEntity file because it is part of the entity files, though the caller registers only classes.",
    "Each query returns a projection, so each method returns the non-generic IQueryable with an anonymous type whose member names are the select aliases.",
    "Query classes are named FindXQuery so that they do not share a name with their methods, which C# forbids within the same type.",
    "Each required (optional = false) association is translated to an inner join, which is the join semantics of the JPQL 'join' in the input queries.",
    "No query needed raw SQL, so no SqlQuery file was written."
  ]
}
```