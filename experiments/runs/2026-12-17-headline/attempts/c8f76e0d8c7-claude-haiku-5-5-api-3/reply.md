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
    public string StateValue { get; set; } = null!;

    [NotMapped]
    public PurchaseState State
    {
        get => Enum.Parse<PurchaseState>(StateValue);
        set => StateValue = value.ToString();
    }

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
        string value = state.ToString();
        return ctx.Set<ShopPurchase>()
            .Where(p => p.StateValue == value)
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
  "model": "Claude (Anthropic large language model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes keep the Java class names (ShopClient, ShopCarrier, ShopPurchase, ShopShipment); the JPQL entity name Client is mapped to the class ShopClient, whose table is Client.",
    "The Java enum PurchaseState is stored as the VARCHAR(16) column State, as the constant name (Hibernate EnumType.STRING). EF Core cannot convert an enum to a string by attributes alone, so ShopPurchase maps the string property StateValue to the column State and exposes the enum as a [NotMapped] property State that converts with Enum.Parse and ToString.",
    "FindPurchasesInState compares the column with state.ToString() (the constant name), which matches the Hibernate binding of the enum as a string.",
    "The ShopShipment foreign key to ShopCarriers uses the column Carrier_CarrierId, the default Hibernate join column name for the property Carrier.",
    "The composite foreign key to ShopPurchases pairs CompanyRef with CompanyId and PurchaseRef with PurchaseId, as the JoinColumns of the Java code state; the ForeignKey attribute lists CompanyRef,PurchaseRef in the order of the principal key (CompanyId, PurchaseId).",
    "Both ManyToOne relations are optional = false, so the required navigations produce inner joins in the projections, matching the JPQL join.",
    "The key columns are not IDENTITY in the database, so the key properties carry DatabaseGenerated(DatabaseGeneratedOption.None).",
    "The Java nullable Integer, BigDecimal and String fields are mapped to int, decimal and non-nullable string, because the columns are NOT NULL; string properties are initialised with null! for nullable reference types.",
    "Column lengths and precision follow the DDL: MaxLength(100) for Client.Name, MaxLength(50) for ShopCarriers.Name, MaxLength(16) with varchar(16) for State, and Precision(10, 2) for Total.",
    "Each query is returned as the non-generic IQueryable, with anonymous-type elements whose members carry the aliases; query classes are named after the method with the suffix Query, and the method name equals the file name.",
    "The enum PurchaseState is written as a file of role CSharpEntity, because it is part of the domain model of the entity files.",
    "No SqlQuery file is written, because every query is expressed in LINQ.",
    "The schema placeholder {{schema}} is written unchanged in every Table attribute."
  ]
}
```