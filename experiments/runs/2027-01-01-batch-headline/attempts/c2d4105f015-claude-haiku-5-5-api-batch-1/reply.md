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

FILE: FindResult.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = @"
SELECT [ol].[LineNumber] AS [LineNumber],
       CASE WHEN [ol].[Quantity] > 5 THEN N'bulk' ELSE N'single' END AS [Volume]
FROM [{{schema}}].[ShopOrderLines] AS [ol];";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are plain classes with get/set properties and no EF or DataAnnotations attributes, because Dapper does not use them; the schema {{schema}} therefore appears only in the SQL text of the query.",
    "All seven entity classes from Shop.cs are kept in one entity file named Shop.cs, in the file-scoped namespace Shop, with no using directives (DateTime, decimal and string come from the implicit System usings).",
    "Non-nullable string properties are initialized to string.Empty to avoid nullable warnings; nullable columns (Notes, ParentDepartmentId) keep the nullable types string? and int?.",
    "The FindResult source query has no parameters and no filter, so the SQL reads every row of [{{schema}}].[ShopOrderLines] with no DISTINCT, which matches the EF query's row set.",
    "The EF conditional ol.Quantity > 5 ? \"bulk\" : \"single\" is translated to CASE WHEN [Quantity] > 5 THEN N'bulk' ELSE N'single' END; Quantity is NOT NULL, so no null case arises.",
    "Column names in the result are LineNumber (int) and Volume (nvarchar), as the dynamic rows are read by those names in that order.",
    "The method returns List<dynamic> built with connection.Query(sql).ToList(); no parameters object is passed because the source query takes none.",
    "The query class is named FindResultQuery, since the query method FindResult cannot share its name with the class holding it.",
    "Dapper's default buffered reading is used; no command timeout, transaction or type handler is set, as the caller requires.",
    "The input file FindResult.query.cs is kept under the same name, which ends in .cs as required for the CSharpQuery role.",
    "The exact model version is not reliably known to me, so it is stated without a version number."
  ]
}
```