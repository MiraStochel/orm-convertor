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
    [MaxLength(100)]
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
    [MaxLength(50)]
    public string Name { get; set; } = null!;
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
    public int CompanyId { get; set; }

    public int PurchaseId { get; set; }

    [Column("State", TypeName = "varchar(16)")]
    [Required]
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
    public int ShipmentId { get; set; }

    [Column("Carrier_CarrierId")]
    public int CarrierId { get; set; }

    public ShopCarrier Carrier { get; set; } = null!;

    [Column("PurchaseRef")]
    public int PurchaseRef { get; set; }

    [Column("CompanyRef")]
    public int CompanyRef { get; set; }

    public ShopPurchase Purchase { get; set; } = null!;
}
```

FILE: FindShipmentCarriersQuery.cs | CSharpQuery
```csharp
using System.Linq;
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

FILE: FindPurchasesInStateQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public enum PurchaseState
{
    OPEN,
    SHIPPED,
    CLOSED
}

public static class FindPurchasesInStateQuery
{
    public static IQueryable FindPurchasesInState(DbContext ctx, PurchaseState state)
    {
        var name = state.ToString();

        return ctx.Set<ShopPurchase>()
            .Where(p => p.State == name)
            .Select(p => new { CompanyId = p.CompanyId, PurchaseId = p.PurchaseId, Total = p.Total });
    }
}
```

FILE: FindClientsQuery.cs | CSharpQuery
```csharp
using System.Linq;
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

FILE: FindShipmentPurchasesQuery.cs | CSharpQuery
```csharp
using System.Linq;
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
                p => new { p.CompanyId, p.PurchaseId },
                (s, p) => new { ShipmentId = s.ShipmentId, CompanyId = p.CompanyId, PurchaseId = p.PurchaseId, Total = p.Total });
    }
}
```

REPORT:

```json
{
  "model": "Anthropic Claude (the assistant answering this request); the exact model version was not stated to me anywhere in this conversation.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopClient: Hibernate's @Entity(name = \"Client\") with @Table(schema = \"{{schema}}\") and no name means the table is named after the entity, so the class is mapped with [Table(\"Client\", Schema = \"{{schema}}\")] over the existing table {{schema}}.[Client]; the JPQL 'from Client c' therefore resolves to that entity type.",
    "ShopPurchase.State is declared as string (store type varchar(16)) instead of PurchaseState: EF Core has no data annotation that maps an enum property to a string store type, and the caller adds no value converter and no fluent configuration, so an enum property would be read and compared as its int underlying type against a varchar column and fail. The property keeps its name; the query parameter keeps the domain type PurchaseState and is converted with ToString() before it enters the predicate, so the generated predicate binds the constant name ('OPEN'/'SHIPPED'/'CLOSED'), exactly as Hibernate's @Enumerated(STRING) does.",
    "PurchaseState is declared in FindPurchasesInStateQuery.cs, the only file that uses it, because a public enum sitting in a CSharpEntity file could be picked up by the caller's 'register every public class of these files' step; enums are not classes, but the placement removes the risk. Its constants keep their names.",
    "ShopPurchase.Total keeps precision and scale with [Column(TypeName = \"decimal(10,2)\")] and the composite key with [PrimaryKey(nameof(CompanyId), nameof(PurchaseId))], matching the table's PRIMARY KEY order.",
    "ShopShipment.Carrier: the FK column is Carrier_CarrierId. It is mapped by a scalar property named CarrierId with [Column(\"Carrier_CarrierId\")] so that EF Core's foreign-key-by-name convention can bind it to the required navigation Carrier (property named after the principal key name is the conventional name); the navigation is non-nullable, matching @ManyToOne(optional = false).",
    "ShopShipment.Purchase: a composite foreign key (PurchaseRef -> PurchaseId, CompanyRef -> CompanyId) cannot be expressed with data annotations, and no fluent configuration is allowed. The two FK columns are therefore mapped as scalar properties with their real column names, and the required navigation Purchase is kept on the entity. The queries never traverse the navigations - they join explicitly on the scalar FK properties - so the generated SQL depends only on the mapped columns, not on how EF Core discovers the FK properties; if the convention does not bind them, EF Core falls back to shadow FK properties, which no query here references.",
    "The joins are written explicitly (Queryable.Join) rather than through navigations, because JPQL's 'join s.Carrier' / 'join s.Purchase' are inner joins and every column used is a mapped column of the two entities; no ORDER BY was added, since the JPQL has none.",
    "Projection members carry the JPQL alias names (ShipmentId, CarrierName, CompanyId, PurchaseId, Total, ClientId, Name); the methods return non-generic IQueryable over anonymous projections, as the worked example does.",
    "String columns of the input's nvarchar(100)/nvarchar(50) columns are mapped with [MaxLength] (EF Core's default for string is nvarchar); no DDL is generated by anything here, so the store types only affect parameter typing.",
    "Every table is written with the schema {{schema}} in its [Table] attribute; no schema generation, migration, context class or connection string is included."
  ]
}
```