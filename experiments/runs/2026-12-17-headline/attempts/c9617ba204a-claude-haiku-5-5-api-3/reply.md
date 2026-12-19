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

FILE: FindSubqueryAsTheRightSideOfIn.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindSubqueryAsTheRightSideOfInQuery
{
    public static List<ShopOrderLine> FindSubqueryAsTheRightSideOfIn(IDbConnection connection)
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
  "model": "Claude, by Anthropic (exact version not verifiable from within this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are plain C# classes with no Dapper or table attributes; Dapper maps columns to properties by case-insensitive name, and the table names appear only in the SQL text, written as [{{schema}}].[Table].",
    "The Java @IdClass nested classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated; the composite keys are represented only by the ordinary key properties of each entity, since Dapper needs no key declaration.",
    "The Java field types were mapped as follows: Integer to int for NOT NULL columns, Integer to int? for NULL columns, int to int, String to string (string? for nullable columns), BigDecimal to decimal, boolean to bool, and LocalDateTime to DateTime for DATETIME2(3).",
    "Non-nullable string properties are initialised to string.Empty to satisfy nullable reference types; nullable columns use string? and int?.",
    "The query class is named FindSubqueryAsTheRightSideOfInQuery because a C# member cannot have the same name as its enclosing class, so the public static method keeps the required name FindSubqueryAsTheRightSideOfIn.",
    "The .jpql input file is translated into the C# query file FindSubqueryAsTheRightSideOfIn.cs, since the translation must be a C# file. The JPQL is translated to T-SQL as a SELECT over ShopOrderLines with an IN subquery over ShopProducts, with the literal 100 kept as in the source.",
    "The method takes only the IDbConnection parameter, as the caller specifies, and calls connection.Query<ShopOrderLine>(sql) without a parameter object, then materialises the result with ToList().",
    "The SELECT lists the seven columns in the order given by the caller, and the rows are the ShopOrderLine entities mapped by property name.",
    "The Java entity classes carry no extra behaviour, and the entity files need no using directives because the implicit usings System and System.Collections.Generic cover DateTime and List.",
    "The {{schema}} placeholder is written unchanged in the SQL text, as the rules require, and no table annotation is written because the entities are plain classes."
  ]
}
```