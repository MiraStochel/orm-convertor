FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name")]
    public string Name { get; set; } = null!;

    [MaxLength(400)]
    [Column("Notes")]
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("PlacedAt", TypeName = "datetime2(3)")]
    public DateTime PlacedAt { get; set; }

    [Column("IsCancelled")]
    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("Description")]
    public string Description { get; set; } = null!;

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [Column("AllocationId")]
    public int AllocationId { get; set; }

    [Column("AllocatedQuantity")]
    public int AllocatedQuantity { get; set; }

    [MaxLength(400)]
    [Column("Notes")]
    public string? Notes { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("ProductName")]
    public string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    [Column("Sku", TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("DepartmentId")]
    public int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public int? ParentDepartmentId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name")]
    public string Name { get; set; } = null!;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LinkId")]
    public int LinkId { get; set; }

    [Column("FromProductId")]
    public int FromProductId { get; set; }

    [Column("ToProductId")]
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

    public int LineNumber { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal AveragePrice { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable<FindResultRow> FindResult(DbContext ctx)
    {
        const string sql = """
            SELECT a.ProductId, a.LineNumber, a.UnitPrice, a.AveragePrice
            FROM (
                SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.UnitPrice AS UnitPrice,
                       CAST(AVG(ol.UnitPrice) OVER (PARTITION BY ol.ProductId) AS DECIMAL(38,6)) AS AveragePrice
                FROM [{{schema}}].[ShopOrderLines] AS ol
            ) AS a
            WHERE a.UnitPrice > a.AveragePrice
            """;

        return ctx.Database.SqlQueryRaw<FindResultRow>(sql);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT a.ProductId, a.LineNumber, a.UnitPrice, a.AveragePrice
FROM (
    SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.UnitPrice AS UnitPrice,
           CAST(AVG(ol.UnitPrice) OVER (PARTITION BY ol.ProductId) AS DECIMAL(38,6)) AS AveragePrice
    FROM [{{schema}}].[ShopOrderLines] AS ol
) AS a
WHERE a.UnitPrice > a.AveragePrice
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not stated to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is mapped with [Table(..., Schema = \"{{schema}}\")]; the entity classes have no navigation properties, because the input maps no associations, so the foreign keys are not configured as relationships.",
    "Composite keys use the [PrimaryKey] attribute of Microsoft.EntityFrameworkCore on the class, listing the key properties in the order of the Java @IdClass fields.",
    "ShopCustomers.CustomerId is an identity column (DatabaseGenerated Identity); the other integer keys are not generated (DatabaseGenerated None for single keys, and composite keys are not generated by convention).",
    "Java Integer key and non-null columns are mapped to C# int, and nullable columns to nullable C# types; Java boolean maps to bool, LocalDateTime to DateTime with TypeName datetime2(3), and BigDecimal to decimal with the TypeName of the SQL column (decimal(18,4)).",
    "ShopProducts.Sku is VARCHAR(32) and is mapped with TypeName varchar(32); NVARCHAR columns use MaxLength only.",
    "The Java entity classes have no explicit Java type for the primary keys; the C# entities use int for them, since all key columns are NOT NULL.",
    "The FindResult query uses a window function (AVG OVER PARTITION BY), which LINQ to Entity Framework Core cannot translate, so it is written as SQL through Database.SqlQueryRaw<FindResultRow>. The SQL is a derived table instead of a CTE, so that the statement stays valid if EF Core wraps it in a subquery.",
    "The result type FindResultRow is marked [NotMapped] so that the caller does not register it as an entity type; SqlQueryRaw maps its properties by column name.",
    "The Hibernate cast of the average to BigDecimal(38,6) is translated to CAST(... AS DECIMAL(38,6)) in T-SQL, and the comparison UnitPrice > AveragePrice stays in the database as in the source.",
    "The SQL text of the SqlQuery file is also embedded as a constant in FindResult.cs, because the caller compiles the C# file as it is.",
    "The result rows are not ordered, since the order of the rows is not compared.",
    "The schema placeholder {{schema}} is written in every table annotation and in the SQL text, as the instructions require."
  ]
}
```