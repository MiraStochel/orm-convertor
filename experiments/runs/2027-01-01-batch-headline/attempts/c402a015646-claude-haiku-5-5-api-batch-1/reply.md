FILE: Shop.cs | CSharpEntity
```csharp
using System;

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
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql =
        "SELECT p.[ProductId] AS [ProductId], ROUND(p.[UnitPrice], 0) AS [RoundedPrice], SQRT(p.[UnitPrice]) AS [PriceRoot] " +
        "FROM [{{schema}}].[ShopProducts] AS p " +
        "WHERE ROUND(p.[UnitPrice], 0) > 50";

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, Anthropic large language model (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no Dapper counterpart and produces no file: Dapper maps columns to properties by name, and the task forbids configuration files. The table, key and column information is carried by the entity classes and the SQL text.",
    "The entity classes are kept in one file, Shop.cs, in the namespace Shop. The NHibernate 'virtual' modifiers are dropped because no proxies are needed. Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; nullable columns (Notes, ParentDepartmentId) are typed string? and int?.",
    "The HQL query FindResult.hql is translated to the SQL text against [{{schema}}].[ShopProducts] with the aliases ProductId, RoundedPrice and PriceRoot. The HQL round(x, 0) is taken to be T-SQL ROUND(x, 0), and sqrt(x) to be T-SQL SQRT(x), which returns float; the rounding mode is SQL Server's ROUND (half away from zero), the same function NHibernate's dialect emits.",
    "The WHERE clause round(p.UnitPrice, 0) > 50 is kept as ROUND(p.[UnitPrice], 0) > 50 with no parameters, so the method takes only the connection, as specified.",
    "The query class is named FindResultQuery in file FindResult.cs so that it does not clash with the method name FindResult. It returns List<dynamic> via connection.Query<dynamic>(sql).ToList(), so the rows carry ProductId (int), RoundedPrice (decimal) and PriceRoot (double).",
    "The SQL is a constant string with the {{schema}} placeholder written literally inside the bracketed schema name, as the rules require.",
    "Implicit usings System, System.Collections.Generic and System.Linq are relied on for List<T> and ToList(); System and System.Data-independent directives are included only where needed (System in Shop.cs, System.Data and Dapper in FindResult.cs).",
    "No transaction, no connection handling and no configuration is added, as the caller begins its own contexts and supplies the open connection."
  ]
}
```