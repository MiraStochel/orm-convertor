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
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = """
        WITH Ranked AS (
            SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.Quantity AS Quantity,
                   ROW_NUMBER() OVER (PARTITION BY ol.ProductId ORDER BY ol.Quantity DESC, ol.LineNumber ASC) AS RowNumber
            FROM [{{schema}}].[ShopOrderLines] AS ol)
        SELECT r.ProductId AS ProductId, r.LineNumber AS LineNumber, r.Quantity AS Quantity
        FROM Ranked AS r
        WHERE r.RowNumber = 1
        """;

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The MyBatis resultMap elements are not queries, so they produce no query files; their mappings are represented by the entity classes, one per Java class of the input, in namespace Shop.",
    "Only the select findResult is a query; it is translated to FindResultQuery.cs, returning List<dynamic> as the caller specified for a projection.",
    "The query class is named FindResultQuery so that it does not share its name with the method FindResult.",
    "Entity property names and the Java class names are kept as the input spells them; property types follow the SQL columns: INT NOT NULL to int, BIT to bool, DATETIME2(3) to DateTime, DECIMAL(18,4) to decimal, NVARCHAR/VARCHAR NOT NULL to string, and NULL-able columns to nullable reference or value types (Notes to string?, ParentDepartmentId to int?).",
    "Non-nullable string properties are initialised to string.Empty so that the build produces no nullability warnings.",
    "Java types were not copied literally (Integer, int, LocalDateTime, BigDecimal); the database nullability and SQL types decided the C# types.",
    "The table name placeholder in the query SQL is written as [{{schema}}].[ShopOrderLines], bracketed; the input's unqualified table reference was given the schema as rule 4 requires.",
    "The SQL is kept as a raw string literal with no interpolation, so the {{schema}} placeholder reaches the replacement step unchanged.",
    "The query uses connection.Query(sql) without a parameter object, since the query has no parameters, and calls ToList() to produce List<dynamic>.",
    "System.Linq is not written as a using directive because the caller supplies it as an implicit using; System.Data and Dapper are written in the query file.",
    "No command timeout, type handler or type map is set in the code, in line with the environment the caller supplies.",
    "No table annotations or mapping attributes are added, since Dapper needs none and the entity classes are plain classes.",
    "The ordering of rows and the tie-breaking of ROW_NUMBER are kept exactly as the source SQL gives them (Quantity DESC, LineNumber ASC within ProductId)."
  ]
}
```