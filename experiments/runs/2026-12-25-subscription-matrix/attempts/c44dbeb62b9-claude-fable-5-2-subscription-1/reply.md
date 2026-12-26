FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

// Rows of [{{schema}}].[ShopCustomers]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string? Notes { get; set; }
}

// Rows of [{{schema}}].[ShopOrders]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

// Rows of [{{schema}}].[ShopOrderLines]
public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

// Rows of [{{schema}}].[ShopOrderLineAllocations]
public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}

// Rows of [{{schema}}].[ShopProducts]
public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

// Rows of [{{schema}}].[ShopDepartments]
public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = null!;
}

// Rows of [{{schema}}].[ShopProductLinks]
public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = @"
SELECT o.[CompanyId],
       o.[OrderId],
       o.[CustomerId],
       o.[PlacedAt],
       o.[IsCancelled]
FROM [{{schema}}].[ShopOrders] AS o
WHERE o.[PlacedAt] > '2025-01-01'";

    public static List<ShopOrder> FindResult(IDbConnection connection)
    {
        return connection.Query<ShopOrder>(Sql).AsList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached automatically by the interface, containing the e-mail address of the user's account; it was ignored and not used in the translation.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, model name); it was ignored, except that the model name is used in this report."
  ],
  "assumptions": [
    "Shop.hbm.xml has no counterpart file in Dapper: its mapping is carried by the entity classes in Shop.cs, whose property names and types equal the column names and types, and by the schema-qualified table name in the SQL text. No separate mapping file is produced, and no mapping attributes are used, because the entity classes are required to be plain classes.",
    "The static class holding the query is named FindResultQuery, because C# does not allow a method to have the same name as its enclosing type (CS0542); the method itself is named FindResult, as the query is.",
    "The 'virtual' modifier, which NHibernate needs for proxies, is removed from the entity properties because Dapper does not need it.",
    "Non-nullable string properties are initialised with null! only to avoid nullable-reference warnings; their columns are NOT NULL, so Dapper always assigns a value.",
    "NHibernate renders the HQL string literal '2025-01-01' inline in the SQL, so the same literal is kept. SQL Server converts it implicitly to datetime2 as 2025-01-01 00:00:00.000; the form yyyy-MM-dd is independent of language and DATEFORMAT for datetime2. The query therefore returns the rows with PlacedAt strictly after midnight of 2025-01-01.",
    "The query selects the five mapped columns of ShopOrders under their own names instead of NHibernate's generated column aliases; the rows and values are the same.",
    "PlacedAt is read as a System.DateTime with Kind Unspecified, as NHibernate's DateTime type also returns it by default.",
    "No command timeout is set in the query method, so the timeout stays whatever the caller's environment provides.",
    "The result is buffered, which is Dapper's default, and returned as a List<ShopOrder>; no ORDER BY is added because the source query has none and the order of the rows is not compared."
  ]
}
```