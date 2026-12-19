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

FILE: FindQuantifiedComparisonOverAny.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindQuantifiedComparisonOverAnyQuery
{
    public static List<ShopDepartment> FindQuantifiedComparisonOverAny(IDbConnection connection)
    {
        const string sql = """
            SELECT d.[DepartmentId], d.[ParentDepartmentId], d.[Name]
            FROM [{{schema}}].[ShopDepartments] AS d
            WHERE d.[ParentDepartmentId] < ANY (
                SELECT c.[DepartmentId]
                FROM [{{schema}}].[ShopDepartments] AS c
                WHERE c.[ParentDepartmentId] = d.[DepartmentId])
            """;

        return connection.Query<ShopDepartment>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The HQL 'some' quantifier is the SQL ANY quantifier (SOME is an equivalent synonym); T-SQL accepts 'expression < ANY (subquery)' directly, so the query keeps the HQL shape.",
    "NULL semantics are preserved: a department with NULL ParentDepartmentId yields an unknown comparison and is excluded, and a department with no children yields an empty subquery and is excluded, as in HQL.",
    "The query returns the whole ShopDepartments row, selected in the order DepartmentId, ParentDepartmentId, Name, and is mapped to the ShopDepartment entity by property names, which equal the column names.",
    "The query class is named FindQuantifiedComparisonOverAnyQuery because a C# method cannot have the same name as its enclosing class; the public static method keeps the required name FindQuantifiedComparisonOverAny.",
    "The query takes no parameters beyond the connection, as the caller specification states, so no anonymous parameter object is passed to Dapper.",
    "Each entity class is written to its own file, covering all seven classes of Shop.cs, though only ShopDepartment is used by the translated query.",
    "The 'virtual' modifiers are dropped because NHibernate proxies are not needed with Dapper; non-nullable reference properties are initialised to string.Empty to satisfy nullable reference types; nullable columns map to nullable types (string?, int?).",
    "Each entity carries a Table attribute from System.ComponentModel.DataAnnotations.Schema with the table name and the {{schema}} placeholder; Dapper does not use it, and the attribute type belongs to the .NET 10 shared framework, so no extra package is needed.",
    "The NHibernate mapping details (identity and assigned generators, composite keys) are not translated into code: Dapper needs no key metadata, and the methods receive explicit SQL.",
    "Type mappings: INT to int, NVARCHAR and VARCHAR to string, DECIMAL to decimal, BIT to bool, DATETIME2 to DateTime, and nullable columns to nullable types.",
    "The method does not open, close or dispose the connection; the caller owns it.",
    "The input contains only one query, so only one query file is produced."
  ]
}
```