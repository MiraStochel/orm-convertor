FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

/// <summary>Maps the table {{schema}}.ShopCustomers.</summary>
public class ShopCustomer
{
    public int? CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;

namespace Shop;

/// <summary>Maps the table {{schema}}.ShopOrders. The composite key is CompanyId and OrderId.</summary>
public class ShopOrder
{
    public int? CompanyId { get; set; }

    public int? OrderId { get; set; }

    public int? CustomerId { get; set; }

    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }

    /// <summary>Key type of ShopOrder (the source's IdClass).</summary>
    public class CustomerOrderId
    {
        public int? CompanyId { get; set; }

        public int? OrderId { get; set; }

        public CustomerOrderId()
        {
        }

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

/// <summary>Maps the table {{schema}}.ShopOrderLines. The composite key is CompanyId, OrderId and LineNumber.</summary>
public class ShopOrderLine
{
    public int? CompanyId { get; set; }

    public int? OrderId { get; set; }

    public int? LineNumber { get; set; }

    public int? ProductId { get; set; }

    public string Description { get; set; } = null!;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    /// <summary>Key type of ShopOrderLine (the source's IdClass).</summary>
    public class OrderLineId
    {
        public int? CompanyId { get; set; }

        public int? OrderId { get; set; }

        public int? LineNumber { get; set; }

        public OrderLineId()
        {
        }

        public override bool Equals(object? obj) =>
            obj is OrderLineId other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber;

        public override int GetHashCode() => System.HashCode.Combine(CompanyId, OrderId, LineNumber);
    }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
namespace Shop;

/// <summary>Maps the table {{schema}}.ShopOrderLineAllocations. The composite key is CompanyId, OrderId, LineNumber and AllocationId.</summary>
public class ShopOrderLineAllocation
{
    public int? CompanyId { get; set; }

    public int? OrderId { get; set; }

    public int? LineNumber { get; set; }

    public int? AllocationId { get; set; }

    public int AllocatedQuantity { get; set; }

    public string? Notes { get; set; }

    /// <summary>Key type of ShopOrderLineAllocation (the source's IdClass).</summary>
    public class OrderLineAllocationId
    {
        public int? CompanyId { get; set; }

        public int? OrderId { get; set; }

        public int? LineNumber { get; set; }

        public int? AllocationId { get; set; }

        public OrderLineAllocationId()
        {
        }

        public override bool Equals(object? obj) =>
            obj is OrderLineAllocationId other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber
            && AllocationId == other.AllocationId;

        public override int GetHashCode() =>
            System.HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
    }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

/// <summary>Maps the table {{schema}}.ShopProducts.</summary>
public class ShopProduct
{
    public int? ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public string Sku { get; set; } = null!;

    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
namespace Shop;

/// <summary>Maps the table {{schema}}.ShopDepartments.</summary>
public class ShopDepartment
{
    public int? DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    public string Name { get; set; } = null!;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

/// <summary>Maps the table {{schema}}.ShopProductLinks.</summary>
public class ShopProductLink
{
    public int? LinkId { get; set; }

    public int? FromProductId { get; set; }

    public int? ToProductId { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    private const string FindResultSql = """
        SELECT p.ProductName, p.UnitPrice
        FROM {{schema}}.ShopProducts AS p
        WHERE p.ProductId IN (
            SELECT ol.ProductId
            FROM {{schema}}.ShopOrderLines AS ol
            WHERE ol.Quantity > 5
            UNION
            SELECT l.ToProductId
            FROM {{schema}}.ShopProductLinks AS l
            WHERE l.FromProductId = 4)
        """;

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        return connection.Query<dynamic>(FindResultSql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model; exact version not confirmed)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPQL 'select ... where p.ProductId in (subquery union subquery)' is translated as p.ProductId IN (SELECT ProductId FROM ShopOrderLines WHERE Quantity > 5 UNION SELECT ToProductId FROM ShopProductLinks WHERE FromProductId = 4). UNION only removes duplicates inside the IN list, which does not change the IN result.",
    "The query is not DISTINCT and ShopProducts.ProductId is the primary key of ShopProducts (as mapped by @Id), so each matching product yields exactly one row.",
    "The query has no parameters; the literals 5 and 4 are kept inline, so FindResult takes only the connection.",
    "Dapper returns the projection as dynamic rows (List<dynamic>) with the columns ProductName and UnitPrice; the query method is FindResult in the static class FindResultQuery, since a class may not share its name with its method.",
    "Java Integer fields are mapped to int? and Java String fields to string (not nullable) or string? (nullable = true or unspecified); Java primitives int and boolean map to int and bool; BigDecimal maps to decimal and LocalDateTime to DateTime.",
    "The nullable = false attribute on String properties is expressed with the null-forgiving initializer '= null!' so that nullable reference types produce no warning; this does not change the database mapping.",
    "The composite-key classes declared inside the Java entities (the IdClass types) are translated as nested public classes with the same property names and with Equals and GetHashCode matching the Java equals and hashCode; Dapper does not use them.",
    "Entity classes carry no mapping attributes because Dapper does not read them; the schema and table of each entity are given in an XML doc comment with the placeholder {{schema}}.",
    "The SQL text uses the placeholder {{schema}} as the schema of each table, T-SQL syntax, and the default session settings of the caller, with no hints and no explicit transaction.",
    "The Java JPQL is not executed by the translation; the SQL is written directly against the tables ShopProducts, ShopOrderLines and ShopProductLinks, using the column names given by the @Column attributes.",
    "The Java source's equals and hashCode in the IdClass types and the Serializable interface have no effect on the query and are not reproduced as interfaces."
  ]
}
```