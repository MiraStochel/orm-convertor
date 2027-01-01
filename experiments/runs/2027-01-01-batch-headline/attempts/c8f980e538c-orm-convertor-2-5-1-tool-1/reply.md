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
    public int CustomerId { get; set; }

    [Required]
    [Column("Name", TypeName="nvarchar")]
    [MaxLength(100)]
    public string? Name { get; set; }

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
    [Required]
    [Column("CompanyId", TypeName="int")]
    public int CompanyId { get; set; }

    [Required]
    [Column("OrderId", TypeName="int")]
    public int OrderId { get; set; }

    [Required]
    [Column("CustomerId", TypeName="int")]
    public int? CustomerId { get; set; }

    [Required]
    [Column("PlacedAt", TypeName="datetime2")]
    [Precision(3)]
    public DateTime? PlacedAt { get; set; }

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
    [Required]
    [Column("CompanyId", TypeName="int")]
    public int CompanyId { get; set; }

    [Required]
    [Column("OrderId", TypeName="int")]
    public int OrderId { get; set; }

    [Required]
    [Column("LineNumber", TypeName="int")]
    public int LineNumber { get; set; }

    [Required]
    [Column("ProductId", TypeName="int")]
    public int? ProductId { get; set; }

    [Required]
    [Column("Description", TypeName="nvarchar")]
    [MaxLength(200)]
    public string? Description { get; set; }

    [Column("Quantity", TypeName="int")]
    public required int Quantity { get; set; }

    [Required]
    [Column("UnitPrice", TypeName="decimal")]
    [Precision(18, 4)]
    public decimal? UnitPrice { get; set; }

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
    [Required]
    [Column("CompanyId", TypeName="int")]
    public int CompanyId { get; set; }

    [Required]
    [Column("OrderId", TypeName="int")]
    public int OrderId { get; set; }

    [Required]
    [Column("LineNumber", TypeName="int")]
    public int LineNumber { get; set; }

    [Required]
    [Column("AllocationId", TypeName="int")]
    public int AllocationId { get; set; }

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
    public int ProductId { get; set; }

    [Required]
    [Column("ProductName", TypeName="nvarchar")]
    [MaxLength(100)]
    public string? ProductName { get; set; }

    [Required]
    [Column("Sku", TypeName="varchar")]
    [MaxLength(32)]
    public string? Sku { get; set; }

    [Required]
    [Column("UnitPrice", TypeName="decimal")]
    [Precision(18, 4)]
    public decimal? UnitPrice { get; set; }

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
    public int DepartmentId { get; set; }

    [Column("ParentDepartmentId", TypeName="int")]
    public int? ParentDepartmentId { get; set; }

    [Required]
    [Column("Name", TypeName="nvarchar")]
    [MaxLength(100)]
    public string? Name { get; set; }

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
    public int LinkId { get; set; }

    [Required]
    [Column("FromProductId", TypeName="int")]
    public int? FromProductId { get; set; }

    [Required]
    [Column("ToProductId", TypeName="int")]
    public int? ToProductId { get; set; }

}
```

FILE: FindResultQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
public static IQueryable<ShopOrderLine> FindResult(DbContext ctx)
{
    return ctx.Set<ShopOrderLine>()
        .Where(ol => ctx.Set<ShopOrderLineAllocation>().Join(ctx.Set<ShopOrder>(), a => new { a.CompanyId, a.OrderId }, o => new { o.CompanyId, o.OrderId }, (a, o) => new { a, o }).Where(t => t.a.CompanyId == ol.CompanyId && t.a.OrderId == ol.OrderId && t.a.LineNumber == ol.LineNumber && t.o.CustomerId > 1).Any());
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
    "Incompleteness (ShopCustomer, unit ShopMapper.xml, artifact XML): The source marks CustomerId as the identity of a result row, which is what MyBatis means by <id> - not the primary key of the table, which MyBatis never states; the key was therefore not read and a database catalog can supply it (F6).",
    "Incompleteness (ShopOrder, unit ShopMapper.xml, artifact XML): The source marks CompanyId, OrderId as the identity of a result row, which is what MyBatis means by <id> - not the primary key of the table, which MyBatis never states; the key was therefore not read and a database catalog can supply it (F6).",
    "Incompleteness (ShopOrderLine, unit ShopMapper.xml, artifact XML): The source marks CompanyId, OrderId, LineNumber as the identity of a result row, which is what MyBatis means by <id> - not the primary key of the table, which MyBatis never states; the key was therefore not read and a database catalog can supply it (F6).",
    "Incompleteness (ShopOrderLineAllocation, unit ShopMapper.xml, artifact XML): The source marks CompanyId, OrderId, LineNumber, AllocationId as the identity of a result row, which is what MyBatis means by <id> - not the primary key of the table, which MyBatis never states; the key was therefore not read and a database catalog can supply it (F6).",
    "Incompleteness (ShopProduct, unit ShopMapper.xml, artifact XML): The source marks ProductId as the identity of a result row, which is what MyBatis means by <id> - not the primary key of the table, which MyBatis never states; the key was therefore not read and a database catalog can supply it (F6).",
    "Incompleteness (ShopDepartment, unit ShopMapper.xml, artifact XML): The source marks DepartmentId as the identity of a result row, which is what MyBatis means by <id> - not the primary key of the table, which MyBatis never states; the key was therefore not read and a database catalog can supply it (F6).",
    "Incompleteness (ShopProductLink, unit ShopMapper.xml, artifact XML): The source marks LinkId as the identity of a result row, which is what MyBatis means by <id> - not the primary key of the table, which MyBatis never states; the key was therefore not read and a database catalog can supply it (F6).",
    "Supplied (ShopCustomer): Table name 'ShopCustomers' supplied by the database catalog.",
    "Supplied (ShopCustomer): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ShopCustomer.CustomerId): Database type Integer supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.CustomerId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.Name): Database type VarChar supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.Name): Length 100 supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.Name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.Notes): Database type VarChar supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.Notes): Length 400 supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.Notes): Nullability (NULL) supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer): Primary key (CustomerId) supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopOrder): Table name 'ShopOrders' supplied by the database catalog.",
    "Supplied (ShopOrder): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ShopOrder.CompanyId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.CompanyId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.OrderId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.OrderId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.CustomerId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.CustomerId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.PlacedAt): Database type Timestamp supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.PlacedAt): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.PlacedAt): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.IsCancelled): Database type Boolean supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.IsCancelled): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder): Primary key (CompanyId, OrderId) supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrderLine): Table name 'ShopOrderLines' supplied by the database catalog.",
    "Supplied (ShopOrderLine): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ShopOrderLine.CompanyId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.CompanyId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.OrderId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.OrderId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.LineNumber): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.LineNumber): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.ProductId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.ProductId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.Description): Database type VarChar supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.Description): Length 200 supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.Description): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.Quantity): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.Quantity): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.UnitPrice): Database type Decimal supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.UnitPrice): Precision and scale (18, 4) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.UnitPrice): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine): Primary key (CompanyId, OrderId, LineNumber) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLineAllocation): Table name 'ShopOrderLineAllocations' supplied by the database catalog.",
    "Supplied (ShopOrderLineAllocation): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ShopOrderLineAllocation.CompanyId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.CompanyId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.OrderId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.OrderId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.LineNumber): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.LineNumber): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.AllocationId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.AllocationId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.AllocatedQuantity): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.AllocatedQuantity): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.Notes): Database type VarChar supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.Notes): Length 400 supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.Notes): Nullability (NULL) supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation): Primary key (CompanyId, OrderId, LineNumber, AllocationId) supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopProduct): Table name 'ShopProducts' supplied by the database catalog.",
    "Supplied (ShopProduct): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ShopProduct.ProductId): Database type Integer supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.ProductId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.ProductName): Database type VarChar supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.ProductName): Length 100 supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.ProductName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.Sku): Database type VarChar supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.Sku): Length 32 supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.Sku): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.UnitPrice): Database type Decimal supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.UnitPrice): Precision and scale (18, 4) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.UnitPrice): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.IsDiscontinued): Database type Boolean supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.IsDiscontinued): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct): Primary key (ProductId) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopDepartment): Table name 'ShopDepartments' supplied by the database catalog.",
    "Supplied (ShopDepartment): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ShopDepartment.DepartmentId): Database type Integer supplied by the database catalog from '{{schema}}.ShopDepartments'.",
    "Supplied (ShopDepartment.DepartmentId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopDepartments'.",
    "Supplied (ShopDepartment.ParentDepartmentId): Database type Integer supplied by the database catalog from '{{schema}}.ShopDepartments'.",
    "Supplied (ShopDepartment.ParentDepartmentId): Nullability (NULL) supplied by the database catalog from '{{schema}}.ShopDepartments'.",
    "Supplied (ShopDepartment.Name): Database type VarChar supplied by the database catalog from '{{schema}}.ShopDepartments'.",
    "Supplied (ShopDepartment.Name): Length 100 supplied by the database catalog from '{{schema}}.ShopDepartments'.",
    "Supplied (ShopDepartment.Name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopDepartments'.",
    "Supplied (ShopDepartment): Primary key (DepartmentId) supplied by the database catalog from '{{schema}}.ShopDepartments'.",
    "Supplied (ShopProductLink): Table name 'ShopProductLinks' supplied by the database catalog.",
    "Supplied (ShopProductLink): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ShopProductLink.LinkId): Database type Integer supplied by the database catalog from '{{schema}}.ShopProductLinks'.",
    "Supplied (ShopProductLink.LinkId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProductLinks'.",
    "Supplied (ShopProductLink.FromProductId): Database type Integer supplied by the database catalog from '{{schema}}.ShopProductLinks'.",
    "Supplied (ShopProductLink.FromProductId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProductLinks'.",
    "Supplied (ShopProductLink.ToProductId): Database type Integer supplied by the database catalog from '{{schema}}.ShopProductLinks'.",
    "Supplied (ShopProductLink.ToProductId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProductLinks'.",
    "Supplied (ShopProductLink): Primary key (LinkId) supplied by the database catalog from '{{schema}}.ShopProductLinks'.",
    "Incompleteness (ShopOrder): The catalog states the foreign key FK_ShopOrders_ShopCustomers towards 'ShopCustomer', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (ShopOrderLine): The catalog states the foreign key FK_ShopOrderLines_ShopOrders towards 'ShopOrder', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (ShopOrderLine): The catalog states the foreign key FK_ShopOrderLines_ShopProducts towards 'ShopProduct', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (ShopOrderLineAllocation): The catalog states the foreign key FK_ShopOrderLineAllocations_ShopOrderLines towards 'ShopOrderLine', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (ShopDepartment): The catalog states the foreign key FK_ShopDepartments_ShopDepartments towards 'ShopDepartment', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (ShopProductLink): The catalog states the foreign key FK_ShopProductLinks_From towards 'ShopProduct', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (ShopProductLink): The catalog states the foreign key FK_ShopProductLinks_To towards 'ShopProduct', but the entity has no navigation property of that type; the relation is not generated.",
    "Loss (ShopCustomer.CustomerId, artifact CSharpEntity): The source declares the key part as nullable; an identifier cannot be nullable in the target, so the property is emitted without the language nullability.",
    "Loss (ShopCustomer.CustomerId, artifact CSharpEntity): EF Core pins an IDENTITY column only through the fluent UseIdentityColumn, which the artifact does not use; the key is generated on add and the provider's default strategy makes the column IDENTITY, but a model-level UseHiLo() or UseKeySequences() would change that (decision 187).",
    "Loss (ShopOrder.CompanyId, artifact CSharpEntity): The source declares the key part as nullable; an identifier cannot be nullable in the target, so the property is emitted without the language nullability.",
    "Loss (ShopOrder.OrderId, artifact CSharpEntity): The source declares the key part as nullable; an identifier cannot be nullable in the target, so the property is emitted without the language nullability.",
    "Loss (ShopOrderLine.CompanyId, artifact CSharpEntity): The source declares the key part as nullable; an identifier cannot be nullable in the target, so the property is emitted without the language nullability.",
    "Loss (ShopOrderLine.OrderId, artifact CSharpEntity): The source declares the key part as nullable; an identifier cannot be nullable in the target, so the property is emitted without the language nullability.",
    "Loss (ShopOrderLine.LineNumber, artifact CSharpEntity): The source declares the key part as nullable; an identifier cannot be nullable in the target, so the property is emitted without the language nullability.",
    "Loss (ShopOrderLineAllocation.CompanyId, artifact CSharpEntity): The source declares the key part as nullable; an identifier cannot be nullable in the target, so the property is emitted without the language nullability.",
    "Loss (ShopOrderLineAllocation.OrderId, artifact CSharpEntity): The source declares the key part as nullable; an identifier cannot be nullable in the target, so the property is emitted without the language nullability.",
    "Loss (ShopOrderLineAllocation.LineNumber, artifact CSharpEntity): The source declares the key part as nullable; an identifier cannot be nullable in the target, so the property is emitted without the language nullability.",
    "Loss (ShopOrderLineAllocation.AllocationId, artifact CSharpEntity): The source declares the key part as nullable; an identifier cannot be nullable in the target, so the property is emitted without the language nullability.",
    "Loss (ShopProduct.ProductId, artifact CSharpEntity): The source declares the key part as nullable; an identifier cannot be nullable in the target, so the property is emitted without the language nullability.",
    "Loss (ShopDepartment.DepartmentId, artifact CSharpEntity): The source declares the key part as nullable; an identifier cannot be nullable in the target, so the property is emitted without the language nullability.",
    "Loss (ShopProductLink.LinkId, artifact CSharpEntity): The source declares the key part as nullable; an identifier cannot be nullable in the target, so the property is emitted without the language nullability.",
    "Loss (query findResult, unit FindResultMapper.xml, artifact XML): The statement states resultType=\"ShopOrderLine\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table."
  ]
}
```
