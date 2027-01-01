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

FILE: FindResult.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT p.ProductName AS ProductName, ol.Description AS Description
            FROM [{{schema}}].[ShopProducts] AS p
            LEFT JOIN [{{schema}}].[ShopOrderLines] AS ol
                ON ol.ProductId = p.ProductId AND ol.UnitPrice < p.UnitPrice
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no Dapper counterpart: Dapper needs no mapping file, so no file was produced for it. Its table and schema mapping is carried by the SQL text, with [{{schema}}] written as the schema of every table.",
    "The entity classes in Shop.cs are plain classes with get/set properties and no virtual modifiers, since Dapper needs no lazy-loading proxies. Non-nullable reference properties are initialised to string.Empty to avoid nullable warnings; nullable columns (Notes, ParentDepartmentId) map to string? and int?.",
    "Entity classes are kept in one file, Shop.cs, as the input has them; they are not used by FindResult, which returns dynamic rows.",
    "The HQL 'left join ShopOrderLine ol with ... ' on an entity with no mapped association is read as a left outer join whose condition (ol.ProductId = p.ProductId AND ol.UnitPrice < p.UnitPrice) sits in the ON clause. Products without a matching line yield one row with Description NULL; products with several matching lines yield one row per line.",
    "The SQL is T-SQL against the tables ShopProducts and ShopOrderLines in schema {{schema}}, with aliases p and ol; the projected column names are ProductName and Description, as the HQL aliases give them.",
    "The query method is FindResult(IDbConnection connection) and returns List<dynamic>. Its class is named FindResultQuery because a C# class cannot have a member with the same name as itself.",
    "Dapper's default column matching is used; no type handler or type map is registered. Row order is not guaranteed and is not compared, so no ORDER BY was added.",
    "The raw string literal for the SQL text is used for readability; its content has no leading indentation in the executed SQL text beyond whitespace, which SQL Server ignores."
  ]
}
```