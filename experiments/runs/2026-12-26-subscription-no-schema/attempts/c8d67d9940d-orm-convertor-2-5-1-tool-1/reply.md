FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [Column("CustomerId")]
    public required int CustomerId { get; set; }

    [Column("Name")]
    public required string Name { get; set; }

    [Column("Notes")]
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
    [Column("CompanyId")]
    public required int CompanyId { get; set; }

    [Column("OrderId")]
    public required int OrderId { get; set; }

    [Column("LineNumber")]
    public required int LineNumber { get; set; }

    [Column("ProductId")]
    public required int ProductId { get; set; }

    [Column("Description")]
    public required string Description { get; set; }

    [Column("Quantity")]
    public required int Quantity { get; set; }

    [Column("UnitPrice")]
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
    [Column("CompanyId")]
    public required int CompanyId { get; set; }

    [Column("OrderId")]
    public required int OrderId { get; set; }

    [Column("LineNumber")]
    public required int LineNumber { get; set; }

    [Column("AllocationId")]
    public required int AllocationId { get; set; }

    [Column("AllocatedQuantity")]
    public required int AllocatedQuantity { get; set; }

    [Column("Notes")]
    public string? Notes { get; set; }

}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [Column("ProductId")]
    public required int ProductId { get; set; }

    [Column("ProductName")]
    public required string ProductName { get; set; }

    [Column("Sku")]
    public required string Sku { get; set; }

    [Column("UnitPrice")]
    public required decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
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
    [Column("DepartmentId")]
    public required int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public int? ParentDepartmentId { get; set; }

    [Column("Name")]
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
    [Column("LinkId")]
    public required int LinkId { get; set; }

    [Column("FromProductId")]
    public required int FromProductId { get; set; }

    [Column("ToProductId")]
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
  "contextUsed": [],
  "assumptions": [
    "Incompleteness: No database connection is configured, so the catalog cannot supply the facts the target could express; missing facts fall back to conventions (decision 015).",
    "Loss (ShopCustomer.CustomerId, artifact CSharpEntity): EF Core pins an IDENTITY column only through the fluent UseIdentityColumn, which the artifact does not use; the key is generated on add and the provider's default strategy makes the column IDENTITY, but a model-level UseHiLo() or UseKeySequences() would change that (decision 187).",
    "Convention (ShopProduct.ProductId, artifact CSharpEntity): No generation strategy was stated; EF Core generates the value of a single-property integer or Guid key on its own, which is a convention of the target, not a fact of the source.",
    "Convention (ShopDepartment.DepartmentId, artifact CSharpEntity): No generation strategy was stated; EF Core generates the value of a single-property integer or Guid key on its own, which is a convention of the target, not a fact of the source.",
    "Convention (ShopProductLink.LinkId, artifact CSharpEntity): No generation strategy was stated; EF Core generates the value of a single-property integer or Guid key on its own, which is a convention of the target, not a fact of the source.",
    "Fallback (query FindAllocationNotes, unit FindAllocationNotes.jpql, artifact CSharpQuery): string.Join over 'a.Notes', which is not a value of text known to hold no NULL, takes a NULL as the empty string in EF Core 10, where STRING_AGG leaves it out, so the whole query was written in the native SQL of SqlServer2022 and handed to DatabaseFacade.SqlQuery and DbSet.FromSql; the artifact is bound to that dialect."
  ]
}
```
