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
    [Column("Name")]
    public string Name { get; set; } = null!;

    [Column("Notes")]
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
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

    [Column("PlacedAt")]
    public DateTime PlacedAt { get; set; }

    [Column("IsCancelled")]
    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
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

    [Column("Description")]
    public string Description { get; set; } = null!;

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice")]
    public decimal UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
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
    [Column("ProductName")]
    public string ProductName { get; set; } = null!;

    [Required]
    [Column("Sku")]
    public string Sku { get; set; } = null!;

    [Column("UnitPrice")]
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

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable<FindResultRow> FindResult(DbContext ctx)
    {
        return ctx.Database.SqlQueryRaw<FindResultRow>(
            "SELECT COUNT_BIG(*) AS [Lines], SUM(CAST([Quantity] AS bigint)) AS [Quantity] FROM [{{schema}}].[ShopOrderLines] WHERE [Quantity] > 5");
    }

    public sealed class FindResultRow
    {
        public long Lines { get; set; }

        public long? Quantity { get; set; }
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT COUNT_BIG(*) AS [Lines], SUM(CAST([Quantity] AS bigint)) AS [Quantity] FROM [{{schema}}].[ShopOrderLines] WHERE [Quantity] > 5;
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model); exact model version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java package Shop is kept as namespace Shop in every file.",
    "Entity classes keep the Java field names as public properties with public setters; the Java IdClass helper classes are not translated because composite keys are declared with [PrimaryKey] on the entity classes.",
    "Java Integer fields that are primary keys or non-nullable columns are mapped to int; the nullable column ParentDepartmentId is mapped to int?, and Notes columns are mapped to string?.",
    "Java LocalDateTime is mapped to DateTime (SQL Server datetime2) and Java boolean to bool (SQL Server bit).",
    "ShopCustomers.CustomerId is an IDENTITY column (GeneratedValue IDENTITY in the input); the other keys are not generated and are marked DatabaseGeneratedOption.None.",
    "Java nullable=false columns are mapped to non-nullable C# properties, with [Required] on string columns; all other columns are nullable.",
    "UnitPrice columns have no precision or scale in the input, so no column type is given and the provider default applies; the real precision is assumed to be compatible with decimal.",
    "String columns have no declared length or SQL type in the input, so no MaxLength or TypeName is given.",
    "FindResult is written as a raw SQL query through ctx.Database.SqlQueryRaw because a LINQ aggregate grouped over an empty set returns no row, while the JPQL aggregate without GROUP BY returns one row (count 0, sum null); the same SQL text is stored in FindResult.sql and embedded in FindResult.cs.",
    "The SQL aggregates use COUNT_BIG(*) and SUM(CAST(Quantity AS bigint)) so that Lines is long and Quantity is long? (null on an empty match), matching the JPQL result types Long and null.",
    "The method is named FindResult inside the static class FindResultQuery, because a member cannot have the name of its enclosing type.",
    "The projection class FindResultRow is nested in the static query class and is not an entity type, since only public classes of the entity files are registered.",
    "Table and schema names are given as {{schema}} placeholders in the table annotations and in the SQL text, as required.",
    "The SQL text is assumed to be read only from the C# string; the .sql file is a copy of it."
  ]
}
```