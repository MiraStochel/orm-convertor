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

    // Stored as the name of the constant: the string store type makes EF Core
    // apply its built-in enum-to-string conversion.
    [Required]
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

    // The order of the foreign key properties follows the order of the primary key
    // of ShopPurchase (CompanyId, PurchaseId): CompanyRef -> CompanyId, PurchaseRef -> PurchaseId.
    [ForeignKey(nameof(CompanyRef) + "," + nameof(PurchaseRef))]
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
using System.Linq;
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
using System.Linq;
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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindShipmentPurchasesQuery
{
    public static IQueryable FindShipmentPurchases(DbContext ctx)
    {
        return from s in ctx.Set<ShopShipment>()
               join p in ctx.Set<ShopPurchase>()
                   on new { CompanyId = s.CompanyRef, PurchaseId = s.PurchaseRef }
                   equals new { p.CompanyId, p.PurchaseId }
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
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder with account context (the user's email address); it was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "The entity ShopClient has the JPA entity name 'Client' and no table name, so its table is [{{schema}}].[Client]; the C# class keeps the name ShopClient.",
    "The many-to-one ShopShipment.Carrier has no @JoinColumn, so its column is the JPA default 'Carrier_CarrierId' (property name, underscore, referenced key column), which matches the given table; it is mapped through an added foreign key property CarrierId with [Column(\"Carrier_CarrierId\")].",
    "The composite foreign key of ShopShipment.Purchase pairs PurchaseRef with PurchaseId and CompanyRef with CompanyId, as referencedColumnName states; in EF Core the foreign key properties are listed as CompanyRef, PurchaseRef to follow the primary key order (CompanyId, PurchaseId) declared by [PrimaryKey].",
    "The foreign key properties CarrierId, PurchaseRef and CompanyRef were added to ShopShipment because an attribute-only EF Core mapping needs CLR properties to carry the foreign key column names; the input has no such fields.",
    "The nested IdClass ShopPurchase.Key is not translated: EF Core expresses the composite key with [PrimaryKey], and a public nested class would be registered by the caller as an entity type without a key.",
    "PurchaseState is stored as the name of its constant (EnumType.STRING). The mapping relies on EF Core applying its built-in enum-to-string conversion when the column store type is a string type ([Column(TypeName = \"varchar(16)\")]); the constants keep their Java names OPEN, SHIPPED, CLOSED.",
    "The parameter 'state' of FindPurchasesInState has the type PurchaseState and is not null.",
    "Java Integer identifiers and BigDecimal are mapped to non-nullable int and decimal, because every column is NOT NULL.",
    "Keys are assigned by the application (no @GeneratedValue), hence DatabaseGeneratedOption.None.",
    "Each query class is named after the query with the suffix 'Query' (for example FindClientsQuery.FindClients), because C# forbids a member with the name of its enclosing type; the method names are the file names of the JPQL queries.",
    "The projections are anonymous types whose members carry the alias names of the select lists, and the methods return the non-generic IQueryable.",
    "The JPQL inner joins are written as explicit LINQ inner joins on the key columns, which return the same rows as the association joins.",
    "The queries have no ORDER BY, as in the JPQL, so the order of rows is not defined on either side.",
    "The query files state 'using System.Linq;' explicitly although the caller supplies it as an implicit using; the duplicate is harmless.",
    "No query is written as SQL, so there is no file of role SqlQuery."
  ]
}
```