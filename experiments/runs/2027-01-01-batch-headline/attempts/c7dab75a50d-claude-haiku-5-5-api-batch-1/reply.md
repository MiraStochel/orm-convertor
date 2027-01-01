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

FILE: FindResult.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<ShopOrderLine> FindResult(IDbConnection connection, IEnumerable<int> ids)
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
  "model": "Claude, made by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no translation: the allowed roles are only CSharpEntity and CSharpQuery, and Dapper reads no mapping file. Its schema mapping is carried by the [Table(..., Schema = \"{{schema}}\")] attributes on the entity classes, and its column mapping by the property names, which equal the column names.",
    "The HQL query FindResult.hql is translated into the SQL text of FindResultQuery.FindResult, which selects every column of [{{schema}}].[ShopOrderLines] where ProductId is in the list. The list is expanded by Dapper's IN @ids list expansion.",
    "An empty ids list: Dapper renders IN (NULL), which matches no row, the same empty result the HQL gives for an empty IN list.",
    "The parameter ids is typed IEnumerable<int>, which accepts the list of integers the caller passes.",
    "The entity classes lose the 'virtual' modifier because Dapper needs no proxies. Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; nullable columns (Notes, ParentDepartmentId) are typed string? and int?.",
    "The entity file keeps all six classes of the input plus the two others it declares (ShopDepartment, ShopProductLink) in one file, Shop.cs, in the file-scoped namespace Shop.",
    "The [Table] attribute of System.ComponentModel.DataAnnotations.Schema is in the .NET 10 shared framework, so the entity file needs no package. Dapper does not read it; it documents the mapping only.",
    "Column and parameter names are kept as the input has them; the column list in the SQL is explicit, and no row order is imposed, because the caller does not compare order.",
    "No ORDER BY, paging or transaction is added; the caller begins no transaction and the READ COMMITTED default applies.",
    "The query file imports only System.Data and Dapper; System.Collections.Generic and System.Linq come from the caller's implicit usings.",
    "No translation was compiled or run; the correctness of the SQL and of the mapping is based on reading only."
  ]
}
```