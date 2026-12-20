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
    [Column("Name", TypeName = "nvarchar(100)")]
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
    [Column("Name", TypeName = "nvarchar(50)")]
    public string Name { get; set; } = null!;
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

    // Stored as the name of the PurchaseState constant (EnumType.STRING).
    [Required]
    [MaxLength(16)]
    [Column("State", TypeName = "varchar(16)")]
    public string State { get; set; } = null!;

    [NotMapped]
    public PurchaseState StateValue
    {
        get => Enum.Parse<PurchaseState>(State);
        set => State = value.ToString();
    }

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
        string stateName = state.ToString();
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
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a 'userEmail' context entry with the user's email address. It was ignored, and its value is not repeated here because it is private.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, date). It was ignored for the translation."
  ],
  "assumptions": [
    "ShopClient has @Entity(name = \"Client\") and a @Table without a name, so Hibernate uses the table 'Client'. It is mapped with [Table(\"Client\", Schema = \"{{schema}}\")] and keeps the class name ShopClient.",
    "The JPQL entity name 'Client' in FindClients refers to ShopClient, so the query uses ctx.Set<ShopClient>().",
    "EF Core has no data annotation that converts an enum to a string, and fluent configuration is not allowed. ShopPurchase.State is therefore a mapped string property on the varchar(16) column 'State' that holds the constant name, as EnumType.STRING does.",
    "ShopPurchase also has a [NotMapped] convenience property StateValue of type PurchaseState. It is not used in any query.",
    "FindPurchasesInState takes 'state' as a PurchaseState value and compares the column with state.ToString(), which is the name of the constant.",
    "The Java nested IdClass ShopPurchase.Key is replaced by [PrimaryKey(nameof(CompanyId), nameof(PurchaseId))]. No nested public class is emitted, so the caller cannot register it as an entity type by mistake.",
    "The Hibernate default join column for ShopShipment.Carrier is 'Carrier_CarrierId'. It is mapped through an explicit FK property CarrierId with [Column(\"Carrier_CarrierId\")].",
    "The Purchase join columns are mapped through the FK properties CompanyRef and PurchaseRef. They are listed in the order of the principal key (CompanyId, PurchaseId) in [ForeignKey(\"CompanyRef, PurchaseRef\")].",
    "All key and FK columns are NOT NULL, so the Java Integer fields become non-nullable int. BigDecimal becomes decimal with column type decimal(10,2).",
    "Keys are not database-generated, so [DatabaseGenerated(None)] is set on the key properties. This does not affect queries.",
    "The navigations are non-nullable and their FK properties are non-nullable (optional = false), so EF Core makes them required relationships and translates 'join' as an INNER JOIN, the same as the JPQL inner join.",
    "Projections are anonymous types whose member names equal the JPQL aliases. The methods therefore return the non-generic IQueryable.",
    "Each query class is named <QueryName>Query, because C# does not allow a member to have the same name as its enclosing class.",
    "No query has an ORDER BY, so row order is assumed not to matter for the comparison."
  ]
}
```