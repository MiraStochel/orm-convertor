FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

// Table: {{schema}}.ShopCustomers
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

// Table: {{schema}}.ShopOrders
public class ShopOrder
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }

    [Serializable]
    public class CustomerOrderId
    {
        public int? CompanyId { get; set; }

        public int? OrderId { get; set; }

        public CustomerOrderId()
        {
        }

        public override bool Equals(object? obj)
        {
            return obj is CustomerOrderId other
                && CompanyId == other.CompanyId
                && OrderId == other.OrderId;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(CompanyId, OrderId);
        }
    }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
namespace Shop;

// Table: {{schema}}.ShopOrderLines
public class ShopOrderLine
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int ProductId { get; set; }

    public string Description { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    [Serializable]
    public class OrderLineId
    {
        public int? CompanyId { get; set; }

        public int? OrderId { get; set; }

        public int? LineNumber { get; set; }

        public OrderLineId()
        {
        }

        public override bool Equals(object? obj)
        {
            return obj is OrderLineId other
                && CompanyId == other.CompanyId
                && OrderId == other.OrderId
                && LineNumber == other.LineNumber;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(CompanyId, OrderId, LineNumber);
        }
    }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
namespace Shop;

// Table: {{schema}}.ShopOrderLineAllocations
public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int AllocationId { get; set; }

    public int AllocatedQuantity { get; set; }

    public string? Notes { get; set; }

    [Serializable]
    public class OrderLineAllocationId
    {
        public int? CompanyId { get; set; }

        public int? OrderId { get; set; }

        public int? LineNumber { get; set; }

        public int? AllocationId { get; set; }

        public OrderLineAllocationId()
        {
        }

        public override bool Equals(object? obj)
        {
            return obj is OrderLineAllocationId other
                && CompanyId == other.CompanyId
                && OrderId == other.OrderId
                && LineNumber == other.LineNumber
                && AllocationId == other.AllocationId;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
        }
    }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

// Table: {{schema}}.ShopProducts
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

// Table: {{schema}}.ShopDepartments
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

// Table: {{schema}}.ShopProductLinks
public class ShopProductLink
{
    public int LinkId { get; set; }

    public int FromProductId { get; set; }

    public int ToProductId { get; set; }
}
```

FILE: FindSubqueryWithAJoinAsTheRightSideOfIn.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class ShopOrderLineQueries
{
    private const string FindSubqueryWithAJoinAsTheRightSideOfInSql = """
        SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice
        FROM {{schema}}.ShopOrderLines AS ol
        WHERE ol.ProductId IN (
            SELECT ol2.ProductId
            FROM {{schema}}.ShopOrderLines AS ol2
            INNER JOIN {{schema}}.ShopOrders AS o
                ON o.CompanyId = ol2.CompanyId AND o.OrderId = ol2.OrderId
            WHERE o.CustomerId > 1)
        """;

    public static List<ShopOrderLine> FindSubqueryWithAJoinAsTheRightSideOfIn(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(FindSubqueryWithAJoinAsTheRightSideOfInSql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each JPA entity becomes a plain C# class with the same name; each Java field becomes a property with the same name, since Dapper maps result columns to properties by name.",
    "Dapper does not map table names, so every table is referenced by its schema-qualified name {{schema}}.<TableName> inside the SQL text; the entity classes carry the table name only in a comment.",
    "Primary-key columns are typed as non-nullable int; other Java Integer columns without nullable=false are typed int?; nullable=false columns are non-nullable; nullable String columns are string?.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings for properties without a constructor.",
    "Java LocalDateTime maps to DateTime, BigDecimal to decimal, boolean to bool.",
    "The Java IdClass helper classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are kept as public nested classes with the same names, with Equals and GetHashCode matching the Java equals and hashCode; Dapper does not need them, so they are not used by the query.",
    "The query class is named ShopOrderLineQueries because a class cannot have a member with its own name (CS0542); the public static method keeps the name FindSubqueryWithAJoinAsTheRightSideOfIn.",
    "The JPQL query has no parameters; the method takes only IDbConnection connection.",
    "The JPQL subquery and join are translated to T-SQL with the same aliases, join condition and literal filter o.CustomerId > 1; the outer and inner selects both read from {{schema}}.ShopOrderLines.",
    "The select list of the outer query follows the field order given by the caller: CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice.",
    "No connection is opened, closed or configured by the translated code; the caller supplies an open connection.",
    "Dapper's Query<T> is used without buffered or transaction arguments, so it uses its default buffered behaviour and returns the materialised list via ToList()."
  ]
}
```