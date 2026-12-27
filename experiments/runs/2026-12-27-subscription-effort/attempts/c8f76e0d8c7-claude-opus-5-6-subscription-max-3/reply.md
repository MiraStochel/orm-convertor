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

FILE: ShopPurchase.cs | CSharpEntity
```csharp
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
    [Column("ShipmentId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ShipmentId { get; set; }

    [Column("Carrier_CarrierId")]
    public int CarrierId { get; set; }

    [ForeignKey(nameof(CarrierId))]
    public ShopCarrier Carrier { get; set; } = null!;

    [Column("CompanyRef")]
    public int CompanyRef { get; set; }

    [Column("PurchaseRef")]
    public int PurchaseRef { get; set; }

    [ForeignKey(nameof(CompanyRef) + "," + nameof(PurchaseRef))]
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
            .Select(s => new
            {
                ShipmentId = s.ShipmentId,
                CarrierName = s.Carrier.Name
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
        return ctx.Set<ShopPurchase>()
            .Where(p => p.State == state)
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
            .Select(s => new
            {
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface (Claude Code / Claude Agent SDK) attached a saved fact about the user, the e-mail address of the account. It was ignored.",
    "The system prompt of the interface supplied details of the environment (working directory, platform, shell, operating system, date, model name) and general instructions. Only the model name was used, for this report."
  ],
  "assumptions": [
    "ShopClient maps the table Client: its @Table names only the schema, so Hibernate takes the table name from the entity name, Client.",
    "ShopShipment.Carrier has no @JoinColumn, so its column is Hibernate's default, Carrier_CarrierId. EF Core would not derive that name by convention, so the column is mapped explicitly.",
    "ShopShipment has three properties that the input does not have, CarrierId, CompanyRef and PurchaseRef. They hold the foreign key columns that the input declares only on the associations.",
    "The foreign key of ShopShipment.Purchase lists CompanyRef before PurchaseRef, the reverse of the input: EF Core pairs foreign key and key (CompanyId, PurchaseId) by position, while the input pairs them by referencedColumnName.",
    "The nested class ShopPurchase.Key is left out: [PrimaryKey] takes the place of @IdClass, and a public class in an entity file could be registered as an entity type.",
    "PurchaseState is stored by the name of its constant. The column type varchar(16) makes EF Core choose its built-in enum-to-string conversion, so the constants keep their Java spelling.",
    "PurchaseState.cs has the role CSharpEntity because it belongs to the domain; it is an enum, not a class, and is therefore not registered as an entity type.",
    "The keys have no @GeneratedValue and their columns no IDENTITY, so they are marked DatabaseGeneratedOption.None.",
    "The private Java fields became public properties. Integer became int and BigDecimal became decimal, both non-nullable, because every column is NOT NULL.",
    "Each query class carries the name of its query with the suffix Query, because C# does not allow a method to have the name of its enclosing class.",
    "The joins of the JPQL are written as navigations. Both relationships are required, so EF Core translates them to inner joins, as the JPQL does.",
    "No query of the input has an order by clause, so the translation defines no order of the rows either."
  ]
}
```