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

    public class CustomerOrderId
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public override bool Equals(object? obj) =>
            obj is CustomerOrderId other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId;

        public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId);
    }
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

    public class OrderLineId
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int LineNumber { get; set; }

        public override bool Equals(object? obj) =>
            obj is OrderLineId other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber;

        public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber);
    }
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

    public class OrderLineAllocationId
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int LineNumber { get; set; }

        public int AllocationId { get; set; }

        public override bool Equals(object? obj) =>
            obj is OrderLineAllocationId other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber
            && AllocationId == other.AllocationId;

        public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
    }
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
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<ShopOrderLine> FindResult(IDbConnection connection, List<int> ids)
    {
        const string sql = """
            SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice]
            FROM [{{schema}}].[ShopOrderLines]
            WHERE [ProductId] IN @ids
            """;

        return connection.Query<ShopOrderLine>(sql, new { ids }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact version not reliably known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The Java types were mapped as follows: Integer to int, boolean to bool, String to string (nullable where the column is nullable, i.e. string? for Notes), BigDecimal to decimal, LocalDateTime to DateTime, and Integer for ParentDepartmentId to int?.",
    "Column types in SQL Server are assumed to match these mappings (int, bit, decimal, datetime2, nvarchar); no column type was given in the input.",
    "Non-nullable string properties are initialised to string.Empty so that the nullable reference type checks pass; Dapper overwrites them with the database values.",
    "The key classes CustomerOrderId, OrderLineId and OrderLineAllocationId are kept as public nested classes inside their entity classes, with Equals and GetHashCode overrides. Dapper does not use them, so they do not affect the mapping.",
    "Dapper maps the entity properties by column name (case-insensitive, no underscore matching); the entity classes carry no attributes.",
    "The entity classes have no key attributes and no composite key configuration, because Dapper needs none for reads.",
    "The query is translated to a T-SQL SELECT over [{{schema}}].[ShopOrderLines] with the seven columns listed in the requested order; the JPQL 'select ol' is taken as all columns of ShopOrderLine.",
    "The ids parameter is a List<int>, and Dapper expands it into the IN list. An empty list produces no rows, which matches the source query's behaviour of returning nothing for an empty IN list.",
    "The query class is named FindResultQuery, because the method is named FindResult and the file is named FindResult.cs; the method name and parameter name are unchanged.",
    "The schema placeholder is written as [{{schema}}] in the SQL text, with square brackets around the placeholder, so that it is delimited as a T-SQL identifier.",
    "Only the ShopOrderLine entity and the FindResult query are used by the query; the other entity classes are translated for completeness and are not exercised by the caller's queries.",
    "The ShopOrderLine entity property UnitPrice is a decimal and is assumed to match the precision of the underlying column; no precision or scale was given in the input."
  ]
}
```