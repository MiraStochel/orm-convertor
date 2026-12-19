FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

// Table {{schema}}.ShopCustomers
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

// Table {{schema}}.ShopOrders
// Composite key: CompanyId, OrderId (see nested CustomerOrderId)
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

// Table {{schema}}.ShopOrderLines
// Composite key: CompanyId, OrderId, LineNumber (see nested OrderLineId)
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

// Table {{schema}}.ShopOrderLineAllocations
// Composite key: CompanyId, OrderId, LineNumber, AllocationId (see nested OrderLineAllocationId)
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

// Table {{schema}}.ShopProducts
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

// Table {{schema}}.ShopDepartments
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

// Table {{schema}}.ShopProductLinks
public class ShopProductLink
{
    public int LinkId { get; set; }

    public int FromProductId { get; set; }

    public int ToProductId { get; set; }
}
```

FILE: FindSubqueryAsTheRightSideOfIn.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindSubqueryAsTheRightSideOfInQuery
{
    private const string Sql = @"SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice
FROM {{schema}}.ShopOrderLines AS ol
WHERE ol.ProductId IN (SELECT p.ProductId FROM {{schema}}.ShopProducts AS p WHERE p.UnitPrice > 100)";

    public static List<ShopOrderLine> FindSubqueryAsTheRightSideOfIn(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not confirmed in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Integer primary-key fields are mapped to int, since a primary key cannot be null; Integer fields without nullable=false are mapped to int? (ParentDepartmentId) or string? (Notes).",
    "Columns declared nullable=false map to non-nullable C# types; string properties are initialised to string.Empty to satisfy nullable reference types.",
    "The IdClass helper classes are kept as public nested classes inside their entity files, with Equals and GetHashCode mirroring the Java equals and hashCode. Dapper does not use them.",
    "The {{schema}} placeholder is written as a comment above each entity class and inside the SQL text, since Dapper does not use table annotations and the Dapper.Contrib attribute package is not permitted.",
    "The query class is named FindSubqueryAsTheRightSideOfInQuery because C# forbids a method having the same name as its enclosing class; the public static method keeps the name FindSubqueryAsTheRightSideOfIn.",
    "The JPQL 'in' with a subquery is translated to a T-SQL IN predicate over a subquery on ShopProducts, with the literal 100 kept as written in the source.",
    "The query selects the seven columns of ShopOrderLines explicitly, in the order the caller reads them, and applies no DISTINCT or ORDER BY, as the source has none.",
    "Dapper maps result columns to properties by case-insensitive name, so the entity properties carry the column names exactly.",
    "The database columns are assumed NOT NULL for the primary keys and for the columns declared nullable=false, and nullable for the others, as the Java annotations state.",
    "The implicit usings System, System.Collections.Generic and System.Linq are relied upon in the query file for List<T>, ToList and the HashCode type, so they are not repeated as using directives."
  ]
}
```