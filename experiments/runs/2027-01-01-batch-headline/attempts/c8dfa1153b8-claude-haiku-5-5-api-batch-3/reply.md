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

FILE: FindResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<ShopOrderLine> FindResult(IDbConnection connection, IEnumerable<int> ids)
    {
        const string sql = """
            SELECT CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice
            FROM {{schema}}.ShopOrderLines
            WHERE ProductId IN @ids
            """;

        return connection.Query<ShopOrderLine>(sql, new { ids }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no runtime counterpart in Dapper. Its table names, schema placeholder, column names and property names are carried into the SQL text and the entity classes; no mapping code was produced.",
    "Each entity class is in its own file, named after the class. The input's 'virtual' modifiers were dropped because Dapper needs no proxies.",
    "Non-nullable string properties are initialised to string.Empty so that the build produces no nullable warnings. Dapper overwrites them with the column values.",
    "The hbm type AnsiString for ShopProduct.Sku is mapped to string, which Dapper reads from varchar columns.",
    "Table names are written as {{schema}}.<TableName> inside the SQL text. No [Table] attributes were added, since Dapper does not read them.",
    "The query class is named FindResultQuery because a nested or enclosing class cannot share its name with the method FindResult. The method keeps the name FindResult and the file is named FindResult.cs.",
    "The parameter ids is typed IEnumerable<int>; Dapper expands it for 'IN @ids' in the SQL text. A List<int> passed by the caller works unchanged.",
    "An empty ids list yields an empty result in this translation. Dapper expands it to an empty set, so no rows are returned. I did not verify how the NHibernate query behaves for an empty in-list.",
    "Dapper's IN expansion creates one parameter per list element. SQL Server limits a command to 2100 parameters, so the caller is assumed to pass lists well below that size.",
    "The SQL selects the seven columns of ShopOrderLines explicitly rather than SELECT *, and the entity returned is ShopOrderLine, matching the HQL 'from ShopOrderLine'.",
    "Composite keys are not enforced by the translation. Rows are returned once each because the IN predicate does not duplicate rows; the NHibernate session's identity map (one instance per key) does not apply to Dapper, which creates a new instance per row.",
    "The raw string literal in FindResult.cs requires C# 11 or later, which is satisfied by the required C# 14 build.",
    "No transaction, timeout or connection handling is coded; the caller supplies the open connection and its settings as stated in the environment."
  ]
}
```