FILE: ShopClient.cs | CSharpEntity
```csharp
namespace Shop;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("Client", Schema = "{{schema}}")]
public class ShopClient
{
    [Key]
    [Column("ClientId", TypeName="int")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required int ClientId { get; set; }

    [Column("Name", TypeName="nvarchar")]
    [MaxLength(100)]
    public required string Name { get; set; }

}
```

FILE: ShopCarrier.cs | CSharpEntity
```csharp
namespace Shop;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopCarriers", Schema = "{{schema}}")]
public class ShopCarrier
{
    [Key]
    [Column("CarrierId", TypeName="int")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required int CarrierId { get; set; }

    [Column("Name", TypeName="nvarchar")]
    [MaxLength(50)]
    public required string Name { get; set; }

}
```

FILE: ShopPurchase.cs | CSharpEntity
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopPurchases", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(PurchaseId))]
public class ShopPurchase
{
    [Column("CompanyId", TypeName="int")]
    public required int CompanyId { get; set; }

    [Column("PurchaseId", TypeName="int")]
    public required int PurchaseId { get; set; }

    [Column("State", TypeName="varchar")]
    [MaxLength(16)]
    public required string State { get; set; }

    [Column("Total", TypeName="decimal")]
    [Precision(10, 2)]
    public required decimal Total { get; set; }

}
```

FILE: ShopShipment.cs | CSharpEntity
```csharp
namespace Shop;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopShipments", Schema = "{{schema}}")]
public class ShopShipment
{
    [Key]
    [Column("ShipmentId", TypeName="int")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required int ShipmentId { get; set; }

    [Column("Carrier_CarrierId")]
    public int CarrierCarrierId { get; set; }

    [ForeignKey("CarrierCarrierId")]
    public required ShopCarrier Carrier { get; set; }

    [Column("CompanyRef")]
    public int PurchaseCompanyId { get; set; }

    [Column("PurchaseRef")]
    public int PurchasePurchaseId { get; set; }

    [ForeignKey("PurchaseCompanyId,PurchasePurchaseId")]
    public required ShopPurchase Purchase { get; set; }

}
```

FILE: FindShipmentCarriersQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindShipmentCarriersQuery
{
public static IQueryable FindShipmentCarriers(DbContext ctx)
{
    return ctx.Set<ShopShipment>()
        .Join(ctx.Set<ShopCarrier>(), s => s.CarrierCarrierId, c => c.CarrierId, (s, c) => new { s, c })
        .Select(t => new { ShipmentId = t.s.ShipmentId, CarrierName = t.c.Name });
}
}
```

FILE: FindPurchasesInStateQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPurchasesInStateQuery
{
public static IQueryable FindPurchasesInState(DbContext ctx, string state)
{
    return ctx.Set<ShopPurchase>()
        .Where(p => p.State == state)
        .Select(p => new { CompanyId = p.CompanyId, PurchaseId = p.PurchaseId, Total = p.Total });
}
}
```

FILE: FindClientsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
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
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindShipmentPurchasesQuery
{
public static IQueryable FindShipmentPurchases(DbContext ctx)
{
    return ctx.Set<ShopShipment>()
        .Join(ctx.Set<ShopPurchase>(), s => new { CompanyId = s.PurchaseCompanyId, PurchaseId = s.PurchasePurchaseId }, p => new { CompanyId = p.CompanyId, PurchaseId = p.PurchaseId }, (s, p) => new { s, p })
        .Select(t => new { ShipmentId = t.s.ShipmentId, CompanyId = t.p.CompanyId, PurchaseId = t.p.PurchaseId, Total = t.p.Total });
}
}
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Supplied (ShopClient.ClientId): Database type Integer supplied by the database catalog from '{{schema}}.Client'.",
    "Supplied (ShopClient.ClientId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.Client'.",
    "Supplied (ShopClient.Name): Database type VarChar supplied by the database catalog from '{{schema}}.Client'.",
    "Supplied (ShopClient.ClientId): Assigned generation supplied by the database catalog: 'ClientId' of '{{schema}}.Client' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ShopCarrier.CarrierId): Database type Integer supplied by the database catalog from '{{schema}}.ShopCarriers'.",
    "Supplied (ShopCarrier.CarrierId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopCarriers'.",
    "Supplied (ShopCarrier.Name): Database type VarChar supplied by the database catalog from '{{schema}}.ShopCarriers'.",
    "Supplied (ShopCarrier.CarrierId): Assigned generation supplied by the database catalog: 'CarrierId' of '{{schema}}.ShopCarriers' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ShopPurchase.CompanyId): Database type Integer supplied by the database catalog from '{{schema}}.ShopPurchases'.",
    "Supplied (ShopPurchase.CompanyId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopPurchases'.",
    "Supplied (ShopPurchase.PurchaseId): Database type Integer supplied by the database catalog from '{{schema}}.ShopPurchases'.",
    "Supplied (ShopPurchase.PurchaseId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopPurchases'.",
    "Supplied (ShopPurchase.State): Database type VarChar supplied by the database catalog from '{{schema}}.ShopPurchases'.",
    "Supplied (ShopPurchase.Total): Database type Decimal supplied by the database catalog from '{{schema}}.ShopPurchases'.",
    "Supplied (ShopPurchase.CompanyId): Assigned generation supplied by the database catalog: 'CompanyId' of '{{schema}}.ShopPurchases' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ShopPurchase.PurchaseId): Assigned generation supplied by the database catalog: 'PurchaseId' of '{{schema}}.ShopPurchases' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ShopShipment.ShipmentId): Database type Integer supplied by the database catalog from '{{schema}}.ShopShipments'.",
    "Supplied (ShopShipment.ShipmentId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopShipments'.",
    "Supplied (ShopShipment.ShipmentId): Assigned generation supplied by the database catalog: 'ShipmentId' of '{{schema}}.ShopShipments' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Loss (ShopPurchase.State): The property is typed by the enumeration 'PurchaseState', and the intermediate representation carries neither the declaration of an enumeration nor how the source stores its values, so the output types the property by the stored value - String, the name of the value, as the mapping stores it - and a query compares it with that value (decision 231). The type and its conversion are the consumer's to declare in the target's own terms."
  ]
}
```
