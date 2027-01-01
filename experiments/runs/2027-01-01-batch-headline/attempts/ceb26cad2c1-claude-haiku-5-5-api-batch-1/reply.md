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

public static class FindResultQuery
{
    private const string Sql = """
        SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice]
        FROM [{{schema}}].[ShopOrderLines]
        ORDER BY [LineNumber] ASC
        OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY
        """;

    public static List<ShopOrderLine> FindResult(IDbConnection connection, int skip, int take)
    {
        return connection.Query<ShopOrderLine>(Sql, new { skip, take }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPQL 'select ol from ShopOrderLine ol order by ol.LineNumber asc limit :take offset :skip' is translated to T-SQL 'ORDER BY [LineNumber] ASC OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY' over [{{schema}}].[ShopOrderLines]; skip rows first, then return at most take rows.",
    "The ORDER BY uses only LineNumber, as the source does; no tie-breaker columns were added. Rows sharing a LineNumber across different CompanyId/OrderId have no defined order, so the order of such ties at the page boundary may differ from the source.",
    "The query selects the seven columns of the entity explicitly, in the order given by the caller, and maps them to ShopOrderLine by name (Dapper matches column names to properties case-insensitively, as the default settings do).",
    "Entity classes are plain classes with auto-properties, without table or column attributes, as the task requires; the schema {{schema}} is written in the SQL text, where the tables are referenced.",
    "Property names equal the Java field names, which equal the column names. Java types are mapped as: Integer and int to int, int? for nullable Integer (ParentDepartmentId), String to string, string? for nullable String (Notes), boolean to bool, BigDecimal to decimal, LocalDateTime to DateTime.",
    "Non-nullable string properties are initialized to string.Empty to avoid nullable-reference warnings; nullable columns (Notes, ParentDepartmentId) are typed nullable.",
    "The composite-key helper classes nested in the Java entities (ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) and the @IdClass and @Id annotations have no Dapper counterpart; they are not translated into separate files because Dapper needs no key types.",
    "The query class is named FindResultQuery, and the method FindResult keeps the source query's name; the parameters skip and take are passed as an anonymous object, so Dapper binds them to @skip and @take.",
    "The query returns List<ShopOrderLine>, since the JPQL selects the whole entity; no projection is used.",
    "Entity files declare no usings because they use none; the query file declares System.Data and Dapper and relies on the implicit System.Collections.Generic and System.Linq usings for List<T> and ToList()."
  ]
}
```