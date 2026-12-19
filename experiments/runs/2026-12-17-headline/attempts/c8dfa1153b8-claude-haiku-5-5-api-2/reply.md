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

FILE: FindCollectionParameter.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCollectionParameterQuery
{
    private const string Sql = """
        SELECT CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice
        FROM {{schema}}.ShopOrderLines
        WHERE ProductId IN @ids
        """;

    public static List<ShopOrderLine> FindCollectionParameter(IDbConnection connection, IEnumerable<int> ids)
    {
        return connection.Query<ShopOrderLine>(Sql, new { ids }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are all placed in one file, Shop.cs, in the namespace Shop; no attributes are used, because Dapper maps by column name and the table is named in the SQL text.",
    "Shop.hbm.xml has no Dapper counterpart; its table, schema, column and type information is carried by the entity property names and by the SQL text, which uses {{schema}}.ShopOrderLines.",
    "The HQL query is translated to a SELECT of all seven columns of ShopOrderLines with WHERE ProductId IN @ids; the query returns ShopOrderLine rows read by column name.",
    "The query class is named FindCollectionParameterQuery because a C# method cannot share the name of its enclosing class; the public method is FindCollectionParameter, as the caller expects.",
    "The ids argument is typed IEnumerable<int>, so a List<int> is accepted; Dapper expands the list for the IN @ids clause.",
    "An empty ids list: Dapper expands it to an empty set and returns no rows, while NHibernate may fail or behave differently; this is not compared by the caller's test set as far as I know.",
    "Non-nullable reference properties are initialised to string.Empty to avoid nullable warnings; nullable columns Notes and the ParentDepartmentId column are typed string? and int? respectively.",
    "The AnsiString mapping of Sku is translated to a C# string property.",
    "No virtual modifiers are kept, since the classes are plain entities.",
    "The composite keys of the NHibernate mapping are not expressed in C#, because Dapper does not need them for read-only queries.",
    "The caller supplies an open IDbConnection; the method does not open or close it."
  ]
}
```