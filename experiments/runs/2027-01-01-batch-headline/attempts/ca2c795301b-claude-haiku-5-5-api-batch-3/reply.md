FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; }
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
    public string Description { get; set; }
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
    public string ProductName { get; set; }
    public string Sku { get; set; }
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
    public string Name { get; set; }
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

FILE: FindResult.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = @"
SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice
FROM {{schema}}.ShopOrderLines AS ol
WHERE ol.Quantity > 1
  AND ol.ProductId IN (
        SELECT l2.ToProductId
        FROM {{schema}}.ShopProductLinks AS l2
        WHERE l2.FromProductId = 3
           OR l2.FromProductId IN (
                SELECT l1.ToProductId
                FROM {{schema}}.ShopProductLinks AS l1
                WHERE l1.FromProductId = 3));";

    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml is not translated into a file, since only CSharpEntity and CSharpQuery roles exist; its table, schema and column information is carried by the SQL text and by the property names of the entity classes.",
    "Each entity class is written in its own file named after the class, with the namespace Shop in file-scoped form.",
    "The {{schema}} placeholder is written literally before each table name in the SQL text, unbracketed, as the placeholder is replaced textually before compilation.",
    "The HQL query is translated to T-SQL with the same table aliases and the same nested IN structure; the result columns are listed explicitly in the order the caller reads them.",
    "ShopProductLinks.ToProductId and FromProductId are NOT NULL in the mapping, so the IN subqueries have no NULL-related semantic differences from the HQL source.",
    "Dapper maps result columns to entity properties by exact name, since DefaultTypeMap.MatchNamesWithUnderscores is false; the column aliases in the SQL equal the property names, so no alias mapping is needed.",
    "The entity classes drop the NHibernate 'virtual' modifier, since they are plain classes for Dapper; the property names and types are unchanged.",
    "Non-nullable reference properties (Name, Description, Sku, ProductName) are kept as in the input; they produce nullable-reference warnings (CS8618) at compile time but no errors.",
    "The query class is named FindResultQuery, because the method FindResult cannot share its name with the enclosing class; the method name FindResult is kept.",
    "The query takes no parameters beyond the connection, as specified for FindResult; the literal values 1 and 3 are kept inline in the SQL, as in the HQL source.",
    "The connection is used as given; the method opens and closes nothing and starts no transaction, in line with the caller's environment."
  ]
}
```