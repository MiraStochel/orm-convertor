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
    [Column("Client_Id")]
    public int ClientId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name", TypeName = "varchar(100)")]
    public string Name { get; set; } = null!;
}
```

FILE: ShopCarrier.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("Shop_Carriers", Schema = "{{schema}}")]
public class ShopCarrier
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("Carrier_Id")]
    public int CarrierId { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("Name", TypeName = "varchar(50)")]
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

[Table("Shop_Purchases", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(PurchaseId))]
public class ShopPurchase
{
    [Column("Company_Id")]
    public int CompanyId { get; set; }

    [Column("Purchase_Id")]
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

[Table("Shop_Shipments", Schema = "{{schema}}")]
public class ShopShipment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("Shipment_Id")]
    public int ShipmentId { get; set; }

    [Column("Carrier_Carrier_Id")]
    public int CarrierId { get; set; }

    public ShopCarrier Carrier { get; set; } = null!;

    [Column("Company_Ref")]
    public int PurchaseCompanyId { get; set; }

    [Column("Purchase_Ref")]
    public int PurchasePurchaseId { get; set; }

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
        return from s in ctx.Set<ShopShipment>()
               join c in ctx.Set<ShopCarrier>()
                   on s.CarrierId equals c.CarrierId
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
        return from s in ctx.Set<ShopShipment>()
               join p in ctx.Set<ShopPurchase>()
                   on new
                   {
                       CompanyId = s.PurchaseCompanyId,
                       PurchaseId = s.PurchasePurchaseId
                   }
                   equals new
                   {
                       CompanyId = p.CompanyId,
                       PurchaseId = p.PurchaseId
                   }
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
    "Hibernate ORM 7.4.5.Final uses CamelCaseToUnderscoresNamingStrategy by default, including for explicitly specified unquoted table, column, and join-column names; therefore physical names such as Shop_Carriers, Client_Id, and Company_Ref are used.",
    "ShopClient has no explicit table name, so its JPA entity name Client determines the default table name Client.",
    "The implicit many-to-one join column for ShopShipment.Carrier is Carrier_CarrierId logically, which the physical naming strategy renders as Carrier_Carrier_Id.",
    "Because EF Core data annotations alone cannot configure string conversion for an enum property, ShopPurchase.State is mapped as a string column; FindPurchasesInState converts the PurchaseState parameter to its constant name for comparison.",
    "Additional scalar FK properties were introduced in ShopShipment so EF Core can map the existing foreign-key columns with attributes; the original navigation property names Carrier and Purchase are retained.",
    "The JPA IdClass ShopPurchase.Key is not needed by EF Core and was omitted; the composite key is declared with PrimaryKey."
  ]
}
```