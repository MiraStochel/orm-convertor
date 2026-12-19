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

FILE: FindInOverAListOfValues.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindInOverAListOfValuesQueries
{
    public static List<ShopOrderLine> FindInOverAListOfValues(IDbConnection connection)
    {
        const string sql = """
            SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice]
            FROM [{{schema}}].[ShopOrderLines]
            WHERE [ProductId] IN (1, 2, 3)
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity properties keep the Java field names without the leading underscore-free field form; they are the column names, so Dapper maps them by name and no Column attributes are needed.",
    "The [Table] attribute from System.ComponentModel.DataAnnotations.Schema (part of the .NET shared framework, no package needed) carries the table name and the {{schema}} placeholder, mirroring the Java @Table annotations. Dapper's core ignores it.",
    "The Java @Column, @Id, @GeneratedValue, nullable=false and @IdClass annotations have no effect in the Dapper translation and are not reproduced; primary keys, identity and the foreign keys are left to the database.",
    "The nested CustomerOrderId and OrderLineId and OrderLineAllocationId classes of the @IdClass declarations are not translated: Dapper needs no composite-key class, and the composite key is carried by the entity's own properties.",
    "NOT NULL columns map to non-nullable C# types (int, bool, decimal, DateTime, string with string.Empty initialiser); NULL-able columns map to nullable types (string?, int?).",
    "Java Integer and int map to C# int; BigDecimal to decimal (DECIMAL(18,4) is read without loss); LocalDateTime to DateTime (DATETIME2(3)); boolean to bool (BIT).",
    "The JPQL query selects ShopOrderLine entities; the SQL selects the seven columns of ShopOrderLines in the order given by the caller, with the JPQL literal list (1, 2, 3) inlined unchanged, so no parameters are needed.",
    "The method name FindInOverAListOfValues cannot also name its enclosing static class in C#, so the enclosing class is named FindInOverAListOfValuesQueries; the file name is FindInOverAListOfValues.cs as the role requires.",
    "The query method does not dispose or open the connection; the caller owns it. The result is buffered with Query and converted with ToList().",
    "The raw string literal used for the SQL text requires C# 11 or later, which the C# 14 build provides.",
    "The ShopOrderLines table name and schema are written in SQL as [{{schema}}].[ShopOrderLines], and the entity table annotations use Schema = \"{{schema}}\", as the placeholder rule requires."
  ]
}
```