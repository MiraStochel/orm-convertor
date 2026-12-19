FILE: Shop.cs | CSharpEntity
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

FILE: FindArithmeticInAProjection.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindArithmeticInAProjectionQuery
{
    public static List<dynamic> FindArithmeticInAProjection(IDbConnection connection)
    {
        const string sql = "SELECT [LineNumber], [Quantity] * [UnitPrice] AS [Total] FROM [{{schema}}].[ShopOrderLines]";
        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Column names of every table equal the property names of the input entity classes, since the input has no column mapping attributes.",
    "Table names are the names given in the [Table] attributes, placed in the schema {{schema}}; the SQL text writes the schema in brackets as [{{schema}}].",
    "The EF Core attributes [Key] and [PrimaryKey] have no Dapper counterpart and were dropped; [Table] was kept with its schema, as a plain annotation from System.ComponentModel.DataAnnotations.Schema, which is part of the base class library.",
    "The entity file Shop.cs holds all six entity classes in one file, in namespace Shop, with the same names and property types as the input.",
    "Non-nullable string properties were given the initializer string.Empty to avoid nullable-reference warnings under nullable reference types; nullable properties keep their ? annotation.",
    "The EF Core query selects LineNumber and Quantity * UnitPrice from ShopOrderLines with no filter, so the SQL has no WHERE clause and no parameters; the method therefore calls Query<dynamic>(sql) without a parameter object.",
    "The query file is named FindArithmeticInAProjection.cs and its class is FindArithmeticInAProjectionQuery, because a member cannot share the name of its enclosing type.",
    "The result rows are returned as dynamic (Dapper DapperRow) with the columns LineNumber and Total, as the caller requires; the row order is not guaranteed and is not compared.",
    "The multiplication is performed in SQL Server on the stored column types, as EF Core would translate it; no casting was added."
  ]
}
```