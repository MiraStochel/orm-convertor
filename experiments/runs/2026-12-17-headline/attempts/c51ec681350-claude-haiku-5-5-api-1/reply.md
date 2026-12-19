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

FILE: FindGroupingOverAGroupedResult.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindGroupingOverAGroupedResultQuery
{
    private const string Sql = @"
SELECT lc.Lines AS Lines, COUNT(*) AS Orders
FROM (SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
      FROM [{{schema}}].[ShopOrderLines] ol
      GROUP BY ol.CompanyId, ol.OrderId) lc
WHERE lc.CompanyId > 1
GROUP BY lc.Lines";

    public static List<dynamic> FindGroupingOverAGroupedResult(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Column types follow the NOT NULL/NULL definitions of the SQL tables: INT NOT NULL maps to int, nullable INT to int?, NVARCHAR/VARCHAR to string (non-nullable with string.Empty initializer) or string? for nullable columns, DECIMAL(18,4) to decimal, BIT to bool, DATETIME2(3) to DateTime.",
    "The Java Integer and boxed-type fields of the entities are read as the non-nullable C# types of their NOT NULL columns, because every key and every NOT NULL column is always populated.",
    "Each entity class carries a System.ComponentModel.DataAnnotations.Schema [Table] attribute with the table name and Schema = \"{{schema}}\" to mirror the Java @Table annotation; Dapper itself does not use the attribute, and the attribute needs no package beyond the framework.",
    "Column attributes are omitted because the C# property names equal the column names, which Dapper matches case-insensitively.",
    "The Java nested IdClass key classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are kept as public nested classes with the same names, with equality members mirroring the Java equals/hashCode. They carry no IdClass attribute because Dapper needs no composite-key metadata.",
    "The Java entity ShopCustomer maps the identity column CustomerId; no insert or update code exists in the input, so no identity handling is needed in Dapper.",
    "The JPQL count(ol) is translated to COUNT(*), which is equivalent here because the primary key columns are NOT NULL.",
    "The JPQL query, which has no parameters, is translated to a T-SQL statement against [{{schema}}].[ShopOrderLines] with the same subquery, WHERE, and GROUP BY structure; the outer query groups by the number of lines per order for companies with CompanyId greater than 1.",
    "The query method returns List<dynamic> from connection.Query<dynamic>(sql).ToList(), so the rows expose the columns Lines and Orders as dynamic members, as the task requires for a projection.",
    "The query class is named FindGroupingOverAGroupedResultQuery because a public static class cannot share its name with the method FindGroupingOverAGroupedResult declared inside it.",
    "The source file FindGroupingOverAGroupedResult.jpql is translated to the single query file FindGroupingOverAGroupedResult.cs.",
    "The projection query has no parameters, so the anonymous parameter object is omitted from the Query call."
  ]
}
```