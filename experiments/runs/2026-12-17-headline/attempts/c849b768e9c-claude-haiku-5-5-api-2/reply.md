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

FILE: FindScalarSubquery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindScalarSubqueryMapper
{
    private const string Sql = """
        SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice
        FROM [{{schema}}].[ShopOrderLines] AS ol
        WHERE ol.UnitPrice > (SELECT AVG(p.UnitPrice) FROM [{{schema}}].[ShopProducts] AS p WHERE p.UnitPrice > 1)
        """;

    public static List<ShopOrderLine> FindScalarSubquery(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not known to me with certainty",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopMapper.xml contains only resultMap definitions and no queries, so it yields no query file; Dapper maps result columns to entity properties by name, so the result maps need no translation.",
    "One entity class is produced for each of the seven Java classes, named as the Java class; the tables ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments and ShopProductLinks are mapped by name in the SQL text, not by entity annotation.",
    "Entity property types follow the database columns: INT NOT NULL to int, NVARCHAR/VARCHAR to string, DATETIME2 to DateTime, BIT to bool, DECIMAL(18,4) to decimal; Java Integer on a NULL column (Notes, ParentDepartmentId) becomes string? or int?, and the Java Integer on NOT NULL columns becomes int.",
    "Non-nullable string properties are initialized to string.Empty to avoid nullable-reference warnings; this does not change mapped values.",
    "The source query SELECT * FROM ShopOrderLines is written with the explicit column list of that table in the same order, so it returns the same columns.",
    "The query class is named FindScalarSubqueryMapper because a class cannot share the name of its method; the method FindScalarSubquery takes only IDbConnection, since the source query has no parameters.",
    "The schema placeholder is written in bracketed form, [{{schema}}].[Table], in every SQL text and is treated as a plain identifier by the compiler since no interpolation is used.",
    "The SQL is passed as a C# raw string literal, which requires C# 11 or later and is therefore supported by the stated C# 14 build.",
    "The entity files are emitted for all seven Java classes even though only ShopOrderLine is used by the single query, because the task asks to translate every input file.",
    "Dapper's column-to-property matching is case-insensitive by default, so the column names match the property names as written."
  ]
}
```