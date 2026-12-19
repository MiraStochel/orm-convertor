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

FILE: FindConstantOfAMoment.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindConstantOfAMomentQuery
{
    public static List<ShopOrder> FindConstantOfAMoment(IDbConnection connection)
    {
        const string sql = """
            SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.[PlacedAt] > '2025-01-01'
            """;

        return connection.Query<ShopOrder>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes of Shop.cs are kept in one file with the same class and property names; the NHibernate 'virtual' modifiers are dropped because Dapper needs no proxies.",
    "Non-nullable string properties are initialised to string.Empty so that the entity files compile without nullable-reference warnings; the database columns are NOT NULL, so no database value is changed by this.",
    "The using System; directive of the input is omitted because System is one of the implicit usings supplied by the caller.",
    "Shop.hbm.xml has no file in the translation: the mapping is carried by the entity class names, the property names (which equal the column names, so Dapper maps them by name) and the table and column names written in the SQL text. The answer contains only the file kinds the task names, so no mapping file is produced.",
    "The HQL query 'from ShopOrder o where o.PlacedAt > '2025-01-01'' is translated to a SELECT over [{{schema}}].[ShopOrders] with the same literal '2025-01-01' in the WHERE clause. SQL Server converts this literal implicitly to DATETIME2 at midnight, which is also what NHibernate emits for an HQL string literal compared with a DateTime property; the yyyy-mm-dd form is unambiguous across language and DATEFORMAT settings.",
    "The SELECT lists the five columns explicitly, in the field order the caller expects (CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled), instead of NHibernate's generated column list; the rows returned are the same because the table has exactly these columns.",
    "The query class is named FindConstantOfAMomentQuery and holds the method FindConstantOfAMoment(IDbConnection connection), which takes no other argument because the source query has no parameters.",
    "The rows are materialised with Query<ShopOrder>(sql).ToList(); the ToList extension comes from the implicit System.Linq using. The result is a list of detached entities; NHibernate's session tracking and change detection have no counterpart here, and the query does not write.",
    "The SQL text uses a C# raw string literal with the {{schema}} placeholder inside it, which is not interpolated, so the placeholder reaches the SQL text as written and is replaced before compilation.",
    "The other queries, tables and foreign keys of the database are not used by this query and therefore have no translation beyond the entity classes."
  ]
}
```