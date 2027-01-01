FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; }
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
    public string Description { get; set; }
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
    public string ProductName { get; set; }
    public string Sku { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: FindMostExpensiveLinePerProductQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindMostExpensiveLinePerProductQuery
{
    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        const string sql = @"
            WITH ranked AS (
                SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice,
                       ROW_NUMBER() OVER (PARTITION BY ol.ProductId
                                          ORDER BY ol.UnitPrice DESC, ol.CompanyId ASC, ol.OrderId ASC, ol.LineNumber ASC) AS rn
                FROM {{schema}}.ShopOrderLines AS ol
            )
            SELECT r.CompanyId, r.OrderId, r.LineNumber, r.ProductId, r.Description, r.Quantity, r.UnitPrice
            FROM ranked AS r
            WHERE r.rn = 1
            ORDER BY r.ProductId";

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

FILE: FindProductsMatchingQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static List<ShopProduct> FindProductsMatching(IDbConnection connection, string text)
    {
        if (string.IsNullOrWhiteSpace(text) || text.Length < 3)
            return new List<ShopProduct>();

        var pattern = "%" + text.Trim() + "%";

        const string sql = @"
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM {{schema}}.ShopProducts AS p
            WHERE p.ProductName LIKE @pattern";

        return connection.Query<ShopProduct>(sql, new { pattern }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input gives no class names for the query methods. Each query file holds a public static class named after its method with the suffix Query (FindMostExpensiveLinePerProductQuery, FindProductsMatchingQuery), following the convention of the worked example. The method names are kept.",
    "Entity classes are created for all five tables (ShopCustomer, ShopOrder, ShopOrderLine, ShopOrderLineAllocation, ShopProduct), in namespace Shop, with the column names as property names. The attributes of the input (Table, Key, PrimaryKey) are dropped because Dapper with default settings maps by column name. Non-nullable reference properties are kept without initializers as in the input, which can give nullable warnings but no errors.",
    "FindMostExpensiveLinePerProduct returns the list that the source builds in q, typed List<ShopOrderLine>, because the source method is void and discards its result.",
    "The source orders the lines within a product by UnitPrice descending, CompanyId ascending and OrderId ascending, and then takes First. It does not order by LineNumber, so ties on those three keys are nondeterministic in the source. The translation adds LineNumber ascending as a final tie-breaker, which is deterministic and agrees with the source whenever the source's choice is determined.",
    "The source specifies no output order for the grouped result. The translation adds ORDER BY ProductId to make the order deterministic; this is an addition.",
    "The per-product choice is made with ROW_NUMBER() OVER (PARTITION BY ProductId ORDER BY ...) and a filter on rn = 1, which is valid T-SQL on SQL Server 2022.",
    "FindProductsMatching keeps the source's early return for a null, empty or whitespace text and for text shorter than 3 characters, and it builds the pattern in C# with the same Trim and concatenation as the source, so the parameter value is identical.",
    "EF.Functions.Like(p.ProductName, pattern) with no escape character is translated as ProductName LIKE @pattern with no ESCAPE clause. Wildcards inside the user text are not escaped, as in the source.",
    "The source has no ORDER BY in FindProductsMatching, so the translation has none either; the order of its rows is unspecified in both versions.",
    "The parameter of the method is named text, as in the source. The anonymous parameter object uses the name pattern to match @pattern in the SQL.",
    "SQL text refers to tables as {{schema}}.TableName without brackets, which matches the placeholder rule and is valid T-SQL once the placeholder is replaced.",
    "Column comparisons on ProductName use the database collation SQL_Latin1_General_CP1_CI_AS, the same as in EF, so case-insensitive matching is preserved.",
    "The source query files have no namespace and no using directives; the translation places them in namespace Shop as the specification requires and adds the using directives it needs (System.Collections.Generic, System.Data, System.Linq, Dapper). The System.Linq using is also an implicit using, which only duplicates it harmlessly.",
    "The source's SQL-side logic (EF translation) is reproduced by hand; no query was executed and no database was accessed."
  ]
}
```