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

FILE: FindDateArithmetic.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindDateArithmeticQuery
{
    public static List<dynamic> FindDateArithmetic(IDbConnection connection)
    {
        const string sql = """
            SELECT o.CompanyId AS CompanyId,
                   o.OrderId AS OrderId,
                   DATEADD(day, 30, o.PlacedAt) AS DueAt,
                   DATEDIFF(hour, CAST('2025-01-01T00:00:00' AS datetime2), o.PlacedAt) AS HoursFromNewYear
            FROM {{schema}}.ShopOrders AS o
            WHERE DATEDIFF(day, o.PlacedAt, CAST('2025-03-01T00:00:00' AS datetime2)) > 0
            """;

        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic), exact version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Hibernate's timestampadd and timestampdiff on SQL Server are rendered as DATEADD and DATEDIFF, so the translated SQL uses those functions with the same argument order and unit names.",
    "T-SQL DATEDIFF counts datepart boundaries, as Hibernate's SQL Server rendering does; the translation keeps that behaviour rather than computing elapsed time.",
    "PlacedAt is stored as datetime2, which is the usual SQL Server type for LocalDateTime; the two timestamp literals are written as CAST('...T00:00:00' AS datetime2) so their type and parsing do not depend on session settings.",
    "The query has no parameters, so FindDateArithmetic takes only the IDbConnection, as the task specifies.",
    "The query returns List<dynamic> built from connection.Query(sql) with no type argument, so the rows carry the columns CompanyId, OrderId, DueAt and HoursFromNewYear under the aliases in the SQL.",
    "The query class is named FindDateArithmeticQuery because C# does not allow a member to have the same name as its enclosing type.",
    "Java Integer primary-key columns are mapped to int; Java Integer columns that are not primary keys and may be null are mapped to int? (ShopDepartment.ParentDepartmentId) or are non-nullable where the input marks them nullable=false; the Java-only nullable string Notes columns are mapped to string?.",
    "Non-nullable string properties are initialised to string.Empty to satisfy nullable reference types without warnings.",
    "The Java IdClass key classes are translated as public nested classes inside their entities, with value equality through Equals and GetHashCode. They are not static, since C# static classes cannot hold instance members.",
    "The [Table] attribute from System.ComponentModel.DataAnnotations.Schema carries the schema {{schema}} for each entity. Dapper does not use it, and column names match the property names, so no [Column] attributes are needed.",
    "The entity classes include every column of each Java entity, and the Java column names are used as property names as the task requires.",
    "The SQL refers to the table as {{schema}}.ShopOrders, since the query was written against the ShopOrder entity."
  ]
}
```