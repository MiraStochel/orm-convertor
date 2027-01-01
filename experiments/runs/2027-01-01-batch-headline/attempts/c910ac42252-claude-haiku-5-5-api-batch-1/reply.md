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

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable<ShopOrderLine> FindResult(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .Where(ol => ctx.Set<ShopProduct>()
                .Where(p => p.UnitPrice > 100m)
                .Select(p => p.ProductId)
                .Contains(ol.ProductId));
    }
}
```

REPORT:
```json
{
  "model": "Claude, large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The hbm.xml mapping is translated into data annotations in Shop.cs; all seven entity classes are public and registered by the caller. No class is marked Owned, ComplexType or NotMapped.",
    "Every table carries the schema placeholder {{schema}} in its [Table] annotation.",
    "The input classes have no navigation properties, so none are added; the foreign keys of the database are not mapped as relationships. The query needs no navigation.",
    "The virtual modifier is dropped from the properties because no lazy-loading proxies are used.",
    "Non-nullable string properties are initialised with null! and marked [Required] to match the NOT NULL columns and avoid nullable warnings.",
    "Composite keys use [PrimaryKey] on the class with the key property names, in the order of the hbm.xml composite-id.",
    "ShopCustomers.CustomerId is an identity column and is marked DatabaseGenerated Identity. The assigned keys (ShopProducts.ProductId, ShopDepartments.DepartmentId, ShopProductLinks.LinkId) are marked DatabaseGenerated None so EF Core does not expect identity values.",
    "Sku is VARCHAR(32), so its column type is set to varchar(32) with MaxLength(32); the other strings are NVARCHAR and use the default Unicode mapping with their lengths.",
    "DECIMAL(18,4) columns are mapped with TypeName decimal(18,4); PlacedAt DATETIME2(3) is mapped with TypeName datetime2(3).",
    "The HQL query is translated to LINQ: ShopOrderLines rows whose ProductId is contained in the ProductIds of ShopProducts with UnitPrice greater than 100. The subquery becomes a SQL IN (SELECT ...). ProductId is NOT NULL, so NULL semantics do not change the result.",
    "The literal 100 is written as 100m, a decimal, to match the decimal UnitPrice column in comparison.",
    "The query method returns IQueryable<ShopOrderLine>, so it returns whole tracked entities, as the HQL query does.",
    "Nothing was run, and no SqlQuery file is needed because the query is written in LINQ.",
    "The entity classes are all in one file, Shop.cs, which keeps the input file structure; the query class is FindResultQuery, and the method keeps the name FindResult."
  ]
}
```