FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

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
namespace Shop;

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
namespace Shop;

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
namespace Shop;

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
namespace Shop;

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProductLink
{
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

public static class FindResultMapper
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.Description AS Text, o.CustomerId AS CustomerId
            FROM [{{schema}}].[ShopOrderLines] AS ol
            INNER JOIN [{{schema}}].[ShopOrders] AS o ON o.CompanyId = ol.CompanyId AND o.OrderId = ol.OrderId
            WHERE o.CustomerId > 0
            """;

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The seven Java entity classes map to seven C# entity classes with the same names and property names, in namespace Shop.",
    "Java Integer fields that map to NOT NULL INT columns become int; the nullable column ShopDepartments.ParentDepartmentId becomes int?; ShopOrderLineAllocations.Notes and ShopCustomers.Notes become string?.",
    "Java boolean maps to bool, BigDecimal to decimal, LocalDateTime to DateTime (DATETIME2(3) carries no time zone; the process runs in UTC).",
    "Non-nullable string properties are initialised to string.Empty to satisfy nullable reference types; this does not change mapping.",
    "ShopMapper.xml contains only resultMap definitions and no queries, so it produces no query file; its resultMaps are covered by the entity classes.",
    "The findResult query of FindResultMapper.xml returns a projection (Text, CustomerId), so the method returns List<dynamic> as the caller requires, not a ShopOrderLine list. MyBatis with resultType ShopOrderLine would not map these columns onto ShopOrderLine properties, so the rows compared are the projection rows with Text and CustomerId.",
    "The query has no parameters, so the method takes only IDbConnection connection.",
    "The query file is named FindResult.cs and its static class is named FindResultMapper, matching the source mapper namespace Shop.FindResultMapper; the method is FindResult.",
    "The schema placeholder {{schema}} is written inside square brackets in the SQL text, as in the DDL; the source's unbracketed ShopOrderLines and ShopOrders names are bracketed.",
    "The alias Text is used unbracketed as in the source; it is not a reserved word in SQL Server.",
    "Dapper maps column aliases to dynamic member names case-insensitively by default, so Text and CustomerId are available as members of each row.",
    "No repository class, configuration or connection string is produced, as required."
  ]
}
```