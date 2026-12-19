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
using Dapper;
using System.Data;

namespace Shop;

public static class FindInOverAListOfValuesQuery
{
    public static List<ShopOrderLine> FindInOverAListOfValues(IDbConnection connection)
    {
        const string sql = """
            SELECT CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice
            FROM {{schema}}.ShopOrderLines
            WHERE ProductId IN (1, 2, 3)
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model name and version not reported by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Dapper has no table annotation, so the table is named in the SQL text as {{schema}}.ShopOrderLines; the entity classes also carry a System.ComponentModel.DataAnnotations.Schema.Table attribute with Schema = \"{{schema}}\" for fidelity to the source. Dapper does not read that attribute.",
    "The JPQL entity ShopOrderLine maps to table ShopOrderLines; its columns are listed explicitly in the SELECT, in the order the caller reads them.",
    "The JPQL 'in (1, 2, 3)' is kept as the literal list IN (1, 2, 3), since the source has no parameters.",
    "Primary-key and other non-nullable Java Integer or int fields are mapped to C# int; Java Integer fields without nullable=false that are not keys (Notes-like columns) are mapped to nullable types where the source allows null: ParentDepartmentId is int?, Notes is string?. Java Integer key columns are assumed non-null in the database, as primary keys are in SQL Server.",
    "Non-nullable Java String columns are mapped to C# string with a non-null default of string.Empty, so that nullable reference types produce no warnings on the properties.",
    "Java LocalDateTime maps to DateTime, BigDecimal to decimal, boolean to bool; column types in the database are assumed to be compatible with these mappings.",
    "Entity property names are the column names, as the input's field names are the column names with the same spelling.",
    "The composite keys (IdClass) are not expressed in the entity classes, because Dapper does not need a key declaration for reading rows.",
    "The query class is named FindInOverAListOfValuesQuery, because a C# member cannot have the same name as its enclosing type; the method is named FindInOverAListOfValues as required.",
    "Dapper matches columns to properties case-insensitively, so the column names read by the query map to the entity properties without aliases.",
    "The result is materialized with ToList() from System.Linq, which is an implicit using of the caller's build.",
    "The other entity classes (ShopCustomer, ShopOrder, ShopOrderLineAllocation, ShopProduct, ShopDepartment, ShopProductLink) are translated although the only query does not use them.",
    "No tool, search, file access or outside source was used; no context from the interface was supplied beyond this message."
  ]
}
```