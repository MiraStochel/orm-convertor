FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

// The [Table] and [Key] attributes come from the .NET base class library and are kept
// as documentation of the mapping only. Dapper ignores them; the queries name the
// tables in their SQL text.

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

// Primary key: (CompanyId, OrderId)
[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

// Primary key: (CompanyId, OrderId, LineNumber)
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

// Primary key: (CompanyId, OrderId, LineNumber, AllocationId)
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindResult
{
    public static List<dynamic> Query(IDbConnection connection, decimal minPrice)
    {
        const string sql =
            "SELECT p.ProductId AS ProductId, p.ProductName AS ProductName " +
            "FROM [{{schema}}].[ShopProducts] AS p " +
            "WHERE p.UnitPrice > @minPrice " +
            "ORDER BY p.UnitPrice DESC, p.ProductId ASC";

        // EF Core sends an interpolated decimal argument of SqlQuery as a decimal(18,2)
        // parameter; the same parameter type is declared here.
        var parameters = new DynamicParameters();
        parameters.Add("minPrice", minPrice, DbType.Decimal, precision: 18, scale: 2);

        return connection.Query(sql, parameters).ToList();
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
    "A system reminder attached by the interface containing the user's email address - ignored, not used in the translation.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, model name and ID) - ignored except for the model name and ID reported in the field \"model\"."
  ],
  "assumptions": [
    "The query file keeps the input file name FindResult.query.cs. The public static class is named FindResult after the query and its single public static method keeps the source method name Query, because a C# method cannot carry the name of its enclosing class.",
    "The parameter minPrice keeps the source type decimal. The integer the caller passes is assumed to reach it by implicit conversion or by conversion to the declared parameter type, as it must for the source method, which also declares decimal.",
    "EF Core 10 sends an interpolated decimal argument of Database.SqlQuery as a decimal(18,2) parameter (its default mapping for System.Decimal). The Dapper parameter is therefore declared as DbType.Decimal with precision 18 and scale 2 through DynamicParameters instead of an anonymous object. For integer arguments the result is identical either way.",
    "The source SqlQuery call is not composed further, so EF Core executes the SQL text as written; the translated SQL is the same statement with a named Dapper parameter @minPrice.",
    "The table is written as [{{schema}}].[ShopProducts], with brackets as in the DDL, where the source writes {{schema}}.ShopProducts. It is assumed that the real schema name is valid inside brackets.",
    "The projection type ProductRow and the context ShopContext are not defined in the input. As the task prescribes for projections, the query returns List<dynamic> (Dapper rows with the columns ProductId and ProductName), and no ProductRow class is added.",
    "The entity classes stay in one file, Shop.cs, as in the input. The [Table] attributes (with Schema = \"{{schema}}\") and [Key] attributes from System.ComponentModel.DataAnnotations (part of the .NET 10 base class library, no extra package) are kept as documentation only. The EF Core [PrimaryKey] attributes are removed and replaced by comments naming the composite keys.",
    "Non-nullable string properties are initialised with string.Empty to avoid nullable warnings (CS8618); Dapper overwrites them when it materialises rows.",
    "The using directives for System, System.Collections.Generic and System.Linq are written out although the caller supplies them implicitly; the duplicate produces only a hidden diagnostic."
  ]
}
```