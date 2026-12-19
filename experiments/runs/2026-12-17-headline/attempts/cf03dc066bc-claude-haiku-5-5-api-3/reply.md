FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;

namespace Shop;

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
namespace Shop;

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
namespace Shop;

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
namespace Shop;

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
namespace Shop;

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindConcatenationOverANullableColumn.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindConcatenationOverANullableColumnQuery
{
    public static List<dynamic> FindConcatenationOverANullableColumn(IDbConnection connection)
    {
        const string sql = @"
SELECT c.[CustomerId] AS [CustomerId],
       c.[Name] + N' (' + c.[Notes] + N')' AS [Label]
FROM [{{schema}}].[ShopCustomers] AS c";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic), large language model; exact version not stated by the model",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The HQL concat(c.Name, ' (', c.Notes, ')') is translated with the T-SQL + operator, because NHibernate's SQL Server dialect renders concat as a + chain. Under that rendering a NULL Notes makes Label NULL, so the Dapper SQL uses + and not CONCAT(), which would treat NULL as an empty string.",
    "The HQL entity ShopCustomer maps to the table [{{schema}}].[ShopCustomers]; the schema placeholder is written in every table reference, as the rules require.",
    "The query has no parameters, so the method takes only the connection and returns every row, with the columns CustomerId and Label as dynamic members.",
    "The query returns List<dynamic> because it is a projection; Query<dynamic> is used, and the rows are materialised with ToList().",
    "One entity file is written per input class (seven files), each in the file-scoped namespace Shop, with the class and property names of the input.",
    "The NHibernate-specific 'virtual' modifier is dropped, since Dapper does not need it.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; nullable columns (Notes, ParentDepartmentId) are typed string? and int?.",
    "Dapper maps columns to properties by name, so the entity properties match the column names one to one.",
    "The DATETIME2(3) column maps to DateTime, DECIMAL(18,4) to decimal, BIT to bool, and VARCHAR(32) Sku to string.",
    "The query file's class is named FindConcatenationOverANullableColumnQuery; the public static method is named FindConcatenationOverANullableColumn as the spec requires.",
    "The SQL uses N'' literals, which produce the same nvarchar result as NHibernate's literals for this ASCII text.",
    "The explicit 'using System;' in ShopOrder.cs is kept although System is an implicit using; it is redundant but harmless."
  ]
}
```