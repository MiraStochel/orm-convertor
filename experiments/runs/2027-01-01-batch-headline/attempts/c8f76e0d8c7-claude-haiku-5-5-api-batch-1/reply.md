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

    [NotMapped]
    public PurchaseState State
    {
        get => Enum.Parse<PurchaseState>(StateName);
        set => StateName = value.ToString();
    }

    [Required]
    [MaxLength(16)]
    [Column("State", TypeName = "varchar(16)")]
    public string StateName { get; set; } = null!;

    [Column("Total", TypeName = "decimal(10, 2)")]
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
    public int Carrier_CarrierId { get; set; }

    [ForeignKey(nameof(Carrier_CarrierId))]
    public ShopCarrier Carrier { get; set; } = null!;

    [Column("PurchaseRef")]
    public int PurchaseRef { get; set; }

    [Column("CompanyRef")]
    public int CompanyRef { get; set; }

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
            .Join(
                ctx.Set<ShopCarrier>(),
                s => s.Carrier_CarrierId,
                c => c.CarrierId,
                (s, c) => new
                {
                    ShipmentId = s.ShipmentId,
                    CarrierName = c.Name
                });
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
        return ctx.Set<ShopShipment>()
            .Join(
                ctx.Set<ShopPurchase>(),
                s => new { CompanyId = s.CompanyRef, PurchaseId = s.PurchaseRef },
                p => new { CompanyId = p.CompanyId, PurchaseId = p.PurchaseId },
                (s, p) => new
                {
                    ShipmentId = s.ShipmentId,
                    CompanyId = p.CompanyId,
                    PurchaseId = p.PurchaseId,
                    Total = p.Total
                });
    }
}
```

REPORT:

```json
{
  "model": "Claude, large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity Framework Core has no attribute-based enum-to-string mapping. The Java enum PurchaseState stored as VARCHAR(16) is therefore mapped through a mapped string property StateName (column State, varchar(16)), and the enum is exposed as a [NotMapped] property State that converts to and from the string. The query compares StateName with the constant name of the enum value passed in.",
    "The PurchaseState enum is emitted as a CSharpEntity file. It is not a class, so the caller does not register it as an entity type.",
    "The nested Java class ShopPurchase.Key (the @IdClass) is not translated into a C# class, because any public nested class would be registered as an entity type. The composite key is expressed with [PrimaryKey(CompanyId, PurchaseId)] on ShopPurchase, which is the order of the Java key.",
    "Key properties are marked DatabaseGenerated None, because the tables declare no IDENTITY column and the translation never inserts rows.",
    "The Java entity name 'Client' used in JPQL has no counterpart in EF Core. The class keeps the name ShopClient, and the query uses ctx.Set<ShopClient>().",
    "Queries return non-generic IQueryable whose elements are anonymous types, with member names equal to the JPQL select aliases. The non-generic return type is used because an anonymous type cannot be named in a signature.",
    "The Java joins (join s.Carrier c, join s.Purchase p) are translated as LINQ inner joins on the foreign key columns. The FK columns are non-nullable, so this matches Hibernate's inner join. The composite join uses anonymous key types with identical member names on both sides.",
    "The FK property Carrier_CarrierId is named after the column, which is also the default Hibernate join column name for the Carrier association. The composite FK to ShopPurchase is declared as [ForeignKey(\"CompanyRef,PurchaseRef\")] in the order of the principal key (CompanyId, PurchaseId), which pairs CompanyRef with CompanyId and PurchaseRef with PurchaseId, as the Java JoinColumns do.",
    "Total is mapped to decimal(10, 2), matching the DECIMAL(10,2) column and Java precision 10, scale 2.",
    "Navigation properties are declared non-nullable with the null-forgiving initializer, and string properties likewise, so that the entity files compile under nullable reference types.",
    "The queries have no ordering, as in the JPQL, so rows are compared as multisets.",
    "No SqlQuery file is produced, because all four queries are written in LINQ.",
    "The {{schema}} placeholder is written literally in every Table attribute, as the rules require."
  ]
}
```