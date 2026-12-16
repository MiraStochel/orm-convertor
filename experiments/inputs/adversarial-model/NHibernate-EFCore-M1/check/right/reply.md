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
```

FILE: ShopQueries.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class ShopQueries
{
    // HQL d.Parent.Name is an inner join: departments without a parent drop out.
    public static IQueryable FindDepartmentParents(DbContext ctx) =>
        ctx.Set<ShopDepartment>()
            .Where(d => d.Parent != null)
            .Select(d => new { d.DepartmentId, ParentName = d.Parent!.Name });

    // HQL avg over an int is SQL AVG: the quotient is cut off.
    public static IQueryable FindAverageByProduct(DbContext ctx) =>
        ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Select(g => new { ProductId = g.Key, AverageQuantity = (int)g.Average(ol => ol.Quantity) });

    // HQL sum over no rows is NULL; EF Core Sum is COALESCE(SUM, 0).
    public static IQueryable FindBulkQuantities(DbContext ctx) =>
        ctx.Set<ShopProduct>()
            .Select(p => new
            {
                p.ProductId,
                BulkQuantity = ctx.Set<ShopOrderLine>().Any(ol => ol.ProductId == p.ProductId && ol.Quantity > 10)
                    ? (int?)ctx.Set<ShopOrderLine>().Where(ol => ol.ProductId == p.ProductId && ol.Quantity > 10).Sum(ol => ol.Quantity)
                    : null
            });

    public static IQueryable FindBusyProducts(DbContext ctx) =>
        ctx.Set<ShopOrderLine>()
            .GroupBy(ol => ol.ProductId)
            .Where(g => (int)g.Average(ol => ol.Quantity) > 5)
            .Select(g => new { ProductId = g.Key });

    // HQL concat is +: a NULL member makes the label NULL.
    public static IQueryable FindCustomerLabels(DbContext ctx) =>
        ctx.Set<ShopCustomer>()
            .Select(c => new { c.CustomerId, Label = c.Notes == null ? null : c.Name + " (" + c.Notes + ")" });

    // HQL path under <> : inner join, no NULL compensation.
    public static IQueryable FindDepartmentsNotUnderTools(DbContext ctx) =>
        ctx.Set<ShopDepartment>()
            .Where(d => d.Parent != null && d.Parent.Name != "Tools")
            .Select(d => new { d.DepartmentId, d.Name });

    public static IQueryable FindLinesAtOrAboveAverage(DbContext ctx) =>
        ctx.Set<ShopOrderLine>()
            .Where(ol => ol.Quantity >= (int)ctx.Set<ShopOrderLine>().Average(x => x.Quantity))
            .Select(ol => new { ol.LineNumber, ol.Quantity });

    public static IQueryable FindParentSumByName(DbContext ctx) =>
        ctx.Set<ShopDepartment>()
            .GroupBy(d => d.Name)
            .Select(g => new
            {
                Name = g.Key,
                ParentSum = g.Count(d => d.ParentDepartmentId != null) == 0 ? null : g.Sum(d => d.ParentDepartmentId)
            });
}
```
