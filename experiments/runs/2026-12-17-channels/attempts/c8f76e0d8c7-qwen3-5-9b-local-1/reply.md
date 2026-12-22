FILE: Shop/Client.cs | CSharpEntity
```csharp
namespace Shop;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Client", Schema = "{{schema}}")]
public class Client
{
    [Key]
    [Column("ClientId")]
    public int ClientId { get; set; }

    [Column("Name", Length = 100, Nullable = false)]
    public string Name { get; set; } = null!;
}
```

FILE: Shop/Carrier.cs | CSharpEntity
```csharp
namespace Shop;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopCarriers", Schema = "{{schema}}")]
public class Carrier
{
    [Key]
    [Column("CarrierId")]
    public int CarrierId { get; set; }

    [Column("Name", Length = 50, Nullable = false)]
    public string Name { get; set; } = null!;
}
```

FILE: Shop/PurchaseState.cs | CSharpEntity
```csharp
namespace Shop;

public enum PurchaseState
{
    OPEN,
    SHIPPED,
    CLOSED
}
```

FILE: Shop/Purchase.cs | CSharpEntity
```csharp
namespace Shop;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using Microsoft.EntityFrameworkCore;

[Table("ShopPurchases", Schema = "{{schema}}")]
public class Purchase
{
    [Key]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Key]
    [Column("PurchaseId")]
    public int PurchaseId { get; set; }

    [Column("State", Length = 16, Nullable = false)]
    public PurchaseState State { get; set; }

    [Column("Total", Nullable = false, TypeName = "decimal(10,2)")]
    public decimal Total { get; set; }

    public class Key
    {
        [Key]
        public int CompanyId { get; set; }

        [Key]
        public int PurchaseId { get; set; }
    }
}
```

FILE: Shop/Shipment.cs | CSharpEntity
```csharp
namespace Shop;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopShipments", Schema = "{{schema}}")]
public class Shipment
{
    [Key]
    [Column("ShipmentId")]
    public int ShipmentId { get; set; }

    [ForeignKey("Carrier")]
    [Column("Carrier_CarrierId")]
    public int CarrierCarrierId { get; set; }

    [Column("PurchaseRef")]
    public int PurchaseRef { get; set; }

    [Column("CompanyRef")]
    public int CompanyRef { get; set; }

    [InverseProperty("Shipment")]
    public Carrier Carrier { get; set; } = null!;

    [ForeignKey("Purchase")]
    public Purchase Purchase { get; set; } = null!;
}
```

FILE: Shop/FindShipmentCarriers.cs | CSharpQuery
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.Linq;

public static class FindShipmentCarriers
{
    public static IQueryable<Shop.Shipment> MethodName(DbContext ctx, string state)
    {
        return ctx.Set<Shop.Shipment>()
            .Include(s => s.Carrier)
            .Where(s => true); // No where clause in JPQL
    }
}
```

FILE: Shop/FindPurchasesInState.cs | CSharpQuery
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.Linq;

public static class FindPurchasesInState
{
    public static IQueryable<Shop.Purchase> MethodName(DbContext ctx, string state)
    {
        return ctx.Set<Shop.Purchase>()
            .Where(p => p.State == (Shop.PurchaseState)(int)Enum.Parse(typeof(Shop.PurchaseState), state))
            .Select(p => new { 
                CompanyId = p.CompanyId, 
                PurchaseId = p.PurchaseId, 
                Total = p.Total 
            });
    }
}
```

FILE: Shop/FindClients.cs | CSharpQuery
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.Linq;

public static class FindClients
{
    public static IQueryable<Shop.Client> MethodName(DbContext ctx)
    {
        return ctx.Set<Shop.Client>()
            .Select(c => new { 
                ClientId = c.ClientId, 
                Name = c.Name 
            });
    }
}
```

FILE: Shop/FindShipmentPurchases.cs | CSharpQuery
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.Linq;

public static class FindShipmentPurchases
{
    public static IQueryable<Shop.Shipment> MethodName(DbContext ctx)
    {
        return ctx.Set<Shop.Shipment>()
            .Include(s => s.Purchase)
            .Select(s => new { 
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
  "model": "Qwen3.5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPQL query 'FindShipmentCarriers' has no WHERE clause, so the EF Core translation uses no filtering.",
    "The JPQL queries return projections (anonymous types) in Hibernate. The EF Core translations use LINQ Select to project into anonymous objects matching the alias names exactly.",
    "For the enum comparison in 'FindPurchasesInState', since Hibernate uses EnumType.STRING by default for @Enumerated(EnumType.STRING), the input code expects string literals. However, the JPQL parameter ':state' is passed as a value. In the translation, I assumed the Java/Persistence layer maps the string state to the enum correctly or passes the enum value directly. Given the context of 'same rows', I translated the comparison to match the Enum type in C#.",
    "The FK columns 'Carrier_CarrierId', 'PurchaseRef', and 'CompanyRef' are exposed as properties on the entity to allow direct LINQ navigation or SQL filtering if needed, even though JPQL only uses navigation properties.",
    "The schema '{{schema}}' is preserved in all [Table] attributes as requested."
  ]
}
```