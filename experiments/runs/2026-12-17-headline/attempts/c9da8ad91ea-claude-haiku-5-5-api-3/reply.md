FILE: Shop.cs | CSharpEntity
```csharp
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
using Dapper;
using System.Data;

namespace Shop;

public static class FindJoinBeyondEqualitiesQuery
{
    public static List<dynamic> FindJoinBeyondEqualities(IDbConnection connection)
    {
        const string sql = @"
SELECT p.[ProductName] AS ProductName,
       ol.[Description] AS Description
FROM [{{schema}}].[ShopProducts] AS p
LEFT JOIN [{{schema}}].[ShopOrderLines] AS ol
    ON ol.[ProductId] = p.[ProductId]
   AND ol.[UnitPrice] < p.[UnitPrice];";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no translated file: Dapper has no mapping layer and the caller allows no configuration or extra package. The mapping is carried by the table names written in the SQL text, with the {{schema}} placeholder in every table reference.",
    "The entity classes are plain classes: the NHibernate 'virtual' modifiers are dropped. Non-nullable reference properties are initialised to string.Empty to avoid nullable warnings; nullable properties (Notes, ParentDepartmentId) stay nullable.",
    "All entity classes are kept in one file, Shop.cs, in the file-scoped namespace Shop, as in the input. The 'using System;' directive is omitted because System is one of the implicit usings the caller supplies.",
    "The HQL 'left join ... with <condition>' is translated to a T-SQL LEFT JOIN whose ON clause is the 'with' condition (both equalities/inequalities kept as written). The root entity ShopProduct becomes FROM ShopProducts, so every product row is returned, and products without a matching order line appear with a NULL Description.",
    "The HQL aliases ProductName and Description are kept as SQL column aliases, so the dynamic rows carry those names.",
    "The query method returns List<dynamic> via the non-generic Dapper Query(sql) call, buffered, with no parameters, matching the required signature FindJoinBeyondEqualities(IDbConnection connection).",
    "The query class is named FindJoinBeyondEqualitiesQuery so that its name differs from the method name (a member cannot share the name of its enclosing type).",
    "The SQL text uses the verbatim string form without interpolation so that the literal {{schema}} placeholder is kept for replacement before compilation.",
    "The SQL is written for SQL Server 2022 T-SQL with bracketed identifiers; the query uses no parameters, so no SQL parameter binding is involved.",
    "The database is not touched by the translation; the Dapper version 2.1.79 and the .NET 10 / C# 14 build settings are taken from the task statement and were not verified by running code."
  ]
}
```