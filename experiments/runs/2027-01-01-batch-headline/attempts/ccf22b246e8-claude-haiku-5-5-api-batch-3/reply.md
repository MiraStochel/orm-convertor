FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = @"
SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice
FROM {{schema}}.ShopOrderLines AS ol
WHERE EXISTS (
    SELECT 1
    FROM {{schema}}.ShopOrderLineAllocations AS a
    WHERE a.CompanyId = ol.CompanyId
      AND a.OrderId = ol.OrderId
      AND a.LineNumber = ol.LineNumber
)";

    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are split into one file per class (ShopCustomer.cs, ShopOrder.cs, etc.), each in the file-scoped namespace Shop, with the same property names as the input.",
    "Property types follow the mapping: Int32 to int, String to string, DateTime to DateTime, Boolean to bool, Decimal to decimal, AnsiString (Sku) to string, and nullable columns (Notes, ParentDepartmentId) to string? and int?.",
    "Non-nullable string properties are initialised to string.Empty so that nullable reference types produce no CS8618 warnings. This has no effect on Dapper mapping.",
    "Each entity carries a [Table] attribute from System.ComponentModel.DataAnnotations.Schema with the table name and Schema = \"{{schema}}\", as documentation of the mapping. Dapper does not read this attribute; the table is named in the SQL text.",
    "The composite keys, identity and assigned generators, and the lengths or types the mapping states (for example AnsiString) have no Dapper equivalent. Only reads are translated, so none of them affects the queries.",
    "The HQL query 'from ShopOrderLine ol where exists (...)' is translated to an SQL SELECT over {{schema}}.ShopOrderLines with a WHERE EXISTS subquery on {{schema}}.ShopOrderLineAllocations joined by CompanyId, OrderId and LineNumber. It selects the seven columns in the order given by the caller and returns the same rows, with no duplicates.",
    "The query class is named FindResultQuery; its public static method is FindResult(IDbConnection connection), returning List<ShopOrderLine>. The method takes no other arguments because the source query has no parameters.",
    "Dapper maps result columns to properties by case-insensitive name, as its default settings do, so no aliases are needed. The results are buffered with ToList().",
    "The method does not open, close or dispose the connection, and does not set a command timeout. Dapper's default command timeout is not changed, as the task requires.",
    "The {{schema}} placeholder is written literally in the SQL text and in the [Table] attributes, as the task requires; it is replaced before compilation."
  ]
}
```