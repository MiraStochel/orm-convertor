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

FILE: FindNestedInUnderADisjunctionAsTheRightSideOfIn.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindNestedInUnderADisjunctionAsTheRightSideOfInQueries
{
    private const string Sql = """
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
                 WHERE l1.[FromProductId] = 3
               )
          );
        """;

    public static List<ShopOrderLine> FindNestedInUnderADisjunctionAsTheRightSideOfIn(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes are plain classes; the Java JPA annotations are translated to a System.ComponentModel.DataAnnotations.Schema TableAttribute carrying the table name and the {{schema}} placeholder. Dapper itself does not read this attribute.",
    "Column properties are mapped by name, case-insensitively, by Dapper; the SQL select list uses the column names, which equal the property names.",
    "Java Integer maps to int, int maps to int, boolean maps to bool, BigDecimal maps to decimal, LocalDateTime maps to DateTime, and Integer for ParentDepartmentId and String for Notes map to nullable types.",
    "Non-nullable string properties are initialised to string.Empty to satisfy nullable reference types.",
    "Composite keys of the source (@IdClass) are not translated to attributes, because Dapper needs no key metadata; the id classes are not translated as separate files since they have no database role.",
    "The query class is named FindNestedInUnderADisjunctionAsTheRightSideOfInQueries because a static method cannot share its name with the enclosing class; the method name is the one required by the caller.",
    "The JPQL query has no parameters; the literal 3 is kept in the SQL text, as in the source.",
    "The JPQL subqueries are translated as IN subqueries in T-SQL with the same nesting; ToProductId and FromProductId are NOT NULL, so no NULL semantics differ from JPQL.",
    "The query returns whole ShopOrderLine rows, selected with the column list in the order the caller expects; the row order is not guaranteed and is not compared by the caller.",
    "The table alias ol is used as in the source; the aliases l1 and l2 are kept as in the source.",
    "The query is called with the connection only, because the source query has no parameters.",
    "The {{schema}} placeholder is written literally in every table annotation and SQL text, as the rules require."
  ]
}
```