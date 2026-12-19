FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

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
namespace Shop;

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
namespace Shop;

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
namespace Shop;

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
namespace Shop;

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindScalarSubquery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindScalarSubqueryQuery
{
    public static List<ShopOrderLine> FindScalarSubquery(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice
            FROM [{{schema}}].[ShopOrderLines] AS ol
            WHERE ol.UnitPrice > (SELECT AVG(p.UnitPrice) FROM [{{schema}}].[ShopProducts] AS p WHERE p.UnitPrice > 1)
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact version name not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the query findScalarSubquery is a query; the resultMap entries are not queries and are represented only through the entity classes.",
    "All seven Java entity classes are translated to entity classes, although only ShopOrderLine is returned by the query.",
    "Java Integer on NOT NULL columns maps to int; Integer on the nullable column ShopDepartment.ParentDepartmentId maps to int?; nullable NVARCHAR columns map to string?; NOT NULL NVARCHAR columns map to string initialized to string.Empty to avoid nullable warnings.",
    "Java boolean maps to bool (BIT NOT NULL), BigDecimal maps to decimal (DECIMAL(18,4)), LocalDateTime maps to DateTime (DATETIME2(3)).",
    "The query text keeps the source semantics: the scalar subquery AVG over ShopProducts with UnitPrice > 1 is compared with ShopOrderLines.UnitPrice; if the subquery yields NULL, no rows are returned, as in the source.",
    "SELECT * was replaced by an explicit column list in the table's column order (CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice), which is the order the caller reads.",
    "Table names are written as [{{schema}}].[TableName] in the SQL text.",
    "The query has no parameters, so the method takes only the IDbConnection; the result is materialized with ToList() from the implicit System.Linq using.",
    "Dapper maps columns to properties by case-insensitive name, as MyBatis auto-mapping does for resultType.",
    "The query container class is named FindScalarSubqueryQuery, since the method name FindScalarSubquery is used for the method itself.",
    "Dapper's default behavior of buffering the result is used; no transaction, command timeout or command type is set, matching the source."
  ]
}
```