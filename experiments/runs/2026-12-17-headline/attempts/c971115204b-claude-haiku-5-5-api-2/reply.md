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

FILE: FindRoundingAndSquareRoot.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindRoundingAndSquareRootQuery
{
    public static List<dynamic> FindRoundingAndSquareRoot(IDbConnection connection)
    {
        const string sql = """
            SELECT p.ProductId AS ProductId,
                   ROUND(p.UnitPrice, 0) AS RoundedPrice,
                   SQRT(p.UnitPrice) AS PriceRoot
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE ROUND(p.UnitPrice, 0) > 50
            """;

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are written one per file, named after the input classes; each carries a [Table] attribute with the table name and Schema = \"{{schema}}\" to keep the mapping visible. Dapper does not read this attribute.",
    "Dapper maps columns to properties by name, case-insensitively; the property names equal the column names, so no column mapping is needed.",
    "Types: Int32 -> int, Boolean -> bool, Decimal -> decimal, DateTime -> DateTime, String -> string, AnsiString -> string (varchar in SQL Server), nullable columns (Notes, ParentDepartmentId) -> nullable types.",
    "Non-nullable string properties are initialised to string.Empty so that nullable reference types produce no warnings.",
    "The mapping's identity and assigned generators, the composite keys and the cascade/not-null rules are not reproduced; the translation contains no insert, update or delete, and the input has no such queries.",
    "The only query is FindRoundingAndSquareRoot; it takes no parameters beyond the connection and uses the non-generic Dapper Query, returning List<dynamic>.",
    "The static class is named FindRoundingAndSquareRootQuery because a member cannot share the name of its enclosing type in C#; the method keeps the name FindRoundingAndSquareRoot.",
    "The HQL is translated to T-SQL on [{{schema}}].[ShopProducts] with alias p: round(x, 0) -> ROUND(x, 0), sqrt -> SQRT, and the where clause is kept as written. The column aliases match the HQL aliases.",
    "SQRT receives a decimal, which SQL Server converts implicitly to float, so PriceRoot is returned as a float (double); RoundedPrice is returned as decimal. These are the types NHibernate's dialect also produces, assumed from the function mappings.",
    "ROUND(x, 0) is assumed to behave identically to NHibernate's round for SQL Server (SQL Server rounding, half away from zero).",
    "No ORDER BY is added, since the row order is not compared.",
    "The schema placeholder is written in square brackets, [{{schema}}], in the SQL text; it is replaced before compilation.",
    "The implicit usings System, System.Collections.Generic and System.Linq are relied on for DateTime, List<T> and ToList(); the only explicit usings are Dapper, System.Data and System.ComponentModel.DataAnnotations.Schema.",
    "No repository class, configuration, connection string or database driver is included."
  ]
}
```