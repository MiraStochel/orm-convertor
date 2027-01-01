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
            SELECT [ol].[LineNumber] AS [LineNumber],
                   [ol].[Quantity] * [ol].[UnitPrice] AS [Total]
            FROM [{{schema}}].[ShopOrderLines] AS [ol]
            """;

        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact model version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All entity classes from Shop.cs are kept in one translated file, also named Shop.cs, in namespace Shop.",
    "The EF Core-only PrimaryKey attribute is removed, since it does not exist without Entity Framework. The composite keys are expressed with Key and Column(Order = n) from System.ComponentModel.DataAnnotations(.Schema), which the shared framework provides. Dapper does not use them.",
    "Table annotations are kept with Schema = \"{{schema}}\" on every entity.",
    "Non-nullable string properties are initialized with string.Empty so that nullable reference types produce no warnings. The property types and the column mapping are unchanged.",
    "The query class is named FindResultQuery, and the file keeps the name FindResult.query.cs, which ends in .cs as required for the CSharpQuery role.",
    "FindResult returns List<dynamic>. The SQL aliases the columns as LineNumber and Total, and the computation Quantity * UnitPrice runs in SQL Server.",
    "The SQL reads every row of [{{schema}}].[ShopOrderLines] with no filter and no ORDER BY, since the order of rows is not compared.",
    "The decimal result of Quantity * UnitPrice depends on the actual column types in the database, which I do not know. I assume the numeric value matches the EF result, which is computed in the same SQL multiplication.",
    "The query uses no parameters, so the method takes only the IDbConnection.",
    "The identifiers are bracket-quoted, and the schema placeholder is written inside the brackets."
  ]
}
```