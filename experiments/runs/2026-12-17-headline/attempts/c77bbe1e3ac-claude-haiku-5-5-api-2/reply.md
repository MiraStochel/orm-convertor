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
using System;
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

FILE: FindJoinBeyondEqualities.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindJoinBeyondEqualitiesQuery
{
    private const string Sql = """
        SELECT p.ProductName AS ProductName, ol.Description AS Description
        FROM {{schema}}.ShopProducts AS p
        LEFT JOIN {{schema}}.ShopOrderLines AS ol
            ON ol.ProductId = p.ProductId AND ol.UnitPrice < p.UnitPrice
        """;

    public static List<dynamic> FindJoinBeyondEqualities(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The NHibernate mapping file Shop.hbm.xml has no Dapper counterpart and the form allows no XML role, so it is not translated as a file. Its table names and schema are carried by [Table(..., Schema = \"{{schema}}\")] attributes on the entity classes.",
    "Composite keys, identity and assigned generators, and the AnsiString type of Sku have no Dapper equivalent and are not expressed; Sku is mapped as string. Dapper does not need them for the query.",
    "Column names equal property names in every table, so Dapper's default case-insensitive mapping applies without Column attributes.",
    "The virtual modifier is dropped because it served NHibernate proxies. Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; nullable properties keep the nullability of the input (Customer.Notes, Allocation.Notes, Department.ParentDepartmentId as int?).",
    "The entity files need System.ComponentModel.DataAnnotations.Schema, which is part of the .NET 10 framework; ShopOrder.cs also needs using System for DateTime.",
    "The HQL left join with an extra condition is translated as a SQL LEFT JOIN whose ON clause holds both the equality and the UnitPrice comparison, so a product with no qualifying order line still returns one row with a null Description.",
    "The query class is named FindJoinBeyondEqualitiesQuery because a class cannot share the name of a member it contains (CS0542). The method keeps the name FindJoinBeyondEqualities and returns List<dynamic>, as the query is a projection.",
    "The SQL is written as a raw string literal (C# 11 and later, so supported by C# 14) with the placeholder {{schema}} in the table references.",
    "No connection, transaction or parameter is used, since the query has no parameters and the caller supplies the open connection."
  ]
}
```