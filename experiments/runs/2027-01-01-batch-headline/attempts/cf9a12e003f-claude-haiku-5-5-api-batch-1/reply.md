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

FILE: FindResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<ShopDepartment> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT d.[DepartmentId], d.[ParentDepartmentId], d.[Name]
            FROM [{{schema}}].[ShopDepartments] AS d
            WHERE d.[DepartmentId] < ALL (
                SELECT c.[ParentDepartmentId]
                FROM [{{schema}}].[ShopDepartments] AS c
                WHERE c.[DepartmentId] > d.[DepartmentId])
            """;

        return connection.Query<ShopDepartment>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic model; exact version not certain from my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each JPA entity is translated to a plain C# class with one property per mapped column, named as the column and typed as the column's SQL type maps in .NET (INT to int, INT NULL to int?, NVARCHAR/VARCHAR to string, non-null strings initialised to string.Empty, nullable NVARCHAR to string?, DECIMAL to decimal, BIT to bool, DATETIME2 to DateTime). No attributes are used, since Dapper maps by property name with DefaultTypeMap.MatchNamesWithUnderscores = false.",
    "The Java @IdClass key classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated: Dapper does not need key classes, and the entity classes carry the composite key columns as plain properties.",
    "The Java field names are kept as C# property names (CompanyId, OrderId, ...), as the input names them; the ShopCustomer.Name and similar non-null string properties are initialised to string.Empty to avoid nullable warnings.",
    "The JPQL query FindResult is translated to T-SQL with the same predicate: d.DepartmentId < ALL (subquery on ParentDepartmentId with DepartmentId greater than the outer one). The SQL ALL semantics are kept, including the empty-set case (true) and the NULL case in ParentDepartmentId (row excluded when a NULL comparison is the only non-false result). The JPQL-to-SQL translation by EclipseLink is assumed to produce this same predicate.",
    "The query class is named FindResultQuery, because a static class named FindResult with a method named FindResult would be a compile error (member name equal to enclosing type name). The method is named FindResult as the brief requires, and it takes only IDbConnection connection, since the query has no parameters.",
    "The query returns whole ShopDepartment entities, and Dapper maps the selected columns DepartmentId, ParentDepartmentId and Name to the properties by name.",
    "The raw string literal keeps the placeholder {{schema}} as written, in the table names of the SQL text, as the brief requires.",
    "The SQL text uses bracketed identifiers and a table alias; it runs in the default session settings of the caller, and Dapper uses buffered Query<T> with no transaction, as the caller provides none.",
    "The ordering of the result rows is not specified, since the caller does not compare it.",
    "The explicit using directives are limited to Dapper and System.Data; System, System.Collections.Generic and System.Linq are provided by the caller as implicit usings, so they are not repeated. The entity files need no using directive, since DateTime and decimal are in System."
  ]
}
```