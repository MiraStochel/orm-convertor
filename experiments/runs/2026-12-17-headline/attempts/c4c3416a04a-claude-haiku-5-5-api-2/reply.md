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

FILE: FindNativeSqlInCode.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindNativeSqlInCodeQuery
{
    public static List<dynamic> FindNativeSqlInCode(IDbConnection connection, int minPrice)
    {
        const string sql =
            "SELECT p.ProductId AS ProductId, p.ProductName AS ProductName " +
            "FROM [{{schema}}].[ShopProducts] AS p " +
            "WHERE p.UnitPrice > @minPrice " +
            "ORDER BY p.UnitPrice DESC, p.ProductId ASC";

        return connection.Query(sql, new { minPrice }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All entity classes from Shop.cs are kept in one entity file named Shop.cs in namespace Shop; the EF-specific [PrimaryKey] attributes and the Microsoft.EntityFrameworkCore using are removed, while the plain data annotations [Table] (with Schema = {{schema}}) and [Key] are kept. Dapper does not use them for mapping.",
    "Property names and types are kept as in the input (string, string?, int, int?, decimal, bool, DateTime). Non-nullable reference properties keep the input's form, so the compiler may emit nullable warnings but no errors.",
    "The query source file defines ProductRow, which is not in the input. It is replaced by a dynamic projection as the spec requires, so no ProductRow entity is generated.",
    "The query is a projection, so the method returns List<dynamic> built with connection.Query(sql, new { minPrice }).ToList().",
    "The C# class holding the method is named FindNativeSqlInCodeQuery, because a member cannot have the same name as its enclosing class.",
    "The spec gives minPrice as an integer, while the source parameter is decimal. The translation uses int as specified; the comparison p.UnitPrice > @minPrice is numerically the same, since SQL Server converts the int to decimal exactly.",
    "The EF interpolated parameter {minPrice} becomes the Dapper named parameter @minPrice.",
    "The SQL keeps the source's SELECT columns, aliases, WHERE and ORDER BY clauses; the table is written as [{{schema}}].[ShopProducts], with {{schema}} substituted before compilation as required.",
    "The FK and PK constraints in the database are not used by the translated code, which reads only the query."
  ]
}
```