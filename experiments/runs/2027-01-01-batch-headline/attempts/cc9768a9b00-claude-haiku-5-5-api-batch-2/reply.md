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
    private const string Sql = """
        SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId], ol.[Description], ol.[Quantity], ol.[UnitPrice]
        FROM [{{schema}}].[ShopOrderLines] AS ol
        WHERE EXISTS (
            SELECT 1
            FROM [{{schema}}].[ShopOrderLineAllocations] AS a
            WHERE a.[CompanyId] = ol.[CompanyId]
              AND a.[OrderId] = ol.[OrderId]
              AND a.[LineNumber] = ol.[LineNumber])
        """;

    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact version not stated by me; I cannot verify it)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.cs is translated into seven entity files, one per class, each named after its class; the namespace Shop is kept as a file-scoped namespace.",
    "The virtual modifiers are dropped, since they served NHibernate proxies and Dapper does not need them.",
    "Non-nullable reference-type properties are initialised to string.Empty so that the build has no nullable warnings; the NOT NULL columns guarantee that no NULL is read into them.",
    "Shop.hbm.xml has no Dapper counterpart and produces no file. Dapper maps columns to properties by name, and every column name equals its property name, so no mapping is needed. The table and schema of each class are carried by a System.ComponentModel.DataAnnotations.Schema.TableAttribute with Schema = \"{{schema}}\". Dapper does not read this attribute. The identity generator, the assigned generators and the composite keys are not represented, because Query<T> does not need key information.",
    "The using for System.ComponentModel.DataAnnotations.Schema is written in each entity file; System, System.Collections.Generic and System.Linq are left to the implicit usings of the caller.",
    "FindResult.hql is translated to a T-SQL EXISTS with a SELECT 1 subquery over ShopOrderLineAllocations, correlated on CompanyId, OrderId and LineNumber. The HQL select of a.AllocationId inside EXISTS does not change the rows returned.",
    "The method is named FindResult, in a static class named FindResultQuery, and returns List<ShopOrderLine> because the query returns whole entities. It takes only the connection, since the HQL has no parameters.",
    "The SQL is a raw string literal with square-bracket identifiers and the {{schema}} placeholder written in every table reference. Dapper is called without a parameter object.",
    "No command timeout is set in the code; the caller's 120-second timeout applies.",
    "Each row of ShopOrderLines appears at most once, because its primary key is (CompanyId, OrderId, LineNumber). The EXISTS therefore yields each line once, as HQL does."
  ]
}
```