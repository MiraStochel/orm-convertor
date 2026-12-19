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

FILE: FindQuantifiedComparisonOverAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindQuantifiedComparisonOverAllQueries
{
    private const string Sql = """
        SELECT d.DepartmentId, d.ParentDepartmentId, d.Name
        FROM {{schema}}.ShopDepartments AS d
        WHERE d.DepartmentId < ALL (
            SELECT c.ParentDepartmentId
            FROM {{schema}}.ShopDepartments AS c
            WHERE c.DepartmentId > d.DepartmentId)
        """;

    public static List<ShopDepartment> FindQuantifiedComparisonOverAll(IDbConnection connection)
    {
        return connection.Query<ShopDepartment>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java Integer identifiers and the non-nullable int columns are mapped to int; nullable columns are mapped to nullable types: ParentDepartmentId to int?, Notes to string?. Non-nullable strings get a string.Empty initializer; decimal maps BigDecimal; DateTime maps LocalDateTime; bool maps boolean.",
    "Entity classes are plain classes with no Dapper or table attributes; the table and schema mapping lives in the SQL text as {{schema}}.TableName, without brackets.",
    "The composite-key nested classes (IdClass targets) are not translated, because Dapper does not need key declarations and the query reads only ShopDepartment, which has a single-column key.",
    "Dapper maps result columns to entity properties by case-insensitive name; the SQL selects the columns under their exact column names.",
    "The JPQL 'd.DepartmentId < all (subquery)' is kept as the T-SQL quantified comparison '< ALL' with the same correlated subquery; SQL Server applies the same three-valued logic, so a NULL ParentDepartmentId in the subquery excludes the row as in the source, and an empty subquery yields all rows as in the source.",
    "The query class is named FindQuantifiedComparisonOverAllQueries because C# does not allow a member to have the same name as its enclosing type.",
    "The query method takes only the IDbConnection parameter, since the source query has no parameters; the caller opens the connection.",
    "The column PlacedAt is assumed to be a datetime-compatible type that Dapper maps to DateTime.",
    "No csproj, repository class, configuration or connection string is produced, as the specification requires."
  ]
}
```