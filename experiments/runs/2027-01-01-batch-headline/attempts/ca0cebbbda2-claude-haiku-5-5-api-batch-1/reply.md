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
    public string Name { get; set; }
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
    public string Description { get; set; }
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
    [Key]
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public string Sku { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; }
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
    private const string Sql = @"SELECT [LineNumber] AS [LineNumber], CASE WHEN [Quantity] > 5 THEN N'bulk' ELSE N'single' END AS [Volume] FROM [{{schema}}].[ShopOrderLines]";

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not determinable from within this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The EF Core-only [PrimaryKey(...)] attributes on ShopOrder, ShopOrderLine and ShopOrderLineAllocation are dropped, because they belong to Microsoft.EntityFrameworkCore and the translation uses no EF package; the composite keys are not represented in the entity classes, which Dapper does not need.",
  "[Key] and [Table] are kept from System.ComponentModel.DataAnnotations(.Schema), which is part of the framework; every [Table] carries Schema = \"{{schema}}\".",
  "The entity classes stay in one file, Shop.cs, with the input's property names and types; the System using is omitted because System is a caller-supplied implicit using.",
  "Non-nullable string properties (Name, Description, ProductName, Sku) keep their input form, so the compiler may emit CS8618 warnings for them; this does not affect the mapping.",
  "The query is the input's projection with no filter: every row of ShopOrderLines is returned, with LineNumber and Volume, where Volume is 'bulk' when Quantity > 5 and 'single' otherwise, expressed as a T-SQL CASE expression.",
  "The literals 'bulk' and 'single' are written as N'' (nvarchar) literals, the type EF Core produces for a .NET string; the values compared are the same.",
  "The method returns List<dynamic> because the query returns a projection; it uses the non-generic Dapper Query(sql) overload and materializes it with ToList().",
  "The source file name FindResult.query.cs is kept, since it ends in .cs as the role requires; the static class is named FindResultQuery so that the method can be named FindResult as the caller expects.",
  "The SQL table reference is [{{schema}}].[ShopOrderLines], with the placeholder written as the schema of the table, as the rules require.",
  "Row order is not compared, so the SQL has no ORDER BY.",
  "No transaction, no connection creation and no configuration is added; the caller supplies the open SqlConnection and the Dapper defaults."
  ]
}
```