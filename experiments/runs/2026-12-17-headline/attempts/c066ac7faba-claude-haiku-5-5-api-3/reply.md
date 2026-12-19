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

FILE: FindSubqueryInAJoinCondition.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindSubqueryInAJoinConditionQuery
{
    private const string Sql = """
        SELECT p.ProductName AS ProductName, ol.Description AS Description
        FROM [{{schema}}].[ShopProducts] AS p
        LEFT JOIN [{{schema}}].[ShopOrderLines] AS ol
            ON ol.ProductId = p.ProductId
            AND p.ProductId IN (SELECT l.ProductId FROM [{{schema}}].[ShopOrderLines] AS l WHERE l.Quantity > 5)
        """;

    public static List<dynamic> FindSubqueryInAJoinCondition(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact version not stated by the interface; I cannot verify it)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no translation: its roles are not among the allowed roles (CSharpEntity, CSharpQuery) and no configuration may be produced. Its table, schema and column mappings are carried by the entity classes and the SQL text instead.",
    "Each entity class is written to its own file, named after the class, in the namespace Shop with a file-scoped namespace.",
    "The entity classes drop the NHibernate 'virtual' modifier and keep the property types of the input. Non-nullable string properties get the initializer string.Empty to avoid nullable warnings; nullable ones stay nullable (Notes, ParentDepartmentId).",
    "The composite keys and the identity/assigned generators are not translated, because no query writes to the tables and the query only reads columns.",
    "The Sku property keeps type string: the NHibernate type AnsiString only affects the database type mapping, which Dapper does not perform.",
    "The HQL query is translated to a T-SQL SELECT with the 'with' condition of the left join moved into the ON clause unchanged. The subquery is uncorrelated, so it is kept as an IN subquery; the result has the same rows as the HQL query, including duplicate rows from the join and NULL descriptions for products without a matching line.",
    "Table names are written as [{{schema}}].[TableName] in the SQL text; the placeholder {{schema}} is left for the caller to replace.",
    "The query class is named FindSubqueryInAJoinConditionQuery so that it does not clash with the method name FindSubqueryInAJoinCondition; the method returns List<dynamic> built from Query<dynamic>(sql).ToList(), and the column names come from the SQL aliases ProductName and Description.",
    "The method takes no parameters beyond the connection, because the HQL query has no parameters.",
    "Row order is not specified by the HQL query, so the SQL has no ORDER BY clause."
  ]
}
```