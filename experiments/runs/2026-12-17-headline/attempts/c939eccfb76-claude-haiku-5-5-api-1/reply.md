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

        public override bool Equals(object? obj) =>
            obj is CustomerOrderId other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId;

        public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId);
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

        public override bool Equals(object? obj) =>
            obj is OrderLineId other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber;

        public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber);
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

        public override bool Equals(object? obj) =>
            obj is OrderLineAllocationId other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber
            && AllocationId == other.AllocationId;

        public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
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
using Dapper;
using System.Data;

namespace Shop;

public static class FindCastInAConcatenationQueries
{
    public static List<dynamic> FindCastInAConcatenation(IDbConnection connection)
    {
        const string sql = """
            SELECT p.ProductId AS ProductId,
                   CONCAT(N'#', CAST(p.ProductId AS NVARCHAR(MAX)), N' ', p.ProductName) AS Label
            FROM {{schema}}.ShopProducts AS p
            WHERE CAST(p.UnitPrice AS INT) > 100
            """;

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity properties are named after the Java field names, which equal the column names; the class names are the Java class names.",
    "Primary-key and NOT NULL columns map to non-nullable C# types; nullable columns (Notes, ParentDepartmentId) map to nullable C# types. Java boxed Integer keys are treated as int.",
    "Non-nullable C# strings are initialised to string.Empty to keep the nullable-reference build clean; this has no effect on the data.",
    "The IdClass key classes are translated as public nested classes inside their entity classes, with value-based Equals and GetHashCode; they are not used by any query.",
    "The JPQL query has no parameters; the literal 100 is kept in the SQL text.",
    "The JPQL cast to Integer is rendered as CAST(... AS INT) in T-SQL, which truncates the decimal UnitPrice the same way Hibernate's SQL does.",
    "The JPQL cast to String is rendered as CAST(ProductId AS NVARCHAR(MAX)); the produced text is the same for integer values as Hibernate's varchar cast.",
    "The concat is rendered with CONCAT, which treats NULL as an empty string; ProductName is NOT NULL in the Java mapping, so the result is the same as the source concat.",
    "The Dapper method returns List<dynamic> from connection.Query(sql).ToList(), so each row exposes ProductId and Label by column name.",
    "The static class is named FindCastInAConcatenationQueries because a member cannot share the name of its enclosing class; the method keeps the query name FindCastInAConcatenation.",
    "The schema placeholder {{schema}} is written verbatim in the table annotation-free SQL text and in the entity files only as needed; no table annotations are generated because the entities are plain classes."
  ]
}
```