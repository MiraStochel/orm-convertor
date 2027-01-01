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

FILE: FindResult.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = @"
SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId], ol.[Description], ol.[Quantity], ol.[UnitPrice]
FROM [{{schema}}].[ShopOrderLines] AS ol
WHERE ol.[Quantity] > 1
  AND ol.[ProductId] IN (
        SELECT l2.[ToProductId]
        FROM [{{schema}}].[ShopProductLinks] AS l2
        WHERE l2.[FromProductId] = 3
           OR l2.[FromProductId] IN (
                SELECT l1.[ToProductId]
                FROM [{{schema}}].[ShopProductLinks] AS l1
                WHERE l1.[FromProductId] = 3))";

    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql, new { }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no Dapper counterpart and produces no file; its table, schema, column, key and type information is carried by the entity classes (property names and types), the [Table] annotations and the column lists of the SQL text.",
    "Each entity class is written to its own file named after the class; the [Table(\"...\", Schema = \"{{schema}}\")] annotation from System.ComponentModel.DataAnnotations.Schema is only documentation for this translation, since Dapper does not read it.",
    "The NHibernate 'virtual' modifiers are dropped, because the classes are plain and Dapper needs no proxies.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; nullable columns (Notes, ParentDepartmentId) map to string? and int?.",
    "AnsiString (Sku, VARCHAR(32)) maps to string, and DECIMAL(18,4) maps to decimal, as in the input.",
    "DATETIME2(3) maps to DateTime without a Kind; Dapper returns DateTime values as the SQL Server client delivers them.",
    "The HQL query 'from ShopOrderLine ol where ...' was translated by hand into T-SQL: the entity is read from [{{schema}}].[ShopOrderLines], and the subqueries read from [{{schema}}].[ShopProductLinks]. The nesting and the or/and precedence of the HQL are kept as written. The query has no parameters, so the anonymous parameter object is empty.",
    "Each row is one ShopOrderLines row, since the query has no joins and the composite key makes each row unique, so no DISTINCT is needed.",
    "The query class is named FindResultQuery, because a static class cannot have a member with its own name (FindResult), and it is kept in the file FindResult.cs. The public method is FindResult(IDbConnection connection), as the calling convention requires.",
    "The column list in the SELECT matches the order given by the caller (CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice), and the entity properties have the same names as the columns, so Dapper maps them without aliases.",
    "The SQL literal uses the schema placeholder {{schema}} inside the verbatim string, as the rules require; it is not interpolated.",
    "No using directives for implicit namespaces (System, System.Collections.Generic, System.Linq) are written, because the caller supplies them.",
    "No connection string, repository, or configuration is created; the method only uses the connection it is given."
  ]
}
```