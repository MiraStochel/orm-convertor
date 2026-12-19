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

FILE: FindConstantOfAMoment.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindConstantOfAMomentQuery
{
    private const string Sql = """
        SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
        FROM [{{schema}}].[ShopOrders] AS o
        WHERE o.[PlacedAt] > '2025-01-01'
        """;

    public static List<ShopOrder> FindConstantOfAMoment(IDbConnection connection)
        => connection.Query<ShopOrder>(Sql).ToList();
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model); exact version not reported by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The schema placeholder {{schema}} is written as the schema of the ShopOrders table in the SQL text, as [{{schema}}].[ShopOrders].",
    "Shop.hbm.xml has no translation file: its roles are not part of the allowed file roles, and Dapper has no mapping file. Its table, schema and column information is carried by the SQL text and by the property names of the entity classes. The other mappings (ShopCustomers, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks) have no query in the input, so no SQL refers to them.",
    "Shop.cs is translated to one entity file Shop.cs in namespace Shop containing all seven classes, with the same class and property names and the same types.",
    "The NHibernate 'virtual' modifiers are dropped, since Dapper needs no proxies. Non-nullable string properties get the initializer string.Empty so that the file compiles without nullable warnings; the database columns are NOT NULL for these properties, so no value changes.",
    "The HQL query is translated to a SELECT of the five mapped columns of ShopOrders in the order given by the caller (CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled), with no alias beyond 'o' and no parameters.",
    "The HQL string literal '2025-01-01' is kept as the same SQL string literal, so SQL Server converts it to the column's datetime type exactly as the NHibernate-generated SQL would. The literal is in ISO yyyy-mm-dd form, which I take to be read the same regardless of the server's language or DATEFORMAT setting.",
    "The method takes only the IDbConnection, because the source query has no parameters; the literal is part of the SQL text.",
    "Dapper maps the columns to the properties by name, case-insensitively. The method uses the default buffered query and returns a List of ShopOrder, so the row order is whatever SQL Server returns without ORDER BY, and the caller does not compare it.",
    "The connection is assumed to be open when passed in; the method does not open, close or wrap it in a transaction.",
    "The class holding the method is named FindConstantOfAMomentQuery so that it does not clash with the method name; the file is named FindConstantOfAMoment.cs after the query."
  ]
}
```