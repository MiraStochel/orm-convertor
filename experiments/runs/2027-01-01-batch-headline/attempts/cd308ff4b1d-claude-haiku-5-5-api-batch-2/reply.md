FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; } = string.Empty;
    public virtual string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int CustomerId { get; set; }
    public virtual DateTime PlacedAt { get; set; }
    public virtual bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual int ProductId { get; set; }
    public virtual string Description { get; set; } = string.Empty;
    public virtual int Quantity { get; set; }
    public virtual decimal UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual int AllocationId { get; set; }
    public virtual int AllocatedQuantity { get; set; }
    public virtual string? Notes { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    public virtual int ProductId { get; set; }
    public virtual string ProductName { get; set; } = string.Empty;
    public virtual string Sku { get; set; } = string.Empty;
    public virtual decimal UnitPrice { get; set; }
    public virtual bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    public virtual int DepartmentId { get; set; }
    public virtual int? ParentDepartmentId { get; set; }
    public virtual string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    public virtual int LinkId { get; set; }
    public virtual int FromProductId { get; set; }
    public virtual int ToProductId { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<ShopOrderLine> FindResult(IDbConnection connection, int extra)
    {
        const string sql = """
            SELECT CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice
            FROM {{schema}}.ShopOrderLines
            WHERE ProductId IN (1, 2, @extra)
            """;

        return connection.Query<ShopOrderLine>(sql, new { extra }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated in the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each input class is written to its own entity file (seven entity files), in namespace Shop with file-scoped namespace syntax.",
    "The hbm.xml mapping has no Dapper equivalent and is not emitted as a file; its table and schema information is carried by the [Table] attribute (System.ComponentModel.DataAnnotations.Schema, part of the base class library, no package needed) and by the explicit column list in the SQL. Dapper ignores the attribute.",
    "Table names come from the hbm.xml table attributes: ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks, all in schema {{schema}}.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; nullable ones (Notes, and the int? ParentDepartmentId) keep their nullable types. Property names and types are otherwise as in the input.",
    "Composite-id and id attributes are not emitted, since Dapper does not need key metadata to map query results by column name.",
    "The query class is named FindResultQuery in file FindResult.cs; the method is FindResult(IDbConnection connection, int extra), as the caller specifies.",
    "The HQL 'from ShopOrderLine ol where ol.ProductId in (1, 2, :extra)' is translated to an explicit SELECT of the seven columns in the order the caller reads them, with the literal IN list (1, 2, @extra) and the parameter @extra bound from an anonymous object.",
    "Dapper's default column-to-property matching (case-insensitive, no underscore matching) maps the result columns to the entity properties; the SQL uses unqualified column names because only one table is involved.",
    "Implicit usings System, System.Collections.Generic and System.Linq are relied upon (List<T>, ToList) and are not repeated; System.Data and Dapper are imported explicitly in the query file, and System is imported explicitly in ShopOrder.cs for DateTime.",
    "Query returns a buffered List<ShopOrderLine>; row order is not compared by the caller, so no ORDER BY is added.",
    "No repository class, configuration, connection string or NHibernate-specific code is emitted, as the rules require."
  ]
}
```