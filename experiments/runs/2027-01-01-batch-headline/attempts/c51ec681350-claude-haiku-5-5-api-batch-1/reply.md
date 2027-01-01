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
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQueries
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = @"
SELECT lc.Lines AS Lines, COUNT(*) AS Orders
FROM (SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
      FROM [{{schema}}].[ShopOrderLines] ol
      GROUP BY ol.CompanyId, ol.OrderId) lc
WHERE lc.CompanyId > 1
GROUP BY lc.Lines";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, Anthropic (exact version not reliably known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity properties are named after the columns (CustomerId, CompanyId, etc.) and typed from the SQL columns: INT as int, INT NULL as int?, NVARCHAR/VARCHAR as string, NULL text as string?, NOT NULL text initialised to string.Empty, DATETIME2(3) as DateTime, BIT as bool, DECIMAL(18,4) as decimal.",
    "Each entity carries a System.ComponentModel.DataAnnotations.Schema TableAttribute with the table name and Schema = \"{{schema}}\"; this is part of the .NET 10 framework, so no package is added. Dapper does not use the attribute.",
    "The Java IdClass key classes (ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) are translated as public nested classes with their key properties and value equality, kept inside their entity files with the same names. Dapper does not need them.",
    "The Java Integer primary-key fields become non-nullable int, since the key columns are NOT NULL.",
    "FindResult.jpql is translated to T-SQL over [{{schema}}].[ShopOrderLines]: the inner count(ol) becomes COUNT(*), which is equivalent because the key columns are NOT NULL; the derived table has the alias lc, as T-SQL requires.",
    "The FindResult method returns List<dynamic> from connection.Query(sql) with no parameters; the row columns are Lines and Orders as aliased. The projection class is named FindResultQueries to avoid a member named like its enclosing type.",
    "The SQL is written as a verbatim string literal with no parameters, so no parameter binding is needed.",
    "The query runs without an explicit transaction, and the default command timeout applies, as the caller specifies.",
    "Implicit usings System, System.Collections.Generic and System.Linq are supplied by the caller and are not repeated in the query file; System.Data and Dapper are added as using directives."
  ]
}
```