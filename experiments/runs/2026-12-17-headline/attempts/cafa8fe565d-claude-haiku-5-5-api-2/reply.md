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

    public class CustomerOrderId
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public CustomerOrderId()
        {
        }

        public override bool Equals(object? obj)
        {
            return obj is CustomerOrderId other
                && CompanyId == other.CompanyId
                && OrderId == other.OrderId;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(CompanyId, OrderId);
        }
    }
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

    public class OrderLineId
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int LineNumber { get; set; }

        public OrderLineId()
        {
        }

        public override bool Equals(object? obj)
        {
            return obj is OrderLineId other
                && CompanyId == other.CompanyId
                && OrderId == other.OrderId
                && LineNumber == other.LineNumber;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(CompanyId, OrderId, LineNumber);
        }
    }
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

    public class OrderLineAllocationId
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int LineNumber { get; set; }

        public int AllocationId { get; set; }

        public OrderLineAllocationId()
        {
        }

        public override bool Equals(object? obj)
        {
            return obj is OrderLineAllocationId other
                && CompanyId == other.CompanyId
                && OrderId == other.OrderId
                && LineNumber == other.LineNumber
                && AllocationId == other.AllocationId;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
        }
    }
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

FILE: FindCastInAConcatenation.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCastInAConcatenationQueries
{
    private const string Sql = """
        SELECT p.[ProductId] AS [ProductId],
               CONCAT(N'#', CAST(p.[ProductId] AS NVARCHAR(MAX)), N' ', p.[ProductName]) AS [Label]
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE CAST(p.[UnitPrice] AS INT) > 100
        """;

    public static List<dynamic> FindCastInAConcatenation(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The schema placeholder {{schema}} is written literally in the SQL text and was not otherwise interpreted.",
    "The JPQL entity ShopProduct maps to the table [{{schema}}].[ShopProducts]; the JPQL cast to Integer is rendered as CAST(... AS INT), which truncates the decimal UnitPrice toward zero, as SQL Server does.",
    "The JPQL cast to String is rendered as CAST(... AS NVARCHAR(MAX)); the concat is rendered as T-SQL CONCAT with N'' literals. For the non-null data of this table the output text is the same as Hibernate's.",
    "The query has no parameters, so its method takes only the IDbConnection, as the task specifies.",
    "The projection is returned as List<dynamic> via the non-generic Dapper Query(sql), buffered with ToList(); the columns keep the names ProductId and Label.",
    "The query class is named FindCastInAConcatenationQueries because a member cannot share the name of its enclosing class; the method keeps the name FindCastInAConcatenation.",
    "The implicit usings System, System.Collections.Generic and System.Linq are relied upon and not repeated in the query file, as the caller supplies them.",
    "Java Integer and int columns declared NOT NULL are translated as non-nullable int; nullable columns (Notes, ParentDepartmentId) are translated as string? and int?.",
    "BigDecimal maps to decimal, LocalDateTime maps to DateTime and boolean maps to bool.",
    "Non-nullable string properties are initialised to string.Empty so that the nullable-reference build raises no warnings; Dapper overwrites them on materialisation.",
    "The JPA @IdClass key classes are translated as public nested classes with the same names inside the entity classes, with Equals and GetHashCode overrides mirroring the Java equals and hashCode.",
    "Entity classes carry no mapping attributes, since Dapper does not need them and the table names appear only in the SQL text.",
    "The row order of the result is not specified, since the task states that order is not compared."
  ]
}
```