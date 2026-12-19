FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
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
    public string Description { get; set; } = string.Empty;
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
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindNestedInUnderADisjunctionAsTheRightSideOfIn.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindNestedInUnderADisjunctionAsTheRightSideOfInQuery
{
    private const string Sql = @"
SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId], ol.[Description], ol.[Quantity], ol.[UnitPrice]
FROM [{{schema}}].[ShopOrderLines] ol
WHERE ol.[Quantity] > 1
  AND ol.[ProductId] IN (
        SELECT l2.[ToProductId]
        FROM [{{schema}}].[ShopProductLinks] l2
        WHERE l2.[FromProductId] = 3
           OR l2.[FromProductId] IN (
                SELECT l1.[ToProductId]
                FROM [{{schema}}].[ShopProductLinks] l1
                WHERE l1.[FromProductId] = 3
              )
      );";

    public static List<ShopOrderLine> FindNestedInUnderADisjunctionAsTheRightSideOfIn(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact version not reliably known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The schema placeholder {{schema}} is written as the schema of every table in the SQL text, as the rules require.",
    "All seven input classes are translated into one entity file, Shop.cs, in the file-scoped namespace Shop. The hbm.xml mapping is not carried over as code: Dapper maps columns to properties by name, so the mapping is expressed by the SQL column lists and the property names.",
    "Entity properties are plain auto-properties. Non-nullable reference properties are initialised to string.Empty to avoid nullable warnings; nullable columns (Notes, ParentDepartmentId) are typed string? and int?.",
    "The virtual modifiers of the input are dropped, since Dapper needs no proxies or lazy loading.",
    "The HQL is translated to one T-SQL statement over [{{schema}}].[ShopOrderLines] and [{{schema}}].[ShopProductLinks]. The literal 3 and the literal 1 are kept as in the HQL, so the query takes no parameters.",
    "The HQL's nested 'in' subquery is kept as a nested IN subquery, so the logic is the same: ProductId IN (ToProductId of links with FromProductId = 3, or of links whose FromProductId is in the ToProductId set of links with FromProductId = 3).",
    "The selected columns are listed explicitly in the order the caller reads them (CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice), and they match the ShopOrderLine properties, so the rows map to whole entities.",
    "All columns involved in the IN comparisons (ProductId, FromProductId, ToProductId) are NOT NULL, so NULL-related IN semantics do not change the result.",
    "The query method is in a static class named FindNestedInUnderADisjunctionAsTheRightSideOfInQuery, since the method name must be kept and the class name is free. The method returns List<ShopOrderLine> via connection.Query<ShopOrderLine>(sql).ToList(), with no parameter object because the source query has no parameters.",
    "Implicit usings (System, System.Collections.Generic, System.Linq) are relied on for List<T>, ToList and DateTime, so they are not repeated in the files."
  ]
}
```