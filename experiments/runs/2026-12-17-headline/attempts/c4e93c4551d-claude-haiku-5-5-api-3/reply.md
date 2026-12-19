FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(400)]
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    [Column(TypeName = "datetime2(3)")]
    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LineNumber { get; set; }

    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    public string Description { get; set; } = string.Empty;

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LineNumber { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int AllocationId { get; set; }

    public int AllocatedQuantity { get; set; }

    [MaxLength(400)]
    public string? Notes { get; set; }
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,4)")]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    [Required]
    [MaxLength(100)]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LinkId { get; set; }

    public int FromProductId { get; set; }

    public int ToProductId { get; set; }
}
```

FILE: FindWindowAggregate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindWindowAggregateQuery
{
    private const string Sql = """
        SELECT a.ProductId, a.LineNumber, a.UnitPrice, a.AveragePrice
        FROM (
            SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.UnitPrice AS UnitPrice,
                   CAST(AVG(ol.UnitPrice) OVER (PARTITION BY ol.ProductId) AS DECIMAL(38,6)) AS AveragePrice
            FROM [{{schema}}].[ShopOrderLines] ol
        ) a
        WHERE a.UnitPrice > a.AveragePrice
        """;

    public static IQueryable FindWindowAggregate(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindWindowAggregateRow>(Sql);
    }

    public sealed class FindWindowAggregateRow
    {
        public int ProductId { get; set; }

        public int LineNumber { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal AveragePrice { get; set; }
    }
}
```

FILE: FindWindowAggregate.sql | SqlQuery
```sql
SELECT a.ProductId, a.LineNumber, a.UnitPrice, a.AveragePrice
FROM (
    SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.UnitPrice AS UnitPrice,
           CAST(AVG(ol.UnitPrice) OVER (PARTITION BY ol.ProductId) AS DECIMAL(38,6)) AS AveragePrice
    FROM [{{schema}}].[ShopOrderLines] ol
) a
WHERE a.UnitPrice > a.AveragePrice
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The Java entities declare no relationships, so the entity classes have no navigation properties; the foreign keys of the schema are not mapped and no query needs them.",
    "The nested Java id classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are replaced by [PrimaryKey] composite keys on the entity classes; they are not mapped as types of their own.",
    "Only ShopCustomers.CustomerId is an identity column; every other key property is marked DatabaseGenerated None so EF Core does not assume identity for integer keys.",
    "Column types are stated explicitly where the SQL type matters: decimal(18,4) for prices, datetime2(3) for PlacedAt, varchar(32) for Sku; nvarchar lengths come from MaxLength.",
    "Java primitive fields (int, boolean) map to non-nullable C# int and bool; Java String fields that are nullable in the table map to string?; the Java Integer fields that are NULL-able in the table (ParentDepartmentId) map to int?.",
    "Java's required (nullable = false) columns are marked [Required] on string properties; the table itself is not altered.",
    "The JPQL CTE is rewritten as an equivalent derived table, because SQL Server does not accept a WITH clause inside a subquery, which EF Core uses when the caller composes further operators on the raw query.",
    "Window functions cannot be expressed in EF Core LINQ, so the query is an SqlQueryRaw call with the SQL embedded as a constant; the SQL text is also given as the SqlQuery file.",
    "The projection row class FindWindowAggregateRow is nested inside the static query class so that no extra public top-level class is added to the query file; it is an unmapped keyless type and is not registered as an entity.",
    "The method's declared return type is IQueryable, as the specification requires for a projection; the object returned is an IQueryable<FindWindowAggregateRow>.",
    "The cast to BigDecimal(38,6) is translated to CAST(... AS DECIMAL(38,6)); AVG over DECIMAL(18,4) is evaluated by SQL Server in the same way as the Hibernate-generated SQL.",
    "The schema placeholder {{schema}} is written in every table annotation and in the SQL text, as required; the input's own schema annotations are replaced by it.",
    "The entity namespace is Shop, taken from the Java package, and the file-scoped form is used everywhere.",
    "The entity files contain only the entity classes as public types; the query files contain only the static query class and its nested row class."
  ]
}
```