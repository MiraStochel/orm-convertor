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

FILE: FindResult.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = """
        SELECT CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice
        FROM {{schema}}.ShopOrderLines
        WHERE ProductId IN @ids
        """;

    public static List<ShopOrderLine> FindResult(IDbConnection connection, List<int> ids)
    {
        return connection.Query<ShopOrderLine>(Sql, new { ids }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model made by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The Java entities map to C# classes with no Dapper attributes; Dapper's default case-insensitive name matching maps columns to properties, and the table names live only in the SQL text, written as {{schema}}.ShopOrderLines.",
    "Primary-key columns and columns mapped from Java primitives or non-null Java fields are non-nullable in the database and are typed int, bool or decimal; Java Integer fields without nullable=false (Notes, ParentDepartmentId) are typed int? or string?. The non-nullable string properties are initialised to string.Empty for nullable reference types.",
    "Column types are assumed: int for the integer columns, nvarchar for the string columns, datetime2 for LocalDateTime (mapped to DateTime), bit for boolean (mapped to bool), and decimal for BigDecimal (mapped to decimal, with precision assumed to fit .NET decimal).",
    "The JPQL 'select ol ... where ol.ProductId in :ids' is translated to a SELECT of the seven columns of ShopOrderLines filtered by 'ProductId IN @ids'. Dapper expands the List<int> into a parameter list; an empty list yields no rows, as the IN clause does in the source.",
    "The query class is named FindResultQuery because C# does not allow a member with the same name as its enclosing type; the method keeps the query name FindResult, as the caller requires.",
    "The nested IdClass key types are translated as public nested classes with property-based Equals and GetHashCode, matching the Java equals and hashCode, and are not mapped to any table.",
    "No ORDER BY is added, since the order of the rows is not compared. Identifiers are not bracketed, since the schema name is substituted before compilation and no reserved word is used."
  ]
}
```