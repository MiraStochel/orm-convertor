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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
    [Column("State", TypeName = "varchar(16)")]
    public PurchaseState State { get; set; }

    [Required]
    [Column("Total", TypeName = "decimal(10,2)")]
    public decimal Total { get; set; }

    [NotMapped]
    public class Key
    {
        public int CompanyId { get; set; }

        public int PurchaseId { get; set; }
    }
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ShipmentId { get; set; }

    [Column("Carrier_CarrierId")]
    public int CarrierId { get; set; }

    [Column("CompanyRef")]
    public int CompanyRef { get; set; }

    [Column("PurchaseRef")]
    public int PurchaseRef { get; set; }

    [NotMapped]
    public ShopCarrier Carrier { get; set; } = null!;

    [NotMapped]
    public ShopPurchase Purchase { get; set; } = null!;
}
```

FILE: FindShipmentCarriers.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindShipmentCarriersQuery
{
    public static IQueryable FindShipmentCarriers(DbContext ctx)
    {
        return
            from s in ctx.Set<ShopShipment>()
            join c in ctx.Set<ShopCarrier>() on s.CarrierId equals c.CarrierId
            select new
            {
                ShipmentId = s.ShipmentId,
                CarrierName = c.Name
            };
    }
}
```

FILE: FindPurchasesInState.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPurchasesInStateQuery
{
    public static IQueryable FindPurchasesInState(DbContext ctx, PurchaseState state)
    {
        return
            from p in ctx.Set<ShopPurchase>()
            where p.State == state
            select new
            {
                CompanyId = p.CompanyId,
                PurchaseId = p.PurchaseId,
                Total = p.Total
            };
    }
}
```

FILE: FindClients.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindClientsQuery
{
    public static IQueryable FindClients(DbContext ctx)
    {
        return
            from c in ctx.Set<ShopClient>()
            select new
            {
                ClientId = c.ClientId,
                Name = c.Name
            };
    }
}
```

FILE: FindShipmentPurchases.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindShipmentPurchasesQuery
{
    public static IQueryable FindShipmentPurchases(DbContext ctx)
    {
        return
            from s in ctx.Set<ShopShipment>()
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
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The PurchaseState enumeration is mapped to the VARCHAR(16) State column using Column(TypeName = \"varchar(16)\"), which makes EF Core use its enum-to-string mapping.",
    "The ShopShipment Carrier and Purchase navigation properties are marked NotMapped; scalar foreign-key properties were added for Carrier_CarrierId, CompanyRef and PurchaseRef, and the queries perform explicit inner joins over those properties.",
    "The nested ShopPurchase.Key class from the IdClass declaration is retained as a NotMapped class because EF Core uses PrimaryKey instead.",
    "Single-column integer keys are marked DatabaseGeneratedOption.None because the existing tables have no identity columns."
  ]
}
```