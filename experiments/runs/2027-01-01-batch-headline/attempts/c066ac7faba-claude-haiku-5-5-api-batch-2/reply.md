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

// Composite key: CompanyId, OrderId
[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

// Composite key: CompanyId, OrderId, LineNumber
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

// Composite key: CompanyId, OrderId, LineNumber, AllocationId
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
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT p.ProductName AS ProductName, ol.Description AS Description
            FROM {{schema}}.ShopProducts AS p
            LEFT JOIN {{schema}}.ShopOrderLines AS ol
                ON ol.ProductId = p.ProductId
               AND p.ProductId IN (SELECT l.ProductId FROM {{schema}}.ShopOrderLines AS l WHERE l.Quantity > 5)
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no translation file: Dapper needs no mapping file. Its information is carried by the entity table attributes, the column names in the SQL text and the {{schema}} placeholder. Its composite keys and generators are not expressed, since Dapper does not use them.",
    "FindResult.hql is translated into the query file FindResult.cs, with the class FindResultQuery and the method FindResult, as the method name must differ from the class name.",
    "All seven entity classes are in one file, Shop.cs. The class names and the property names are kept from the input.",
    "The virtual modifiers of the input are dropped, since they serve NHibernate proxies only. Properties keep getters and setters.",
    "Column types: Int32 maps to int, String and AnsiString map to string, Decimal maps to decimal, Boolean maps to bool, DateTime maps to DateTime. Nullable columns (Customer Notes, Allocation Notes, ParentDepartmentId) map to string? and int?.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings under nullable reference types.",
    "Each entity carries a Table attribute with the schema placeholder {{schema}}. The attribute comes from System.ComponentModel.DataAnnotations.Schema, which is part of the .NET 10 shared framework, so no package is needed. Dapper itself does not read it.",
    "The HQL left join with clause is translated to a T-SQL LEFT JOIN whose ON condition keeps both the equality on ProductId and the uncorrelated IN subquery. This keeps the HQL semantics: products outside the subquery get one row with NULL description, and products inside it get the matching order lines.",
    "The SQL text has the table names of the input in the schema {{schema}}, with column aliases ProductName and Description as the HQL projection names them.",
    "FindResult returns List<dynamic> and takes no parameters, so it calls Query<dynamic> without an anonymous parameter object.",
    "The implicit usings System, System.Collections.Generic and System.Linq are relied on for DateTime, List<T> and ToList(). The using System; in Shop.cs repeats the implicit using and is harmless.",
    "The input has no other queries, so no other query files are produced."
  ]
}
```