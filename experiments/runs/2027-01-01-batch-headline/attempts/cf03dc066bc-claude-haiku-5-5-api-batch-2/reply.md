FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT c.[CustomerId] AS [CustomerId],
                   (c.[Name] + N' (' + c.[Notes] + N')') AS [Label]
            FROM [{{schema}}].[ShopCustomers] AS c
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each entity class is written to its own file, named after the class; the entity classes keep the names and property names of the input.",
    "The virtual modifiers of the NHibernate entities are dropped, since Dapper needs no proxies.",
    "Each entity carries a Table attribute (System.ComponentModel.DataAnnotations.Schema) with the table name and Schema = \"{{schema}}\"; Dapper does not read it. Column names match the property names, so no Column attributes are written. No Key attributes are written, because the composite keys would need column orders and nothing reads them.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; nullable columns (Notes, ParentDepartmentId) are declared nullable.",
    "Type mapping: INT to int, NVARCHAR/VARCHAR to string, DECIMAL(18,4) to decimal, BIT to bool, DATETIME2(3) to DateTime, and the hbm type AnsiString to string, since Dapper maps the SQL type to string.",
    "The HQL concat(...) is translated to the T-SQL + operator, not to CONCAT(). The source mapping of concat on SQL Server is, to my understanding, the + operator, so a NULL Notes gives a NULL Label; CONCAT() would instead treat NULL as an empty string and return different rows. With CONCAT_NULL_YIELDS_NULL on, + yields NULL as the source does.",
    "The literals ' (' and ')' are written as Unicode literals N' (' and N')' to match the NVARCHAR column; this does not change the value.",
    "The FindResult query takes no parameters, so its method signature has only the IDbConnection argument and returns List<dynamic>; the row columns are CustomerId and Label, as the aliases give them.",
    "The query file uses the using directives Dapper and System.Data; System.Linq (for ToList) and System.Collections.Generic are implicit in the caller's build and are not repeated.",
    "Only the FindResult query is translated; the HQL file is the only query in the input. No repository, configuration or connection string is written, as the reply instructions require.",
    "The table alias c is used in the SQL, and the schema placeholder {{schema}} is written inside square brackets as the only schema in the SQL text."
  ]
}
```