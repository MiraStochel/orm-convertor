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
///
/// Carrier_CarrierId is the join column of the Carrier association (Hibernate naming:
/// association name + referenced column); CompanyRef and PurchaseRef are the
/// @JoinColumns of the Purchase association, referencing (CompanyId, PurchaseId) of
/// {{schema}}.ShopPurchases.
///
/// Entity Framework Core 10 has no attribute that declares a composite foreign key
/// (ForeignKeyAttribute takes exactly one property name), so the two associations are
/// mapped as their foreign key columns - scalar properties named after the columns -
/// and the JPQL joins are written explicitly in the query files.
/// </summary>
[Table("ShopShipments", Schema = "{{schema}}")]
public class ShopShipment
{
    [Key]
    [Column("ShipmentId")]
    public int ShipmentId { get; set; }

    /// <summary>
    /// Join column of the ManyToOne to ShopCarrier.
    /// </summary>
    [Required]
    [Column("Carrier_CarrierId")]
    public int Carrier_CarrierId { get; set; }

    /// <summary>
    /// First @JoinColumn of the ManyToOne to ShopPurchase, paired by the queries with
    /// ShopPurchase.CompanyId.
    /// </summary>
    [Required]
    [Column("CompanyRef")]
    public int CompanyRef { get; set; }

    /// <summary>
    /// Second @JoinColumn of the ManyToOne to ShopPurchase, paired by the queries with
    /// ShopPurchase.PurchaseId.
    /// </summary>
    [Required]
    [Column("PurchaseRef")]
    public int PurchaseRef { get; set; }
}
```

FILE: FindClients.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

/// <summary>
/// FindClients.jpql:
/// select c.ClientId as ClientId, c.Name as Name from Client c
///
/// The class is not named FindClients because a member may not carry the name of its
/// enclosing type; the method keeps the name of the query, as the caller expects.
/// </summary>
public static class FindClientsQuery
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
/// The JPQL join is an inner join, so this is an inner LINQ join of
/// {{schema}}.ShopShipments.Carrier_CarrierId with {{schema}}.ShopCarriers.CarrierId.
/// The class is not named FindShipmentCarriers because a member may not carry the
/// name of its enclosing type; the method keeps the name of the query.
/// </summary>
public static class FindShipmentCarriersQuery
{
    public static IQueryable<object> FindShipmentCarriers(DbContext ctx)
        => ctx.Set<ShopShipment>()
            .Join(
                ctx.Set<ShopCarrier>(),
                s => s.Carrier_CarrierId,
                c => c.CarrierId,
                (s, c) => new
                {
                    s.ShipmentId,
                    CarrierName = c.Name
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
/// parameter is compared as that name. The class is not named FindPurchasesInState
/// because a member may not carry the name of its enclosing type; the method keeps
/// the name of the query, and its parameter the name of the JPQL parameter.
/// </summary>
public static class FindPurchasesInStateQuery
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
/// The JPQL join is an inner join over the composite foreign key
/// (CompanyRef, PurchaseRef) -> (CompanyId, PurchaseId), so this is an inner LINQ
/// join on both columns. The class is not named FindShipmentPurchases because a
/// member may not carry the name of its enclosing type; the method keeps the name
/// of the query.
/// </summary>
public static class FindShipmentPurchasesQuery
{
    public static IQueryable<object> FindShipmentPurchases(DbContext ctx)
        => ctx.Set<ShopShipment>()
            .Join(
                ctx.Set<ShopPurchase>(),
                s => new { Company = s.CompanyRef, Purchase = s.PurchaseRef },
                p => new { Company = p.CompanyId, Purchase = p.PurchaseId },
                (s, p) => new
                {
                    s.ShipmentId,
                    p.CompanyId,
                    p.PurchaseId,
                    p.Total
                });
}
```

REPORT:

```json
{
  "model": "Anthropic Claude (a Claude Sonnet 4.x-class model) running through this chat interface; the exact version string is not something I can report reliably",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The literal text {{schema}} is written into every [Table(..., Schema = \"{{schema}}\")] attribute and is replaced with the real schema before compilation, as instructed; nothing in the code depends on its value.",
    "Java types were mapped to C# as follows: Integer -> int (every input column is NOT NULL), BigDecimal -> decimal, String -> string. Columns declared nullable = false carry [Required]; Name columns carry [MaxLength] equal to the JPA length, Total carries [Precision(10, 2)].",
    "Hibernate @Enumerated(EnumType.STRING) stores the name of the enumeration constant in a VARCHAR(16) column. EF Core has no attribute-declarable value conversion and, by convention, maps an enum property to its underlying numeric type, which would not match the column, so State is mapped as a string (store type varchar(16)) and FindPurchasesInState converts its PurchaseState parameter with ToString() before the comparison, so the bound value is 'OPEN'/'SHIPPED'/'CLOSED' exactly as Hibernate binds it. No projection in the input exposes State, so the change of CLR type is invisible to the caller.",
    "PurchaseState is emitted as a plain public enumeration in a .cs file with role CSharpEntity (the only role available for non-query code). It is not an entity type and it is a value type, not a class, so it is expected to be skipped by the caller's registration of public classes.",
    "The nested id class ShopPurchase.Key of the input is dropped: EF Core expresses the composite key with [PrimaryKey(nameof(CompanyId), nameof(PurchaseId))] on the entity and needs no separate id class; a nested public class would risk being registered as an entity type without a key.",
    "The two associations of ShopShipment are mapped as their foreign key columns, as scalar properties named exactly after them - Carrier_CarrierId (the implicit Hibernate join column of Carrier), CompanyRef and PurchaseRef (the @JoinColumns of Purchase) - and the JPQL inner joins are written as explicit LINQ joins in the query files. Reason: the previous attempt did not compile because ForeignKeyAttribute has no constructor taking two property names (CS1729), and EF Core 10 offers no other attribute-declarable way to declare a composite foreign key; the only alternatives (navigations left to convention, or [ForeignKey] over a single column) would either invent relationships over columns the table does not have or declare a foreign key onto only part of the principal key. Explicit joins produce exactly the rows the JPQL inner joins produce, and the mapping itself stays a plain column mapping of the one table.",
    "The composite join keys of FindShipmentPurchases use anonymous types with identical property names, order and types on both sides (Company, Purchase), so the two key selectors have the same shape and EF Core can match them positionally when it translates the join.",
    "Each query file holds one public static class whose name is the query name with a 'Query' suffix (FindClientsQuery, FindPurchasesInStateQuery, FindShipmentCarriersQuery, FindShipmentPurchasesQuery), while the method keeps exactly the name of the query file, as the task requires; a member may not carry the name of its enclosing type (CS0542), which is why the class could not be named after the query. The caller is assumed to find the method by its name and signature, since the task fixes only the method name.",
    "The JPQL aliases became the members of anonymous projections; each query method returns IQueryable<object> (IQueryable<out T> is covariant, so the anonymous projections convert) and is only built, never executed.",
    "The parameter of FindPurchasesInState is named state and typed PurchaseState; the enumeration-to-string conversion is done in C# (state.ToString(), invariant culture) before the query is built, so a single string parameter is sent to the server.",
    "No SQL file was needed: every query is written in LINQ over ctx.Set<TEntity>(), so FromSqlRaw/SqlQueryRaw and the SqlQuery role are not used.",
    "Row order is not part of the translation: as in the JPQL, no ORDER BY is added; only the projected columns and their values are produced.",
    "No tool, no web access, no file access and no context beyond this message was used; nothing outside this message was consulted."
  ]
}
```