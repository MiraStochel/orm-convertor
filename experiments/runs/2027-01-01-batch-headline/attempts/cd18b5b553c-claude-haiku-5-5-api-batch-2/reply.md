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
            select c.CustomerId as CustomerId, c.Name + ' (' + c.Notes + ')' as Label
            from [{{schema}}].[ShopCustomers] c
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes of Shop.cs are translated into one file, Shop.cs, in file-scoped namespace Shop. Virtual modifiers are dropped (no proxies in Dapper). Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; nullable columns (ShopCustomer.Notes, ShopOrderLineAllocation.Notes, ShopDepartment.ParentDepartmentId) keep nullable types, matching the mapping (no not-null).",
    "Shop.hbm.xml has no C# file equivalent: Dapper has no mapping configuration and the task forbids configuration. Its table names (ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks), schema and column names are carried into the SQL text and the entity property names. The mapping's generators, composite keys and AnsiString type have no effect on the read query; AnsiString is read as string.",
    "Every table reference is written as [{{schema}}].[TableName], so the placeholder is replaced by the real schema.",
    "The HQL concat(...) is assumed to be rendered by NHibernate's MSSQL dialect as the '+' operator (VarArgsSQLFunction with '+'), so a NULL Notes yields a NULL Label. The translation therefore uses '+' with the same operands, which yields the same rows and values. If the source dialect rendered CONCAT(), rows with NULL Notes would differ.",
    "The HQL aliases CustomerId and Label are kept as column aliases; the query returns dynamic rows, as the caller requires, with no parameters.",
    "The method is named FindResult, as the source query is, and lives in the static class FindResultQuery; the class name is a free choice.",
    "Query results are not ordered, since the caller does not compare row order and the source HQL has no order by.",
    "Dapper's Query<dynamic> is used with default settings; no transaction, type handler or type map is added."
  ]
}
```