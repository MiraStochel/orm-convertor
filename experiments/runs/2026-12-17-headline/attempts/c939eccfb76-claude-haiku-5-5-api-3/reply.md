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

FILE: FindCastInAConcatenation.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCastInAConcatenationQuery
{
    private const string Sql = """
        SELECT p.ProductId AS ProductId,
               CONCAT(N'#', CAST(p.ProductId AS NVARCHAR(20)), N' ', p.ProductName) AS Label
        FROM {{schema}}.ShopProducts AS p
        WHERE CAST(p.UnitPrice AS INT) > 100
        """;

    public static List<dynamic> FindCastInAConcatenation(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is mapped with a TableAttribute from System.ComponentModel.DataAnnotations.Schema carrying Schema = \"{{schema}}\"; this attribute is part of the .NET shared framework, not a package, and Dapper ignores it. Key attributes (Key, Column(Order), DatabaseGenerated) document the Java @Id and @IdClass mapping; Dapper does not use them.",
    "Java Integer primary-key fields and Integer fields without nullable=false are mapped to int when the column is a key and to int? only for ParentDepartmentId, which is the one nullable Integer column without a key; all String fields with nullable=false are string, and nullable String fields (Notes) are string?.",
    "Java boolean maps to C# bool, BigDecimal to decimal, LocalDateTime to DateTime.",
    "Entity properties keep the names of the Java fields, and the entity classes have no constructors beyond the implicit parameterless one.",
    "The JPQL cast(p.UnitPrice as Integer) is translated to CAST(... AS INT) in T-SQL; both truncate the decimal toward zero, so the filter CAST(UnitPrice AS INT) > 100 selects the same rows as the source.",
    "The JPQL cast(p.ProductId as String) is translated to CAST(... AS NVARCHAR(20)); an int never exceeds 11 characters, so no text is truncated and the text equals the Hibernate result.",
    "The JPQL concat(...) is translated to T-SQL CONCAT, which yields the same text as the source for the non-null ProductName column; the literal '#' and ' ' are written as N'#' and N' ' to produce Unicode text.",
    "The select aliases ProductId and Label are kept, so the dynamic rows expose the columns ProductId and Label in the order the query selects them; row order is not compared as stated.",
    "The query takes no parameters, so the Dapper call passes no parameter object; the method returns List<dynamic> because the query is a projection.",
    "The SQL text is a constant raw string literal; the {{schema}} placeholder is written as the schema of the table reference, and the placeholder is not interpolated by C#.",
    "The caller supplies the open IDbConnection and the implicit usings System, System.Collections.Generic and System.Linq, so the query file uses List<T> and ToList() without repeating them.",
    "The query file's class is named FindCastInAConcatenationQuery, because the method name is fixed by the specification and the class name is free."
  ]
}
```