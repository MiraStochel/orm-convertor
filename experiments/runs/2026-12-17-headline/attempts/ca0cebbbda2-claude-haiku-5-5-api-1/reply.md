FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }
    public string Name { get; set; }
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public string Sku { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; }
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindCaseInAProjection.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCaseInAProjectionQuery
{
    public static List<dynamic> FindCaseInAProjection(IDbConnection connection)
    {
        const string sql = "SELECT [ol].[LineNumber] AS [LineNumber], CASE WHEN [ol].[Quantity] > 5 THEN N'bulk' ELSE N'single' END AS [Volume] FROM [{{schema}}].[ShopOrderLines] AS [ol]";
        return connection.Query<dynamic>(sql).AsList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each entity class is written to its own file, named after the class; all share the namespace Shop.",
    "The EF-only [PrimaryKey] attribute is dropped because Dapper and System.ComponentModel.DataAnnotations do not provide it. The composite keys are not expressed in the entity classes; Dapper does not need them for these queries.",
    "[Table] (with Schema = \"{{schema}}\") and [Key] are kept from System.ComponentModel.DataAnnotations(.Schema), which are part of the .NET base class library and need no package.",
    "Non-nullable reference properties without initializers (for example Name, Description) are kept as in the input; under nullable reference types this yields compiler warnings (CS8618), not errors.",
    "FindCaseInAProjection is a single SELECT over ShopOrderLines with no ORDER BY, matching the EF query, which also has no ordering; the order of rows is not compared.",
    "The EF projection with the conditional is translated to a T-SQL CASE expression returning N'bulk' or N'single' as the Volume column; the column LineNumber is read from ShopOrderLines.LineNumber.",
    "The query method returns List<dynamic> via Dapper's dynamic mapping and AsList(); the static class is named FindCaseInAProjectionQuery and the file keeps the source name FindCaseInAProjection.query.cs.",
    "The schema placeholder {{schema}} is written inside SQL brackets as [{{schema}}] in the SQL text and in the Table attributes as the Schema argument.",
    "The query method uses no parameters, so no anonymous parameter object is passed to Dapper.",
    "The implicit usings System, System.Collections.Generic and System.Linq supplied by the caller are relied upon for List<T>; they are not repeated in the files."
  ]
}
```