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

FILE: FindConstantOfAMoment.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindConstantOfAMomentQuery
{
    public static List<ShopOrder> FindConstantOfAMoment(IDbConnection connection)
    {
        const string sql = """
            SELECT o.[CompanyId], o.[OrderId], o.[CustomerId], o.[PlacedAt], o.[IsCancelled]
            FROM [{{schema}}].[ShopOrders] AS o
            WHERE o.[PlacedAt] > '2025-01-01'
            """;

        return connection.Query<ShopOrder>(sql).ToList();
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
    "Dapper maps result columns to properties by name, ignoring case, so the entity properties are named exactly as the columns and no Dapper-specific attributes are needed.",
    "Shop.hbm.xml has no file of its own in the output: its table and schema information becomes a [Table] attribute with Schema = \"{{schema}}\" on each entity class, and its column-to-property mapping is carried by the property names. Identity and assigned generators, composite keys and the not-null flags have no Dapper counterpart and are not translated, since the code only reads and runs no inserts or updates.",
    "Entity classes are plain public classes with get/set properties; the 'virtual' modifiers are dropped because Dapper needs no proxies or lazy loading.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; this has no effect on the mapping or on the rows read.",
    "Nullable columns map to nullable C# types: Notes (NVARCHAR NULL) to string?, Notes of ShopOrderLineAllocation to string?, ParentDepartmentId (INT NULL) to int?.",
    "Column types: INT to int, NVARCHAR and VARCHAR to string, DECIMAL(18,4) to decimal, BIT to bool, DATETIME2(3) to DateTime.",
    "The query class is named FindConstantOfAMomentQuery, because a class and a method inside it cannot share the name FindConstantOfAMoment (CS0542). The method keeps the name FindConstantOfAMoment and takes only IDbConnection connection, as the caller specifies.",
    "The HQL 'from ShopOrder o where o.PlacedAt > '2025-01-01'' becomes an explicit SELECT over the five columns of ShopOrders with the same literal in the WHERE clause. SQL Server converts the unambiguous ISO string to datetime2, which matches the comparison the NHibernate-generated SQL makes with the same literal.",
    "The HQL has no parameters, so the method has no parameters beyond the connection and passes no parameter object to Dapper.",
    "The method does not open, close or dispose the connection; it uses the open connection it receives. The result is buffered into a List<ShopOrder> by ToList().",
    "No ORDER BY is added, because the caller does not compare the order of rows.",
    "The file-scoped namespace is Shop, as in the input. The using directives are limited to those each file needs: System.ComponentModel.DataAnnotations.Schema in the entity files, System.Data and Dapper in the query file; System, System.Collections.Generic and System.Linq come from the implicit usings.",
    "The {{schema}} placeholder is written in every SQL text and every Table attribute, as the rules require, and is not otherwise interpreted."
  ]
}
```