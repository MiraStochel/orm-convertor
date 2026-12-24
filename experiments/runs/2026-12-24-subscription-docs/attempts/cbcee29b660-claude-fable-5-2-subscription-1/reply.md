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

    [Column("PurchaseRef")]
    public int PurchaseRef { get; set; }

    [Column("CompanyRef")]
    public int CompanyRef { get; set; }

    [ForeignKey("CarrierId")]
    public ShopCarrier Carrier { get; set; } = null!;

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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder holding the user's e-mail address; it was ignored and is not repeated here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); it was ignored except for the model name, which fills the \"model\" field of this report."
  ],
  "assumptions": [
    "ShopClient is declared @Entity(name = \"Client\") with a @Table that gives only the schema, so its table name is the entity name: [{{schema}}].[Client].",
    "ShopShipment.Carrier has no @JoinColumn, so its column is the JPA default <attribute>_<referenced key column> = Carrier_CarrierId, as the DDL confirms.",
    "The scalar foreign key properties CarrierId (column Carrier_CarrierId), PurchaseRef and CompanyRef were added to ShopShipment, because an attribute-only mapping needs them to carry the column names; they are not in the Java input.",
    "JPA pairs the composite foreign key by referencedColumnName (PurchaseRef->PurchaseId, CompanyRef->CompanyId), while EF Core pairs foreign key properties with principal key properties by position. The attribute is therefore [ForeignKey(\"CompanyRef, PurchaseRef\")], in the order of [PrimaryKey(CompanyId, PurchaseId)], not in the order of the @JoinColumns list.",
    "The nested IdClass ShopPurchase.Key has no counterpart in EF Core and was left out; [PrimaryKey(nameof(CompanyId), nameof(PurchaseId))] replaces it. A public nested class would also have been registered as an entity type by the caller.",
    "@Enumerated(EnumType.STRING) is mapped by declaring the column type varchar(16) on the enum property, which makes EF Core apply its built-in enum-to-string conversion without any configured converter. The enum constants keep the Java names OPEN, SHIPPED and CLOSED so the stored strings match.",
    "The parameter state of FindPurchasesInState is of type PurchaseState.",
    "The identifiers have no @GeneratedValue, so the key properties carry DatabaseGeneratedOption.None.",
    "Java Integer on key columns is mapped to non-nullable int, and BigDecimal with precision 10 and scale 2 to decimal with column type decimal(10,2).",
    "Both many-to-one associations are optional = false with NOT NULL foreign key columns, so they are required navigations and EF Core emits INNER JOIN, matching the JPQL inner joins.",
    "The static class around each query method is named <MethodName>Query, because a C# class cannot contain a member with its own name; the method carries the name of the .jpql file.",
    "The JPQL has no ORDER BY, so none was added; row order is unspecified on both sides.",
    "All queries are written in LINQ and return non-generic IQueryable over anonymous types whose members are named after the select aliases; no SqlQuery file was needed.",
    "PurchaseState.cs is given the role CSharpEntity because it is domain code needed by the entities and no other role fits; it is an enum, not a class, so it is not registered as an entity type."
  ]
}
```