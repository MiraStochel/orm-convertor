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

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = """
        SELECT r.ProductId AS ProductId, r.LineNumber AS LineNumber, r.Quantity AS Quantity
        FROM (
            SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.Quantity AS Quantity,
                   ROW_NUMBER() OVER (PARTITION BY ol.ProductId ORDER BY ol.Quantity DESC, ol.LineNumber ASC) AS RowNumber
            FROM [{{schema}}].[ShopOrderLines] AS ol
        ) AS r
        WHERE r.RowNumber = 1
        """;

    public sealed class FindResultRow
    {
        public int ProductId { get; set; }

        public int LineNumber { get; set; }

        public int Quantity { get; set; }
    }

    public static IQueryable<FindResultRow> FindResult(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindResultRow>(Sql);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT r.ProductId AS ProductId, r.LineNumber AS LineNumber, r.Quantity AS Quantity
FROM (
    SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.Quantity AS Quantity,
           ROW_NUMBER() OVER (PARTITION BY ol.ProductId ORDER BY ol.Quantity DESC, ol.LineNumber ASC) AS RowNumber
    FROM [{{schema}}].[ShopOrderLines] AS ol
) AS r
WHERE r.RowNumber = 1
```

REPORT:
```json
{
  "model": "Claude (Anthropic large language model; exact version not verifiable from within this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindResult.sql is translated as SqlQueryRaw with the same statement rather than as LINQ, because ROW_NUMBER ties are resolved by the source SQL itself and LINQ would return all tied rows or a different one.",
    "The source CTE was rewritten as an equivalent derived table, because EF Core wraps SqlQueryRaw text in a subquery and SQL Server rejects WITH inside a derived table. The rows are the same.",
    "The SQL text is embedded as a private constant in FindResult.cs and also provided as FindResult.sql; the two are identical.",
    "The result class FindResultRow is nested inside FindResultQuery, so it is not a top-level public class of an entity file and is not registered as an entity type.",
    "The {{schema}} placeholder is written in bracketed form ([{{schema}}].[ShopOrderLines]) in the SQL text, and in the Table attributes as Schema = \"{{schema}}\".",
    "Ties in ROW_NUMBER (same ProductId, Quantity and LineNumber in different orders or companies) are resolved nondeterministically by SQL Server, as in the source; the translation does not add an ordering beyond the source.",
    "No navigation properties are added, so the foreign keys of the tables are not mapped as EF Core relationships; the query does not need them.",
    "Single-column integer keys that are not IDENTITY in the tables (ShopProducts, ShopDepartments, ShopProductLinks) carry DatabaseGenerated None; ShopCustomers.CustomerId carries Identity.",
    "Composite keys are declared with PrimaryKey in the column order of the table constraints.",
    "Column types are set by TypeName where the default mapping differs: varchar(32) for Sku, decimal(18,4) for UnitPrice, datetime2(3) for PlacedAt.",
    "Non-nullable reference properties are initialised with null! to avoid nullable warnings; Required and MaxLength attributes match the NOT NULL and length constraints.",
    "The caller supplies the schema name as a plain identifier that needs no escaping beyond the brackets used."
  ]
}
```