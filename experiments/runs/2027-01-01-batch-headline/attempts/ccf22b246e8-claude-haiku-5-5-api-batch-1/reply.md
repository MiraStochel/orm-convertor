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
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    [Key, Column(Order = 0)]
    public int CompanyId { get; set; }

    [Key, Column(Order = 1)]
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
    [Key, Column(Order = 0)]
    public int CompanyId { get; set; }

    [Key, Column(Order = 1)]
    public int OrderId { get; set; }

    [Key, Column(Order = 2)]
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
    [Key, Column(Order = 0)]
    public int CompanyId { get; set; }

    [Key, Column(Order = 1)]
    public int OrderId { get; set; }

    [Key, Column(Order = 2)]
    public int LineNumber { get; set; }

    [Key, Column(Order = 3)]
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

FILE: FindResult.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = """
        SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice
        FROM {{schema}}.ShopOrderLines AS ol
        WHERE EXISTS (
            SELECT 1
            FROM {{schema}}.ShopOrderLineAllocations AS a
            WHERE a.CompanyId = ol.CompanyId
              AND a.OrderId = ol.OrderId
              AND a.LineNumber = ol.LineNumber)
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
  "model": "Claude (Anthropic), exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no role of its own in the answer: its table, schema, key and column mappings were carried into the entity classes as System.ComponentModel.DataAnnotations.Schema.TableAttribute (with Schema = \"{{schema}}\"), KeyAttribute and ColumnAttribute(Order) annotations. Dapper ignores them; the mapping is used only for documentation and the SQL text.",
    "Each entity class is in its own file named after the class, with a file-scoped namespace Shop. The namespace of the input is Shop.",
    "The 'virtual' modifiers of the NHibernate entities were dropped, since Dapper needs no proxies; all properties keep their names and have public getters and setters.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; nullable columns (Notes, ParentDepartmentId) are string? and int?.",
    "Types follow the input: Int32 to int, String to string, AnsiString to string (no DB-side conversion is forced), DateTime to DateTime, Boolean to bool, Decimal to decimal.",
    "The HQL query 'from ShopOrderLine ol where exists (select a.AllocationId from ShopOrderLineAllocation a ...)' is translated to a T-SQL SELECT over {{schema}}.ShopOrderLines with a correlated EXISTS over {{schema}}.ShopOrderLineAllocations joined on CompanyId, OrderId and LineNumber. The select list inside EXISTS was written as SELECT 1, which does not change the rows returned.",
    "The query returns whole ShopOrderLine entities in the order of the requested seven columns; Dapper maps them by name, which works because the column names equal the property names and DefaultTypeMap.MatchNamesWithUnderscores is false.",
    "The query class is named FindResultQuery, since the method FindResult must not share the name of its class; the method signature is public static List<ShopOrderLine> FindResult(IDbConnection connection) with no additional parameters, as the source query has none.",
    "The query uses a raw string literal for its SQL and no explicit transaction, parameters or command timeout, relying on the caller's environment as described.",
    "The ShopCustomer, ShopOrder, ShopOrderLineAllocation, ShopProduct, ShopDepartment and ShopProductLink classes are translated to entity files although FindResult only needs ShopOrderLine; they are kept because the rules ask for every input class.",
    "The System.ComponentModel.DataAnnotations and System.ComponentModel.DataAnnotations.Schema namespaces are assumed to be part of the .NET 10 shared framework, so no additional package is needed.",
    "The table name ShopOrderLineAllocations is taken as written in the mapping; the column data types in the database are assumed to match the mapping types."
  ]
}
```