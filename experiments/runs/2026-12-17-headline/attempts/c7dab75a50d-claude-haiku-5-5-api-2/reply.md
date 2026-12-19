FILE: Shop.cs | CSharpEntity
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
    public static List<ShopOrderLine> FindCollectionParameter(IDbConnection connection, List<int> ids)
    {
        const string sql = """
            SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice]
            FROM [{{schema}}].[ShopOrderLines]
            WHERE [ProductId] IN @ids
            """;

        return connection.Query<ShopOrderLine>(sql, new { ids }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no Dapper equivalent and is not emitted as a file (the role set allows only CSharpEntity and CSharpQuery). Its table and schema mapping is carried by System.ComponentModel.DataAnnotations.Schema.TableAttribute on each entity class, with Schema = \"{{schema}}\".",
    "The mapping's identity and composite keys are not expressed with attributes, because Dapper does not need key metadata for queries that read whole rows.",
    "Shop.cs is translated to one entity file of the same name holding all seven classes, in the file-scoped namespace Shop.",
    "The virtual modifiers are dropped, because the classes are plain DTOs with no proxies or lazy loading under Dapper.",
    "The entity class for ShopOrder maps to the table ShopOrders, and the other entities map to the tables of the same name, as the mapping file states.",
    "The HQL query 'from ShopOrderLine ol where ol.ProductId in (:ids)' is translated to a SELECT of the seven ShopOrderLines columns in the schema placeholder, with WHERE [ProductId] IN @ids. The alias ol is dropped.",
    "The query class is named FindCollectionParameterQuery, because a static class cannot hold a method with the same name as itself; the method is FindCollectionParameter as required.",
    "The ids argument is typed List<int>, and Dapper expands it into a parenthesised value list for the IN predicate.",
    "An empty ids list is assumed to return no rows, as Dapper's expansion of an empty list does; NHibernate's behaviour for an empty IN list is not verified.",
    "Entity properties keep the column names and the CLR types of the mapping: Sku (AnsiString) is string, PlacedAt (DateTime) is DateTime, UnitPrice (Decimal) is decimal, and nullable columns are nullable reference or value types.",
    "Dapper maps the result columns to the entity properties by name, case-insensitively, so no column aliases are needed.",
    "The implicit usings System, System.Collections.Generic and System.Linq are not repeated in the files, as the caller supplies them. The files carry only System.Data, Dapper and System.ComponentModel.DataAnnotations.Schema.",
    "The schema placeholder {{schema}} is written in the SQL text and in the Table attributes, as the rules require."
  ]
}
```