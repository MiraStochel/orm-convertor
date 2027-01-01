FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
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
    public string Description { get; set; } = string.Empty;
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProductLinks", Schema = "{{schema}}")]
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
    private const string Sql = """
        SELECT d.[DepartmentId], d.[ParentDepartmentId], d.[Name]
        FROM [{{schema}}].[ShopDepartments] AS d
        WHERE d.[DepartmentId] < ALL (
            SELECT c.[ParentDepartmentId]
            FROM [{{schema}}].[ShopDepartments] AS c
            WHERE c.[DepartmentId] > d.[DepartmentId])
        """;

    public static List<ShopDepartment> FindResult(IDbConnection connection)
    {
        return connection.Query<ShopDepartment>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact model version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPQL query FindResult is translated to T-SQL as a correlated 'DepartmentId < ALL (subquery)' with the same three-valued logic: ALL over an empty subquery is true, a NULL ParentDepartmentId in the subquery yields UNKNOWN, and only TRUE rows are returned, as the source query does.",
    "The query class is named FindResultQuery because a C# class cannot share its name with the method FindResult inside it; the method keeps the name FindResult and takes only IDbConnection connection.",
    "The query returns whole ShopDepartment entities: the SELECT lists DepartmentId, ParentDepartmentId and Name in that order, and Dapper maps them to the properties by name, case-insensitively, under the default settings.",
    "Column types: INT maps to int, nullable INT to int?, NVARCHAR/VARCHAR to string (string? where the column is NULL), DECIMAL(18,4) to decimal, BIT to bool, DATETIME2(3) to DateTime.",
    "Non-nullable reference-type properties are initialised to string.Empty to keep nullable reference types warning-free; the entity classes carry no key attributes because Dapper does not need them.",
    "The [Table] attribute from System.ComponentModel.DataAnnotations.Schema is written only to carry the schema placeholder as a table annotation; Dapper does not read it, and the SQL text names the schema directly.",
    "The SQL text uses the placeholder {{schema}} for every table, in square brackets, as required.",
    "The query uses the connection as given and begins no transaction; the rows are materialised with ToList() from the implicit System.Linq using.",
    "The Java composite-key inner classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) have no Dapper counterpart and are not translated, because Dapper maps by column name and needs no identifier class."
  ]
}
```