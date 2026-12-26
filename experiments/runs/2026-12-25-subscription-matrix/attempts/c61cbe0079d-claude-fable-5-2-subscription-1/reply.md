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

FILE: FindResult.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindResultMapper
{
    public static List<dynamic> FindResult(IDbConnection connection)
    {
        const string sql =
            "SELECT ol.[LineNumber] AS [LineNumber], ol.[Quantity] * ol.[UnitPrice] AS [Total] " +
            "FROM [{{schema}}].[ShopOrderLines] AS ol";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder supplied by the interface containing the user's email address; it was ignored and is not used or reproduced anywhere in the translation.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, model name); it was ignored except for the model name, which is used only in the 'model' field of this report."
  ],
  "assumptions": [
    "The query method FindResult is placed in a public static class named FindResultMapper, after the source mapper namespace Shop.FindResultMapper; the caller is assumed to locate the query by its method name FindResult.",
    "The source query declares resultType ShopOrderLine but selects only LineNumber and a computed Total; following the task description it is translated as a projection that returns List<dynamic> with the columns LineNumber (int) and Total (decimal).",
    "ShopMapper.xml contains only result maps and no query. Dapper maps columns to properties by name, so that file is translated by the entity classes alone and gets no file of its own.",
    "Entity properties are typed after the table columns rather than after the Java wrapper types: NOT NULL INT columns become int although the Java fields are Integer, the nullable ParentDepartmentId becomes int?, nullable NVARCHAR columns become string?, and NOT NULL string columns become string initialised to string.Empty to avoid nullable warnings.",
    "The private Java fields are translated to public properties with a getter and a setter under the same names.",
    "The schema placeholder and all identifiers are written in brackets in the SQL text ([{{schema}}].[ShopOrderLines]), as in the DDL; this is assumed to be equivalent to the unbracketed form of the source after the placeholder is replaced.",
    "No command timeout is set in the code, because the task states that the caller supplies the environment (120 seconds) and the translation must not configure it.",
    "The explicit using directives for System.Collections.Generic and System.Linq in the query file repeat the caller's implicit usings; this is assumed to be harmless, since it produces only a hidden diagnostic."
  ]
}
```