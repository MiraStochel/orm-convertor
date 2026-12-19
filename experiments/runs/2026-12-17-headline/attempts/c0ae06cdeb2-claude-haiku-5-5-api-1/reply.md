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

FILE: FindRoundingAndSquareRoot.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindRoundingAndSquareRootQuery
{
    public static List<dynamic> FindRoundingAndSquareRoot(IDbConnection connection)
    {
        const string sql = """
            SELECT p.ProductId AS ProductId,
                   ROUND(p.UnitPrice, 0) AS RoundedPrice,
                   SQRT(p.UnitPrice) AS PriceRoot
            FROM {{schema}}.ShopProducts AS p
            WHERE ROUND(p.UnitPrice, 0) > 50
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The placeholder {{schema}} is written as the schema of every table, in the Table attributes (System.ComponentModel.DataAnnotations.Schema) and in the SQL text.",
    "Dapper maps columns to properties by name, so the Table attributes are informational only; the translated code relies on the column names matching the property names, which they do.",
    "No Key or Column attributes are written, because Dapper does not read them; the composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are therefore not enforced by the translation, and the nested key classes are kept as nested classes with Equals and GetHashCode for fidelity.",
    "Java Integer and int primary and foreign keys and non-nullable int columns map to C# int; the nullable Integer ParentDepartmentId maps to int?; the nullable Notes columns map to string?.",
    "BigDecimal maps to decimal and LocalDateTime maps to DateTime; boolean maps to bool.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; the initialiser does not change any mapped value read from the database.",
    "Field names of the Java classes are kept as property names, with their capitalisation, to keep the names as the input has them.",
    "The JPQL round(p.UnitPrice, 0) is translated to T-SQL ROUND(p.UnitPrice, 0), and sqrt(p.UnitPrice) to SQRT(p.UnitPrice); SQL Server converts the decimal argument of SQRT implicitly to float, which is what the database performs for the source query too.",
    "The JPQL entity name ShopProduct is resolved to the table ShopProducts, as its Table annotation says.",
    "The query has no parameters, so it is called with connection.Query<dynamic>(sql) and no anonymous parameter object.",
    "The query class is named FindRoundingAndSquareRootQuery, and its method FindRoundingAndSquareRoot keeps the query name; the method returns List<dynamic> built with ToList(), relying on the implicit System.Linq using, so that no duplicate using is written.",
    "The rows are returned as Dapper dynamic rows whose columns are ProductId, RoundedPrice and PriceRoot, as the form requires; the row order is not guaranteed and is not compared.",
    "The Table attribute is written with the Schema named argument, which is the form of the attribute that takes the schema name.",
    "The raw string literal of the SQL is used as a constant; it contains no interpolation, so the placeholder reaches the compiler unchanged except for its replacement."
  ]
}
```