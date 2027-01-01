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
    public string Name { get; set; } = string.Empty;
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
    public string Name { get; set; } = string.Empty;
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
    [Column("State", TypeName = "varchar(16)")]
    public string StateName { get; set; } = string.Empty;

    [NotMapped]
    public PurchaseState State
    {
        get => System.Enum.Parse<PurchaseState>(StateName);
        set => StateName = value.ToString();
    }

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
            .Select(s => new { ShipmentId = s.ShipmentId, CarrierName = s.Carrier.Name });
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
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "PurchaseState is stored as its constant name in VARCHAR(16). EF Core has no attribute for enum-to-string conversion and no value converter may be configured, so ShopPurchase maps the string column as StateName, and the enum property State is [NotMapped] over it. FindPurchasesInState compares StateName with state.ToString() computed before the query, so the enum parameter is kept and translated as a string comparison.",
    "The column State is declared as varchar(16) through the Column TypeName, so the comparison parameter is typed to match the column.",
    "Query methods return the non-generic IQueryable, because anonymous types cannot be named in a public signature; each element is an anonymous type whose member names equal the JPQL aliases.",
    "The entity class ShopClient maps the JPQL entity name Client; the class name is kept as in the input and the table is [Client].",
    "ShopShipment's ManyToOne relations are required (optional = false) and their foreign key columns are NOT NULL, so the JPQL joins and the navigation projections both produce INNER JOINs with identical rows.",
    "Carrier's foreign key column Carrier_CarrierId is mapped through the property CarrierId; the Carrier navigation uses ForeignKey(nameof(CarrierId)).",
    "The composite foreign key to ShopPurchase is declared as ForeignKey(\"CompanyRef,PurchaseRef\"); the order matches the order of the composite primary key (CompanyId, PurchaseId), so CompanyRef pairs with CompanyId and PurchaseRef with PurchaseId, as in the table constraint.",
    "The composite key of ShopPurchase is declared with [PrimaryKey(CompanyId, PurchaseId)], in the order of the IdClass of the input. The Key class of the input is dropped, because EF Core needs no IdClass.",
    "Integer keys are declared DatabaseGenerated None, because the tables have no identity columns.",
    "Total is DECIMAL(10,2) and is mapped with [Precision(10, 2)] to decimal.",
    "The input's fields are mapped to properties with the input's names; the input's Java types Integer, String and BigDecimal map to int, string and decimal, and the input's nullable=false attributes map to [Required].",
    "The queries have no ORDER BY, as in the JPQL; the rows are assumed to be compared as multisets or in an order the caller normalises.",
    "Enum.Parse in the NotMapped State getter is called fully qualified, so the entity files need no using directive beyond those for their attributes.",
    "The query class names are FindShipmentCarriersQuery, FindPurchasesInStateQuery, FindClientsQuery and FindShipmentPurchasesQuery, because a static class cannot share its name with a method it contains.",
    "No SqlQuery file is written, because all queries are written in LINQ.",
    "The {{schema}} placeholder is written literally in every table annotation, as required."
  ]
}
```