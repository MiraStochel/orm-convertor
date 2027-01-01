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

    [ForeignKey(nameof(Carrier_CarrierId))]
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
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The placeholder {{schema}} is written as the schema of every table, in the Table attributes.",
    "Entity Framework Core cannot map an enum to a VARCHAR column without a value converter, and the caller supplies none. ShopPurchase.State is therefore a string property mapped to varchar(16) with the names OPEN, SHIPPED and CLOSED. The query parameter stays of type PurchaseState and is converted with ToString() in a local variable before the comparison.",
    "The enum PurchaseState is placed in its own file with role CSharpEntity. It is not a class, so the caller does not register it as an entity type.",
    "The composite key of ShopPurchase is declared with the PrimaryKey attribute, in the order CompanyId, PurchaseId, which matches the column order of the primary key of the table.",
    "The Hibernate join column of Carrier is Carrier_CarrierId, the name given by Hibernate's default naming for a ManyToOne association. It is kept as an explicit int foreign-key property, and the navigation Carrier refers to it with ForeignKey.",
    "The composite foreign key of ShopShipment.Purchase lists CompanyRef first and PurchaseRef second, which matches the order of the principal key (CompanyId, PurchaseId) and the order of the foreign key constraint in the database.",
    "Integer keys are declared with DatabaseGenerated(None), because the tables have no identity columns and Entity Framework Core would otherwise treat integer keys as generated on add.",
    "The projection methods return the non-generic IQueryable, because an anonymous type cannot appear in a public signature. Each element is an anonymous type whose members carry the aliases of the select list.",
    "The query classes are named with the suffix Query (for example FindClientsQuery), because a C# member cannot have the same name as its enclosing type, and the method keeps the name of the JPQL file.",
    "The entity class of the table Client keeps the name ShopClient, as the input has it. The JPQL entity name Client is not used by the translation, which uses ctx.Set<ShopClient>().",
    "The Hibernate ManyToOne associations are required (optional = false) and their foreign-key columns are NOT NULL, so the LINQ navigation projections produce inner joins, as the JPQL join does.",
    "The data types follow the database: NVARCHAR columns map to string with MaxLength, DECIMAL(10,2) maps to decimal with the type name decimal(10,2), and INT columns map to int.",
    "No SqlQuery file is produced, because every query is written in LINQ.",
    "The Java entity classes and their Key class are not translated as separate files, since the composite key is expressed with the PrimaryKey attribute."
  ]
}
```