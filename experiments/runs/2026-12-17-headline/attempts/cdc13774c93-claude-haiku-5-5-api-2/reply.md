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
    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name")]
    public string Name { get; set; } = null!;

    [MaxLength(400)]
    [Column("Notes")]
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey("CompanyId", "OrderId")]
public class ShopOrder
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("PlacedAt", TypeName = "datetime2(3)")]
    public DateTime PlacedAt { get; set; }

    [Column("IsCancelled")]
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
[PrimaryKey("CompanyId", "OrderId", "LineNumber")]
public class ShopOrderLine
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("Description")]
    public string Description { get; set; } = null!;

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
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
[PrimaryKey("CompanyId", "OrderId", "LineNumber", "AllocationId")]
public class ShopOrderLineAllocation
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("AllocationId")]
    public int AllocationId { get; set; }

    [Column("AllocatedQuantity")]
    public int AllocatedQuantity { get; set; }

    [MaxLength(400)]
    [Column("Notes")]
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
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("ProductName")]
    public string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    [Column("Sku", TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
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
    [Column("DepartmentId")]
    public int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public int? ParentDepartmentId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name")]
    public string Name { get; set; } = null!;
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
    [Column("LinkId")]
    public int LinkId { get; set; }

    [Column("FromProductId")]
    public int FromProductId { get; set; }

    [Column("ToProductId")]
    public int ToProductId { get; set; }
}
```

FILE: CustomerLabel.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[NotMapped]
public class CustomerLabel
{
    public int CustomerId { get; set; }

    public string Label { get; set; } = null!;
}
```

FILE: FindConcatenationOverANullableColumn.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindConcatenationOverANullableColumnQueries
{
    private const string Sql =
        "SELECT c.[CustomerId] AS [CustomerId], CONCAT(c.[Name], N' (', c.[Notes], N')') AS [Label] " +
        "FROM [{{schema}}].[ShopCustomers] AS c";

    public static IQueryable<CustomerLabel> FindConcatenationOverANullableColumn(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<CustomerLabel>(Sql);
    }
}
```

FILE: FindConcatenationOverANullableColumn.sql | SqlQuery
```sql
SELECT c.[CustomerId] AS [CustomerId], CONCAT(c.[Name], N' (', c.[Notes], N')') AS [Label]
FROM [{{schema}}].[ShopCustomers] AS c
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPQL concat(c.Name, ' (', c.Notes, ')') is assumed to be rendered by Hibernate 7 on SQL Server as T-SQL CONCAT, which treats NULL as an empty string; a NULL Notes therefore yields 'Name ()'. The translation uses CONCAT to match this. If Hibernate instead rendered a plain + chain, Label would be NULL for such rows and the SQL would need to change.",
    "The query is written as raw SQL through Database.SqlQueryRaw<CustomerLabel>, because a LINQ string concatenation in EF Core would not reliably reproduce the CONCAT null behaviour. CustomerLabel is an unmapped class marked [NotMapped], so the caller does not register it as an entity type.",
    "The method is named FindConcatenationOverANullableColumn and sits in a class named FindConcatenationOverANullableColumnQueries, because a C# member cannot share the name of its enclosing type.",
    "The query has no WHERE clause, so it returns every row of ShopCustomers, as the JPQL does.",
    "Relationships (foreign keys) are mapped as scalar columns only, without navigation properties, since the query does not need them and the task asks for attribute-only mapping.",
    "Composite primary keys are declared with [PrimaryKey] on the class, and their members carry no [Key] attribute. Only ShopCustomer has an identity column; the other key columns are declared DatabaseGenerated.None because the table definitions have no identity on them.",
    "Java Integer and boolean fields declared as NOT NULL map to non-nullable int and bool. Nullable columns map to nullable C# types or string?.",
    "Explicit column type names are given where the SQL Server type is not the EF Core default: decimal(18,4), datetime2(3) and varchar(32).",
    "Java private fields are translated as public auto-properties with the same names, since the task asks for properties to keep their names.",
    "The Java nested classes CustomerOrderId, OrderLineId and OrderLineAllocationId are not translated, because [PrimaryKey] replaces the @IdClass mechanism.",
    "The schema placeholder {{schema}} is written in every table annotation and in the SQL text, as the rules require.",
    "The query has not been run. The translation is based only on the given definitions."
  ]
}
```