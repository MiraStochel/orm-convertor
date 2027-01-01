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
    public string StateName { get; set; } = null!;

    [NotMapped]
    public PurchaseState State
    {
        get => Enum.Parse<PurchaseState>(StateName);
        set => StateName = value.ToString();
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ShipmentId")]
    public int ShipmentId { get; set; }

    [Column("Carrier_CarrierId")]
    public int Carrier_CarrierId { get; set; }

    [Column("PurchaseRef")]
    public int PurchaseRef { get; set; }

    [Column("CompanyRef")]
    public int CompanyRef { get; set; }

    [Required]
    [ForeignKey(nameof(Carrier_CarrierId))]
    public ShopCarrier Carrier { get; set; } = null!;

    [Required]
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
            .Select(s => new { ShipmentId = s.ShipmentId, CarrierName = s.Carrier.Name });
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
            .Select(p => new { CompanyId = p.CompanyId, PurchaseId = p.PurchaseId, Total = p.Total });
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
            .Select(c => new { ClientId = c.ClientId, Name = c.Name });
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
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Enum PurchaseState is stored as the text of its constant name in the VARCHAR(16) column State. Entity Framework Core has no attribute-based value converter, and the caller adds none, so ShopPurchase maps the column through a string property StateName, and the enum property State is marked NotMapped with a getter and setter that convert between the two.",
    "FindPurchasesInState converts its PurchaseState parameter with ToString() outside the lambda, so the comparison is a parameter of the constant name, matching the stored text the way the JPQL enum comparison does.",
    "Every query returns a projection, so each method returns the non-generic IQueryable with an anonymous type per element. No DTO classes were added, because any public class in an entity file would be registered as an entity type.",
    "Query classes are named with the suffix Query (for example FindClientsQuery) because C# does not allow a member to have the name of its enclosing type.",
    "The JPQL entity name Client maps to the class ShopClient, whose table is Client, because the input's @Entity(name = \"Client\") gives the table the name Client when no table name is given.",
    "ShopCarrier, ShopPurchase and ShopShipment use their class names as entity names, as the input does by default.",
    "The integer keys are declared DatabaseGeneratedOption.None because the input has no @GeneratedValue and the tables have no IDENTITY columns.",
    "The Java nested class ShopPurchase.Key is not translated, because the composite key is declared with [PrimaryKey] on ShopPurchase and no IdClass exists in Entity Framework Core.",
    "The foreign key column Carrier_CarrierId is mapped to the scalar property Carrier_CarrierId, which the navigation Carrier uses through [ForeignKey]. The columns PurchaseRef and CompanyRef are mapped to scalar properties of the same names, and the navigation Purchase lists them in the order CompanyRef, PurchaseRef, matching the principal key order CompanyId, PurchaseId.",
    "The navigations Carrier and Purchase are required, following optional = false, so the joins are inner joins as in the JPQL join.",
    "Java Integer fields are translated to int, and String fields to string with non-null types initialized with null!, because all the columns are NOT NULL.",
    "The string column Name uses nvarchar with the length given by MaxLength; the column State uses varchar(16) through its TypeName; the column Total uses decimal(10,2) through its TypeName.",
    "The placeholder {{schema}} is written literally as the schema of every table, in the Table attributes."
  ]
}
```