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
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId],
                   ol.[Description], ol.[Quantity], ol.[UnitPrice]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            WHERE ol.[ProductId] IN (
                SELECT p.[ProductId]
                FROM [{{schema}}].[ShopProducts] AS p
                WHERE p.[UnitPrice] > 100)
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact version not stated by my interface; I do not know it with certainty)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPQL query has no parameters, so the C# method takes only the IDbConnection and passes no parameter object to Dapper.",
    "The query class is named FindResultQuery, because a method named FindResult cannot share the name of its enclosing class (CS0542). The method itself is named FindResult as the source query is, and the file is named FindResult.cs.",
    "The JPQL 'select ol from ShopOrderLine ol' is translated to SELECT of the seven columns of ShopOrderLines in the order given by the caller; the JPQL 'ol.ProductId in (subquery)' is translated to a T-SQL IN over a subquery on ShopProducts, and 'p.UnitPrice > 100' keeps the integer literal 100.",
    "Every table name is written as [{{schema}}].[Table], in the Table attribute of each entity and in the SQL text, as the task requires.",
    "The System.ComponentModel.DataAnnotations.Schema.TableAttribute is used as the table annotation of each entity, since it is part of the .NET shared framework and needs no package. Dapper does not read it; mapping is done by matching column names to property names.",
    "Java Integer and primitive int map to C# int, Java boolean to bool, LocalDateTime to DateTime, and BigDecimal to decimal; decimal keeps the DECIMAL(18,4) scale of the columns.",
    "Nullable columns (Notes in ShopCustomers and ShopOrderLineAllocations, ParentDepartmentId in ShopDepartments) map to nullable C# types (string?, int?). Non-null string columns map to string initialized to string.Empty, so that nullable reference type warnings do not arise.",
    "The Java @IdClass composite-key classes have no counterpart in the C# translation: Dapper needs no key declaration, and the composite keys are not expressed in the entity classes. The Java nested CustomerOrderId, OrderLineId and OrderLineAllocationId classes are therefore not translated.",
    "The Java field ShopCustomer.CustomerId is IDENTITY, which is a database-side detail that the entity needs no code for.",
    "Dapper's default buffered Query is used, and the result is converted to a List with the System.Linq ToList extension, which the caller's implicit usings provide (no explicit System.Linq using is written to avoid a duplicate using of an implicit one).",
    "The raw string literal (C# 11 and later, valid in C# 14) holds the SQL text, and the {{schema}} placeholder inside it is replaced before compilation.",
    "The rows are not ordered, because the source query has no ORDER BY and the caller does not compare the order of rows."
  ]
}
```