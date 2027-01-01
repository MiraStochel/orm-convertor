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
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<ShopOrderLine> FindResult(IDbConnection connection, IEnumerable<int> ids)
    {
        const string sql = "SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice] FROM [{{schema}}].[ShopOrderLines] WHERE [ProductId] IN @ids";

        return connection.Query<ShopOrderLine>(sql, new { ids }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not certain",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no Dapper counterpart and produces no output file; the table names and the schema {{schema}} are carried in the SQL text of the query.",
    "The seven entity classes from Shop.cs are translated into one file, Shop.cs, in file-scoped namespace Shop; the virtual modifiers are dropped because the classes are plain.",
    "Non-nullable string properties are initialised to string.Empty so that the build produces no nullable warnings; nullable columns (Notes, ParentDepartmentId) are declared as string? and int?.",
    "Sku (VARCHAR mapped as AnsiString in the source) is typed as string, and UnitPrice decimal(18,4) as decimal; DateTime2(3) is typed as DateTime.",
    "The query class is named FindResultQuery because a method cannot carry the same name as its enclosing class; the public static method is named FindResult as required.",
    "The ids parameter is typed IEnumerable<int>; Dapper expands it into the IN list. An empty list yields no rows, which is assumed to match the source query over the same data.",
    "The column names equal the property names, so no aliases are needed; the SELECT lists every column of ShopOrderLines in the order of the FindResult read sequence.",
    "The query uses no explicit using for System, System.Collections.Generic or System.Linq because the caller supplies them as implicit usings; only using Dapper and using System.Data are written.",
    "The SQL is a single string constant with the placeholder {{schema}} left in place for the later replacement; no transaction and no command timeout are set in the method, as the environment supplies them.",
    "The HQL entity ShopOrderLine is read into the ShopOrderLine entity class with no additional mapping of the composite key, since the source query returns whole entities read by their properties."
  ]
}
```