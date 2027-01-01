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
    public string Name { get; set; }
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
    public string Description { get; set; }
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
    public string ProductName { get; set; }
    public string Sku { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; }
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
        const string sql = "SELECT [ol].[Description] AS [Text], [ol].[Quantity] AS [Qty] FROM [{{schema}}].[ShopOrderLines] AS [ol]";
        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes are all kept in one file, Shop.cs, with the namespace Shop; every [Table] annotation keeps its name and gets Schema = \"{{schema}}\".",
    "The EF Core [PrimaryKey] attributes on ShopOrder, ShopOrderLine and ShopOrderLineAllocation were removed, because they come from Microsoft.EntityFrameworkCore, which the build does not reference. Dapper does not need key attributes, so the mapping is unchanged. The composite keys are not declared in the translation.",
    "The using directive for Microsoft.EntityFrameworkCore was removed. The [Key] and [Table] attributes stay, because they come from System.ComponentModel.DataAnnotations and System.ComponentModel.DataAnnotations.Schema, which are part of the framework.",
    "The entity properties keep the types and nullability of the input. Non-nullable reference properties without initializers may produce nullable-reference warnings, but no errors.",
    "The column names equal the property names, because the input has no Column attributes and Dapper is used with default settings (no underscore matching), so Dapper maps columns to properties by exact name (case-insensitive).",
    "FindResult is translated to the SQL text SELECT [ol].[Description] AS [Text], [ol].[Quantity] AS [Qty] FROM [{{schema}}].[ShopOrderLines] AS [ol]. It has no filter, no join and no ordering, which matches the EF query, which has none either. The order of rows is not compared.",
    "The method is placed in a static class named FindResultQuery, because the input names the query FindResult and the method must be public static. The method takes IDbConnection connection only and returns List<dynamic>, using connection.Query(sql).ToList().",
    "The query file name FindResult.query.cs is kept from the input, since it already ends in .cs."
  ]
}
```