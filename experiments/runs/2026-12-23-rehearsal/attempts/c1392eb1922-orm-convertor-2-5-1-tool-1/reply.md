FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [Column("CustomerId", TypeName="int")]
    public required int CustomerId { get; set; }

    [Column("Name", TypeName="nvarchar")]
    [MaxLength(100)]
    public required string Name { get; set; }

    [Column("Notes", TypeName="nvarchar")]
    [MaxLength(400)]
    public string? Notes { get; set; }

}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    [Column("CompanyId", TypeName="int")]
    public required int CompanyId { get; set; }

    [Column("OrderId", TypeName="int")]
    public required int OrderId { get; set; }

    [Column("CustomerId", TypeName="int")]
    public required int CustomerId { get; set; }

    [Column("PlacedAt", TypeName="datetime2")]
    [Precision(3)]
    public required DateTime PlacedAt { get; set; }

    [Column("IsCancelled", TypeName="bit")]
    public required bool IsCancelled { get; set; }

}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    [Column("CompanyId", TypeName="int")]
    public required int CompanyId { get; set; }

    [Column("OrderId", TypeName="int")]
    public required int OrderId { get; set; }

    [Column("LineNumber", TypeName="int")]
    public required int LineNumber { get; set; }

    [Column("ProductId", TypeName="int")]
    public required int ProductId { get; set; }

    [Column("Description", TypeName="nvarchar")]
    [MaxLength(200)]
    public required string Description { get; set; }

    [Column("Quantity", TypeName="int")]
    public required int Quantity { get; set; }

    [Column("UnitPrice", TypeName="decimal")]
    [Precision(18, 4)]
    public required decimal UnitPrice { get; set; }

}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    [Column("CompanyId", TypeName="int")]
    public required int CompanyId { get; set; }

    [Column("OrderId", TypeName="int")]
    public required int OrderId { get; set; }

    [Column("LineNumber", TypeName="int")]
    public required int LineNumber { get; set; }

    [Column("AllocationId", TypeName="int")]
    public required int AllocationId { get; set; }

    [Column("AllocatedQuantity", TypeName="int")]
    public required int AllocatedQuantity { get; set; }

    [Column("Notes", TypeName="nvarchar")]
    [MaxLength(400)]
    public string? Notes { get; set; }

}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [Column("ProductId", TypeName="int")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required int ProductId { get; set; }

    [Column("ProductName", TypeName="nvarchar")]
    [MaxLength(100)]
    public required string ProductName { get; set; }

    [Column("Sku", TypeName="varchar")]
    [MaxLength(32)]
    public required string Sku { get; set; }

    [Column("UnitPrice", TypeName="decimal")]
    [Precision(18, 4)]
    public required decimal UnitPrice { get; set; }

    [Column("IsDiscontinued", TypeName="bit")]
    public required bool IsDiscontinued { get; set; }

}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
namespace Shop;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [Column("DepartmentId", TypeName="int")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required int DepartmentId { get; set; }

    [Column("ParentDepartmentId", TypeName="int")]
    public int? ParentDepartmentId { get; set; }

    [Column("Name", TypeName="nvarchar")]
    [MaxLength(100)]
    public required string Name { get; set; }

    [ForeignKey("ParentDepartmentId")]
    public ShopDepartment? Parent { get; set; }

}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    [Column("LinkId", TypeName="int")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required int LinkId { get; set; }

    [Column("FromProductId", TypeName="int")]
    public required int FromProductId { get; set; }

    [Column("ToProductId", TypeName="int")]
    public required int ToProductId { get; set; }

}
```

FILE: FindDepartmentParentsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentParentsQuery
{
public static IQueryable FindDepartmentParents(DbContext ctx)
{
    return ctx.Set<ShopDepartment>()
        .Join(ctx.Set<ShopDepartment>(), d => d.ParentDepartmentId, d_Parent => d_Parent.DepartmentId, (d, d_Parent) => new { d, d_Parent })
        .Select(t => new { DepartmentId = t.d.DepartmentId, ParentName = t.d_Parent.Name });
}
}
```

FILE: FindAverageByProductQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAverageByProductQuery
{
public static IQueryable FindAverageByProduct(DbContext ctx)
{
    return ctx.Set<ShopOrderLine>()
        .GroupBy(ol => ol.ProductId)
        .Select(g => new { ProductId = g.Key, AverageQuantity = (int)g.Average(ol => ol.Quantity) });
}
}
```

FILE: FindBulkQuantitiesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBulkQuantitiesQuery
{
public static IQueryable FindBulkQuantities(DbContext ctx)
{
    return ctx.Set<ShopProduct>()
        .Select(p => new { ProductId = p.ProductId, BulkQuantity = ctx.Set<ShopOrderLine>().Where(ol => ol.ProductId == p.ProductId && ol.Quantity > 10).GroupBy(ol => 1).Select(g => (int?)g.Sum(ol => ol.Quantity)).Max() });
}
}
```

FILE: FindBusyProductsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBusyProductsQuery
{
public static IQueryable FindBusyProducts(DbContext ctx)
{
    return ctx.Set<ShopOrderLine>()
        .GroupBy(ol => ol.ProductId)
        .Where(g => (int)g.Average(ol => ol.Quantity) > 5)
        .Select(g => new { ProductId = g.Key });
}
}
```

FILE: FindCustomerLabelsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabelsQuery
{
public static IQueryable FindCustomerLabels(DbContext ctx)
{
    return ctx.Set<ShopCustomer>()
        .Select(c => new { CustomerId = c.CustomerId, Label = (c.Notes == null ? null : c.Name + " (" + c.Notes + ")") });
}
}
```

FILE: FindDepartmentsNotUnderToolsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentsNotUnderToolsQuery
{
public static IQueryable FindDepartmentsNotUnderTools(DbContext ctx)
{
    return ctx.Set<ShopDepartment>()
        .Join(ctx.Set<ShopDepartment>(), d => d.ParentDepartmentId, d_Parent => d_Parent.DepartmentId, (d, d_Parent) => new { d, d_Parent })
        .Where(t => t.d_Parent.Name != "Tools")
        .Select(t => new { DepartmentId = t.d.DepartmentId, Name = t.d.Name });
}
}
```

FILE: FindLinesAtOrAboveAverageQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindLinesAtOrAboveAverageQuery
{
public static IQueryable FindLinesAtOrAboveAverage(DbContext ctx)
{
    return ctx.Set<ShopOrderLine>()
        .Where(ol => ol.Quantity >= (int?)ctx.Set<ShopOrderLine>().Average(x => x.Quantity))
        .Select(ol => new { LineNumber = ol.LineNumber, Quantity = ol.Quantity });
}
}
```

FILE: FindParentSumByNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByNameQuery
{
public static IQueryable FindParentSumByName(DbContext ctx)
{
    return ctx.Set<ShopDepartment>()
        .GroupBy(d => d.Name)
        .Select(g => new { Name = g.Key, ParentSum = (g.Count(d => d.ParentDepartmentId != null) > 0 ? (int?)g.Sum(d => d.ParentDepartmentId) : null) });
}
}
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Loss (ShopOrder, unit Shop.cs, artifact CSharp): The annotation [Serializable] on the class 'ShopOrder' is not read: the source framework carries no mapping in the class, so the reading takes its structure alone and what the annotation states is dropped.",
    "Loss (ShopOrderLine, unit Shop.cs, artifact CSharp): The annotation [Serializable] on the class 'ShopOrderLine' is not read: the source framework carries no mapping in the class, so the reading takes its structure alone and what the annotation states is dropped.",
    "Loss (ShopOrderLineAllocation, unit Shop.cs, artifact CSharp): The annotation [Serializable] on the class 'ShopOrderLineAllocation' is not read: the source framework carries no mapping in the class, so the reading takes its structure alone and what the annotation states is dropped.",
    "Supplied (ShopCustomer.CustomerId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.Name): Length 100 supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.Notes): Length 400 supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.Notes): Nullability (NULL) supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopOrder.CompanyId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.OrderId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.PlacedAt): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrderLine.CompanyId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.OrderId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.LineNumber): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.Description): Length 200 supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLineAllocation.CompanyId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.OrderId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.LineNumber): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.AllocationId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.Notes): Length 400 supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.Notes): Nullability (NULL) supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopProduct.ProductId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.ProductName): Length 100 supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.Sku): Length 32 supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopDepartment.DepartmentId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopDepartments'.",
    "Supplied (ShopDepartment.ParentDepartmentId): Nullability (NULL) supplied by the database catalog from '{{schema}}.ShopDepartments'.",
    "Supplied (ShopDepartment.Name): Length 100 supplied by the database catalog from '{{schema}}.ShopDepartments'.",
    "Supplied (ShopProductLink.LinkId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProductLinks'.",
    "Incompleteness (ShopOrder): The catalog states the foreign key FK_ShopOrders_ShopCustomers towards 'ShopCustomer', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (ShopOrderLine): The catalog states the foreign key FK_ShopOrderLines_ShopOrders towards 'ShopOrder', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (ShopOrderLine): The catalog states the foreign key FK_ShopOrderLines_ShopProducts towards 'ShopProduct', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (ShopOrderLineAllocation): The catalog states the foreign key FK_ShopOrderLineAllocations_ShopOrderLines towards 'ShopOrderLine', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (ShopProductLink): The catalog states the foreign key FK_ShopProductLinks_From towards 'ShopProduct', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (ShopProductLink): The catalog states the foreign key FK_ShopProductLinks_To towards 'ShopProduct', but the entity has no navigation property of that type; the relation is not generated.",
    "Loss (ShopCustomer.CustomerId, artifact CSharpEntity): EF Core pins an IDENTITY column only through the fluent UseIdentityColumn, which the artifact does not use; the key is generated on add and the provider's default strategy makes the column IDENTITY, but a model-level UseHiLo() or UseKeySequences() would change that (decision 187)."
  ]
}
```
