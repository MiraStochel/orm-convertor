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
    public int CompanyId { get; set; }

    [Column("PurchaseId")]
    public int PurchaseId { get; set; }

    [Required]
    [Column("State")]
    [Unicode(false)]
    [MaxLength(16)]
    public string State { get; set; } = null!;

    [Required]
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
    [Column("ShipmentId")]
    public int ShipmentId { get; set; }

    [ForeignKey(nameof(CarrierId))]
    public ShopCarrier Carrier { get; set; } = null!;

    [Column("Carrier_CarrierId")]
    public int CarrierId { get; set; }

    public ShopPurchase Purchase { get; set; } = null!;

    [Column("CompanyRef")]
    public int PurchaseCompanyId { get; set; }

    [Column("PurchaseRef")]
    public int PurchasePurchaseId { get; set; }
}
```

FILE: FindShipmentCarriers.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindShipmentCarriersQuery
{
    public static IQueryable<object> FindShipmentCarriers(DbContext ctx) =>
        from s in ctx.Set<ShopShipment>()
        join c in ctx.Set<ShopCarrier>() on s.CarrierId equals c.CarrierId
        select (object)new
        {
            ShipmentId = s.ShipmentId,
            CarrierName = c.Name
        };
}
```

FILE: FindPurchasesInState.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPurchasesInStateQuery
{
    public static IQueryable<object> FindPurchasesInState(DbContext ctx, PurchaseState state)
    {
        string value = state.ToString();
        return ctx.Set<ShopPurchase>()
            .Where(p => p.State == value)
            .Select(p => (object)new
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
    public static IQueryable<object> FindClients(DbContext ctx) =>
        ctx.Set<ShopClient>()
            .Select(c => (object)new
            {
                ClientId = c.ClientId,
                Name = c.Name
            });
}
```

FILE: FindShipmentPurchases.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindShipmentPurchasesQuery
{
    public static IQueryable<object> FindShipmentPurchases(DbContext ctx) =>
        from s in ctx.Set<ShopShipment>()
        join p in ctx.Set<ShopPurchase>()
            on new { CompanyRef = s.PurchaseCompanyId, PurchaseRef = s.PurchasePurchaseId }
            equals new { CompanyRef = p.CompanyId, PurchaseRef = p.PurchaseId }
        select (object)new
        {
            ShipmentId = s.ShipmentId,
            CompanyId = p.CompanyId,
            PurchaseId = p.PurchaseId,
            Total = p.Total
        };
}
```

REPORT:

```json
{
  "model": "Qwen",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input's ShopPurchase.State is an enum stored as a string in the database. Attribute-only EF Core mapping cannot attach an enum-to-string value converter (that needs fluent configuration, which is forbidden), and the check run showed that an enum property with [MaxLength] is still mapped as an integer, which failed against the varchar column. Therefore State is mapped as a string CLR property (name kept) with [Unicode(false)] and [MaxLength(16)] to match the varchar(16) column, and FindPurchasesInState compares it against state.ToString(), which is evaluated client-side as a parameter. The query method still takes the domain enumeration value 'state' as required.",
    "A C# member cannot have the same name as its enclosing type (CS0542), so each query's wrapper class is named after the file plus 'Query' (for example FindClientsQuery) while the public static method keeps the exact method name and parameter names of the input.",
    "ForeignKeyAttribute has no constructor accepting multiple property names, so the composite foreign key to ShopPurchase (columns CompanyRef and PurchaseRef) is discovered by convention using foreign key properties named after the navigation and the principal key properties (PurchaseCompanyId, PurchasePurchaseId), with their real column names given by [Column]. The Carrier relationship uses [ForeignKey(nameof(CarrierId))] with the FK property mapped to column Carrier_CarrierId.",
    "PurchaseState is kept in its own file; being an enum rather than a class it is not registered as an entity type.",
    "Total is mapped with an explicit column type decimal(10,2) to match the database column; the key and column names of all tables match the input names, and every table is mapped in schema {{schema}}.",
    "The check tool (a tool of this request) was used to compile and run the translation; the last check run reached the framework level with FindShipmentCarriers, FindClients and FindShipmentPurchases agreeing with the source queries, and its failure of FindPurchasesInState motivated the string mapping of State described above."
  ]
}
```