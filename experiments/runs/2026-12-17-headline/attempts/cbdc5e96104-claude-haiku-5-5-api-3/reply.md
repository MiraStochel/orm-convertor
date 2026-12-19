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

        public override int GetHashCode() =>
            HashCode.Combine(CompanyId, OrderId);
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

        public override int GetHashCode() =>
            HashCode.Combine(CompanyId, OrderId, LineNumber);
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

        public override int GetHashCode() =>
            HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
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

FILE: FindSubqueryInAJoinCondition.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindSubqueryInAJoinConditionQuery
{
    public static List<dynamic> FindSubqueryInAJoinCondition(IDbConnection connection)
    {
        const string sql = """
            SELECT p.ProductName AS ProductName, ol.Description AS Description
            FROM {{schema}}.ShopProducts AS p
            LEFT JOIN {{schema}}.ShopOrderLines AS ol
                ON ol.ProductId = p.ProductId
               AND p.ProductId IN (SELECT l.ProductId FROM {{schema}}.ShopOrderLines AS l WHERE l.Quantity > 5)
            """;

        return connection.Query<dynamic>(sql).ToList();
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
    "The schema placeholder {{schema}} is written as the schema of every table in the SQL text; no table annotations exist in the translation because Dapper maps by name.",
    "Table names map as ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments and ShopProductLinks, as given by the @Table annotations; the JPQL entity names ShopProduct and ShopOrderLine map to ShopProducts and ShopOrderLines.",
    "The JPQL 'left join ... on' condition with an 'in (subquery)' is kept as a T-SQL LEFT JOIN with the same ON condition and an IN subquery over ShopOrderLines filtered by Quantity > 5; the subquery is uncorrelated, so it has the same semantics in SQL Server.",
    "The query has no parameters, so the method takes only the IDbConnection; it returns List<dynamic> via connection.Query<dynamic>(sql).ToList(), and the rows carry the columns ProductName and Description.",
    "The query class is named FindSubqueryInAJoinConditionQuery because a nested member cannot share the name of its enclosing class; the public method keeps the name FindSubqueryInAJoinCondition.",
    "Java Integer maps to int (keys and not-null columns) or int? (nullable ParentDepartmentId); Java String maps to string, with string? for nullable Notes; LocalDateTime maps to DateTime; boolean maps to bool; BigDecimal maps to decimal; int maps to int.",
    "Non-nullable string properties are initialised to string.Empty to keep nullable reference type analysis clean; this does not change what Dapper reads.",
    "The nested IdClass classes are kept as public nested classes with public properties and Equals/GetHashCode overrides; they are not used by the query methods.",
    "The JPA annotations (@Entity, @Id, @Column, @GeneratedValue, @IdClass) are dropped; the IDENTITY generation of CustomerId has no effect on reads.",
    "No using directives are added for System, System.Collections.Generic or System.Linq because the caller supplies them as implicit usings; the query file adds only Dapper and System.Data.",
    "The order of rows is not defined by the query and is not compared, so no ORDER BY is added.",
    "No tools, sources or extra context were used; the translation was produced from the input in this message only."
  ]
}
```