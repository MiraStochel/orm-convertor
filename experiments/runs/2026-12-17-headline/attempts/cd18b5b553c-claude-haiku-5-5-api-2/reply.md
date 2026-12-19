FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    [Key]
    [Column(Order = 0)]
    public int CompanyId { get; set; }

    [Key]
    [Column(Order = 1)]
    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    [Key]
    [Column(Order = 0)]
    public int CompanyId { get; set; }

    [Key]
    [Column(Order = 1)]
    public int OrderId { get; set; }

    [Key]
    [Column(Order = 2)]
    public int LineNumber { get; set; }

    public int ProductId { get; set; }

    public string Description { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    [Key]
    [Column(Order = 0)]
    public int CompanyId { get; set; }

    [Key]
    [Column(Order = 1)]
    public int OrderId { get; set; }

    [Key]
    [Column(Order = 2)]
    public int LineNumber { get; set; }

    [Key]
    [Column(Order = 3)]
    public int AllocationId { get; set; }

    public int AllocatedQuantity { get; set; }

    public string? Notes { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string Sku { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    public int LinkId { get; set; }

    public int FromProductId { get; set; }

    public int ToProductId { get; set; }
}
```

FILE: FindConcatenationOverANullableColumn.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindConcatenationOverANullableColumnQuery
{
    private const string Sql = """
        select c.CustomerId as CustomerId, (c.Name + ' (' + c.Notes + ')') as Label
        from {{schema}}.ShopCustomers c
        """;

    public static List<dynamic> FindConcatenationOverANullableColumn(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The HQL concat(c.Name, ' (', c.Notes, ')') is translated to the T-SQL + operator, not to CONCAT(). I assume NHibernate's MsSql dialect (inherited by MsSql2012Dialect) registers concat as a VarArgs function using + as separator, so Label is NULL for every customer whose Notes is NULL. The Dapper query reproduces this NULL behaviour.",
    "The HQL string literals ' (' and ')' are kept as SQL literals in the same position.",
    "The Shop.hbm.xml mapping has no Dapper counterpart. Its table names, schema and key definitions are carried by Table, Key and Column(Order) attributes from System.ComponentModel.DataAnnotations(.Schema) on each entity class; no separate mapping file is produced.",
    "Every table name is written as {{schema}}.TableName in the SQL text and as Schema = {{schema}} in the Table attribute.",
    "Entity classes are one file per class; virtual modifiers are dropped because Dapper needs no proxies.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; nullable string properties keep string?. Nullability follows the input (Notes, ParentDepartmentId and AllocationId-related Notes are nullable as in the input).",
    "The Sku property of type AnsiString in the mapping is typed as string.",
    "Composite keys are marked with one Key attribute per key property and Column(Order) in the mapping's key order.",
    "The query returns List<dynamic> from Query<dynamic>(...).ToList(); the query method is named as the source query, and its class is named FindConcatenationOverANullableColumnQuery because a member cannot share its enclosing type's name.",
    "The query takes only the connection, since the source query has no parameters.",
    "The query file uses a constant raw string literal for its SQL text."
  ]
}
```