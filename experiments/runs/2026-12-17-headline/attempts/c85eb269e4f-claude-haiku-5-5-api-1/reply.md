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

FILE: FindSubqueryInAJoinCondition.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindSubqueryInAJoinConditionQuery
{
    public static List<dynamic> FindSubqueryInAJoinCondition(IDbConnection connection)
    {
        const string sql = """
            SELECT p.[ProductName] AS [ProductName], ol.[Description] AS [Description]
            FROM [{{schema}}].[ShopProducts] AS p
            LEFT JOIN [{{schema}}].[ShopOrderLines] AS ol
                ON ol.[ProductId] = p.[ProductId]
               AND p.[ProductId] IN (SELECT l.[ProductId] FROM [{{schema}}].[ShopOrderLines] AS l WHERE l.[Quantity] > 5)
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated in this context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes carry only the column properties, typed after the columns: NOT NULL integer columns map to int, nullable columns (ParentDepartmentId, Notes) map to int? and string?, NOT NULL strings are initialised to string.Empty for nullable reference types, DECIMAL maps to decimal, DATETIME2 maps to DateTime, BIT maps to bool.",
    "Each entity carries [Table(\"<name>\", Schema = \"{{schema}}\")] from System.ComponentModel.DataAnnotations.Schema, which is part of the .NET 10 shared framework; Dapper ignores it.",
    "The Java @Id, @IdClass and nested CustomerOrderId, OrderLineId and OrderLineAllocationId classes have no counterpart: Dapper needs no key metadata, and the composite keys are enforced by the database and not by the translated code.",
    "The Java field names are kept as C# property names, so Dapper's case-insensitive column-to-property mapping applies without attributes.",
    "The JPQL left join with an ON condition containing an uncorrelated IN subquery is translated verbatim into a T-SQL LEFT JOIN with the same ON condition. Its result is: for each product whose ProductId occurs in a line with Quantity > 5, one row per line of that product; for every other product, one row with a NULL Description.",
    "The projection is read with Dapper's non-generic-typed Query<dynamic>, which yields DapperRow objects whose members are the column aliases ProductName and Description; the result is materialised with ToList() into List<dynamic>.",
    "The query method is inside the static class FindSubqueryInAJoinConditionQuery, since the class name is not fixed by the input; the method name is FindSubqueryInAJoinCondition, as the input query requires.",
    "The SQL text is a constant raw string literal; the {{schema}} placeholder is written as the schema of every table reference in it.",
    "The entity classes are not used by the query method, because the only query is a projection; they are translated because every input file must be translated.",
    "The Java query file is in JPQL with entity names; the translation uses the physical table names from the schema given in the database section."
  ]
}
```