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
    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("Name")]
    public string Name { get; set; } = string.Empty;

    [Column("Notes")]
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
    [Column("CompanyId", Order = 0)]
    public int CompanyId { get; set; }

    [Key]
    [Column("OrderId", Order = 1)]
    public int OrderId { get; set; }

    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("PlacedAt")]
    public DateTime PlacedAt { get; set; }

    [Column("IsCancelled")]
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
    [Column("CompanyId", Order = 0)]
    public int CompanyId { get; set; }

    [Key]
    [Column("OrderId", Order = 1)]
    public int OrderId { get; set; }

    [Key]
    [Column("LineNumber", Order = 2)]
    public int LineNumber { get; set; }

    [Column("ProductId")]
    public int ProductId { get; set; }

    [Column("Description")]
    public string Description { get; set; } = string.Empty;

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice")]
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
    [Column("CompanyId", Order = 0)]
    public int CompanyId { get; set; }

    [Key]
    [Column("OrderId", Order = 1)]
    public int OrderId { get; set; }

    [Key]
    [Column("LineNumber", Order = 2)]
    public int LineNumber { get; set; }

    [Key]
    [Column("AllocationId", Order = 3)]
    public int AllocationId { get; set; }

    [Column("AllocatedQuantity")]
    public int AllocatedQuantity { get; set; }

    [Column("Notes")]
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
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Column("ProductName")]
    public string ProductName { get; set; } = string.Empty;

    [Column("Sku")]
    public string Sku { get; set; } = string.Empty;

    [Column("UnitPrice")]
    public decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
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
    [Column("DepartmentId")]
    public int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public int? ParentDepartmentId { get; set; }

    [Column("Name")]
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
    [Column("LinkId")]
    public int LinkId { get; set; }

    [Column("FromProductId")]
    public int FromProductId { get; set; }

    [Column("ToProductId")]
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
    private const string Sql = @"
SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId], ol.[Description], ol.[Quantity], ol.[UnitPrice]
FROM [{{schema}}].[ShopOrderLines] ol
WHERE ol.[ProductId] IN (
    SELECT ol2.[ProductId]
    FROM [{{schema}}].[ShopOrderLines] ol2
    INNER JOIN [{{schema}}].[ShopOrders] o
        ON o.[CompanyId] = ol2.[CompanyId] AND o.[OrderId] = ol2.[OrderId]
    WHERE o.[CustomerId] > 1)";

    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Dapper does no table or schema mapping; the Java table annotations are translated as System.ComponentModel.DataAnnotations.Schema.TableAttribute with Schema = \"{{schema}}\", which Dapper ignores.",
    "Composite primary keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are expressed with KeyAttribute and ColumnAttribute Order values; the Java IdClass helper classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated because Dapper needs no key class.",
    "Java Integer and int map to C# int, except the nullable column ParentDepartmentId, which maps to int?; Java boolean maps to bool; BigDecimal maps to decimal; LocalDateTime maps to DateTime; String maps to string, and nullable String columns (Notes) map to string?.",
    "Non-nullable string properties are initialised to string.Empty to satisfy nullable reference types.",
    "Java property names and column names are identical, so Dapper's default case-insensitive name matching maps every column to its property without any type handler or column alias.",
    "ShopCustomer.CustomerId is an identity column and is marked DatabaseGenerated(Identity); no other entity has generated keys.",
    "FindResult has no parameters in the source, so the translated method takes only the IDbConnection. The JPQL 'in' subquery with an inner join is translated to a T-SQL IN subquery with an INNER JOIN on the same two-column key; ProductId is NOT NULL, so no NULL semantics differ from JPQL.",
    "The subquery may return duplicate ProductId values; IN treats them the same as JPQL, and the outer query returns each ShopOrderLines row once because it selects only from the outer table.",
    "The query is written with no parameter object, so Dapper is called with the SQL text alone; the default command timeout of the connection is used because the translation does not configure it.",
    "The source JPQL has no ORDER BY, so the translated query has none; the order of rows is not compared.",
    "The query class is named FindResultQuery to avoid a clash with the method name FindResult; the method itself is named FindResult as the brief requires.",
    "The SQL text is a constant verbatim string containing the literal {{schema}} placeholder in every table reference, as required."
  ]
}
```