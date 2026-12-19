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

FILE: FindInOverASetOperation.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindInOverASetOperationQuery
{
    private const string Sql = """
        SELECT p.ProductName, p.UnitPrice
        FROM {{schema}}.ShopProducts AS p
        WHERE p.ProductId IN (
            SELECT ol.ProductId
            FROM {{schema}}.ShopOrderLines AS ol
            WHERE ol.Quantity > 5
            UNION
            SELECT l.ToProductId
            FROM {{schema}}.ShopProductLinks AS l
            WHERE l.FromProductId = 4)
        """;

    public static List<dynamic> FindInOverASetOperation(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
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
    "Entity classes are plain public classes with no mapping attributes; the table and schema mapping lives only in the SQL text, written as {{schema}}.ShopXxx.",
    "Primary-key columns are mapped to non-nullable int, since SQL Server primary-key columns cannot hold NULL; Java Integer ids were read as this.",
    "Columns without nullable = false are mapped to int? (Integer) or string? (String); columns with nullable = false are mapped to int or string, with non-null strings initialised to string.Empty.",
    "BigDecimal maps to decimal, LocalDateTime to DateTime (datetime2 assumed), boolean to bool, int to int.",
    "The IdClass key classes are translated as public nested classes (ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) with int properties, a parameterless constructor and value equality through Equals and GetHashCode; the Java Serializable interface is dropped because it has no meaning in this translation.",
    "The JPQL entity names map to the tables ShopProducts, ShopOrderLines and ShopProductLinks, and the JPQL attribute names equal the column names, so they are used as column names.",
    "The JPQL is translated literally into T-SQL: the IN subquery keeps the UNION (which removes duplicates, as in the source) and the literals 5 and 4 are kept.",
    "Hibernate 7 may not accept a UNION inside a JPQL subquery; the translation follows the query text as given, not whether Hibernate accepts it.",
    "The projection query takes no parameters and returns List<dynamic> via connection.Query<dynamic>(sql).ToList(), with the columns ProductName and UnitPrice as named in the SQL.",
    "The query class is named FindInOverASetOperationQuery, which keeps the method name FindInOverASetOperation unchanged.",
    "The SQL is a C# raw string literal, so no escaping of the schema placeholder is needed.",
    "No using directive is added to the entity files, since System is supplied implicitly; the query file adds only using Dapper and using System.Data.",
    "The Java files are translated with the Java field names as C# property names, since they already use PascalCase."
  ]
}
```