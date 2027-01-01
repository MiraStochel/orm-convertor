FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

/// <summary>Maps the table [{{schema}}].[ShopCustomers].</summary>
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

/// <summary>Maps the table [{{schema}}].[ShopOrders].</summary>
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

/// <summary>Maps the table [{{schema}}].[ShopOrderLines].</summary>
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

/// <summary>Maps the table [{{schema}}].[ShopOrderLineAllocations].</summary>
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

/// <summary>Maps the table [{{schema}}].[ShopProducts].</summary>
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

/// <summary>Maps the table [{{schema}}].[ShopDepartments].</summary>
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

/// <summary>Maps the table [{{schema}}].[ShopProductLinks].</summary>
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
    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        const string sql =
            "SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice] " +
            "FROM [{{schema}}].[ShopOrderLines] " +
            "WHERE [ProductId] IN (1, 2, 3)";

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), model version not stated",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Dapper maps columns to properties by name, case-insensitively, with the default settings; every column name equals its property name, so no aliases are needed.",
    "Java Integer maps to int for NOT NULL columns and to int? for the nullable ParentDepartmentId; Java String maps to string for NOT NULL columns and to string? for nullable Notes columns; BigDecimal maps to decimal; LocalDateTime maps to DateTime; boolean maps to bool.",
    "Non-nullable string properties are initialized to string.Empty so that nullable reference types produce no warnings; the values read from the database always overwrite them.",
    "The JPA IdClass classes (ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) have no counterpart: Dapper has no identity model, and the composite keys are enforced by the database only.",
    "The entity classes carry no table attribute; each has a documentation comment that names its table with the {{schema}} placeholder.",
    "The JPQL 'select ol from ShopOrderLine ol where ol.ProductId in (1, 2, 3)' is translated to a literal SQL IN list over [{{schema}}].[ShopOrderLines], returning all seven columns in the order given by the caller; no parameters are needed.",
    "The query class is named FindResultQuery because a C# class cannot have a member with the same name as itself; the method keeps the name FindResult.",
    "The command timeout of 120 seconds is a caller setting and is not passed in the translation; Dapper uses the connection's default command timeout.",
    "No transaction is begun; Dapper runs the command on the connection as given, and the result is materialized into a List before the method returns.",
    "The PlacedAt DATETIME2(3) column is read as an unspecified-kind DateTime, which is the default of the SQL Server client."
  ]
}
```