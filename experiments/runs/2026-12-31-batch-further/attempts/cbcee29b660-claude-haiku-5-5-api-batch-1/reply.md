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
    public string Name { get; set; } = string.Empty;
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
    public string Name { get; set; } = string.Empty;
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
    public string State { get; set; } = string.Empty;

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

    [Column("CompanyRef")]
    public int CompanyRef { get; set; }

    [Column("PurchaseRef")]
    public int PurchaseRef { get; set; }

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
        string name = state.ToString();
        return ctx.Set<ShopPurchase>()
            .Where(p => p.State == name)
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
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The Java enum PurchaseState is stored in the column State as VARCHAR(16) through @Enumerated(STRING). Entity Framework Core needs a value converter for that, and the caller forbids converters, so ShopPurchase.State is a string property holding the constant name. The query compares it with state.ToString(), which yields the same names that Hibernate binds.",
    "PurchaseState is an enum in its own file, marked CSharpEntity. It is not a class, so the caller should not register it as an entity type.",
    "The Java nested class ShopPurchase.Key (the @IdClass) is not translated. Its role is taken over by the [PrimaryKey] attribute on ShopPurchase, which names CompanyId and PurchaseId in the order of the table's primary key.",
    "The foreign-key columns Carrier_CarrierId, CompanyRef and PurchaseRef, which Hibernate creates implicitly, are declared as explicit int properties, because attributes alone cannot create shadow properties. Their names match the column names of the table.",
    "The composite foreign key of ShopShipment.Purchase is declared with [ForeignKey(\"CompanyRef,PurchaseRef\")]. The order matches the order of the principal key (CompanyId, PurchaseId), and the Java @JoinColumns mapping pairs PurchaseRef with PurchaseId and CompanyRef with CompanyId, as the table constraint does.",
    "All ManyToOne associations are optional = false, so the foreign keys are non-nullable int and the navigations are required. EF Core then translates navigation access in the projections into INNER JOINs, as the JPQL implicit join `join s.X x` does.",
    "The integer primary keys have [DatabaseGenerated(DatabaseGeneratedOption.None)], so the model does not mark them as identity columns, matching the tables, which have no IDENTITY.",
    "Decimal Total is mapped to decimal(10,2) with TypeName, because data annotations have no precision attribute. State is mapped to varchar(16) with TypeName, to match the non-Unicode column type.",
    "The Java entity name \"Client\" is kept as the table name; the class keeps the name ShopClient. The JPQL entity name is not needed in C#, so the query uses ctx.Set<ShopClient>().",
    "Each query class is named <MethodName>Query, because a member cannot have the name of its enclosing type (C# error CS0542). The methods keep the names of the files.",
    "The projection methods return the non-generic IQueryable, since the anonymous element types cannot be named. IQueryable<T> converts implicitly to IQueryable.",
    "Non-nullable string properties are initialized to string.Empty, and navigation properties to null!, so the files compile without nullable warnings and the required columns are mapped as NOT NULL.",
    "Query files carry `using Microsoft.EntityFrameworkCore;` for DbContext, and entity files carry only the DataAnnotations or EF Core namespaces their attributes need."
  ]
}
```