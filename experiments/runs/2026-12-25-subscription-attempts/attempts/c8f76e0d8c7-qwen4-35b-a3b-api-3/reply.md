FILE: ShopClient.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

/// <summary>
/// Mapped to the table [{{schema}}].[Client] (JPA entity name "Client").
/// </summary>
[Table("Client", Schema = "{{schema}}")]
public class ShopClient
{
    [Key]
    [Column("ClientId")]
    public int ClientId { get; set; }

    [Required]
    [Column("Name")]
    [MaxLength(100)]
    public string Name { get; set; } = null!;
}
```

FILE: ShopCarrier.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

/// <summary>
/// Mapped to the table [{{schema}}].[ShopCarriers].
/// </summary>
[Table("ShopCarriers", Schema = "{{schema}}")]
public class ShopCarrier
{
    [Key]
    [Column("CarrierId")]
    public int CarrierId { get; set; }

    [Required]
    [Column("Name")]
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

/// <summary>
/// Mapped to the table [{{schema}}].[ShopPurchases] with the composite key (CompanyId, PurchaseId).
/// The JPQL @Enumerated(EnumType.STRING) column is stored as the name of the enum constant,
/// hence the property is a string mapped to the varchar(16) column.
/// </summary>
[PrimaryKey(nameof(CompanyId), nameof(PurchaseId))]
[Table("ShopPurchases", Schema = "{{schema}}")]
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
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

/// <summary>
/// Mapped to the table [{{schema}}].[ShopShipments].
/// </summary>
[Table("ShopShipments", Schema = "{{schema}}")]
public class ShopShipment
{
    [Key]
    [Column("ShipmentId")]
    public int ShipmentId { get; set; }

    /// <summary>
    /// Foreign key column [Carrier_CarrierId] -&gt; [{{schema}}].[ShopCarriers].[CarrierId].
    /// </summary>
    [Column("Carrier_CarrierId")]
    public int Carrier_CarrierId { get; set; }

    [ForeignKey(nameof(Carrier_CarrierId))]
    public ShopCarrier Carrier { get; set; } = null!;

    /// <summary>
    /// Part of the composite foreign key ([CompanyRef], [PurchaseRef])
    /// -&gt; [{{schema}}].[ShopPurchases] ([CompanyId], [PurchaseId]).
    /// </summary>
    [Column("CompanyRef")]
    public int CompanyRef { get; set; }

    /// <summary>
    /// Part of the composite foreign key ([CompanyRef], [PurchaseRef])
    /// -&gt; [{{schema}}].[ShopPurchases] ([CompanyId], [PurchaseId]).
    /// </summary>
    [Column("PurchaseRef")]
    public int PurchaseRef { get; set; }

    /// <summary>
    /// The JPQL @ManyToOne with @JoinColumns is a composite (multi property) foreign key, which
    /// cannot be declared with data annotations in EF Core. The columns are mapped as the scalar
    /// properties above and FindShipmentPurchases joins on them explicitly.
    /// </summary>
    [NotMapped]
    public ShopPurchase? Purchase { get; set; }
}
```

FILE: FindShipmentCarriers.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindShipmentCarriers
{
    /// <summary>
    /// JPQL:
    ///   select s.ShipmentId as ShipmentId, c.Name as CarrierName
    ///   from ShopShipment s
    ///       join s.Carrier c
    /// </summary>
    public static IQueryable<object> FindShipmentCarriers(DbContext ctx)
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

/// <summary>
/// Domain enumeration of the purchase state; stored in [{{schema}}].[ShopPurchases].[State]
/// under the name of its constant (JPQL @Enumerated(EnumType.STRING)).
/// </summary>
public enum PurchaseState
{
    OPEN,
    SHIPPED,
    CLOSED
}

public static class FindPurchasesInState
{
    /// <summary>
    /// JPQL:
    ///   select p.CompanyId as CompanyId, p.PurchaseId as PurchaseId, p.Total as Total
    ///   from ShopPurchase p
    ///   where p.State = :state
    /// </summary>
    public static IQueryable<object> FindPurchasesInState(DbContext ctx, PurchaseState state)
    {
        // The column holds the name of the enum constant; the conversion is done outside the
        // expression tree so that it becomes a plain string parameter of the query.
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
    /// <summary>
    /// JPQL:
    ///   select c.ClientId as ClientId, c.Name as Name
    ///   from Client c
    /// </summary>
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
    /// <summary>
    /// JPQL:
    ///   select s.ShipmentId as ShipmentId, p.CompanyId as CompanyId,
    ///          p.PurchaseId as PurchaseId, p.Total as Total
    ///   from ShopShipment s
    ///       join s.Purchase p
    /// The association is the composite foreign key ([CompanyRef], [PurchaseRef])
    /// -&gt; [{{schema}}].[ShopPurchases] ([CompanyId], [PurchaseId]); it is not mapped as a
    /// navigation (data annotations cannot declare a multi property foreign key), so the inner
    /// join is written explicitly on those columns.
    /// </summary>
    public static IQueryable<object> FindShipmentPurchases(DbContext ctx)
    {
        return from s in ctx.Set<ShopShipment>()
               join p in ctx.Set<ShopPurchase>()
                   on new { CompanyId = s.CompanyRef, PurchaseId = s.PurchaseRef }
                   equals new { CompanyId = p.CompanyId, PurchaseId = p.PurchaseId }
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
  "model": "Claude (Anthropic); the exact model version is not disclosed to me by this interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopPurchase.State is typed string and mapped to the varchar(16) column instead of the PurchaseState enumeration: EF Core stores enum properties by their numeric value and there is no data annotation for a value converter, and the caller adds none. The query parameter stays PurchaseState and is converted with ToString() outside the expression tree, so the filter compares the stored constant name ('OPEN', 'SHIPPED', 'CLOSED'), exactly what JPQL @Enumerated(EnumType.STRING) does. Only the name matches, case-insensitively, which is the same as Hibernate.",
    "The PurchaseState enum is declared in FindPurchasesInState.cs, the only file that uses it, rather than in its own entity file: the caller registers every public class of the entity files as an entity type and an enumeration is not an entity, so an enum in an entity file could break the model build.",
    "The composite foreign key of ShopShipment.Purchase ((CompanyRef, PurchaseRef) -> ShopPurchases(CompanyId, PurchaseId)) cannot be declared with data annotations in EF Core (multi property foreign keys need the fluent API, which is not allowed here). The two columns are mapped as the scalar properties CompanyRef and PurchaseRef, the navigation Purchase is kept but marked [NotMapped], and FindShipmentPurchases performs the inner join explicitly on those columns. Because the database enforces the foreign key, that join returns exactly the rows the JPQL association join returns.",
    "ShopPurchase.Key (the @IdClass) is not translated: EF Core expresses the composite key with [PrimaryKey(nameof(CompanyId), nameof(PurchaseId))], and a public nested class inside an entity file would be registered as an entity type by the caller.",
    "The Carrier navigation is kept as a real relationship: the mapped column Carrier_CarrierId is exposed as the property Carrier_CarrierId and named by [ForeignKey] on the navigation. The property is a non-nullable int, so EF Core treats the relationship as required and generates the inner join of the JPQL.",
    "Java to CLR type mapping: Integer -> int (all key and foreign key columns are NOT NULL), String -> string, BigDecimal -> decimal, enum -> stored as the constant name.",
    "Store types are pinned where the input declares them: nvarchar(100) and nvarchar(50) via [MaxLength], varchar(16) and decimal(10,2) via [Column(TypeName = ...)]. The tables are not created, altered or validated, so these only affect parameter typing.",
    "Every query method returns IQueryable<object> whose elements are anonymous types whose members carry the JPQL select-list alias names in the same order (ShipmentId, CarrierName / CompanyId, PurchaseId, Total / ClientId, Name / ShipmentId, CompanyId, PurchaseId, Total).",
    "FindPurchasesInState's parameter is typed PurchaseState, as the specification states the caller supplies a value of the enumeration by the name of its constant.",
    "The {{schema}} placeholder is written verbatim as the Schema of every [Table] attribute, on the assumption that the caller substitutes it inside the string literals before compilation.",
    "No ORDER BY was added, since no JPQL query has one; row order is whatever SQL Server returns.",
    "No SQL text files were needed: all four queries are expressed in LINQ, so there is no SqlQuery file.",
    "Nothing was searched, fetched, executed or read; no context beyond this message was supplied or used."
  ]
}
```