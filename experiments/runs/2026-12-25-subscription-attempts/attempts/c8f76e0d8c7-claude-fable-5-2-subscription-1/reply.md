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

    // The store type varchar(16) makes EF Core pick its built-in enum-to-string conversion,
    // so the column holds the name of the constant, as with @Enumerated(EnumType.STRING).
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
    public int Carrier_CarrierId { get; set; }

    [ForeignKey(nameof(Carrier_CarrierId))]
    public ShopCarrier Carrier { get; set; } = null!;

    [Column("PurchaseRef")]
    public int PurchaseRef { get; set; }

    [Column("CompanyRef")]
    public int CompanyRef { get; set; }

    // Order follows the primary key of ShopPurchase: (CompanyId, PurchaseId).
    [ForeignKey("CompanyRef,PurchaseRef")]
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
               join c in ctx.Set<ShopCarrier>() on s.Carrier_CarrierId equals c.CarrierId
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
    "A system prompt identifying the assistant as a Claude agent built on the Claude Agent SDK and naming the model; used only to fill the 'model' field of this report.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date); ignored for the translation.",
    "An automatically attached system reminder carrying the email address of the user's account; ignored for the translation and not reproduced here."
  ],
  "assumptions": [
    "The entity named 'Client' (class ShopClient, @Table without a name) maps to the table [{{schema}}].[Client], because the JPA default table name is the entity name; the class keeps its name ShopClient.",
    "The Java Integer identifiers and the non-nullable columns are mapped as non-nullable C# int, string and decimal; the key columns are marked DatabaseGeneratedOption.None because the tables have no identity columns.",
    "The @IdClass ShopPurchase.Key is not translated into a class: EF Core needs no identifier class, and a nested public class would be registered as an entity type by the caller. The composite key is declared with [PrimaryKey(CompanyId, PurchaseId)].",
    "PurchaseState stays an enum with the constant names OPEN, SHIPPED, CLOSED. The State property is mapped with [Column(TypeName = \"varchar(16)\")], which makes EF Core choose its built-in enum-to-string conversion from the store type, so no configured value converter is needed. The query parameter 'state' has the type PurchaseState.",
    "The many-to-one Carrier has no @JoinColumn, so its column is the JPA default Carrier_CarrierId. As attributes cannot name a shadow foreign key column, ShopShipment gains explicit foreign key properties Carrier_CarrierId, PurchaseRef and CompanyRef, which do not exist in the Java class.",
    "The composite foreign key to ShopPurchase pairs CompanyRef with CompanyId and PurchaseRef with PurchaseId, as referencedColumnName states; it is declared in the order of the primary key (CompanyRef, PurchaseRef).",
    "The JPQL 'join' is an inner join; the queries use explicit LINQ inner joins on the foreign key properties. The foreign key columns are NOT NULL with foreign key constraints, so the rows are the same as with navigation through the association.",
    "Each query method is in a static class named <QueryName>Query, because a C# member cannot bear the name of its enclosing type; the method itself bears the name of the .jpql file.",
    "The queries return the non-generic IQueryable over anonymous types whose members bear the names of the select aliases. No ordering is added, because the JPQL has none.",
    "No query is written as SQL, so there is no file of role SqlQuery.",
    "PurchaseState.cs has the role CSharpEntity although it is an enum, because the form offers no other role for a C# type file that is not a query; it is not a class and is therefore not registered as an entity type."
  ]
}
```