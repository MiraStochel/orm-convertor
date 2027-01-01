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

// Composite primary key: CompanyId, OrderId
[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

// Composite primary key: CompanyId, OrderId, LineNumber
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

// Composite primary key: CompanyId, OrderId, LineNumber, AllocationId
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
  "model": "Claude, by Anthropic (exact model version not stated in my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names, schema placeholder and column names are taken from the [Table] attributes and the property names; each property is assumed to map to a column of the same name in its table.",
    "Shop.cs is translated as one entity file containing all seven classes, keeping the input file name.",
    "The EF PrimaryKey attributes are dropped because they come from Microsoft.EntityFrameworkCore, which is not referenced; composite keys are recorded in comments. Dapper does not use key metadata, so the mapping is unchanged.",
    "[Key] and [Table] from System.ComponentModel.DataAnnotations(.Schema) are kept; they are part of the base class library and do not affect Dapper.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; the database values are still mapped by Dapper when the row is read.",
    "FindResult is translated to the SQL that EF Core generates for the projection: SELECT LineNumber, and a CASE expression returning N'bulk' when Quantity > 5 and N'single' otherwise, over all rows of ShopOrderLines with no filter and no ORDER BY.",
    "Quantity is assumed NOT NULL; if it were NULL, the CASE falls through to 'single', the same as the EF translation.",
    "The query class is named FindResultQuery (the input names only the method and the file); the method is FindResult(IDbConnection connection), returning List<dynamic> built by connection.Query(sql).ToList() with no parameters.",
    "The table is referenced as [{{schema}}].[ShopOrderLines], with the schema explicit because the login default schema is dbo and the tables are not in it.",
    "The Query<dynamic> rows are DapperRow objects whose members are named LineNumber and Volume, as the caller expects.",
    "No connection, transaction, timeout or Dapper setting is configured by the translation, as the environment requires."
  ]
}
```