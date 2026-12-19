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

FILE: FindCollectionParameter.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCollectionParameterQuery
{
    public static List<ShopOrderLine> FindCollectionParameter(IDbConnection connection, List<int> ids)
    {
        const string sql = """
            SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice]
            FROM [{{schema}}].[ShopOrderLines]
            WHERE [ProductId] IN @ids
            """;

        return connection.Query<ShopOrderLine>(sql, new { ids }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic large language model; exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPQL query 'select ol from ShopOrderLine ol where ol.ProductId in :ids' is translated to a T-SQL SELECT over [{{schema}}].[ShopOrderLines] with WHERE [ProductId] IN @ids; Dapper expands the list parameter into the IN list.",
    "Dapper maps columns to entity properties by name, so the SELECT lists the seven columns of ShopOrderLines under their own names and the entity ShopOrderLine has matching properties.",
    "An empty ids list is passed through to Dapper, which expands it to a predicate that matches no rows, consistent with JPQL IN over an empty collection returning no rows.",
    "The table annotations of the Java entities are not carried into C#; the schema and table name are written directly into the SQL text as [{{schema}}].[table], as required for every table.",
    "Java Integer and int are mapped to C# int, except ParentDepartmentId (nullable column) which is int?; Java String is mapped to string, with string? where the column is NULL-able (Notes) and string initialised to string.Empty where the column is NOT NULL.",
    "Java BigDecimal is mapped to C# decimal, LocalDateTime to DateTime and boolean to bool.",
    "The Java IdClass composite keys are not translated into C# key types, since the entity classes are plain classes read by Dapper and no key mapping is needed for the query.",
    "The query method is placed in the static class FindCollectionParameterQuery so that the class name does not clash with the method name FindCollectionParameter.",
    "The connection passed in is assumed to be open; the method does not open or close it.",
    "The result is materialised with ToList(); the row order is not compared, as stated in the task.",
    "Entity files carry no using directives because they use only types from the implicit System namespace."
  ]
}
```