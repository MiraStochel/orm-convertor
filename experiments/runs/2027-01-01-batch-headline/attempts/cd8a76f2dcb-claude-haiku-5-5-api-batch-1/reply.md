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
        return connection.Query<ShopOrderLine>(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPQL query FindResult.jpql is translated to T-SQL over the tables ShopOrderLines and ShopProductLinks in the schema {{schema}}; the schema placeholder is used in bracketed form, [{{schema}}], in every SQL text and in every Table attribute.",
    "Each entity class carries a System.ComponentModel.DataAnnotations.Schema.TableAttribute naming its table and schema. Dapper does not read it, so it only documents the mapping.",
    "The query class is named FindResultQuery because a method cannot have the same name as its enclosing class in C#; the method is named FindResult as required. The file is named FindResult.cs, the name of the source query.",
    "The JPQL literals 1 and 3 are kept inline in the SQL text, because FindResult takes no parameters.",
    "The JPQL entity selection is translated to an explicit column list in the order CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice. The subqueries are translated to IN (SELECT ...) with the same nesting and the same OR condition.",
    "Column names are taken from the Java @Column names, and they match the property names, so Dapper's default name matching maps each column to its property.",
    "Java Integer and int primary-key columns and columns declared nullable=false are mapped to non-nullable C# types (int, string, decimal, bool, DateTime). Nullable Java columns (Notes, ParentDepartmentId) are mapped to nullable C# types (string?, int?).",
    "Non-nullable string properties are initialized to string.Empty so that the files compile without nullable-reference warnings. Dapper overwrites these values when it reads rows.",
    "Java LocalDateTime is mapped to DateTime, BigDecimal to decimal, boolean to bool and int to int.",
    "The Java composite-key classes (ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) are not translated, because they exist only for JPA's @IdClass and Dapper needs no key declaration.",
    "The Java @Id and @GeneratedValue annotations are not translated, because the caller creates no tables and Dapper needs no key attributes for reads.",
    "The SQL text is a verbatim string with no parameters, and it runs through Dapper's buffered Query<T> with ToList(), with the default command timeout and no transaction.",
    "The result has no duplicate rows to remove, because ShopOrderLines has the primary key (CompanyId, OrderId, LineNumber), so the SQL and the JPQL entity selection return the same rows.",
    "All identifiers in the SQL are bracketed, so that no column name is read as a keyword, for example Description."
  ]
}
```