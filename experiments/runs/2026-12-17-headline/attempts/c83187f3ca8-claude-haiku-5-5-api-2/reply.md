FILE: Shop.cs | CSharpEntity
```csharp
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
using Dapper;
using System.Data;

namespace Shop;

public static class FindCountOverDistinctValuesQuery
{
    public static List<dynamic> FindCountOverDistinctValues(IDbConnection connection)
    {
        const string sql = """
            SELECT [ol].[ProductId] AS [ProductId],
                   COUNT(DISTINCT [ol].[OrderId]) AS [Orders]
            FROM [{{schema}}].[ShopOrderLines] AS [ol]
            GROUP BY [ol].[ProductId];
            """;

        return connection.Query(sql).ToList();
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
    "The entity classes keep the names and property names of the input; the seven classes are all written into one file Shop.cs.",
    "The [Table] attributes are kept with Schema = \"{{schema}}\" and resolve to System.ComponentModel.DataAnnotations.Schema, which is part of the base framework and needs no package. The [Key] attributes are kept on the single-column keys. The EF-only [PrimaryKey] attributes on the composite-key classes are dropped; Dapper does not use them, and no Dapper-side key mapping is needed for the queries.",
    "Non-nullable string properties are initialized to string.Empty to avoid nullable warnings. Nullable columns (Customer.Notes, OrderLineAllocation.Notes, Department.ParentDepartmentId) are declared nullable, matching the database.",
    "The EF query groups ShopOrderLines by ProductId and counts distinct OrderId values per group. OrderId alone is not unique (the key includes CompanyId), so the translation counts distinct OrderId across all companies, as the LINQ expression does. This is translated as COUNT(DISTINCT OrderId) with GROUP BY ProductId; the LINQ Distinct().Count() is assumed to be translated by EF Core to the same result.",
    "No filter is applied, since the source query has none. Neither ProductId nor OrderId is nullable, so no NULL handling is needed.",
    "The query method returns List<dynamic> through the non-generic Dapper Query(sql) call, since the result is a projection with the columns ProductId and Orders. The class is named FindCountOverDistinctValuesQuery so that it does not share a name with its method.",
    "The SQL uses a C# 11 raw string literal with no interpolation, so the {{schema}} placeholder appears literally in the text, as required.",
    "The row order is not guaranteed, since the source has no ORDER BY and the caller does not compare order."
  ]
}
```