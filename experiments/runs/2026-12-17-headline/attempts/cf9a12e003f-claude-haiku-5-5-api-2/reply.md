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

FILE: FindQuantifiedComparisonOverAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindQuantifiedComparisonOverAllQuery
{
    public static List<ShopDepartment> FindQuantifiedComparisonOverAll(IDbConnection connection)
    {
        const string sql = """
            SELECT d.[DepartmentId], d.[ParentDepartmentId], d.[Name]
            FROM [{{schema}}].[ShopDepartments] AS d
            WHERE d.[DepartmentId] < ALL (
                SELECT c.[ParentDepartmentId]
                FROM [{{schema}}].[ShopDepartments] AS c
                WHERE c.[DepartmentId] > d.[DepartmentId])
            """;

        return connection.Query<ShopDepartment>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact model name and version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPQL query is translated to T-SQL with the same semantics: the row-producing query is the SQL text itself, with `< ALL (subquery)` kept, so SQL Server's three-valued logic (empty subquery gives TRUE; a NULL ParentDepartmentId among the compared values excludes the row unless another comparison is FALSE) is preserved exactly as in the source.",
    "The method is named FindQuantifiedComparisonOverAll as the query requires; the enclosing static class is named FindQuantifiedComparisonOverAllQuery, because C# forbids a member with the same name as its enclosing type. The file name keeps the query name.",
    "The query has no parameters, so connection.Query<ShopDepartment>(sql) is called without an anonymous parameter object.",
    "The query returns whole ShopDepartment entities; the SELECT lists the columns DepartmentId, ParentDepartmentId and Name, which Dapper maps to the properties of the same names (case-insensitive).",
    "Type mapping: INT NOT NULL to int; INT NULL to int?; NVARCHAR/VARCHAR NOT NULL to string initialised with string.Empty; NVARCHAR NULL to string?; DECIMAL(18,4) to decimal; BIT to bool; DATETIME2(3) to DateTime. The Java types of the source (Integer, int, LocalDateTime, BigDecimal, boolean) are mapped to these equivalents. The Java field types that are Integer for NOT NULL key columns were mapped to int, since the columns are NOT NULL.",
    "Entity classes carry no attributes, because Dapper needs no mapping attributes; the table name and schema appear only in the SQL texts, written as [{{schema}}].[TableName]. The Java annotations (@Table, @Column, @Id, @GeneratedValue, @IdClass) have no direct Dapper counterpart and are therefore dropped.",
    "The composite-key helper classes (ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) are not translated as separate files, because Dapper has no identity map and composite keys are represented by the key properties of the entity classes themselves.",
    "The identity column ShopCustomers.CustomerId is a plain int property; Dapper does not generate values, so no generation strategy is carried over.",
    "The entity files use the namespace Shop, the namespace of the Java package; the query file has the same namespace and the using directives Dapper and System.Data. System.Linq and System come from the implicit usings of the caller.",
    "Only the query FindQuantifiedComparisonOverAll was translated into a query file, as it is the only query of the input. The other entity files are translated as plain entity classes, since the input maps every table.",
    "The raw string literal is used for the SQL text; it contains no interpolation, so the placeholder {{schema}} is kept literal and is replaced by the real schema before compilation."
  ]
}
```