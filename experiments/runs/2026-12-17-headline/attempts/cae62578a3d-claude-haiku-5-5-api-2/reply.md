FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Column("CustomerId")]
    public int? CustomerId { get; set; }

    [Column("Name")]
    public string Name { get; set; } = string.Empty;

    [Column("Notes")]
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
    [Column("CompanyId")]
    public int? CompanyId { get; set; }

    [Column("OrderId")]
    public int? OrderId { get; set; }

    [Column("CustomerId")]
    public int? CustomerId { get; set; }

    [Column("PlacedAt")]
    public DateTime PlacedAt { get; set; }

    [Column("IsCancelled")]
    public bool IsCancelled { get; set; }

    public class CustomerOrderId
    {
        public int? CompanyId { get; set; }

        public int? OrderId { get; set; }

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
    [Column("CompanyId")]
    public int? CompanyId { get; set; }

    [Column("OrderId")]
    public int? OrderId { get; set; }

    [Column("LineNumber")]
    public int? LineNumber { get; set; }

    [Column("ProductId")]
    public int? ProductId { get; set; }

    [Column("Description")]
    public string Description { get; set; } = string.Empty;

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice")]
    public decimal UnitPrice { get; set; }

    public class OrderLineId
    {
        public int? CompanyId { get; set; }

        public int? OrderId { get; set; }

        public int? LineNumber { get; set; }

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
    [Column("CompanyId")]
    public int? CompanyId { get; set; }

    [Column("OrderId")]
    public int? OrderId { get; set; }

    [Column("LineNumber")]
    public int? LineNumber { get; set; }

    [Column("AllocationId")]
    public int? AllocationId { get; set; }

    [Column("AllocatedQuantity")]
    public int AllocatedQuantity { get; set; }

    [Column("Notes")]
    public string? Notes { get; set; }

    public class OrderLineAllocationId
    {
        public int? CompanyId { get; set; }

        public int? OrderId { get; set; }

        public int? LineNumber { get; set; }

        public int? AllocationId { get; set; }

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
    [Column("ProductId")]
    public int? ProductId { get; set; }

    [Column("ProductName")]
    public string ProductName { get; set; } = string.Empty;

    [Column("Sku")]
    public string Sku { get; set; } = string.Empty;

    [Column("UnitPrice")]
    public decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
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
    [Column("DepartmentId")]
    public int? DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public int? ParentDepartmentId { get; set; }

    [Column("Name")]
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
    [Column("LinkId")]
    public int? LinkId { get; set; }

    [Column("FromProductId")]
    public int? FromProductId { get; set; }

    [Column("ToProductId")]
    public int? ToProductId { get; set; }
}
```

FILE: FindSubqueryAsTheRightSideOfIn.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindSubqueryAsTheRightSideOfInQuery
{
    private const string Sql = """
        SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice
        FROM [{{schema}}].[ShopOrderLines] AS ol
        WHERE ol.ProductId IN (
            SELECT p.ProductId
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.UnitPrice > 100)
        """;

    public static List<ShopOrderLine> FindSubqueryAsTheRightSideOfIn(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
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
    "Every input entity is translated to a C# class in the namespace Shop; the nested IdClass key classes are kept as public nested classes with Equals and GetHashCode, which Dapper does not use.",
    "Java Integer maps to int? in all entity properties, including primary keys and non-nullable columns; Java int maps to int; boolean maps to bool; BigDecimal maps to decimal; LocalDateTime maps to DateTime; nullable String maps to string?; non-nullable String maps to string initialized to string.Empty.",
    "Table and column mapping is expressed with System.ComponentModel.DataAnnotations.Schema attributes ([Table] with Schema = \"{{schema}}\", [Column]); these are part of the .NET base class library and need no package. Dapper matches columns to properties by name, case-insensitively, and ignores these attributes.",
    "The JPQL query is translated to T-SQL on the tables [{{schema}}].[ShopOrderLines] and [{{schema}}].[ShopProducts], selecting the seven columns in the order the caller reads them; the IN subquery and the comparison UnitPrice > 100 are kept as written.",
    "The query class is named FindSubqueryAsTheRightSideOfInQuery because a C# member cannot have the same name as its enclosing class; the public static method is named FindSubqueryAsTheRightSideOfIn as the query is.",
    "The query takes only the connection and no parameters, since the source query has no parameters; it returns List<ShopOrderLine> because it returns whole entities.",
    "The schema placeholder {{schema}} is written inside square brackets in the SQL text, which is valid for T-SQL identifiers once replaced.",
    "The file names end in .cs for every role; the .jpql input is translated into the CSharpQuery file FindSubqueryAsTheRightSideOfIn.cs."
  ]
}
```