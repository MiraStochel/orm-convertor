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
    public static List<ShopOrder> FindResult(IDbConnection connection)
    {
        const string sql =
            "SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled] " +
            "FROM [{{schema}}].[ShopOrders] " +
            "WHERE [PlacedAt] > '2025-01-01'";

        return connection.Query<ShopOrder>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model; exact version not stated by me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All seven entity classes are written into one file, Shop.cs, in the file-scoped namespace Shop, with the using System directive they need for DateTime.",
    "The virtual modifiers are dropped, since the entities are plain classes read by Dapper. Non-nullable string properties get a string.Empty initializer to keep the nullable-enabled build free of CS8618 warnings; nullable columns (Notes, ParentDepartmentId) stay nullable.",
    "The Shop.hbm.xml mapping has no Dapper counterpart and no file is written for it, since no configuration may be produced. Its content is carried over as the schema-qualified table names in the SQL and as the property names of the entity classes.",
    "FindResult.hql is translated to the query file FindResult.cs, whose class is named FindResultQuery and whose method is FindResult(IDbConnection connection), returning List<ShopOrder>.",
    "The HQL selects whole ShopOrder entities, so the SQL selects the five columns CompanyId, OrderId, CustomerId, PlacedAt and IsCancelled from [{{schema}}].[ShopOrders], in that order.",
    "The HQL literal '2025-01-01' is kept as a SQL string literal and is not turned into a parameter. SQL Server converts it to datetime2 at midnight, as the ISO yyyy-mm-dd form is unambiguous under DATEFORMAT mdy, which matches the source's comparison.",
    "No ORDER BY is added, since the order of the rows is not compared.",
    "Dapper maps the columns to the properties by name, case-insensitively, with the default settings, so no aliases or type handlers are needed.",
    "The result is buffered with Query<T> and returned as a list through the System.Linq ToList call, which is one of the implicit usings the caller supplies."
  ]
}
```