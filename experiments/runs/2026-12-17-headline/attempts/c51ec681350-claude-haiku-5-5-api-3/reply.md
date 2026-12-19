FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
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

FILE: FindGroupingOverAGroupedResult.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindGroupingOverAGroupedResultQuery
{
    public static List<dynamic> FindGroupingOverAGroupedResult(IDbConnection connection)
    {
        const string sql = """
            SELECT lc.Lines AS Lines, COUNT_BIG(*) AS Orders
            FROM (
                SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT_BIG(*) AS Lines
                FROM [{{schema}}].[ShopOrderLines] AS ol
                GROUP BY ol.CompanyId, ol.OrderId
            ) AS lc
            WHERE lc.CompanyId > 1
            GROUP BY lc.Lines;
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each Java entity becomes a C# class of the same name with one property per column, named as the Java field; nullable columns (Notes, ParentDepartmentId) are typed string? and int?, NOT NULL strings get an empty-string initializer.",
    "Primary keys are marked with [Key] and, for composite keys, [Column(Order = n)] in the order of the Java @IdClass / primary key constraint; ShopCustomers.CustomerId is marked as identity. Dapper maps by property name and does not need these attributes; they document the mapping and use only System.ComponentModel.DataAnnotations, which is part of the .NET 10 shared framework.",
    "The Java nested CustomerOrderId, OrderLineId and OrderLineAllocationId IdClass types are not translated: Dapper needs no composite-key object, and the key is carried by the entity properties.",
    "LocalDateTime maps to DateTime (DATETIME2(3) has no offset); boolean maps to bool (BIT); BigDecimal maps to decimal (DECIMAL(18,4)); Integer and int map to int.",
    "The JPQL query contains a subquery in the FROM clause, which is rendered as a T-SQL derived table with the same aliases. The inner grouping counts ShopOrderLines rows per (CompanyId, OrderId); the outer WHERE filters on CompanyId > 1 before the outer grouping by Lines and counting orders.",
    "Hibernate's count() returns a Long, so COUNT_BIG(*) is used in T-SQL to return bigint values for both Lines and Orders, matching the Long type Hibernate returns.",
    "The query returns a projection, so it returns List<dynamic> via Dapper's Query<dynamic>; the caller reads the columns Lines and Orders by name. The query class is named FindGroupingOverAGroupedResultQuery because a C# class cannot share the name of its method.",
    "Every table reference, in attributes and in the SQL text, uses the placeholder {{schema}} as the schema, as the rules require.",
    "The query needs no parameters, so the method takes only the connection."
  ]
}
```