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
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            WITH Ranked AS (
                SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.Quantity AS Quantity,
                       ROW_NUMBER() OVER (PARTITION BY ol.ProductId ORDER BY ol.Quantity DESC, ol.LineNumber ASC) AS RowNumber
                FROM [{{schema}}].[ShopOrderLines] AS ol)
            SELECT r.ProductId AS ProductId, r.LineNumber AS LineNumber, r.Quantity AS Quantity
            FROM Ranked AS r
            WHERE r.RowNumber = 1
            """;
        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, a large language model made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The seven Java classes are translated one to one into entity classes with the same names and property names; none of the entities is used by a Dapper query except as the source of types.",
    "Column types map as INT to int, BIT to bool, DECIMAL(18,4) to decimal, DATETIME2(3) to DateTime; NOT NULL columns map to non-nullable members and NULL columns to nullable members (Notes to string?, ParentDepartmentId to int?).",
    "Non-nullable string properties are initialized to string.Empty so that the build has no CS8618 warnings.",
    "The MyBatis resultMaps are not queries; they are represented only by the entity classes, and no repository, mapping attribute or Dapper type map is added, because Dapper maps by column name with its default settings.",
    "No [Table] annotation is written on the entities, since Dapper itself does not read table attributes and the tables are named only in the SQL text, where the schema is written as [{{schema}}].",
    "FindResult has resultType ShopOrderLine in the source, but it selects only ProductId, LineNumber and Quantity; as the specification requires a projection, the method returns List<dynamic> and does not use the ShopOrderLine entity.",
    "The SQL text of findResult is kept as written, with the unquoted schema prefix replaced by the bracketed placeholder [{{schema}}].[ShopOrderLines]; its parameters are none, so the method takes only the connection.",
    "The query uses Query<dynamic> without an explicit command timeout, since the 120-second timeout is stated as part of the caller's environment.",
    "Rows that tie on ProductId, Quantity and LineNumber (LineNumber is unique only within one company and order) are chosen arbitrarily by ROW_NUMBER; the translation does not add a tie-breaker, so it keeps the source semantics, and the choice among such ties is left to the server for both the source and the translation.",
    "The namespace of the entity classes and of the query class is Shop, as in the Java package; the MyBatis namespaces Shop.ShopMapper and Shop.FindResultMapper are not carried over as names.",
    "The query class is named FindResultQuery, and its file is FindResultQuery.cs, because the specification requires one public static class per query while the method keeps the name FindResult."
  ]
}
```