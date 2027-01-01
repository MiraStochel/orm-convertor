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

FILE: FindResult.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice]
            FROM [{{schema}}].[ShopOrderLines]
            WHERE ([Quantity] > 5 OR [UnitPrice] >= 100.5)
              AND [Description] IS NOT NULL
              AND NOT ([ProductId] = 3)
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (made by Anthropic); exact version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The [PrimaryKey] attribute of Microsoft.EntityFrameworkCore was removed from ShopOrder, ShopOrderLine and ShopOrderLineAllocation, because it needs the EF Core package, which the build does not reference; the Microsoft.EntityFrameworkCore using was removed with it. Dapper does not use the key metadata.",
    "[Table] and [Key] come from System.ComponentModel.DataAnnotations(.Schema), which are part of the base class library, and were kept; every table attribute carries Schema = \"{{schema}}\".",
    "Column names equal the property names, so Dapper's default case-insensitive mapping reads every column into its property without aliases.",
    "The columns used by the filter (Quantity, UnitPrice, Description, ProductId) and the other columns of ShopOrderLines are NOT NULL in the existing table, as the non-nullable CLR types of the entity imply. Under that assumption the SQL three-valued logic gives the same rows as the C# predicate.",
    "The EF predicate is translated to: (Quantity > 5 OR UnitPrice >= 100.5) AND Description IS NOT NULL AND NOT (ProductId = 3). The literal 100.5m is written as the SQL literal 100.5; the query has no parameters, so the connection is the only argument.",
    "The method cannot share the name of its class (C# forbids it), so the static class is named FindResultQuery, and the method is FindResult as the task requires.",
    "The SQL is a C# raw string literal with the placeholder {{schema}} written inside square brackets, which the caller replaces textually before compilation.",
    "Non-nullable reference properties without an initializer (for example Name and Description) were kept as in the input; they produce nullable-reference warnings, not errors. Dapper assigns NULL to them without error if the column were ever NULL.",
    "Each entity class is written in its own file, named after the class; the file name of the query keeps the input name FindResult.query.cs, which ends in .cs.",
    "The query returns rows in no guaranteed order; the task states that the order is not compared, so no ORDER BY was added.",
    "The session and connection settings of the caller (SQL Server 2022, READ COMMITTED, no transaction) were taken as given; no hints or isolation changes were added."
  ]
}
```