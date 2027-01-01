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

public static class FindResultQueries
{
    private const string Sql = @"
SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice
FROM [{{schema}}].[ShopOrderLines] AS ol
WHERE EXISTS (
    SELECT 1
    FROM [{{schema}}].[ShopOrderLineAllocations] AS a
    WHERE a.CompanyId = ol.CompanyId
      AND a.OrderId = ol.OrderId
      AND a.LineNumber = ol.LineNumber)";

    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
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
    "Integer fields that are part of a primary key are mapped to int; Integer fields without a primary key role are also mapped to int where the Java field is not nullable (CustomerId, CustomerId in ShopOrder, ProductId in ShopOrderLine, AllocatedQuantity, Quantity, and the PK-less ids of ShopProductLink); ParentDepartmentId, which has no nullable=false, is mapped to int?.",
    "Java String fields with nullable=false are mapped to string initialised to string.Empty; String fields without nullable=false (Notes in ShopCustomer and ShopOrderLineAllocation) are mapped to string?.",
    "boolean maps to bool, int to int, BigDecimal to decimal, LocalDateTime to DateTime (assumed to be stored in a datetime2-compatible column read as DateTime).",
    "The composite-key classes nested in the Java entity files (CustomerOrderId, OrderLineId, OrderLineAllocationId) are translated as plain nested classes with get/set properties and value-based Equals/GetHashCode, because Dapper does not use them; the entity classes themselves do not reference them.",
    "The {{schema}} placeholder is written in a Table attribute on each entity class (System.ComponentModel.DataAnnotations.Schema, which is part of the shared framework and needs no package) and in the SQL text of the query; the attribute is documentation only, since Dapper does not read it.",
    "The JPQL 'select ol ... where exists (...)' is translated as a T-SQL SELECT over [{{schema}}].[ShopOrderLines] with a correlated WHERE EXISTS over [{{schema}}].[ShopOrderLineAllocations] joined on CompanyId, OrderId and LineNumber; the subquery selects the constant 1, which gives the same rows as selecting AllocationId under EXISTS semantics.",
    "The query selects the seven columns explicitly in the order given by the caller, and Dapper maps them by name to the ShopOrderLine properties, which are spelled exactly as the columns.",
    "The query class is named FindResultQueries (the file name FindResult.cs carries the query name); the method FindResult takes only the IDbConnection and returns List<ShopOrderLine>.",
    "The method uses no parameters and no explicit transaction, and relies on the connection being open, as the caller guarantees.",
    "The System.Linq call ToList() relies on the implicit System.Linq using supplied by the caller; no other using directive is added beyond Dapper and System.Data in the query file, and System.ComponentModel.DataAnnotations.Schema in the entity files."
  ]
}
```