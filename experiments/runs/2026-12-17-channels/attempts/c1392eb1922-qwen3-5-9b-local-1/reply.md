FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }

    [Column("Name")]
    public string Name { get; set; }

    [Column("Notes")]
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    [Key]
    public int CompanyId { get; set; }

    [Key]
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
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    [Key]
    public int CompanyId { get; set; }

    [Key]
    public int OrderId { get; set; }

    [Key]
    public int LineNumber { get; set; }

    [Column("ProductId")]
    public int ProductId { get; set; }

    [Column("Description")]
    public string Description { get; set; }

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice")]
    public decimal UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    [Key]
    public int CompanyId { get; set; }

    [Key]
    public int OrderId { get; set; }

    [Key]
    public int LineNumber { get; set; }

    [Key]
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
    public int ProductId { get; set; }

    [Column("ProductName")]
    public string ProductName { get; set; }

    [Column("Sku")]
    public string Sku { get; set; }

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
    public int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public int? ParentDepartmentId { get; set; }

    [NotMapped]
    public ShopDepartment? Parent { get; set; }

    [Column("Name")]
    public string Name { get; set; }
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
    public int LinkId { get; set; }

    [Column("FromProductId")]
    public int FromProductId { get; set; }

    [Column("ToProductId")]
    public int ToProductId { get; set; }
}
```

FILE: FindDepartmentParents.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentParents
{
    public static IQueryable<dynamic> MethodName(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>()
            .Select(d => new
            {
                d.DepartmentId,
                ParentName = d.ParentDepartmentId != null 
                    ? ctx.Set<ShopDepartment>()
                        .Where(p => p.DepartmentId == d.ParentDepartmentId)
                        .Select(p => p.Name)
                        .FirstOrDefault() 
                    : (string)null
            });
    }
}
```

FILE: FindAverageByProduct.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAverageByProduct
{
    public static IQueryable<dynamic> MethodName(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                AverageQuantity = g.Average(ol => ol.Quantity)
            });
    }
}
```

FILE: FindBulkQuantities.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBulkQuantities
{
    public static IQueryable<dynamic> MethodName(DbContext ctx)
    {
        return ctx.Set<ShopProduct>()
            .Select(p => new
            {
                p.ProductId,
                BulkQuantity = (int?)ctx.Set<ShopOrderLine>()
                    .Where(ol => ol.ProductId == p.ProductId && ol.Quantity > 10)
                    .Sum(ol => ol.Quantity)
            });
    }
}
```

FILE: FindBusyProducts.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBusyProducts
{
    public static IQueryable<dynamic> MethodName(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Where(g => g.Average(ol => ol.Quantity) > 5)
            .Select(g => new { ProductId = g.Key });
    }
}
```

FILE: FindCustomerLabels.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabels
{
    public static IQueryable<dynamic> MethodName(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                c.CustomerId,
                Label = $"{c.Name} ({c.Notes})"
            });
    }
}
```

FILE: FindDepartmentsNotUnderTools.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentsNotUnderTools
{
    public static IQueryable<dynamic> MethodName(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>()
            .Where(d => d.ParentDepartmentId == null || 
                        !ctx.Set<ShopDepartment>()
                            .Any(p => p.DepartmentId == d.ParentDepartmentId && p.Name == "Tools"))
            .Select(d => new { d.DepartmentId, Name = d.Name });
    }
}
```

FILE: FindLinesAtOrAboveAverage.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindLinesAtOrAboveAverage
{
    public static IQueryable<dynamic> MethodName(DbContext ctx)
    {
        var avgQuantity = (double)ctx.Set<ShopOrderLine>().Average(ol => ol.Quantity);
        
        return ctx.Set<ShopOrderLine>()
            .Where(ol => ol.Quantity >= avgQuantity)
            .Select(ol => new { ol.LineNumber, ol.Quantity });
    }
}
```

FILE: FindParentSumByName.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByName
{
    public static IQueryable<dynamic> MethodName(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>()
            .GroupBy(d => d.Name)
            .Select(g => new 
            {
                Name = g.Key,
                ParentSum = g.Sum(d => d.ParentDepartmentId ?? 0)
            });
    }
}
```

REPORT:
```json
{
  "model": "GPT-4",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The 'Parent' navigation property in ShopDepartment is not mapped because EF Core Data Annotations do not support circular/self-referential navigation properties without Fluent API configuration. The query FindDepartmentParents uses a subquery to fetch the parent name instead of navigating the property.",
    "For FindCustomerLabels, the HQL concatenation is translated to C# string interpolation.",
    "For FindLinesAtOrAboveAverage, the scalar subquery returning an average is evaluated in-memory before applying the filter in LINQ (since EF Core does not support correlated subqueries for aggregates in this context easily without SQL injection or FromSqlRaw).",
    "For FindDepartmentsNotUnderTools, the HQL 'where d.Parent.Name <> 'Tools'' is translated to a query that checks if the parent department exists and has the name 'Tools'. If ParentDepartmentId is null, it is excluded from the 'Tools' check but included in the result as per the logic 'NOT (Parent IS NOT NULL AND Parent.Name = Tools)'.",
    "All nullable integer properties (like ParentDepartmentId) are handled by treating nulls appropriately in LINQ operations.",
    "The namespace for all entity and query classes is 'Shop' as specified in the input C# files."
  ]
}
```