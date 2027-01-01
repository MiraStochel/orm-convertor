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

FILE: FindResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice
            FROM {{schema}}.ShopOrderLines AS ol
            WHERE ol.ProductId IN (
                SELECT ol2.ProductId
                FROM {{schema}}.ShopOrderLines AS ol2
                INNER JOIN {{schema}}.ShopOrders AS o
                    ON o.CompanyId = ol2.CompanyId AND o.OrderId = ol2.OrderId
                WHERE o.CustomerId > 1)
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no Dapper counterpart and is not output; its table names, schema, key and column mapping are carried by the SQL text and the entity properties.",
    "The seven entity classes from Shop.cs are kept together in one entity file Shop.cs in the namespace Shop, with the same class and property names.",
    "Column-to-property mapping relies on Dapper's default case-insensitive name matching, so no attributes or type maps are used.",
    "The 'virtual' modifiers were dropped because Dapper does not need NHibernate proxies; the property names and types are kept.",
    "Non-nullable reference properties get a string.Empty initializer to avoid nullable warnings; nullable columns (Notes, ParentDepartmentId) are string? and int?.",
    "The AnsiString type of ShopProduct.Sku is mapped to string, since Dapper reads varchar into string.",
    "The decimal type of UnitPrice is used without a precision assumption; the database column precision is not given in the input.",
    "The using System; of the input is omitted because the caller supplies the implicit System namespace; System.Collections.Generic and System.Linq are also implicit and are used without repeating them.",
    "Schema placeholder {{schema}} is written unbracketed before each table name in the SQL text; no table annotation is used because Dapper does not read one.",
    "The HQL 'from ShopOrderLine ol where ol.ProductId in (select ...)' is translated to a SQL IN subquery over ShopOrderLines, with the inner join to ShopOrders on CompanyId and OrderId and the filter CustomerId > 1.",
    "The outer query selects the seven columns of ShopOrderLines in the order the caller reads them, so the result rows are whole ShopOrderLine entities.",
    "No DISTINCT is added, since the HQL has none and the outer query has no join that could duplicate rows.",
    "The query method is FindResult with no parameter beyond the connection, and it returns List<ShopOrderLine>; the containing class is named FindResultQuery.",
    "The ProductId comparison uses IN over a not-null column, so NULL handling in the subquery is the same as in the HQL.",
    "No ORDER BY is added, because the order of rows is not compared.",
    "The session settings given in the environment (ANSI options, DATEFIRST, language) do not affect the translated query text, which uses no date or string-specific functions."
  ]
}
```