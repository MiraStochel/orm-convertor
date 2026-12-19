FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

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

namespace Shop;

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
namespace Shop;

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
namespace Shop;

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
namespace Shop;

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
namespace Shop;

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindInListWithABoundValue.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindInListWithABoundValueQuery
{
    public static List<ShopOrderLine> FindInListWithABoundValue(IDbConnection connection, int extra)
    {
        const string sql = """
            SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice]
            FROM [{{schema}}].[ShopOrderLines]
            WHERE [ProductId] IN (1, 2, @extra)
            """;

        return connection.Query<ShopOrderLine>(sql, new { extra }).ToList();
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
    "Shop.hbm.xml has no separate output file: Dapper needs no mapping file. Its table and schema names are carried into the SQL text as [{{schema}}].[ShopOrderLines], and its column names are carried into the entity property names and the SQL column list.",
    "Shop.cs is translated into one entity file per class (seven files). The 'virtual' modifiers are dropped because Dapper does not need lazy-loading proxies, and the properties are plain get/set properties.",
    "Non-nullable string properties are initialized to string.Empty to avoid nullable-reference warnings under the nullable-enabled build; nullable columns (Notes) keep string?, and the nullable int ParentDepartmentId stays int?.",
    "The entity ShopOrderLine maps to table [{{schema}}].[ShopOrderLines]; the HQL property names map to the column names of the same spelling, and the SELECT lists the seven columns named in the caller's field list, in that order.",
    "The HQL 'ol.ProductId in (1, 2, :extra)' is translated to 'WHERE [ProductId] IN (1, 2, @extra)'. The literal values 1 and 2 stay as literals, and the bound parameter extra is passed as an int through an anonymous object with the member named extra.",
    "The HQL has no order-by clause, so the SQL adds none; the row order is not compared, as the caller specifies.",
    "The query class is named FindInListWithABoundValueQuery so that it does not share its name with the method FindInListWithABoundValue. The method name and its parameter name are kept as the source gives them.",
    "Dapper maps result columns to properties by case-insensitive name, so the entity properties need no attributes.",
    "The SQL is written as a C# raw string literal (C# 11 or later, which is within the C# 14 build), and the placeholder {{schema}} appears inside the SQL text as the schema of the table, as the rules require.",
    "The Dapper method uses the default synchronous Query<T> call and returns List<ShopOrderLine> via ToList(); no transaction, command timeout or buffering options are specified, as the source gives none."
  ]
}
```