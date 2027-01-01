FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; }

    [MaxLength(400)]
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }

    [Column(TypeName = "datetime2(3)")]
    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Description { get; set; }

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }

    [MaxLength(400)]
    public string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; }

    [Required]
    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; }
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LinkId { get; set; }

    public int FromProductId { get; set; }

    public int ToProductId { get; set; }
}
```

FILE: FindResultRow.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[NotMapped]
public class FindResultRow
{
    public int ProductId { get; set; }

    public string ProductName { get; set; }

    public string? Descriptions { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQueries
{
    private const string Sql = "SELECT p.ProductId AS ProductId, p.ProductName AS ProductName, (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC) FROM {{schema}}.ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions FROM {{schema}}.ShopProducts AS p WHERE p.UnitPrice > 20";

    public static IQueryable<FindResultRow> FindResult(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindResultRow>(Sql);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, p.ProductName AS ProductName, (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC) FROM {{schema}}.ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
FROM {{schema}}.ShopProducts AS p
WHERE p.UnitPrice > 20
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input contains no Dapper C# code; the only query is FindResult.sql, which is translated as the query FindResult with no parameters.",
    "FindResult is written as SQL through SqlQueryRaw, not LINQ, so that STRING_AGG ... WITHIN GROUP, the NULL result when no line matches, and the decimal comparison keep the source semantics. string.Join in LINQ would return an empty string instead of NULL and gives no ordering guarantee.",
    "The projection is the class FindResultRow, marked [NotMapped] so that the caller does not register it as an entity type. It carries the members ProductId, ProductName and Descriptions.",
    "The query class is named FindResultQueries because a member cannot have the same name as its enclosing class; the method keeps the name FindResult.",
    "The SQL text is embedded as a constant in FindResult.cs and also given in FindResult.sql, with {{schema}} left as the placeholder in both.",
    "The source orders lines by LineNumber only. Lines of different orders can share a LineNumber, and then SQL Server's concatenation order is not defined by the source; no secondary ordering was added, so the translation reproduces the same ORDER BY.",
    "Entity classes carry no navigation properties; the foreign keys of the database are not mapped as relationships, because the input has no navigation properties and the queries do not need them.",
    "Column types follow the DDL through Column(TypeName): datetime2(3) for PlacedAt, decimal(18,4) for the prices, varchar(32) for Sku. Other columns use the EF Core defaults for their CLR types (nvarchar for strings) with MaxLength and Required matching the DDL.",
    "Key generation: ShopCustomers.CustomerId is IDENTITY and is mapped as Identity; the single-column keys of ShopProducts, ShopDepartments and ShopProductLinks have no IDENTITY in the DDL and are mapped as None; composite keys get no generation by convention.",
    "Composite keys use the class-level PrimaryKey attribute with the key properties in the order of the DDL primary key.",
    "Each entity file has its own using directives; Shop.cs keeps using System; from the input.",
    "The FindResult.cs file relies on the caller's implicit System.Linq for IQueryable; it has no explicit using for it.",
    "The input declares non-nullable string properties without initializers, as in the input; under nullable reference types this gives compiler warnings, not errors.",
    "Relying on the EF Core 10 SqlQueryRaw<TResult> API on DatabaseFacade for a keyless type that is not in the model."
  ]
}
```