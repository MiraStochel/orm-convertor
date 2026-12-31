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
    public int ClientId { get; set; }

    [Required]
    [Column("Name")]
    [MaxLength(100)]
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
    public int CarrierId { get; set; }

    [Required]
    [Column("Name")]
    [MaxLength(50)]
    public string Name { get; set; } = null!;
}
```

FILE: ShopPurchase.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

/// <summary>
/// The domain enumeration of the purchase states (PurchaseState.java). It is a plain type and
/// not an entity: it is declared next to the entity that stores its values in its [State] column.
/// </summary>
public enum PurchaseState
{
    OPEN,
    SHIPPED,
    CLOSED
}

[Table("ShopPurchases", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(PurchaseId))]
public class ShopPurchase
{
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("PurchaseId")]
    public int PurchaseId { get; set; }

    [Required]
    [Column("State", TypeName = "varchar(16)")]
    public string State { get; set; } = null!;

    [Required]
    [Column("Total", TypeName = "decimal(10,2)")]
    public decimal Total { get; set; }
}
```

FILE: ShopShipment.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopShipments", Schema = "{{schema}}")]
public class ShopShipment
{
    [Key]
    [Column("ShipmentId")]
    public int ShipmentId { get; set; }

    [ForeignKey(nameof(CarrierId))]
    [Column("Carrier_CarrierId")]
    public int CarrierId { get; set; }

    [Required]
    public ShopCarrier Carrier { get; set; } = null!;

    [ForeignKey("CompanyRef,PurchaseRef")]
    [Column("CompanyRef")]
    public int CompanyRef { get; set; }

    [ForeignKey("CompanyRef,PurchaseRef")]
    [Column("PurchaseRef")]
    public int PurchaseRef { get; set; }

    [Required]
    public ShopPurchase Purchase { get; set; } = null!;
}
```

FILE: FindShipmentCarriers.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindShipmentCarriers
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

public static class FindPurchasesInState
{
    public static IQueryable FindPurchasesInState(DbContext ctx, PurchaseState state)
    {
        var stateName = state.ToString();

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

public static class FindClients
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

public static class FindShipmentPurchases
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
  "model": "Claude Opus 5 (reasoning, high effort) - a large language model; no search, execution or file tools were available to me.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity names/classes are kept as in the input (ShopClient, ShopCarrier, ShopPurchase, ShopShipment); JPQL entity name 'Client' is the ShopClient class mapped to the {{schema}}.Client table.",
    "The schema {{schema}} is written literally in every [Table] attribute; it is replaced before compilation as stated in the message.",
    "The enumeration PurchaseState has no role in the allowed roles (CSharpEntity/CSharpQuery/SqlQuery) and is not an entity, so it is declared inside ShopPurchase.cs, which is the only file of its kind; it is a plain public enum, not a class, and stores no table.",
    "EF Core maps enum properties to their underlying numeric type and no value converter can be declared with data annotations, so the [State] column (VARCHAR(16), values 'OPEN'/'SHIPPED'/'CLOSED') is mapped as a non-null string property with TypeName \"varchar(16)\"; the query parameter stays of type PurchaseState and is converted with ToString() into a local variable that is captured as a parameter.",
    "[Total] is mapped as decimal with TypeName \"decimal(10,2)\" to keep the precision and scale of the DDL; [Name]/[ClientId]/[CarrierId] etc. use MaxLength only, since no schema is generated or validated (nvarchar vs varchar has no effect on the rows read).",
    "ShopPurchase's composite key is declared with [PrimaryKey(nameof(CompanyId), nameof(PurchaseId))] so that its order matches the database primary key (CompanyId, PurchaseId); the nested JPA key class has no EF Core counterpart.",
    "ShopShipment.Carrier uses the single foreign-key property CarrierId mapped to the column Carrier_CarrierId, with [ForeignKey(nameof(CarrierId))] on the navigation.",
    "ShopShipment.Purchase uses a composite foreign key declared as [ForeignKey(\"CompanyRef,PurchaseRef\")] on both FK properties; the property order matches the principal key order, so CompanyRef pairs with CompanyId and PurchaseRef with PurchaseId, exactly as the JPA @JoinColumns do.",
    "Both navigations are non-nullable (the FK columns are NOT NULL, as in the input's optional = false), so s.Carrier and s.Purchase translate to INNER JOINs, matching the JPQL inner joins.",
    "Every query returns a projection with members named after the JPQL aliases; because a public method cannot return an anonymous type, the methods return the covariant non-generic IQueryable and the elements are anonymous types (IQueryable<T> implements IQueryable).",
    "Queries track their entities and are not split, as stated for the caller; the projections contain no entity references, so no navigation expansion occurs.",
    "No SQL text files are needed: every query is expressed in LINQ over the mapped entity sets."
  ]
}
```