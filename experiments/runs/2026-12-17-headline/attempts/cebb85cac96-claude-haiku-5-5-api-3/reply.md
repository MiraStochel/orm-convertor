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

// Composite primary key: (CompanyId, OrderId)
[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

// Composite primary key: (CompanyId, OrderId, LineNumber)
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

// Composite primary key: (CompanyId, OrderId, LineNumber, AllocationId)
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

FILE: FindArithmeticInAProjection.query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindArithmeticInAProjectionQuery
{
    public static List<dynamic> FindArithmeticInAProjection(IDbConnection connection)
    {
        const string sql = "SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total FROM {{schema}}.ShopOrderLines AS ol";
        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.cs is translated into one entity file containing all six entity classes; each class keeps its name, properties and types. Only the System.ComponentModel.DataAnnotations and System.ComponentModel.DataAnnotations.Schema usings are written, because System is an implicit using of the caller.",
    "The [Table] attributes are kept with Schema = \"{{schema}}\" for every table, as rule 4 asks. Dapper does not read them; they only document the table mapping.",
    "The [Key] attributes are kept. They are plain BCL attributes and do not affect Dapper.",
    "EF Core's [PrimaryKey] attribute is in Microsoft.EntityFrameworkCore, which is not allowed here, so it is dropped. The composite keys are recorded as comments above the classes.",
    "Non-nullable reference-type properties without initializers (Name, Sku, etc.) keep the input declarations. With nullable reference types enabled this yields CS8618 warnings, not errors; the input's own declarations are preserved.",
    "The LINQ projection is translated to one SQL SELECT with no WHERE clause, since the source query has no filter. Its rows are the same rows as ShopOrderLines in full.",
    "The Total expression Quantity * UnitPrice is computed by SQL Server with its own int-to-decimal rules; no explicit CAST is added. The EF expression is also a SQL multiplication, so the values are assumed to be equal, though the scale of the result may differ from the C# decimal.",
    "The method returns List<dynamic> from connection.Query(sql).ToList(), because the query returns a projection. The column aliases LineNumber and Total match the names the caller reads.",
    "No ORDER BY is added, because the order of rows is not compared.",
    "The query file is named FindArithmeticInAProjection.query.cs, the same as the input file, and its class is FindArithmeticInAProjectionQuery. The method name is FindArithmeticInAProjection, as required.",
    "The database table names are used as given, with the schema placeholder {{schema}} in front of each table name in the SQL text."
  ]
}
```