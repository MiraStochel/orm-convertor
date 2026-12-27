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
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("PurchaseId")]
    public int PurchaseId { get; set; }

    // The string column type makes EF Core store the enum by the name of its constant.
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

    // The foreign key properties follow the key order of ShopPurchase: CompanyId, PurchaseId.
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
               select new
               {
                   s.ShipmentId,
                   CarrierName = s.Carrier.Name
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
                   p.CompanyId,
                   p.PurchaseId,
                   p.Total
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
                   c.ClientId,
                   c.Name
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
               select new
               {
                   s.ShipmentId,
                   s.Purchase.CompanyId,
                   s.Purchase.PurchaseId,
                   s.Purchase.Total
               };
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The e-mail address of the user's account, attached automatically by the interface; ignored.",
    "Environment details in the system prompt of the interface (working directory, platform, shell, OS version, current date, model name); ignored for the translation, only the model name was used, for this report.",
    "General instructions in the system prompt of the interface (agent identity, time estimates, handling of downloaded files); they do not concern the translation and had no effect on it."
  ],
  "assumptions": [
    "ShopClient names no table in the input, so the JPA default applies: the entity name Client is the table name, which agrees with the DDL.",
    "The Carrier association names no join column in the input, so the JPA default Carrier_CarrierId applies, which agrees with the DDL. Attributes can name a foreign key column only on a property, so ShopShipment has the added property CarrierId mapped to that column.",
    "ShopShipment also has the added foreign key properties PurchaseRef and CompanyRef, named after their columns. The ForeignKey attribute lists them as CompanyRef, PurchaseRef to match the key order of ShopPurchase (CompanyId, PurchaseId), not the order of the JoinColumns annotation.",
    "The enumeration is stored by the name of its constant. The column type varchar(16) on the enum property makes EF Core apply its built-in enum-to-string conversion, so the constants keep the spelling OPEN, SHIPPED and CLOSED.",
    "The nested id class ShopPurchase.Key is left out: the PrimaryKey attribute replaces it, and a public class would be registered as an entity type.",
    "The private Java fields become public properties, because EF Core maps only public properties by convention. Integer becomes int and BigDecimal becomes decimal, as all the columns are NOT NULL.",
    "The single-column keys are marked DatabaseGeneratedOption.None, because the input has no GeneratedValue and the columns are not IDENTITY. EF Core generates no values for the composite key by convention.",
    "The parameter state has the type PurchaseState; the caller converts the name of the constant to the enum value.",
    "The inner joins of the JPQL are written as navigation access. Both relationships are required, so EF Core is expected to translate them to INNER JOIN.",
    "Each query class is named after its query with the suffix Query, because C# does not allow a method to have the name of its class.",
    "The queries have no ORDER BY, as in the input, so the order of the rows is undefined on both sides.",
    "The code was neither compiled nor run."
  ]
}
```