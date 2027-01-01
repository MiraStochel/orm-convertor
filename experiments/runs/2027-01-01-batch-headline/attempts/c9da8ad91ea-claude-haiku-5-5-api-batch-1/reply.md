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
    private const string Sql = """
        SELECT p.[ProductName] AS [ProductName], ol.[Description] AS [Description]
        FROM [{{schema}}].[ShopProducts] AS p
        LEFT JOIN [{{schema}}].[ShopOrderLines] AS ol
            ON ol.[ProductId] = p.[ProductId] AND ol.[UnitPrice] < p.[UnitPrice]
        """;

    public static List<dynamic> FindResult(IDbConnection connection)
        => connection.Query<dynamic>(Sql).ToList();
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml is not translated into a file: Dapper needs no mapping, the table and schema names are written into the SQL text, and the rules forbid configuration files.",
    "The seven entity classes of Shop.cs are each written to their own file, named after the class; the NHibernate 'virtual' modifiers are dropped because Dapper needs no proxies.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; nullable columns (Notes, ParentDepartmentId) are declared nullable.",
    "Column types follow the mapping: Int32 to int, Decimal to decimal, Boolean to bool, DateTime to DateTime (DATETIME2(3)), AnsiString Sku to string (VARCHAR(32)).",
    "The HQL 'left join ... with <condition>' is translated to a SQL LEFT JOIN whose ON clause holds both conditions, so products without a matching order line still return one row with a NULL Description.",
    "The HQL alias 'p' and 'ol' are kept as SQL aliases; the HQL entity names are mapped to the schema-qualified tables {{schema}}.ShopProducts and {{schema}}.ShopOrderLines.",
    "FindResult takes only the connection and returns List<dynamic> from Query<dynamic> with no parameters; the row order is not defined, as the caller does not compare it.",
    "The query class is named FindResultQuery, holding the public static method FindResult, because the file name and the method name must both be kept and a class cannot share the name of its method.",
    "No using directives beyond Dapper and System.Data are written, since the implicit usings System, System.Collections.Generic and System.Linq are supplied by the caller; System is used in ShopOrder.cs only for DateTime."
  ]
}
```