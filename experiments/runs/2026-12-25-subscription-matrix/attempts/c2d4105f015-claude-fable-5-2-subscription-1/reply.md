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

FILE: FindResult.query.cs | CSharpQuery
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
        const string sql = @"
SELECT
    [ol].[LineNumber] AS [LineNumber],
    CASE
        WHEN [ol].[Quantity] > 5 THEN N'bulk'
        ELSE N'single'
    END AS [Volume]
FROM [{{schema}}].[ShopOrderLines] AS [ol];";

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
    "The interface attached a system reminder containing the user's account email address; it was ignored and not used in the translation.",
    "The interface supplied environment information (primary working directory, platform, shell, OS version, current date, model identity); only the model identity was used, to fill the 'model' field of this report, and the rest was ignored."
  ],
  "assumptions": [
    "The input file Shop.cs is translated into one entity file of the same name holding all seven classes, in the namespace Shop.",
    "The [Table(..., Schema = \"{{schema}}\")] annotations are kept because System.ComponentModel.DataAnnotations.Schema is part of the .NET 10 base class library and needs no extra package; Dapper ignores them. The EF Core attribute [PrimaryKey] and the [Key] attribute were removed because Dapper needs no key metadata and the Microsoft.EntityFrameworkCore package is not referenced.",
    "Non-nullable string properties are initialised with string.Empty so that the file compiles without nullable warnings; Dapper overwrites the values when it materialises rows.",
    "The static class holding the query is named FindResultQuery, because C# forbids a member with the same name as its enclosing type; the method keeps the name FindResult.",
    "The query file keeps the input name FindResult.query.cs.",
    "The EF Core conditional (ol.Quantity > 5 ? \"bulk\" : \"single\") is translated into a CASE expression with Unicode literals N'bulk' and N'single', as EF Core generates for SQL Server; Quantity is NOT NULL, so no NULL branch is needed.",
    "The source query has no filter and no ordering, so the translation returns every row of ShopOrderLines without ORDER BY; the order of rows is not compared.",
    "The projection is returned as List<dynamic> (Dapper rows) with the columns LineNumber (int) and Volume (string).",
    "No command timeout and no transaction are set in the translated code; they are left to the caller."
  ]
}
```