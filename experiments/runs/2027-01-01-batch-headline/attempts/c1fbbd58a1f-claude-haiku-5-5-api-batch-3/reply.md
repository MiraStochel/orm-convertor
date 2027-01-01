FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("Name")]
    public string Name { get; set; } = string.Empty;

    [Column("Notes")]
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    [Key, Column("CompanyId", Order = 0)]
    public int CompanyId { get; set; }

    [Key, Column("OrderId", Order = 1)]
    public int OrderId { get; set; }

    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("PlacedAt")]
    public DateTime PlacedAt { get; set; }

    [Column("IsCancelled")]
    public bool IsCancelled { get; set; }

    public class CustomerOrderId
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }

        public override bool Equals(object? obj)
            => obj is CustomerOrderId other
               && CompanyId == other.CompanyId
               && OrderId == other.OrderId;

        public override int GetHashCode()
            => HashCode.Combine(CompanyId, OrderId);
    }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    [Key, Column("CompanyId", Order = 0)]
    public int CompanyId { get; set; }

    [Key, Column("OrderId", Order = 1)]
    public int OrderId { get; set; }

    [Key, Column("LineNumber", Order = 2)]
    public int LineNumber { get; set; }

    [Column("ProductId")]
    public int ProductId { get; set; }

    [Column("Description")]
    public string Description { get; set; } = string.Empty;

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice")]
    public decimal UnitPrice { get; set; }

    public class OrderLineId
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public int LineNumber { get; set; }

        public override bool Equals(object? obj)
            => obj is OrderLineId other
               && CompanyId == other.CompanyId
               && OrderId == other.OrderId
               && LineNumber == other.LineNumber;

        public override int GetHashCode()
            => HashCode.Combine(CompanyId, OrderId, LineNumber);
    }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    [Key, Column("CompanyId", Order = 0)]
    public int CompanyId { get; set; }

    [Key, Column("OrderId", Order = 1)]
    public int OrderId { get; set; }

    [Key, Column("LineNumber", Order = 2)]
    public int LineNumber { get; set; }

    [Key, Column("AllocationId", Order = 3)]
    public int AllocationId { get; set; }

    [Column("AllocatedQuantity")]
    public int AllocatedQuantity { get; set; }

    [Column("Notes")]
    public string? Notes { get; set; }

    public class OrderLineAllocationId
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public int LineNumber { get; set; }
        public int AllocationId { get; set; }

        public override bool Equals(object? obj)
            => obj is OrderLineAllocationId other
               && CompanyId == other.CompanyId
               && OrderId == other.OrderId
               && LineNumber == other.LineNumber
               && AllocationId == other.AllocationId;

        public override int GetHashCode()
            => HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
    }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [Column("ProductId")]
    public int ProductId { get; set; }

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
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [Column("DepartmentId")]
    public int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public int? ParentDepartmentId { get; set; }

    [Column("Name")]
    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    [Column("LinkId")]
    public int LinkId { get; set; }

    [Column("FromProductId")]
    public int FromProductId { get; set; }

    [Column("ToProductId")]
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
        const string sql = """
            SELECT ol.ProductId AS ProductId, COUNT_BIG(*) AS Lines
            FROM {{schema}}.ShopOrderLines AS ol
            GROUP BY ol.ProductId
            ORDER BY COUNT_BIG(*) DESC, ol.ProductId ASC
            """;
        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, an AI model made by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPQL query counts rows of the entity ShopOrderLine, which maps to the table {{schema}}.ShopOrderLines; COUNT_BIG(*) is used because Hibernate's count(...) returns Long and COUNT_BIG returns bigint, which Dapper maps to long.",
    "JPQL count(ol) counts rows; with the composite key (CompanyId, OrderId, LineNumber) that is never NULL, COUNT_BIG(*) is equivalent.",
    "The ORDER BY of the JPQL (count descending, then ProductId ascending) is kept verbatim in T-SQL.",
    "The FindResult query class is named FindResultQuery because a C# class may not share the name of its own member method FindResult; the method itself is named FindResult and takes only IDbConnection connection.",
    "The query returns a projection, so the method returns List<dynamic> using connection.Query(sql) without parameters; the column names are ProductId and Lines.",
    "Entity properties are named after the Java field names, which equal the column names; the C# types are int for Java Integer and int primitives, int? for the nullable ParentDepartmentId, decimal for BigDecimal, DateTime for LocalDateTime, bool for boolean, and string or string? for String according to nullable=false.",
    "Non-nullable string properties are initialised to string.Empty to satisfy nullable reference types; the nullable Notes properties are typed string?.",
    "Dapper ignores the System.ComponentModel.DataAnnotations attributes ([Table], [Column], [Key], [DatabaseGenerated]); they are kept as mapping documentation and carry the {{schema}} placeholder, and the SQL text carries the schema for every table.",
    "The Java @IdClass key classes are translated as public nested classes with Equals and GetHashCode overrides, inside their owning entity classes; Dapper does not use them.",
    "Composite-key properties are marked [Key] with column Order values 0 to 3 in the order of the Java @Id fields.",
    "The entity classes are not used by any query in this translation, since the only query is a projection returning dynamic rows."
  ]
}
```