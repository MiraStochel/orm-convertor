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

    public class CustomerOrderId : IEquatable<CustomerOrderId>
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public bool Equals(CustomerOrderId? other) =>
            other is not null && CompanyId == other.CompanyId && OrderId == other.OrderId;

        public override bool Equals(object? obj) => obj is CustomerOrderId other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId);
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

    public class OrderLineId : IEquatable<OrderLineId>
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int LineNumber { get; set; }

        public bool Equals(OrderLineId? other) =>
            other is not null && CompanyId == other.CompanyId
            && OrderId == other.OrderId && LineNumber == other.LineNumber;

        public override bool Equals(object? obj) => obj is OrderLineId other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber);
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

    public class OrderLineAllocationId : IEquatable<OrderLineAllocationId>
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int LineNumber { get; set; }

        public int AllocationId { get; set; }

        public bool Equals(OrderLineAllocationId? other) =>
            other is not null && CompanyId == other.CompanyId
            && OrderId == other.OrderId && LineNumber == other.LineNumber
            && AllocationId == other.AllocationId;

        public override bool Equals(object? obj) => obj is OrderLineAllocationId other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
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

FILE: FindResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId],
                   ol.[Description], ol.[Quantity], ol.[UnitPrice]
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

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (made by Anthropic); the exact model version is not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each Java entity became a C# class with the same name in namespace Shop; the class carries the schema-qualified table name through a System.ComponentModel.DataAnnotations.Schema.TableAttribute with Schema = \"{{schema}}\", mirroring the JPA @Table. The attribute is inert for Dapper, which maps by property name.",
    "Column names equal property names, so Dapper's default case-insensitive name matching maps every column without column attributes.",
    "Java Integer and int fields on NOT NULL columns became int; nullable columns became int? (ParentDepartmentId) or string? (Notes). Non-null strings are initialised to string.Empty to avoid nullable-reference warnings.",
    "DECIMAL(18,4) maps to decimal, DATETIME2(3) maps to DateTime, BIT maps to bool, VARCHAR and NVARCHAR map to string.",
    "JPA-only constructs (@Id, @IdClass, @GeneratedValue, @Column, Serializable) were dropped. The nested composite-key classes of the Java files were kept as public nested classes with value equality (Equals and GetHashCode) mirroring their Java equals and hashCode.",
    "The JPQL query was translated to T-SQL over [{{schema}}].[ShopOrderLines] and [{{schema}}].[ShopProductLinks] with the same predicates, the same literals (1 and 3) and the same IN subqueries. The SELECT lists the seven columns in the order the caller reads them.",
    "The query class is named FindResultQuery because a class cannot share its name with its method FindResult. The method keeps the name FindResult and takes only IDbConnection connection, since the query has no parameters.",
    "The query returns List<ShopOrderLine> via connection.Query<ShopOrderLine>(sql).ToList() with no parameter object. ToList comes from the implicit System.Linq using.",
    "The query has no ORDER BY, since the caller does not compare row order. The IDENTITY on ShopCustomers.CustomerId has no effect on reads.",
    "The JPQL IN subqueries over non-null ToProductId values are translated directly; no NULL-related semantic difference arises because the referenced columns are NOT NULL."
  ]
}
```