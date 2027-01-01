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

    [ForeignKey(nameof(Carrier_CarrierId))]
    public ShopCarrier Carrier { get; set; } = null!;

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
  "model": "Claude, by Anthropic (exact version not known to me with certainty)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The enum PurchaseState is kept as a file of role CSharpEntity; it is not a class, so the caller does not register it as an entity.",
    "Entity Framework Core maps enums to int by default and no value converter is allowed, so ShopPurchase.State is a string property mapped to varchar(16) (MaxLength 16, Required), and not the enum. The stored values are the constant names OPEN, SHIPPED and CLOSED, as Hibernate's EnumType.STRING stores them.",
    "The query parameter state keeps the type PurchaseState; the query converts it with ToString() to the constant name and compares it with the string column. The method takes the enum value, not a string.",
    "The composite key of ShopPurchase is declared with the PrimaryKey attribute in the order CompanyId, PurchaseId, matching the @IdClass of the input.",
    "The nested Key class of ShopPurchase.java (the IdClass) is not translated: it is not needed by Entity Framework Core, and as a public class it would be registered as an entity type without a key.",
    "Hibernate's implicit join columns are made explicit as scalar properties: Carrier_CarrierId, PurchaseRef and CompanyRef, typed int and not nullable, because the database has these columns and the required relationships need them.",
    "The composite foreign key of the Purchase navigation is declared with the ForeignKey attribute taking one string with the comma-separated names CompanyRef,PurchaseRef, in the order of the principal key (CompanyId, PurchaseId). CompanyRef references CompanyId and PurchaseRef references PurchaseId, as the @JoinColumns of the input say.",
    "No inverse navigations (collections) are added to ShopCarrier or ShopPurchase; the input declares none.",
    "Integer keys are marked DatabaseGenerated None, because the input has no @GeneratedValue and the database columns are plain INT NOT NULL without identity.",
    "The Hibernate entity name Client is kept as the table name of ShopClient; the class name ShopClient is kept as in the input.",
    "The tables are mapped with the placeholder {{schema}} in every Table attribute, as the rules require.",
    "Each query class is named <MethodName>Query, because a member cannot have the name of its enclosing class in C#; the method name is the name of the JPQL file.",
    "The query methods return the non-generic IQueryable, since each returns a projection with an anonymous type.",
    "The join s.Carrier and the join s.Purchase are translated as navigation access; with required, non-null foreign keys, Entity Framework Core produces inner joins, as Hibernate does for these joins.",
    "The decimal(10,2) type of Total is declared with TypeName, and the other columns are declared with Column, MaxLength and Required, matching the lengths and nullability of the database.",
    "The JPQL has no ORDER BY, so the order of the rows is unspecified in both Hibernate and Entity Framework Core; the comparison is assumed to be order-insensitive.",
    "No SQL query file is needed, because every query is written in LINQ.",
    "The entity files carry their own using directives; the query files carry only using Microsoft.EntityFrameworkCore, since they use only DbContext."
  ]
}
```