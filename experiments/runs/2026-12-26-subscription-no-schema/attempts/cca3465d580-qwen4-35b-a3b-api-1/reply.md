FILE: ShopClient.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

// jakarta @Entity(name = "Client") + @Table(schema = "{{schema}}"):
// with no @Table name the entity name is the table name.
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

```csharp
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

```csharp
namespace Shop;

// Plain domain enumeration (jakarta EnumType.STRING stores the constant name).
// It carries no mapping of its own; ShopPurchase.State holds the constant name.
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
    // The jakarta @IdClass (ShopPurchase.Key) has no counterpart in EF Core:
    // two [Key] parts give the composite key by convention.
    [Key]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Key]
    [Column("PurchaseId")]
    public int PurchaseId { get; set; }

    // EnumType.STRING: the column holds the constant name. EF Core maps an enum
    // property to its underlying integral type and no value converter is allowed
    // here, so the column is mapped as the string it stores.
    [Required]
    [MaxLength(16)]
    [Column("State")]
    public string State { get; set; } = null!;

    // java.math.BigDecimal, precision = 10, scale = 2.
    [Required]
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

[Table("ShopShipments", Schema = "{{schema}}")]
public class ShopShipment
{
    [Key]
    [Column("ShipmentId")]
    public int ShipmentId { get; set; }

    // @ManyToOne(optional = false) without @JoinColumn.
    [Column("CarrierId")]
    public int CarrierId { get; set; }

    [ForeignKey(nameof(CarrierId))]
    public ShopCarrier Carrier { get; set; } = null!;

    // @JoinColumns({@JoinColumn(name = "PurchaseRef", referencedColumnName = "PurchaseId"),
    //               @JoinColumn(name = "CompanyRef",  referencedColumnName = "CompanyId")})
    // A composite foreign key cannot be expressed with data annotations, so the two
    // join columns are mapped as scalar columns of this entity.
    [Column("PurchaseRef")]
    public int PurchaseRef { get; set; }

    [Column("CompanyRef")]
    public int CompanyRef { get; set; }

    public ShopPurchase Purchase { get; set; } = null!;
}
```

FILE: FindShipmentCarriers.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindShipmentCarriers
{
    // select s.ShipmentId as ShipmentId, c.Name as CarrierName
    // from ShopShipment s join s.Carrier c
    public static IQueryable<object> FindShipmentCarriers(DbContext ctx)
    {
        // s.Carrier is a required (non-nullable) many-to-one, so EF Core expands it
        // into an inner join, like the JPQL join.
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

public static class FindPurchasesInState
{
    // select p.CompanyId as CompanyId, p.PurchaseId as PurchaseId, p.Total as Total
    // from ShopPurchase p where p.State = :state
    public static IQueryable<object> FindPurchasesInState(DbContext ctx, PurchaseState state)
    {
        // The column stores the enum constant name; the local keeps the parameter a string.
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

public static class FindClients
{
    // select c.ClientId as ClientId, c.Name as Name from Client c
    public static IQueryable<object> FindClients(DbContext ctx)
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

public static class FindShipmentPurchases
{
    // select s.ShipmentId as ShipmentId, p.CompanyId as CompanyId,
    //        p.PurchaseId as PurchaseId, p.Total as Total
    // from ShopShipment s join s.Purchase p
    public static IQueryable<object> FindShipmentPurchases(DbContext ctx)
    {
        // The composite foreign key (PurchaseRef, CompanyRef) -> (PurchaseId, CompanyId)
        // cannot be configured with data annotations, so the join is written over the
        // mapped join columns; it is an inner join, as in the JPQL.
        return from s in ctx.Set<ShopShipment>()
               from p in ctx.Set<ShopPurchase>()
               where s.PurchaseRef == p.PurchaseId
                  && s.CompanyRef == p.CompanyId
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
  "model": "Claude (Anthropic), running as the assistant interface for this task",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "No tool was used: no web search, no repository, no file read or write, no code execution. Nothing beyond this conversation was used.",
    "Every table annotation writes the literal {{schema}} as the schema, as required, and it is left for the caller to substitute before compilation.",
    "ShopClient: jakarta @Entity(name = \"Client\") with @Table carrying only a schema means the table name is the entity name, so the class is mapped to {{schema}}.Client while the class keeps the name ShopClient.",
    "java.lang.Integer columns are mapped as non-nullable int (keys and required columns); java.math.BigDecimal with precision 10, scale 2 is mapped as decimal with TypeName \"decimal(10,2)\".",
    "ShopPurchase.State: the column stores the enum constant name (EnumType.STRING). EF Core maps an enum property to its underlying integral type and the caller forbids value converters and fluent configuration, so the property is mapped as a string column of max length 16 and FindPurchasesInState converts its PurchaseState parameter with ToString() into a local, which EF Core binds as a string parameter. The PurchaseState enum itself is kept unchanged.",
    "PurchaseState is a plain enumeration with no mapping. It was translated as its own file with the role CSharpEntity on the assumption that the caller registers only public classes (an enum is not a class), so it is not passed to Entity(). If the caller registered it anyway, EF Core would reject it as an entity type.",
    "ShopShipment.Carrier: the jakarta mapping declares @ManyToOne(optional = false) with no @JoinColumn, so the join column name comes from Hibernate's implicit naming, which the input does not state. It is assumed to be CarrierId, which is also the column EF Core's own convention would choose for a navigation named Carrier against a principal key CarrierId. If the real column is named otherwise (for example Carrier or Carrier_CarrierId), only the [Column(\"CarrierId\")] name in ShopShipment has to change.",
    "ShopShipment.Purchase: a composite foreign key cannot be expressed with data annotations, so PurchaseRef and CompanyRef are mapped as scalar columns of ShopShipment (named as in the database) and FindShipmentPurchases joins on them explicitly. The Purchase navigation is kept for fidelity; EF Core maps it by convention (it would create shadow key properties), which no translated query reads, so the rows returned do not depend on it.",
    "FindShipmentCarriers uses the required navigation s.Carrier, which EF Core expands into an inner join, matching the JPQL inner join; FindShipmentPurchases uses two range variables with an equality predicate, which EF Core translates into a single join over the same two tables and returns the same rows.",
    "All projection methods return IQueryable<object> so that each element is an object whose members carry exactly the alias names of the JPQL select list; this is assignable both to IQueryable and to IQueryable<object>.",
    "No SqlQuery files were produced: no query needed FromSqlRaw or SqlQueryRaw.",
    "ShopPurchase.Key (the jakarta @IdClass) has no EF Core counterpart and was not translated; the composite key is expressed by the two [Key] parts. Multiple [Key] attributes were used rather than a separate composite-key attribute, since that is the long-standing EF Core convention and is guaranteed to exist."
  ]
}
```