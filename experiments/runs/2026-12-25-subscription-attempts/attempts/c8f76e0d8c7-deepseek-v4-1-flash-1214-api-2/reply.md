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
    [Column("CompanyId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [Column("PurchaseId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ShipmentId")]
    public int ShipmentId { get; set; }

    [Column("Carrier_CarrierId")]
    public int CarrierCarrierId { get; set; }

    [ForeignKey(nameof(CarrierCarrierId))]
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
        return
            from s in ctx.Set<ShopShipment>()
            join c in ctx.Set<ShopCarrier>()
                on s.CarrierCarrierId equals c.CarrierId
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
                p.CompanyId,
                p.PurchaseId,
                p.Total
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
                c.ClientId,
                c.Name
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
        return
            from s in ctx.Set<ShopShipment>()
            join p in ctx.Set<ShopPurchase>()
                on new { CompanyId = s.CompanyRef, PurchaseId = s.PurchaseRef }
                equals new { p.CompanyId, p.PurchaseId }
            select new
            {
                ShipmentId = s.ShipmentId,
                p.CompanyId,
                p.PurchaseId,
                p.Total
            };
    }
}
```

REPORT:
```json
{
  "model": "OpenAI GPT-5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The placeholder {{schema}} is retained literally in every Table schema annotation for replacement by the caller.",
    "Hibernate's @Enumerated(EnumType.STRING) mapping is represented by mapping ShopPurchase.State as a string to varchar(16); the query converts the PurchaseState argument to its exact enum member name before comparing.",
    "Scalar foreign-key properties CarrierCarrierId, CompanyRef, and PurchaseRef were added to ShopShipment so the existing Carrier_CarrierId, CompanyRef, and PurchaseRef columns and relationships can be configured with attributes alone.",
    "The JPA @IdClass helper ShopPurchase.Key was omitted because EF Core represents the composite primary key directly with [PrimaryKey].",
    "Non-nullable SQL columns are represented by non-nullable C# value types or non-nullable reference properties with [Required] where applicable.",
    "All joins were translated as explicit inner LINQ joins, matching JPQL inner join semantics; no raw SQL was required."
  ]
}
```