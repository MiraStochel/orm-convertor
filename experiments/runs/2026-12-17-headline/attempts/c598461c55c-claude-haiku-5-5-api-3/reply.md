FILE: Shop.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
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
    public string Description { get; set; } = null!;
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
    [Key]
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: FindMostExpensiveLinePerProduct.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindMostExpensiveLinePerProductQuery
{
    public static List<ShopOrderLine> FindMostExpensiveLinePerProduct(IDbConnection connection)
    {
        const string sql = """
            SELECT CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice
            FROM (
                SELECT CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice,
                       ROW_NUMBER() OVER (PARTITION BY ProductId
                                          ORDER BY UnitPrice DESC, CompanyId ASC, OrderId ASC) AS RowNo
                FROM {{schema}}.ShopOrderLines
            ) AS Ranked
            WHERE Ranked.RowNo = 1
            ORDER BY ProductId;
            """;
        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

FILE: FindProductsMatching.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static List<ShopProduct> FindProductsMatching(IDbConnection connection, string text)
    {
        if (string.IsNullOrWhiteSpace(text) || text.Length < 3)
            return new List<ShopProduct>();
        var pattern = "%" + text.Trim() + "%";
        const string sql = """
            SELECT ProductId, ProductName, Sku, UnitPrice, IsDiscontinued
            FROM {{schema}}.ShopProducts
            WHERE ProductName LIKE @pattern;
            """;
        return connection.Query<ShopProduct>(sql, new { pattern }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), large language model; exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.cs holds all five entity classes in one file; the Table attributes are kept with Schema = \"{{schema}}\", and the Key attribute on ShopCustomer and ShopProduct is kept. The PrimaryKey attribute is dropped because it belongs to Entity Framework Core and is not available to a Dapper-only build; the composite keys are not declared in code and Dapper does not need them.",
    "Non-nullable string properties are initialised with null! to keep the nullable reference types build free of CS8618 warnings; the column values are read as they are.",
    "Dapper maps columns to properties by case-insensitive name, so the explicit column lists in the SQL map onto the entity properties.",
    "FindMostExpensiveLinePerProduct was a void method that only built a query; it is translated as a method returning List<ShopOrderLine>, and the class holding it is named FindMostExpensiveLinePerProductQuery because a class cannot share the name of its own member.",
    "The EF GroupBy/OrderByDescending/First pattern is translated as ROW_NUMBER() OVER (PARTITION BY ProductId ORDER BY UnitPrice DESC, CompanyId ASC, OrderId ASC) with RowNo = 1, which matches the source ordering.",
    "Rows that tie on UnitPrice, CompanyId and OrderId within one ProductId (possible when one order holds two lines of the same product at the same price) are ordered arbitrarily by both EF and this SQL; the source does not define which one is returned, and no LineNumber tie-break was added so the ordering stays exactly as the source states it.",
    "An ORDER BY ProductId was added to the FindMostExpensiveLinePerProduct SQL so that the output has a stable order; the source query has no ordering, so this is an addition.",
    "FindProductsMatching keeps the source guard (null, whitespace or length below 3 returns an empty list) and builds the pattern in C# exactly as the source does, including the Trim and the lack of escaping of % and _ inside the text.",
    "EF.Functions.Like(p.ProductName, pattern) is translated as ProductName LIKE @pattern with no ESCAPE clause, relying on the database's default collation for case sensitivity, as EF would do.",
    "The schema placeholder {{schema}} is written literally in the SQL raw string literals (which are not interpolated), so it is replaced before compilation as the rules require.",
    "Query files keep the input file names (FindMostExpensiveLinePerProduct.query.cs, FindProductsMatching.query.cs) and the entity file is named Shop.cs, each ending in .cs as the role requires.",
    "The query methods take IDbConnection connection first and then the source parameter text, and they do not open, close or dispose the connection."
  ]
}
```