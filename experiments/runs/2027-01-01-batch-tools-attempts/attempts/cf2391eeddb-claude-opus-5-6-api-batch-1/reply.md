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

    // The string column type makes EF Core store the enum by the name of its constant.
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

    // Same order as the primary key of ShopPurchase: CompanyId, PurchaseId.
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
    public static IQueryable FindShipmentCarriers(DbContext ctx) =>
        from s in ctx.Set<ShopShipment>()
        select new { s.ShipmentId, CarrierName = s.Carrier.Name };
}
```

FILE: FindPurchasesInState.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPurchasesInStateQuery
{
    public static IQueryable FindPurchasesInState(DbContext ctx, PurchaseState state) =>
        from p in ctx.Set<ShopPurchase>()
        where p.State == state
        select new { p.CompanyId, p.PurchaseId, p.Total };
}
```

FILE: FindClients.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindClientsQuery
{
    public static IQueryable FindClients(DbContext ctx) =>
        from c in ctx.Set<ShopClient>()
        select new { c.ClientId, c.Name };
}
```

FILE: FindShipmentPurchases.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindShipmentPurchasesQuery
{
    public static IQueryable FindShipmentPurchases(DbContext ctx) =>
        from s in ctx.Set<ShopShipment>()
        select new
        {
            s.ShipmentId,
            s.Purchase.CompanyId,
            s.Purchase.PurchaseId,
            s.Purchase.Total
        };
}
```

REPORT:
```json
{
  "model": "Claude (made by Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system note of the interface giving my writing speed, for time estimates only; it was not used for the translation"
  ],
  "assumptions": [
    "The entity name \"Client\" of ShopClient gives the table name Client, because its @Table names no table; the class keeps the name ShopClient.",
    "The foreign key of ShopShipment.Carrier has no @JoinColumn, so its column is the default name Carrier_CarrierId, as in the DDL.",
    "ShopShipment has the added scalar properties CarrierId, CompanyRef and PurchaseRef, because the foreign key columns can be named with attributes only on properties.",
    "The composite foreign key is listed as CompanyRef, PurchaseRef to match the order of the primary key (CompanyId, PurchaseId).",
    "PurchaseState is stored by the name of its constant: the column type varchar(16) makes EF Core convert the enumeration to a string.",
    "The nested class ShopPurchase.Key has no counterpart; [PrimaryKey] replaces the @IdClass.",
    "The keys are assigned by the application, as the input has no @GeneratedValue, hence DatabaseGeneratedOption.None.",
    "The private fields of the Java classes became public properties, and Integer identifiers became int, because their columns are NOT NULL.",
    "The joins of the JPQL are written as navigations; EF Core makes inner joins of them because the relationships are required.",
    "The queries have no ORDER BY, so the order of the rows is taken as not significant.",
    "The static classes around the query methods carry the suffix Query, because a C# method cannot have the name of its enclosing class."
  ]
}
```