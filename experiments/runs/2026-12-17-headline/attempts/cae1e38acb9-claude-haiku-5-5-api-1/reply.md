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

FILE: FindRoundingAndSquareRoot.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindRoundingAndSquareRootQuery
{
    private const string Sql = """
        SELECT p.[ProductId] AS [ProductId],
               ROUND(p.[UnitPrice], 0) AS [RoundedPrice],
               SQRT(p.[UnitPrice]) AS [PriceRoot]
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE ROUND(p.[UnitPrice], 0) > 50
        """;

    public static List<dynamic> FindRoundingAndSquareRoot(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are plain public classes with get/set properties named after the Java fields and columns; the Java field names are kept as property names.",
    "Each entity carries a System.ComponentModel.DataAnnotations.Schema.TableAttribute with the table name and Schema {{schema}}, mirroring the input's @Table; Dapper does not read it.",
    "Composite keys (@Id/@IdClass) are not declared in the entities, since Dapper does not use key metadata and the query file only reads rows.",
    "Type mapping: Integer and int to int (int? for the nullable ParentDepartmentId); String to string, non-nullable ones initialised to string.Empty, nullable ones as string?; BigDecimal to decimal; LocalDateTime to DateTime; boolean to bool.",
    "The only query, FindRoundingAndSquareRoot, has no parameters, so its method takes only IDbConnection connection and runs Dapper's Query<dynamic> without a parameter object.",
    "The JPQL round(p.UnitPrice, 0) is translated to T-SQL ROUND(p.[UnitPrice], 0), and sqrt(p.UnitPrice) to SQRT(p.[UnitPrice]); SQL Server converts the decimal argument of SQRT to float, so PriceRoot arrives as a float and RoundedPrice as a decimal.",
    "The WHERE clause keeps the same predicate ROUND(p.[UnitPrice], 0) > 50, so the same rows are selected.",
    "The query class is named FindRoundingAndSquareRootQuery to avoid a member named like its enclosing class; the public method is FindRoundingAndSquareRoot as required.",
    "Column aliases ProductId, RoundedPrice and PriceRoot are set explicitly so the dynamic rows carry the names the caller reads.",
    "Rows with a negative UnitPrice make SQRT fail in SQL Server, as the source query would with the same data; no guard is added.",
    "The schema placeholder {{schema}} is written verbatim in the table attributes and in the SQL text, as the rules require."
  ]
}
```