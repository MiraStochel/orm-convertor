FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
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
    public string Description { get; set; } = null!;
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
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = null!;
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
using System.Linq;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = @"
SELECT p.[ProductName] AS [ProductName],
       ol.[Description] AS [Description]
FROM [{{schema}}].[ShopProducts] AS p
LEFT OUTER JOIN [{{schema}}].[ShopOrderLines] AS ol
    ON ol.[ProductId] = p.[ProductId]
   AND ol.[UnitPrice] < p.[UnitPrice]";

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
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
    "The interface attached a system reminder with the user's account email address; it was ignored and is not used anywhere in the translation.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model name); it was ignored except for naming the model in this report."
  ],
  "assumptions": [
    "Shop.cs and Shop.hbm.xml are translated together into the single entity file Shop.cs: Dapper needs no mapping file because every property name equals its column name, so the table and schema names of the mapping appear only in the SQL text.",
    "The 'virtual' modifiers that NHibernate needs for proxies are dropped, because the entities are to be plain classes.",
    "Non-nullable string properties are initialised with null! to avoid nullable warnings under enabled nullable reference types; the mapped columns are NOT NULL.",
    "The query method FindResult is placed in a public static class named FindResultQuery, because C# does not allow a method to carry the name of its enclosing type.",
    "The HQL entity join 'left join ShopOrderLine ol with ...' is translated as a T-SQL LEFT OUTER JOIN whose ON clause carries both conditions, so a product without a matching order line yields one row with Description NULL.",
    "The projection is returned as List<dynamic> of Dapper rows with the columns ProductName and Description, in that order.",
    "No command timeout is set and no transaction is started; both are left to the caller's environment.",
    "The using directives for System.Collections.Generic and System.Linq are written explicitly although the caller's implicit usings also supply them; the duplication is harmless."
  ]
}
```