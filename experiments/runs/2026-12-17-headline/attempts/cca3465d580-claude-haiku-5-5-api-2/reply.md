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
    [Column("State")]
    public string State { get; set; } = string.Empty;

    [Required]
    [Precision(10, 2)]
    [Column("Total")]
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

    [Required]
    [Column("Carrier_CarrierId")]
    public int CarrierId { get; set; }

    [ForeignKey("CarrierId")]
    public ShopCarrier Carrier { get; set; } = null!;

    [Required]
    [Column("PurchaseRef")]
    public int PurchaseRef { get; set; }

    [Required]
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
            .Join(
                ctx.Set<ShopCarrier>(),
                s => s.CarrierId,
                c => c.CarrierId,
                (s, c) => new { ShipmentId = s.ShipmentId, CarrierName = c.Name });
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
            .Join(
                ctx.Set<ShopPurchase>(),
                s => new { CompanyId = s.CompanyRef, PurchaseId = s.PurchaseRef },
                p => new { CompanyId = p.CompanyId, PurchaseId = p.PurchaseId },
                (s, p) => new
                {
                    ShipmentId = s.ShipmentId,
                    CompanyId = p.CompanyId,
                    PurchaseId = p.PurchaseId,
                    Total = p.Total
                });
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The placeholder {{schema}} is written literally in every Table attribute, as required.",
    "Table names: ShopClient maps to table Client, because @Entity(name = \"Client\") with no table name makes Hibernate use the entity name as the table name. ShopCarrier, ShopPurchase and ShopShipment map to the tables named in their @Table annotations.",
    "The C# class ShopClient keeps its name; the JPQL entity name Client is handled by the query, which uses ctx.Set<ShopClient>().",
    "Hibernate's default join column name for Carrier is assumed to be Carrier_CarrierId (attribute name, underscore, referenced key column). The database column is assumed to carry that name.",
    "Java Integer key and join fields are mapped to non-nullable int, assuming the columns are NOT NULL. Keys are declared DatabaseGenerated None, matching Hibernate's @Id without @GeneratedValue.",
    "EF Core attribute mapping cannot store an enum as nvarchar. ShopPurchase.State is therefore a string holding the constant name (OPEN, SHIPPED, CLOSED), with MaxLength(16). FindPurchasesInState compares it with state.ToString(). This changes the property type from the Java enum.",
    "PurchaseState is kept as a C# enum in PurchaseState.cs, with role CSharpEntity. It is not a class, so the caller should not register it as an entity type. It is needed as the parameter type of FindPurchasesInState.",
    "The nested Key class and @IdClass of ShopPurchase are not translated. The composite key is declared with [PrimaryKey(CompanyId, PurchaseId)], which makes the IdClass unnecessary in EF Core.",
    "Total is decimal(10,2), declared with [Precision(10, 2)].",
    "Scalar foreign-key properties were added, which the Java model did not have: CarrierId (column Carrier_CarrierId), PurchaseRef and CompanyRef. The navigations Carrier and Purchase are non-nullable and are linked with [ForeignKey]. The composite foreign key lists CompanyRef before PurchaseRef, matching the key order CompanyId, PurchaseId.",
    "The joins are explicit inner joins (Join with the foreign-key and key selectors), which is equivalent to Hibernate's inner join on the association.",
    "Each query method returns the non-generic IQueryable, since its element is an anonymous type whose members are the select aliases. Each query file has a static class named after its method with the suffix Query, because a member cannot have the same name as its containing type.",
    "No SqlQuery files were written, because every query is written in LINQ.",
    "Each entity class has a file-scoped namespace Shop, taken from the Java package Shop."
  ]
}
```