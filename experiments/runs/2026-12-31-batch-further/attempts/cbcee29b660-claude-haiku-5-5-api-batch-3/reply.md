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
               select new { ShipmentId = s.ShipmentId, CarrierName = c.Name };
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
        string name = state.ToString();
        return from p in ctx.Set<ShopPurchase>()
               where p.StateName == name
               select new { CompanyId = p.CompanyId, PurchaseId = p.PurchaseId, Total = p.Total };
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
               select new { ClientId = c.ClientId, Name = c.Name };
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
                   on new { CompanyId = s.CompanyRef, PurchaseId = s.PurchaseRef }
                   equals new { p.CompanyId, p.PurchaseId }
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
  "model": "Claude, by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The schema placeholder {{schema}} is written in every Table attribute, as required.",
    "Entity Framework Core has no fluent configuration here, so the Java enum PurchaseState cannot be converted to a string by a value converter. The entity ShopPurchase maps the VARCHAR column State through the string property StateName, and the enum property State is marked [NotMapped] with a getter and setter that convert between the two. The stored strings are assumed to be the enum constant names (Hibernate EnumType.STRING stores name()).",
    "The query FindPurchasesInState converts the enum parameter with ToString() and compares it with StateName, because the enum property is not mapped and cannot be translated.",
    "The composite key of ShopPurchase is declared with the PrimaryKey attribute (CompanyId, PurchaseId). The nested Java class Key (the IdClass) is not translated, since it is only needed for the Hibernate identifier mechanism.",
    "The Hibernate default join column names are assumed: Carrier_CarrierId for the field Carrier, and the explicit names PurchaseRef and CompanyRef for the composite Purchase reference. The ForeignKey attribute on Purchase lists CompanyRef before PurchaseRef, which matches the order of the principal key (CompanyId, PurchaseId).",
    "Foreign-key navigations are mapped without inverse collections, because the Java classes have none.",
    "Primary keys of single-column entities are declared DatabaseGenerated None, so that EF Core does not treat the int keys as identity columns. The keys are supplied by the database rows and are not generated.",
    "The Java Integer fields are mapped to non-nullable int, because the columns are NOT NULL.",
    "Java String fields map to C# string with MaxLength matching the column length, and Name columns are Required, which gives NOT NULL.",
    "The Total column uses decimal(10,2) through a TypeName on the Column attribute.",
    "The State column uses varchar(16) through a TypeName on the Column attribute, so the comparison in FindPurchasesInState works against the same column type as in the database.",
    "The JPQL inner join of ShopShipment with its Carrier is translated as an explicit LINQ join on the foreign key and the primary key. The same holds for the join with Purchase, which uses an anonymous-type join key with the same property names on both sides. Since the foreign key is non-null and constrained, these joins return the same rows as the Hibernate joins.",
    "The query methods return the non-generic IQueryable, because the rows are anonymous types with the alias names as members. The helper class of each query is named after the file with the suffix Query, because a class cannot have the same name as a method it contains.",
    "The enum file PurchaseState.cs has the role CSharpEntity, because the answer has no other role for C# source files. It contains no class, so the caller does not register it as an entity type.",
    "Collation SQL_Latin1_General_CP1_CI_AS and the other session settings are taken as given by the caller. They are assumed to make the string comparison in FindPurchasesInState behave as the Hibernate comparison.",
    "The Java package Shop is used as the C# namespace Shop in every file."
  ]
}
```