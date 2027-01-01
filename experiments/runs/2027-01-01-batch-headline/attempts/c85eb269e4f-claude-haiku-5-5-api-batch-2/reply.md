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

FILE: FindResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = @"
SELECT p.ProductName AS ProductName, ol.Description AS Description
FROM [{{schema}}].[ShopProducts] AS p
LEFT JOIN [{{schema}}].[ShopOrderLines] AS ol
    ON ol.ProductId = p.ProductId
   AND p.ProductId IN (SELECT l.ProductId FROM [{{schema}}].[ShopOrderLines] AS l WHERE l.Quantity > 5);";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each Java entity class maps to a C# class of the same name in namespace Shop with properties named after the columns; the entity classes are plain DTOs for Dapper, with no mapping attributes, since Dapper maps by column name.",
    "Java Integer columns declared NOT NULL in the database (identity, keys, and other NOT NULL columns) map to int; the only nullable integer column, ShopDepartments.ParentDepartmentId, maps to int?; nullable NVARCHAR columns (ShopCustomers.Notes, ShopOrderLineAllocations.Notes) map to string?; NOT NULL string properties are initialised to string.Empty to satisfy nullable reference types.",
    "DECIMAL(18,4) maps to decimal, BIT maps to bool, DATETIME2(3) maps to DateTime (Kind not set; the process runs in UTC).",
    "The Java IdClass nested classes (ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) are not translated: Dapper has no identity map or composite key type, so the composite key columns are plain properties of the entity classes.",
    "The JPQL query FindResult.jpql is translated to T-SQL keeping its structure: the left join of ShopProducts to ShopOrderLines with the condition p.ProductId IN (subquery over ShopOrderLines with Quantity > 5) kept inside the ON clause, so products outside that set appear once with a NULL Description, as in the source.",
    "The JPQL entity names are mapped to their tables: ShopProduct to [{{schema}}].[ShopProducts], ShopOrderLine to [{{schema}}].[ShopOrderLines].",
    "FindResult returns List<dynamic> via connection.Query<dynamic>, which yields Dapper dynamic rows exposing the columns ProductName and Description; no parameters are needed.",
    "The static class holding the query method is named FindResultQuery, because a member cannot share the name of its enclosing class in C#; the method keeps the name FindResult.",
    "SQL Server accepts a subquery in a join ON clause, so the query is sent as written.",
    "The {{schema}} placeholder is written literally in every table reference, in the SQL text as well as in the entity files, and is replaced before compilation.",
    "The query file has no implicit-using dependencies beyond System, System.Collections.Generic and System.Linq; it uses the usings Dapper and System.Data explicitly."
  ]
}
```