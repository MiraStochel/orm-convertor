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
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT p.ProductId AS ProductId,
                   ROUND(p.UnitPrice, 0) AS RoundedPrice,
                   SQRT(p.UnitPrice) AS PriceRoot
            FROM {{schema}}.ShopProducts AS p
            WHERE ROUND(p.UnitPrice, 0) > 50
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by my interface and not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Dapper performs no table or column mapping, so the table and column names live in the SQL text; the [Table] attribute from System.ComponentModel.DataAnnotations.Schema on each entity is documentary only, and it carries {{schema}} as the schema.",
    "Entity properties are named after the Java fields, which are named after the columns; Dapper's default case-insensitive name matching maps them.",
    "Java Integer primary keys and columns marked nullable = false map to non-nullable C# types; the nullable columns ParentDepartmentId (int?) and Notes (string?) map to nullable types; non-nullable strings are initialised to string.Empty.",
    "Java BigDecimal maps to decimal, LocalDateTime to DateTime, boolean to bool, int to int.",
    "The JPA @IdClass composite keys (CustomerOrderId, OrderLineId, OrderLineAllocationId) are dropped: Dapper has no key concept, and the entities are not used for keyed lookups, so no query depends on them.",
    "The JPQL round(p.UnitPrice, 0) is translated to T-SQL ROUND(p.UnitPrice, 0), which returns a decimal with the rounding of the source SQL (half away from zero), and the comparison > 50 is applied to that rounded value.",
    "The JPQL sqrt(p.UnitPrice) is translated to T-SQL SQRT(p.UnitPrice); SQL Server converts the decimal argument to float, so PriceRoot arrives as a double in the dynamic row.",
    "The FindResult query has no parameters, so it runs with Query<dynamic>(sql) and no anonymous parameter object; the method returns List<dynamic> with the aliases ProductId, RoundedPrice and PriceRoot.",
    "The query class is named FindResultQuery because a member named FindResult inside a class named FindResult would not compile; the method keeps the query name FindResult.",
    "The SQL uses the placeholder {{schema}} unbracketed as the schema prefix of ShopProducts, which is assumed to be a plain identifier once replaced.",
    "The FindResult query selects from ShopProducts only; it does not depend on the entity classes, so it does not use ShopProduct.",
    "The Java package Shop maps to the C# namespace Shop in every file.",
    "The query file uses only the using directives Dapper and System.Data; System, System.Collections.Generic and System.Linq come from the implicit usings the caller supplies."
  ]
}
```