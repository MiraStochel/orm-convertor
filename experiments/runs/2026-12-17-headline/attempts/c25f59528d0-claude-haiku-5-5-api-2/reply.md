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

FILE: FindCorrelatedExistsOverThreeColumns.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCorrelatedExistsOverThreeColumnsQuery
{
    public static List<ShopOrderLine> FindCorrelatedExistsOverThreeColumns(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId],
                   ol.[Description], ol.[Quantity], ol.[UnitPrice]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            WHERE EXISTS (
                SELECT 1
                FROM [{{schema}}].[ShopOrderLineAllocations] AS a
                WHERE a.[CompanyId] = ol.[CompanyId]
                  AND a.[OrderId] = ol.[OrderId]
                  AND a.[LineNumber] = ol.[LineNumber])
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model; exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are plain POCOs with no attributes; Dapper maps columns to properties by name (case-insensitive by default), so no table or column attributes are needed and the schema appears only in the SQL text.",
    "Column-to-C# type mapping: INT to int, NVARCHAR/VARCHAR to string, NULLable columns to nullable types (string? for Notes, int? for ParentDepartmentId), DECIMAL(18,4) to decimal, BIT to bool, DATETIME2(3) to DateTime; Java's boolean and LocalDateTime are mapped to bool and DateTime.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings under NRT.",
    "The JPQL composite-key @IdClass declarations have no effect on a plain Dapper read, so they are not reproduced.",
    "The JPQL 'select ol' returns whole ShopOrderLine entities; the translation selects the seven ShopOrderLines columns in the order the caller reads them.",
    "The correlated 'exists' subquery is translated to a T-SQL WHERE EXISTS with the same three equality correlations (CompanyId, OrderId, LineNumber) against ShopOrderLineAllocations; EXISTS yields no duplicate rows, so no DISTINCT is needed.",
    "The query method takes only the IDbConnection parameter, since the source query has no parameters; no Dapper parameter object is passed.",
    "The query class is named FindCorrelatedExistsOverThreeColumnsQuery so that its name differs from the method name, which C# forbids for a member sharing the name of its enclosing type.",
    "The SQL is kept as a local constant inside the method so the class holds exactly one public static method.",
    "The connection is assumed to be open when passed in; the method does not open or close it.",
    "The {{schema}} placeholder is written literally in every SQL text and is replaced before compilation, as instructed."
  ]
}
```