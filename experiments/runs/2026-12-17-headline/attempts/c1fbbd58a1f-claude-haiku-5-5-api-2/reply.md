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

        public OrderLineId()
        {
        }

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

        public OrderLineAllocationId()
        {
        }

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

FILE: FindOrderingByAnAggregate.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderingByAnAggregateQuery
{
    private const string Sql =
        "select ol.ProductId as ProductId, count(*) as Lines from {{schema}}.ShopOrderLines ol group by ol.ProductId order by count(*) desc, ol.ProductId asc";

    public static List<dynamic> FindOrderingByAnAggregate(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact model version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are plain classes without attributes, because Dapper has no table mapping; the table name and the {{schema}} placeholder therefore appear only in the SQL text of the query file, as {{schema}}.ShopOrderLines.",
    "The JPA @IdClass annotations are dropped, since Dapper does not use them. The nested key classes (ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) are kept as plain nested classes with Equals and GetHashCode overridden to mirror the Java equals and hashCode; nothing uses them.",
    "Java Integer identifier fields and Java int fields map to C# int. Java Integer fields without nullable = false (ShopDepartment.ParentDepartmentId) map to int?. Java boolean maps to bool, BigDecimal to decimal, LocalDateTime to DateTime, and int to int.",
    "A nullable String column (Notes) maps to string?. A non-nullable String column (Name, Description, ProductName, Sku) maps to string initialized to string.Empty, so the non-nullable reference types compile cleanly.",
    "Identifier columns are assumed non-null in the database, so they are typed as int rather than int?.",
    "The JPQL count(ol) is translated as count(*). Both count the rows of each group, because the entity key columns are never null.",
    "The ORDER BY clause keeps the JPQL order: count descending, then ProductId ascending. Because ProductId is unique per group, the row order is fully determined.",
    "The projection column Lines is read as an int from SQL Server's COUNT(*), and the rows are returned as List<dynamic> through Query<dynamic> followed by ToList.",
    "The query class is named FindOrderingByAnAggregateQuery, because C# does not allow a member to have the same name as its enclosing class. The method keeps the name FindOrderingByAnAggregate.",
    "The Java package Shop is used as the C# namespace Shop in every file, and the file-scoped form is used.",
    "No using directive is needed in the entity files, because they use only types from the implicit System namespace. The query file carries using System.Data and using Dapper.",
    "Column names are used unquoted in the SQL, relying on the database's case-insensitive default collation for the names as they are written in the Java annotations."
  ]
}
```