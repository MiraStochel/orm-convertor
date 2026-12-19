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
[PrimaryKey("CompanyId", "OrderId")]
public class ShopOrder
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    [Column(TypeName = "datetime2(3)")]
    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey("CompanyId", "OrderId", "LineNumber")]
public class ShopOrderLine
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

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
[PrimaryKey("CompanyId", "OrderId", "LineNumber", "AllocationId")]
public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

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
```

FILE: FindPaginationWithBoundCounts.cs | CSharpQuery
```csharp
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindPaginationWithBoundCountsQueries
{
    private const string Sql = "SELECT * FROM [{{schema}}].[ShopOrderLines] AS ol ORDER BY ol.LineNumber ASC OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY";

    public static IQueryable<ShopOrderLine> FindPaginationWithBoundCounts(DbContext ctx, int skip, int take)
    {
        return ctx.Set<ShopOrderLine>().FromSqlRaw(Sql, new SqlParameter("skip", skip), new SqlParameter("take", take));
    }
}
```

FILE: FindPaginationWithBoundCounts.sql | SqlQuery
```sql
SELECT * FROM [{{schema}}].[ShopOrderLines] AS ol ORDER BY ol.LineNumber ASC OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model); exact version not provided to me by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All seven entity classes of Shop.cs are translated into one entity file named Shop.cs, which keeps the input file name. Every class is mapped with [Table] and Schema = \"{{schema}}\".",
    "Composite keys use the class-level [PrimaryKey] attribute with string property names, because nameof cannot refer to instance members in a class-level attribute.",
    "ShopCustomers.CustomerId is an IDENTITY column and is marked DatabaseGenerated Identity. The other integer keys are not identity in the schema and are marked DatabaseGenerated None.",
    "Decimal columns are mapped with TypeName decimal(18,4), datetime2(3) with TypeName datetime2(3), and Sku with TypeName varchar(32), so the mapped column types match the tables.",
    "Length attributes follow the NVARCHAR and VARCHAR lengths. NOT NULL text properties are [Required] and use the null-forgiving initializer = null! to avoid nullable warnings. Nullable text and integer columns use nullable C# types.",
    "No navigation properties and no foreign-key configuration are added, because the input declares none and the foreign keys already exist in the database.",
    "The query class cannot be named FindPaginationWithBoundCounts because a member may not share the name of its enclosing type, so the static class is named FindPaginationWithBoundCountsQueries. The public method keeps the name FindPaginationWithBoundCounts.",
    "The query is written with FromSqlRaw and the same SQL text as the source, with the schema bracketed as [{{schema}}]. The parameters are passed as Microsoft.Data.SqlClient.SqlParameter objects named skip and take, which match @skip and @take. This keeps the same ORDER BY and OFFSET/FETCH semantics as the source.",
    "The source orders only by LineNumber, which is not unique across CompanyId and OrderId. Rows that tie on LineNumber have no defined order in SQL Server, so the order of tied rows is not guaranteed to match between the source and the translation. No secondary ordering is added, to keep the same rows and order as the source.",
    "The entity file carries its own using directives (System, the two DataAnnotations namespaces and Microsoft.EntityFrameworkCore for PrimaryKey). The query file carries Microsoft.Data.SqlClient and Microsoft.EntityFrameworkCore. Entities, query file and SQL file are in namespace Shop.",
    "No class in the entity file is marked Owned, ComplexType or NotMapped, and none derives from an Entity Framework type, so the caller registers all seven entity classes."
  ]
}
```