FILE: Shop.cs | CSharpEntity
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

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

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

FILE: FindMostExpensiveLinePerProduct.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindMostExpensiveLinePerProductQuery
{
    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        const string sql = @"
SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice]
FROM (
    SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice],
           ROW_NUMBER() OVER (PARTITION BY [ProductId]
                              ORDER BY [UnitPrice] DESC, [CompanyId] ASC, [OrderId] ASC, [LineNumber] ASC) AS [RowNumber]
    FROM [{{schema}}].[ShopOrderLines]
) AS [Ranked]
WHERE [Ranked].[RowNumber] = 1;";

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

FILE: FindProductsMatching.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static List<ShopProduct> FindProductsMatching(IDbConnection connection, string text)
    {
        if (string.IsNullOrWhiteSpace(text) || text.Length < 3)
            return new List<ShopProduct>();
        var pattern = "%" + text.Trim() + "%";

        const string sql = @"
SELECT [ProductId], [ProductName], [Sku], [UnitPrice], [IsDiscontinued]
FROM [{{schema}}].[ShopProducts]
WHERE [ProductName] LIKE @pattern;";

        return connection.Query<ShopProduct>(sql, new { pattern }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by my interface and not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes are plain classes with get/set properties. They carry only a System.ComponentModel.DataAnnotations.Schema [Table] attribute with Schema = \"{{schema}}\", which is part of the .NET base library and needs no package. No Entity Framework attributes or usings are kept, and no [Key] or composite-key attributes are added, because Dapper does not use them for single-type queries.",
    "All five entity classes are in one file, Shop.cs, in file-scoped namespace Shop, as in the input.",
    "Non-nullable string properties are initialized to string.Empty to avoid CS8618 warnings. All corresponding columns are NOT NULL, so no mapped value is changed.",
    "Usings for System, System.Collections.Generic and System.Linq are not written in the files, because the caller supplies them as implicit usings.",
    "FindMostExpensiveLinePerProduct takes no parameters. The source method is void and discards its local query, so the translation returns the list the source query computes, typed List<ShopOrderLine>. The method name is kept, and the class is named FindMostExpensiveLinePerProductQuery because a type may not share a member's name.",
    "The source picks, per ProductId, the first line ordered by UnitPrice descending, then CompanyId and OrderId ascending. The translation does the same with ROW_NUMBER() OVER (PARTITION BY ProductId ORDER BY UnitPrice DESC, CompanyId, OrderId, LineNumber) and keeps row 1. LineNumber is added as a last tie-breaker, because two lines of one order can share price, and the source's First() is then undefined. With no such tie in the data, the result is the same.",
    "Neither query has an ORDER BY in its outer select, as neither source query has an ordering. If the caller compares row sequences rather than sets, the server's plan decides the order for both.",
    "FindProductsMatching keeps the source's guard (IsNullOrWhiteSpace, length below 3) and its pattern construction ('%' + Trim() + '%') in C#, unchanged. The pattern is passed as the parameter @pattern to ProductName LIKE @pattern. No ESCAPE clause is used, so % and _ inside the text act as wildcards, as with EF.Functions.Like in the source.",
    "The parameter is passed as an anonymous object new { pattern }. Dapper sends a C# string as NVARCHAR, which matches the NVARCHAR column and gives the same column-collation comparison as EF.",
    "Dapper maps result columns to properties by case-insensitive name, since DefaultTypeMap.MatchNamesWithUnderscores is false and every selected column name equals its property name.",
    "The query files are named *.query.cs, following the input's file names. Each ends in .cs, as the role requires.",
    "The SQL uses bracketed identifiers and the {{schema}} placeholder in every table reference, as required."
  ]
}
```