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

public static class FindCollectionParameterQueries
{
    private const string Sql = """
        SELECT CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice
        FROM [{{schema}}].[ShopOrderLines]
        WHERE ProductId IN @ids
        """;

    public static List<ShopOrderLine> FindCollectionParameter(IDbConnection connection, List<int> ids)
    {
        return connection.Query<ShopOrderLine>(Sql, new { ids }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact model version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each Java entity class becomes one C# entity class with the same name and one property per mapped column, named as the column and kept in the same PascalCase spelling; the entity classes carry no attributes, and the schema appears only in SQL text.",
    "Java Integer primary keys and NOT NULL int columns become non-nullable int; Java boolean becomes bool; Java BigDecimal becomes decimal; Java LocalDateTime becomes DateTime; Java String columns marked nullable=false become non-nullable string initialised to string.Empty, and the nullable String columns (Notes, and the nullable ParentDepartmentId) become string? and int? respectively.",
    "The nested IdClass helper classes (ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) are not translated into files: Dapper needs no composite-key class, and the query reads rows by column name.",
    "The JPQL 'select ol from ShopOrderLine ol where ol.ProductId in :ids' is translated to a T-SQL SELECT of the seven ShopOrderLines columns from [{{schema}}].[ShopOrderLines], filtered by ProductId IN @ids; Dapper expands the List<int> parameter into an IN list.",
    "The schema placeholder {{schema}} is written in the SQL text inside square brackets; it is assumed the replacement yields a valid bracketed identifier.",
    "An empty ids list yields no rows, as Dapper's expansion of an empty list produces a condition that matches nothing.",
    "The column types of the database are assumed to match the mapped Java types (for example UnitPrice as a decimal type and the identifier columns as int), so Dapper's default type conversions read them without loss.",
    "Dapper maps result columns to properties case-insensitively by name, and the SQL Server default collation is assumed to be case-insensitive.",
    "The query method returns the buffered list produced by Dapper's Query<T> followed by ToList(), and the class holding it is named FindCollectionParameterQueries."
  ]
}
```