FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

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

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}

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
using Dapper;
using System.Data;

namespace Shop;

public static class FindConstantOfAMomentQueries
{
    public static List<ShopOrder> FindConstantOfAMoment(IDbConnection connection)
    {
        const string sql = """
            SELECT CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled
            FROM [{{schema}}].[ShopOrders]
            WHERE PlacedAt > '2025-01-01'
            """;
        return connection.Query<ShopOrder>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no Dapper counterpart and no role for it in the answer; its content is carried into the entity classes as Table attributes with the schema placeholder {{schema}}.",
    "Column names equal the property names in the mapping, so the SELECT lists the columns under those names and Dapper maps them to properties case-insensitively.",
    "Composite keys, identity and assigned generators are not expressed in the entity classes, since Dapper has no key or generator concept and the query only reads.",
    "The 'virtual' modifiers were dropped because the classes are plain and no proxies are used.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable reference warnings; nullable mapped properties (Notes, ParentDepartmentId) are typed as nullable.",
    "The HQL string literal '2025-01-01' compared with the DateTime property is kept as the same SQL literal, so SQL Server converts it the same way NHibernate's emitted literal is converted; no parameter is added because the method takes only the connection.",
    "The query column list is CompanyId, OrderId, CustomerId, PlacedAt, IsCancelled, in the order the caller reads them, and the table is [{{schema}}].[ShopOrders].",
    "The entity file is a single file named Shop.cs holding all seven entity classes in namespace Shop.",
    "The query class is named FindConstantOfAMomentQueries, because a class cannot carry the same name as its method.",
    "The Sku column, mapped as AnsiString, is represented by a plain string property.",
    "The System.ComponentModel.DataAnnotations.Schema namespace is available in the .NET 10 base class library, so no extra package is needed."
  ]
}
```