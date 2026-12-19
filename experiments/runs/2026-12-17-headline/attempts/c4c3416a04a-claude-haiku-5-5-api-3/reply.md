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
    [Column(Order = 0)]
    public int CompanyId { get; set; }

    [Key]
    [Column(Order = 1)]
    public int OrderId { get; set; }

    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    [Key]
    [Column(Order = 0)]
    public int CompanyId { get; set; }

    [Key]
    [Column(Order = 1)]
    public int OrderId { get; set; }

    [Key]
    [Column(Order = 2)]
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
    [Column(Order = 0)]
    public int CompanyId { get; set; }

    [Key]
    [Column(Order = 1)]
    public int OrderId { get; set; }

    [Key]
    [Column(Order = 2)]
    public int LineNumber { get; set; }

    [Key]
    [Column(Order = 3)]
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

        return connection.Query<dynamic>(sql, new { minPrice }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The minPrice parameter is declared as decimal, the type of the source query. The caller may pass an integer, which converts implicitly to decimal. The SQL comparison is unchanged.",
    "The source SQL was an interpolated string, so minPrice became a parameter. The translation uses the parameter @minPrice with Dapper's anonymous object.",
    "In the source, the interpolated text {{schema}} is written with doubled braces, which C# renders as the literal {schema}. The translation writes the placeholder {{schema}} in the bracketed schema position of the table name, as rule 4 directs.",
    "The source query has ORDER BY p.UnitPrice DESC, p.ProductId ASC, which is kept, so the row order matches.",
    "The projection returns List<dynamic> using connection.Query<dynamic>, and the column aliases ProductId and ProductName are kept. No ProductRow class is written because the input defines it only as a projection type.",
    "The query class is named FindNativeSqlInCodeQuery, because a class cannot share its name with a member method.",
    "The entity file keeps all seven input classes in one file, Shop.cs, with the Table attributes and the Key and Column(Order) attributes from System.ComponentModel.DataAnnotations(.Schema). The EF Core [PrimaryKey] attribute is replaced by Key and Column(Order) on the composite key properties, because the EF package is not allowed.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings. Their declared types are unchanged.",
    "Decimal parameters are sent by Dapper with the provider's inferred precision and scale. SQL Server compares them with the DECIMAL(18,4) column, which gives the same rows as the EF parameter.",
    "The entity classes have no navigation properties, because the input defines none, and the foreign keys of the database are not translated."
  ]
}
```