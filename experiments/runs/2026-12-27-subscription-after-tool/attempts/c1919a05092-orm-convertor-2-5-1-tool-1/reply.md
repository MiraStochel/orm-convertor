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
    public ShopDepartment? parent { get; set; }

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

FILE: FindProductLineDescriptionsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductLineDescriptionsQuery
{
public static IQueryable FindProductLineDescriptions(DbContext ctx)
{
    return ctx.Set<ShopProduct>()
        .Where(p => p.UnitPrice > 20)
        .Select(p => new { ProductId = p.ProductId, ProductName = p.ProductName, Descriptions = ctx.Set<ShopOrderLine>().Where(ol => ol.ProductId == p.ProductId && ol.Quantity > 2).GroupBy(ol => 1).Select(g => string.Join("; ", g.OrderBy(ol => ol.LineNumber).Select(ol => ol.Description))).Max() });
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

FILE: FindCustomersByLabelQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomersByLabelQuery
{
public static IQueryable FindCustomersByLabel(DbContext ctx)
{
    return ctx.Set<ShopCustomer>()
        .Where(c => (c.Notes == null ? null : c.Name + " " + c.Notes).Contains("e"))
        .Select(c => new { CustomerId = c.CustomerId, Name = c.Name });
}
}
```

FILE: FindAllocationNotesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAllocationNotesQuery
{
public static IQueryable<FindAllocationNotesRow> FindAllocationNotes(DbContext ctx)
{
    return ctx.Database.SqlQuery<FindAllocationNotesRow>(
        $"""
        SELECT a.CompanyId AS CompanyId, a.OrderId AS OrderId, a.LineNumber AS LineNumber, STRING_AGG(a.Notes, '; ') WITHIN GROUP (ORDER BY a.AllocationId ASC) AS Notes
        FROM {{schema}}.ShopOrderLineAllocations AS a
        GROUP BY a.CompanyId, a.OrderId, a.LineNumber
        """);
}

public sealed class FindAllocationNotesRow
{
    public int? CompanyId { get; set; }
    public int? OrderId { get; set; }
    public int? LineNumber { get; set; }
    public string? Notes { get; set; }
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT a.CompanyId AS CompanyId, a.OrderId AS OrderId, a.LineNumber AS LineNumber, STRING_AGG(a.Notes, '; ') WITHIN GROUP (ORDER BY a.AllocationId ASC) AS Notes
FROM {{schema}}.ShopOrderLineAllocations AS a
GROUP BY a.CompanyId, a.OrderId, a.LineNumber
```

FILE: FindProductsAtOrAboveLinkSumQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsAtOrAboveLinkSumQuery
{
public static IQueryable FindProductsAtOrAboveLinkSum(DbContext ctx)
{
    return ctx.Set<ShopProduct>()
        .Where(p => p.ProductId >= ctx.Set<ShopProductLink>().Where(l => l.FromProductId == p.ProductId).GroupBy(l => 1).Select(g => (int?)g.Sum(l => l.LinkId)).Max())
        .Select(p => new { ProductId = p.ProductId });
}
}
```

FILE: FindDisplayNamesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDisplayNamesQuery
{
public static IQueryable FindDisplayNames(DbContext ctx)
{
    return ctx.Set<ShopCustomer>()
        .Select(c => new { CustomerId = c.CustomerId, DisplayName = ((c.Notes == null ? null : c.Name + " (" + c.Notes + ")") ?? c.Name) });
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
    "Supplied (ShopCustomer.CustomerId): Database type Integer supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.CustomerId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.Name): Database type VarChar supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.Name): Length 100 supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.Notes): Database type VarChar supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.Notes): Length 400 supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.Notes): Nullability (NULL) supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopOrderLine.CompanyId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.CompanyId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.OrderId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.OrderId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.LineNumber): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.LineNumber): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.ProductId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.Description): Database type VarChar supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.Description): Length 200 supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.Quantity): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.UnitPrice): Database type Decimal supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.UnitPrice): Precision and scale (18, 4) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.CompanyId): Assigned generation supplied by the database catalog: 'CompanyId' of '{{schema}}.ShopOrderLines' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ShopOrderLine.OrderId): Assigned generation supplied by the database catalog: 'OrderId' of '{{schema}}.ShopOrderLines' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ShopOrderLine.LineNumber): Assigned generation supplied by the database catalog: 'LineNumber' of '{{schema}}.ShopOrderLines' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ShopOrderLineAllocation.CompanyId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.CompanyId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.OrderId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.OrderId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.LineNumber): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.LineNumber): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.AllocationId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.AllocationId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.AllocatedQuantity): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.Notes): Database type VarChar supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.Notes): Length 400 supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.Notes): Nullability (NULL) supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.CompanyId): Assigned generation supplied by the database catalog: 'CompanyId' of '{{schema}}.ShopOrderLineAllocations' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ShopOrderLineAllocation.OrderId): Assigned generation supplied by the database catalog: 'OrderId' of '{{schema}}.ShopOrderLineAllocations' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ShopOrderLineAllocation.LineNumber): Assigned generation supplied by the database catalog: 'LineNumber' of '{{schema}}.ShopOrderLineAllocations' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ShopOrderLineAllocation.AllocationId): Assigned generation supplied by the database catalog: 'AllocationId' of '{{schema}}.ShopOrderLineAllocations' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ShopProduct.ProductId): Database type Integer supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.ProductId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.ProductName): Database type VarChar supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.ProductName): Length 100 supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.Sku): Database type VarChar supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.Sku): Length 32 supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.UnitPrice): Database type Decimal supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.UnitPrice): Precision and scale (18, 4) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.IsDiscontinued): Database type Boolean supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.ProductId): Assigned generation supplied by the database catalog: 'ProductId' of '{{schema}}.ShopProducts' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ShopDepartment.DepartmentId): Database type Integer supplied by the database catalog from '{{schema}}.ShopDepartments'.",
    "Supplied (ShopDepartment.DepartmentId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopDepartments'.",
    "Supplied (ShopDepartment.ParentDepartmentId): Database type Integer supplied by the database catalog from '{{schema}}.ShopDepartments'.",
    "Supplied (ShopDepartment.ParentDepartmentId): Nullability (NULL) supplied by the database catalog from '{{schema}}.ShopDepartments'.",
    "Supplied (ShopDepartment.Name): Database type VarChar supplied by the database catalog from '{{schema}}.ShopDepartments'.",
    "Supplied (ShopDepartment.Name): Length 100 supplied by the database catalog from '{{schema}}.ShopDepartments'.",
    "Supplied (ShopDepartment.DepartmentId): Assigned generation supplied by the database catalog: 'DepartmentId' of '{{schema}}.ShopDepartments' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ShopProductLink.LinkId): Database type Integer supplied by the database catalog from '{{schema}}.ShopProductLinks'.",
    "Supplied (ShopProductLink.LinkId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProductLinks'.",
    "Supplied (ShopProductLink.FromProductId): Database type Integer supplied by the database catalog from '{{schema}}.ShopProductLinks'.",
    "Supplied (ShopProductLink.ToProductId): Database type Integer supplied by the database catalog from '{{schema}}.ShopProductLinks'.",
    "Supplied (ShopProductLink.LinkId): Assigned generation supplied by the database catalog: 'LinkId' of '{{schema}}.ShopProductLinks' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Incompleteness (ShopOrderLine): The catalog states the foreign key FK_ShopOrderLines_ShopProducts towards 'ShopProduct', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (ShopOrderLineAllocation): The catalog states the foreign key FK_ShopOrderLineAllocations_ShopOrderLines towards 'ShopOrderLine', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (ShopProductLink): The catalog states the foreign key FK_ShopProductLinks_From towards 'ShopProduct', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (ShopProductLink): The catalog states the foreign key FK_ShopProductLinks_To towards 'ShopProduct', but the entity has no navigation property of that type; the relation is not generated.",
    "Loss (ShopCustomer.CustomerId, artifact CSharpEntity): EF Core pins an IDENTITY column only through the fluent UseIdentityColumn, which the artifact does not use; the key is generated on add and the provider's default strategy makes the column IDENTITY, but a model-level UseHiLo() or UseKeySequences() would change that (decision 187).",
    "Fallback (query FindAllocationNotes, unit FindAllocationNotes.jpql, artifact CSharpQuery): string.Join over 'a.Notes', which is not a value of text known to hold no NULL, takes a NULL as the empty string in EF Core 10, where STRING_AGG leaves it out, so the whole query was written in the native SQL of SqlServer2022 and handed to DatabaseFacade.SqlQuery and DbSet.FromSql; the artifact is bound to that dialect."
  ]
}
```
