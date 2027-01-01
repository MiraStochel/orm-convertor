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

    [Column("Name")]
    public string Name { get; set; } = string.Empty;

    [Column("Notes")]
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    [Key]
    [Column("CompanyId", Order = 0)]
    public int CompanyId { get; set; }

    [Key]
    [Column("OrderId", Order = 1)]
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

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    [Key]
    [Column("CompanyId", Order = 0)]
    public int CompanyId { get; set; }

    [Key]
    [Column("OrderId", Order = 1)]
    public int OrderId { get; set; }

    [Key]
    [Column("LineNumber", Order = 2)]
    public int LineNumber { get; set; }

    [Column("ProductId")]
    public int ProductId { get; set; }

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
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    [Key]
    [Column("CompanyId", Order = 0)]
    public int CompanyId { get; set; }

    [Key]
    [Column("OrderId", Order = 1)]
    public int OrderId { get; set; }

    [Key]
    [Column("LineNumber", Order = 2)]
    public int LineNumber { get; set; }

    [Key]
    [Column("AllocationId", Order = 3)]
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
    public int ProductId { get; set; }

    [Column("ProductName")]
    public string ProductName { get; set; } = string.Empty;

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
    [Column("DepartmentId")]
    public int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public int? ParentDepartmentId { get; set; }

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
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT p.ProductName AS ProductName, ol.Description AS Description
            FROM [{{schema}}].[ShopProducts] AS p
            LEFT JOIN [{{schema}}].[ShopOrderLines] AS ol
                ON ol.ProductId = p.ProductId
               AND p.ProductId IN (SELECT l.ProductId FROM [{{schema}}].[ShopOrderLines] AS l WHERE l.Quantity > 5)
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each JPA entity maps to a plain C# class with the same name, in namespace Shop (from package Shop); properties keep the Java field names, which equal the column names, so Dapper maps by name.",
    "Table mappings are expressed with System.ComponentModel.DataAnnotations.Schema.TableAttribute with Schema = \"{{schema}}\"; Key, Column and DatabaseGenerated attributes are informational, since Dapper ignores them.",
    "Composite keys (ShopOrder, ShopOrderLine, ShopOrderLineAllocation) are marked with [Key] and Column Order; the Java @IdClass nested key classes are not translated because Dapper needs no key class.",
    "Java Integer/int map to int, except nullable columns: ShopDepartments.ParentDepartmentId maps to int? and ShopOrderLineAllocations.Notes and ShopCustomers.Notes map to string?.",
    "NOT NULL string columns are non-nullable string properties initialized to string.Empty to avoid nullable-reference warnings.",
    "Java LocalDateTime maps to DateTime (DATETIME2(3)); BigDecimal maps to decimal (DECIMAL(18,4)); boolean maps to bool (BIT); String maps to string (NVARCHAR/VARCHAR).",
    "ShopCustomers.CustomerId is IDENTITY, marked with DatabaseGenerated(Identity); no other entity property is generated.",
    "The JPQL query is translated to T-SQL with the same tables and the same join structure: a LEFT JOIN whose ON clause keeps both the equality on ProductId and the IN subquery over ShopOrderLines with Quantity > 5; no ORDER BY is added, since the row order is not compared.",
    "The FindResult method takes IDbConnection connection only and returns List<dynamic> with the columns ProductName and Description; Description may be null because of the left join, which the dynamic rows carry as null.",
    "The query method lives in a class named FindResultQuery because C# does not allow a member to have the same name as its enclosing class; the method keeps the name FindResult.",
    "The SQL text is a raw string literal with schema-qualified table names written as [{{schema}}].[Table], and no parameters are passed, so Query<dynamic>(sql) is called without an anonymous parameter object.",
    "Only the using directives needed by each file are written (System.ComponentModel.DataAnnotations, System.ComponentModel.DataAnnotations.Schema, System.Data, Dapper); the implicit usings of System.Collections.Generic and System.Linq supply List<T> and ToList()."
  ]
}
```