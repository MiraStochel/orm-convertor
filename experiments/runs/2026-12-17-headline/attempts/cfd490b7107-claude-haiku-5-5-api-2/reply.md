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

FILE: FindBestRowPerGroupQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindBestRowPerGroupQuery
{
    private const string Sql = @"
WITH Ranked AS (
    SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.Quantity AS Quantity,
           ROW_NUMBER() OVER (PARTITION BY ol.ProductId ORDER BY ol.Quantity DESC, ol.LineNumber ASC) AS RowNumber
    FROM [{{schema}}].[ShopOrderLines] AS ol)
SELECT r.ProductId AS ProductId, r.LineNumber AS LineNumber, r.Quantity AS Quantity
FROM Ranked AS r
WHERE r.RowNumber = 1";

    public static List<dynamic> FindBestRowPerGroup(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated by the model itself",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each Java entity class maps to one C# entity class with the same name and the same property names as the Java fields, which are the column names.",
    "Table names are the plural table names from the DDL (ShopOrderLines, ShopOrderLineAllocations, and so on), written in System.ComponentModel.DataAnnotations.Schema.TableAttribute with Schema = \"{{schema}}\". Dapper does not read this attribute; it is documentation of the mapping. No Dapper.Contrib package is used.",
    "Java Integer maps to int where the column is NOT NULL and to int? where it is NULL (ShopDepartment.ParentDepartmentId). Java String maps to string where the column is NOT NULL and to string? where it is NULL (Notes columns). Non-nullable strings are initialised to string.Empty to avoid nullable warnings.",
    "Java LocalDateTime maps to DateTime (DATETIME2(3)); Java boolean maps to bool (BIT); Java BigDecimal maps to decimal (DECIMAL(18,4)).",
    "The MyBatis mapper XML files contain only resultMap definitions and one select. The resultMaps are not translated into code because Dapper maps columns to properties by name and the entity properties already match the column names. The resultMap id/result element distinctions (for example, composite keys) have no Dapper equivalent and are not reproduced.",
    "The single query findBestRowPerGroup has no parameters, so the query method takes only IDbConnection connection, and Dapper is called with the SQL text alone, without an anonymous parameter object.",
    "The query returns a projection, so the method returns List<dynamic> built with connection.Query<dynamic>(...).ToList(). Column names are ProductId, LineNumber and Quantity as in the SQL aliases.",
    "The unqualified table reference {{schema}}.ShopOrderLines in the MyBatis SQL is written as [{{schema}}].[ShopOrderLines] in the translated SQL, so the query reads the same table in the same schema.",
    "The SQL text is kept unchanged apart from bracket quoting and the schema placeholder: the same CTE, ROW_NUMBER partitioning and ordering, and the RowNumber = 1 filter, so the same rows are returned. The row order is not guaranteed and is not compared.",
    "The name of the query class is FindBestRowPerGroupQuery, the method name is FindBestRowPerGroup (the MyBatis id with the first letter capitalised), and the file name is FindBestRowPerGroupQuery.cs.",
    "The Java package Shop becomes the C# namespace Shop, file-scoped in each entity file and in the query file.",
    "The Java entity class ShopOrderLine is used as the source of the resultType ShopOrderLine, but the spec requires dynamic rows for this projection, so no ShopOrderLine entity is returned by the query."
  ]
}
```