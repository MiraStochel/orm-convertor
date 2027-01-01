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
    private const string Sql = """
        SELECT ol.[Description] AS [Text], o.[CustomerId] AS [CustomerId]
        FROM [{{schema}}].[ShopOrderLines] AS ol
        INNER JOIN [{{schema}}].[ShopOrders] AS o
            ON o.[CompanyId] = ol.[CompanyId] AND o.[OrderId] = ol.[OrderId]
        WHERE o.[CustomerId] > 0
        """;

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no Dapper counterpart: Dapper has no mapping file and the task allows no configuration, so the table and schema mapping is expressed in the SQL text (with [{{schema}}] written in place of the schema) and the file is not translated into a separate output.",
    "All entity classes are kept in one file, Shop.cs, in the namespace Shop. The 'virtual' modifiers are dropped because Dapper does not need them.",
    "Non-nullable string properties are initialized to string.Empty so that nullable reference type warnings do not arise; nullable columns (Notes, ParentDepartmentId) keep the nullable types string? and int?.",
    "The HQL query uses a theta join with a WHERE clause; it is translated to an equivalent INNER JOIN with the same join conditions and the same filter CustomerId > 0, which returns the same rows.",
    "The query returns a projection, so the method returns List<dynamic> built from connection.Query(sql).ToList(), with the columns aliased as Text and CustomerId. It takes no parameters beyond the connection.",
    "The query class is named FindResultQuery because a member cannot have the same name as its enclosing type, and the method keeps the name FindResult.",
    "Columns are referenced as they are named in the tables, with schema-qualified table names; the aliases AS [Text] and AS [CustomerId] are written in brackets to be explicit.",
    "The SQL is not executed and no result was compared; the equivalence of the rows rests on the reading of the HQL and the table definitions."
  ]
}
```