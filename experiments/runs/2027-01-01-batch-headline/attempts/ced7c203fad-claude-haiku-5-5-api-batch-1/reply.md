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
    public int CompanyId { get; set; }

    [Key]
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
    public int CompanyId { get; set; }

    [Key]
    public int OrderId { get; set; }

    [Key]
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
    public int CompanyId { get; set; }

    [Key]
    public int OrderId { get; set; }

    [Key]
    public int LineNumber { get; set; }

    [Key]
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
FILE: FindResult.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<ShopOrderLine> FindResult(IDbConnection connection, int skip, int take)
    {
        const string sql = """
            SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice]
            FROM [{{schema}}].[ShopOrderLines]
            ORDER BY [LineNumber] ASC
            OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY
            """;
        return connection.Query<ShopOrderLine>(sql, new { skip, take }).ToList();
    }
}
```
REPORT:
```json
{
  "model": "Claude (Anthropic); the exact model version is not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java Integer primary keys and Java int columns marked nullable=false map to non-nullable C# int; nullable String columns (Notes, ParentDepartmentId) map to string? and int?; non-nullable String columns map to string initialized to string.Empty.",
    "Java LocalDateTime maps to DateTime, boolean to bool, BigDecimal to decimal, and Java int to int.",
    "Composite keys are marked with [Key] on each key property as annotation only; Dapper does not use these attributes, and the caller uses no EF-style key validation.",
    "[Table(..., Schema = \"{{schema}}\")] is written as the table annotation. Dapper ignores it; the table name and schema in the SQL text are the actual mapping.",
    "Dapper matches columns to properties by name, case-insensitively, with the default type map; column names equal property names, so no Column attributes are needed.",
    "Each table in the SQL text is written as [{{schema}}].[TableName] with brackets around the schema and table names.",
    "The JPQL 'limit :take offset :skip' is translated to T-SQL 'OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY' with 'ORDER BY [LineNumber] ASC' as the only ordering, mirroring the source. Rows with equal LineNumber across different CompanyId/OrderId have no defined order in the source or in the translation, so page boundaries among ties are not guaranteed to match; no tie-breaker was added.",
    "The query class is named FindResultQuery, because a class named FindResult would conflict with the method name FindResult.",
    "The ShopOrderLine entity returned by the query has the seven columns listed in the call specification, all selected explicitly.",
    "The ShopOrder IdClass and the nested CustomerOrderId, OrderLineId and OrderLineAllocationId classes are not translated as separate types, because Dapper needs no identifier class and the composite key is expressed by the [Key] properties.",
    "The CustomerId column of ShopCustomer is identity-generated; it is marked with DatabaseGenerated(Identity) for the annotation only.",
    "Language and environment settings of the caller are taken as given; no connection or session settings are set in the code."
  ]
}
```