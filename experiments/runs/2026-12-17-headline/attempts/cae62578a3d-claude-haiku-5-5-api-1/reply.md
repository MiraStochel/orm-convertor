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

FILE: FindSubqueryAsTheRightSideOfIn.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindSubqueryAsTheRightSideOfInQuery
{
    private const string Sql = """
        SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice
        FROM {{schema}}.ShopOrderLines AS ol
        WHERE ol.ProductId IN (SELECT p.ProductId FROM {{schema}}.ShopProducts AS p WHERE p.UnitPrice > 100)
        """;

    public static List<ShopOrderLine> FindSubqueryAsTheRightSideOfIn(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not confirmed by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each Java entity is translated to a plain C# class with the same name; the Java @IdClass composite-key helper classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated, because Dapper maps by column name and needs no key class.",
    "Each entity has a Table attribute from System.ComponentModel.DataAnnotations.Schema with the schema written as {{schema}}; Dapper core does not read it, so it documents the mapping only.",
    "Primary-key columns and columns marked nullable = false map to non-nullable C# types (int, string, decimal, bool, DateTime); the Notes columns and ParentDepartmentId, which have no nullable = false, map to nullable types (string?, int?). Java primitive int and boolean map to int and bool.",
    "Non-nullable string properties are initialised to string.Empty to satisfy nullable reference type checking.",
    "The Java LocalDateTime maps to DateTime and BigDecimal maps to decimal, as the closest .NET equivalents.",
    "The JPQL query is translated to T-SQL with the two tables written as {{schema}}.ShopOrderLines and {{schema}}.ShopProducts; the literal 100 is kept as written in the JPQL, and the subquery is kept as an IN subquery.",
    "The query class is named FindSubqueryAsTheRightSideOfInQuery, because a C# member cannot have the same name as its enclosing type; the public static method keeps the required name FindSubqueryAsTheRightSideOfIn.",
    "The query method returns the rows as List<ShopOrderLine>, mapping the seven selected columns onto the seven properties of ShopOrderLine, and takes only the IDbConnection parameter, since the source query has no parameters.",
    "The result column names are the same as the entity property names, so Dapper's default name mapping applies without aliases.",
    "The implicit usings System, System.Collections.Generic and System.Linq supply List<T> and ToList(); only Dapper and System.Data are declared in the query file.",
    "Row order is not preserved by the query, since the source JPQL has no ORDER BY and the caller does not compare order."
  ]
}
```