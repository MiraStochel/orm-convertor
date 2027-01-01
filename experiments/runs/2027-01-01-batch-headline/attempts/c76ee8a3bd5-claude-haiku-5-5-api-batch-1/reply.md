FILE: Shop.cs | CSharpEntity
```csharp
using System;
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
    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        const string sql =
            "SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice] " +
            "FROM [{{schema}}].[ShopOrderLines] " +
            "WHERE (([Quantity] > 5) OR ([UnitPrice] >= 100.5)) " +
            "AND ([Description] IS NOT NULL) " +
            "AND NOT ([ProductId] = 3)";

        return connection.Query<ShopOrderLine>(sql, new { }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.cs is translated to one entity file Shop.cs holding all seven entity classes in the namespace Shop.",
    "The EF-only PrimaryKey attributes are dropped because the EF package is not allowed in the build; the System.ComponentModel.DataAnnotations Table and Key attributes (part of the base class library) are kept, with {{schema}} in the Table annotations.",
    "Non-nullable string properties are initialized to string.Empty so that nullable reference types produce no warnings; the mapping is unchanged.",
    "FindResult.query.cs is translated to the static class FindResultQuery with the method FindResult(IDbConnection connection), which returns List<ShopOrderLine>; the query has no parameters, so Dapper receives an empty anonymous object.",
    "The SQL keeps the source predicate exactly: (Quantity > 5 OR UnitPrice >= 100.5) AND Description IS NOT NULL AND NOT (ProductId = 3). The literal 100.5m is written as 100.5 in T-SQL, which compares exactly against DECIMAL(18,4).",
    "The Description IS NOT NULL test is kept although the column is NOT NULL, to mirror the source; it is always true.",
    "No ORDER BY is added, since the order of rows is not compared.",
    "All seven columns are listed explicitly, so Dapper maps them by name to the entity properties; the default case-sensitive-off name matching of Dapper is relied upon.",
    "The schema placeholder {{schema}} is written in every table reference, in the Table annotations and in the SQL text.",
    "Entity-tracking behavior of EF (identity resolution, change tracking) has no Dapper counterpart; the returned values are the same, but the objects are untracked."
  ]
}
```