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

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("PlacedAt", TypeName = "datetime2(3)")]
    public DateTime PlacedAt { get; set; }

    [Column("IsCancelled")]
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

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

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [Column("AllocationId")]
    public int AllocationId { get; set; }

    [Column("AllocatedQuantity")]
    public int AllocatedQuantity { get; set; }

    [MaxLength(400)]
    [Column("Notes")]
    public string? Notes { get; set; }
}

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

FILE: FindResultQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable FindResult(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .Select(ol => new
            {
                LineNumber = ol.LineNumber,
                Volume = ol.Quantity > 10
                    ? "bulk"
                    : (ol.Quantity > 5 ? "several" : "single")
            });
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model made by Anthropic (exact version not confirmed)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input's NHibernate mapping is translated to data annotations; one entity file Shop.cs carries all seven entity classes, and the caller registers each of them.",
    "Entity classes have no navigation properties, because the spec allows only attributes and the query does not need relationships; the foreign keys in the database are left unmapped in the model.",
    "The four single-column keys with generator 'assigned' (ProductId, DepartmentId, LinkId) are marked DatabaseGeneratedOption.None, because EF Core would otherwise treat an int key as identity. ShopCustomer.CustomerId is Identity, as in the input.",
    "Composite keys use the class-level [PrimaryKey] attribute with the key properties in the order of the input's composite-id.",
    "decimal properties carry TypeName decimal(18,4) and PlacedAt carries datetime2(3), so the mapped column types match the tables; Sku carries varchar(32) so that it is not mapped to nvarchar.",
    "string properties with NOT NULL columns are marked [Required] and given a MaxLength equal to the column length; nullable string and int columns are nullable in the entity.",
    "The non-nullable string properties are initialised with null! to avoid nullable-reference warnings; this is not a change of mapping.",
    "Virtual modifiers of the input are dropped, since no lazy-loading proxies are used.",
    "FindResult returns the non-generic IQueryable, because an anonymous type cannot be named in a generic return type and no DTO class is placed in a query file; each element is an anonymous object with members LineNumber and Volume, in that order.",
    "The HQL nested case is translated to a nested conditional, which EF Core translates to a SQL CASE expression that yields the same values 'bulk', 'several' and 'single'.",
    "No SqlQuery file is needed, because the only query is written in LINQ.",
    "The query class is named FindResultQuery, because a method cannot share its name with the enclosing class in C#."
  ]
}
```