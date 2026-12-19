FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; }

    [MaxLength(400)]
    public string? Notes { get; set; }
}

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
    public string Description { get; set; }

    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }
}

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

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; }

    [Required]
    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; }

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; }
}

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

FILE: FindAggregateOverTheWholeResultRow.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[NotMapped]
public class FindAggregateOverTheWholeResultRow
{
    public int Lines { get; set; }

    public int? Quantity { get; set; }
}
```

FILE: FindAggregateOverTheWholeResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAggregateOverTheWholeResultQuery
{
    public static IQueryable FindAggregateOverTheWholeResult(DbContext ctx)
    {
        const string sql = """
            SELECT COUNT(*) AS Lines, SUM(ol.Quantity) AS Quantity
            FROM [{{schema}}].[ShopOrderLines] AS ol
            WHERE ol.Quantity > 5
            """;

        return ctx.Database.SqlQueryRaw<FindAggregateOverTheWholeResultRow>(sql);
    }
}
```

FILE: FindAggregateOverTheWholeResult.sql | SqlQuery
```sql
SELECT COUNT(*) AS Lines, SUM(ol.Quantity) AS Quantity
FROM [{{schema}}].[ShopOrderLines] AS ol
WHERE ol.Quantity > 5
```

REPORT:

```json
{
  "model": "Claude, Anthropic model (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The aggregate query is written as SQL through Database.SqlQueryRaw<T> rather than LINQ, because a LINQ GroupBy(_ => 1) returns zero rows on an empty match set, whereas the source aggregate always returns one row (Lines = 0, Quantity = NULL).",
    "Quantity is typed int? because SUM over an empty set yields NULL; Lines is int because COUNT(*) is never NULL.",
    "The projection class FindAggregateOverTheWholeResultRow is marked [NotMapped] so the caller does not register it as an entity type; it lives in its own entity file.",
    "The query class is named FindAggregateOverTheWholeResultQuery because a member cannot share the name of its enclosing type; the method keeps the source query name FindAggregateOverTheWholeResult.",
    "The method returns the non-generic IQueryable, as the shape for projections allows, since the row type is a class and the caller reads fields by name.",
    "The SQL text appears both in the SqlQuery file and as a constant in the C# query file; the schema placeholder is written inside the C# raw string literal and bracketed as [{{schema}}].[ShopOrderLines].",
    "The entity classes carry no navigation properties, so the foreign keys of the database are not modelled; no query in this translation needs them.",
    "Only ShopCustomers.CustomerId is an identity column (DatabaseGenerated Identity); all other key columns are declared DatabaseGenerated None, because the tables define them without IDENTITY.",
    "Composite keys use the [PrimaryKey] class attribute with nameof of the key properties, in the key order of the table constraints; no [Key] attribute is combined with it.",
    "Column type names are set explicitly for datetime2(3), decimal(18,4) and varchar(32) so that writes by the caller keep the database types; reads are unaffected.",
    "Non-nullable string properties without initialisers, as in the input, produce nullable-reference warnings (CS8618) but no errors; they were kept unchanged.",
    "The input file Shop.cs is kept as one entity file containing all its classes, with the namespace Shop as declared in the input.",
    "Requires Entity Framework Core 8 or later for SqlQueryRaw with an unmapped result type; version 10.0.10 satisfies this."
  ]
}
```