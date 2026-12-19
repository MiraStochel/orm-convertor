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

FILE: FindInOverAListOfValues.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindInOverAListOfValuesQuery
{
    public static List<ShopOrderLine> FindInOverAListOfValues(IDbConnection connection)
    {
        const string sql = """
            SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice]
            FROM [{{schema}}].[ShopOrderLines]
            WHERE [ProductId] IN (1, 2, 3)
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, an Anthropic model (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The schema placeholder {{schema}} is written literally in the table attributes and in the SQL text, as required; it is replaced before compilation.",
    "The seven Java entity classes map one-to-one to seven C# entity files; the nested CustomerOrderId, OrderLineId and OrderLineAllocationId classes of the @IdClass declarations are not translated into files, because Dapper needs no key class: composite keys are plain properties marked with [Key] and [Column(Order = n)], in the order of the Java @Id fields.",
    "The JPQL query is a single-table select with a literal IN list; it is translated to a T-SQL SELECT over [{{schema}}].[ShopOrderLines] with the same literal values (1, 2, 3), so no parameters are needed and the method takes only the connection.",
    "The JPQL 'select ol' returns whole entities, so the SQL selects all seven columns of ShopOrderLines, and Dapper maps them onto ShopOrderLine by property name.",
    "Java Integer fields for non-null columns are mapped to int; the nullable column ParentDepartmentId is mapped to int?, and the nullable Notes columns to string?.",
    "Java boolean maps to bool, BigDecimal to decimal (DECIMAL(18,4) keeps its scale in the SQL Server driver), and LocalDateTime to DateTime (DATETIME2(3) has no time-zone component).",
    "Non-nullable string properties are initialized to string.Empty to satisfy nullable reference types; Dapper overwrites them when reading rows.",
    "The Java @GeneratedValue(IDENTITY) of ShopCustomer is expressed by the DatabaseGenerated attribute only; Dapper does not generate keys and the translation performs no inserts.",
    "The [Table] and [Column] attributes are informational: Dapper does not read them, and the table and column names used at runtime come from the SQL text and from the property names.",
    "The query class is named FindInOverAListOfValuesQuery to keep the method name FindInOverAListOfValues as written in the input; the file is named after the method, as the query-file rule requires the file name to end in .cs.",
    "The Java package Shop becomes the namespace Shop in every file, as the input has it.",
    "The database tables are read only; the translation creates, alters and drops nothing."
  ]
}
```