FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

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

public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindInListWithABoundValue.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindInListWithABoundValueQuery
{
    private const string Sql = """
        SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice]
        FROM [{{schema}}].[ShopOrderLines]
        WHERE [ProductId] IN (1, 2, @extra)
        """;

    public static List<ShopOrderLine> FindInListWithABoundValue(IDbConnection connection, int extra)
    {
        return connection.Query<ShopOrderLine>(Sql, new { extra }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The file Shop.hbm.xml has no Dapper counterpart and no file is produced for it, because the allowed roles cover only .cs files. Its table and schema mapping is carried by the SQL text in the query file, and its property mapping by the column-named properties of the entity classes.",
    "The HQL query 'from ShopOrderLine ol where ol.ProductId in (1, 2, :extra)' is translated to a SELECT of the seven columns of ShopOrderLines in schema {{schema}}, with WHERE [ProductId] IN (1, 2, @extra). No ORDER BY is added, since the order of rows is not compared.",
    "The NHibernate parameter :extra becomes the Dapper parameter @extra, supplied as an anonymous object with the property extra of type int.",
    "Dapper matches result columns to entity properties case-insensitively by name. The column names in the SQL are the property names, so no aliases are needed.",
    "The 'virtual' modifiers and NHibernate-specific attributes are dropped, since the classes are plain and no proxies are needed. Non-nullable string properties are initialised to string.Empty so that nullable reference types produce no warnings. Nullable columns keep nullable types (string?, int?).",
    "Types map as follows: INT to int, NVARCHAR and VARCHAR to string, DECIMAL(18,4) to decimal, DATETIME2(3) to DateTime, BIT to bool.",
    "The query class is named FindInListWithABoundValueQuery, because a member cannot have the same name as its enclosing type. The method keeps the name FindInListWithABoundValue, and the file keeps the name FindInListWithABoundValue.cs.",
    "The method uses the implicit usings System.Collections.Generic and System.Linq for List<T> and ToList(), and declares only Dapper and System.Data itself.",
    "The method does not open, close or dispose the connection. The caller owns the connection and keeps it open.",
    "All seven entity classes of Shop.cs are translated, although only ShopOrderLine is used by the query, so that every input class is kept.",
    "The placeholder {{schema}} is written inside the bracketed names in the raw string literal. It is not interpolated, because the literal is not an interpolated string."
  ]
}
```