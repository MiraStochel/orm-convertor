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

    // Stored as the name of the constant (EnumType.STRING): the string store type
    // makes EF Core select its built-in enum-to-string conversion.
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

    [Column("CompanyRef")]
    public int CompanyRef { get; set; }

    [Column("PurchaseRef")]
    public int PurchaseRef { get; set; }

    // The order follows the primary key of ShopPurchase (CompanyId, PurchaseId):
    // CompanyRef -> CompanyId, PurchaseRef -> PurchaseId.
    [ForeignKey("CompanyRef, PurchaseRef")]
    public ShopPurchase Purchase { get; set; } = null!;
}
```

FILE: FindShipmentCarriers.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindShipmentCarriersQuery
{
    public static IQueryable FindShipmentCarriers(DbContext ctx)
    {
        return
            from s in ctx.Set<ShopShipment>()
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
using System.Linq;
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
using System.Linq;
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
using System.Linq;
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
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system prompt supplied by the interface with environment information (working directory, platform, shell, OS version, current date, model name). Ignored, except for the model name reported above.",
    "A reminder attached automatically by the interface containing the e-mail address of the user's account. Ignored and not used in the translation."
  ],
  "assumptions": [
    "The entity ShopClient (JPA entity name 'Client', no table name in @Table) maps to the table [{{schema}}].[Client], because the default table name comes from the entity name; the C# class keeps the name ShopClient.",
    "The association ShopShipment.Carrier has no @JoinColumn, so its column is Hibernate's default 'Carrier_CarrierId', which matches the DDL. EF Core cannot name a shadow foreign-key column through attributes, so the foreign-key property CarrierId with [Column(\"Carrier_CarrierId\")] was added to ShopShipment.",
    "The foreign-key properties CompanyRef and PurchaseRef were added to ShopShipment for the composite association Purchase. They are listed in [ForeignKey] in the order of the primary key of ShopPurchase (CompanyId, PurchaseId), so that CompanyRef pairs with CompanyId and PurchaseRef with PurchaseId, as the referencedColumnName values of the input say.",
    "The nested IdClass ShopPurchase.Key is not translated into a class: EF Core needs no id class, and a public nested class would be registered as an entity type by the caller. The composite key is declared with [PrimaryKey(nameof(CompanyId), nameof(PurchaseId))].",
    "PurchaseState is translated as a C# enum with the same constant names (OPEN, SHIPPED, CLOSED), in a file of role CSharpEntity because it holds no entity class and no query. The column State is mapped with [Column(TypeName = \"varchar(16)\")], which makes EF Core apply its built-in enum-to-string conversion without a configured value converter, so the stored value is the name of the constant, as with EnumType.STRING.",
    "The parameter 'state' of FindPurchasesInState has the type PurchaseState; the caller is assumed to turn the name of the constant into the enum value (for example with Enum.Parse).",
    "Java Integer identifiers and BigDecimal are translated to non-nullable int and decimal, because all columns are NOT NULL. The keys carry DatabaseGeneratedOption.None, because the input has no @GeneratedValue and the columns are not identity columns.",
    "Each query method is named after its .jpql file and placed in a static class named <MethodName>Query, because a C# member cannot carry the name of its enclosing type.",
    "All queries are written in LINQ and return the non-generic IQueryable over an anonymous type whose members carry the alias names of the select list; no SQL file is needed.",
    "The JPQL inner joins are written as explicit LINQ joins on the foreign-key columns, which EF Core translates to INNER JOIN, the same join Hibernate generates.",
    "No query has an ORDER BY, so the order of the rows is undefined on both sides and the comparison is assumed not to depend on it."
  ]
}
```