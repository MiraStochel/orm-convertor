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

FILE: FindJoinOverTwoColumns.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindJoinOverTwoColumnsQuery
{
    public static List<dynamic> FindJoinOverTwoColumns(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.[Description] AS [Text], o.[CustomerId] AS [CustomerId]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            INNER JOIN [{{schema}}].[ShopOrders] AS o
                ON o.[CompanyId] = ol.[CompanyId] AND o.[OrderId] = ol.[OrderId]
            WHERE o.[CustomerId] > 0
            """;

        return connection.Query<dynamic>(sql).ToList();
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
    "Entity properties are typed after the SQL column types and nullability, not after the Java field types: NOT NULL INT becomes int, NULL INT becomes int?, NULL NVARCHAR becomes string?, NOT NULL NVARCHAR/VARCHAR becomes string initialized to string.Empty, DECIMAL(18,4) becomes decimal, BIT becomes bool, DATETIME2(3) becomes DateTime.",
    "The seven Java model classes map one-to-one to seven C# entity classes with the same names and property names, in namespace Shop.",
    "The ShopMapper.xml result maps contain no queries; they are represented by the entity classes and produce no separate files.",
    "The FindJoinOverTwoColumns query returns the two projected columns Text and CustomerId as dynamic rows, as the call specification requires. In the MyBatis source, resultType ShopOrderLine has no Text or CustomerId property, so MyBatis would not map those columns onto the entity; the translation follows the specification's field list instead.",
    "The query class is named FindJoinOverTwoColumnsQuery and holds the method FindJoinOverTwoColumns(IDbConnection connection), which returns List<dynamic> via Query<dynamic>(sql).ToList().",
    "The SQL is kept as in the source, with the same joins and the same filter WHERE o.CustomerId > 0; identifiers are bracketed and the schema is written as [{{schema}}] in every table reference.",
    "Implicit usings (System.Linq for ToList, System.Collections.Generic for List) are not repeated in the file, to avoid duplicate using directives; only Dapper and System.Data are declared.",
    "The raw string literal is used as a constant SQL text; it contains no interpolation, so the {{schema}} placeholder is left intact for the external replacement."
  ]
}
```