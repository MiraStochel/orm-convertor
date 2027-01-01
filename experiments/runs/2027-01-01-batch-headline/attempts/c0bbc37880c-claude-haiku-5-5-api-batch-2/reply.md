FILE: Shop.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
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

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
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
    private const string Sql = """
        SELECT lc.[Lines] AS [Lines], COUNT(*) AS [Orders]
        FROM (
            SELECT ol.[CompanyId], ol.[OrderId], COUNT(*) AS [Lines]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            GROUP BY ol.[CompanyId], ol.[OrderId]
        ) AS lc
        WHERE lc.[CompanyId] > 1
        GROUP BY lc.[Lines];
        """;

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The {{schema}} placeholder is written as the schema of every table: in the Table attributes and in the SQL text.",
    "The EF Core attribute [PrimaryKey] is dropped because it belongs to Microsoft.EntityFrameworkCore, which the build does not reference, and Dapper does not need key metadata. [Table] and [Key] are kept from System.ComponentModel.DataAnnotations(.Schema), which is part of the base class library and needs no package.",
    "All entity classes are kept in one file, Shop.cs, because the input has one file for them.",
    "Non-nullable string properties are initialised to string.Empty so that nullable reference type warnings do not appear. This changes no column mapping.",
    "The EF query filters on CompanyId > 1 after grouping by CompanyId and OrderId. CompanyId is a grouping key, so the filter can be applied inside the inner query or after it with the same rows. The translation applies it to the outer query on the inner alias.",
    "The Lines and Orders values are COUNT(*) results of type int, so the dynamic rows carry int values named Lines and Orders.",
    "The query class is named FindResultQuery, because the method must be named FindResult and it sits in a class of its own. The file keeps the input name FindResult.query.cs, which ends in .cs.",
    "The query has no parameters, so the method takes only the IDbConnection. Dapper is called with its default settings and no transaction is started.",
    "System.Linq and System.Collections.Generic come from the caller's implicit usings, so the query file does not repeat them."
  ]
}
```