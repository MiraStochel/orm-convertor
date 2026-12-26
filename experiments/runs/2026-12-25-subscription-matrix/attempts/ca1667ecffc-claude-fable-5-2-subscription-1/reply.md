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

    public System.DateTime PlacedAt { get; set; }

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

FILE: FindResultMapper.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultMapper
{
    public static List<ShopProduct> FindResult(IDbConnection connection)
    {
        const string sql =
            "SELECT p.[ProductId], p.[ProductName], p.[Sku], p.[UnitPrice], p.[IsDiscontinued] " +
            "FROM [{{schema}}].[ShopProducts] AS p " +
            "WHERE p.[ProductName] LIKE 'W%'";

        return connection.Query<ShopProduct>(sql).AsList();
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
    "An automatically attached system reminder containing the user's email address; it was ignored and is not used or repeated anywhere in the translation.",
    "System-supplied environment information (primary working directory, platform, shell, OS version, current date, model name and ID); only the model name and ID were used, to fill in this report, and the rest was ignored."
  ],
  "assumptions": [
    "ShopMapper.xml contains only resultMap elements and no query, so it has no file of its own. Its column-to-property mappings are identity mappings, which Dapper performs by default through name matching on the entity classes.",
    "The static class holding the query is named FindResultMapper, after the source mapper, because a C# class cannot contain a method with its own name (FindResult). The method is named FindResult as the caller specifies; the source id is findResult.",
    "The source's SELECT * is written as an explicit list of the five columns of ShopProducts. Because the table stays as it is, this returns the same rows and columns.",
    "The table name is written with brackets, [{{schema}}].[ShopProducts], as in the DDL, on the assumption that the substituted schema name itself contains no brackets.",
    "The LIKE 'W%' predicate is kept unchanged; it is assumed that ProductName uses the stated database collation SQL_Latin1_General_CP1_CI_AS, so the match is case-insensitive in both source and translation.",
    "Entity properties are typed after the columns: NOT NULL INT columns become int although the Java fields are Integer, nullable columns become int? or string?, DECIMAL(18,4) becomes decimal, DATETIME2(3) becomes System.DateTime and BIT becomes bool.",
    "Non-nullable string properties are initialised with string.Empty to avoid nullable-reference warnings; Dapper overwrites them with the column values.",
    "The private Java fields become public properties with getter and setter under the same names, as the answer form requires.",
    "The MyBatis type alias ShopProduct is assumed to resolve to Shop.ShopProduct, and MyBatis auto-mapping is assumed to fill its private fields by the identical column names.",
    "No command timeout is set in the code, because the caller supplies the environment; the query is buffered (the Dapper default) and returned as a List through AsList()."
  ]
}
```