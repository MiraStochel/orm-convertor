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
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.[Description] AS [Text],
                   o.[CustomerId] AS [CustomerId]
            FROM [{{schema}}].[ShopOrderLines] AS ol,
                 [{{schema}}].[ShopOrders] AS o
            WHERE o.[CompanyId] = ol.[CompanyId]
              AND o.[OrderId] = ol.[OrderId]
              AND o.[CustomerId] > 0
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not reported to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each entity class is placed in its own file named after the class; the input's single Shop.cs is split accordingly, with the same namespace Shop.",
    "Shop.hbm.xml has no Dapper counterpart: Dapper reads by column name and needs no mapping file, and configuration is excluded by the brief. Its content is carried by the entity classes (names, types, nullability, table and schema) and by the SQL text; the file is not translated into a separate file.",
    "The NHibernate 'virtual' modifiers are dropped, because Dapper needs no proxies and the brief asks for plain classes.",
    "Each entity carries a System.ComponentModel.DataAnnotations.Schema TableAttribute with the table name and the schema placeholder {{schema}}. Dapper core does not read it; it documents the mapping.",
    "Non-nullable string properties are initialised to string.Empty so that nullable reference types produce no warnings; the database columns are NOT NULL, so no null value is read into them.",
    "Nullable columns (ShopCustomers.Notes, ShopOrderLineAllocations.Notes, ShopDepartments.ParentDepartmentId) are mapped to string? and int?.",
    "Column types: INT to int, NVARCHAR/VARCHAR to string, DECIMAL(18,4) to decimal, BIT to bool, DATETIME2(3) to DateTime.",
    "The HQL 'from ShopOrderLine ol, ShopOrder o' with conditions in the where clause is an implicit cross join filtered by the where clause; it is translated to the same comma-separated FROM list with the same WHERE conditions in T-SQL.",
    "The projection aliases Text and CustomerId are bracketed in T-SQL and kept as the column names Dapper returns, so the dynamic rows carry the names Text and CustomerId.",
    "The query takes no parameters, so the method has only the IDbConnection parameter and calls Query<dynamic> without an argument object.",
    "The query method returns List<dynamic>, materialised with ToList(); row order is not compared, as the brief states, and no ORDER BY is added.",
    "The query class is named FindResultQuery, because the method is FindResult and the class must be a separate public static class.",
    "The SQL text is a C# raw string literal, which C# 14 supports; the {{schema}} placeholder sits inside it and is replaced before compilation.",
    "No table is created, altered or dropped; the translation only reads from the existing tables in the schema {{schema}}.",
    "The translation assumes the join on CompanyId and OrderId in the HQL matches the composite primary key of ShopOrders, as in the source."
  ]
}
```