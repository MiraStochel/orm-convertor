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
    [Column("CustomerId")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public virtual int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name")]
    public virtual string Name { get; set; } = null!;

    [MaxLength(400)]
    [Column("Notes")]
    public virtual string? Notes { get; set; }
}

[Serializable]
[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    [PrimaryKey(nameof(CompanyId), nameof(OrderId))]
    [Column("CompanyId")]
    public virtual int CompanyId { get; set; }

    [Column("OrderId")]
    public virtual int OrderId { get; set; }

    [Column("CustomerId")]
    public virtual int CustomerId { get; set; }

    [Column("PlacedAt", TypeName = "datetime2(3)")]
    public virtual DateTime PlacedAt { get; set; }

    [Column("IsCancelled")]
    public virtual bool IsCancelled { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ShopOrder other)
        {
            return false;
        }

        return Equals(CompanyId, other.CompanyId)
            && Equals(OrderId, other.OrderId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId);
    }
}

[Serializable]
[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    [PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
    [Column("CompanyId")]
    public virtual int CompanyId { get; set; }

    [Column("OrderId")]
    public virtual int OrderId { get; set; }

    [Column("LineNumber")]
    public virtual int LineNumber { get; set; }

    [Column("ProductId")]
    public virtual int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("Description")]
    public virtual string Description { get; set; } = null!;

    [Column("Quantity")]
    public virtual int Quantity { get; set; }

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public virtual decimal UnitPrice { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ShopOrderLine other)
        {
            return false;
        }

        return Equals(CompanyId, other.CompanyId)
            && Equals(OrderId, other.OrderId)
            && Equals(LineNumber, other.LineNumber);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId, LineNumber);
    }
}

[Serializable]
[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    [PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
    [Column("CompanyId")]
    public virtual int CompanyId { get; set; }

    [Column("OrderId")]
    public virtual int OrderId { get; set; }

    [Column("LineNumber")]
    public virtual int LineNumber { get; set; }

    [Column("AllocationId")]
    public virtual int AllocationId { get; set; }

    [Column("AllocatedQuantity")]
    public virtual int AllocatedQuantity { get; set; }

    [MaxLength(400)]
    [Column("Notes")]
    public virtual string? Notes { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ShopOrderLineAllocation other)
        {
            return false;
        }

        return Equals(CompanyId, other.CompanyId)
            && Equals(OrderId, other.OrderId)
            && Equals(LineNumber, other.LineNumber)
            && Equals(AllocationId, other.AllocationId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
    }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [Column("ProductId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("ProductName")]
    public virtual string ProductName { get; set; } = null!;

    [Required]
    [Column("Sku", TypeName = "varchar(32)")]
    public virtual string Sku { get; set; } = null!;

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public virtual decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
    public virtual bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [Column("DepartmentId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public virtual int? ParentDepartmentId { get; set; }

    [ForeignKey(nameof(ParentDepartmentId))]
    public virtual ShopDepartment? Parent { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name")]
    public virtual string Name { get; set; } = null!;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    [Column("LinkId")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public virtual int LinkId { get; set; }

    [Column("FromProductId")]
    public virtual int FromProductId { get; set; }

    [Column("ToProductId")]
    public virtual int ToProductId { get; set; }
}
```

FILE: FindDepartmentParents.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentParents
{
    public static IQueryable FindDepartmentParents(DbContext ctx)
    {
        var departments = ctx.Set<ShopDepartment>();

        return from d in departments
               join p in departments on d.ParentDepartmentId equals p.DepartmentId
               select new
               {
                   DepartmentId = d.DepartmentId,
                   ParentName = p.Name
               };
    }
}
```

FILE: FindAverageByProduct.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAverageByProduct
{
    public static IQueryable FindAverageByProduct(DbContext ctx)
    {
        var lines = ctx.Set<ShopOrderLine>();

        return lines
            .GroupBy(ol => ol.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                AverageQuantity = g.Average(x => x.Quantity)
            });
    }
}
```

FILE: FindBulkQuantities.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBulkQuantities
{
    public static IQueryable FindBulkQuantities(DbContext ctx)
    {
        var products = ctx.Set<ShopProduct>();
        var lines = ctx.Set<ShopOrderLine>();

        return products.Select(p => new
        {
            ProductId = p.ProductId,
            BulkQuantity = lines
                .Where(ol => ol.ProductId == p.ProductId && ol.Quantity > 10)
                .Sum(ol => (long?)ol.Quantity)
        });
    }
}
```

FILE: FindBusyProducts.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindBusyProducts
{
    public static IQueryable FindBusyProducts(DbContext ctx)
    {
        var lines = ctx.Set<ShopOrderLine>();

        return lines
            .GroupBy(ol => ol.ProductId)
            .Where(g => g.Average(x => x.Quantity) > 5)
            .Select(g => new
            {
                ProductId = g.Key
            });
    }
}
```

FILE: FindCustomerLabels.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabels
{
    public static IQueryable FindCustomerLabels(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Select(c => new
            {
                CustomerId = c.CustomerId,
                Label = string.Concat(c.Name, " (", c.Notes, ")")
            });
    }
}
```

FILE: FindDepartmentsNotUnderTools.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDepartmentsNotUnderTools
{
    public static IQueryable FindDepartmentsNotUnderTools(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>()
            .Where(d => d.Parent!.Name != "Tools")
            .Select(d => new
            {
                DepartmentId = d.DepartmentId,
                Name = d.Name
            });
    }
}
```

FILE: FindParentSumByName.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByName
{
    public static IQueryable FindParentSumByName(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>()
            .GroupBy(d => d.Name)
            .Select(g => new
            {
                Name = g.Key,
                ParentSum = g.Sum(x => (long?)x.ParentDepartmentId)
            });
    }
}
```

REPORT:

```json
{
  "model": "Claude Sonnet 4.5 (Anthropic)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Composite keys are declared with [PrimaryKey(nameof(...), ...)] of Microsoft.EntityFrameworkCore, exactly as the task rules prescribe; no fluent configuration or DbContext is emitted.",
    "Every [Table] carries Schema = \"{{schema}}\" (the placeholder is left verbatim so the caller can substitute the real schema before compilation).",
    "NHibernate's implicit join for a to-one path expression (d.Parent.Name in the select list of FindDepartmentParents) is an INNER join, so the translation uses an explicit inner join on ParentDepartmentId = DepartmentId; departments with no parent are therefore not returned. (FindDepartmentsNotUnderTools is insensitive to this choice because Parent.Name <> 'Tools' is unknown for a missing parent, so it uses the navigation and a left/inner join alike exclude root departments.)",
    "HQL types avg over an integer column as Double while sum over an integer column as Long (Hibernate/NHibernate typing). The sums are therefore cast in the expression tree to (long?) so the projected CLR type is Int64/Int64? and the SQL is SUM(CAST(col AS bigint)), which is numerically identical to SUM(col) on SQL Server. Averages are written as plain LINQ Average over the int column, so the value follows SQL Server's AVG semantics for an integer argument (integer result, truncated), which is what the HQL query reads back as a Double.",
    "HQL concat(...) is assumed to be emitted as the SQL Server CONCAT function (NULL treated as the empty string). string.Concat is used in the EF translation for the same reason, since CONCAT is also the semantics-preserving translation of .NET's string.Concat, so a customer with NULL Notes yields 'Name ()'.",
    "Column store types are given explicitly where the DDL differs from the EF Core defaults: decimal(18,4) for UnitPrice, datetime2(3) for PlacedAt, varchar(32) for Sku; MaxLength is set from the DDL lengths (100/200/400) and [Required] on the NOT NULL string columns.",
    "ShopDepartment.Parent is mapped as a self-referencing navigation whose foreign key is the existing scalar property ParentDepartmentId (one property, one column), mirroring the hbm where both mapped the same column.",
    "ShopProductLink.FromProductId/ToProductId and ShopOrder.CustomerId are kept as plain scalar properties, as in the hbm mapping, so no relationships are created for them.",
    "The input's 'virtual' modifiers and the Equals/GetHashCode overrides are kept unchanged; they do not affect the EF Core model or the queries.",
    "The non-nullable string properties are given '= null!;' initializers so that the file compiles cleanly with nullable reference types enabled; this does not change the mapping.",
    "Query methods return the non-generic IQueryable (allowed for projections) so that the anonymous-type projections can be returned without naming a type; the anonymous-type members carry exactly the HQL select-list alias names.",
    "No raw SQL files were needed: every query is translated in LINQ, so no .sql file is produced."
  ]
}
```