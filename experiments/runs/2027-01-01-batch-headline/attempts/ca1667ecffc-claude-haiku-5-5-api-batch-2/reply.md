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

FILE: FindResultMapper.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultMapper
{
    public static List<ShopProduct> FindResult(IDbConnection connection)
    {
        const string sql = "SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued FROM [{{schema}}].[ShopProducts] AS p WHERE p.ProductName LIKE 'W%'";
        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The only query in the input is findResult in FindResultMapper.xml; it became the public static method FindResult in the static class FindResultMapper (file FindResultMapper.cs), which returns List<ShopProduct>.",
    "ShopMapper.xml contains only resultMap definitions and no queries, so it produces no query file. Dapper maps columns to properties by name, so the resultMaps are realised by the entity classes and Dapper's default name matching; the id/result distinction has no Dapper counterpart and needs no code.",
    "Entity property types follow the database columns, not the Java types: NOT NULL INT is int, NULL INT is int?, NULL NVARCHAR is string?, NOT NULL NVARCHAR is string, DECIMAL(18,4) is decimal, BIT is bool, DATETIME2(3) is DateTime.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; this is the only deviation from a plain property declaration.",
    "Entity classes were produced for all seven Java classes, one file each, with the names and namespace Shop of the input.",
    "findResult was translated with an explicit column list (ProductId, ProductName, Sku, UnitPrice, IsDiscontinued) in table order instead of SELECT *; it returns the same columns and rows as the source query.",
    "The WHERE clause LIKE 'W%' is kept unchanged; case-insensitivity comes from the database collation SQL_Latin1_General_CP1_CI_AS, as in the source.",
    "The table is written as [{{schema}}].[ShopProducts] with the alias p kept from the source.",
    "The query takes no parameters, so the Dapper call passes no parameter object.",
    "Query<T> returns a buffered list, and ToList() materialises it, which matches the source's List result.",
    "No using directives beyond System.Data and Dapper were needed; List<T> and ToList come from the implicit usings System.Collections.Generic and System.Linq."
  ]
}
```