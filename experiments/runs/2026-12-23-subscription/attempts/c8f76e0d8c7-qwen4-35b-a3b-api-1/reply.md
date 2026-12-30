FILE: ShopClient.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

/// <summary>
/// Hibernate entity "Client" (ShopClient.java), table {{schema}}.Client.
/// </summary>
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

/// <summary>
/// Hibernate entity ShopCarrier (ShopCarrier.java), table {{schema}}.ShopCarriers.
/// </summary>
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

/// <summary>
/// Domain enumeration (PurchaseState.java). Not an entity type: it is only the
/// parameter type of FindPurchasesInState. Its constants are stored by name in
/// the varchar column {{schema}}.ShopPurchases.State.
/// </summary>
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

/// <summary>
/// Hibernate entity ShopPurchase (ShopPurchase.java), table {{schema}}.ShopPurchases,
/// composite primary key (CompanyId, PurchaseId).
/// </summary>
[Table("ShopPurchases", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(PurchaseId))]
public class ShopPurchase
{
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("PurchaseId")]
    public int PurchaseId { get; set; }

    /// <summary>
    /// Hibernate @Enumerated(EnumType.STRING) over PurchaseState: the column holds the
    /// constant name ('OPEN', 'SHIPPED', 'CLOSED'), so it is mapped as a string.
    /// </summary>
    [Required]
    [MaxLength(16)]
    [Column("State", TypeName = "varchar(16)")]
    public string State { get; set; } = null!;

    [Required]
    [Precision(10, 2)]
    [Column("Total")]
    public decimal Total { get; set; }
}
```

FILE: ShopShipment.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

/// <summary>
/// Hibernate entity ShopShipment (ShopShipment.java), table {{schema}}.ShopShipments.
/// Carrier_CarrierId is the implicit join column of the Carrier association
/// (Hibernate naming: association name + referenced column); CompanyRef and
/// PurchaseRef are the @JoinColumns of the Purchase association.
/// </summary>
[Table("ShopShipments", Schema = "{{schema}}")]
public class ShopShipment
{
    [Key]
    [Column("ShipmentId")]
    public int ShipmentId { get; set; }

    [Required]
    [Column("Carrier_CarrierId")]
    public int Carrier_CarrierId { get; set; }

    [ForeignKey(nameof(Carrier_CarrierId))]
    public ShopCarrier Carrier { get; set; } = null!;

    [Required]
    [Column("CompanyRef")]
    public int CompanyRef { get; set; }

    [Required]
    [Column("PurchaseRef")]
    public int PurchaseRef { get; set; }

    /// <summary>
    /// The foreign key properties are listed in the order of the primary key of
    /// ShopPurchase, so CompanyRef is paired with CompanyId and PurchaseRef with
    /// PurchaseId, exactly as in the @JoinColumns of the input.
    /// </summary>
    [ForeignKey(nameof(CompanyRef), nameof(PurchaseRef))]
    public ShopPurchase Purchase { get; set; } = null!;
}
```

FILE: FindClients.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

/// <summary>
/// FindClients.jpql:
/// select c.ClientId as ClientId, c.Name as Name from Client c
/// </summary>
public static class FindClients
{
    public static IQueryable<object> FindClients(DbContext ctx)
        => ctx.Set<ShopClient>()
            .Select(c => new
            {
                c.ClientId,
                c.Name
            });
}
```

FILE: FindShipmentCarriers.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

/// <summary>
/// FindShipmentCarriers.jpql:
/// select s.ShipmentId as ShipmentId, c.Name as CarrierName
/// from ShopShipment s join s.Carrier c
///
/// Carrier is a required association, so the navigation access translates to an
/// inner join of {{schema}}.ShopShipments with {{schema}}.ShopCarriers.
/// </summary>
public static class FindShipmentCarriers
{
    public static IQueryable<object> FindShipmentCarriers(DbContext ctx)
        => ctx.Set<ShopShipment>()
            .Select(s => new
            {
                s.ShipmentId,
                CarrierName = s.Carrier.Name
            });
}
```

FILE: FindPurchasesInState.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

/// <summary>
/// FindPurchasesInState.jpql:
/// select p.CompanyId as CompanyId, p.PurchaseId as PurchaseId, p.Total as Total
/// from ShopPurchase p where p.State = :state
///
/// State is stored as the name of the PurchaseState constant, so the enumeration
/// parameter is compared as that name.
/// </summary>
public static class FindPurchasesInState
{
    public static IQueryable<object> FindPurchasesInState(DbContext ctx, PurchaseState state)
    {
        var stateName = state.ToString();

        return ctx.Set<ShopPurchase>()
            .Where(p => p.State == stateName)
            .Select(p => new
            {
                p.CompanyId,
                p.PurchaseId,
                p.Total
            });
    }
}
```

FILE: FindShipmentPurchases.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

/// <summary>
/// FindShipmentPurchases.jpql:
/// select s.ShipmentId as ShipmentId, p.CompanyId as CompanyId,
///        p.PurchaseId as PurchaseId, p.Total as Total
/// from ShopShipment s join s.Purchase p
///
/// Purchase is a required association over the composite foreign key
/// (CompanyRef, PurchaseRef) -> (CompanyId, PurchaseId), so the navigation access
/// translates to an inner join on both columns.
/// </summary>
public static class FindShipmentPurchases
{
    public static IQueryable<object> FindShipmentPurchases(DbContext ctx)
        => ctx.Set<ShopShipment>()
            .Select(s => new
            {
                s.ShipmentId,
                CompanyId = s.Purchase.CompanyId,
                PurchaseId = s.Purchase.PurchaseId,
                Total = s.Purchase.Total
            });
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), operating through this chat interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The literal text {{schema}} is written into every [Table(..., Schema = \"{{schema}}\")] attribute and is replaced with the real schema before compilation, as instructed; nothing in the code depends on its value.",
    "Java types were mapped to C# as follows: Integer -> int (every input column is NOT NULL), BigDecimal -> decimal, String -> string. Columns declared nullable = false carry [Required]; Name columns carry [MaxLength] equal to the JPA length, Total carries [Precision(10, 2)].",
    "Hibernate @Enumerated(EnumType.STRING) stores the name of the enumeration constant in a VARCHAR(16) column. Entity Framework Core has no attribute-declarable value conversion and, by convention, maps an enum property to its underlying numeric type, which would not match the column. The State property is therefore mapped as a string (store type varchar(16), the exact column type), and FindPurchasesInState converts its PurchaseState parameter with ToString() before the comparison, so the parameter value is 'OPEN'/'SHIPPED'/'CLOSED' exactly as Hibernate binds it. The property keeps the input name State; only its CLR type deviates, and no projection in the input exposes it.",
    "PurchaseState is emitted as a plain public enumeration in a .cs file with role CSharpEntity (the only role available for non-query code); it is not an entity type and it is a value type, not a class, so it is expected to be skipped by the caller's registration of public classes. No attribute is applied to it that would be invalid on an enumeration.",
    "The nested id class ShopPurchase.Key of the input is dropped. EF Core expresses the composite key with [PrimaryKey(nameof(CompanyId), nameof(PurchaseId))] on the entity and needs no separate id class; keeping the nested public class would risk it being registered as an entity type without a key, which would break model building.",
    "The two associations of ShopShipment are mapped with explicit CLR foreign key properties named exactly after their columns - Carrier_CarrierId (the implicit Hibernate join column of the Carrier association), CompanyRef and PurchaseRef (the @JoinColumns of the Purchase association) - each referenced by a [ForeignKey] on the navigation. Entity Framework Core pairs the ordered foreign key properties with the ordered primary key of the principal entity, so CompanyRef pairs with CompanyId and PurchaseRef with PurchaseId, matching the database constraint. The FK properties are non-nullable, which makes both associations required, so the navigation accesses in the queries translate to INNER JOINs as the JPQL 'join' does.",
    "The JPQL aliases became the members of anonymous projections; each query method returns IQueryable<object> (IQueryable<T> is covariant, so the anonymous projections convert) and is only built, never executed. One public static class per query file, named after the query, so that the classes do not clash in the single assembly the caller compiles.",
    "The method parameter of FindPurchasesInState is named state and typed PurchaseState, and the enumeration-to-string conversion is done in C# (state.ToString(), culture invariant) rather than in SQL, since the comparison is a plain equality on the stored name.",
    "No SQL file was needed: every query is written in LINQ over ctx.Set<TEntity>(), so FromSqlRaw/SqlQueryRaw and the SqlQuery role are not used.",
    "Row order is not part of the translation: as in the JPQL, no ORDER BY is added; only the projected columns and their values are produced."
  ]
}
```