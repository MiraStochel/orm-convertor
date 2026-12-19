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

    public sealed class CustomerOrderId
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

    public sealed class OrderLineId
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

    public sealed class OrderLineAllocationId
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

FILE: FindGroupingOverAGroupedResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindGroupingOverAGroupedResultQuery
{
    private const string Sql = """
        SELECT lc.Lines AS Lines, COUNT(*) AS Orders
        FROM (
            SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
            FROM [{{schema}}].[ShopOrderLines] AS ol
            GROUP BY ol.CompanyId, ol.OrderId
        ) AS lc
        WHERE lc.CompanyId > 1
        GROUP BY lc.Lines
        """;

    public static List<dynamic> FindGroupingOverAGroupedResult(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql, new { }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Integer primary-key columns and Integer columns declared nullable=false are mapped to int; nullable Integer columns (ParentDepartmentId, Notes) to int? and string? respectively; LocalDateTime to DateTime; boolean to bool; BigDecimal to decimal; int to int.",
    "Non-nullable String properties are initialised to string.Empty so that nullable reference types produce no warning; nullable String properties are typed string?.",
    "Every entity class carries a System.ComponentModel.DataAnnotations.Schema.TableAttribute with the table name and Schema = \"{{schema}}\", mirroring the input's @Table annotations; the attribute is part of the .NET shared framework, so no package is added.",
    "Column names in the input equal the Java field names, so entity properties carry no column attributes; Dapper maps them by name.",
    "The composite-key classes nested in ShopOrder, ShopOrderLine and ShopOrderLineAllocation are translated as nested public sealed classes with the same key properties and equality members; Dapper does not use them.",
    "The JPQL subquery in the FROM clause is translated as a T-SQL derived table with the alias lc; its column aliases CompanyId, OrderId and Lines are kept.",
    "count(ol) is translated as COUNT(*); ShopOrderLines has a non-null composite primary key, so both give the same count.",
    "The table name in SQL is written as [{{schema}}].[ShopOrderLines], assuming the substituted schema is a plain identifier that is valid inside square brackets.",
    "COUNT returns int in SQL Server, so the Lines and Orders columns arrive as int values in the dynamic rows, whereas Hibernate returns Long for count; the values are equal, only the CLR type differs.",
    "The method runs with new { } as its parameter object because the query has no parameters; the rows are returned as List<dynamic> with the columns Lines and Orders, in no guaranteed order, as the caller does not compare order.",
    "The class holding the query method is named FindGroupingOverAGroupedResultQuery, since the method name is FindGroupingOverAGroupedResult and the spec asks for one public static class holding it.",
    "The inner query's grouping is on CompanyId and OrderId exactly as in the JPQL, and the outer WHERE filters on the subquery's CompanyId column, as in the source."
  ]
}
```