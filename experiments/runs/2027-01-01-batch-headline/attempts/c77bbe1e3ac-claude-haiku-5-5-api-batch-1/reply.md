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

FILE: FindResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT p.ProductName AS ProductName, ol.Description AS Description
            FROM {{schema}}.ShopProducts AS p
            LEFT JOIN {{schema}}.ShopOrderLines AS ol
                ON ol.ProductId = p.ProductId AND ol.UnitPrice < p.UnitPrice
            """;

        return new List<dynamic>(connection.Query(sql));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The only query is FindResult.hql; it is translated to one SQL text run by Dapper with no parameters, and the method returns List<dynamic> through new List<dynamic>(connection.Query(sql)).",
    "The HQL left join with an explicit 'with' condition is translated to a SQL LEFT JOIN whose ON clause carries both conditions, so products without a matching order line yield one row with a NULL Description.",
    "The HQL entity names ShopProduct and ShopOrderLine are mapped to the tables {{schema}}.ShopProducts and {{schema}}.ShopOrderLines, as the hbm.xml file states; the {{schema}} placeholder is written as the schema prefix of each table in the SQL text.",
    "No ORDER BY is added, because the order of rows is not compared.",
    "Shop.hbm.xml has no separate translation file: Dapper needs no mapping file, and the caller allows no configuration. Its table names are carried into the SQL text, and its property types are carried into the C# property types (Int32 to int, Boolean to bool, DateTime to DateTime, Decimal to decimal, String and AnsiString to string, nullable Int32 to int?).",
    "Each entity class is written to its own file, keeps its name and property names, and drops the NHibernate 'virtual' modifier, because Dapper needs no proxies.",
    "Non-nullable string properties get the initializer string.Empty to avoid nullable warnings; this does not change what Dapper reads from the database.",
    "The composite keys and generators of the mapping are not modelled as attributes or code, because the translated code reads only and writes nothing.",
    "The query class is named FindResultQuery, because the method name FindResult is required for the method and a class of the same name would clash with it; the file is named FindResult.cs.",
    "The using directives in the query file are only those not supplied as implicit usings: Dapper and System.Data; the entity file ShopOrder.cs also carries using System for DateTime.",
    "The caller's session settings and the default Dapper settings are assumed, as stated; no transaction, type handler or type map is added."
  ]
}
```