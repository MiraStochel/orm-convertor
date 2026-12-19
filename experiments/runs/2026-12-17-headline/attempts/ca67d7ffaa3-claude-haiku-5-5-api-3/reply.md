FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindListAggregationOverACorrelatedSubquery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindListAggregationOverACorrelatedSubqueryQuery
{
    public static List<dynamic> FindListAggregationOverACorrelatedSubquery(IDbConnection connection)
    {
        const string sql = """
            SELECT p.ProductId AS ProductId, p.ProductName AS ProductName, (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC) FROM [{{schema}}].[ShopOrderLines] AS ol WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.UnitPrice > 20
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
    "Entity property types follow the DDL: NOT NULL columns map to non-nullable types (int, bool, decimal, DateTime, string) and NULL columns map to nullable types (int?, string?). Java Integer and int both map to int for NOT NULL columns.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings.",
    "DATETIME2(3) maps to DateTime and DECIMAL(18,4) maps to decimal.",
    "Each entity carries a System.ComponentModel.DataAnnotations.Schema [Table] attribute with the table name and Schema = \"{{schema}}\". Dapper does not read this attribute; it is only the schema annotation the rules ask for.",
    "The resultMap id and result elements in ShopMapper.xml are not translated as code, because Dapper maps result columns to properties by name. Composite primary keys are not declared with [Key] attributes.",
    "ShopMapper.xml contains no query, so it produces no query file; only the seven entity classes it describes are produced.",
    "The one query file keeps the MyBatis query name. Its class is named FindListAggregationOverACorrelatedSubqueryQuery because a member cannot share the name of its enclosing class.",
    "The query returns a projection (ProductId, ProductName, Descriptions), so the method returns List<dynamic> and does not use the ShopProduct entity, even though the MyBatis resultType names ShopProduct.",
    "The MyBatis XML entity &gt; is written as > in the SQL text, which is the same comparison.",
    "The SQL text uses bracketed identifiers, [{{schema}}].[Table], in the style of the DDL. The schema placeholder is written in every table reference.",
    "The query takes no parameters, so Dapper is called without an anonymous parameter object. Results are buffered with ToList().",
    "Descriptions is NULL for products with no matching order lines, because STRING_AGG over an empty set returns NULL. Dapper maps this to null in the dynamic row.",
    "The implicit usings System, System.Collections.Generic and System.Linq are not repeated in the files, since the caller supplies them."
  ]
}
```