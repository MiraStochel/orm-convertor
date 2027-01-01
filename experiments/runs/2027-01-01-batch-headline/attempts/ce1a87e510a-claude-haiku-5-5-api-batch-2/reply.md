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

    public sealed record CustomerOrderId
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }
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

    public sealed record OrderLineId
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int LineNumber { get; set; }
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

    public sealed record OrderLineAllocationId
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int LineNumber { get; set; }

        public int AllocationId { get; set; }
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
            SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId], ol.[Description], ol.[Quantity], ol.[UnitPrice]
            FROM {{schema}}.ShopOrderLines AS ol
            WHERE EXISTS (
                SELECT a.[AllocationId]
                FROM {{schema}}.ShopOrderLineAllocations AS a
                WHERE a.[CompanyId] = ol.[CompanyId]
                  AND a.[OrderId] = ol.[OrderId]
                  AND a.[LineNumber] = ol.[LineNumber])
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (by Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every Java class becomes one C# entity file; the nested key classes CustomerOrderId, OrderLineId and OrderLineAllocationId become nested public sealed records of their entity, since Dapper needs no composite-key type.",
    "Each entity carries a System.ComponentModel.DataAnnotations.Schema Table attribute with the table name and Schema = \"{{schema}}\"; Dapper does not read it. Column attributes are omitted because property names equal column names.",
    "Java int/Integer without nullable=false maps to int? only for ShopDepartment.ParentDepartmentId; all other Integer columns are primary keys or not-null columns and map to int.",
    "Notes (ShopCustomer and ShopOrderLineAllocation) is nullable and maps to string?; not-null String columns map to string initialized to string.Empty.",
    "boolean maps to bool, LocalDateTime to DateTime, BigDecimal to decimal, and the SQL column types are assumed to be compatible with these.",
    "The JPQL entity select of ShopOrderLine is translated to a SELECT of its seven columns from {{schema}}.ShopOrderLines, filtered by a correlated EXISTS on {{schema}}.ShopOrderLineAllocations over CompanyId, OrderId and LineNumber.",
    "The schema placeholder is written unbracketed as {{schema}}. followed by bracketed table and column names only where needed, as in the query's column list; the table names are written as ShopOrderLines and ShopOrderLineAllocations.",
    "The query method has no parameters beyond the connection, because the source query declares none; its class is named FindResultQuery to avoid clashing with the method name.",
    "Rows are returned as a List<ShopOrderLine> using Dapper's default property mapping by column name, with no type handler or type map; the row order is not specified, as the caller does not compare it.",
    "The query is unbuffered-free default Query<T> with buffered reading, and no transaction or command timeout is set in the method; the caller supplies the connection settings."
  ]
}
```