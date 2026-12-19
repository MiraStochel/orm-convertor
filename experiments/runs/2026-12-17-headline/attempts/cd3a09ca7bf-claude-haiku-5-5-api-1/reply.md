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
using System;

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
FILE: FindNestedInUnderADisjunctionAsTheRightSideOfIn.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class ShopOrderLineQueries
{
    private const string Sql = """
        SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId], ol.[Description], ol.[Quantity], ol.[UnitPrice]
        FROM [{{schema}}].[ShopOrderLines] AS ol
        WHERE ol.[Quantity] > 1
          AND ol.[ProductId] IN (
              SELECT l2.[ToProductId]
              FROM [{{schema}}].[ShopProductLinks] AS l2
              WHERE l2.[FromProductId] = 3
                 OR l2.[FromProductId] IN (
                     SELECT l1.[ToProductId]
                     FROM [{{schema}}].[ShopProductLinks] AS l1
                     WHERE l1.[FromProductId] = 3));
        """;

    public static List<ShopOrderLine> FindNestedInUnderADisjunctionAsTheRightSideOfIn(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
    }
}
```
REPORT:
```json
{
  "model": "Claude by Anthropic (exact version not confirmed in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no Dapper equivalent and no CSharpEntity or CSharpQuery role, so it is not written as a file. Its table, schema and column names are carried by the SQL text, and the entity property names match the column names. The identity and assigned generators and the AnsiString type affect only writes or type mapping, so they have no counterpart in these read-only queries.",
    "Each entity class of Shop.cs is written to its own file named after the class.",
    "The virtual modifiers of the NHibernate entities are dropped, since Dapper needs no proxies. Non-nullable string properties are initialized to string.Empty so the classes compile without nullable warnings. Nullable columns are typed as string? and int?.",
    "The query method FindNestedInUnderADisjunctionAsTheRightSideOfIn has the same name as the query, so it cannot sit in a class of that same name (C# forbids a member named like its enclosing type). The static class is therefore named ShopOrderLineQueries; the file name is unchanged.",
    "The HQL is translated to T-SQL with the same semantics: the outer ShopOrderLines filter Quantity > 1, the IN subquery over ShopProductLinks, and the nested IN under an OR. The literal values 1 and 3 stay literals, so the method takes no parameters beyond the connection.",
    "The HQL selects whole ShopOrderLine entities, so the SQL selects the seven columns in the order the task lists them, and Dapper maps them by name onto the entity properties (case-insensitive).",
    "Every column referenced by the IN subqueries (ShopProductLinks.FromProductId and ToProductId, ShopOrderLines.ProductId) is NOT NULL, so SQL IN and the source HQL IN have the same NULL behaviour.",
    "The query returns rows in no particular order, which the caller does not compare.",
    "Query results are buffered by Dapper's default Query<T>, and no transaction, command timeout or command type is set.",
    "The using directives for System.Collections.Generic, System.Data and System.Linq are written explicitly in the query file, although the caller also supplies them as implicit usings. The duplicate is harmless.",
    "The {{schema}} placeholder is written inside the SQL text as [{{schema}}], which the caller replaces before compilation. No table annotations or attributes are used, because Dapper needs none and only the Dapper package is referenced."
  ]
}
```