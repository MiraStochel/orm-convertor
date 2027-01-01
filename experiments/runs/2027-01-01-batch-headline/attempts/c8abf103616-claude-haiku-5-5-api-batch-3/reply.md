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
using System;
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
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = """
        SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice
        FROM {{schema}}.ShopOrderLines AS ol
        WHERE ol.ProductId IN (
            SELECT ol2.ProductId
            FROM {{schema}}.ShopOrderLines AS ol2
            INNER JOIN {{schema}}.ShopOrders AS o
                ON o.CompanyId = ol2.CompanyId AND o.OrderId = ol2.OrderId
            WHERE o.CustomerId > 1)
        """;

    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model made by Anthropic (exact version not stated in the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each input class becomes one entity file in namespace Shop; the virtual modifiers are dropped because Dapper does not need them.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; nullable columns (Notes, ParentDepartmentId) use string? and int?.",
    "Each entity carries a [Table] attribute with the table name and Schema = \"{{schema}}\"; the composite keys are not annotated, since Dapper does not use key attributes.",
    "Dapper maps columns to properties by name, case-insensitively, as the defaults require; the column names equal the property names in the mapping, so no aliases are needed.",
    "The mapping file Shop.hbm.xml has no Dapper counterpart and is not translated to a file; its table, schema, column and type information is reflected in the [Table] attributes and the SQL text.",
    "The HQL query is translated to T-SQL: the outer select reads ShopOrderLines, the IN subquery joins ShopOrderLines to ShopOrders on CompanyId and OrderId with the filter CustomerId > 1, and the HQL 'with' clause becomes an ON clause.",
    "An IN subquery is a semi-join, so the outer rows are not duplicated by the inner join; ProductId is not null, so NULL semantics of IN do not change the result.",
    "The query method is FindResult in the static class FindResultQuery, with the file name FindResult.cs; it takes only the IDbConnection, because the source query has no parameters.",
    "The method returns List<ShopOrderLine> because the source query returns whole ShopOrderLine entities.",
    "Dapper's Query call is made without a parameter object, because the query has no parameters.",
    "The SQL is a raw string literal; the {{schema}} placeholder is written as the schema of each table, as the rules require."
  ]
}
```