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

    [Required]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CarrierId { get; set; }

    [Required]
    [MaxLength(50)]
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
using System;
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

    [Required]
    [MaxLength(16)]
    [Column("State", TypeName = "varchar(16)")]
    public string StateName { get; set; } = null!;

    [NotMapped]
    public PurchaseState State
    {
        get => Enum.Parse<PurchaseState>(StateName);
        set => StateName = value.ToString();
    }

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
            .Where(p => p.StateName == stateName)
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
                s => new { CompanyId = s.CompanyRef, PurchaseId = s.PurchaseRef },
                p => new { CompanyId = p.CompanyId, PurchaseId = p.PurchaseId },
                (s, p) => new { ShipmentId = s.ShipmentId, CompanyId = p.CompanyId, PurchaseId = p.PurchaseId, Total = p.Total });
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The {{schema}} placeholder is written unchanged as the Schema of every Table attribute.",
    "ShopClient maps to table Client, the name given by @Entity(name = \"Client\"); the class keeps the name ShopClient, so the table name is set in the Table attribute.",
    "Entity Framework Core has no attribute that stores an enum as text. ShopPurchase therefore maps the VARCHAR(16) column State through the string property StateName, and the enum property State is [NotMapped] and converts through Enum.Parse and ToString. The constant names OPEN, SHIPPED and CLOSED match the stored text, as Hibernate's EnumType.STRING stores them.",
    "FindPurchasesInState compares StateName with state.ToString(). The comparison of the VARCHAR column with an NVARCHAR parameter gives the same rows under SQL_Latin1_General_CP1_CI_AS.",
    "The Java nested Key classes (ShopPurchase.Key) are IdClass helpers and have no counterpart; composite keys are declared with the PrimaryKey attribute on the class.",
    "Key properties carry DatabaseGenerated(None), because the Java entities declare no generated value and the tables have no IDENTITY column; Entity Framework Core would otherwise assume identity for int keys.",
    "Hibernate's default join column names give Carrier_CarrierId for ShopShipment.Carrier. The composite foreign key of Purchase is PurchaseRef and CompanyRef; the ForeignKey attribute lists CompanyRef first, so that it matches the order of the principal key (CompanyId, PurchaseId).",
    "The two JPQL joins are translated as explicit inner joins. The foreign keys are NOT NULL and enforced by constraints, so inner join gives the same rows as the Hibernate join.",
    "Total is mapped to decimal(10,2) with the Column attribute TypeName, not with a Precision attribute, to avoid depending on an uncertain namespace.",
    "Query classes are named FindShipmentCarriersQuery, FindPurchasesInStateQuery, FindClientsQuery and FindShipmentPurchasesQuery, because a C# member may not have the name of its enclosing type; the method names equal the .jpql file names.",
    "The projections return the non-generic IQueryable, as the form of the answer shows for projections.",
    "The Java enum PurchaseState is translated as a C# enum in namespace Shop, in its own file with role CSharpEntity. It is not a class, so the caller does not register it as an entity type.",
    "One entity file is written per Java source file; the entity classes stay in namespace Shop.",
    "Every input query is LINQ, so no SqlQuery file is produced.",
    "Non-nullable reference properties are initialized with null! to avoid nullable warnings; the schema of the Client table and of the other tables is written as {{schema}} in every table annotation."
  ]
}
```