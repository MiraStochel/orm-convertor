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

FILE: FindCastInAConcatenation.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCastInAConcatenationQuery
{
    public static IQueryable FindCastInAConcatenation(DbContext ctx)
    {
        return ctx.Set<ShopProduct>()
            .Where(p => (int)p.UnitPrice > 100)
            .Select(p => new
            {
                ProductId = p.ProductId,
                Label = "#" + p.ProductId.ToString() + " " + p.ProductName
            });
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes keep the names of the input; the virtual modifiers were dropped because EF Core needs no proxies for this task.",
    "Non-nullable string properties are initialised with null! to avoid nullable warnings; NOT NULL columns are expressed with [Required] and [MaxLength].",
    "Key kinds follow the database and the mapping: ShopCustomers.CustomerId is identity; ShopProducts, ShopDepartments and ShopProductLinks keys are assigned (DatabaseGeneratedOption.None); composite keys have no generated values.",
    "Composite keys use [PrimaryKey] with string names, not nameof, because a class-level attribute cannot see the members of its class.",
    "Column types follow the DDL: Sku is varchar(32), UnitPrice is decimal(18,4) and PlacedAt is datetime2(3).",
    "No navigation properties are added and no relationships are configured, because no query navigates them; the foreign keys in the database are left as they are and are not mapped.",
    "All entity classes are in one file, Shop.cs, in the namespace Shop, and carry their own using directives.",
    "The query uses LINQ, so no SqlQuery file is produced. Its class is named FindCastInAConcatenationQuery and its method returns the non-generic IQueryable of an anonymous type with the members ProductId and Label.",
    "HQL cast(UnitPrice as int) truncates in SQL Server, and the C# (int) cast is translated to CAST(... AS int), which truncates the same way.",
    "The HQL string cast of ProductId and the concat are both translated to string concatenation with ToString(); the text of the result is the same.",
    "The input's DateTime and bool fields keep their CLR types; the database types match them, so no value conversion is needed.",
    "The HQL file is translated as one query only; the source query is not run, and the rows are compared by the caller."
  ]
}
```