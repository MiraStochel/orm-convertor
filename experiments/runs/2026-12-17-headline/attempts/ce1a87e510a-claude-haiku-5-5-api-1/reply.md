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

FILE: FindCorrelatedExistsOverThreeColumns.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCorrelatedExistsOverThreeColumnsQueries
{
    private const string Sql = """
        SELECT ol.CompanyId,
               ol.OrderId,
               ol.LineNumber,
               ol.ProductId,
               ol.Description,
               ol.Quantity,
               ol.UnitPrice
        FROM {{schema}}.ShopOrderLines AS ol
        WHERE EXISTS (
            SELECT a.AllocationId
            FROM {{schema}}.ShopOrderLineAllocations AS a
            WHERE a.CompanyId = ol.CompanyId
              AND a.OrderId = ol.OrderId
              AND a.LineNumber = ol.LineNumber
        )
        """;

    public static List<ShopOrderLine> FindCorrelatedExistsOverThreeColumns(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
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
    "The {{schema}} placeholder is written literally in the [Table] attributes and in the SQL text; it is a plain identifier that needs no bracket quoting.",
    "Each entity carries a System.ComponentModel.DataAnnotations.Schema.TableAttribute with the schema placeholder, as a record of the input's table mapping; Dapper does not read it.",
    "Java Integer and int primary/mapped columns are translated to int; the nullable Java Integer ParentDepartmentId and the nullable Notes columns are int? and string?.",
    "Non-nullable Java String columns (Name, ProductName, Sku, Description) are string with a empty-string initializer to avoid nullable warnings; Java boolean maps to bool, BigDecimal to decimal, LocalDateTime to DateTime.",
    "The composite-key helper classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are translated as public nested classes of their entities with Equals and GetHashCode; Dapper does not use them.",
    "Property names are kept exactly as the Java field names, so Dapper's case-insensitive name mapping matches the selected column names.",
    "The JPQL query is translated to T-SQL as a WHERE EXISTS correlated subquery on the three columns CompanyId, OrderId and LineNumber, selecting the seven ShopOrderLines columns that ShopOrderLine maps.",
    "The query has no ORDER BY, since the order of rows is not compared; it is run with buffered Query and no parameters, so the method takes only the connection.",
    "The query class is named FindCorrelatedExistsOverThreeColumnsQueries because a C# member may not have the same name as its enclosing class; the method keeps the required name FindCorrelatedExistsOverThreeColumns.",
    "The SQL text is stored in a private const raw string literal, which requires C# 11 or later and is compatible with C# 14.",
    "No Dapper type handler or column alias is needed, because the SQL column names equal the entity property names."
  ]
}
```