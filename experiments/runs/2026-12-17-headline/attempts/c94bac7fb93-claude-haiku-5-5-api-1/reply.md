FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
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
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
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
        const string sql = @"SELECT p.ProductId AS ProductId, p.ProductName AS ProductName FROM {{schema}}.ShopProducts AS p WHERE p.UnitPrice > @minPrice ORDER BY p.UnitPrice DESC, p.ProductId ASC";

        return connection.Query(sql, new { minPrice }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic language model; exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes are kept in one file, Shop.cs, with the six classes of the input; the [Table] annotations are kept with Schema = \"{{schema}}\" and the EF Core-only attributes ([Key], [PrimaryKey]) are removed because Dapper does not use them and the entity file must not reference Entity Framework.",
    "Non-nullable string properties are initialised to string.Empty so that nullable reference types produce no warning; nullable columns (Notes, ParentDepartmentId) keep their nullable types.",
    "The source query is an EF Core SqlQuery over ProductRow, which is not defined in the input; the translation returns List<dynamic> with the columns ProductId and ProductName, as the caller's specification for projections requires.",
    "The source interpolated string writes {{schema}}, which C# turns into the literal text {schema}; the translation writes {{schema}} in a verbatim SQL string, which the placeholder replacement turns into the real schema name.",
    "The source binds minPrice as decimal, so the translated parameter is decimal as well; the caller's integer argument converts implicitly to decimal, so the comparison against UnitPrice is the same as in the source.",
    "The SQL text is kept unchanged, with the interpolated value turned into the named parameter @minPrice of the Dapper anonymous object, which is the same parameterised comparison EF Core performs.",
    "The class holding the query method is named FindNativeSqlInCodeQuery, because a C# member cannot have the same name as its enclosing class.",
    "The method runs eagerly and returns a List<dynamic> in the order given by the SQL ORDER BY clause, instead of a deferred IQueryable.",
    "The ShopContext, the Query method name and its IQueryable signature are not reproduced, because the caller passes the open IDbConnection and the query file is the only query file required.",
    "The database column types are assumed to match the C# property types of the entity classes, as the input's EF Core model states."
  ]
}
```