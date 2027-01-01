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

FILE: FindResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = """
        SELECT p.ProductName AS ProductName, ol.Description AS Description
        FROM {{schema}}.ShopProducts AS p
        LEFT JOIN {{schema}}.ShopOrderLines AS ol
            ON ol.ProductId = p.ProductId
           AND p.ProductId IN (SELECT l.ProductId FROM {{schema}}.ShopOrderLines AS l WHERE l.Quantity > 5)
        """;

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The Java field types map as follows: Integer primary keys and non-null Integer columns become int; the nullable Integer column ParentDepartmentId becomes int?; the nullable String column Notes (ShopCustomer and ShopOrderLineAllocation) becomes string?; non-null String columns become string with an empty-string initializer; LocalDateTime becomes DateTime; BigDecimal becomes decimal; boolean becomes bool; int becomes int.",
    "The nullability of each column is taken from the JPA annotations (nullable = false, or an @Id field) and assumed to match the existing tables.",
    "Dapper maps columns to properties by name with its default settings. The property names equal the column names, so no column attributes are needed.",
    "The [Table] attributes come from System.ComponentModel.DataAnnotations.Schema, which is part of the .NET 10 shared framework and needs no package. Dapper does not read them; they only record the table mapping with the {{schema}} placeholder.",
    "The nested composite-key classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are translated as public nested classes with Equals and GetHashCode. Dapper does not use them.",
    "The ShopOrder, ShopOrderLine and ShopOrderLineAllocation key properties are typed int, not int?, because the Java key fields are part of a primary key.",
    "The JPQL query FindResult is translated to T-SQL with the same join condition and the same non-correlated IN subquery, placed in the ON clause as in the source. SQL Server accepts a subquery in a join condition.",
    "The table names are ShopProducts, ShopOrderLines in the schema {{schema}}, as the input gives them; the FROM and JOIN clauses use the aliases p and ol, and the subquery uses the alias l.",
    "The FindResult method returns List<dynamic> built from Query<dynamic>, and its columns are named ProductName and Description by the SQL aliases.",
    "ShopDepartment and ShopProductLink have no queries; they are translated only as entity classes.",
    "The SQL is written as a C# raw string literal with no interpolation, so the {{schema}} placeholder is replaced as plain text before compilation."
  ]
}
```