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
    public string Name { get; set; } = string.Empty;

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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("Description")]
    public string Description { get; set; } = string.Empty;

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [MaxLength(32)]
    [Column("Sku", TypeName = "varchar(32)")]
    public string Sku { get; set; } = string.Empty;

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
    public string Name { get; set; } = string.Empty;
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
        public decimal UnitPrice { get; set; }
        public decimal AveragePrice { get; set; }
    }

    public static IQueryable<FindResultRow> FindResult(DbContext ctx)
    {
        const string sql = """
            SELECT a.ProductId AS ProductId, a.LineNumber AS LineNumber, a.UnitPrice AS UnitPrice, a.AveragePrice AS AveragePrice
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
SELECT a.ProductId AS ProductId, a.LineNumber AS LineNumber, a.UnitPrice AS UnitPrice, a.AveragePrice AS AveragePrice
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
  "model": "Claude (Anthropic); exact version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are public classes in namespace Shop with attributes only; Java package Shop maps to namespace Shop.",
    "Java classes ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId and ShopOrderLineAllocation.OrderLineAllocationId are not translated as separate classes; composite keys are declared with [PrimaryKey] on the entity, as the role text prescribes.",
    "Single-column keys declared as non-identity (ShopProducts, ShopDepartments, ShopProductLinks) and all composite key columns carry DatabaseGenerated None, since the tables define no IDENTITY on them. ShopCustomers.CustomerId is IDENTITY and keeps DatabaseGeneratedOption.Identity, as the Java source does.",
    "Java relationships are only scalar foreign-key columns in the source, so no navigation properties or relationship configuration are added.",
    "Column types are set with TypeName where the default mapping differs from the table: varchar(32) for Sku, decimal(18,4) for money columns, datetime2(3) for PlacedAt. String lengths use MaxLength; Required on non-nullable strings; nullable columns are nullable C# types.",
    "The Java boolean fields map to non-nullable bool (BIT NOT NULL).",
    "FindResult is written as raw SQL because Entity Framework Core LINQ cannot express AVG with a PARTITION BY window. The translation uses SqlQueryRaw with the result type FindResultQuery.FindResultRow, a nested public class of the query file, so it is not an entity file and the caller does not register it. Entity Framework Core 8 and later accept an unmapped, keyless result type for SqlQueryRaw.",
    "The source JPQL uses a WITH (CTE) clause. A CTE inside the subquery that Entity Framework Core creates around raw SQL is not valid T-SQL, so the CTE is replaced by an equivalent derived table with the same expressions: the window AVG over ShopOrderLines partitioned by ProductId, cast to DECIMAL(38,6) (the source's BigDecimal(38,6)), then filtered by UnitPrice greater than AveragePrice.",
    "The name of the static class holding the query method is FindResultQuery, because a member cannot carry the name of its enclosing class and the method is named FindResult.",
    "The SQL in FindResult.sql is the same text as the raw string in FindResult.cs, with the schema placeholder left in place.",
    "The query method returns IQueryable<FindResultQuery.FindResultRow>; it returns the query without running it and does not track entities.",
    "The Java field names are kept as C# property names, and the Java package Shop is the C# namespace Shop."
  ]
}
```