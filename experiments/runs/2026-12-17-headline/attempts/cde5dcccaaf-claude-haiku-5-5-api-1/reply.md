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
using System.Data;
using Dapper;

namespace Shop;

public static class FindCollectionParameterQuery
{
    private const string Sql = @"SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice]
FROM [{{schema}}].[ShopOrderLines]
WHERE [ProductId] IN @ids";

    public static List<ShopOrderLine> FindCollectionParameter(IDbConnection connection, List<int> ids)
    {
        return connection.Query<ShopOrderLine>(Sql, new { ids }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact model version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPA composite-key classes (ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) are not translated into C# types, because Dapper needs no key class; each entity carries the same columns as plain properties.",
    "The JPA @IdClass and @Id annotations have no Dapper equivalent and are dropped; the composite keys are defined only by the table primary keys in the database.",
    "Each entity class maps to the table named in its @Table annotation; since Dapper maps by SQL text, the table appears only in the SQL of the query file, as [{{schema}}].[ShopOrderLines].",
    "The JPQL 'select ol from ShopOrderLine ol where ol.ProductId in :ids' is translated to a SELECT of the seven columns of ShopOrderLines, with WHERE [ProductId] IN @ids; Dapper expands the list parameter. An empty list yields no rows.",
    "The query class is named FindCollectionParameterQuery because C# forbids a member having the same name as its enclosing type; the public method keeps the query name FindCollectionParameter, and the file is FindCollectionParameter.cs.",
    "The parameter 'ids' is typed List<int>, since the caller passes a list of integers, and it is passed to Dapper as new { ids }.",
    "Java int and Integer columns declared NOT NULL map to C# int; Java boolean maps to bool; BigDecimal (DECIMAL(18,4)) maps to decimal; LocalDateTime (DATETIME2(3)) maps to DateTime; String maps to string, initialised to string.Empty when the column is NOT NULL, and to string? when the column is NULL-able.",
    "ShopDepartment.ParentDepartmentId is a nullable int (int?), since the column is NULL-able and the Java field is Integer.",
    "Dapper maps result columns to properties by name, case-insensitively; the property names equal the column names, so no column aliasing is needed.",
    "The query file uses a verbatim string literal, so the {{schema}} placeholder appears as plain text in the SQL and is replaced before compilation.",
    "The Java package Shop is used as the C# namespace Shop in every file, with file-scoped namespaces.",
    "The entity and query files need no using directives beyond the query file's 'using System.Data;' and 'using Dapper;', because DateTime, string, List and LINQ's ToList come from the implicit usings or the System namespace."
  ]
}
```