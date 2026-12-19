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

    // Stored as the name of the PurchaseState constant (VARCHAR(16)).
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

    [Column("PurchaseRef")]
    public int PurchaseRef { get; set; }

    [Column("CompanyRef")]
    public int CompanyRef { get; set; }

    [ForeignKey(nameof(Carrier_CarrierId))]
    public ShopCarrier Carrier { get; set; } = null!;

    [ForeignKey("CompanyRef,PurchaseRef")]
    public ShopPurchase Purchase { get; set; } = null!;
}
```

FILE: FindShipmentCarriers.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindShipmentCarriers
{
    public static IQueryable FindShipmentCarriersQuery(DbContext ctx)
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
    public static IQueryable FindPurchasesInStateQuery(DbContext ctx, string state)
    {
        return ctx.Set<ShopPurchase>()
            .Where(p => p.State == state)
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
    public static IQueryable FindClientsQuery(DbContext ctx)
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
    public static IQueryable FindShipmentPurchasesQuery(DbContext ctx)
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
  "model": "Claude (Anthropic) - model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The task says each query method is 'named after the file' but also that a class holds 'one public static method'. I named each class after the file (FindClients, ...) and the method <FileName>Query (FindClientsQuery, ...) because a C# method cannot share its enclosing class's name. If the caller needs the method name to equal the file name exactly, this must be changed.",
    "Data annotations cannot configure a value converter, and EF Core maps enums to integers by default. The State column is VARCHAR holding the enum constant name, so ShopPurchase.State is a string property (varchar(16)) and PurchaseState is kept as a plain enum in its own file. The 'state' parameter of FindPurchasesInState is a string holding the constant name (e.g. \"OPEN\").",
    "The @Entity(name=\"Client\") class ShopClient has no @Table name, so Hibernate uses the entity name as the table name; it is mapped to [{{schema}}].[Client].",
    "ShopShipment gets explicit foreign key properties (Carrier_CarrierId, PurchaseRef, CompanyRef) so the existing columns can be mapped with attributes alone. The composite FK is declared as [ForeignKey(\"CompanyRef,PurchaseRef\")], which pairs with the principal key order (CompanyId, PurchaseId), matching the database FK and the JoinColumn referencedColumnName pairing.",
    "Java Integer ids are mapped to non-nullable int because the columns are NOT NULL; keys are marked DatabaseGenerated(None). The Java Key IdClass is replaced by [PrimaryKey] and not emitted. BigDecimal maps to decimal(10,2).",
    "Both joins in the queries are inner joins, since the navigations are required (optional=false) and the FK columns are NOT NULL. The query methods return IQueryable over anonymous types whose members carry the select-list aliases.",
    "Non-nullable reference properties are initialised with null! to satisfy the nullable-reference-types build."
  ]
}
```