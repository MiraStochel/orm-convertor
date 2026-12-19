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

FILE: FindConstantOfAMoment.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindConstantOfAMomentQuery
{
    public static List<ShopOrder> FindConstantOfAMoment(IDbConnection connection)
    {
        const string sql = """
            SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.[PlacedAt] > '2025-01-01'
            """;

        return connection.Query<ShopOrder>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The HQL query 'from ShopOrder o where o.PlacedAt > '2025-01-01'' has no parameters, so the translated SQL keeps the string literal inline; SQL Server converts the ISO string '2025-01-01' implicitly to DATETIME2, giving the same boundary (2025-01-01 00:00:00) that NHibernate produces.",
    "The query selects the columns CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled from [{{schema}}].[ShopOrders] in that order and maps them by name onto the ShopOrder entity, as the caller requires.",
    "Dapper has no mapping file, so the mapping of the .hbm.xml file is carried by the SQL text (table and column names) and by a System.ComponentModel.DataAnnotations.Schema TableAttribute on each entity class with Schema = \"{{schema}}\"; the attribute is informational for Dapper.",
    "The NHibernate 'virtual' modifiers were dropped because Dapper needs no proxies, and no lazy loading is used.",
    "Non-nullable string properties are initialised to string.Empty so that the code compiles without nullable-reference warnings; nullable columns (Notes, ParentDepartmentId) map to string? and int?.",
    "The entity classes are written one per file, named after the class, and all live in the namespace Shop; the composite keys are not expressed as attributes because Dapper does not use them.",
    "Only FindConstantOfAMoment is a query in the input, so it is the only query file; the other entity classes are translated as entity files without queries.",
    "The query method uses connection.Query<ShopOrder>(sql) without a parameter object, because the query takes no parameter besides the connection; the connection is assumed to be open, as the caller guarantees.",
    "The result order is not guaranteed by SQL without ORDER BY; the caller does not compare order, so no ORDER BY was added.",
    "The query class is named FindConstantOfAMomentQuery and holds the method FindConstantOfAMoment, to avoid a clash between the class name and the method name.",
    "The DATETIME2(3) precision and the DateTime property type are assumed to round-trip without change through Dapper's default type handling."
  ]
}
```