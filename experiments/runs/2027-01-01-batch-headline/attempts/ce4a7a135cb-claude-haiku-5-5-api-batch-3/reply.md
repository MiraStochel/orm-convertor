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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<ShopOrder> FindResult(IDbConnection connection)
    {
        const string sql =
            "SELECT CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled " +
            "FROM {{schema}}.ShopOrders " +
            "WHERE PlacedAt > '2025-01-01'";

        return connection.Query<ShopOrder>(sql, new { }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the roles CSharpEntity and CSharpQuery exist in the answer, so Shop.hbm.xml is not emitted as a file. Its content is carried by the entity classes (one file per class) and by the table name in the SQL text of the query.",
    "Shop.cs is translated into seven entity files, one per class, with the same names and namespace Shop. The NHibernate 'virtual' modifiers are dropped because Dapper needs no proxies. Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; the nullable string properties (ShopCustomer.Notes, ShopOrderLineAllocation.Notes) and int? ParentDepartmentId keep their nullability as in the input.",
    "The HQL query FindResult.hql is translated into FindResult.cs. Its method is FindResult(IDbConnection connection) and it is held by the class FindResultQuery, because a method cannot share the name of its enclosing class. It returns List<ShopOrder>, since the query returns whole ShopOrder entities, and it selects the five columns CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled in that order.",
    "The table is {{schema}}.ShopOrders, as the mapping file gives it. The HQL filter is kept as the literal '2025-01-01' compared to PlacedAt, as NHibernate sends it. The date is unambiguous under DATEFORMAT mdy and ymd, so the implicit conversion to the column type yields the same rows.",
    "The query takes no parameters, so the anonymous object passed to Dapper is empty (new { }).",
    "Dapper maps columns to properties by case-insensitive name, as the default settings provide, and the property names equal the column names, so no aliases are needed.",
    "The column data types are taken from the mapping file (Int32, String, AnsiString, Decimal, DateTime, Boolean) and mapped to int, string, decimal, DateTime and bool. The actual SQL Server column types are assumed to match those mappings.",
    "The using directives are written explicitly in the query file even though the caller supplies System.Collections.Generic, System.Data is not implicit and is written explicitly, and System.Linq is written explicitly too; the entity file ShopOrder.cs carries using System; for DateTime."
  ]
}
```