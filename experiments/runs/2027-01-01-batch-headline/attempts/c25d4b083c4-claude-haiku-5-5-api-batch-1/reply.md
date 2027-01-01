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
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = """
        SELECT p.[ProductName], p.[UnitPrice]
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE p.[ProductId] IN (
            SELECT ol.[ProductId]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            WHERE ol.[Quantity] > 5
            UNION
            SELECT l.[ToProductId]
            FROM [{{schema}}].[ShopProductLinks] AS l
            WHERE l.[FromProductId] = 4)
        """;

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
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
    "The entity classes are plain public classes with get/set properties, in file-scoped namespace Shop, named after the Java classes and their Java field names (PascalCase preserved).",
    "Each entity carries a [Table(\"<name>\", Schema = \"{{schema}}\")] attribute from System.ComponentModel.DataAnnotations.Schema to keep the source's table annotation. Dapper ignores it, so it does not affect the mapping; the file's only using directive for it is included in the file.",
    "Java Integer for non-null columns maps to int; Java Integer for the nullable ParentDepartmentId maps to int?; nullable Notes columns map to string?; non-null string columns are initialised to string.Empty.",
    "Java BigDecimal maps to decimal (DECIMAL(18,4)); LocalDateTime maps to DateTime (DATETIME2(3)); primitive boolean maps to bool (BIT).",
    "The composite keys and the @IdClass classes of the source are not reproduced: the entities are plain property classes, since Dapper needs no key declarations and the query does not use them.",
    "The class FindResultQuery holds the method FindResult. C# does not allow a member to have the name of its enclosing type, so the source name FindResult is kept for the method and the file name FindResult.cs is kept, with the class renamed.",
    "The method signature is public static List<dynamic> FindResult(IDbConnection connection), with no other parameter, as the caller specifies. It runs connection.Query<dynamic>(Sql) and returns ToList(), so each row is a dynamic row with the columns ProductName and UnitPrice.",
    "The JPQL query is translated to T-SQL with the two tables ShopProducts, ShopOrderLines and ShopProductLinks in schema {{schema}}. The inner UNION is kept as a UNION inside the IN subquery; the duplicate removal of UNION does not change the result of IN.",
    "The literals 5 and 4 of the JPQL are written inline in the SQL, as in the source, so the method takes no parameter besides the connection.",
    "The SQL is a C# raw string constant. Dapper is called with no parameter object, so no Dapper parameter parsing applies to the SQL text.",
    "The Dapper default command timeout is used; the 120-second timeout is the caller's environment setting and is not passed in the code.",
    "Using directives in the files are limited to System.Data and Dapper (query file) and System.ComponentModel.DataAnnotations.Schema (entity files). System, System.Collections.Generic and System.Linq are not repeated because the caller supplies them as implicit usings.",
    "The query file uses the ordinary unmodified column names, so DefaultTypeMap.MatchNamesWithUnderscores being false does not affect the result."
  ]
}
```