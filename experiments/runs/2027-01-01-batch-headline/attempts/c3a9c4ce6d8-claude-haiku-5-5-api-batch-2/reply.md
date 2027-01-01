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
    public string Name { get; set; } = null!;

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
    public string Description { get; set; } = null!;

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
    public string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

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
    public string Name { get; set; } = null!;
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

[NotMapped]
public class FindResultRow
{
    public int Lines { get; set; }

    public int? Quantity { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = "SELECT COUNT(*) AS Lines, SUM(ol.Quantity) AS Quantity FROM [{{schema}}].[ShopOrderLines] AS ol WHERE ol.Quantity > 5";

    public static IQueryable FindResult(DbContext ctx)
        => ctx.Database.SqlQueryRaw<FindResultRow>(Sql);
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT COUNT(*) AS Lines, SUM(ol.Quantity) AS Quantity
FROM [{{schema}}].[ShopOrderLines] AS ol
WHERE ol.Quantity > 5
```

REPORT:

```json
{
  "model": "Claude, a large language model made by Anthropic (exact version not stated to me by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindResult is written as SQL through SqlQueryRaw, not LINQ, so that the source's aggregate behaviour is kept: one row always, with Quantity NULL when no line has Quantity > 5. A LINQ GroupBy translation could return zero rows in that case.",
    "Quantity is typed int? in FindResultRow because SUM over an empty set is NULL in SQL Server; Lines is int because COUNT(*) is int.",
    "FindResultRow is a public class in Shop.cs marked [NotMapped], so the caller does not register it as an entity type, and SqlQueryRaw uses it as an unmapped result type.",
    "The query class is named FindResultQuery, because a static class cannot contain a member with its own name (CS0542). The method keeps the name FindResult and returns the non-generic IQueryable, as the projection rule requires.",
    "The SQL text is embedded as a private constant in FindResult.cs and also given as FindResult.sql; the SQL file uses bracketed identifiers [{{schema}}].[ShopOrderLines], which is equivalent to the source's unbracketed form.",
    "Entity classes have no navigation properties, so no relationships are mapped and no shadow foreign-key properties are created; the foreign keys exist only in the database.",
    "Composite keys use [PrimaryKey] on the class with nameof arguments, as the rules require; their key columns are marked DatabaseGenerated None, so EF Core does not treat them as identity columns.",
    "Single-column keys of ShopCustomers use IDENTITY (DatabaseGenerated Identity); the keys of ShopProducts, ShopDepartments and ShopProductLinks are non-identity (DatabaseGenerated None), matching the table definitions.",
    "Column types are set explicitly to match the database: decimal(18,4) for prices, datetime2(3) for PlacedAt, varchar(32) for Sku (with MaxLength 32), and nvarchar lengths through MaxLength.",
    "Non-nullable reference properties are initialised with null! to avoid nullable warnings; their names and types are otherwise unchanged.",
    "The {{schema}} placeholder is written in every Table attribute and in the SQL text, as the rules require; it is not written anywhere else.",
    "The entity and query files are written with the namespace Shop, as the input states."
  ]
}
```