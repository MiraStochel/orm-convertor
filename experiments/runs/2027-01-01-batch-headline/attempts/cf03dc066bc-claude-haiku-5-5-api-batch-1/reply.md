FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;

namespace Shop;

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
namespace Shop;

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
namespace Shop;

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
namespace Shop;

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
namespace Shop;

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = @"
SELECT c.[CustomerId] AS [CustomerId],
       (c.[Name] + N' (' + c.[Notes] + N')') AS [Label]
FROM [{{schema}}].[ShopCustomers] AS c";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated here)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each entity class is written to its own file, named after the class; the input's single Shop.cs is split accordingly. The namespace is the file-scoped Shop.",
    "The virtual modifiers of the NHibernate entities are dropped, since the classes are plain and Dapper needs no proxies. Property names and the nullability of each column are kept: string? for Notes and ShopOrderLineAllocation.Notes, int? for ShopDepartment.ParentDepartmentId.",
    "Non-nullable string properties are initialised to string.Empty so that the entity files compile without nullable warnings; Dapper overwrites them with the column values.",
    "ShopOrder.cs carries 'using System;' for DateTime, although the caller's implicit usings would cover it.",
    "The decimal columns DECIMAL(18,4) map to decimal, the DATETIME2(3) column to DateTime, the BIT columns to bool, and the VARCHAR(32) Sku to string.",
    "The only query in the input is FindResult.hql. Its HQL is translated to T-SQL by hand: the selected columns are CustomerId and Label, and the table is [{{schema}}].[ShopCustomers].",
    "concat(c.Name, ' (', c.Notes, ')') is translated with the + operator, the form in which NHibernate's concat function is normally rendered for SQL Server (from memory, not verified). So Label is NULL when Notes is NULL, as the source is assumed to return. If the source instead renders CONCAT(), Label would read 'Name ()' for a NULL Notes and the translation would differ on those rows.",
    "Literal parts are written as N' (' and N')' to match the NVARCHAR columns; the result of the + chain is NVARCHAR and cannot be truncated, since its maximum length exceeds the operands' total length.",
    "The query class is named FindResultQuery, because a class named FindResult cannot hold a method named FindResult. The method FindResult(IDbConnection connection) returns List<dynamic> through connection.Query<dynamic>(sql).ToList().",
    "No parameters are passed, since FindResult has none, so no anonymous parameter object is used.",
    "The row order is not compared, so no ORDER BY is added.",
    "The mapping's schema attribute and the table names are taken from the hbm.xml file; the SQL uses the {{schema}} placeholder in place of the schema name."
  ]
}
```