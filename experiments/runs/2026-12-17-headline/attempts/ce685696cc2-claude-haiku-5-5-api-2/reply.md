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

public static class FindGroupingOverAGroupedResultQueries
{
    private const string Sql = """
        SELECT lc.Lines AS Lines, COUNT(*) AS Orders
        FROM (
            SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
            FROM {{schema}}.ShopOrderLines AS ol
            GROUP BY ol.CompanyId, ol.OrderId
        ) AS lc
        WHERE lc.CompanyId > 1
        GROUP BY lc.Lines
        """;

    public static List<dynamic> FindGroupingOverAGroupedResult(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not determined)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPQL query is translated to a hand-written T-SQL statement with the same structure: an inner grouped derived table over ShopOrderLines, a filter on lc.CompanyId > 1, and an outer grouping on lc.Lines.",
    "count(ol) in the inner query is translated to COUNT(*). This is assumed equivalent because the entity's identifier columns (CompanyId, OrderId, LineNumber) are primary keys and therefore non-null.",
    "Dapper returns the SQL Server COUNT results as int, whereas Hibernate returns Long for count(); the numeric values are the same and are assumed to be compared numerically.",
    "The query method takes no parameters beyond the connection, so no parameter object is passed to Dapper.",
    "The query returns a projection, so the method returns List<dynamic> built from connection.Query<dynamic>, with column names Lines and Orders taken from the SQL aliases.",
    "The query class is named FindGroupingOverAGroupedResultQueries because a class cannot share its name with a member method.",
    "Java Integer identifier fields are translated to int, since primary key columns are assumed to be NOT NULL in the database.",
    "Java Integer fields that are not marked nullable=false are translated to nullable types (int? for ParentDepartmentId, string? for Notes and Notes columns).",
    "Java fields marked nullable=false are translated to non-nullable C# types; non-nullable strings are initialised to string.Empty.",
    "Column types are assumed: BigDecimal to decimal (precision and scale unknown), LocalDateTime to DateTime (datetime2 assumed), boolean to bool (bit assumed), String to string (nvarchar assumed).",
    "The schema placeholder {{schema}} is written in the TableAttribute of each entity class (from System.ComponentModel.DataAnnotations.Schema, part of the .NET framework) and in the SQL text.",
    "Dapper does not use the TableAttribute; it is kept only so the schema mapping of each entity is recorded. Column names equal property names, so no column attributes are needed.",
    "The IdClass key classes are translated as nested public classes with Equals and GetHashCode overrides. Dapper does not use them.",
    "IDENTITY generation (@GeneratedValue) is a database-side behaviour and has no translated code, since no insert is part of the input.",
    "Java's boolean and primitive int fields are translated to bool and int, respectively, with no nullability.",
    "The projection rows are compared without regard to order, as the caller specifies."
  ]
}
```