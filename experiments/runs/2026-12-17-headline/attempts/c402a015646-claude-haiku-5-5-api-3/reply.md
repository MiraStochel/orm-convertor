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

FILE: FindRoundingAndSquareRoot.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindRoundingAndSquareRootQuery
{
    public static List<dynamic> FindRoundingAndSquareRoot(IDbConnection connection)
    {
        return connection.Query<dynamic>(@"
SELECT p.[ProductId] AS [ProductId],
       ROUND(p.[UnitPrice], 0) AS [RoundedPrice],
       SQRT(p.[UnitPrice]) AS [PriceRoot]
FROM [{{schema}}].[ShopProducts] AS p
WHERE ROUND(p.[UnitPrice], 0) > 50
").ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic model; exact version not stated by the model)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The mapping file Shop.hbm.xml has no Dapper counterpart and no configuration may be emitted, so it is not translated into a file; its table, schema and column mappings are carried by the entity classes' property names and by the table and column names written in the SQL text.",
    "All entity classes are kept in one file, Shop.cs, in the file-scoped namespace Shop, with the class and property names of the input. The virtual modifiers are dropped because they are NHibernate proxy requirements.",
    "Non-nullable reference-type properties are initialised to string.Empty to avoid nullable warnings; nullable properties keep their input types (string?, int?).",
    "Entity classes take their types from the input: DateTime, bool, decimal, int and string, with Sku mapped to string because the AnsiString type is an NHibernate concept.",
    "The HQL file is translated to one query, FindRoundingAndSquareRoot, whose method takes only the IDbConnection, because the HQL has no parameters.",
    "The query class is named FindRoundingAndSquareRootQuery, because a member with the same name as its enclosing type is a compile error in C#; the method keeps the name FindRoundingAndSquareRoot.",
    "HQL round(UnitPrice, 0) is translated to T-SQL ROUND(UnitPrice, 0), which keeps the decimal argument type, and HQL sqrt is translated to T-SQL SQRT; SQRT on a DECIMAL argument converts implicitly to FLOAT, so PriceRoot arrives as a double in the dynamic row.",
    "The projection columns are named by the aliases ProductId, RoundedPrice and PriceRoot, and the rows are returned as List<dynamic> via Query<dynamic>.",
    "The WHERE clause round(p.UnitPrice, 0) > 50 is kept as a comparison on the database-side ROUND result, so the same rows are selected as by the NHibernate query.",
    "The table reference uses the schema placeholder {{schema}} inside a plain (non-interpolated) string, so the placeholder is left intact for the later replacement.",
    "The SQL uses the table ShopProducts, which is the table mapped by the entity ShopProduct; the query is run against the open connection without transaction handling, which the caller supplies."
  ]
}
```