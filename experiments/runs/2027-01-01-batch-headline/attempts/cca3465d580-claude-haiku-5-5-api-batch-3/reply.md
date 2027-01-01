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
    [Column("State")]
    public string StateValue { get; set; } = null!;

    [NotMapped]
    public PurchaseState State
    {
        get => Enum.Parse<PurchaseState>(StateValue);
        set => StateValue = value.ToString();
    }

    [Column("Total", TypeName = "decimal(10, 2)")]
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
    public int CarrierCarrierId { get; set; }

    [ForeignKey(nameof(CarrierCarrierId))]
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
        string stateValue = state.ToString();
        return ctx.Set<ShopPurchase>()
            .Where(p => p.StateValue == stateValue)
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
  "model": "Claude (Anthropic), exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity name 'Client' has no explicit table name, so Hibernate's default table name 'Client' is used in the {{schema}} schema; the class is kept as ShopClient.",
    "ShopShipment.Carrier has no @JoinColumn, so the Hibernate 6 default foreign-key column 'Carrier_CarrierId' (property name plus referenced column name) is used; it is exposed through the scalar property CarrierCarrierId.",
    "ShopShipment.Purchase uses the @JoinColumns PurchaseRef -> PurchaseId and CompanyRef -> CompanyId; the scalar properties CompanyRef and PurchaseRef are added, and the [ForeignKey] list is ordered CompanyRef, PurchaseRef to match the principal key order (CompanyId, PurchaseId).",
    "Scalar foreign-key properties are added because attributes cannot name a shadow property; this is a necessary addition beyond the input's fields.",
    "The @IdClass(ShopPurchase.Key) is replaced by a composite key declared with [PrimaryKey(CompanyId, PurchaseId)]. The nested Key class is omitted, because a public nested class in an entity file would be registered as an entity type without a key.",
    "PurchaseState is stored as a string (@Enumerated(STRING)) in the nvarchar column State. The mapped property is StateValue (string, length 16); the enum property State is [NotMapped] and converts by name. Queries compare StateValue with the constant name of the enum argument.",
    "PurchaseState.cs is given the role CSharpEntity because it is a type shared by the entity files; it is not registered as an entity because it is not a class.",
    "Integer fields are mapped to non-nullable int, and BigDecimal Total with precision 10 and scale 2 is mapped to decimal(10, 2).",
    "Identifiers have no generation strategy in the input, so [DatabaseGenerated(None)] is set on all key properties.",
    "Query methods are named after the .jpql files; the enclosing static classes are named FindXxxQuery because a class cannot share its name with its own member (CS0542).",
    "Projections are anonymous types, and the methods return the non-generic IQueryable as the specification allows for projections.",
    "Navigation access in the projections (s.Carrier.Name, s.Purchase.Total, and so on) yields inner joins, because the navigations are required and the foreign-key columns are NOT NULL, matching the Hibernate inner joins of the JPQL 'join' clauses.",
    "The JPQL parameter :state is compared with the constant name of the PurchaseState argument (state.ToString()), matching the string stored by Hibernate's EnumType.STRING.",
    "Every entity class is kept public with property names equal to the input's field names, and only the mapped columns of the input are mapped.",
    "No SqlQuery file is produced, because every query is written in LINQ."
  ]
}
```