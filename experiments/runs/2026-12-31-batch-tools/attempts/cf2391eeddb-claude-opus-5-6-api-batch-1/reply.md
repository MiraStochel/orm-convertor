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

    // The string column type makes EF Core store the enumeration by the name of its constant.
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

    [Column("PurchaseRef")]
    public int PurchaseRef { get; set; }

    [Column("CompanyRef")]
    public int CompanyRef { get; set; }

    [ForeignKey(nameof(CarrierId))]
    public ShopCarrier Carrier { get; set; } = null!;

    // Same order as the primary key of ShopPurchase: CompanyId, PurchaseId.
    [ForeignKey("CompanyRef, PurchaseRef")]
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
        ctx.Set<ShopShipment>()
            .Select(s => new { s.ShipmentId, CarrierName = s.Carrier.Name });
}
```

FILE: FindPurchasesInState.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPurchasesInStateQuery
{
    public static IQueryable FindPurchasesInState(DbContext ctx, PurchaseState state) =>
        ctx.Set<ShopPurchase>()
            .Where(p => p.State == state)
            .Select(p => new { p.CompanyId, p.PurchaseId, p.Total });
}
```

FILE: FindClients.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindClientsQuery
{
    public static IQueryable FindClients(DbContext ctx) =>
        ctx.Set<ShopClient>()
            .Select(c => new { c.ClientId, c.Name });
}
```

FILE: FindShipmentPurchases.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindShipmentPurchasesQuery
{
    public static IQueryable FindShipmentPurchases(DbContext ctx) =>
        ctx.Set<ShopShipment>()
            .Select(s => new
            {
                s.ShipmentId,
                s.Purchase.CompanyId,
                s.Purchase.PurchaseId,
                s.Purchase.Total
            });
}
```

REPORT:
```json
{
  "model": "Claude (made by Anthropic; the exact version is not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity ShopClient has no table name in the input; its table is Client, from the entity name given in @Entity(name = \"Client\"), as in the DDL.",
    "The join column of ShopShipment.Carrier is not named in the input; it is Carrier_CarrierId, the default of Hibernate, as in the DDL.",
    "The foreign key columns of ShopShipment are exposed as the added scalar properties CarrierId, PurchaseRef and CompanyRef, because attributes alone cannot name the columns of shadow foreign keys.",
    "The composite foreign key is listed as CompanyRef, PurchaseRef to match the order of the primary key (CompanyId, PurchaseId).",
    "The nested class ShopPurchase.Key is not translated as a class; the [PrimaryKey] attribute replaces the @IdClass.",
    "The enumeration is stored by the name of its constant, through the built-in conversion that EF Core selects for the column type varchar(16).",
    "The keys are assigned by the application, since the input has no @GeneratedValue and the columns are no identity columns; they are marked DatabaseGeneratedOption.None.",
    "The private fields of the Java classes become public properties, and Integer becomes int because all the columns are NOT NULL.",
    "The class around each query method carries the suffix Query, because a C# member cannot have the name of its enclosing type.",
    "The queries have no ORDER BY in the input, so the order of the rows is left unspecified."
  ]
}
```