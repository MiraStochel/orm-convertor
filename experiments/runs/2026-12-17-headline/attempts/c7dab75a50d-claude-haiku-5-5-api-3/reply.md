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

FILE: FindCollectionParameter.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCollectionParameterQuery
{
    private const string Sql =
        "SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice] " +
        "FROM [{{schema}}].[ShopOrderLines] " +
        "WHERE [ProductId] IN @ids";

    public static List<ShopOrderLine> FindCollectionParameter(IDbConnection connection, IEnumerable<int> ids)
    {
        return connection.Query<ShopOrderLine>(Sql, new { ids }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The HQL query returns whole ShopOrderLine entities; the SQL selects exactly the seven columns that map to the seven properties of ShopOrderLine, so the rows match the NHibernate result.",
    "Dapper's IN @ids expansion is used for the list parameter; an empty ids list yields no rows, as an empty IN set would in the source.",
    "The ids parameter is typed IEnumerable<int> so that any list of integers the caller passes is accepted.",
    "The query class is named FindCollectionParameterQuery because a member cannot share the name of its enclosing class; the public method is FindCollectionParameter as required.",
    "The NHibernate mapping file Shop.hbm.xml has no Dapper counterpart and is not emitted as a file. Its table and schema mapping is carried by Table attributes with Schema set to {{schema}} on each entity, and its column mapping is carried by matching property names, since Dapper maps columns to properties by name.",
    "The Table attributes come from System.ComponentModel.DataAnnotations.Schema, which is part of the .NET 10 framework; they are informational for Dapper and do not change the SQL.",
    "All seven entity classes are kept in one file, Shop.cs, in the namespace Shop.",
    "The virtual modifiers of the NHibernate classes are dropped because the entities are plain classes; non-nullable string properties are initialised to string.Empty to avoid nullable warnings.",
    "Type mapping: INT to int, NVARCHAR and VARCHAR to string, DECIMAL(18,4) to decimal, DATETIME2(3) to DateTime, BIT to bool, and nullable columns to nullable C# types.",
    "The Sku property stays a string although the NHibernate type is AnsiString, because the VARCHAR column reads as a string in Dapper.",
    "Rows are returned in the database's natural order because the HQL has no order-by, and the caller does not compare order.",
    "The {{schema}} placeholder is written as the schema of every table, in the Table attributes and in the SQL text, and is replaced before compilation."
  ]
}
```