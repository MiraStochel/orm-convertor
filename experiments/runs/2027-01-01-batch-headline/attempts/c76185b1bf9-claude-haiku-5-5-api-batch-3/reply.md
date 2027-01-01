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

    public string? Name { get; set; }

    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int? CustomerId { get; set; }

    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int? ProductId { get; set; }

    public string? Description { get; set; }

    public int Quantity { get; set; }

    public decimal? UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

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

    public string? ProductName { get; set; }

    public string? Sku { get; set; }

    public decimal? UnitPrice { get; set; }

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

    public int? ParentDepartmentId { get; set; }

    public string? Name { get; set; }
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

    public int? FromProductId { get; set; }

    public int? ToProductId { get; set; }
}
```

FILE: FindResultQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable FindResult(DbContext ctx)
    {
        return ctx.Set<ShopOrderLine>()
            .Select(ol => new { ol.ProductId })
            .Distinct();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names of the classes other than ShopOrderLines are not given in the input; they are assumed to be the class name plus 's' (ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks). ShopOrderLines is taken from the findResult query.",
    "Column names equal the Java field names, as the resultMap column and property names suggest.",
    "Key properties are the id elements of each resultMap: ShopCustomer(CustomerId), ShopOrder(CompanyId, OrderId), ShopOrderLine(CompanyId, OrderId, LineNumber), ShopOrderLineAllocation(CompanyId, OrderId, LineNumber, AllocationId), ShopProduct(ProductId), ShopDepartment(DepartmentId), ShopProductLink(LinkId). Single keys use [Key]; composite keys use [PrimaryKey].",
    "Key properties are non-nullable int. Other Java Integer fields map to int?, String to string?, BigDecimal to decimal?, boolean and primitive int to bool and int, and LocalDateTime to DateTime (assumed NOT NULL, stored as datetime2).",
    "BigDecimal columns have no stated precision or scale; no TypeName is given, so EF Core's default decimal mapping for SQL Server applies.",
    "Key columns are not declared as database-generated; the EF Core convention applies (identity for single integer keys, none for composite keys). The input performs no inserts, so this does not affect the compared queries.",
    "No foreign keys or navigation properties are modeled; CustomerId, ParentDepartmentId, FromProductId and ToProductId are plain columns, so EF Core infers no relationships.",
    "findResult is translated to LINQ rather than FromSqlRaw, so no SqlQuery file is written. Select of ProductId followed by Distinct, with no Where, reproduces SELECT DISTINCT ol.ProductId FROM ShopOrderLines.",
    "The query method is named FindResult as the caller requires. Its class is named FindResultQuery because a method cannot share the name of its enclosing class. The method returns non-generic IQueryable because it returns an anonymous-type projection.",
    "The namespace Shop is taken from the Java package Shop. The schema placeholder {{schema}} is used in every Table attribute.",
    "The ShopMapper.xml resultMaps are translated only into entity classes, since they contain no queries. Their column and property names are used unchanged."
  ]
}
```