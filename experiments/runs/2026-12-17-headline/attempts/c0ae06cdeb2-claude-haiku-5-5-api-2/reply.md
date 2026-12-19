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

FILE: FindRoundingAndSquareRoot.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindRoundingAndSquareRootQuery
{
    private const string Sql =
        "SELECT p.ProductId AS ProductId, " +
        "ROUND(p.UnitPrice, 0) AS RoundedPrice, " +
        "SQRT(p.UnitPrice) AS PriceRoot " +
        "FROM {{schema}}.ShopProducts AS p " +
        "WHERE ROUND(p.UnitPrice, 0) > 50";

    public static List<dynamic> FindRoundingAndSquareRoot(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql, new { }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (specific version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Dapper maps columns to properties by case-insensitive name, so the entity classes keep the Java property names and need no mapping attributes; the Table attribute from System.ComponentModel.DataAnnotations.Schema is only a schema annotation, carries {{schema}} as required, and is ignored by Dapper.",
    "Java Integer columns that are not nullable map to int; the nullable Integer column ParentDepartmentId maps to int?; the nullable String columns Notes map to string?; non-nullable String columns map to string initialized to string.Empty.",
    "Java boolean maps to bool, LocalDateTime maps to DateTime, and BigDecimal maps to decimal.",
    "The composite-key classes (the nested CustomerOrderId, OrderLineId and OrderLineAllocationId classes behind @IdClass) are not translated, because Dapper does not need key classes and the entity classes only carry the columns.",
    "The JPQL functions round(x, 0) and sqrt(x) pass through EclipseLink to SQL Server as ROUND(x, 0) and SQRT(x); ROUND on decimal keeps SQL Server's default rounding (half away from zero), and SQRT converts the decimal argument implicitly to float, so PriceRoot arrives as a double.",
    "The JPQL FROM clause over the entity ShopProduct is translated to the table {{schema}}.ShopProducts, and the alias p is kept; the WHERE clause repeats the ROUND expression as in the source.",
    "The query has no parameters, so the method is called with the connection only and passes an empty anonymous object to Dapper; the method returns the rows as List<dynamic> with the column names ProductId, RoundedPrice and PriceRoot.",
    "The source JPQL has no ORDER BY, so the translation has none either; the row order is not compared.",
    "The {{schema}} placeholder is written as a plain identifier prefix (schema.table) in the SQL text, and it is assumed that the replaced value is a valid unquoted SQL Server schema name.",
    "The query class is named FindRoundingAndSquareRootQuery to avoid a name clash with the method FindRoundingAndSquareRoot; the public method keeps the name the source query has."
  ]
}
```