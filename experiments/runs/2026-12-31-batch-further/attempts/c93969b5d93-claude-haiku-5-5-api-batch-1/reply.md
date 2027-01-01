FILE: Shop.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("Client", Schema = "{{schema}}")]
public class ShopClient
{
    [Key]
    public int ClientId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;
}

[Table("ShopCarriers", Schema = "{{schema}}")]
public class ShopCarrier
{
    [Key]
    public int CarrierId { get; set; }

    [Required]
    [MaxLength(50)]
    public string Name { get; set; } = null!;
}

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
    public int CompanyId { get; set; }

    public int PurchaseId { get; set; }

    [Required]
    [MaxLength(16)]
    [Column(TypeName = "varchar(16)")]
    public string State { get; set; } = null!;

    [Column(TypeName = "decimal(10,2)")]
    public decimal Total { get; set; }
}

[Table("ShopShipments", Schema = "{{schema}}")]
public class ShopShipment
{
    [Key]
    public int ShipmentId { get; set; }

    public int Carrier_CarrierId { get; set; }

    [ForeignKey(nameof(Carrier_CarrierId))]
    public ShopCarrier Carrier { get; set; } = null!;

    public int PurchaseRef { get; set; }

    public int CompanyRef { get; set; }

    [ForeignKey("CompanyRef,PurchaseRef")]
    public ShopPurchase Purchase { get; set; } = null!;
}
```

FILE: FindShipmentCarriersQuery.cs | CSharpQuery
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

FILE: FindPurchasesInStateQuery.cs | CSharpQuery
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

FILE: FindClientsQuery.cs | CSharpQuery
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

FILE: FindShipmentPurchasesQuery.cs | CSharpQuery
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
    "Entity class ShopClient maps table Client (the Hibernate entity name, since no table name is given) in schema {{schema}}; the class keeps the name ShopClient.",
    "PurchaseState is a top-level public C# enum in namespace Shop with the constants OPEN, SHIPPED, CLOSED, placed in the entity file Shop.cs.",
    "Entity Framework Core maps enums to integers by default and data annotations cannot request string storage, so ShopPurchase.State is a string property mapped to the VARCHAR(16) column with TypeName varchar(16); the enum parameter of FindPurchasesInState is converted with ToString() on the client before the query is built, which yields the stored constant names.",
    "Total is decimal with TypeName decimal(10,2), matching the table definition.",
    "ShopPurchase has a composite key declared with PrimaryKey(CompanyId, PurchaseId); no navigation collection is added on the principal side.",
    "ShopShipment.Carrier maps the scalar Carrier_CarrierId through ForeignKey; ShopShipment.Purchase maps the composite foreign key (CompanyRef, PurchaseRef) to (CompanyId, PurchaseId), listed in the principal key order, matching the Hibernate JoinColumns.",
    "Both navigations are non-nullable reference properties over non-nullable foreign key columns, so the relationships are required and the joins are translated as INNER JOIN, as the Hibernate joins are.",
    "Each query method returns the non-generic IQueryable, as the projection shape allows, and the query classes are named after the query with the suffix Query (for example FindClientsQuery), following the convention of the worked example.",
    "The JPQL texts have no ORDER BY, so the order of the rows is not defined in either translation; the caller is assumed to compare the rows as a multiset or to order them itself.",
    "Column and property names are identical, so no Column attributes are needed except for the type names of State and Total.",
    "No SQL query text was written, so no SqlQuery file is part of the answer.",
    "The schema placeholder {{schema}} is written in every Table attribute as required."
  ]
}
```