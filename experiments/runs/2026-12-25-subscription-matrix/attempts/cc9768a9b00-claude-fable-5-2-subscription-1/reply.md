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
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql =
        "SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId], " +
        "ol.[Description], ol.[Quantity], ol.[UnitPrice] " +
        "FROM [{{schema}}].[ShopOrderLines] AS ol " +
        "WHERE EXISTS (" +
        "SELECT a.[AllocationId] " +
        "FROM [{{schema}}].[ShopOrderLineAllocations] AS a " +
        "WHERE a.[CompanyId] = ol.[CompanyId] " +
        "AND a.[OrderId] = ol.[OrderId] " +
        "AND a.[LineNumber] = ol.[LineNumber])";

    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder with the user's account email address; it was ignored and not used in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report, and the rest was ignored."
  ],
  "assumptions": [
    "The NHibernate mapping file Shop.hbm.xml has no Dapper counterpart; its table, schema and column names are carried by the entity classes in Shop.cs and by the SQL text of the query.",
    "All seven entity classes are kept in one file, Shop.cs, in the namespace Shop, as in the input; the 'virtual' modifiers were removed because Dapper needs no proxies.",
    "Non-nullable string properties are initialised with string.Empty to avoid nullable-reference warnings; the corresponding columns are NOT NULL, so Dapper always overwrites the value.",
    "The static class holding the query is named FindResultQuery, because a C# class cannot contain a member with its own name (CS0542); the method keeps the query name FindResult.",
    "The HQL query 'from ShopOrderLine ol where exists (...)' returns whole ShopOrderLine entities, so the method returns List<ShopOrderLine> and selects exactly the seven mapped columns.",
    "The placeholder {{schema}} is written literally in a non-interpolated string constant and is replaced with the real schema before compilation.",
    "No command timeout is set in the code; the timeout of the caller's environment applies.",
    "The row order is not specified by the source query, so no ORDER BY was added."
  ]
}
```