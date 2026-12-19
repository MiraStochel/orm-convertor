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
    [Key]
    public int CompanyId { get; set; }
    [Key]
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    [Key]
    public int CompanyId { get; set; }
    [Key]
    public int OrderId { get; set; }
    [Key]
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    [Key]
    public int CompanyId { get; set; }
    [Key]
    public int OrderId { get; set; }
    [Key]
    public int LineNumber { get; set; }
    [Key]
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

FILE: FindNativeSqlInCode.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindNativeSqlInCodeQuery
{
    public static List<dynamic> FindNativeSqlInCode(IDbConnection connection, decimal minPrice)
    {
        const string sql = "SELECT p.ProductId AS ProductId, p.ProductName AS ProductName FROM [{{schema}}].[ShopProducts] AS p WHERE p.UnitPrice > @minPrice ORDER BY p.UnitPrice DESC, p.ProductId ASC";
        return connection.Query(sql, new { minPrice }).ToList();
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
    "The entity classes are all in one file, Shop.cs, with the Table attributes kept and Schema set to {{schema}}.",
    "The EF-only [PrimaryKey] attribute is dropped because it needs Microsoft.EntityFrameworkCore, which is not referenced. Each primary-key property of the composite-key classes is marked with [Key] instead, in declaration order, which matches the key order in the database.",
    "Entity string properties that are non-nullable get a default of string.Empty to avoid nullable warnings. This does not change the mapping.",
    "The source query uses {{schema}} inside a C# interpolated string, which would produce the literal text {schema}. The translation writes the real schema placeholder [{{schema}}].[ShopProducts] in the SQL text, as the rules require.",
    "The source parameter minPrice is decimal, so the translated parameter keeps the type decimal. The caller's integer argument converts implicitly to decimal. Dapper sends the value as a parameter, as EF Core's interpolated SqlQuery does.",
    "The SQL text is kept as written in the source, including the column aliases and the ORDER BY clause, so the row order matches.",
    "The query method returns List<dynamic> because the query returns a projection. The method uses Dapper's non-generic Query and materializes the result with ToList().",
    "The query class is named FindNativeSqlInCodeQuery. The file name FindNativeSqlInCode.query.cs is kept from the input.",
    "The ProductRow type and the ShopContext type from the source are not translated, because the spec asks for dynamic rows and no context exists in Dapper code.",
    "The Dapper parameter name @minPrice matches the anonymous-object property minPrice.",
    "The entity classes are not used by the query, since the only query returns a projection."
  ]
}
```