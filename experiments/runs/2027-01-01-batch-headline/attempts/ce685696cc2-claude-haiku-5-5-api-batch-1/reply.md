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
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = """
        SELECT lc.Lines AS Lines, COUNT(*) AS Orders
        FROM (SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
              FROM {{schema}}.ShopOrderLines ol
              GROUP BY ol.CompanyId, ol.OrderId) lc
        WHERE lc.CompanyId > 1
        GROUP BY lc.Lines
        """;

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query class is named FindResultQuery because a static class cannot share its name with its method FindResult; the method is FindResult(IDbConnection connection) and returns List<dynamic>.",
    "The JPQL count(ol) is translated as COUNT(*). This holds because the IdClass key columns CompanyId, OrderId and LineNumber are primary key columns and therefore never NULL, so count(ol) equals the row count per group.",
    "The JPQL derived table is translated as a T-SQL derived table with alias lc; the outer WHERE lc.CompanyId > 1 filters the grouped rows before the outer GROUP BY lc.Lines, as in the JPQL.",
    "Lines and Orders are produced by SQL Server COUNT as int, whereas Hibernate returns Long; the values are assumed to compare equal.",
    "The {{schema}} placeholder is written unbracketed in the SQL text and in the Table attributes, and the Table attributes use System.ComponentModel.DataAnnotations.Schema, which is part of the .NET base class library and needs no package.",
    "Entity classes carry no key or column attributes: Dapper maps by property name, and the Java column names equal the Java property names. The IdClass nested key classes are not translated because Dapper does not need them and the query file does not use them.",
    "Java Integer keys and non-null int fields map to int; the nullable Java fields ParentDepartmentId and Notes map to int? and string?. Non-null Java String fields are initialized to string.Empty to satisfy nullable reference types.",
    "The Java Integer key fields of ShopOrder, ShopOrderLine, ShopOrderLineAllocation, ShopProduct, ShopDepartment and ShopProductLink map to int, because primary key columns are assumed to be NOT NULL.",
    "The LocalDateTime field maps to DateTime and the BigDecimal fields map to decimal; the generation strategy IDENTITY of ShopCustomer has no effect on reads and is not translated."
  ]
}
```