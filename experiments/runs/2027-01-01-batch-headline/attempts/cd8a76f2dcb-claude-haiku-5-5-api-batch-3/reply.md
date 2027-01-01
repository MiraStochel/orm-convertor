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
        public int? CompanyId { get; set; }

        public int? OrderId { get; set; }

        public CustomerOrderId()
        {
        }

        public override bool Equals(object? obj)
            => obj is CustomerOrderId other
               && object.Equals(CompanyId, other.CompanyId)
               && object.Equals(OrderId, other.OrderId);

        public override int GetHashCode()
            => HashCode.Combine(CompanyId, OrderId);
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
        public int? CompanyId { get; set; }

        public int? OrderId { get; set; }

        public int? LineNumber { get; set; }

        public OrderLineId()
        {
        }

        public override bool Equals(object? obj)
            => obj is OrderLineId other
               && object.Equals(CompanyId, other.CompanyId)
               && object.Equals(OrderId, other.OrderId)
               && object.Equals(LineNumber, other.LineNumber);

        public override int GetHashCode()
            => HashCode.Combine(CompanyId, OrderId, LineNumber);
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
        public int? CompanyId { get; set; }

        public int? OrderId { get; set; }

        public int? LineNumber { get; set; }

        public int? AllocationId { get; set; }

        public OrderLineAllocationId()
        {
        }

        public override bool Equals(object? obj)
            => obj is OrderLineAllocationId other
               && object.Equals(CompanyId, other.CompanyId)
               && object.Equals(OrderId, other.OrderId)
               && object.Equals(LineNumber, other.LineNumber)
               && object.Equals(AllocationId, other.AllocationId);

        public override int GetHashCode()
            => HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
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
    public static List<ShopOrderLine> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId], ol.[Description], ol.[Quantity], ol.[UnitPrice]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            WHERE ol.[Quantity] > 1
              AND ol.[ProductId] IN (
                  SELECT l2.[ToProductId]
                  FROM [{{schema}}].[ShopProductLinks] AS l2
                  WHERE l2.[FromProductId] = 3
                     OR l2.[FromProductId] IN (
                        SELECT l1.[ToProductId]
                        FROM [{{schema}}].[ShopProductLinks] AS l1
                        WHERE l1.[FromProductId] = 3));
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The {{schema}} placeholder is written as [{{schema}}] in the SQL text and as Schema = \"{{schema}}\" in the Table attribute of each entity; the bracketed form assumes the placeholder is replaced by a plain identifier.",
    "Entity classes carry System.ComponentModel.DataAnnotations.Schema.TableAttribute only as a mapping annotation; Dapper does not read it, and the column names are matched by property names (Dapper default, case-insensitive).",
    "The System.ComponentModel.Annotations assembly is part of the .NET 10 shared framework, so TableAttribute needs no package.",
    "Java Integer and boolean/BigDecimal/LocalDateTime types are mapped to int?/int, bool, decimal and DateTime. Java Integer fields without nullable = false are mapped to int? (ShopDepartment.ParentDepartmentId, ShopOrderLineAllocation.Notes is a string? already). Integer fields with @Id or nullable = false are mapped to int, assuming the database columns are NOT NULL.",
    "Java String fields without nullable = false are mapped to string?; fields with nullable = false are mapped to string initialized to string.Empty.",
    "Column SQL types are assumed to be compatible with the CLR types above (bit to bool, datetime2 to DateTime, decimal to decimal, int to int); the SQL types are not stated in the input.",
    "The nested IdClass key classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are translated as nested public classes with int? properties and Equals/GetHashCode overrides, mirroring the Java equals/hashCode; Dapper does not use them.",
    "The query class is named FindResultQuery, since the method FindResult cannot share its name with the containing class; the file is named FindResult.cs.",
    "The JPQL query is translated to T-SQL with the same structure: the entity-to-table mapping (ShopOrderLine to [{{schema}}].[ShopOrderLines], ShopProductLink to [{{schema}}].[ShopProductLinks]) and the same IN-subquery and OR conditions; the selected columns are exactly the seven mapped columns of ShopOrderLine, in the order given by the caller.",
    "The ToProductId column is assumed to be NOT NULL (the entity maps it with nullable = false), so the IN semantics match the JPQL ones without NULL handling.",
    "Dapper's Query<T> is called without parameters, because FindResult takes no argument besides the connection, and the result is materialised with ToList() (System.Linq is an implicit using of the caller).",
    "No using directive beyond Dapper, System.Data and System.ComponentModel.DataAnnotations.Schema is added; System, System.Collections.Generic and System.Linq come from the caller's implicit usings."
  ]
}
```