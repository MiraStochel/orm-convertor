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

FILE: FindResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = @"
SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice
FROM {{schema}}.ShopOrderLines AS ol
WHERE ol.ProductId IN (
    SELECT ol2.ProductId
    FROM {{schema}}.ShopOrderLines AS ol2
    INNER JOIN {{schema}}.ShopOrders AS o
        ON o.CompanyId = ol2.CompanyId AND o.OrderId = ol2.OrderId
    WHERE o.CustomerId > 1);";

    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact model version not stated in my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPA table annotations are dropped because Dapper needs no mapping attributes; the entity classes carry no table attribute, so {{schema}} appears only in the SQL text of the query.",
    "Dapper maps columns to properties by name, so the entity properties are named exactly as the Java fields, which are the column names.",
    "Column types are assumed: Integer as int, boolean as bit/bool, String as nvarchar/string, LocalDateTime as datetime2/DateTime, BigDecimal as decimal/decimal. The actual SQL Server types and precision/scale are not given in the input.",
    "Columns with no nullable=false are nullable: ShopCustomer.Notes, ShopOrderLineAllocation.Notes and ShopDepartment.ParentDepartmentId (int?) are declared nullable; the other mapped columns are assumed NOT NULL, as the input states for them, and the non-nullable primary key columns are mapped as int.",
    "The nested IdClass key classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are translated as public nested classes with Equals and GetHashCode, which keep the input's key equality; Dapper does not use them and the query does not depend on them.",
    "The query class is named FindResultQuery because C# forbids a member with the same name as its enclosing type; the method is named FindResult as the query is.",
    "The JPQL is translated to T-SQL with explicit table names {{schema}}.ShopOrderLines and {{schema}}.ShopOrders, explicit ON join conditions, and an IN subquery whose semantics match the JPQL; the outer select returns each matching order line once.",
    "The query has no parameters, so it is run with Dapper's default call without an anonymous parameter object.",
    "The SQL is a constant verbatim string; the {{schema}} placeholder is written literally and replaced by the caller before compilation.",
    "Implicit usings System, System.Collections.Generic and System.Linq supply List<T>, ToList and HashCode, so no using directives for them are written; Dapper and System.Data are written explicitly in the query file.",
    "Entity files contain no using directives because they need none beyond the implicit usings.",
    "The row set of the translated query is assumed to match the EclipseLink result: rows are distinguished by their primary key (CompanyId, OrderId, LineNumber), and no cache or identity map effect applies because each query runs on its own fresh connection."
  ]
}
```