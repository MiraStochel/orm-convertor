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
    public virtual int CustomerId { get; set; }

    [Required]
    public virtual string Name { get; set; } = null!;

    public virtual string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int OrderId { get; set; }

    public virtual int CustomerId { get; set; }

    public virtual DateTime PlacedAt { get; set; }

    public virtual bool IsCancelled { get; set; }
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
    public virtual int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int LineNumber { get; set; }

    public virtual int ProductId { get; set; }

    [Required]
    public virtual string Description { get; set; } = null!;

    public virtual int Quantity { get; set; }

    [Column(TypeName = "decimal(19,5)")]
    public virtual decimal UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int LineNumber { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int AllocationId { get; set; }

    public virtual int AllocatedQuantity { get; set; }

    public virtual string? Notes { get; set; }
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
    public virtual int ProductId { get; set; }

    [Required]
    public virtual string ProductName { get; set; } = null!;

    [Required]
    [Column(TypeName = "varchar(255)")]
    public virtual string Sku { get; set; } = null!;

    [Column(TypeName = "decimal(19,5)")]
    public virtual decimal UnitPrice { get; set; }

    public virtual bool IsDiscontinued { get; set; }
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
    public virtual int DepartmentId { get; set; }

    public virtual int? ParentDepartmentId { get; set; }

    [Required]
    public virtual string Name { get; set; } = null!;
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
    public virtual int LinkId { get; set; }

    public virtual int FromProductId { get; set; }

    public virtual int ToProductId { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public sealed class Row
    {
        public int LineNumber { get; set; }

        public string Volume { get; set; } = null!;
    }

    public static IQueryable<FindResultQuery.Row> FindResult(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .Select(ol => new FindResultQuery.Row
            {
                LineNumber = ol.LineNumber,
                Volume = ol.Quantity > 10
                    ? "bulk"
                    : ol.Quantity > 5
                        ? "several"
                        : "single"
            });
    }
}
```

REPORT:

```json
{
  "model": "Claude, large language model by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes are mapped to the tables named in the mapping file, in the schema {{schema}}, with the property names as column names, since the mapping gives identical names.",
    "ShopCustomer uses an identity key (generator identity); ShopProduct, ShopDepartment and ShopProductLink use assigned keys, and all composite-key properties are assigned, so they are marked DatabaseGenerated None.",
    "Composite keys are declared with the PrimaryKey attribute in the order of the mapping's composite-id key-property elements.",
    "Non-nullable string properties are marked Required and initialized with null! to avoid nullable-reference warnings; nullable strings (Notes) and the nullable int (ParentDepartmentId) follow the mapping's nullable columns.",
    "Sku is mapped as AnsiString in NHibernate, so it is given the column type varchar(255), assuming NHibernate's default length of 255; the real length is unknown. No query reads or compares Sku.",
    "UnitPrice decimal columns are given the type decimal(19,5), the NHibernate default for Decimal. Other string columns keep the Entity Framework Core default (nvarchar), and DateTime keeps the Entity Framework Core default mapping rather than NHibernate's datetime; these differences affect only schema and parameter typing, not the rows read.",
    "The query is written in LINQ, so no SqlQuery file is needed.",
    "The static class is named FindResultQuery because a member cannot carry the name of its enclosing type; the method keeps the name FindResult.",
    "The projection uses a public sealed nested class Row (members LineNumber and Volume) instead of an anonymous type, so the method has a typed IQueryable return; it is nested so that it is not a top-level public class of the query file.",
    "The HQL nested case expression is translated to nested conditional expressions, which Entity Framework Core turns into a CASE expression with the same 'bulk', 'several' and 'single' results; the ELSE branch covers the remaining rows, as in the HQL.",
    "No navigation properties or relationships are added, because the input declares none and the join-free query does not need them.",
    "The virtual keyword is kept on the properties although no proxies are used; it has no effect on the mapping."
  ]
}
```