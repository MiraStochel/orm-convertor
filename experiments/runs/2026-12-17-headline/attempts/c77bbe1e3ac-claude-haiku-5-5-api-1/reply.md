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

FILE: FindJoinBeyondEqualities.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindJoinBeyondEqualitiesQuery
{
    public static List<dynamic> FindJoinBeyondEqualities(IDbConnection connection)
    {
        const string sql = """
            SELECT p.ProductName AS ProductName, ol.Description AS Description
            FROM {{schema}}.ShopProducts AS p
            LEFT JOIN {{schema}}.ShopOrderLines AS ol
                ON ol.ProductId = p.ProductId AND ol.UnitPrice < p.UnitPrice
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no Dapper counterpart and is not translated to an output file; its table names, schema, column names and key structure are carried into the SQL text and the entity classes, and the request's 'nothing else' rule excludes configuration files.",
    "Each entity class is placed in one file, Shop.cs, with the namespace Shop as a file-scoped namespace; the virtual modifiers are dropped because the classes are plain.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; nullable columns (Notes, ParentDepartmentId) are typed string? and int?.",
    "Sku, mapped as AnsiString in the hbm file, is typed as string, since the entity property is named and typed after the column and Dapper maps it by name.",
    "The HQL 'left join ... with <condition>' is translated to a T-SQL LEFT JOIN whose ON clause is the same condition, so unmatched products still return one row with a NULL Description.",
    "The table references are {{schema}}.ShopProducts and {{schema}}.ShopOrderLines, the placeholder written literally as the schema prefix in the SQL text.",
    "The query takes no parameters, so the method has only the IDbConnection parameter and no anonymous parameter object is passed.",
    "The method returns List<dynamic> from Query<dynamic>(sql).ToList(); System.Linq is not repeated as a using directive because the caller supplies it as an implicit using.",
    "The query class is named FindJoinBeyondEqualitiesQuery because a static class cannot have a member with the same name as itself.",
    "Row order is not preserved by an explicit ORDER BY, since the input HQL has none and the caller does not compare order."
  ]
}
```