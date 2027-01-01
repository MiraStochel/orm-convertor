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
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CustomerId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    [Key]
    [Column(Order = 0)]
    public int CompanyId { get; set; }

    [Key]
    [Column(Order = 1)]
    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    [Key]
    [Column(Order = 0)]
    public int CompanyId { get; set; }

    [Key]
    [Column(Order = 1)]
    public int OrderId { get; set; }

    [Key]
    [Column(Order = 2)]
    public int LineNumber { get; set; }

    public int ProductId { get; set; }

    public string Description { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    [Key]
    [Column(Order = 0)]
    public int CompanyId { get; set; }

    [Key]
    [Column(Order = 1)]
    public int OrderId { get; set; }

    [Key]
    [Column(Order = 2)]
    public int LineNumber { get; set; }

    [Key]
    [Column(Order = 3)]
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

FILE: FindResult.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = """
        SELECT p.ProductName AS ProductName, ol.Description AS Description
        FROM {{schema}}.ShopProducts AS p
        LEFT JOIN {{schema}}.ShopOrderLines AS ol
            ON ol.ProductId = p.ProductId
           AND p.ProductId IN (SELECT l.ProductId FROM {{schema}}.ShopOrderLines AS l WHERE l.Quantity > 5)
        """;

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no Dapper counterpart and no role of its own in this answer. Its information is carried by the Table, Key, Column and DatabaseGenerated attributes from System.ComponentModel.DataAnnotations(.Schema), which ship with the .NET 10 shared framework and need no package, and by the SQL text. Dapper ignores these attributes when mapping rows.",
    "The mapping attributes use the schema placeholder {{schema}} as the Schema argument of Table.",
    "All entity classes are kept in one file, Shop.cs, in file-scoped namespace Shop, as in the input. The virtual modifiers were dropped because Dapper needs no proxies.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; nullable columns (Notes, ParentDepartmentId) are declared string? and int?.",
    "Sku, mapped as AnsiString in NHibernate, is mapped to a plain C# string; no type handler is registered, as the environment requires.",
    "Composite keys are marked with Key and Column(Order), and ShopCustomer.CustomerId is marked as an identity column. These annotations do not change any SQL.",
    "The HQL left join with a with-clause is translated to a LEFT JOIN whose ON clause holds both the join condition and the uncorrelated IN subquery. The subquery does not depend on the joined order line, so the semantics are the same: every product row is returned, and order lines are attached only for products that have a line with Quantity greater than 5.",
    "FindResult takes no parameters and returns List<dynamic>; the DapperRow columns are named by the aliases ProductName and Description. The method is named FindResult, so its class is named FindResultQuery, since a member cannot have the name of its enclosing type.",
    "The query has no ORDER BY, because the source has none and the caller does not compare row order.",
    "The SQL is written as a raw string literal with the schema placeholder {{schema}} in each table name."
  ]
}
```