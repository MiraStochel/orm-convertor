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

FILE: FindJoinBeyondEqualities.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindJoinBeyondEqualitiesQuery
{
    public static List<dynamic> FindJoinBeyondEqualities(IDbConnection connection)
    {
        const string sql = """
            SELECT p.ProductName AS ProductName, ol.Description AS Description
            FROM {{schema}}.ShopProducts AS p
            LEFT JOIN {{schema}}.ShopOrderLines AS ol
                ON ol.ProductId = p.ProductId AND ol.UnitPrice < p.UnitPrice
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes of Shop.cs are translated into one file, Shop.cs, holding all seven classes in the file-scoped namespace Shop.",
    "The virtual modifiers are dropped, since Dapper does not need them and the entities are plain classes.",
    "Non-nullable string properties are initialized to string.Empty to avoid nullable warnings; nullable columns (Notes, ParentDepartmentId) use string? and int?.",
    "Sku, mapped as AnsiString in the hbm.xml, is typed as string; the column is read as varchar by SQL Server.",
    "Shop.hbm.xml is not translated into a file: Dapper uses no mapping file, column names map to properties by name, and the form forbids configuration. Its table names, schema, column names and key shapes are carried by the entity classes and the SQL text.",
    "The query class is named FindJoinBeyondEqualitiesQuery because a class cannot share its name with a member; the public static method is FindJoinBeyondEqualities, as the query name requires.",
    "The method takes only the connection, because the HQL query has no parameters.",
    "The HQL 'left join ... with <conditions>' is translated to a LEFT JOIN whose ON clause holds both conditions; this keeps the same rows, including products with no matching order line, which return a null Description.",
    "The table references use the schema placeholder as {{schema}}.ShopProducts and {{schema}}.ShopOrderLines, without brackets.",
    "The result is returned as List<dynamic> via Query<dynamic>(sql).ToList(), with the column aliases ProductName and Description.",
    "The SQL is a raw string literal, which is valid in C# 14; no parameters are passed, so no anonymous object is used."
  ]
}
```