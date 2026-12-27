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

    // The string column type makes EF Core store and compare the enum by the name of its constant.
    [Required]
    [Column("State", TypeName = "nvarchar(16)")]
    public PurchaseState State { get; set; }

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

    // Hibernate's default join column name: <attribute name>_<referenced key column>.
    [Column("Carrier_CarrierId")]
    public int CarrierId { get; set; }

    [Required]
    [ForeignKey(nameof(CarrierId))]
    public ShopCarrier Carrier { get; set; } = null!;

    [Column("CompanyRef")]
    public int CompanyRef { get; set; }

    [Column("PurchaseRef")]
    public int PurchaseRef { get; set; }

    // Order follows the principal key (CompanyId, PurchaseId): CompanyRef -> CompanyId, PurchaseRef -> PurchaseId.
    [Required]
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
        return
            from s in ctx.Set<ShopShipment>()
            join c in ctx.Set<ShopCarrier>() on s.CarrierId equals c.CarrierId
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
        return
            from p in ctx.Set<ShopPurchase>()
            where p.State == state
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
        return
            from c in ctx.Set<ShopClient>()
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
        return
            from s in ctx.Set<ShopShipment>()
            join p in ctx.Set<ShopPurchase>()
                on new { CompanyId = s.CompanyRef, PurchaseId = s.PurchaseRef }
                equals new { CompanyId = p.CompanyId, PurchaseId = p.PurchaseId }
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
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder containing the e-mail address of the user's account; it was ignored and not used in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "Hibernate runs with its default naming strategies (ImplicitNamingStrategyJpaCompliantImpl, PhysicalNamingStrategyStandardImpl), so names are used exactly as written or derived by the JPA rules.",
    "ShopClient has @Entity(name = \"Client\") and a @Table without a name, so its table is {{schema}}.Client; the C# class keeps the name ShopClient and is mapped with [Table(\"Client\")].",
    "ShopShipment.Carrier has no @JoinColumn, so its foreign key column is the JPA default 'Carrier_CarrierId' (attribute name, underscore, referenced key column), not 'CarrierId'.",
    "Scalar foreign key properties were added to ShopShipment (CarrierId mapped to column Carrier_CarrierId, CompanyRef, PurchaseRef), because attribute-only mapping needs them to name the foreign key columns; they are not in the Java class.",
    "The composite foreign key of ShopShipment.Purchase pairs columns by referencedColumnName: CompanyRef -> CompanyId and PurchaseRef -> PurchaseId. The [ForeignKey] list is therefore written in the order of the principal key (CompanyId, PurchaseId), not in the order of the @JoinColumns.",
    "The nested IdClass ShopPurchase.Key is not translated: EF Core needs no id class, and a public class would be registered as an entity type. [PrimaryKey(CompanyId, PurchaseId)] replaces it.",
    "PurchaseState.cs is given the role CSharpEntity although it is an enum; it is not a class, so it is not registered as an entity type. The constant names OPEN, SHIPPED, CLOSED are kept so that the stored strings and the caller's lookup by name match.",
    "ShopPurchase.State is stored as the name of the constant (EnumType.STRING). [Column(TypeName = \"nvarchar(16)\")] makes EF Core apply its built-in enum-to-string conversion without a configured value converter. The parameter is sent as nvarchar, as Hibernate's driver does by default; if the physical column is varchar(16) the comparison gives the same rows for these ASCII names.",
    "String columns are mapped with [MaxLength] only (nvarchar by EF Core convention); if the physical columns are varchar, the values read are the same.",
    "Columns declared nullable = false, the key columns and the join columns of optional = false associations are assumed to be NOT NULL in the database, so they are mapped to non-nullable CLR types.",
    "No @GeneratedValue is present, so the keys are mapped as DatabaseGeneratedOption.None.",
    "Both JPQL joins are inner joins; they are written as explicit LINQ joins on the foreign key properties so that EF Core emits INNER JOIN.",
    "The JPQL has no ORDER BY, so no ordering is added; the row order is undefined on both sides.",
    "Each query class is named <MethodName>Query, because C# does not allow a method with the same name as its enclosing class; the method carries the name of the .jpql file.",
    "All queries are written in LINQ, so there are no SqlQuery files."
  ]
}
```