FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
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
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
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
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindNestedInUnderADisjunctionAsTheRightSideOfIn.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class ShopQueries
{
    public static List<ShopOrderLine> FindNestedInUnderADisjunctionAsTheRightSideOfIn(IDbConnection connection)
    {
        const string sql = @"
SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice
FROM {{schema}}.ShopOrderLines AS ol
WHERE ol.Quantity > 1
  AND ol.ProductId IN (
    SELECT l2.ToProductId
    FROM {{schema}}.ShopProductLinks AS l2
    WHERE l2.FromProductId = 3
       OR l2.FromProductId IN (
            SELECT l1.ToProductId
            FROM {{schema}}.ShopProductLinks AS l1
            WHERE l1.FromProductId = 3))";

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml and the .hql file have no role in the allowed roles; their content is carried over into the entity classes (table and column mapping) and into the SQL text of the query file, and no separate file was written for them.",
    "Each class of Shop.cs became its own entity file, named after the class.",
    "The NHibernate 'virtual' modifiers were dropped because Dapper does not need proxies; properties keep getters and setters.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; the nullability declared in the input is otherwise kept (Notes and Notes of the allocation are string?, ParentDepartmentId is int?).",
    "[Table(..., Schema = \"{{schema}}\")] attributes come from System.ComponentModel.DataAnnotations.Schema, which is part of the .NET framework; Dapper does not read them, they only document the table mapping.",
    "Dapper maps columns to properties by name, case-insensitively; each column name equals its property name, so no explicit mapping is needed.",
    "The HQL was translated to native T-SQL: the outer ShopOrderLines query with Quantity > 1 and ProductId IN a subquery over ShopProductLinks, whose WHERE clause is FromProductId = 3 OR FromProductId IN (a nested subquery over ShopProductLinks with FromProductId = 3). The IN semantics are the same as in HQL; ToProductId is NOT NULL, so no NULL issues arise.",
    "The query selects the seven columns of ShopOrderLines explicitly, so the rows map to ShopOrderLine entities one-to-one with the HQL whole-entity result.",
    "The query class is named ShopQueries, because a member cannot carry the same name as its enclosing class; the method carries the query name FindNestedInUnderADisjunctionAsTheRightSideOfIn and takes only the connection, since the query has no parameters.",
    "Table names are used exactly as in the mappings, with the schema placeholder {{schema}} written in every SQL text and table attribute.",
    "No code was compiled or run; the syntax was checked by reading only."
  ]
}
```