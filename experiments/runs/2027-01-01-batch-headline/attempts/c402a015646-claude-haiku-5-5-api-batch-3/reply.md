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
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = """
        SELECT p.[ProductId] AS [ProductId],
               ROUND(p.[UnitPrice], 0) AS [RoundedPrice],
               SQRT(p.[UnitPrice]) AS [PriceRoot]
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE ROUND(p.[UnitPrice], 0) > 50
        """;

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql, new { }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes of Shop.cs are translated into one file, Shop.cs, with all seven classes in the file-scoped namespace Shop; the class and property names are kept.",
    "The NHibernate-specific 'virtual' modifier is removed. Non-nullable string properties are initialized to string.Empty so that nullable reference types produce no CS8618 warning; nullable columns (Notes, ParentDepartmentId) keep nullable types.",
    "Dapper has no mapping file, so Shop.hbm.xml is translated into the column-to-property correspondence by name (Dapper's default case-insensitive matching); no mapping file or mapping code is produced.",
    "Sku, which is mapped as AnsiString over VARCHAR(32), is a string property; DATETIME2(3) maps to DateTime and DECIMAL(18,4) to decimal.",
    "The input has one query only, FindResult.hql, so one query file is produced. Its class is named FindResultQuery because a class cannot share the name of its method FindResult.",
    "The HQL entity ShopProduct is read from the table [{{schema}}].[ShopProducts]; the HQL round(x, 0) becomes T-SQL ROUND(x, 0), which returns decimal(18,4) as the input column does, and the HQL sqrt becomes SQRT, which yields a float and so a double in .NET.",
    "The WHERE clause round(p.UnitPrice, 0) > 50 is kept as ROUND(p.[UnitPrice], 0) > 50, so the same rows are selected.",
    "The query has no parameters; it is run with an empty anonymous parameter object and returns List<dynamic>, with the columns ProductId, RoundedPrice and PriceRoot.",
    "The raw string literal for the SQL is a constant; the {{schema}} placeholder is written in it as the schema of the table, as required."
  ]
}
```