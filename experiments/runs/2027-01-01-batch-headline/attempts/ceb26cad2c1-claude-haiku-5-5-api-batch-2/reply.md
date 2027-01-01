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
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = @"
SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice]
FROM [{{schema}}].[ShopOrderLines]
ORDER BY [LineNumber] ASC
OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY";

    public static List<ShopOrderLine> FindResult(IDbConnection connection, int skip, int take)
    {
        return connection.Query<ShopOrderLine>(Sql, new { skip, take }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPQL 'limit :take offset :skip' is translated to T-SQL 'OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY'; skip is the offset and take the row count.",
    "The ORDER BY is on LineNumber ascending only, as in the source. Rows with equal LineNumber (across different CompanyId/OrderId) have no defined order in either the source or the translation, so the order of tied rows may differ; no tie-breaker was added so the translation stays identical to the source.",
    "skip is assumed to be zero or greater and take one or greater; SQL Server rejects FETCH NEXT 0 ROWS, and I did not add handling for take = 0.",
    "The {{schema}} placeholder is written literally in the SQL text as [{{schema}}].[ShopOrderLines]; no table annotation is used because the entity classes are plain classes.",
    "The Java composite key classes (ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) and the @IdClass annotations have no Dapper counterpart and are not translated; the key is simply the set of column properties.",
    "Entity property types follow the columns: INT as int, INT NULL as int?, NVARCHAR/VARCHAR as string, NVARCHAR NULL as string?, DECIMAL(18,4) as decimal, BIT as bool, DATETIME2(3) as DateTime (no time zone conversion; Kind unspecified).",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; nullable columns use nullable types.",
    "The query class is named FindResultQuery because a member cannot have the same name as its enclosing class; the method keeps the name FindResult.",
    "The query selects the seven columns of ShopOrderLines explicitly; the JPQL 'select ol' maps exactly those columns, and no joins are needed because the Java entities declare no associations.",
    "Entity files are produced for all seven input entities, including those not used by the query, since every input file is to be translated.",
    "Dapper matches columns to properties by name, case-insensitively, with the default settings; the column names equal the property names, so no aliases are needed."
  ]
}
```