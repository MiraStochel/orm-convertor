FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
namespace Shop;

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
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindResult.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection, int minPrice)
    {
        const string sql =
            "SELECT p.ProductId AS ProductId, p.ProductName AS ProductName " +
            "FROM [{{schema}}].[ShopProducts] AS p " +
            "WHERE p.UnitPrice > @minPrice " +
            "ORDER BY p.UnitPrice DESC, p.ProductId ASC";

        return connection.Query(sql, new { minPrice }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not certain",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.cs is split into one entity file per class (seven files), all in namespace Shop; no Data Annotations or EF attributes are carried over because Dapper maps by column name and the tables are already in place.",
    "Each entity is mapped to its table by name: the table name is the class name without the 'Shop' prefix only where no other table is implied; the mapping is the SQL written in the query file, which references [{{schema}}].[ShopProducts] directly.",
    "Non-nullable string properties are initialised to string.Empty so that nullable reference types produce no warnings; this does not change the values read from the database, which are never NULL for those columns.",
    "The source query's parameter minPrice is declared as decimal in the input, but the task specification names it as an integer; the translation follows the specification and declares int minPrice. For integer inputs the comparison against DECIMAL(18,4) UnitPrice gives the same rows.",
    "The source uses the interpolated value {minPrice} as a parameter; the translation passes it as the named parameter @minPrice through Dapper's anonymous-object form.",
    "The source's unqualified {{schema}}.ShopProducts is written as [{{schema}}].[ShopProducts] with brackets, which is equivalent in SQL Server 2022.",
    "The ORDER BY clause is kept exactly as in the source (UnitPrice DESC, ProductId ASC) so that the row order is the same.",
    "The projection is returned as List<dynamic> with columns ProductId and ProductName, as the specification requires; the query does not use a typed row class because the source's ProductRow type is not part of the input.",
    "The query class is named FindResultQuery (the input names the file FindResult.query.cs and the method FindResult), and the method is FindResult as required by the specification.",
    "The entity types for the tables ShopOrder, ShopOrderLine, ShopOrderLineAllocation, ShopDepartment and ShopProductLink are translated even though no query uses them, because the task asks to translate every input file."
  ]
}
```