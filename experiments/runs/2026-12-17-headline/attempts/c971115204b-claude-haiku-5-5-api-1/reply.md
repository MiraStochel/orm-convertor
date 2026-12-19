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

FILE: FindRoundingAndSquareRootQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindRoundingAndSquareRootQuery
{
    public static List<dynamic> FindRoundingAndSquareRoot(IDbConnection connection)
    {
        const string sql = """
            SELECT p.ProductId AS ProductId,
                   ROUND(p.UnitPrice, 0) AS RoundedPrice,
                   SQRT(p.UnitPrice) AS PriceRoot
            FROM {{schema}}.ShopProducts AS p
            WHERE ROUND(p.UnitPrice, 0) > 50
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The mapping file and the entity classes were translated as one entity file per class; the Shop.cs entity classes were kept with their names, namespace and property names.",
    "Each entity carries a [Table] attribute with Schema = \"{{schema}}\" taken from the mapping file; Dapper does not read it.",
    "Non-nullable string properties carry = string.Empty to avoid nullable warnings; nullable columns (Notes, the Notes of ShopOrderLineAllocation, ParentDepartmentId) are string? and int? as in the input.",
    "Composite keys are not declared in the entities; Dapper needs no key attribute for these queries, and the query selects only the projection.",
    "The HQL round(p.UnitPrice, 0) is translated to T-SQL ROUND(p.UnitPrice, 0), which is the function NHibernate emits for SQL Server; the decimal result is kept.",
    "The HQL sqrt(p.UnitPrice) is translated to SQRT(p.UnitPrice); SQL Server converts the decimal argument implicitly to float, as NHibernate's SQL does, so PriceRoot is a float.",
    "The WHERE clause keeps ROUND(p.UnitPrice, 0) > 50 unchanged, so the same rows are selected.",
    "The table is referenced as {{schema}}.ShopProducts with no brackets, and the schema placeholder is replaced before compilation.",
    "The query method has no parameters beyond the connection, as the task states; no ORDER BY is added because the row order is not compared.",
    "The projection is returned as List<dynamic> via connection.Query<dynamic>(sql).ToList(), which buffers the rows.",
    "The query class is named FindRoundingAndSquareRootQuery because a class cannot share the name of its method.",
    "The SQL text is a C# 11 raw string literal in a const, so no interpolation or escaping of {{schema}} is involved."
  ]
}
```