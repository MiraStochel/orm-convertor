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

FILE: FindNestedInUnderADisjunctionAsTheRightSideOfIn.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindNestedInUnderADisjunctionAsTheRightSideOfInQuery
{
    private const string Sql = """
        SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId],
               ol.[Description], ol.[Quantity], ol.[UnitPrice]
        FROM [{{schema}}].[ShopOrderLines] AS ol
        WHERE ol.[Quantity] > 1
          AND ol.[ProductId] IN (
                SELECT l2.[ToProductId]
                FROM [{{schema}}].[ShopProductLinks] AS l2
                WHERE l2.[FromProductId] = 3
                   OR l2.[FromProductId] IN (
                        SELECT l1.[ToProductId]
                        FROM [{{schema}}].[ShopProductLinks] AS l1
                        WHERE l1.[FromProductId] = 3))
        """;

    public static List<ShopOrderLine> FindNestedInUnderADisjunctionAsTheRightSideOfIn(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Dapper maps result columns to properties by name, case-insensitively; the entity properties are named exactly as the columns, so no column attributes are needed.",
    "Each entity carries a [Table(\"<name>\", Schema = \"{{schema}}\")] attribute from System.ComponentModel.DataAnnotations.Schema, which is part of the .NET 10 shared framework and not a separate package. Dapper itself does not read it.",
    "Type mapping: Java Integer and int to int (int? for nullable ParentDepartmentId), String to string (string? for nullable Notes), BigDecimal to decimal, boolean to bool, LocalDateTime to DateTime. Non-nullable string properties are initialised to string.Empty to keep nullable reference types clean.",
    "The nested CustomerOrderId, OrderLineId and OrderLineAllocationId classes are JPA composite-key helpers (@IdClass). Dapper needs no such classes, so they are not translated; the primary keys are carried by the tables.",
    "The JPQL query is translated to T-SQL with the same semantics. Its subqueries become IN subqueries, the entity select becomes a column list of ShopOrderLines, and the literal 3 is kept as written. The query takes no parameters, so the method has only the connection argument.",
    "The JPQL 'select ol' returns whole ShopOrderLine entities, so the method returns List<ShopOrderLine>. The SQL projects exactly the seven ShopOrderLines columns in the order the caller reads them.",
    "No NULL-handling difference arises in the query, because ProductId, ToProductId, FromProductId and Quantity are all NOT NULL.",
    "The translated class name FindNestedInUnderADisjunctionAsTheRightSideOfInQuery is used because a C# member cannot have the same name as its enclosing class; the method keeps the source query name.",
    "The table alias names (ol, l1, l2) and the bracketed identifiers are chosen by me; they do not change the result set.",
    "Neither the connection nor the transaction is opened, closed or disposed by the method; the caller owns them."
  ]
}
```