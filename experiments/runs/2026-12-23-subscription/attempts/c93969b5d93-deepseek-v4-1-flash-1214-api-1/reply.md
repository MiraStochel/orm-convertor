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

FILE: ShopPurchase.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public enum PurchaseState
{
    OPEN,
    SHIPPED,
    CLOSED
}

[Table("ShopPurchases", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(PurchaseId))]
public class ShopPurchase
{
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("PurchaseId")]
    public int PurchaseId { get; set; }

    [Required]
    [MaxLength(16)]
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

[Table("ShopShipments", Schema = "{{schema}}")]
public class ShopShipment
{
    [Key]
    [Column("ShipmentId")]
    public int ShipmentId { get; set; }

    [Column("Carrier_CarrierId")]
    public int CarrierId { get; set; }

    [Column("PurchaseRef")]
    public int PurchaseRef { get; set; }

    [Column("CompanyRef")]
    public int CompanyRef { get; set; }

    [NotMapped]
    public ShopCarrier Carrier { get; set; } = null!;

    [NotMapped]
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
                (s, c) => new { s, c })
            .Select(x => new
            {
                ShipmentId = x.s.ShipmentId,
                CarrierName = x.c.Name
            });
    }
}
```

FILE: FindPurchasesInStateQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPurchasesInStateQuery
{
    public static IQueryable FindPurchasesInState(DbContext ctx, PurchaseState state)
    {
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
            .Select(c => new
            {
                ClientId = c.ClientId,
                Name = c.Name
            });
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
                s => new
                {
                    PurchaseId = s.PurchaseRef,
                    CompanyId = s.CompanyRef
                },
                p => new
                {
                    p.PurchaseId,
                    p.CompanyId
                },
                (s, p) => new { s, p })
            .Select(x => new
            {
                ShipmentId = x.s.ShipmentId,
                CompanyId = x.p.CompanyId,
                PurchaseId = x.p.PurchaseId,
                Total = x.p.Total
            });
    }
}
```

REPORT:

```json
{
  "model": "OpenAI GPT-5 (exact minor version not exposed in the conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity name 'Client' declared by @Entity(name = \"Client\") is also the default table name because @Table specifies no name, so ShopClient maps to [{{schema}}].[Client].",
    "EF Core has no attribute-only enum-to-string conversion here and the caller supplies no value converter, so ShopPurchase.State is mapped as a string column while the query parameter remains PurchaseState and is compared through its constant name.",
    "ShopShipment's Carrier and Purchase properties are retained but marked [NotMapped]; the table's foreign-key columns are exposed as scalar properties, and all queries use explicit joins rather than model navigation relationships.",
    "PurchaseState is placed in the same source file as ShopPurchase; it remains a public enum in namespace Shop.",
    "Database foreign-key constraints need not be represented as EF Core relationships because no query depends on navigation-based fixup or relationship translation."
  ]
}
```