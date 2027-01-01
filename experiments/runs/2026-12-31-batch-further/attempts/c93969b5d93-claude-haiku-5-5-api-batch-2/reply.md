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
    public int ClientId { get; set; }

    [MaxLength(100)]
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
    public int CarrierId { get; set; }

    [MaxLength(50)]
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
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int PurchaseId { get; set; }

    [MaxLength(16)]
    [Column("State", TypeName = "varchar(16)")]
    public string State { get; set; } = string.Empty;

    [Precision(10, 2)]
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
    public int ShipmentId { get; set; }

    public int Carrier_CarrierId { get; set; }

    [ForeignKey(nameof(Carrier_CarrierId))]
    public ShopCarrier Carrier { get; set; } = null!;

    public int CompanyRef { get; set; }

    public int PurchaseRef { get; set; }

    [ForeignKey("CompanyRef,PurchaseRef")]
    public ShopPurchase Purchase { get; set; } = null!;
}
```

FILE: FindShipmentCarriersQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindShipmentCarriersQuery
{
    public static IQueryable FindShipmentCarriers(DbContext ctx)
    {
        return ctx.Set<ShopShipment>()
            .Join(ctx.Set<ShopCarrier>(),
                s => s.Carrier_CarrierId,
                c => c.CarrierId,
                (s, c) => new { ShipmentId = s.ShipmentId, CarrierName = c.Name });
    }
}
```

FILE: FindPurchasesInStateQuery.cs | CSharpQuery
```csharp
using System.Linq;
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
using System.Linq;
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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindShipmentPurchasesQuery
{
    public static IQueryable FindShipmentPurchases(DbContext ctx)
    {
        return ctx.Set<ShopShipment>()
            .Join(ctx.Set<ShopPurchase>(),
                s => new { CompanyKey = s.CompanyRef, PurchaseKey = s.PurchaseRef },
                p => new { CompanyKey = p.CompanyId, PurchaseKey = p.PurchaseId },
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
  "model": "Claude, by Anthropic (exact model version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The column ShopPurchases.State (VARCHAR(16)) is mapped to a string property State, not to the enum. Entity Framework Core 10 stores enums as integers by default and offers no attribute for storing them as names, and value converters are not allowed. Hibernate's EnumType.STRING stores the constant name, so the translation uses the constant name.",
    "FindPurchasesInState takes the parameter state as the enum PurchaseState and compares the column with state.ToString(), which yields the constant name (OPEN, SHIPPED, CLOSED).",
    "The enum PurchaseState is written in its own file with role CSharpEntity. It is not a class, so it is not registered as an entity type.",
    "Each query class is named with the suffix Query (for example FindClientsQuery) because C# does not allow a member to have the same name as its enclosing type; the method keeps the name of the .jpql file.",
    "The projection methods return the non-generic IQueryable, as the task allows for projections; the element type is an anonymous type whose members carry the aliases of the select list.",
    "Primary keys that Hibernate does not generate (no @GeneratedValue in the input) are marked DatabaseGenerated(DatabaseGeneratedOption.None). The composite keys of ShopPurchases and the entities without generated keys therefore receive no identity expectation.",
    "The entity class ShopClient keeps its name and maps to the table Client in the schema {{schema}}, because the Java entity name is Client and no table name is given.",
    "The foreign-key scalar properties Carrier_CarrierId, CompanyRef and PurchaseRef are kept as plain int properties, and the navigations Carrier and Purchase are tied to them with the ForeignKey attribute. The composite ForeignKey lists CompanyRef before PurchaseRef, matching the order of the principal key (CompanyId, PurchaseId).",
    "The join of ShopShipment to ShopCarrier and to ShopPurchase is written as an explicit inner Join with the foreign-key columns as keys, matching Hibernate's inner joins on the non-nullable foreign keys.",
    "The Total column DECIMAL(10,2) is mapped with the Precision attribute (10, 2).",
    "The State column is declared with the Column attribute TypeName varchar(16) and MaxLength 16, so the comparison runs between varchar values.",
    "Non-nullable string properties are initialized to string.Empty only to avoid nullable warnings; this does not change the mapping.",
    "The name {{schema}} is written literally in every Table attribute, as the rules require."
  ]
}
```