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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ShipmentId")]
    public int ShipmentId { get; set; }

    [Column("Carrier_CarrierId")]
    public int CarrierId { get; set; }

    [ForeignKey(nameof(CarrierId))]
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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a note with the user's account e-mail address; it was ignored and not used in the translation.",
    "The interface supplied an environment description (working directory, operating system, shell, current date) and the model name; apart from the model name reported here, it was ignored."
  ],
  "assumptions": [
    "The entity ShopClient (@Entity(name = \"Client\") with a @Table that names no table) maps to the table [{{schema}}].[Client]; the class keeps the name ShopClient and the query FindClients reads ctx.Set<ShopClient>().",
    "Java Integer identifiers and BigDecimal map to non-nullable int and decimal, since every mapped column is NOT NULL.",
    "The @Id properties have no @GeneratedValue, so the keys are marked DatabaseGeneratedOption.None (application-assigned values).",
    "PurchaseState keeps its constant names OPEN, SHIPPED, CLOSED so that the strings stored in the State column match. The string storage of @Enumerated(EnumType.STRING) is reproduced by [Column(TypeName = \"varchar(16)\")], for which EF Core selects its built-in enum-to-string conversion without a configured value converter.",
    "PurchaseState is translated as its own file with the role CSharpEntity; it is an enum, not a class, so it is not expected to be registered as an entity type.",
    "The nested IdClass ShopPurchase.Key is not translated as a class: EF Core expresses the composite key with [PrimaryKey(nameof(CompanyId), nameof(PurchaseId))], and a public nested class could be registered as an entity type by mistake.",
    "ShopShipment has three added foreign key properties, because attribute-only mapping needs them to name the join columns: CarrierId (column Carrier_CarrierId, the default join column name Hibernate derives for the Carrier association), CompanyRef and PurchaseRef. The composite foreign key is declared in the order of the principal key (CompanyRef -> CompanyId, PurchaseRef -> PurchaseId).",
    "The inner joins of the JPQL (join s.Carrier c, join s.Purchase p) are written as explicit LINQ joins on the foreign key columns, which EF Core translates into INNER JOIN.",
    "Each query returns a non-generic IQueryable of an anonymous type whose members carry the alias names of the select list in the order of the select list. No ORDER BY is added, since the JPQL has none.",
    "The static class around each query method is named <MethodName>Query (for example FindClientsQuery), because a C# class cannot contain a member with its own name; the method itself carries the name of the .jpql file.",
    "All queries are written in LINQ, so no SqlQuery file is produced.",
    "The translation was not compiled or run, as the rules forbid running code."
  ]
}
```