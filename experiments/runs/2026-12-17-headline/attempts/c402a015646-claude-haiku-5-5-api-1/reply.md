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
            SELECT p.[ProductId] AS [ProductId],
                   ROUND(p.[UnitPrice], 0) AS [RoundedPrice],
                   SQRT(p.[UnitPrice]) AS [PriceRoot]
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE ROUND(p.[UnitPrice], 0) > 50
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.cs is split into one entity file per class (seven files); the 'virtual' modifiers are dropped because they are NHibernate proxy markers and Dapper does not need them.",
    "Shop.hbm.xml has no separate output file. Its table and schema mappings are carried by a System.ComponentModel.DataAnnotations.Schema.TableAttribute on each entity, with Schema = \"{{schema}}\". Dapper does not read this attribute; it is documentation only. Keys, identity generation and composite keys are not translated, because the task has no inserts, updates or key-based loads.",
    "Non-nullable string properties are initialised to string.Empty so that nullable reference types produce no warnings. Nullable columns (Notes, ParentDepartmentId) are declared with ? types.",
    "Column types follow the mapping: DATETIME2(3) to DateTime, DECIMAL(18,4) to decimal, BIT to bool, INT to int, nullable INT to int?, and the VARCHAR Sku (AnsiString in the mapping) to string.",
    "The HQL query is translated to T-SQL: round(x, 0) becomes ROUND(x, 0), which keeps the decimal(18,4) type and scale of UnitPrice; sqrt(x) becomes SQRT(x), which returns float and reaches C# as double. The projection aliases ProductId, RoundedPrice and PriceRoot are kept, and the rows are returned as dynamic.",
    "The static class is named FindRoundingAndSquareRootQuery because a member cannot have the same name as its enclosing type (C# CS0542). The method keeps the name FindRoundingAndSquareRoot, as the calling convention requires.",
    "The query method takes only the IDbConnection, because the query has no parameters. Dapper is called without an anonymous parameter object, and the connection is expected to be open already; Dapper does not open it.",
    "The source query has no ORDER BY, and the row order is not compared, so none is added.",
    "The schema placeholder {{schema}} is written inside the bracketed SQL identifiers and inside the Table attribute strings, as the rules require.",
    "Only the Dapper package and the framework are referenced. The Table attribute comes from the framework assembly System.ComponentModel.Annotations, which is part of .NET 10, so no extra package is needed."
  ]
}
```