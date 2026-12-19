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
    [Column("CompanyId")]
    public int CompanyId { get; set; }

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
        return from s in ctx.Set<ShopShipment>()
               join c in ctx.Set<ShopCarrier>()
                   on s.Carrier_CarrierId equals c.CarrierId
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
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPurchasesInStateQuery
{
    public static IQueryable FindPurchasesInState(DbContext ctx, PurchaseState state)
    {
        string stateName = state.ToString();
        return from p in ctx.Set<ShopPurchase>()
               where p.State == stateName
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
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindShipmentPurchasesQuery
{
    public static IQueryable FindShipmentPurchases(DbContext ctx)
    {
        return from s in ctx.Set<ShopShipment>()
               join p in ctx.Set<ShopPurchase>()
                   on new { C = s.CompanyRef, P = s.PurchaseRef }
                   equals new { C = p.CompanyId, P = p.PurchaseId }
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
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The PurchaseState enum cannot be mapped to VARCHAR(16) with data annotations alone, so ShopPurchase.State is declared as string (mapped to varchar(16) via TypeName) and the enum PurchaseState is kept as its own file. FindPurchasesInState converts the enum parameter with ToString() before the query, so the comparison uses the constant names OPEN, SHIPPED, CLOSED.",
    "The Java nested class ShopPurchase.Key (IdClass) is not translated: the composite key is declared with [PrimaryKey] on ShopPurchase. A nested public class would otherwise be registered as an entity type by the caller.",
    "Integer properties are translated to int because the database columns are NOT NULL; String properties are translated to non-nullable string with the null! initializer.",
    "ShopShipment gets scalar foreign-key properties Carrier_CarrierId, PurchaseRef and CompanyRef, because the foreign-key columns must be mapped by attributes and the navigations have no scalar counterpart in the input. The composite foreign key is declared as [ForeignKey(\"CompanyRef,PurchaseRef\")] on the Purchase navigation, so CompanyRef corresponds to CompanyId and PurchaseRef to PurchaseId, as the input's JoinColumn mapping states.",
    "No inverse navigation properties are added, since the input has none.",
    "The decimal(10,2) and varchar(16) column types are declared with TypeName so that the SQL Server column types match the tables.",
    "The query methods return the non-generic IQueryable with anonymous-type elements, as the rules allow for projections; the static class of each query file is named <Method>Query because a class cannot have the same name as its method.",
    "Joins are written explicitly (not through navigations) so that the inner-join semantics of the JPQL join are visible; the composite join uses anonymous types with the member names C and P on both sides.",
    "The schema placeholder {{schema}} is written literally in every table annotation.",
    "The query files use only Microsoft.EntityFrameworkCore beyond the implicit usings; the entity files use System.ComponentModel.DataAnnotations, System.ComponentModel.DataAnnotations.Schema and, for ShopPurchase, Microsoft.EntityFrameworkCore.",
    "No SqlQuery files were written, because all queries are expressed in LINQ.",
    "The JPQL queries have no ordering, so none is added; result order is not defined by the input."
  ]
}
```