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

FILE: FindNestedInUnderADisjunctionAsTheRightSideOfIn.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindNestedInUnderADisjunctionAsTheRightSideOfInQuery
{
    private const string Sql = """
        SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId], ol.[Description], ol.[Quantity], ol.[UnitPrice]
        FROM [{{schema}}].[ShopOrderLines] AS ol
        WHERE ol.[Quantity] > 1
          AND ol.[ProductId] IN (
            SELECT l2.[ToProductId]
            FROM [{{schema}}].[ShopProductLinks] AS l2
            WHERE l2.[FromProductId] = 3
               OR l2.[FromProductId] IN (
                    SELECT l1.[ToProductId]
                    FROM [{{schema}}].[ShopProductLinks] AS l1
                    WHERE l1.[FromProductId] = 3))
        """;

    public static List<ShopOrderLine> FindNestedInUnderADisjunctionAsTheRightSideOfIn(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes keep the Java names of the entities and of their properties; the Java fields become public auto-properties, and the Java class names are kept as they are.",
    "Integer and int columns map to int, nullable Integer columns (ParentDepartmentId) to int?, String columns to string (non-null ones initialised to string.Empty), nullable String columns (Notes) to string?, boolean to bool, BigDecimal to decimal, LocalDateTime to DateTime.",
    "Dapper maps columns to properties by name, case-insensitively, so no column attributes are needed; the TableAttribute from System.ComponentModel.DataAnnotations.Schema only records the table and schema for readers, and Dapper ignores it.",
    "The Java IdClass composite-key classes are translated as public nested classes inside their entity, with Equals and GetHashCode overrides; they are not used by the query. The Serializable marker is not carried over.",
    "The C# class holding the query method is named FindNestedInUnderADisjunctionAsTheRightSideOfInQuery, because a C# member cannot have the same name as its enclosing type; the method keeps the name FindNestedInUnderADisjunctionAsTheRightSideOfIn. The file name is the method name with the .cs extension.",
    "The JPQL has no parameters: its constants (1 and 3) are written as literals in the SQL, so the query method takes only the connection, as the calling convention requires.",
    "The JPQL is translated to T-SQL with the same nesting: ShopOrderLines filtered by Quantity > 1 and ProductId IN a subquery over ShopProductLinks, whose condition is FromProductId = 3 OR FromProductId IN a second subquery with FromProductId = 3. Table and column names are the Java @Table and @Column names, and every table is written as [{{schema}}].[table].",
    "The columns used by the IN comparisons (ProductId, ToProductId, FromProductId) are NOT NULL in the Java mappings, so SQL NULL semantics of IN do not change the returned rows.",
    "No DISTINCT or ORDER BY is added: the subqueries are IN predicates on one table, so each order line appears once, and the order of rows is not compared.",
    "The query returns whole ShopOrderLine entities, selecting the seven columns in the order given by the caller; the Quantity comparison is on the int column.",
    "The SQL uses the raw string literal form (C# 11 and later), which the C# 14 compiler accepts; the {{schema}} placeholder is replaced before compilation, as the rules require."
  ]
}
```