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
    public string Name { get; set; } = null!;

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
    public string Description { get; set; } = null!;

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
    public string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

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
    public string Name { get; set; } = null!;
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

    public string ProductName { get; set; } = null!;

    public string? Descriptions { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = """
        SELECT p.ProductId AS ProductId, p.ProductName AS ProductName, (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC) FROM {{schema}}.ShopOrderLines AS ol WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
        FROM {{schema}}.ShopProducts AS p
        WHERE p.UnitPrice > 20
        """;

    public static IQueryable<FindResultRow> FindResult(DbContext ctx)
        => ctx.Database.SqlQueryRaw<FindResultRow>(Sql);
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
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindResult is a SQL query: its correlated STRING_AGG ... WITHIN GROUP (ORDER BY LineNumber) subquery is not reliably expressible in LINQ, so it is run through SqlQueryRaw with the SQL text unchanged, which keeps the ordering and the semantics of the source.",
    "The SQL text is kept in the .cs query file as a constant, because the caller compiles the .cs files and the .sql file is supplied as the SqlQuery statement. The two copies are identical.",
    "FindResultRow is a result class, not a table. It is marked [NotMapped] so that the caller does not register it as an entity type (it has no key). SqlQueryRaw<T> is assumed to accept an unmapped, keyless result type with settable properties named as the columns.",
    "Descriptions is string? because STRING_AGG over zero rows yields NULL; ProductName and ProductId are non-nullable as in the table.",
    "The query method is named FindResult and lives in the public static class FindResultQuery, so the class name does not clash with the method name.",
    "Entity classes are kept in one file, Shop.cs, with the names of the input. Every class is mapped to its table in the schema {{schema}} with [Table].",
    "ShopCustomers.CustomerId is IDENTITY and is mapped with DatabaseGeneratedOption.Identity. The other tables have no IDENTITY in the DDL and are mapped with DatabaseGeneratedOption.None on their single-column keys, so EF Core generates no values.",
    "Composite keys are declared with [PrimaryKey] in the order of the DDL primary key, and no [Key] is put on their properties.",
    "Column types are given explicitly where the EF Core default would differ from the DDL: datetime2(3) for PlacedAt, decimal(18,4) for the UnitPrice columns, and varchar(32) for Sku. Other string and numeric types follow the EF Core defaults, which match the DDL.",
    "Navigation properties and the foreign keys were not added. The DDL foreign keys stay in the database, and the queries do not need navigations. Adding navigations would change the classes beyond the input.",
    "Properties that are non-nullable reference types are initialised with null! to avoid compiler warnings about uninitialised members. This does not change the mapping.",
    "The ordering of the aggregated descriptions follows the SQL as written, so when lines of different orders share a LineNumber, the relative order of those lines is as nondeterministic as in the source; the translation does not change that."
  ]
}
```