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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [Column("PurchaseId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int PurchaseId { get; set; }

    [Required]
    [MaxLength(16)]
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

    [Column("PurchaseRef")]
    public int PurchaseRef { get; set; }

    [Column("CompanyRef")]
    public int CompanyRef { get; set; }

    [Required]
    [ForeignKey(nameof(CarrierId))]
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
        return from s in ctx.Set<ShopShipment>()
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
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPurchasesInStateQuery
{
    public static IQueryable FindPurchasesInState(DbContext ctx, PurchaseState state)
    {
        return from p in ctx.Set<ShopPurchase>()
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
                   on new { C = s.CompanyRef, P = s.PurchaseRef }
                   equals new { C = p.CompanyId, P = p.PurchaseId }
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
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder containing the user's account email address (not reproduced here, as it is private); it was ignored and not used in the translation.",
    "The interface supplied an environment description (working directory, platform, OS version, shell, current date, model name); it was ignored apart from identifying the model name for this report."
  ],
  "assumptions": [
    "The entity ShopClient has no table name in @Table, so Hibernate takes the table name from the entity name 'Client'; it is mapped to [{{schema}}].[Client].",
    "The ManyToOne ShopShipment.Carrier has no @JoinColumn, so Hibernate's default join column is 'Carrier_CarrierId'. It is mapped through an added FK property CarrierId with [Column(\"Carrier_CarrierId\")].",
    "The composite join columns of ShopShipment.Purchase are mapped through the added FK properties CompanyRef and PurchaseRef. They are listed in the order of the principal key (CompanyId, PurchaseId): CompanyRef matches CompanyId and PurchaseRef matches PurchaseId, as the referencedColumnName attributes give.",
    "@Enumerated(EnumType.STRING) is translated by giving the enum property a string column type (varchar(16)); EF Core then applies its built-in enum-to-string conversion, which stores the constant names OPEN, SHIPPED and CLOSED.",
    "PurchaseState is placed in its own file of role CSharpEntity as a public enum; it is not a class, so it is not registered as an entity type.",
    "The parameter 'state' of FindPurchasesInState is typed as the enum PurchaseState; the caller passes the constant matching the given name.",
    "Key columns are marked [DatabaseGenerated(DatabaseGeneratedOption.None)], because the DDL declares no IDENTITY and Hibernate assigns the ids itself.",
    "The Java Integer and BigDecimal fields map to C# int and decimal; all their columns are NOT NULL.",
    "The JPQL 'join' clauses are translated as explicit LINQ inner joins on the foreign-key columns. The relationships are required and backed by FK constraints, so these return the same rows as Hibernate's inner joins.",
    "Each query method sits in a static class named <QueryName>Query, because a C# member cannot have the same name as its enclosing type. The methods return a non-generic IQueryable of anonymous types whose member names match the JPQL aliases.",
    "No query needed raw SQL, so there are no SqlQuery files."
  ]
}
```