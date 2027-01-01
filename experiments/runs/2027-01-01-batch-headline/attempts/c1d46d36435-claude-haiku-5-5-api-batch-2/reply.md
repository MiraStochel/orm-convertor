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
    public int CustomerId { get; set; }
    public string Name { get; set; }
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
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
    public string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public string Sku { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; }
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQueries
{
    public static IQueryable<ShopProduct> FindResult(DbContext ctx)
    {
        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName, "W!_%", "!"));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), large language model; exact version not stated by the model",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The table names of the entities other than ShopProduct were not given in the input. They are assumed to be the class name with an 's' appended: ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopDepartments, ShopProductLinks. ShopProducts is taken from the SQL query.",
    "All tables are in the schema {{schema}}, written in each [Table] attribute.",
    "Composite keys are assumed for ShopOrder (CompanyId, OrderId), ShopOrderLine (CompanyId, OrderId, LineNumber) and ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId), mapped with [PrimaryKey] as the task prescribes for composite keys.",
    "Single keys are assumed for ShopCustomer (CustomerId), ShopProduct (ProductId), ShopDepartment (DepartmentId) and ShopProductLink (LinkId), mapped with [Key]. The identity behaviour of these keys is left to the EF Core convention; it has no effect on reading rows.",
    "No foreign keys or navigation properties were added, since the input has none and the task asks for a translation of the mapped columns only. ShopDepartment.ParentDepartmentId is a plain nullable int with no self-reference configured.",
    "Column names equal property names, and no column types, lengths or precisions are given, so none are set; the EF Core defaults apply (for example decimal(18,2) for the decimal properties).",
    "The input's non-nullable string properties are kept as written; with nullable reference types enabled they produce compiler warnings (not errors) because they have no initializer.",
    "The Dapper FindResult.sql query is translated into LINQ rather than FromSqlRaw, so no SqlQuery file is produced. The LIKE pattern 'W!_%' with ESCAPE '!' is kept exactly through EF.Functions.Like(ProductName, \"W!_%\", \"!\"), which matches the same rows (names beginning with a literal 'W_').",
    "The query method returns IQueryable<ShopProduct> and reads every column of ShopProducts, as SELECT * does, and the class FindResultQueries holds the method FindResult(DbContext ctx).",
    "All entity classes are kept in one entity file, Shop.cs, in the namespace Shop, and each class carries the using directives it needs."
  ]
}
```