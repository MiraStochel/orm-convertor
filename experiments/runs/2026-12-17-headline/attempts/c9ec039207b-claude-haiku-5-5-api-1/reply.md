FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

// Table: [{{schema}}].[ShopCustomers]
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

// Table: [{{schema}}].[ShopOrders], composite key (CompanyId, OrderId)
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

// Table: [{{schema}}].[ShopOrderLines], composite key (CompanyId, OrderId, LineNumber)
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

// Table: [{{schema}}].[ShopOrderLineAllocations], composite key (CompanyId, OrderId, LineNumber, AllocationId)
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

// Table: [{{schema}}].[ShopProducts]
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

// Table: [{{schema}}].[ShopDepartments]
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

// Table: [{{schema}}].[ShopProductLinks]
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
    public static List<ShopOrderLine> FindCollectionParameter(IDbConnection connection, List<int> ids)
    {
        const string sql = "SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice] FROM [{{schema}}].[ShopOrderLines] WHERE [ProductId] IN @ids";

        return connection.Query<ShopOrderLine>(sql, new { ids }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact version not verifiable by me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Dapper maps rows to entities by column name, so the entity classes carry no table or column annotations; each table name appears only as a comment in the entity file and in the SQL text of the query.",
    "Each entity has one property per Java field, named after its column. Java Integer keys and non-nullable columns become int; Java Integer without nullable=false (ShopDepartment.ParentDepartmentId) becomes int?; Notes columns become string?; non-nullable strings become string initialised to string.Empty.",
    "Java LocalDateTime maps to DateTime, BigDecimal to decimal, boolean to bool, and primitive int to int.",
    "The Java IdClass nested classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) have no Dapper counterpart and are not translated; the composite keys are documented in comments only.",
    "The Java entity ShopCustomer uses an IDENTITY key; the translation does not generate or insert anything, since only the query is translated.",
    "The JPQL query selects all fields of ShopOrderLine, so the SQL selects the seven columns of ShopOrderLines in the order given by the reading fields, with the filter ProductId IN @ids; Dapper expands the list parameter for the IN clause.",
    "The C# class holding the query method is named FindCollectionParameterQuery, because a member cannot share the name of its enclosing type; the method itself is named FindCollectionParameter as in the source.",
    "The query parameter is List<int>, matching a list of integers; the caller passes a non-null list.",
    "Each table is written as [{{schema}}].[TableName] in the SQL text and in the entity comments, with the placeholder left unchanged for replacement before compilation.",
    "The entity files need no using directives, since they use only types from the implicit System namespace."
  ]
}
```