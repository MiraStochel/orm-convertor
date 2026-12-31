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
    public string State { get; set; } = null!;

    [Column("Total", TypeName = "decimal(10,2)")]
    public decimal Total { get; set; }

    [NotMapped]
    public sealed class Key
    {
        public int? CompanyId { get; set; }
        public int? PurchaseId { get; set; }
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ShipmentId")]
    public int ShipmentId { get; set; }

    [NotMapped]
    public ShopCarrier Carrier { get; set; } = null!;

    [NotMapped]
    public ShopPurchase Purchase { get; set; } = null!;

    [Column("Carrier_CarrierId")]
    public int Carrier_CarrierId { get; set; }

    [Column("PurchaseRef")]
    public int PurchaseRef { get; set; }

    [Column("CompanyRef")]
    public int CompanyRef { get; set; }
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
        return from s in ctx.Set<ShopShipment>()
               join c in ctx.Set<ShopCarrier>()
                   on s.Carrier_CarrierId equals c.CarrierId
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
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPurchasesInStateQuery
{
    public static IQueryable FindPurchasesInState(DbContext ctx, PurchaseState state)
    {
        var stateName = state.ToString();

        return from p in ctx.Set<ShopPurchase>()
               where p.State == stateName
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
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindClientsQuery
{
    public static IQueryable FindClients(DbContext ctx)
    {
        return from c in ctx.Set<ShopClient>()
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
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindShipmentPurchasesQuery
{
    public static IQueryable FindShipmentPurchases(DbContext ctx)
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
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The schema placeholder {{schema}} is emitted literally in every Table annotation.",
    "The enum column State is mapped as a string property because enum-to-string conversion cannot be configured with the permitted attributes alone; the query converts the PurchaseState parameter to its constant name.",
    "The association navigation properties of ShopShipment are marked NotMapped and the existing foreign-key columns are mapped directly; queries use explicit inner joins to preserve JPQL join semantics.",
    "Java boxed Integer values for NOT NULL integer columns are mapped to C# int, and BigDecimal is mapped to decimal.",
    "The nested IdClass helper ShopPurchase.Key is retained as a NotMapped class; the composite primary key is declared with PrimaryKey on ShopPurchase."
  ]
}
```