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
[PrimaryKey("CompanyId", "OrderId")]
public class ShopOrder
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    [Column(TypeName = "datetime2(3)")]
    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey("CompanyId", "OrderId", "LineNumber")]
public class ShopOrderLine
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
[PrimaryKey("CompanyId", "OrderId", "LineNumber", "AllocationId")]
public class ShopOrderLineAllocation
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LineNumber { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
    public sealed class FindResultRow
    {
        public int ProductId { get; set; }
        public int LineNumber { get; set; }
        public int Quantity { get; set; }
    }

    public static IQueryable<FindResultRow> FindResult(DbContext ctx)
    {
        const string sql = """
            SELECT r.ProductId, r.LineNumber, r.Quantity
            FROM (
                SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.Quantity AS Quantity,
                       ROW_NUMBER() OVER (PARTITION BY ol.ProductId ORDER BY ol.Quantity DESC, ol.LineNumber ASC) AS RowNumber
                FROM {{schema}}.ShopOrderLines AS ol) AS r
            WHERE r.RowNumber = 1
            """;

        return ctx.Database.SqlQueryRaw<FindResultRow>(sql);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT r.ProductId, r.LineNumber, r.Quantity
FROM (
    SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.Quantity AS Quantity,
           ROW_NUMBER() OVER (PARTITION BY ol.ProductId ORDER BY ol.Quantity DESC, ol.LineNumber ASC) AS RowNumber
    FROM {{schema}}.ShopOrderLines AS ol) AS r
WHERE r.RowNumber = 1
```

REPORT:
```json
{
  "model": "Claude, an Anthropic model (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All entity classes of Shop.cs are kept in one entity file Shop.cs under namespace Shop; each class gets a [Table] attribute with Schema = \"{{schema}}\" and the table name of the SQL (ShopOrderLine maps to ShopOrderLines, and so on).",
    "Composite keys use [PrimaryKey] with string property names; every key property that is not a single identity key is marked DatabaseGenerated None, so EF Core does not assume identity columns. ShopCustomers.CustomerId is the only identity column and is marked Identity.",
    "Column types are stated explicitly to match the SQL types: varchar(32) for Sku, decimal(18,4) for the UnitPrice and datetime2(3) for PlacedAt; NVARCHAR lengths are given with MaxLength, and NOT NULL text columns are Required.",
    "No navigation properties and no relationship configuration are written: the foreign keys of the database are not mapped as EF Core relationships, because no query uses them and the rules forbid fluent configuration.",
    "Non-nullable string properties are initialised with null! to avoid nullable warnings; this does not change the mapping.",
    "FindResult.sql is a query over ShopOrderLines with ROW_NUMBER; its CTE (WITH) was rewritten as a derived table, because EF Core wraps SqlQueryRaw SQL in a subquery and SQL Server does not allow WITH inside a derived table. The rewritten query has the same semantics and returns the same rows.",
    "FindResult is written as SqlQueryRaw<FindResultRow> with the SQL embedded as a constant in FindResult.cs; the same SQL is in FindResult.sql. FindResultRow is a nested public class inside the query's static class, so it is not an entity type and is not registered.",
    "The method returns IQueryable<FindResultRow>; the caller reads the fields ProductId, LineNumber and Quantity by name.",
    "Ties in ROW_NUMBER (same ProductId, Quantity and LineNumber in different orders) give the same projected values, so the projected result is deterministic even though the chosen source row may differ.",
    "The DatabaseFacade.SqlQueryRaw of Entity Framework Core 8 or later is assumed to accept an unmapped result class, as the database result needs no key and no model entry."
  ]
}
```