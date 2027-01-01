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
    private const string Sql = """
        SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId], ol.[Description], ol.[Quantity], ol.[UnitPrice]
        FROM [{{schema}}].[ShopOrderLines] AS ol
        WHERE ol.[Quantity] > 1
          AND ol.[ProductId] IN (
              SELECT l2.[ToProductId]
              FROM [{{schema}}].[ShopProductLinks] AS l2
              WHERE l2.[FromProductId] = 3
                 OR l2.[FromProductId] IN (
                     SELECT l1.[ToProductId]
                     FROM [{{schema}}].[ShopProductLinks] AS l1
                     WHERE l1.[FromProductId] = 3))
        """;

    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated in this session)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All seven entity classes from Shop.cs are kept in one entity file named Shop.cs, in the file-scoped namespace Shop.",
    "The virtual modifiers are dropped, since Dapper needs plain public get/set properties; property names and types are kept and match the column names and types of the tables.",
    "Nullable reference types: non-nullable string properties are initialised to string.Empty to avoid nullable warnings; nullable columns (Notes, ParentDepartmentId) are declared as string? and int?.",
    "Entity classes carry no using directives; DateTime comes from the implicit System using supplied by the caller.",
    "The only query is FindResult, translated to a single SQL text in the query class FindResultQuery, in file FindResult.cs; the method name is FindResult and it takes only the IDbConnection.",
    "The HQL is translated to T-SQL with the same structure: the outer ShopOrderLine rows filtered by Quantity > 1 and ProductId IN the nested ToProductId subqueries over ShopProductLinks, the inner subquery being the FromProductId = 3 branch, with the same OR/IN nesting.",
    "The literals 1 and 3 are written inline in the SQL, as in the HQL; the query has no parameters, so no anonymous parameter object is passed to Dapper.",
    "The SQL selects the seven columns in the order the caller expects, with the table aliased ol and qualified with the schema placeholder {{schema}}.",
    "The query returns List<ShopOrderLine> built with Query<ShopOrderLine>(...).ToList(); the ToList call relies on the implicit System.Linq using supplied by the caller.",
    "Dapper default column-to-property mapping is relied on: names match exactly, and MatchNamesWithUnderscores is false.",
    "No repository class, configuration or connection string was produced, as required; the NHibernate mapping file is not translated into code beyond the entity shapes it implies, since Dapper needs no mapping file."
  ]
}
```