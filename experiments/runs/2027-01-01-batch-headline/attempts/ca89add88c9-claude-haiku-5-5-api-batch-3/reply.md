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
            SELECT p.ProductName AS ProductName, ol.Description AS Description
            FROM [{{schema}}].[ShopProducts] AS p
            LEFT JOIN [{{schema}}].[ShopOrderLines] AS ol
                ON ol.ProductId = p.ProductId
               AND p.ProductId IN (SELECT l.ProductId FROM [{{schema}}].[ShopOrderLines] AS l WHERE l.Quantity > 5)
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), large language model; exact version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each entity class is written to its own file; the class, property names and property types follow the input (int, string, DateTime, bool, decimal, nullable int and string as in the mapping).",
    "The virtual modifiers were dropped, since Dapper needs none of them.",
    "Non-nullable string properties are initialised to string.Empty so that the nullable-reference-type build gives no warnings for uninitialised properties.",
    "Each entity carries a System.ComponentModel.DataAnnotations.Schema.TableAttribute with the table name and Schema = \"{{schema}}\" as the table annotation; Dapper does not read it. The column names equal the property names, so no column attributes are needed.",
    "Shop.hbm.xml has no role among the allowed output roles; its content is carried by the entity classes, the table annotations and the SQL text. The composite keys and the foreign keys are not modelled in C#, because Dapper does not use them.",
    "The AnsiString mapping of Sku (VARCHAR(32)) is represented as a C# string; Dapper reads it as string.",
    "FindResult.hql is translated to one SQL statement that keeps the HQL semantics: a LEFT JOIN of ShopProducts to ShopOrderLines, whose ON clause carries both the product-id equality and the IN subquery over ShopOrderLines with Quantity > 5. A product outside the subquery therefore still appears once, with a NULL Description.",
    "The query has no parameters, so the method takes only the connection; the literal 5 stays in the SQL text.",
    "The query returns List<dynamic> (Query<dynamic>), so each row exposes the columns ProductName and Description by these names, in that order of selection.",
    "The class holding the query method is named FindResultQuery, because a member cannot carry the name of its enclosing class.",
    "Schema placeholders are written in square brackets, as [{{schema}}].[TableName], so that the replaced schema name is a valid identifier.",
    "The bracketed table names and the subquery in the ON clause are valid in SQL Server 2022 at compatibility level 160.",
    "The translation was not compiled or run against a database; the correctness argument is by reading the HQL and the SQL only."
  ]
}
```