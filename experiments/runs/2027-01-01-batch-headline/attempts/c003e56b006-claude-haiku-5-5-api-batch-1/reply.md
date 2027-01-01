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

FILE: FindResult.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = @"
SELECT p.ProductName, p.UnitPrice
FROM {{schema}}.ShopProducts AS p
WHERE p.ProductId IN (
    SELECT ol.ProductId
    FROM {{schema}}.ShopOrderLines AS ol
    WHERE ol.Quantity > 5
    UNION
    SELECT l.ToProductId
    FROM {{schema}}.ShopProductLinks AS l
    WHERE l.FromProductId = 4
)";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact model name and version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are plain classes; each carries a System.ComponentModel.DataAnnotations.Schema.Table attribute naming the table and the schema {{schema}}, which Dapper ignores. Mapping for queries is done by the SQL text, not by attributes.",
    "Column types: Integer primary and non-null keys map to int; nullable Integer ParentDepartmentId maps to int?; nullable String Notes maps to string?; non-null String maps to string initialised to string.Empty; LocalDateTime maps to DateTime; BigDecimal maps to decimal; primitive int and boolean map to int and bool.",
    "Composite-key id classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are translated as public nested classes of their entity, with Equals and GetHashCode overrides; the Serializable marker is dropped because it has no meaning for Dapper.",
    "The Java property names are kept as given (CustomerId, Name, ...). Java field names equal the column names, so the entity properties equal the columns.",
    "The JPQL subquery with union is translated as a SQL UNION inside IN; UNION only removes duplicates, which IN ignores, so the row set is the same. Both ProductId and ToProductId are NOT NULL, so NULL semantics of IN do not change the result.",
    "The query class is named FindResultQuery because a class cannot share the name of its method FindResult; the method itself is FindResult(IDbConnection connection) as required.",
    "The query returns the projection as List<dynamic> via connection.Query<dynamic>(sql).ToList(); column names are ProductName and UnitPrice, as the table columns carry them, so no alias is needed.",
    "Tables are referenced unquoted as {{schema}}.TableName; the placeholder is replaced before compilation, and the SQL text is a verbatim string with no interpolation, so the braces stay literal until replacement.",
    "The JPQL entity names (ShopProduct, ShopOrderLine, ShopProductLink) are mapped to the table names given in their @Table annotations (ShopProducts, ShopOrderLines, ShopProductLinks).",
    "Literal values 5 and 4 in the source are kept as written; no parameters are needed, so the method takes only the connection, as the caller expects.",
    "Dapper reads the decimal UnitPrice column as returned by SQL Server; the SQL-side column types are not stated in the input, so decimal is taken as the closest match to BigDecimal."
  ]
}
```