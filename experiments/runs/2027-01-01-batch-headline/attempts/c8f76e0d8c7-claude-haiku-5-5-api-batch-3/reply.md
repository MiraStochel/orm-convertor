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
[PrimaryKey("CompanyId", "PurchaseId")]
public class ShopPurchase
{
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("PurchaseId")]
    public int PurchaseId { get; set; }

    [Required]
    [Column("State", TypeName = "varchar(16)")]
    public string State { get; set; } = null!;

    [Column("Total", TypeName = "decimal(10,2)")]
    public decimal Total { get; set; }

    [NotMapped]
    public class Key
    {
        public int CompanyId { get; set; }

        public int PurchaseId { get; set; }

        public override bool Equals(object? obj) =>
            obj is Key other
            && CompanyId == other.CompanyId
            && PurchaseId == other.PurchaseId;

        public override int GetHashCode() =>
            HashCode.Combine(CompanyId, PurchaseId);
    }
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
    public int CarrierId { get; set; }

    [ForeignKey("CarrierId")]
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
  "model": "Claude, by Anthropic (exact model version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPA entity ShopClient (entity name 'Client') is mapped to table {{schema}}.Client; the JPQL entity name 'Client' corresponds to the C# class ShopClient, and the query uses ctx.Set<ShopClient>().",
    "PurchaseState.java is translated to the C# enum PurchaseState in PurchaseState.cs with role CSharpEntity; it is not a class, so the caller does not register it as an entity type.",
    "Enum mapping: the input stores PurchaseState as its constant name in VARCHAR(16) (@Enumerated(STRING)). Entity Framework Core cannot map this column to an enum without a value converter, and the caller supplies none and forbids configuration, so ShopPurchase.State is a string mapped to varchar(16). The query compares it with state.ToString(), which yields the constant name.",
    "The Java IdClass helper class ShopPurchase.Key is translated as a nested public class marked [NotMapped], so the caller does not register it as an entity type. It carries the key properties and Equals/GetHashCode; Entity Framework Core uses the [PrimaryKey] attribute instead of IdClass.",
    "Composite primary key of ShopPurchase is (CompanyId, PurchaseId), declared with [PrimaryKey] on the class.",
    "Total is decimal(10,2), mapped with TypeName 'decimal(10,2)'.",
    "ShopShipment.Carrier: the foreign key column is Carrier_CarrierId (Hibernate's default join column name). It is mapped through the scalar property CarrierId, which is named by assumption because the input has no scalar property; the navigation Carrier is bound to it with [ForeignKey(\"CarrierId\")]. The navigation is required because the column is NOT NULL, so navigation access produces an inner join, as the JPQL join does.",
    "ShopShipment.Purchase: the composite foreign key uses the scalar properties PurchaseRef and CompanyRef, mapped to the columns of the same names. The navigation is bound with [ForeignKey(\"CompanyRef,PurchaseRef\")], which matches the principal key order (CompanyId, PurchaseId) and the column pairing from the input (PurchaseRef to PurchaseId, CompanyRef to CompanyId). The navigation is required, so the access is an inner join.",
    "The JPQL joins (join s.Carrier c, join s.Purchase p) are written as navigation access in the projection; the required foreign keys make Entity Framework Core generate inner joins.",
    "Integer fields of the Java classes are non-nullable int properties, because all their columns are NOT NULL.",
    "Query methods return the non-generic IQueryable, since each returns an anonymous-type projection. Each query class has a name differing from its method (FindClientsQuery, etc.), because a member cannot carry the name of its enclosing type.",
    "Query parameter 'state' is of type PurchaseState; its name is computed with ToString() before the query and compared with the string property.",
    "No ordering is added, since the JPQL has no ORDER BY.",
    "No SqlQuery files were written, because all queries are written in LINQ.",
    "The placeholder {{schema}} is written as the schema in the Table attributes, as required."
  ]
}
```