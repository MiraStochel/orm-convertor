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

FILE: FindResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = @"
SELECT p.ProductName AS ProductName, ol.Description AS Description
FROM [{{schema}}].[ShopProducts] AS p
LEFT JOIN [{{schema}}].[ShopOrderLines] AS ol
    ON ol.ProductId = p.ProductId AND ol.UnitPrice < p.UnitPrice";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no counterpart among the allowed roles (CSharpEntity, CSharpQuery); its content is carried into the entity files as Table attributes with {{schema}}, property types, and the table names in the SQL text, and no file is written for it.",
    "The Table attributes are documentation only; Dapper does not read them, so the mapping used at runtime is the column-to-property name match.",
    "The virtual modifiers of the input are dropped, since the entity classes are plain classes.",
    "Non-nullable string properties are initialized to string.Empty to avoid nullable warnings; nullable columns (Notes, ParentDepartmentId) are declared nullable.",
    "AnsiString (Sku) is mapped to string; the varchar storage does not affect FindResult.",
    "The only query in the input is FindResult.hql; the input has no repository, so no other query file is written.",
    "The HQL 'left join ... with <condition>' is translated to a SQL LEFT JOIN whose ON clause is the HQL condition; the HQL has no where clause, so none is written.",
    "Tables are referenced as [{{schema}}].[TableName] with bracket quoting.",
    "The method name FindResult is kept; the enclosing class is named FindResultQuery because a C# member cannot share its enclosing type's name.",
    "The method returns List<dynamic> built from Query<dynamic>(...).ToList(); the row columns are ProductName and Description, as aliased in the SQL.",
    "No ORDER BY is added, since the HQL has none and the row order is not compared.",
    "The file names are ShopCustomer.cs, ShopOrder.cs, ShopOrderLine.cs, ShopOrderLineAllocation.cs, ShopProduct.cs, ShopDepartment.cs, ShopProductLink.cs and FindResult.cs.",
    "No Dapper key configuration is needed because the translation only reads; composite keys are therefore not annotated."
  ]
}
```