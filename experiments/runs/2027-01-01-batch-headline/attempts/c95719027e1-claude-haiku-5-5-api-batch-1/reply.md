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
    [Key]
    public int CompanyId { get; set; }

    [Key]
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
    public int CompanyId { get; set; }

    [Key]
    public int OrderId { get; set; }

    [Key]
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
    public int CompanyId { get; set; }

    [Key]
    public int OrderId { get; set; }

    [Key]
    public int LineNumber { get; set; }

    [Key]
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
FROM [{{schema}}].[ShopOrderLines] AS ol
WHERE ol.ProductId IN (
    SELECT ol2.ProductId
    FROM [{{schema}}].[ShopOrderLines] AS ol2
    INNER JOIN [{{schema}}].[ShopOrders] AS o
        ON o.CompanyId = ol2.CompanyId AND o.OrderId = ol2.OrderId
    WHERE o.CustomerId > 1
);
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
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only one query exists (FindResult.jpql); it is translated as one CSharpQuery file with a static class named FindResultQuery, because a class named FindResult could not hold a method named FindResult.",
    "FindResult takes only the connection, since the JPQL has no parameters; it returns List<ShopOrderLine> as the query returns whole ShopOrderLine entities.",
    "The JPQL is translated to T-SQL as a SELECT of the seven ShopOrderLines columns where ProductId IN a subquery joining ShopOrderLines to ShopOrders on CompanyId and OrderId with CustomerId > 1; the inner join can yield duplicate ProductId values, which IN ignores, so the row set matches the JPQL.",
    "ProductId is NOT NULL in the table, so no NULL handling is needed in the IN predicate.",
    "Java Integer and int fields map to C# int, and the NOT NULL columns map to non-nullable types; the nullable columns (Notes, ParentDepartmentId) map to string? and int?.",
    "Java BigDecimal maps to C# decimal (DECIMAL(18,4)), LocalDateTime to DateTime (DATETIME2(3)), and boolean to bool (BIT).",
    "Every entity carries a [Table] attribute with Schema = \"{{schema}}\", as the Java @Table annotations do; Dapper does not use these attributes.",
    "Key attributes mark the primary key columns, including the composite keys that the Java code expresses through @IdClass; the @IdClass helper classes are not translated because C# needs no separate id class for Dapper.",
    "Non-nullable string properties are initialized to string.Empty to satisfy nullable reference types.",
    "Dapper matches columns to properties by name, case-insensitively, with default settings; the SQL aliases the columns to their property names, so no type map or column attribute is needed.",
    "The query is run on the given open connection with no parameters and no transaction, and the command timeout is left at its default, as the environment specifies."
  ]
}
```