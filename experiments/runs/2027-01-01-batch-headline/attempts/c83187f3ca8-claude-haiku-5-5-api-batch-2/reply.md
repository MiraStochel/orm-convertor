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

FILE: FindResult.query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT [ol].[ProductId] AS [ProductId],
                   COUNT(DISTINCT [ol].[OrderId]) AS [Orders]
            FROM [{{schema}}].[ShopOrderLines] AS [ol]
            GROUP BY [ol].[ProductId]
            """;

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The EF query groups ShopOrderLines by ProductId and counts distinct OrderId alone (not the pair CompanyId, OrderId), so the SQL uses COUNT(DISTINCT [OrderId]) grouped by [ProductId] with no filter.",
    "EF Count() returns int and T-SQL COUNT returns int, so the Orders column has the same type in both.",
    "Both columns are NOT NULL in the schema, so no null handling is needed in the grouping or the count.",
    "The query has no parameters, so connection.Query(sql) is called without an anonymous parameter object; the result is materialised with ToList() as List<dynamic>, with Dapper's DapperRow columns ProductId and Orders taken from the SQL aliases.",
    "The query class is named FindResultQuery because the method is named FindResult and a class cannot share the name of its member; the query file keeps the input name FindResult.query.cs with the .cs extension.",
    "The [PrimaryKey] attribute of the input is an Entity Framework Core type and is not available to the project, which references only Dapper; it is dropped. Dapper does not read it, so the mapping is unaffected. Only the [Table] and [Key] attributes from System.ComponentModel.DataAnnotations(.Schema), which are part of the framework, are kept.",
    "The {{schema}} placeholder is written in the [Table] attributes and in the SQL text, as the rules require.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; their types are otherwise unchanged from the input.",
    "The entity classes are kept in one file, Shop.cs, mirroring the single input file, with all six classes retained although FindResult uses only ShopOrderLines.",
    "The implicit usings System, System.Collections.Generic and System.Linq are relied upon for DateTime, List<T> and ToList(); the using System; directive of the input is therefore omitted from the entity file.",
    "The order of the returned rows is not defined by the SQL and is not compared by the caller, so no ORDER BY is added.",
    "The entity classes that have no primary key attribute in the input (ShopOrder, ShopOrderLine, ShopOrderLineAllocation) are kept without any key attribute, since Dapper needs none."
  ]
}
```