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

FILE: FindInOverASetOperation.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindInOverASetOperationQuery
{
    private const string Sql = "SELECT p.ProductName, p.UnitPrice FROM {{schema}}.ShopProducts AS p WHERE p.ProductId IN (SELECT ol.ProductId FROM {{schema}}.ShopOrderLines AS ol WHERE ol.Quantity > 5 UNION SELECT l.ToProductId FROM {{schema}}.ShopProductLinks AS l WHERE l.FromProductId = 4)";

    public static List<dynamic> FindInOverASetOperation(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Dapper maps columns to properties by name, so the entity classes carry no mapping attributes beyond an inert System.ComponentModel.DataAnnotations.Schema Table attribute that writes the schema as {{schema}}; Dapper itself ignores it.",
    "Java Integer primary keys and required Integer columns map to int; the nullable ParentDepartmentId maps to int?; nullable String columns map to string?; required String columns map to string with an empty default.",
    "Java boolean maps to bool, int to int, BigDecimal to decimal and LocalDateTime to DateTime; the SQL column types were not given, so these are the closest CLR types.",
    "The Java Serializable marker on the IdClass classes is dropped, since Dapper does not need it; the nested CustomerOrderId, OrderLineId and OrderLineAllocationId classes are kept as nested classes with value equality, and are not used by any query.",
    "The entity files are not given an identity or key-generation behaviour, because the translated code inserts nothing.",
    "The JPQL query is translated to T-SQL with the same shape: a subquery with UNION inside IN, the literal values 5 and 4 kept, and no parameters, so the method takes only the connection.",
    "The JPQL attribute names ProductId, ProductName, UnitPrice, ProductId, Quantity, ToProductId and FromProductId are taken as the column names used in the SQL text, since the entity mappings name the columns the same way.",
    "The projection returns List<dynamic> from Query<dynamic>, so the row columns are ProductName and UnitPrice exactly as selected.",
    "The query class is named FindInOverASetOperationQuery because C# does not allow a member to carry the name of its enclosing type; the public static method keeps the name FindInOverASetOperation.",
    "The query has no parameters, so the caller passes only the open connection; the order of the rows is not significant, as the task states."
  ]
}
```