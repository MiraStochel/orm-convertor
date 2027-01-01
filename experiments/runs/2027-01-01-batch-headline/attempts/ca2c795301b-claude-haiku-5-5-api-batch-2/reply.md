FILE: Shop.cs | CSharpEntity
```csharp
using System;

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

FILE: FindResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Shop;

public static class FindResultQuery
{
    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId,
                   ol.Description, ol.Quantity, ol.UnitPrice
            FROM {{schema}}.ShopOrderLines AS ol
            WHERE ol.Quantity > 1
              AND ol.ProductId IN (
                  SELECT l2.ToProductId
                  FROM {{schema}}.ShopProductLinks AS l2
                  WHERE l2.FromProductId = 3
                     OR l2.FromProductId IN (
                         SELECT l1.ToProductId
                         FROM {{schema}}.ShopProductLinks AS l1
                         WHERE l1.FromProductId = 3))
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are all placed in one file, Shop.cs, in the file-scoped namespace Shop; the input's virtual modifiers are dropped because Dapper needs no proxies.",
    "Non-nullable string properties are initialised to string.Empty so that nullable reference types produce no warnings; nullable columns (Notes, ParentDepartmentId) keep nullable types.",
    "Dapper has no mapping attributes for tables, so the table names, schema placeholder and key columns from Shop.hbm.xml are carried only into the SQL text; Shop.hbm.xml has no separate translated file.",
    "The ID generators (identity, assigned) and the composite keys are not translated because the only query is read-only and Dapper performs no key generation.",
    "The only query, FindResult, is translated to T-SQL with explicit column lists in the order CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice; the HQL 'from ShopOrderLine' is translated to the table {{schema}}.ShopOrderLines and the ShopProductLink references to {{schema}}.ShopProductLinks.",
    "The literals 1 and 3 from the HQL are kept as literals because the source query has no parameters, so the method takes only the connection.",
    "The nested IN subqueries are translated directly; ToProductId is NOT NULL in the mapping, so the IN predicates have no NULL-related differences from HQL.",
    "The query class is named FindResultQuery, because the method is named FindResult and a class cannot share the name of a method in the same scope without ambiguity for the caller; the method name is kept as FindResult.",
    "Column types are assumed compatible with the C# types in the entities (int, string, decimal); Sku is mapped as a string as AnsiString maps to varchar.",
    "The query returns a buffered list via connection.Query<ShopOrderLine>(sql).ToList(), with no command timeout or transaction handling in the code, since the caller supplies those.",
    "No Dapper type handler, type map or settings are changed, as the environment specification requires."
  ]
}
```