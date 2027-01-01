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
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int LineNumber { get; set; }

        public OrderLineId()
        {
        }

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
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int LineNumber { get; set; }

        public int AllocationId { get; set; }

        public OrderLineAllocationId()
        {
        }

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

FILE: FindResultQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<ShopOrderLine> FindResult(IDbConnection connection, int skip, int take)
    {
        const string sql = @"
SELECT CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice
FROM {{schema}}.ShopOrderLines
ORDER BY LineNumber ASC
OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY;";

        return new List<ShopOrderLine>(connection.Query<ShopOrderLine>(sql, new { skip, take }));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated with certainty by me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes are translated as plain classes; the [Table] attribute from System.ComponentModel.DataAnnotations.Schema (part of the .NET shared framework) carries the table name and the {{schema}} placeholder. Dapper ignores it.",
    "The query SQL names the table as {{schema}}.ShopOrderLines, as required by the schema rule.",
    "Java Integer keys and non-nullable Integer columns map to int; nullable columns (ParentDepartmentId, Notes) map to int? and string?. Java String with nullable=false maps to string initialized to string.Empty.",
    "Java boolean maps to bool (SQL Server bit); Java LocalDateTime maps to DateTime (assumed datetime2); Java BigDecimal maps to decimal (assumed decimal column).",
    "The IdClass helper classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are translated as public nested classes with Equals and GetHashCode; the FindResult query does not use them.",
    "The JPQL 'select ol from ShopOrderLine ol' returns all seven columns of ShopOrderLines, so the SQL selects exactly those columns in the order the caller reads them.",
    "JPQL 'limit :take offset :skip' is translated to 'OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY' with ORDER BY LineNumber ASC, exactly as the JPQL orders. No tie-breaker column is added, so rows sharing a LineNumber across different orders may come back in any order, as they may under Hibernate.",
    "SQL Server rejects FETCH NEXT 0 ROWS and negative OFFSET values; the translation lets that error propagate, and I assumed the caller does not call FindResult with take=0 or negative skip.",
    "The query class is named FindResultQuery because a class named FindResult would clash with the method FindResult (CS0542). The file name is FindResultQuery.cs.",
    "The query method returns List<ShopOrderLine>, built from the Dapper result with the List constructor so that it does not depend on System.Linq.",
    "Dapper maps the anonymous parameter object new { skip, take } to @skip and @take by property name.",
    "The using directives are written only where needed: System.ComponentModel.DataAnnotations.Schema in entity files, and Dapper and System.Data in the query file. The implicit usings System, System.Collections.Generic and System.Linq are not repeated."
  ]
}
```