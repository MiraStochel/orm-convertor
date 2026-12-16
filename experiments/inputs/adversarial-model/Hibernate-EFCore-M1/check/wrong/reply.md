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

public static class ShopQueries
{
    public static IQueryable FindCustomerLabels(DbContext ctx) =>
        ctx.Set<ShopCustomer>().Select(c => new { c.CustomerId, Label = c.Name + " (" + c.Notes + ")" });

    public static IQueryable FindProductLineDescriptions(DbContext ctx) =>
        ctx.Set<ShopProduct>()
            .Where(p => p.UnitPrice > 20)
            .Select(p => new
            {
                p.ProductId,
                p.ProductName,
                Descriptions = string.Join("; ", ctx.Set<ShopOrderLine>()
                    .Where(ol => ol.ProductId == p.ProductId && ol.Quantity > 2)
                    .OrderBy(ol => ol.LineNumber)
                    .Select(ol => ol.Description))
            });

    public static IQueryable FindParentSumByName(DbContext ctx) =>
        ctx.Set<ShopDepartment>().GroupBy(d => d.Name).Select(g => new { Name = g.Key, ParentSum = g.Sum(d => d.ParentDepartmentId) });

    public static IQueryable FindCustomersByLabel(DbContext ctx) =>
        ctx.Set<ShopCustomer>().Where(c => EF.Functions.Like(c.Name + " " + c.Notes, "%e%")).Select(c => new { c.CustomerId, c.Name });

    public static IQueryable FindAllocationNotes(DbContext ctx) =>
        ctx.Set<ShopOrderLineAllocation>()
            .GroupBy(a => new { a.CompanyId, a.OrderId, a.LineNumber })
            .Select(g => new { g.Key.CompanyId, g.Key.OrderId, g.Key.LineNumber, Notes = string.Join("; ", g.OrderBy(a => a.AllocationId).Select(a => a.Notes)) });

    public static IQueryable FindProductsAtOrAboveLinkSum(DbContext ctx) =>
        ctx.Set<ShopProduct>()
            .Where(p => p.ProductId >= ctx.Set<ShopProductLink>().Where(l => l.FromProductId == p.ProductId).Sum(l => (int?)l.LinkId))
            .Select(p => new { p.ProductId });

    public static IQueryable FindDisplayNames(DbContext ctx) =>
        ctx.Set<ShopCustomer>().Select(c => new { c.CustomerId, DisplayName = (c.Name + " (" + c.Notes + ")") ?? c.Name });
}
```
