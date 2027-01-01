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
            SELECT p.[ProductName] AS [ProductName], p.[UnitPrice] AS [UnitPrice]
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.[ProductId] IN (
                SELECT ol.[ProductId]
                FROM [{{schema}}].[ShopOrderLines] AS ol
                WHERE ol.[Quantity] > 5
                UNION
                SELECT l.[ToProductId]
                FROM [{{schema}}].[ShopProductLinks] AS l
                WHERE l.[FromProductId] = 4)
            """;

        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not stated in this context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each Java entity class became one C# entity class with the same name, in namespace Shop, with a documentary [Table] attribute carrying Schema = \"{{schema}}\"; Dapper does not read the attribute, and column names equal property names, so Dapper maps them without further attributes.",
    "Column types follow the database: INT NOT NULL becomes int, NVARCHAR/VARCHAR NOT NULL becomes string, NULL-able columns become int?/string?, DECIMAL(18,4) becomes decimal, BIT becomes bool, DATETIME2(3) becomes DateTime. The Java boxed Integer fields are therefore mapped to non-nullable int where the column is NOT NULL.",
    "The Java nested IdClass key classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated into C#: Dapper needs no key class, and the composite key is carried by the properties of the entity classes themselves.",
    "The Java LocalDateTime maps to DateTime. No DateTimeKind conversion is applied; the values are read as the driver returns them, which is consistent with a UTC process and server.",
    "The query FindResult is the JPQL select of ProductName and UnitPrice from ShopProducts where ProductId is in the union of ShopOrderLines.ProductId (Quantity > 5) and ShopProductLinks.ToProductId (FromProductId = 4). It was translated as a T-SQL IN subquery with UNION, with the literals 5 and 4 kept as they are, and without DISTINCT, since the source has none.",
    "The method FindResult lives in the class FindResultQuery, because a C# member cannot carry the name of its enclosing class. The method returns List<dynamic> built with connection.Query(sql).ToList(), and the rows carry the columns ProductName and UnitPrice under the aliases given in the SQL.",
    "The query takes no parameters, because the source JPQL uses literals only.",
    "Entity and query files use file-scoped namespace Shop. Only the using directives that are needed are present: System.ComponentModel.DataAnnotations.Schema in the entities, Dapper and System.Data in the query file.",
    "The {{schema}} placeholder is written in the table attribute and in the SQL text as the schema of every table, and is otherwise left unchanged."
  ]
}
```