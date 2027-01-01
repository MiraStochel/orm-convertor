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
    [Column("Name")]
    public string Name { get; set; } = string.Empty;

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

    [Column("PlacedAt")]
    public DateTime PlacedAt { get; set; }

    [Column("IsCancelled")]
    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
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
    [Column("Description")]
    public string Description { get; set; } = string.Empty;

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice")]
    public decimal UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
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
    [Column("ProductName")]
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [Column("Sku")]
    public string Sku { get; set; } = string.Empty;

    [Column("UnitPrice")]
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
    private const string Sql = """
        SELECT a.ProductId, a.LineNumber, a.UnitPrice, a.AveragePrice
        FROM (
            SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.UnitPrice AS UnitPrice,
                   CAST(AVG(ol.UnitPrice) OVER (PARTITION BY ol.ProductId) AS decimal(38,6)) AS AveragePrice
            FROM [{{schema}}].[ShopOrderLines] AS ol
        ) AS a
        WHERE a.UnitPrice > a.AveragePrice
        """;

    public sealed class Row
    {
        public int ProductId { get; set; }

        public int LineNumber { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal AveragePrice { get; set; }
    }

    public static IQueryable<FindResultQuery.Row> FindResult(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindResultQuery.Row>(Sql);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT a.ProductId, a.LineNumber, a.UnitPrice, a.AveragePrice
FROM (
    SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.UnitPrice AS UnitPrice,
           CAST(AVG(ol.UnitPrice) OVER (PARTITION BY ol.ProductId) AS decimal(38,6)) AS AveragePrice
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
    "Every table is written as [{{schema}}].[Table] in SQL and as Schema = \"{{schema}}\" in the [Table] attribute.",
    "Java Integer and boolean fields are mapped to non-nullable int and bool; Java fields without nullable=false (Notes, ParentDepartmentId, and the Notes of ShopOrderLineAllocation) are nullable reference or nullable value types.",
    "Java String fields with nullable=false are mapped with [Required] and a string.Empty initializer to satisfy nullable reference types; Java fields without nullable=false are string? and carry no [Required].",
    "ShopCustomer.CustomerId is an identity column (GenerationType.IDENTITY) and is mapped with DatabaseGeneratedOption.Identity.",
    "The other entities have no generated key in the Java source, so their key properties are mapped with DatabaseGeneratedOption.None, which also prevents EF Core from assuming identity for integer keys.",
    "Composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation replace the Java @IdClass with the [PrimaryKey] attribute of Microsoft.EntityFrameworkCore, with the key properties in the order of the Java @Id fields.",
    "The nested Java key classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated, because EF Core needs no key class for [PrimaryKey]; translating them as public classes would have registered them as entity types.",
    "Java LocalDateTime maps to DateTime and Java BigDecimal maps to decimal; the database column types are assumed to be datetime2 and decimal, and no [Column(TypeName)] is set, because the translation creates no schema and no query passes a parameter of these types.",
    "FindResult uses a window function over PARTITION BY, which LINQ cannot express, so it is written as SQL through SqlQueryRaw; the Hibernate CTE is rewritten as a derived table, because SQL Server does not accept WITH inside the derived table that EF Core wraps around a raw SQL query.",
    "The SQL has no trailing semicolon, because EF Core wraps it in parentheses when it composes the query.",
    "The cast BigDecimal(38,6) of the Hibernate query is translated to decimal(38,6) in T-SQL.",
    "The static class of the query is named FindResultQuery, because a member named FindResult cannot share the name of its enclosing class in C#; the method keeps the name FindResult.",
    "The projection class Row is nested in FindResultQuery with the members ProductId, LineNumber, UnitPrice and AveragePrice; it is not an entity file, so the caller does not register it, and SqlQueryRaw accepts it as an unmapped result type.",
    "The code uses no tracking-specific or split-query behaviour beyond the default of the caller; no parameters are used in any query, so the raw SQL has no parameter placeholders."
  ]
}
```