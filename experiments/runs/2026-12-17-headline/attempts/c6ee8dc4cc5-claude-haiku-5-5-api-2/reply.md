FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int? CustomerId { get; set; }
    public string? Name { get; set; }
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrder
{
    public int? CompanyId { get; set; }
    public int? OrderId { get; set; }
    public int? CustomerId { get; set; }
    public DateTime? PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLine
{
    public int? CompanyId { get; set; }
    public int? OrderId { get; set; }
    public int? LineNumber { get; set; }
    public int? ProductId { get; set; }
    public string? Description { get; set; }
    public int Quantity { get; set; }
    public decimal? UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLineAllocation
{
    public int? CompanyId { get; set; }
    public int? OrderId { get; set; }
    public int? LineNumber { get; set; }
    public int? AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public int? ProductId { get; set; }
    public string? ProductName { get; set; }
    public string? Sku { get; set; }
    public decimal? UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopDepartment
{
    public int? DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string? Name { get; set; }
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProductLink
{
    public int? LinkId { get; set; }
    public int? FromProductId { get; set; }
    public int? ToProductId { get; set; }
}
```

FILE: FindCollectionParameterOverAnIntermediateResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCollectionParameterOverAnIntermediateResultMapper
{
    public static List<dynamic> FindCollectionParameterOverAnIntermediateResult(IDbConnection connection, List<int> ids)
    {
        const string sql = @"
    WITH LineCount AS (
        SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
        FROM {{schema}}.ShopOrderLines AS ol
        WHERE ol.ProductId IN @ids
        GROUP BY ol.CompanyId, ol.OrderId)
    SELECT o.CompanyId AS CompanyId, o.OrderId AS OrderId, lc.Lines AS Lines
    FROM {{schema}}.ShopOrders AS o
    JOIN LineCount AS lc ON lc.CompanyId = o.CompanyId AND lc.OrderId = o.OrderId
";

        return connection.Query(sql, new { ids }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes were written for all seven Java classes, since the task asks to translate every input file; only the query file is needed for the FindCollectionParameterOverAnIntermediateResult call. The entity classes ShopCustomer, ShopOrderLineAllocation, ShopProduct, ShopDepartment and ShopProductLink are not used by any query in this translation.",
    "Java Integer maps to int?, java.lang.String to string?, BigDecimal to decimal?, LocalDateTime to DateTime?, and the primitive types int and boolean to int and bool, all non-nullable. Java wrapper and reference types are treated as nullable because the input gives no nullability information.",
    "The resultMap elements in ShopMapper.xml define no query; they are represented only by the entity classes, so no query files were written for them.",
    "The SQL names the tables ShopOrderLines and ShopOrders directly, and the translation uses these names unchanged, with the placeholder {{schema}} written as the schema of each table. The entity classes were not mapped to these tables by attribute, since Dapper does not need it for the projection query.",
    "The MyBatis foreach over ids with open '(' and close ')' is translated as Dapper list expansion with 'IN @ids'. Dapper expands the list into the parenthesised parameter list.",
    "The parameter ids is typed as List<int>, matching the 'list of integers' in the specification.",
    "The query method returns List<dynamic> because the query returns a projection. Rows are obtained with the non-generic Query call and converted to a list, so the columns CompanyId, OrderId and Lines are available by these names.",
    "Difference in behaviour: MyBatis with an empty ids list produces an invalid 'IN ()' SQL statement, while Dapper with an empty list produces 'IN (NULL)' and returns no rows. The translation accepts an empty list and returns an empty result, which the caller should keep in mind when comparing results for an empty input.",
    "The class name FindCollectionParameterOverAnIntermediateResultMapper was chosen to match the source mapper name; the spec only fixes the method name and its parameters.",
    "The SQL text is kept identical to the source apart from the foreach replacement and the {{schema}} placeholder, and it is written as a verbatim string literal with no interpolation, so the placeholder braces are not treated as format markers."
  ]
}
```