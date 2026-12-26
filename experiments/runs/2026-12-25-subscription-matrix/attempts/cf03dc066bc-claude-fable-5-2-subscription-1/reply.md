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

FILE: FindResult.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql =
            "SELECT c.[CustomerId] AS [CustomerId], " +
            "(c.[Name] + ' (' + c.[Notes] + ')') AS [Label] " +
            "FROM [{{schema}}].[ShopCustomers] AS c";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a context note containing the user's e-mail address; it was ignored and not used in the translation.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "NHibernate 5.7.0 runs with one of its SQL Server dialects (MsSql2000Dialect or a descendant such as MsSql2012Dialect), where the HQL function concat(...) is rendered with the + operator as (a + b + c + d), not as the T-SQL CONCAT() function.",
    "Because CONCAT_NULL_YIELDS_NULL is on, the source query therefore returns a NULL Label for customers whose Notes is NULL; the translation uses + to keep that behaviour, where T-SQL CONCAT() would treat NULL as an empty string.",
    "Shop.hbm.xml has no Dapper counterpart file: its table, schema and column mapping is carried by the [Table] attributes on the entity classes and by the SQL text of the query.",
    "The [Table] attributes come from System.ComponentModel.DataAnnotations.Schema, which is part of the .NET 10 shared framework and needs no extra package; Dapper ignores them, they only document the mapped table and schema.",
    "All entity classes stay in one file, Shop.cs, mirroring the input file.",
    "The virtual modifiers were removed because Dapper needs no proxies; non-nullable string properties are initialized with string.Empty to avoid nullable warnings.",
    "The query method FindResult is placed in a static class named FindResultQuery, because a C# method cannot have the same name as its enclosing class.",
    "The command timeout is left to the caller and driver; the translation sets none."
  ]
}
```