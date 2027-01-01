FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
public class ShopOrder
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
public class ShopOrderLine
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int ProductId { get; set; }

    public string Description { get; set; } = null!;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    public string Name { get; set; } = null!;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LinkId { get; set; }

    public int FromProductId { get; set; }

    public int ToProductId { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQueries
{
    public static IQueryable<ShopOrderLine> FindResult(DbContext ctx, int skip, int take)
    {
        return ctx.Set<ShopOrderLine>()
            .FromSqlRaw(
                "SELECT * FROM {{schema}}.ShopOrderLines AS ol ORDER BY ol.LineNumber ASC OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY",
                new SqlParameter("@skip", skip),
                new SqlParameter("@take", take))
            .OrderBy(ol => ol.LineNumber);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT * FROM {{schema}}.ShopOrderLines AS ol ORDER BY ol.LineNumber ASC OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model); exact version not stated",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the table ShopOrderLines is named in the input. The other six tables are assumed to be the plural of their class names: ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks.",
    "Primary keys are not stated in the input and are assumed from the names: CustomerId, ProductId, DepartmentId and LinkId are single-column keys; ShopOrder uses (CompanyId, OrderId); ShopOrderLine uses (CompanyId, OrderId, LineNumber); ShopOrderLineAllocation uses (CompanyId, OrderId, LineNumber, AllocationId). Each is assumed unique in the database, because Entity Framework Core needs a key for every entity type.",
    "Column names equal property names and no column is renamed. FindResult relies on SELECT * returning columns that match the ShopOrderLine properties.",
    "No navigation properties or foreign keys are added, because the input has none.",
    "Non-nullable reference properties get a null! initializer only to avoid CS8618 warnings; this does not change the mapping. Nullability of columns is assumed to follow the input's nullable annotations.",
    "Single-column keys are marked DatabaseGenerated None, so no identity is assumed; the translation performs no writes.",
    "The decimal properties carry no store type, so Entity Framework Core's default decimal(18,2) applies to model metadata only. Reads are not affected.",
    "The DateTime property and the bool property are mapped by the default conventions (datetime2 and bit). The actual column types are not stated in the input.",
    "FindResult uses FromSqlRaw with the SQL text of FindResult.sql, embedded as a literal because the file cannot be read at run time. The source ORDER BY, OFFSET and FETCH NEXT are kept inside the SQL, so paging is done by the database as in the source.",
    "An outer OrderBy(LineNumber) is composed after FromSqlRaw so that the row order is guaranteed by the outermost query. It matches the source order. Rows with equal LineNumber have no defined order in the source or in the translation, so the caller should compare such rows as a set or use a tie-breaker.",
    "The parameters are passed as SqlParameter objects named @skip and @take, typed int from the C# values. Zero or negative values produce the same SQL errors as the source SQL.",
    "The query class is named FindResultQueries, because a class cannot have the same name as a member inside it. The method is named FindResult, as in the input.",
    "The SqlQuery file FindResult.sql is the translated input file, with the same SQL text and the {{schema}} placeholder, which the C# string also contains.",
    "All entity classes are kept in one file, Shop.cs, which uses the namespace Shop from the input. Composite keys use the PrimaryKey attribute of Entity Framework Core 7 or later.",
    "The query was not executed, and no SQL was run against the database."
  ]
}
```