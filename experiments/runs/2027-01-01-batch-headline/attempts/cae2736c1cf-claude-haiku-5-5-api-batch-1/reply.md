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

FILE: FindResultQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = @"
SELECT o.CompanyId AS CompanyId,
       o.OrderId AS OrderId,
       DATEADD(day, 30, o.PlacedAt) AS DueAt,
       DATEDIFF(hour, CAST('2025-01-01T00:00:00' AS datetime2(7)), o.PlacedAt) AS HoursFromNewYear
FROM [{{schema}}].[ShopOrders] AS o
WHERE DATEDIFF(day, o.PlacedAt, CAST('2025-03-01T00:00:00' AS datetime2(7))) > 0";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every entity is a plain class with get/set properties named after the Java fields; Java Integer primary-key and non-null columns map to int, nullable Integer (ParentDepartmentId) to int?, nullable String (Notes) to string?, non-null String to string initialised with string.Empty, boolean to bool, BigDecimal to decimal, LocalDateTime to DateTime, int to int.",
    "The precision and scale of the decimal columns UnitPrice are not stated in the input; decimal is used without further constraints.",
    "The columns PlacedAt and the computed DueAt are assumed to be datetime2(7) in SQL Server, so DATEADD and DATEDIFF return datetime2 and int values read as DateTime and int.",
    "The Java @Table annotations are translated as System.ComponentModel.DataAnnotations.Schema.TableAttribute with Schema = \"{{schema}}\". Dapper does not use this attribute for mapping; it is kept as metadata only.",
    "The Java composite-key helper classes (ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) are not mapped by Dapper. They are translated as public nested classes with the same names, the same key properties and value equality, so their names are preserved.",
    "Properties of the entity classes are not marked with [Key] or [Column]; Dapper maps by property name to column name, and all names in the input are identical to their column names.",
    "HQL timestampadd(day, 30, x) is translated to DATEADD(day, 30, x), and timestampdiff(unit, a, b) is translated to DATEDIFF(unit, a, b), which is how Hibernate renders these functions for SQL Server. DATEDIFF counts crossed unit boundaries, as Hibernate's SQL Server rendering does; the result is the same as the source query under this assumption.",
    "The JDBC timestamp literals {ts '...'} are translated as CAST('...T...' AS datetime2(7)), an unambiguous ISO 8601 form that does not depend on the DATEFORMAT or language of the session.",
    "The query class is named FindResultQuery, and its method is named FindResult, following the spelling of the source query. The method returns List<dynamic> built with ToList() from Query<dynamic>, so each row carries the columns CompanyId, OrderId, DueAt and HoursFromNewYear under their SQL aliases.",
    "The SQL table names are written in brackets with the schema placeholder, as [{{schema}}].[TableName], so that the placeholder is replaced with the real schema and the names are quoted safely.",
    "The FindResult query takes no parameters other than the connection, so no anonymous parameter object is passed to Dapper.",
    "The entity files carry only the using directive they need (System.ComponentModel.DataAnnotations.Schema); the query file carries System.Data and Dapper. System, System.Collections.Generic and System.Linq come from the implicit usings supplied by the caller."
  ]
}
```