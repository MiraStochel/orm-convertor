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
FILE: FindCollectionParameterOverAnIntermediateResultMapper.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCollectionParameterOverAnIntermediateResultMapper
{
    public static List<dynamic> FindCollectionParameterOverAnIntermediateResult(IDbConnection connection, List<int> ids)
    {
        const string sql = """
            WITH LineCount AS (
                SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
                FROM [{{schema}}].[ShopOrderLines] AS ol
                WHERE ol.ProductId IN @ids
                GROUP BY ol.CompanyId, ol.OrderId)
            SELECT o.CompanyId AS CompanyId, o.OrderId AS OrderId, lc.Lines AS Lines
            FROM [{{schema}}].[ShopOrders] AS o
            JOIN LineCount AS lc ON lc.CompanyId = o.CompanyId AND lc.OrderId = o.OrderId
            """;

        return connection.Query<dynamic>(sql, new { ids }).ToList();
    }
}
```
REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only one query exists in the input (FindCollectionParameterOverAnIntermediateResult); ShopMapper.xml contains result maps only, so its content is translated into the entity classes and no query file is produced from it.",
    "The seven Java classes are translated one-to-one into C# entity classes in namespace Shop, with properties named after the columns and typed by the SQL column types: INT NOT NULL as int, INT NULL as int?, NVARCHAR NULL as string?, NVARCHAR NOT NULL as string initialized to string.Empty, DECIMAL as decimal, BIT as bool, DATETIME2 as DateTime.",
    "Java Integer fields are taken as non-nullable int where the column is NOT NULL; the Java type is not used to decide nullability.",
    "No Dapper attributes ([Table], [Column]) are used; Dapper maps by property name, which equals the column name.",
    "Table references are written as [{{schema}}].[TableName] with the schema placeholder, matching the bracketed style of the DDL.",
    "The Dapper list parameter @ids is used in the form IN @ids, as Dapper expands an enumerable parameter into a parenthesised list; the parameter object is new { ids }.",
    "The MyBatis foreach over an empty list would produce invalid SQL 'IN ()'; Dapper instead expands an empty list to a condition that matches no rows. The translation assumes the caller does not depend on the MyBatis failure for an empty list.",
    "The query method returns List<dynamic> (Query<dynamic> followed by ToList), and the projected columns are CompanyId, OrderId and Lines in that order.",
    "The query class is named FindCollectionParameterOverAnIntermediateResultMapper, the name of the source mapper interface, and its file is named after the class.",
    "The SQL is passed as a C# 11 raw string literal, with no semicolon at the end, as in the source."
  ]
}
```