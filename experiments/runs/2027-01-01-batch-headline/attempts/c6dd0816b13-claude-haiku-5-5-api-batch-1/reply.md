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
    private const string FindResultSql = """
SELECT p.ProductId AS ProductId, p.ProductName AS ProductName, (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC) FROM [{{schema}}].[ShopOrderLines] AS ol WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.UnitPrice > 20
""";

    public static IQueryable<FindResultRow> FindResult(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindResultRow>(FindResultSql);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT p.ProductId AS ProductId, p.ProductName AS ProductName, (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC) FROM [{{schema}}].[ShopOrderLines] AS ol WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.UnitPrice > 20
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact version is not identified in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input FindResult.sql is a Dapper query with a correlated STRING_AGG ... WITHIN GROUP subquery; it is kept as SQL and run through Database.SqlQueryRaw<FindResultRow>, because the ordered string aggregation is not relied upon to translate from LINQ.",
    "FindResultRow is a public class marked [NotMapped], so the caller does not register it as an entity type; it exists only as the result type of the raw SQL query. Its members ProductId, ProductName and Descriptions match the column names of the query.",
    "The SQL text is embedded in FindResult.cs as a raw string literal and also delivered as FindResult.sql; both use [{{schema}}] in brackets in place of the unbracketed {{schema}} of the input, which names the same schema.",
    "The input declares no foreign-key navigation properties, so the entity classes carry no navigations and the foreign keys of the tables (ShopOrders to ShopCustomers, ShopOrderLines to ShopOrders and ShopProducts, ShopOrderLineAllocations to ShopOrderLines, ShopDepartments self-reference, ShopProductLinks to ShopProducts) are not modelled as EF relationships; they are not needed by the query.",
    "ShopCustomers.CustomerId is an IDENTITY column and is declared with DatabaseGenerated Identity. ShopProducts.ProductId, ShopDepartments.DepartmentId and ShopProductLinks.LinkId are plain primary keys without IDENTITY and are declared with DatabaseGenerated None.",
    "Composite keys use [PrimaryKey] with the key columns in the order of the database primary key: (CompanyId, OrderId), (CompanyId, OrderId, LineNumber) and (CompanyId, OrderId, LineNumber, AllocationId).",
    "Column types are pinned with TypeName to match the database: datetime2(3) for PlacedAt, decimal(18,4) for the UnitPrice and decimal columns, and varchar(32) for Sku. Required string columns are non-nullable with [Required] and [MaxLength]; nullable columns are nullable string or int with [MaxLength] where a length applies.",
    "Non-nullable string properties are initialised with null! to avoid nullable warnings; the property names and the class names are kept as in the input.",
    "The column names are the property names, so no [Column] name is given.",
    "Shop.cs keeps the namespace Shop and carries the using directives its attributes need; the caller's implicit usings supply System, System.Collections.Generic and System.Linq, and the query file relies on them for IQueryable.",
    "The input has no other queries, so FindResult is the only query file and the only SqlQuery file."
  ]
}
```