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
    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId,
                   ol.Description, ol.Quantity, ol.UnitPrice
            FROM [{{schema}}].[ShopOrderLines] AS ol
            WHERE ol.Quantity > 1
              AND ol.ProductId IN (
                    SELECT l2.ToProductId
                    FROM [{{schema}}].[ShopProductLinks] AS l2
                    WHERE l2.FromProductId = 3
                       OR l2.FromProductId IN (
                            SELECT l1.ToProductId
                            FROM [{{schema}}].[ShopProductLinks] AS l1
                            WHERE l1.FromProductId = 3))
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, Anthropic large language model (exact version not reliably known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each Java entity becomes one C# entity class with the same name, in namespace Shop, with one property per column, named after the column and typed from the SQL type (INT to int, nullable INT to int?, NVARCHAR/VARCHAR to string, NULL-able NVARCHAR to string?, DECIMAL(18,4) to decimal, BIT to bool, DATETIME2(3) to DateTime).",
    "Non-nullable string properties are initialized to string.Empty so that nullable reference types produce no warnings; nullable columns are typed string? or int?.",
    "The table mapping is written as a System.ComponentModel.DataAnnotations.Schema.TableAttribute with Schema = \"{{schema}}\"; Dapper ignores it, so it has no effect on the mapping.",
    "The Java IdClass nested classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated: Dapper needs no composite-key class, and the entities carry the same key columns as plain properties.",
    "The JPQL query selects the whole ShopOrderLine entity, so the SQL selects all seven ShopOrderLines columns under their column names, and Dapper maps them by name to the ShopOrderLine properties.",
    "The JPQL subqueries over ShopProductLink become T-SQL IN subqueries over [{{schema}}].[ShopProductLinks] with the same predicates; ToProductId and FromProductId are NOT NULL, so no NULL semantics of IN differ from JPQL.",
    "The query class is named FindResultQuery, because C# does not allow a member named FindResult inside a class of the same name; the public static method is FindResult(IDbConnection connection), as the caller expects.",
    "FindResult takes no parameters beyond the connection, so the SQL has no Dapper parameters and Query is called without an argument object.",
    "The SQL literals 1 and 3 from the JPQL are kept as literals; no parameterization was introduced.",
    "Query results are returned as a List of ShopOrderLine, produced by calling ToList() on the result of Dapper's buffered Query, so the rows are fully read before the method returns.",
    "Column names in the SELECT list are not aliased, because the column names already match the property names and Dapper's default name matching is case-insensitive.",
    "The entity files are self-contained and need only the System.ComponentModel.DataAnnotations.Schema using; the query file needs System.Data and Dapper."
  ]
}
```