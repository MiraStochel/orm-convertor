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
    public DateTime PlacedAt { get; set; }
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

FILE: FindResultQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        const string sql =
            "SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId], ol.[Description], ol.[Quantity], ol.[UnitPrice] " +
            "FROM [{{schema}}].[ShopOrderLines] AS ol " +
            "WHERE ol.[UnitPrice] > (SELECT AVG(p.[UnitPrice]) FROM [{{schema}}].[ShopProducts] AS p WHERE p.[UnitPrice] > 1)";

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, an Anthropic model (exact version not confirmed by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopMapper.xml contains only resultMap definitions and no queries, so it produces only entity classes; no query file is generated from it.",
    "The source query findResult in FindResultMapper.xml is translated to the class FindResultQuery with the method FindResult, because a static method cannot share the name of its enclosing class in C#.",
    "The SQL selects the seven columns of ShopOrderLines explicitly, in the order the caller reads them, instead of SELECT *; the rows returned are the same because the table column order is the same.",
    "The SQL has no parameters, so the method takes only the connection and Dapper is called without an anonymous parameter object.",
    "Table and column names are bracketed, and the schema placeholder {{schema}} is written inside the brackets of every table reference.",
    "The Java Integer and int fields map to int, and the Java BigDecimal fields map to decimal; the Java nullability follows the NOT NULL and NULL constraints of the tables, so only Notes and ParentDepartmentId are nullable.",
    "Non-nullable string properties are initialised to string.Empty so that the nullable reference types build has no warnings for them.",
    "The Java DATETIME2(3) column PlacedAt maps to DateTime, and the BIT columns map to bool.",
    "The id and result distinctions in the resultMaps have no effect on Dapper, which maps columns to properties by name, case-insensitively; the keys are therefore not translated.",
    "Dapper's default type map is used without MatchNamesWithUnderscores, so the column names match the property names directly.",
    "Entity classes are written with only the properties named in the Java classes, and the Java class names are kept as the C# class names."
  ]
}
```