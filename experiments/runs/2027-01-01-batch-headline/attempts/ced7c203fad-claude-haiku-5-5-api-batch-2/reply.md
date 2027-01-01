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
        public int? CompanyId { get; set; }

        public int? OrderId { get; set; }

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
        public int? CompanyId { get; set; }

        public int? OrderId { get; set; }

        public int? LineNumber { get; set; }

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
        public int? CompanyId { get; set; }

        public int? OrderId { get; set; }

        public int? LineNumber { get; set; }

        public int? AllocationId { get; set; }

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
    private const string Sql = """
        SELECT CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice
        FROM [{{schema}}].[ShopOrderLines]
        ORDER BY LineNumber ASC
        OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY
        """;

    public static List<ShopOrderLine> FindResult(IDbConnection connection, int skip, int take)
    {
        return connection.Query<ShopOrderLine>(Sql, new { skip, take }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model made by Anthropic (exact version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each input entity became a C# class with the same name, in namespace Shop, with a [Table(name, Schema = \"{{schema}}\")] annotation carrying the schema placeholder; Dapper does not need the annotation and ignores it.",
    "Columns map to properties with identical names, so Dapper's default name mapping applies; MatchNamesWithUnderscores is not needed.",
    "Java Integer and int primary-key and NOT NULL columns became int; nullable Java columns became int? (ParentDepartmentId) or string? (Notes); NOT NULL String columns became string with an empty default to avoid nullable warnings.",
    "BigDecimal became decimal, LocalDateTime became DateTime, boolean became bool (SQL Server bit).",
    "The nested IdClass key classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) were translated as nested public classes with nullable int properties and Equals/GetHashCode overrides mirroring the Java equals/hashCode; they are not used by any query.",
    "The entity classes carry no Java Persistence mapping for the identity generation of ShopCustomers; the translated code never inserts rows.",
    "The HQL query FindResult became T-SQL with OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY, which is how SQL Server 2022 implements the HQL limit/offset pair; skip is the offset and take is the page size.",
    "The ordering is only ORDER BY LineNumber ASC, as in the HQL. Rows sharing a LineNumber across orders have no defined relative order, so no tie-breaker was added, to keep the result identical to the source query.",
    "The C# class holding the query is named FindResultQuery because C# does not allow a member with the same name as its enclosing type; the public method is named FindResult as in the source.",
    "The query uses the schema placeholder inside brackets, [{{schema}}].[ShopOrderLines]; the table and column names contain no reserved words, so no further quoting was needed.",
    "Take values of 0 or less, or negative skip values, are rejected by SQL Server's OFFSET/FETCH; I assumed the caller passes valid non-negative skip and positive take values.",
    "The source uses the HQL entity alias ol and returns whole entities; the translation returns ShopOrderLine objects built by Dapper from the seven selected columns, which is the full set of mapped columns of ShopOrderLines."
  ]
}
```