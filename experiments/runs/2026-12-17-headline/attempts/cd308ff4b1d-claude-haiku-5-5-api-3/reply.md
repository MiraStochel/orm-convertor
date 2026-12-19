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

FILE: FindInListWithABoundValueQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindInListWithABoundValueQuery
{
    private const string Sql = """
        SELECT CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice
        FROM {{schema}}.ShopOrderLines
        WHERE ProductId IN (1, 2, @extra)
        """;

    public static List<ShopOrderLine> FindInListWithABoundValue(IDbConnection connection, int extra)
    {
        return connection.Query<ShopOrderLine>(Sql, new { extra }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The HQL query 'from ShopOrderLine ol where ol.ProductId in (1, 2, :extra)' is translated to SELECT over {{schema}}.ShopOrderLines with WHERE ProductId IN (1, 2, @extra), returning all seven columns of ShopOrderLines.",
    "The table name is written as {{schema}}.ShopOrderLines, unbracketed, with {{schema}} replaced by the real schema before compilation.",
    "Column names in the database equal the property names given in the mapping, so Dapper's default name matching (case-insensitive) maps each column to its property without aliases.",
    "The query method is named FindInListWithABoundValue as in the input, but it sits in a class named FindInListWithABoundValueQuery, because a member cannot share the name of its enclosing class in C#.",
    "The mapping file Shop.hbm.xml has no separate output: Dapper needs no mapping file, so its table, schema, column and key information is carried by the SQL text and the entity classes.",
    "One entity file is written per class of Shop.cs, each in namespace Shop with a file-scoped namespace; the file names are the class names with the .cs extension.",
    "The 'virtual' modifiers of the NHibernate entities are dropped, because Dapper uses no lazy-loading proxies.",
    "Nullability follows the input: Notes (ShopCustomer, ShopOrderLineAllocation), ParentDepartmentId (ShopDepartment) are nullable; the other reference-type properties are non-nullable and initialised to string.Empty to avoid nullable warnings. A NULL in a non-nullable database column would fail the read in Dapper, as NHibernate would.",
    "Sku is mapped as AnsiString in NHibernate and is read as a .NET string by Dapper; the value is the same for varchar data.",
    "Implicit usings (System, System.Collections.Generic, System.Linq) are not repeated in the files, since the caller supplies them; the query file adds only System.Data and Dapper.",
    "The query uses no ORDER BY, since the order of the rows is not compared.",
    "The anonymous parameter object new { extra } matches the SQL parameter @extra by name."
  ]
}
```