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

FILE: FindOrderingByAnAggregate.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindOrderingByAnAggregate
{
    public static List<dynamic> FindOrderingByAnAggregate(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.[ProductId] AS [ProductId], COUNT(*) AS [Lines]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            GROUP BY ol.[ProductId]
            ORDER BY COUNT(*) DESC, ol.[ProductId] ASC
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each Java entity class maps to one C# class of the same name in namespace Shop, one file per class; the Java package Shop is kept as the namespace.",
    "Column names equal property names in every table, so Dapper maps them without attributes or column aliases; no mapping attributes or table annotations are needed, so {{schema}} appears only in the SQL text.",
    "Type mapping: INT to int, INT NULL to int?, NVARCHAR/VARCHAR to string, NVARCHAR NULL to string?, DECIMAL(18,4) to decimal, BIT to bool, DATETIME2(3) to DateTime. Java Integer and boolean fields map to the same non-nullable or nullable C# types as their NOT NULL constraints.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; this does not change mapped values.",
    "The Java nested classes CustomerOrderId, OrderLineId and OrderLineAllocationId are JPA composite-key id classes. Dapper needs no key class, so they are not translated.",
    "Each table has the same primary key in the entity as in the database; no key attributes are needed by Dapper.",
    "The JPQL query is translated to T-SQL over the table [{{schema}}].[ShopOrderLines]; the alias ol is kept. JPQL count(ol) counts the rows of the entity, and since the primary key columns are NOT NULL, this is COUNT(*).",
    "The JPQL group by ProductId and the order by count descending, then ProductId ascending, are kept as ORDER BY COUNT(*) DESC, ol.[ProductId] ASC; the secondary key makes the row order deterministic and identical to the Hibernate result.",
    "COUNT returns int in SQL Server, so the Lines column is read as int, the same type as the Java count result.",
    "The query method has no parameters and passes no parameter object to Dapper, because the source query takes none.",
    "The method returns List<dynamic> through connection.Query<dynamic>(sql).ToList(), because the query returns a projection with the columns ProductId and Lines.",
    "The method name FindOrderingByAnAggregate is also the name of the static class, as the input's query name requires; the class and the method share the name, which C# allows within this file."
  ]
}
```