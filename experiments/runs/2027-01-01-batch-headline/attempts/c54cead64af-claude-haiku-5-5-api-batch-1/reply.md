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
    [Column("Name")]
    public string Name { get; set; } = null!;

    [Column("Notes")]
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey("CompanyId", "OrderId")]
public class ShopOrder
{
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("PlacedAt")]
    public DateTime PlacedAt { get; set; }

    [Column("IsCancelled")]
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey("CompanyId", "OrderId", "LineNumber")]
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
    [Column("Description")]
    public string Description { get; set; } = null!;

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice")]
    public decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey("CompanyId", "OrderId", "LineNumber", "AllocationId")]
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
    [Column("ProductName")]
    public string ProductName { get; set; } = null!;

    [Required]
    [Unicode(false)]
    [Column("Sku")]
    public string Sku { get; set; } = null!;

    [Column("UnitPrice")]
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
    public static IQueryable FindResult(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .Select(ol => new
            {
                LineNumber = ol.LineNumber,
                Volume = ol.Quantity > 10 ? "bulk" : ol.Quantity > 5 ? "several" : "single"
            });
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (model version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is written as [Table(..., Schema = \"{{schema}}\")]; the entity classes map the tables with the names given in the hbm.xml file.",
    "The hbm.xml mapping is translated into attributes only; the file itself is not reproduced, since the form admits only the CSharpEntity, CSharpQuery and SqlQuery roles.",
    "The virtual modifiers of the input properties are dropped, since no lazy-loading proxies are used.",
    "The non-nullable string properties are initialized with null! to silence nullable warnings; the required-ness is given by [Required], as in the source not-null=\"true\".",
    "ShopCustomer.CustomerId is an identity key (generator identity); ShopProduct, ShopDepartment and ShopProductLink keys are assigned and get DatabaseGenerated None; the composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are declared with [PrimaryKey] and are not generated.",
    "Sku (AnsiString in the source) is mapped with [Unicode(false)] so that comparisons use varchar; no length is assumed.",
    "No MaxLength or column TypeName is given: the source declares no lengths or precisions, so the SQL Server types of the existing tables are left to the database. The decimal properties therefore have no precision in the model; the query reads values only and is not affected.",
    "ParentDepartmentId is nullable (int?) as in the source.",
    "The HQL query FindResult is written in LINQ with a nested conditional expression, which EF Core translates into a nested CASE WHEN expression equivalent to the nested HQL case.",
    "FindResult returns a non-generic IQueryable whose elements are anonymous objects with the members LineNumber and Volume, as the caller's reading contract allows; no DTO class is added, so no extra public class is registered.",
    "The query class is named FindResultQuery, since a class and its method cannot share the name FindResult.",
    "No SqlQuery file is produced, because the query is written in LINQ rather than as raw SQL.",
    "Entity classes are placed in one file named Shop.cs, which carries the using directives for System, the DataAnnotations namespaces and Microsoft.EntityFrameworkCore.",
    "The row order of the result is not compared, so no ordering is added to the query.",
    "Entity classes are not marked NotMapped, Owned or ComplexType, so all seven of them are registered as entity types by the caller."
  ]
}
```