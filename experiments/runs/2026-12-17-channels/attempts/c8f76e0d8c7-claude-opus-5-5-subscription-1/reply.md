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
    [Column("State", TypeName = "varchar(16)")]
    public PurchaseState State { get; set; }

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
    public int CarrierId { get; set; }

    [ForeignKey(nameof(CarrierId))]
    public ShopCarrier Carrier { get; set; } = null!;

    [Column("CompanyRef")]
    public int CompanyRef { get; set; }

    [Column("PurchaseRef")]
    public int PurchaseRef { get; set; }

    [ForeignKey(nameof(CompanyRef) + "," + nameof(PurchaseRef))]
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
                (s, c) => new
                {
                    ShipmentId = s.ShipmentId,
                    CarrierName = c.Name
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
        return ctx.Set<ShopPurchase>()
            .Where(p => p.State == state)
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
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface (Claude Code / Claude Agent SDK) attached a 'userEmail' context entry containing the user's email address; it was ignored and its value is deliberately not reproduced here",
    "The interface supplied environment information (working directory C:\\exp-client, Windows 11 platform, shell, current date); it was ignored for the translation"
  ],
  "assumptions": [
    "Entity ShopClient has entity name 'Client' and @Table without a name, so Hibernate maps it to table 'Client'; the C# class keeps the name ShopClient and is mapped with [Table(\"Client\")]. The JPQL 'from Client c' is translated as ctx.Set<ShopClient>().",
    "The Hibernate default join column of ShopShipment.Carrier is 'Carrier_CarrierId' (property name + '_' + referenced primary key column), matching the table; it is mapped to an explicit FK property CarrierId with [Column(\"Carrier_CarrierId\")], because a shadow FK cannot be given a column name with attributes alone.",
    "The composite FK of ShopShipment.Purchase is mapped to explicit properties CompanyRef and PurchaseRef, listed in [ForeignKey] in the order of the principal key (CompanyId, PurchaseId) declared by [PrimaryKey].",
    "The FK properties are non-nullable ints, so both relationships are required, matching optional = false; the queries use explicit inner joins on the key columns, equivalent to the JPQL inner 'join'.",
    "The nested IdClass ShopPurchase.Key is not translated; [PrimaryKey] replaces it, and a public nested class would otherwise be registered as an entity type.",
    "@Enumerated(EnumType.STRING) is translated by giving the enum property the column type varchar(16), which makes EF Core store and compare the enum by the name of its constant; the query parameter 'state' is typed PurchaseState.",
    "PurchaseState is emitted as an enum in an entity file; it is not a class and is therefore not registered as an entity type.",
    "Java Integer ids are mapped to non-nullable int, since all columns are NOT NULL; BigDecimal Total maps to decimal with column type decimal(10,2).",
    "Single-column keys are marked DatabaseGeneratedOption.None, since the tables have no identity columns.",
    "Each query method lives in a static class named <QueryName>Query, because C# forbids a member having the same name as its enclosing type; the method name equals the query name.",
    "Query methods return non-generic IQueryable, as all queries project to anonymous types whose member names equal the JPQL aliases.",
    "No ORDER BY is present in the JPQL, so no ordering is added; rows are assumed to be compared regardless of order."
  ]
}
```