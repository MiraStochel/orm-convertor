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

FILE: FindNestedInUnderADisjunctionAsTheRightSideOfIn.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class ShopOrderLineQueries
{
    private const string FindNestedInUnderADisjunctionAsTheRightSideOfInSql = """
        SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice
        FROM {{schema}}.ShopOrderLines AS ol
        WHERE ol.Quantity > 1
          AND ol.ProductId IN (
            SELECT l2.ToProductId
            FROM {{schema}}.ShopProductLinks AS l2
            WHERE l2.FromProductId = 3
               OR l2.FromProductId IN (
                 SELECT l1.ToProductId
                 FROM {{schema}}.ShopProductLinks AS l1
                 WHERE l1.FromProductId = 3))
        """;

    public static List<ShopOrderLine> FindNestedInUnderADisjunctionAsTheRightSideOfIn(IDbConnection connection)
        => connection.Query<ShopOrderLine>(FindNestedInUnderADisjunctionAsTheRightSideOfInSql).ToList();
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact model version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is written as {{schema}}.<TableName> in the SQL text; no mapping attributes are emitted, since Dapper needs none and the entity classes are plain.",
    "Column names are taken as the Java @Column names (for example ShopOrderLines.Quantity), and the table names as the Java @Table names.",
    "Java Integer and int columns that are not nullable map to C# int; the nullable Java Integer column ParentDepartmentId maps to int?. Primary-key columns are treated as non-null.",
    "Java String columns with nullable=false map to non-null string with an empty-string initializer; nullable String columns (Notes) map to string?.",
    "BigDecimal maps to decimal, LocalDateTime maps to DateTime, boolean maps to bool. No precision or scale is assumed for UnitPrice; Dapper maps the SQL decimal type to decimal.",
    "The composite-key classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are translated as public nested classes with Equals and GetHashCode overrides, mirroring the Java equals and hashCode. They are not used by the query.",
    "The JPQL is translated to T-SQL with the same semantics: the IN subqueries, the OR, the literal 3 and the literal 1 in Quantity > 1 are kept. ProductId, ToProductId and FromProductId are NOT NULL in the source model, so the NULL behaviour of IN does not change the result.",
    "The JPQL select of the whole entity is translated to an explicit column list in the order CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice, and Dapper maps these columns to the properties of ShopOrderLine by name.",
    "The query method lives in a static class named ShopOrderLineQueries, because a class cannot share the name of its method in C#.",
    "The query has no parameters, so the method takes only the IDbConnection, as the caller specifies.",
    "Identity generation of CustomerId is left to the database; the translation contains no insert or update code.",
    "The raw string literal in the query file keeps {{schema}} literally, so the schema placeholder is replaced before compilation as the rules state."
  ]
}
```