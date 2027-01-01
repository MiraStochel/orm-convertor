FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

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

public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}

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
    private const string Sql = """
        SELECT ol.[CompanyId],
               ol.[OrderId],
               ol.[LineNumber],
               ol.[ProductId],
               ol.[Description],
               ol.[Quantity],
               ol.[UnitPrice]
        FROM [{{schema}}].[ShopOrderLines] AS ol
        WHERE EXISTS (
            SELECT 1
            FROM [{{schema}}].[ShopOrderLineAllocations] AS a
            WHERE a.[CompanyId] = ol.[CompanyId]
              AND a.[OrderId] = ol.[OrderId]
              AND a.[LineNumber] = ol.[LineNumber])
        """;

    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no counterpart in Dapper, which maps by name and takes the table and schema from the SQL text; it is not emitted as a file. Its table, column and key information is carried by the SQL in FindResult.cs and the property names of the entity classes.",
    "All seven entity classes are kept in one file, Shop.cs, as the input keeps them in one file. The NHibernate 'virtual' modifiers are dropped because they have no meaning for plain Dapper entities.",
    "Non-nullable string properties are initialised to string.Empty so that the build does not report CS8618 under nullable reference types. Nullable columns (Notes, ParentDepartmentId) are typed string? and int? as in the input.",
    "The HQL query is translated to a T-SQL EXISTS subquery over [{{schema}}].[ShopOrderLines] and [{{schema}}].[ShopOrderLineAllocations], with the correlation on CompanyId, OrderId and LineNumber, and it selects the seven columns in the order the caller requires.",
    "The method FindResult cannot share its name with the enclosing class, so the static class is named FindResultQuery; the file is FindResult.cs.",
    "FindResult takes no parameter besides the connection, since the source HQL has no named parameters.",
    "Query<T> is used in its default buffered form and the result is materialised with ToList(); the row order is not guaranteed, which the caller has stated is not compared.",
    "The schema placeholder {{schema}} is written literally in every table reference, as required, and is not interpolated in C#.",
    "The 'using System;' directive of the input is omitted because System is supplied as an implicit using by the caller."
  ]
}
```