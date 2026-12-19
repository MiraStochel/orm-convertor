FILE: ShopCustomer.cs | CSharpEntity
```csharp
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
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    public int LinkId { get; set; }

    public int FromProductId { get; set; }

    public int ToProductId { get; set; }
}
```

FILE: FindPaginationWithBoundCounts.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindPaginationWithBoundCountsQuery
{
    public static List<ShopOrderLine> FindPaginationWithBoundCounts(IDbConnection connection, int skip, int take)
    {
        const string sql = """
            SELECT [ol].[CompanyId], [ol].[OrderId], [ol].[LineNumber], [ol].[ProductId],
                   [ol].[Description], [ol].[Quantity], [ol].[UnitPrice]
            FROM [{{schema}}].[ShopOrderLines] AS [ol]
            ORDER BY [ol].[LineNumber] ASC, [ol].[CompanyId] ASC, [ol].[OrderId] ASC
            OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY
            """;

        return connection.Query<ShopOrderLine>(sql, new { skip, take }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact model version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPQL 'limit :take offset :skip' is translated to T-SQL 'OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY', which requires an ORDER BY and is present.",
    "The JPQL orders only by LineNumber, which is not unique across orders and companies. To make the page contents deterministic, the translation adds CompanyId ASC and OrderId ASC as tie-breakers; (LineNumber, CompanyId, OrderId) is unique because it contains the primary key of ShopOrderLines. If the source's tie order differs, rows with equal LineNumber at a page boundary could differ.",
    "The query returns whole ShopOrderLine entities; the select list is the seven columns of the entity, in the order given by the caller.",
    "Dapper maps result columns to properties by name, case-insensitively; the entity property names equal the column names, so no column aliases are needed.",
    "Mapping of types: INT NOT NULL to int, INT NULL to int?, NVARCHAR/VARCHAR to string (string? where the column is nullable), DECIMAL(18,4) to decimal, BIT to bool, DATETIME2(3) to DateTime. Java Integer and boolean/int primitives are mapped to C# int and bool as the column nullability dictates.",
    "Non-nullable string properties are initialised to string.Empty so that nullable reference types produce no warnings; this does not change any mapped value read from the database.",
    "The [Table] attribute (System.ComponentModel.DataAnnotations.Schema) carries the table name and the schema placeholder {{schema}}; Dapper itself does not read it. [Key] and [Column(Order = n)] mark the primary key columns; [DatabaseGenerated] marks the identity column of ShopCustomers.",
    "The entity classes have no navigation properties for the foreign keys, because the query does not need them and Dapper does not create them.",
    "The query class is named FindPaginationWithBoundCountsQuery because a member cannot have the same name as its enclosing class; the public static method is named FindPaginationWithBoundCounts as required.",
    "The file names follow the input query name (FindPaginationWithBoundCounts.cs) and the entity class names (one file per entity class).",
    "The skip and take arguments are passed as given; negative values or a take of zero are not validated, so SQL Server rejects negative OFFSET/FETCH values as the source database would.",
    "The {{schema}} placeholder is written verbatim inside the SQL text as the schema of the table, and inside the [Table] attribute string, as required."
  ]
}
```