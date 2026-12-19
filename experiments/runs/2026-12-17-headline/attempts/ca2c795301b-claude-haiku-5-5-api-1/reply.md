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

FILE: FindNestedInUnderADisjunctionAsTheRightSideOfIn.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindNestedInUnderADisjunctionAsTheRightSideOfInQuery
{
    public static List<ShopOrderLine> FindNestedInUnderADisjunctionAsTheRightSideOfIn(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice
            FROM {{schema}}.ShopOrderLines AS ol
            WHERE ol.Quantity > 1
              AND ol.ProductId IN (
                  SELECT l2.ToProductId
                  FROM {{schema}}.ShopProductLinks AS l2
                  WHERE l2.FromProductId = 3
                     OR l2.FromProductId IN (
                         SELECT l1.ToProductId
                         FROM {{schema}}.ShopProductLinks AS l1
                         WHERE l1.FromProductId = 3))
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each entity class is written to its own file, named after the class, in namespace Shop with a file-scoped namespace.",
    "Each entity carries a System.ComponentModel.DataAnnotations.Schema.Table attribute with the table name and Schema = \"{{schema}}\"; Dapper does not use it, so it only documents the mapping.",
    "The NHibernate 'virtual' modifiers were dropped because Dapper needs no proxies.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; nullable columns (Notes, ParentDepartmentId) use nullable types, as in the input.",
    "Sku, mapped as AnsiString in the input, is kept as a C# string; Dapper reads it through the driver's type mapping.",
    "The HQL has no parameters, so the query method takes only the IDbConnection.",
    "The HQL is translated to T-SQL with the same semantics: the nested IN subqueries, the OR, the literals 1 and 3 and the comparison Quantity > 1 are kept as written. The ToProductId and FromProductId columns are NOT NULL, so IN/NOT-IN NULL behaviour is unaffected by the translation.",
    "The query selects exactly the seven columns in the order the caller reads them and maps them to ShopOrderLine by property name; Dapper matches column names to properties case-insensitively.",
    "The query class is named FindNestedInUnderADisjunctionAsTheRightSideOfInQuery because a C# member cannot have the same name as its enclosing class; the public method keeps the required name FindNestedInUnderADisjunctionAsTheRightSideOfIn.",
    "The query file uses a C# 11 raw string literal for the SQL; the {{schema}} placeholder is written literally in the SQL text and is replaced before compilation.",
    "Table references in the SQL use the schema placeholder without brackets, which assumes the real schema name is a plain identifier.",
    "The rows are returned as a List<ShopOrderLine>; row order is not guaranteed, as the caller does not compare it.",
    "The file names end in .cs for both roles, as required."
  ]
}
```