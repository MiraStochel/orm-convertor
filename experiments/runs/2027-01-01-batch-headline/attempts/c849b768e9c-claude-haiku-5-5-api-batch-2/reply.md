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
    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId],
                   ol.[Description], ol.[Quantity], ol.[UnitPrice]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            WHERE ol.[UnitPrice] > (SELECT AVG(p.[UnitPrice]) FROM [{{schema}}].[ShopProducts] AS p WHERE p.[UnitPrice] > 1)
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not disclosed to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopMapper.xml contains only resultMap definitions and no statements, so it yields no query file. Its resultMaps are not translated into code: Dapper maps columns to properties by name, and the id/result distinction has no Dapper counterpart. Its effect is carried by the entity classes, one per Java class.",
    "Each of the seven Java classes becomes one entity file in namespace Shop, with the Java class name and the Java property names kept. Java int maps to C# int, Java Integer to int where the column is NOT NULL and to int? where it is nullable, Java String to string (string? for nullable columns), Java BigDecimal to decimal, Java boolean to bool, and Java LocalDateTime to DateTime (DATETIME2(3) is read into DateTime).",
    "NOT NULL string properties are initialised to string.Empty so that nullable reference type analysis reports no CS8618 warning; this does not change the values read.",
    "Entity files carry no using directives because System is supplied as an implicit using by the caller.",
    "The FindResult query is translated as the single CSharpQuery file FindResult.cs. Its query class is named FindResultQuery, because a class cannot share the name of its own member; the public static method is named FindResult, as the caller requires.",
    "The method FindResult takes only IDbConnection connection, because the source query has no parameters, and it returns List<ShopOrderLine>, since the query returns whole ShopOrderLine entities.",
    "SELECT * is replaced by an explicit column list in the column order of the ShopOrderLines table (CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice). The table has exactly these columns, so the rows and the field order are the same as with SELECT *.",
    "Table references are written as [{{schema}}].[TableName] in the SQL text, with the schema placeholder used as the schema of every table, as the rules require. The source SQL's unbracketed table references are given the same schema.",
    "The SQL is kept semantically identical: the scalar subquery AVG(p.UnitPrice) over ShopProducts with UnitPrice > 1 is compared with ShopOrderLines.UnitPrice. If no product qualifies, AVG yields NULL, the comparison is unknown, and no rows are returned, exactly as in MyBatis.",
    "The query is executed with connection.Query<ShopOrderLine>(sql) using Dapper defaults (buffered, no parameters) and materialised with ToList(). The command timeout and transaction are left to the caller's connection, as the environment specifies.",
    "Dapper's default column-to-property matching (case-insensitive, no underscore matching) is assumed, so the property names match the column names exactly as they are spelled in the tables."
  ]
}
```