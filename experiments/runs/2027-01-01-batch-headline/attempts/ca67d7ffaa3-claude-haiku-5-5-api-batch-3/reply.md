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
    private const string Sql = """
        SELECT p.ProductId AS ProductId,
               p.ProductName AS ProductName,
               (SELECT STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber ASC)
                FROM [{{schema}}].[ShopOrderLines] AS ol
                WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE p.UnitPrice > 20
        """;

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact version not certain)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The MyBatis resultMap definitions in ShopMapper.xml define no query and are not translated into files; Dapper maps result columns to properties by name, so no mapping code is needed for them.",
    "ShopMapper.xml contains no query, so it yields no query file; only the seven Java entity classes yield entity files.",
    "Entity property names follow the Java field names, which equal the column names. Types follow the database: INT to int, INT NULL to int?, NVARCHAR/VARCHAR to string (nullable string? where the column allows NULL), DECIMAL(18,4) to decimal, BIT to bool, DATETIME2(3) to DateTime. Non-nullable string properties are initialised to string.Empty to avoid nullable warnings.",
    "The query class is named FindResultQuery, and its file is FindResultQuery.cs, because a C# method may not share its name with the enclosing class (CS0542). The method keeps the name FindResult and the signature FindResult(IDbConnection connection).",
    "The query returns List<dynamic> via connection.Query<dynamic>(Sql).ToList(), since it is a projection and takes no parameters.",
    "The SQL is kept as in the source, with the literals 20 and 2 inline and no parameter object; the schema placeholder is written inside square brackets as [{{schema}}].[Table] in every table reference.",
    "The source's resultType ShopProduct ignores the unmapped Descriptions column in MyBatis; the translation returns all three columns as dynamic fields, and the caller compares ProductId, ProductName and Descriptions.",
    "STRING_AGG with WITHIN GROUP (ORDER BY LineNumber) is used as written; the subquery returns NULL when no line qualifies, as in the source.",
    "The raw string literal for the SQL is written with its closing delimiter indented to match the content, so the SQL text has no leading indentation problem.",
    "No test was run and no database was contacted; the translation was written from the input alone."
  ]
}
```