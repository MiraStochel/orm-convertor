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

        public override int GetHashCode() =>
            HashCode.Combine(CompanyId, OrderId);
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

        public override int GetHashCode() =>
            HashCode.Combine(CompanyId, OrderId, LineNumber);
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

        public override int GetHashCode() =>
            HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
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

FILE: FindSubqueryAsTheRightSideOfIn.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindSubqueryAsTheRightSideOfInQuery
{
    private const string Sql = @"
SELECT [ol].[CompanyId], [ol].[OrderId], [ol].[LineNumber], [ol].[ProductId],
       [ol].[Description], [ol].[Quantity], [ol].[UnitPrice]
FROM [{{schema}}].[ShopOrderLines] AS [ol]
WHERE [ol].[ProductId] IN (
    SELECT [p].[ProductId]
    FROM [{{schema}}].[ShopProducts] AS [p]
    WHERE [p].[UnitPrice] > 100)";

    public static List<ShopOrderLine> FindSubqueryAsTheRightSideOfIn(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPQL query FindSubqueryAsTheRightSideOfIn is translated to T-SQL: a SELECT over [{{schema}}].[ShopOrderLines] with an IN subquery over [{{schema}}].[ShopProducts] filtered by UnitPrice > 100; the literal 100 is kept as written.",
    "The query method returns List<ShopOrderLine>, since the JPQL selects the whole ShopOrderLine entity; the query class is named FindSubqueryAsTheRightSideOfInQuery so that it does not share a name with its method.",
    "Dapper maps result columns to properties by case-insensitive name; the column aliases equal the property names, so the seven fields are read into the ShopOrderLine properties.",
    "The query takes no parameters and therefore calls Query<ShopOrderLine>(sql) without a parameter object.",
    "Columns declared NOT NULL are mapped to non-nullable C# types (int, bool, decimal, DateTime, string); nullable columns (Notes, ParentDepartmentId) are mapped to string? and int?.",
    "Java Integer ids with NOT NULL columns are mapped to int; Java Integer for the nullable ParentDepartmentId is mapped to int?.",
    "Java BigDecimal maps to decimal, LocalDateTime to DateTime, and boolean to bool.",
    "Non-nullable string properties are initialized to string.Empty to avoid nullable-reference warnings.",
    "The Java composite-key helper classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are kept as nested public classes with Equals and GetHashCode overrides; they are not used by Dapper.",
    "The Java entity classes ShopProduct, ShopDepartment and ShopProductLink have no nested classes and are translated as plain entities.",
    "The {{schema}} placeholder is written unchanged in every SQL text and is not used in any C# attribute, since the entities carry no table annotations.",
    "Row order is not compared, so the query has no ORDER BY clause.",
    "The JPQL-to-SQL translation assumes the EclipseLink query returns each ShopOrderLine row once, as the SQL does."
  ]
}
```