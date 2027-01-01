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

FILE: FindResultQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<ShopProduct> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT p.ProductId, p.ProductName, p.Sku, p.UnitPrice, p.IsDiscontinued
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.ProductName LIKE 'W%'
            """;
        return connection.Query<ShopProduct>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each Java entity class becomes one C# entity class with the same name and property names; the namespace is Shop, taken from the package Shop.",
    "Java Integer on NOT NULL columns maps to int; Integer on the nullable column ParentDepartmentId maps to int?; the nullable column Notes maps to string?.",
    "Java String maps to string; NOT NULL string properties are initialised to string.Empty so that nullable reference types produce no warnings.",
    "Java boolean maps to bool (BIT); LocalDateTime maps to DateTime (DATETIME2(3)); BigDecimal maps to decimal (DECIMAL(18,4)).",
    "ShopMapper.xml contains only resultMap definitions and no query, so it produces no query file. Its column-to-property mappings are the default Dapper name matching, and its composite id declarations have no Dapper counterpart and are not needed.",
    "The only query is findResult from FindResultMapper.xml. It is translated to the method FindResult in the class FindResultQuery, in file FindResultQuery.cs, and it takes only the connection because it has no parameters.",
    "SELECT * is replaced by an explicit column list in the table's column order (ProductId, ProductName, Sku, UnitPrice, IsDiscontinued), which returns the same columns in the same order.",
    "The placeholder {{schema}} is written inside brackets as [{{schema}}].[ShopProducts]; the LIKE predicate 'W%' is kept unchanged, so the collation-dependent matching is the same as in the source query.",
    "The query uses a raw string literal, not an interpolated string, so the placeholder is not interpreted by C#.",
    "Dapper Query<T> is buffered and .ToList() materialises the result, so the method returns a List<ShopProduct>."
  ]
}
```