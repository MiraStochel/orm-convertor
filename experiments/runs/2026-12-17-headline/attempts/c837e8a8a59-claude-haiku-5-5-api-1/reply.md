FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    [Key]
    [Column(Order = 0)]
    public int CompanyId { get; set; }

    [Key]
    [Column(Order = 1)]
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
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    [Key]
    [Column(Order = 0)]
    public int CompanyId { get; set; }

    [Key]
    [Column(Order = 1)]
    public int OrderId { get; set; }

    [Key]
    [Column(Order = 2)]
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
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    [Key]
    [Column(Order = 0)]
    public int CompanyId { get; set; }

    [Key]
    [Column(Order = 1)]
    public int OrderId { get; set; }

    [Key]
    [Column(Order = 2)]
    public int LineNumber { get; set; }

    [Key]
    [Column(Order = 3)]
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
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string Sku { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    public int LinkId { get; set; }

    public int FromProductId { get; set; }

    public int ToProductId { get; set; }
}
```

FILE: FindCaseNestedInAnElseInAProjection.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCaseNestedInAnElseInAProjectionQuery
{
    private const string Sql = """
        SELECT ol.[LineNumber] AS LineNumber,
               CASE WHEN ol.[Quantity] > 10 THEN 'bulk'
                    ELSE CASE WHEN ol.[Quantity] > 5 THEN 'several' ELSE 'single' END
               END AS Volume
        FROM [{{schema}}].[ShopOrderLines] AS ol
        """;

    public static List<dynamic> FindCaseNestedInAnElseInAProjection(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Dapper maps result columns to properties by name, so no Column attributes are needed; every property name equals its column name.",
    "The Java entity classes are translated to C# classes with the same names; the Java private fields become public auto-properties.",
    "Each entity carries a Table attribute from System.ComponentModel.DataAnnotations.Schema with Schema = \"{{schema}}\"; the Key attributes (with Column(Order) for composite keys) mirror the Java @Id annotations and are not used by Dapper.",
    "Java @GeneratedValue(IDENTITY) on ShopCustomer has no Dapper effect; the translation does not insert or generate keys.",
    "Java Integer is translated to int for the primary-key and NOT NULL columns, which the schema defines as NOT NULL; ParentDepartmentId is int? and Notes columns are string?.",
    "Java String for NOT NULL columns is string initialized to string.Empty to satisfy nullable reference types; nullable columns are string?.",
    "Java BigDecimal maps to decimal (DECIMAL(18,4)); LocalDateTime maps to DateTime (DATETIME2(3)); boolean maps to bool (BIT).",
    "The nested Java id classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are translated to public nested classes with the same names, with Equals and GetHashCode overrides; they are not used by any query. Java Serializable has no C# counterpart in the translation.",
    "The JPQL query is translated to T-SQL reading [{{schema}}].[ShopOrderLines] with the alias ol; it has no WHERE clause and returns one row per order line.",
    "The JPQL nested case is translated to a nested T-SQL CASE expression with the same branch order: Quantity > 10 gives 'bulk', otherwise Quantity > 5 gives 'several', otherwise 'single'.",
    "The class holding the query method is named FindCaseNestedInAnElseInAProjectionQuery, because C# does not allow a member to have the same name as its enclosing type; the public static method keeps the name FindCaseNestedInAnElseInAProjection.",
    "The query method takes only the IDbConnection parameter, because the source query has no parameters; it returns List<dynamic> via Query<dynamic>(...).ToList().",
    "The query file uses only the using directives System.Data and Dapper, since System.Linq and System.Collections.Generic are supplied implicitly by the caller.",
    "The entity files use System.ComponentModel.DataAnnotations and System.ComponentModel.DataAnnotations.Schema, which belong to the shared framework and need no package.",
    "The SQL is written with the {{schema}} placeholder in the table name, as required, and bracketed identifiers are used for all names.",
    "The row order of the query result is not compared, so the query has no ORDER BY clause."
  ]
}
```