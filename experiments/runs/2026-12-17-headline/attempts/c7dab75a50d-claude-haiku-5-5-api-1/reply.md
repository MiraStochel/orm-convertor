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
    private const string Sql = @"
SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice]
FROM [{{schema}}].[ShopOrderLines]
WHERE [ProductId] IN @ids";

    public static List<ShopOrderLine> FindCollectionParameter(IDbConnection connection, List<int> ids)
    {
        return connection.Query<ShopOrderLine>(Sql, new { ids }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model; exact version not verifiable from inside this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The HQL 'from ShopOrderLine ol where ol.ProductId in (:ids)' is a non-polymorphic select of all ShopOrderLine rows whose ProductId is in the list; it maps to a SELECT over [{{schema}}].[ShopOrderLines] with the seven mapped columns, and the rows are whole ShopOrderLine entities.",
    "Dapper's 'IN @ids' with a List<int> expands the list into individual parameters, which matches NHibernate's 'in (:ids)' for a non-empty list.",
    "For an empty list, Dapper produces an IN over NULL and returns no rows; NHibernate's behaviour for an empty collection parameter is not reproduced exactly and is not verified.",
    "The row order is not guaranteed by either query, and the caller does not compare order, so no ORDER BY was added.",
    "The NHibernate mapping file Shop.hbm.xml has no Dapper equivalent: Dapper maps columns to properties by name, so the table, schema, key and type information is carried by the SQL text (with the {{schema}} placeholder) and by the property types; no mapping file, table attribute or configuration was produced, as the rules forbid configuration.",
    "The composite keys and foreign keys are not modelled in the entity classes, because Dapper does not track identity or relations; only the columns are mapped.",
    "The 'virtual' modifiers of the input properties were dropped, since Dapper needs neither lazy loading nor proxies.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; nullable columns (Notes, ParentDepartmentId) are typed string? and int? respectively.",
    "The query class is named FindCollectionParameterQuery because a class cannot share the name of its method; the method is FindCollectionParameter as required.",
    "The entity classes are all placed in one file, Shop.cs, in the namespace Shop, and the query file relies on the implicit usings System, System.Collections.Generic and System.Linq for List<T> and ToList().",
    "The SQL is written with bracketed T-SQL identifiers and the schema placeholder {{schema}} in the table name, as required."
  ]
}
```