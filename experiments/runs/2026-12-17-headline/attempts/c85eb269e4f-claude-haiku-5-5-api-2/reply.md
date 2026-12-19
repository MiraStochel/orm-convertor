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

        public override bool Equals(object? obj)
            => obj is CustomerOrderId other
               && CompanyId == other.CompanyId
               && OrderId == other.OrderId;

        public override int GetHashCode()
            => HashCode.Combine(CompanyId, OrderId);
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

        public override bool Equals(object? obj)
            => obj is OrderLineId other
               && CompanyId == other.CompanyId
               && OrderId == other.OrderId
               && LineNumber == other.LineNumber;

        public override int GetHashCode()
            => HashCode.Combine(CompanyId, OrderId, LineNumber);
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

        public override bool Equals(object? obj)
            => obj is OrderLineAllocationId other
               && CompanyId == other.CompanyId
               && OrderId == other.OrderId
               && LineNumber == other.LineNumber
               && AllocationId == other.AllocationId;

        public override int GetHashCode()
            => HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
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

FILE: FindSubqueryInAJoinCondition.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindSubqueryInAJoinConditionQueries
{
    public static List<dynamic> FindSubqueryInAJoinCondition(IDbConnection connection)
    {
        const string sql = """
            SELECT p.[ProductName] AS [ProductName], ol.[Description] AS [Description]
            FROM [{{schema}}].[ShopProducts] AS p
            LEFT JOIN [{{schema}}].[ShopOrderLines] AS ol
                ON ol.[ProductId] = p.[ProductId]
               AND p.[ProductId] IN (SELECT l.[ProductId] FROM [{{schema}}].[ShopOrderLines] AS l WHERE l.[Quantity] > 5)
            """;

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact model version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "{{schema}} is written as the schema argument of every [Table] attribute and of the SQL text, as the rules require.",
    "Entity classes use System.ComponentModel.DataAnnotations.Schema.TableAttribute only as a mapping annotation. Dapper does not read it; the SQL text is what maps the tables. Column names equal property names, so no Column attributes are needed.",
    "Java types map as follows: Integer and int to int (int? for the nullable ParentDepartmentId), String to string (string? for nullable columns), LocalDateTime to DateTime, BigDecimal to decimal, boolean to bool.",
    "Non-nullable string properties are initialised to string.Empty to satisfy nullable reference types.",
    "The Java IdClass nested classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are translated as public nested classes with Equals and GetHashCode overrides. They are not used by the query, because Dapper needs no identity class.",
    "The JPQL has no WHERE clause. Its ON condition is translated unchanged: ol.ProductId = p.ProductId AND p.ProductId IN (subquery over ShopOrderLines with Quantity > 5). Because the IN test does not depend on ol, the LEFT JOIN semantics are kept exactly: products outside the subquery set appear once with a NULL Description.",
    "The JPQL aliases p and ol and the subquery alias l are kept as SQL aliases. Column names are bracketed, and the projection aliases are ProductName and Description, as the caller requires.",
    "The query is a projection, so it returns List<dynamic> via connection.Query(sql).ToList(). The static class is named FindSubqueryInAJoinConditionQueries because a member cannot share the name of its enclosing type. The file name stays FindSubqueryInAJoinCondition.cs.",
    "The query needs no parameters. The caller passes only the connection.",
    "No System.Linq using is written, because System.Linq is an implicit using supplied by the caller. ToList() comes from it.",
    "The SQL is a C# 11 raw string literal, so the text {{schema}} inside it stays literal and is replaced before compilation.",
    "The rows are compared as a multiset, so the absence of ORDER BY does not matter."
  ]
}
```