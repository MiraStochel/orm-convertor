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
            SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId], ol.[Description], ol.[Quantity], ol.[UnitPrice]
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
  "model": "Claude, by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity properties are named exactly after the columns (CustomerId, Name, Notes, and so on), as the spec requires, so Dapper's default case-insensitive column-to-property mapping applies and no attributes or mapping configuration are needed.",
    "Java Integer primary-key and nullable=false columns are translated to int; Java int to int; Java boolean to bool; Java BigDecimal to decimal; Java LocalDateTime to DateTime.",
    "Columns without nullable=false are translated as nullable: Notes (ShopCustomer and ShopOrderLineAllocation) as string?, and ParentDepartmentId as int?.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; Dapper overwrites them with the stored values.",
    "Entity classes carry no Dapper, System.Data or other using directives, because they use only System types that the implicit usings provide.",
    "The composite keys declared with @IdClass are not reproduced in C#; Dapper does not need them for read-only queries.",
    "Every table reference is written as [{{schema}}].[TableName] with square brackets, which is valid after the placeholder is replaced by a plain schema name.",
    "The query class is named FindCorrelatedExistsOverThreeColumnsQuery because a C# member cannot carry the same name as its enclosing type; the public static method is named FindCorrelatedExistsOverThreeColumns, as the query name requires.",
    "The JPQL exists subquery is translated to T-SQL EXISTS with SELECT 1; the projected a.AllocationId has no effect on the result of EXISTS, so the row set is the same.",
    "The JPQL select of the root entity is translated to a SELECT of the seven ShopOrderLines columns, which are exactly the fields the caller reads.",
    "No ORDER BY is added, because the caller does not compare the order of the rows.",
    "The query takes no parameters, so Dapper is called without an anonymous parameter object.",
    "The method uses Dapper's buffered Query<T> and returns it as a List<ShopOrderLine> through ToList(), which needs System.Linq, supplied as an implicit using by the caller.",
    "Assumed that the SQL Server decimal column for UnitPrice maps to C# decimal without precision loss, and that the Quantity and LineNumber columns are int in the database."
  ]
}
```