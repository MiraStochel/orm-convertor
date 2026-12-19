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
using System;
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

FILE: FindCrossJoinWithTheConditionInWhere.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCrossJoinWithTheConditionInWhereQuery
{
    private const string Sql = """
        SELECT ol.[Description] AS [Text], o.[CustomerId] AS [CustomerId]
        FROM [{{schema}}].[ShopOrderLines] AS ol, [{{schema}}].[ShopOrders] AS o
        WHERE o.[CompanyId] = ol.[CompanyId] AND o.[OrderId] = ol.[OrderId] AND o.[CustomerId] > 0
        """;

    public static List<dynamic> FindCrossJoinWithTheConditionInWhere(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each entity class is written to its own file, named after the class; the namespace is Shop as in the input.",
    "Entity properties are plain get/set properties without 'virtual', as Dapper does not need proxies; non-nullable string properties are initialised to string.Empty to avoid nullable warnings.",
    "The NHibernate mapping file Shop.hbm.xml has no Dapper counterpart and is not emitted as a file; its table and schema information is carried by System.ComponentModel.DataAnnotations.Schema.TableAttribute with Schema = \"{{schema}}\" on each entity. Column names match the property names, so no column attributes are needed. Dapper does not use TableAttribute for mapping; it serves as documentation of the table.",
    "Composite keys and generator strategies (identity, assigned) from the mapping are not expressed in code; they are properties of the database, and the translated code inserts nothing.",
    "The mapping type AnsiString for Sku is read by Dapper as the string value of the VARCHAR(32) column; no conversion is needed.",
    "The HQL query is translated to T-SQL with the same implicit cross join written as a comma-separated FROM list and the same WHERE conditions, so it returns the same rows; the aliases ol and o are kept.",
    "The HQL aliases Text and CustomerId are kept as column aliases, bracketed in T-SQL so that the names carry exactly over to the dynamic rows.",
    "The query class is named FindCrossJoinWithTheConditionInWhereQuery because a C# type cannot share its name with a member of the same name; the public method keeps the query name FindCrossJoinWithTheConditionInWhere.",
    "The query takes no parameters, so Dapper is called without an anonymous parameter object.",
    "The query returns List<dynamic>, as the query is a projection; the order of rows is not compared, as the caller specified.",
    "The {{schema}} placeholder is written in the SQL text and in the TableAttribute annotations of every table, as the rules require."
  ]
}
```