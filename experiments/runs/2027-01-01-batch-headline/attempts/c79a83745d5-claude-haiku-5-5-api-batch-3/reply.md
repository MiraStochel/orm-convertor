FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [Column("CustomerId")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CustomerId { get; set; }

    [Required]
    [Column("Name")]
    public string Name { get; set; } = null!;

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
[PrimaryKey("CompanyId", "OrderId")]
public class ShopOrder
{
    [Column("CompanyId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey("CompanyId", "OrderId", "LineNumber")]
public class ShopOrderLine
{
    [Column("CompanyId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LineNumber { get; set; }

    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [Column("Description")]
    public string Description { get; set; } = null!;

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
[PrimaryKey("CompanyId", "OrderId", "LineNumber", "AllocationId")]
public class ShopOrderLineAllocation
{
    [Column("CompanyId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LineNumber { get; set; }

    [Column("AllocationId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
    [Column("ProductId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ProductId { get; set; }

    [Required]
    [Column("ProductName")]
    public string ProductName { get; set; } = null!;

    [Required]
    [Column("Sku")]
    public string Sku { get; set; } = null!;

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
    [Column("DepartmentId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public int? ParentDepartmentId { get; set; }

    [Required]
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
    [Column("LinkId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
        public long Lines { get; set; }

        public long? Quantity { get; set; }
    }

    public static IQueryable<FindResultRow> FindResult(DbContext ctx)
    {
        const string sql = "SELECT CAST(COUNT_BIG(*) AS bigint) AS [Lines], CAST(SUM(CAST([Quantity] AS bigint)) AS bigint) AS [Quantity] FROM [{{schema}}].[ShopOrderLines] WHERE [Quantity] > 5";
        return ctx.Database.SqlQueryRaw<FindResultRow>(sql);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT CAST(COUNT_BIG(*) AS bigint) AS [Lines], CAST(SUM(CAST([Quantity] AS bigint)) AS bigint) AS [Quantity] FROM [{{schema}}].[ShopOrderLines] WHERE [Quantity] > 5
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is written as [{{schema}}].[TableName] or with Schema = \"{{schema}}\", as required; the placeholder is used unchanged.",
    "The namespace is Shop, from the Java package Shop.",
    "Entity properties keep the Java field names and are public get/set properties; Java int/Integer for non-null columns maps to int, and Integer for the nullable ParentDepartmentId, Notes and AllocatedQuantity-free nullable columns maps to int?/string? as the nullable flag indicates.",
    "ShopCustomer.CustomerId is an identity column (GenerationType.IDENTITY). All other primary key columns have no generation in the source, so they are marked DatabaseGenerated.None.",
    "Composite keys use [PrimaryKey] with the key property names in the order of the Java @Id fields; the nested CustomerOrderId, OrderLineId and OrderLineAllocationId classes (IdClass) are not translated because EF Core does not need them and they are not entities.",
    "Column types and lengths are not given in the source, so no TypeName or MaxLength is set: EF Core defaults apply (decimal(18,2) for decimal, datetime2 for DateTime, nvarchar(max) for string). The values read are not affected for the comparison, but writes would be, which the caller does not perform.",
    "Required is set on the non-nullable Java String properties (nullable = false) and string types are declared non-nullable with null! initialisation.",
    "Boolean Java fields map to bool (SQL bit).",
    "FindResult is a JPQL aggregate without GROUP BY, which returns exactly one row even when no row matches (count 0, sum null). A LINQ GroupBy would return no rows for an empty set, so the query is written as SQL through Database.SqlQueryRaw with the same SQL in FindResult.sql.",
    "To match JPA semantics, count is returned as bigint (Long) and the sum is computed over bigint and returned as long?, so Quantity is nullable for an empty match.",
    "FindResultRow is an unmapped result type nested in the static class FindResultQuery; it relies on the EF Core 8+ support for SqlQueryRaw with types not in the model, and the caller does not register it because it is not in an entity file.",
    "The static class is named FindResultQuery, because a member cannot have the same name as its enclosing type, while the method keeps the query name FindResult."
  ]
}
```