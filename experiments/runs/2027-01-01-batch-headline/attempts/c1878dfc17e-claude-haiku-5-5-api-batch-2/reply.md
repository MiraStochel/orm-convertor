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
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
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
    public string Description { get; set; } = null!;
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
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = null!;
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
using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT [ProductId], COUNT(DISTINCT [OrderId]) AS [Orders]
            FROM [{{schema}}].[ShopOrderLines]
            GROUP BY [ProductId]
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The EF query groups ShopOrderLines by ProductId and counts distinct OrderId values per group, so the translation is SELECT ProductId, COUNT(DISTINCT OrderId) AS Orders ... GROUP BY ProductId. OrderId alone is the distinct key, not (CompanyId, OrderId), because the source counts x.OrderId only.",
    "The query returns List<dynamic> with the columns ProductId and Orders, in that order, as the FindResult specification requires. The method takes only the IDbConnection parameter.",
    "Identifiers in the SQL are bracketed; the schema placeholder {{schema}} is written as the schema of the table, as rule 4 requires.",
    "The EF-only attributes [PrimaryKey] from Microsoft.EntityFrameworkCore are not available to the caller (no EF package), so they are omitted. The composite keys are expressed with System.ComponentModel.DataAnnotations [Key] and [Column(Order = n)] in the same order as the PrimaryKey attribute listed them. Dapper does not use them for mapping.",
    "Non-nullable reference properties carry the null-forgiving initializer '= null!' to avoid nullable warnings under nullable reference types. This does not change column mapping.",
    "All entity classes are kept in one file, Shop.cs, since the input has one such file. The query file keeps the input name FindResult.query.cs, with the class named FindResultQuery so that it does not clash with the method name.",
    "The [Table] annotations keep the Schema = \"{{schema}}\" placeholder as required by rule 4. Dapper maps columns to properties by name with the default settings, so the annotations do not affect the query.",
    "Dapper's dynamic row uses the column labels ProductId and Orders; the comparison ignores row order, as specified."
  ]
}
```