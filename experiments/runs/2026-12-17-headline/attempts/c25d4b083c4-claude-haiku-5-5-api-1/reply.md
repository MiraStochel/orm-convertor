FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

/// <summary>Table [{{schema}}].[ShopCustomers].</summary>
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

/// <summary>Table [{{schema}}].[ShopOrders], composite key (CompanyId, OrderId).</summary>
public class ShopOrder
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }

    /// <summary>Key type of ShopOrder: (CompanyId, OrderId).</summary>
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

/// <summary>Table [{{schema}}].[ShopOrderLines], composite key (CompanyId, OrderId, LineNumber).</summary>
public class ShopOrderLine
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int ProductId { get; set; }

    public string Description { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    /// <summary>Key type of ShopOrderLine: (CompanyId, OrderId, LineNumber).</summary>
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

/// <summary>Table [{{schema}}].[ShopOrderLineAllocations], composite key (CompanyId, OrderId, LineNumber, AllocationId).</summary>
public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int AllocationId { get; set; }

    public int AllocatedQuantity { get; set; }

    public string? Notes { get; set; }

    /// <summary>Key type of ShopOrderLineAllocation: (CompanyId, OrderId, LineNumber, AllocationId).</summary>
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

/// <summary>Table [{{schema}}].[ShopProducts].</summary>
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

/// <summary>Table [{{schema}}].[ShopDepartments].</summary>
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

/// <summary>Table [{{schema}}].[ShopProductLinks].</summary>
public class ShopProductLink
{
    public int LinkId { get; set; }

    public int FromProductId { get; set; }

    public int ToProductId { get; set; }
}
```

FILE: FindInOverASetOperation.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindInOverASetOperationQuery
{
    public static List<dynamic> FindInOverASetOperation(IDbConnection connection)
    {
        const string sql = """
            SELECT p.[ProductName], p.[UnitPrice]
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.[ProductId] IN (
                SELECT ol.[ProductId]
                FROM [{{schema}}].[ShopOrderLines] AS ol
                WHERE ol.[Quantity] > 5
                UNION
                SELECT l.[ToProductId]
                FROM [{{schema}}].[ShopProductLinks] AS l
                WHERE l.[FromProductId] = 4)
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, an AI model by Anthropic (exact model version not disclosed to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are plain C# classes in namespace Shop with no mapping attributes, since Dapper needs none; {{schema}} is written in the SQL text and in a summary comment of each entity that names its table.",
    "Non-nullable database columns map to non-nullable C# types (int, string, decimal, bool, DateTime); nullable columns map to nullable types (string?, int?). Java Integer key fields map to int because the key columns are NOT NULL.",
    "Java LocalDateTime maps to DateTime for DATETIME2(3); Java BigDecimal maps to decimal for DECIMAL(18,4); Java boolean maps to bool for BIT.",
    "Each Java IdClass helper (CustomerOrderId, OrderLineId, OrderLineAllocationId) is translated as a public nested class with its key properties and Equals/GetHashCode overrides. The Java Serializable marker has no counterpart and is dropped.",
    "String properties that are NOT NULL are initialised to string.Empty so that nullable reference type analysis reports no warnings.",
    "The JPQL query has no parameters, so its method takes only the connection, as the caller specifies.",
    "The JPQL subquery 'select ... union select ...' is read as a set union of the two selected ProductId sets (duplicates removed). It is translated to a T-SQL UNION inside the IN subquery.",
    "The outer query selects from ShopProducts, whose ProductId is its primary key, so each product appears at most once and no DISTINCT is needed for the outer result.",
    "The query class is named FindInOverASetOperationQuery because C# forbids a member having the same name as its enclosing class; the method keeps the name FindInOverASetOperation.",
    "The method returns List<dynamic> built from Query<dynamic>, with the columns aliased by their table names ProductName and UnitPrice, as the projection requires.",
    "The query file declares only the usings Dapper and System.Data; List<T> and ToList() come from the implicit usings System.Collections.Generic and System.Linq.",
    "The JPQL is assumed to be accepted by Hibernate 7.4.5.Final, and its semantics are assumed to equal the T-SQL above.",
    "The caller supplies an open connection; the methods do not open or close it."
  ]
}
```