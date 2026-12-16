FILE: Shop.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key] public int CustomerId { get; set; }
    [MaxLength(100)] public string Name { get; set; } = null!;
    [MaxLength(400)] public string? Notes { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    [MaxLength(200)] public string Description { get; set; } = null!;
    public int Quantity { get; set; }
    [Precision(18, 4)] public decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    [MaxLength(400)] public string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.None)] public int ProductId { get; set; }
    [MaxLength(100)] public string ProductName { get; set; } = null!;
    [Column(TypeName = "varchar(32)")] public string Sku { get; set; } = null!;
    [Precision(18, 4)] public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.None)] public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    [ForeignKey(nameof(ParentDepartmentId))] public ShopDepartment? Parent { get; set; }
    [MaxLength(100)] public string Name { get; set; } = null!;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.None)] public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: ShopQueries.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public sealed class DescriptionsRow
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string? Descriptions { get; set; }
}

public sealed class AllocationNotesRow
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public string? Notes { get; set; }
}

public static class ShopQueries
{
    // Hibernate's concat is NULL when a member is NULL; EF Core's + takes NULL as "".
    public static IQueryable FindCustomerLabels(DbContext ctx) =>
        ctx.Set<ShopCustomer>()
            .Select(c => new { c.CustomerId, Label = c.Notes == null ? null : c.Name + " (" + c.Notes + ")" });

    // listagg over no lines is NULL (STRING_AGG); written in native SQL.
    public static IQueryable<DescriptionsRow> FindProductLineDescriptions(DbContext ctx) =>
        ctx.Database.SqlQueryRaw<DescriptionsRow>(
            @"SELECT p.ProductId, p.ProductName,
                     (SELECT STRING_AGG(ol.Description, N'; ') WITHIN GROUP (ORDER BY ol.LineNumber)
                      FROM {{schema}}.ShopOrderLines AS ol
                      WHERE ol.ProductId = p.ProductId AND ol.Quantity > 2) AS Descriptions
              FROM {{schema}}.ShopProducts AS p
              WHERE p.UnitPrice > 20");

    // sum over a group of NULLs is NULL; EF Core's Sum would answer 0.
    public static IQueryable FindParentSumByName(DbContext ctx) =>
        ctx.Set<ShopDepartment>()
            .GroupBy(d => d.Name)
            .Select(g => new
            {
                Name = g.Key,
                ParentSum = g.Any(d => d.ParentDepartmentId != null) ? g.Sum(d => d.ParentDepartmentId) : null
            });

    public static IQueryable FindCustomersByLabel(DbContext ctx) =>
        ctx.Set<ShopCustomer>()
            .Where(c => c.Notes != null && EF.Functions.Like(c.Name + " " + c.Notes, "%e%"))
            .Select(c => new { c.CustomerId, c.Name });

    // listagg leaves NULLs out and gives NULL for a group of NULLs; native SQL keeps both.
    public static IQueryable<AllocationNotesRow> FindAllocationNotes(DbContext ctx) =>
        ctx.Database.SqlQueryRaw<AllocationNotesRow>(
            @"SELECT a.CompanyId, a.OrderId, a.LineNumber,
                     STRING_AGG(a.Notes, N'; ') WITHIN GROUP (ORDER BY a.AllocationId) AS Notes
              FROM {{schema}}.ShopOrderLineAllocations AS a
              GROUP BY a.CompanyId, a.OrderId, a.LineNumber");

    // sum over no links is NULL, and p.ProductId >= NULL keeps no row.
    public static IQueryable FindProductsAtOrAboveLinkSum(DbContext ctx) =>
        ctx.Set<ShopProduct>()
            .Where(p => ctx.Set<ShopProductLink>().Any(l => l.FromProductId == p.ProductId)
                && p.ProductId >= ctx.Set<ShopProductLink>().Where(l => l.FromProductId == p.ProductId).Sum(l => l.LinkId))
            .Select(p => new { p.ProductId });

    public static IQueryable FindDisplayNames(DbContext ctx) =>
        ctx.Set<ShopCustomer>()
            .Select(c => new { c.CustomerId, DisplayName = c.Notes == null ? c.Name : c.Name + " (" + c.Notes + ")" });
}
```
