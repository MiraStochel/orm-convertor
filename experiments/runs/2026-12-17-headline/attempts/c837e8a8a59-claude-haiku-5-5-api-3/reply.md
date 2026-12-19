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

FILE: FindCaseNestedInAnElseInAProjection.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCaseNestedInAnElseInAProjectionQuery
{
    public static List<dynamic> FindCaseNestedInAnElseInAProjection(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.[LineNumber] AS [LineNumber],
                   CASE WHEN ol.[Quantity] > 10 THEN 'bulk'
                        ELSE CASE WHEN ol.[Quantity] > 5 THEN 'several' ELSE 'single' END
                   END AS [Volume]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The {{schema}} placeholder is written as the schema in the [Table] attributes and in the SQL text, as the input writes it in each @Table annotation.",
    "Table, Key, Column and DatabaseGenerated attributes from System.ComponentModel.DataAnnotations and System.ComponentModel.DataAnnotations.Schema are used as mapping metadata only; Dapper core does not read them and the query methods rely on the column names matching the property names.",
    "Entity property names are the Java field names without the prefix; Java Integer and int map to int (non-null for NOT NULL columns, int? for ParentDepartmentId), String to string (non-null for NOT NULL columns, string? for nullable Notes columns), BigDecimal to decimal, boolean to bool, LocalDateTime (DATETIME2(3)) to DateTime.",
    "The Java nested CustomerOrderId, OrderLineId and OrderLineAllocationId IdClass types are not translated as separate classes; their key columns are kept as [Key] properties with Column(Order) on the entity, since Dapper does not use composite id classes.",
    "Dapper's Query needs no mapping of the id classes; the entities are not used as result types by the single query, which returns dynamic rows.",
    "The query class is named FindCaseNestedInAnElseInAProjectionQuery, because a C# member cannot share the name of its enclosing type and the required method is named FindCaseNestedInAnElseInAProjection.",
    "The JPQL entity ShopOrderLine is mapped to the table [{{schema}}].[ShopOrderLines] with alias ol; the JPQL case expression is written as nested T-SQL CASE expressions with the same comparisons and the same varchar literals.",
    "The source query has no ORDER BY and the caller does not compare row order, so none is added.",
    "The query takes no parameters, so the Dapper call passes no parameter object.",
    "Dapper's dynamic rows expose the columns LineNumber and Volume under the aliases given in the SQL text.",
    "No repository, configuration or connection string is produced, as the task requires."
  ]
}
```