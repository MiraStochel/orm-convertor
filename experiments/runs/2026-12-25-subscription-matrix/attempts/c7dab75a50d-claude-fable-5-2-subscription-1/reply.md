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
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql =
        "SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId], " +
        "ol.[Description], ol.[Quantity], ol.[UnitPrice] " +
        "FROM [{{schema}}].[ShopOrderLines] AS ol " +
        "WHERE ol.[ProductId] IN @ids";

    public static List<ShopOrderLine> FindResult(IDbConnection connection, IEnumerable<int> ids)
    {
        return connection.Query<ShopOrderLine>(Sql, new { ids }).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached an account context holding the user's email address; it was ignored and not used in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); it was ignored apart from naming the model in this report."
  ],
  "assumptions": [
    "The mapping file Shop.hbm.xml has no file of its own in the translation: Dapper has no mapping file, so its table and column names are carried by the entity classes in Shop.cs (property names equal to the column names) and by the SQL text in FindResult.cs.",
    "The HQL file FindResult.hql is translated into FindResult.cs, with the static class FindResultQuery holding the method FindResult; the class has a different name because a C# method cannot share the name of its enclosing type.",
    "The parameter ids is declared as IEnumerable<int>, so that the caller can pass a List<int>, an int[] or any other list of integers.",
    "The HQL 'in (:ids)' is written as 'IN @ids', the list expansion syntax of Dapper, which turns the list into one SQL parameter per element.",
    "For an empty ids list Dapper expands the predicate to '(SELECT @ids WHERE 1 = 0)', so the query returns no rows; it is assumed the caller either passes no empty list or expects an empty result for one.",
    "The ids list is assumed to stay below the SQL Server limit of 2100 parameters per command.",
    "The 'virtual' modifiers of the NHibernate entities are dropped, as Dapper needs no proxies.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings under enabled nullable reference types; Dapper overwrites them from the NOT NULL columns.",
    "The command timeout is not set in the translated code; the 120 seconds are assumed to come from the caller's connection, as the environment says the translation does not configure it.",
    "All seven entity classes are kept in the single file Shop.cs, as in the input, although only ShopOrderLine is used by the query."
  ]
}
```