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

FILE: FindArithmeticInAProjection.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindArithmeticInAProjectionQuery
{
    private const string Sql =
        "SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total FROM [{{schema}}].[ShopOrderLines] AS ol";

    public static List<dynamic> FindArithmeticInAProjection(IDbConnection connection)
    {
        return new List<dynamic>(connection.Query<dynamic>(Sql));
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact model name and version not confirmed in this context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the query FindArithmeticInAProjection is translated into a query file; ShopMapper.xml contains only resultMap definitions and no queries, so no query methods exist for them. Dapper maps by column name, so the resultMaps are represented by the entity classes alone.",
    "Entity classes are named and namespaced as in the input (namespace Shop;), with one file per Java class: ShopCustomer, ShopOrder, ShopOrderLine, ShopOrderLineAllocation, ShopProduct, ShopDepartment, ShopProductLink.",
    "Java Integer and int map to C# int, boolean to bool, BigDecimal to decimal, LocalDateTime to DateTime, String to string. Nullable columns (ShopCustomer.Notes, ShopOrderLineAllocation.Notes, ShopDepartment.ParentDepartmentId) map to nullable C# types (string?, int?) because their columns are NULL-able; the Java Integer fields for NOT NULL columns map to non-nullable int.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; this has no effect on values read from the database.",
    "The query SQL is written with the table name bracketed as [{{schema}}].[ShopOrderLines] and the alias ol kept; the column aliases LineNumber and Total are kept so the dynamic rows carry the names the caller reads.",
    "The query returns List<dynamic> built from Dapper's untyped Query<dynamic>, with no parameters, so the method takes only the IDbConnection. System.Linq is not needed because the list is built with the List<T>(IEnumerable<T>) constructor, and the implicit usings cover System and System.Collections.Generic.",
    "The query class is named FindArithmeticInAProjectionQuery, and the file is named FindArithmeticInAProjection.cs, since the role requires a .cs extension and the method name is fixed by the caller.",
    "The decimal type is used for Quantity * UnitPrice; the projected Total is returned by Dapper as the database's decimal value, which the caller compares as produced by the source query.",
    "Dapper's default column-name matching is assumed to be case-insensitive for the entity mappings, which is the default behaviour."
  ]
}
```