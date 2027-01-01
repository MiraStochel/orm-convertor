FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; }
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;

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
    public string Description { get; set; }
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
    public string ProductName { get; set; }
    public string Sku { get; set; }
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
    public string Name { get; set; }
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

FILE: FindResultQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = """
        SELECT p.ProductName AS ProductName, ol.Description AS Description
        FROM [{{schema}}].[ShopProducts] AS p
        LEFT JOIN [{{schema}}].[ShopOrderLines] AS ol
            ON ol.ProductId = p.ProductId AND ol.UnitPrice < p.UnitPrice
        """;

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each entity class is written to its own file, named after the class; the entity classes carry no NHibernate virtual modifiers, since Dapper does not need them.",
    "Entity property names equal column names, so Dapper's default name matching (MatchNamesWithUnderscores false, case-insensitive) maps every column without configuration.",
    "Property types are kept as in the input. Non-nullable reference properties (string) give nullable-reference warnings under NRT, but no errors; no initializers were added so that the mapping stays as in the input.",
    "Shop.hbm.xml has no code to translate for Dapper: its table names and schema are carried into the SQL text as [{{schema}}].[Table], and its key and type information is carried by the entity classes. No mapping file is produced, since the reply must contain no configuration.",
    "The HQL 'left join ShopOrderLine ol with <condition>' is an ad hoc entity join with no mapped association, so it is translated to a SQL LEFT JOIN whose ON clause is the HQL with-condition, with both tables qualified by {{schema}}.",
    "The HQL aliases ProductName and Description are kept as column aliases, so the dynamic rows carry exactly these names; Description is NULL for products with no matching order line, as in the left join.",
    "FindResult takes no parameters and returns List<dynamic> built from Query<dynamic>(...).ToList(); row order is not compared, so no ORDER BY is added.",
    "The query uses SQL Server T-SQL with bracketed identifiers, which is valid under the stated session defaults (QUOTED_IDENTIFIER on) and the collation given.",
    "The file names for the query use the class name FindResultQuery, since the method name FindResult cannot be the class name as well; the method name FindResult is kept."
  ]
}
```