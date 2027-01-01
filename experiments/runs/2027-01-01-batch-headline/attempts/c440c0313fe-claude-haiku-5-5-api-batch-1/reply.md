FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int? CustomerId { get; set; }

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
    public int? CompanyId { get; set; }

    public int? OrderId { get; set; }

    public int? CustomerId { get; set; }

    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }

    public class CustomerOrderId
    {
        public int? CompanyId { get; set; }

        public int? OrderId { get; set; }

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
    public int? CompanyId { get; set; }

    public int? OrderId { get; set; }

    public int? LineNumber { get; set; }

    public int? ProductId { get; set; }

    public string Description { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public class OrderLineId
    {
        public int? CompanyId { get; set; }

        public int? OrderId { get; set; }

        public int? LineNumber { get; set; }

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
    public int? CompanyId { get; set; }

    public int? OrderId { get; set; }

    public int? LineNumber { get; set; }

    public int? AllocationId { get; set; }

    public int AllocatedQuantity { get; set; }

    public string? Notes { get; set; }

    public class OrderLineAllocationId
    {
        public int? CompanyId { get; set; }

        public int? OrderId { get; set; }

        public int? LineNumber { get; set; }

        public int? AllocationId { get; set; }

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
    public int? ProductId { get; set; }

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
    public int? DepartmentId { get; set; }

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
    public int? LinkId { get; set; }

    public int? FromProductId { get; set; }

    public int? ToProductId { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQueries
{
    private const string FindResultSql = @"
SELECT d.DepartmentId, d.ParentDepartmentId, d.Name
FROM [{{schema}}].[ShopDepartments] AS d
WHERE NOT EXISTS (
    SELECT 1
    FROM [{{schema}}].[ShopDepartments] AS c
    WHERE c.DepartmentId > d.DepartmentId
      AND (c.ParentDepartmentId IS NULL OR d.DepartmentId >= c.ParentDepartmentId))";

    public static List<ShopDepartment> FindResult(IDbConnection connection)
    {
        return connection.Query<ShopDepartment>(FindResultSql, null, null, true, 120).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java Integer maps to C# int? in every entity, whether or not the column is nullable, so that NULL reads never fail; Java int maps to int; boolean maps to bool; BigDecimal maps to decimal; LocalDateTime maps to DateTime; String maps to string, and to string? for nullable=true columns (Notes).",
    "Non-nullable String properties (Name, Description, ProductName, Sku) are initialized to string.Empty to avoid nullable warnings; their columns are assumed NOT NULL, as the input declares.",
    "The Java nested IdClass key classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are translated as public nested classes of their entity, with properties and Equals/GetHashCode mirroring the Java equality; Dapper does not use them.",
    "Each entity carries a [Table(name, Schema = \"{{schema}}\")] attribute that mirrors the Java @Table annotation; Dapper does not read it, and the SQL text is the actual table reference. No [Column] attributes are written because Dapper's default mapping matches column names to property names.",
    "@Id, @GeneratedValue(IDENTITY) and the Java primary-key declarations are not translated into key attributes; no insert, update or delete is in scope, so identity generation does not apply.",
    "The JPQL condition d.DepartmentId < ALL (subquery) is translated with explicit three-valued logic as NOT EXISTS over rows c of the subquery where c.DepartmentId > d.DepartmentId and (c.ParentDepartmentId IS NULL OR d.DepartmentId >= c.ParentDepartmentId). A department qualifies when the subquery is empty, or when every subquery row yields TRUE for the comparison; rows where the comparison is UNKNOWN (NULL parent) disqualify the department, as ALL does.",
    "DepartmentId is assumed never NULL (primary key), so the comparisons involving d.DepartmentId need no NULL guard.",
    "The query class is named FindResultQueries rather than FindResult, because a member cannot carry the name of its enclosing type; the public method is FindResult(IDbConnection connection), as the calling convention requires.",
    "The SQL is a verbatim string with the table referenced as [{{schema}}].[ShopDepartments]; the placeholder is replaced before compilation and the schema name is assumed to need no further quoting.",
    "The command timeout of 120 seconds named in the environment is passed explicitly to Dapper through commandTimeout: 120, since Dapper's default would otherwise be the provider's default timeout.",
    "The query has no ordering clause, because the order of rows is not compared.",
    "Dapper maps the result columns DepartmentId, ParentDepartmentId and Name to the properties of ShopDepartment by name, with the default settings; the property types match the column types in the input."
  ]
}
```