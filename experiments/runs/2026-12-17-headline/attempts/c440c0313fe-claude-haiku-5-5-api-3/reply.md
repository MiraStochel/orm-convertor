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

    [Serializable]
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

    [Serializable]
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

    [Serializable]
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

FILE: FindQuantifiedComparisonOverAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindQuantifiedComparisonOverAllQuery
{
    private const string Sql = "SELECT d.DepartmentId, d.ParentDepartmentId, d.Name FROM {{schema}}.ShopDepartments AS d WHERE d.DepartmentId < ALL (SELECT c.ParentDepartmentId FROM {{schema}}.ShopDepartments AS c WHERE c.DepartmentId > d.DepartmentId)";

    public static List<ShopDepartment> FindQuantifiedComparisonOverAll(IDbConnection connection)
    {
        return connection.Query<ShopDepartment>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Dapper maps columns to properties by name, case-insensitively, so the entity properties are named exactly as the columns and the queries need no aliases.",
    "The JPA table annotations are kept as System.ComponentModel.DataAnnotations.Schema.TableAttribute with the {{schema}} placeholder; Dapper ignores this metadata and the SQL text names the tables itself. The attribute comes from the base class library, so no package is added.",
    "The JPA IdClass types are translated as nested classes with Equals and GetHashCode in the entity files of ShopOrder, ShopOrderLine and ShopOrderLineAllocation. No query uses them.",
    "Integer identifier columns and non-nullable Integer columns map to int. Nullable Integer columns map to int?. Nullable String columns map to string?. Non-nullable String columns map to string initialized to string.Empty. LocalDateTime maps to DateTime, BigDecimal to decimal, boolean to bool, and int stays int.",
    "The column types are assumed to be compatible with these C# types (for example datetime2 for PlacedAt and decimal for UnitPrice), and the non-nullable columns are assumed to hold no NULLs.",
    "The JPQL quantified comparison 'd.DepartmentId < all (subquery)' is translated to the T-SQL form 'd.DepartmentId < ALL (subquery)', which SQL Server 2022 supports. The subquery is correlated to d, as in the source.",
    "The semantics are assumed to match between the two: an empty subquery makes the comparison true, and a NULL ParentDepartmentId from the subquery makes the comparison unknown, which excludes the row. The EclipseLink-generated SQL is assumed to follow the same semantics.",
    "The query class is named FindQuantifiedComparisonOverAllQuery, because C# does not allow a member to have the same name as its enclosing type. The public static method keeps the name FindQuantifiedComparisonOverAll and takes only the IDbConnection parameter.",
    "The query returns List<ShopDepartment>, since it returns whole ShopDepartment entities. Dapper maps the three selected columns to the entity properties.",
    "The schema placeholder is written unbracketed as {{schema}}.ShopDepartments, on the assumption that the real schema name is a plain identifier that needs no brackets.",
    "The connection is assumed to be open when the method is called, because Dapper does not open it.",
    "The Java field and property names are kept as C# public property names. The Java-private fields become public auto-properties, so the entity classes are plain public classes."
  ]
}
```