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

    [Column("Name")]
    [MaxLength(100)]
    [Required]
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

    [Column("Name")]
    [MaxLength(50)]
    [Required]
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

    [Column("State")]
    [MaxLength(16)]
    [Required]
    public string StateValue { get; set; } = null!;

    [NotMapped]
    public PurchaseState State
    {
        get => Enum.Parse<PurchaseState>(StateValue);
        set => StateValue = value.ToString();
    }

    [Column("Total", TypeName = "decimal(10, 2)")]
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
    [Column("ShipmentId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ShipmentId { get; set; }

    [Column("Carrier_CarrierId")]
    public int CarrierId { get; set; }

    [ForeignKey(nameof(CarrierId))]
    public ShopCarrier Carrier { get; set; } = null!;

    [Column("PurchaseRef")]
    public int PurchaseRef { get; set; }

    [Column("CompanyRef")]
    public int CompanyRef { get; set; }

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
            .Join(
                ctx.Set<ShopCarrier>(),
                s => s.CarrierId,
                c => c.CarrierId,
                (s, c) => new { ShipmentId = s.ShipmentId, CarrierName = c.Name });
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
            .Where(p => p.StateValue == stateName)
            .Select(p => new { CompanyId = p.CompanyId, PurchaseId = p.PurchaseId, Total = p.Total });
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
            .Select(c => new { ClientId = c.ClientId, Name = c.Name });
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
            .Join(
                ctx.Set<ShopPurchase>(),
                s => new { CompanyId = s.CompanyRef, PurchaseId = s.PurchaseRef },
                p => new { CompanyId = p.CompanyId, PurchaseId = p.PurchaseId },
                (s, p) => new
                {
                    ShipmentId = s.ShipmentId,
                    CompanyId = p.CompanyId,
                    PurchaseId = p.PurchaseId,
                    Total = p.Total
                });
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model; exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table of ShopClient is 'Client' in the schema, because Hibernate uses the entity name 'Client' when no @Table name is given.",
    "The Hibernate ManyToOne join columns without explicit names are taken as 'Carrier_CarrierId' (property name plus referenced column name, as in Hibernate 6 with JPA-compliant naming).",
    "ShopShipment.PurchaseRef and CompanyRef map to ShopPurchases.PurchaseId and CompanyId respectively, as the JoinColumns state; the composite foreign key lists CompanyRef before PurchaseRef to match the key order CompanyId, PurchaseId.",
    "PurchaseState is stored by name (@Enumerated STRING) in column State. EF Core attributes cannot convert an enum to a string, so ShopPurchase maps the string column as StateValue and exposes the enum as a [NotMapped] property State. FindPurchasesInState compares StateValue with state.ToString(), so the constants OPEN, SHIPPED and CLOSED must equal the stored strings exactly.",
    "Enum constants keep their Java names (OPEN, SHIPPED, CLOSED) because the caller passes them by constant name.",
    "The nested Key class of ShopPurchase is not translated; the composite key is declared with [PrimaryKey] on ShopPurchase, which replaces @IdClass.",
    "Key properties are plain int values with DatabaseGenerated None, because the Java entities have no @GeneratedValue. Nullable Java Integer values are mapped to non-nullable int, since key columns cannot be null.",
    "Carrier and Purchase are required (optional = false), so their foreign key properties are non-nullable and the joins are inner joins, as in the JPQL 'join' clauses.",
    "The query methods return the non-generic IQueryable with anonymous types whose member names are the select aliases. Each query class is named after the query with the suffix 'Query', because a class cannot share the name of its method.",
    "All four queries are plain LINQ, so no SqlQuery file was needed.",
    "The length and precision attributes are mapped as MaxLength and decimal(10, 2) type names. They describe the existing schema and do not change any query result.",
    "No tools were used, no sources were consulted and no context beyond this message was supplied."
  ]
}
```