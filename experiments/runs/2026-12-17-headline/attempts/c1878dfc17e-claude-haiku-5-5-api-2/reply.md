FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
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
    [Key]
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindCountOverDistinctValues.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCountOverDistinctValuesQuery
{
    public static List<dynamic> FindCountOverDistinctValues(IDbConnection connection)
    {
        const string sql = @"
SELECT ProductId, COUNT(DISTINCT OrderId) AS Orders
FROM {{schema}}.ShopOrderLines
GROUP BY ProductId";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model name and version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The database column names equal the property names of the entity classes, and the table names are those in the Table attributes.",
    "The EF query is translated to SELECT ProductId, COUNT(DISTINCT OrderId) AS Orders FROM {{schema}}.ShopOrderLines GROUP BY ProductId; the grouping is by ProductId alone, as in the source, and no CompanyId or OrderId grouping is added.",
    "OrderId and ProductId are non-nullable int columns, so COUNT(DISTINCT) and the group key have no null-handling difference from the EF translation.",
    "The query method is named FindCountOverDistinctValues, as the query file name gives it. Its containing class is named FindCountOverDistinctValuesQuery, because a member cannot carry the same name as its enclosing class in C#.",
    "The query returns List<dynamic> from Dapper's non-generic Query(sql), which yields dynamic rows with the columns ProductId and Orders, as the projection requires.",
    "The composite primary keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation were not carried over, because the PrimaryKey attribute belongs to Entity Framework Core and Dapper does not need it. The Table and Key attributes are kept, using System.ComponentModel.DataAnnotations, which is part of the .NET framework and needs no package.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings. This does not change the mapping.",
    "All entity classes stay in one file, Shop.cs. The query file keeps the input name FindCountOverDistinctValues.query.cs, which ends in .cs.",
    "The {{schema}} placeholder is written unchanged as the schema prefix in the SQL text and in every Table attribute.",
    "The caller opens the connection. The method runs no transaction and sets no command timeout."
  ]
}
```