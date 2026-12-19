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
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindCastInAConcatenationQuery
{
    public static List<dynamic> FindCastInAConcatenation(IDbConnection connection)
    {
        const string sql = """
            SELECT p.[ProductId] AS [ProductId],
                   CONCAT(N'#', CAST(p.[ProductId] AS NVARCHAR(11)), N' ', p.[ProductName]) AS [Label]
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE CAST(p.[UnitPrice] AS INT) > 100
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java Integer columns that are NOT NULL in the database were mapped to int; nullable columns (ShopDepartments.ParentDepartmentId, ShopCustomers.Notes, ShopOrderLineAllocations.Notes) were mapped to int? and string?.",
    "BigDecimal mapped to decimal, LocalDateTime to DateTime, boolean to bool, String to string; non-null strings are initialised to string.Empty to satisfy nullable reference types.",
    "Entity classes carry System.ComponentModel.DataAnnotations attributes ([Table] with Schema = \"{{schema}}\", [Key], [Column(Order)], [DatabaseGenerated]) mirroring the JPA annotations; Dapper itself does not use them. Composite keys are expressed with [Key] and [Column(Order)].",
    "Property names equal the Java field names, which equal the column names, so no column-name mapping is needed.",
    "The Java class ShopOrderLine/ShopOrder/etc. IdClass helper classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) were not translated as separate types because Dapper does not need composite-key classes; they carry no query semantics.",
    "The JPQL cast(p.UnitPrice as Integer) is translated to CAST([UnitPrice] AS INT), which truncates the decimal toward zero exactly as SQL Server does for the Hibernate-generated cast.",
    "The JPQL cast(p.ProductId as String) is translated to CAST(... AS NVARCHAR(11)), wide enough for any 32-bit int including its sign; concat is translated to T-SQL CONCAT with N'' literals.",
    "The JPQL entity name ShopProduct resolves to table [{{schema}}].[ShopProducts]; the alias p is kept.",
    "The query method is named FindCastInAConcatenation; because a C# member cannot share the name of its enclosing type, the enclosing static class is named FindCastInAConcatenationQuery.",
    "The projection is returned as List<dynamic> via connection.Query<dynamic>(sql).ToList(), so the column names ProductId and Label are preserved as dynamic member names. The result order is unspecified because the source query has no ORDER BY and the caller does not compare order.",
    "The query has no parameters, so no parameter object is passed to Dapper.",
    "The SQL uses the raw string literal syntax (C# 11+), which is valid for C# 14; {{schema}} is written literally inside it and is not interpolated."
  ]
}
```