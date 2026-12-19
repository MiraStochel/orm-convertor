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

FILE: FindOrderingByAnAggregate.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderingByAnAggregateQuery
{
    public static List<dynamic> FindOrderingByAnAggregate(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.[ProductId] AS [ProductId], COUNT(*) AS [Lines]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            GROUP BY ol.[ProductId]
            ORDER BY COUNT(*) DESC, ol.[ProductId] ASC
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each Java entity maps to a C# class with the same name, and each column maps to a property with the same name as the column; the Java field names were the same as the column names.",
    "Non-nullable columns map to non-nullable C# types (int, decimal, bool, DateTime, string with = string.Empty); nullable columns map to nullable types (string?, int? for ParentDepartmentId).",
    "INT maps to int, DECIMAL(18,4) to decimal, BIT to bool, DATETIME2(3) and the Java LocalDateTime to DateTime, NVARCHAR and VARCHAR to string.",
    "Each entity class carries a [Table(name, Schema = \"{{schema}}\")] attribute from System.ComponentModel.DataAnnotations.Schema, which is part of the .NET 10 shared framework and needs no package. Dapper itself does not use it.",
    "The Java nested composite key classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated as separate files: Dapper needs no key class and the translated entities carry no key attributes. Composite keys are enforced by the database, not by the C# code.",
    "The JPQL query is translated to T-SQL with the table [{{schema}}].[ShopOrderLines]; count(ol) becomes COUNT(*), which SQL Server returns as int where Hibernate returns Long. The values compare equal.",
    "The query class is named FindOrderingByAnAggregateQuery because a class cannot share the name of its own method. The method FindOrderingByAnAggregate returns List<dynamic>, read with the column names ProductId and Lines; the order is ORDER BY COUNT(*) DESC, ProductId ASC as in the JPQL.",
    "The method uses connection.Query<dynamic>(sql).ToList() with no parameters, because the query takes none.",
    "The file-scoped namespace is Shop, as in the input Java package."
  ]
}
```