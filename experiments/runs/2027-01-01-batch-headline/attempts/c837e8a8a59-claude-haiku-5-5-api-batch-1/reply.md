FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

/// <summary>Maps the table [{{schema}}].[ShopCustomers].</summary>
public class ShopCustomer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

/// <summary>Maps the table [{{schema}}].[ShopOrders], key (CompanyId, OrderId).</summary>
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

/// <summary>Maps the table [{{schema}}].[ShopOrderLines], key (CompanyId, OrderId, LineNumber).</summary>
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

/// <summary>Maps the table [{{schema}}].[ShopOrderLineAllocations], key (CompanyId, OrderId, LineNumber, AllocationId).</summary>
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

/// <summary>Maps the table [{{schema}}].[ShopProducts].</summary>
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

/// <summary>Maps the table [{{schema}}].[ShopDepartments].</summary>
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

/// <summary>Maps the table [{{schema}}].[ShopProductLinks].</summary>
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
    private const string Sql = @"SELECT ol.[LineNumber] AS LineNumber,
       CASE WHEN ol.[Quantity] > 10 THEN 'bulk'
            ELSE CASE WHEN ol.[Quantity] > 5 THEN 'several' ELSE 'single' END
       END AS Volume
FROM [{{schema}}].[ShopOrderLines] AS ol";

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query FindResult is translated to T-SQL: the JPQL entity name ShopOrderLine maps to [{{schema}}].[ShopOrderLines], the alias ol is kept, and the CASE expression is kept as written. No WHERE clause exists in the source, so all rows are returned.",
    "The method is named FindResult, so its enclosing class is named FindResultQuery, because a C# member cannot have the same name as its enclosing type. The file is FindResult.cs.",
    "The method returns List<dynamic> via connection.Query(sql).ToList(); the column names LineNumber and Volume are produced by the SQL aliases. The ordering of rows is not specified by the source and none is added.",
    "The Java IdClass nested classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated: Dapper needs no key types, and composite keys are represented by the plain properties of each entity class.",
    "Entity classes are plain POCOs with public get/set properties named after the Java fields. Dapper does not use mapping attributes, so each table is documented by an XML comment carrying [{{schema}}].[TableName]; no Dapper.Contrib attributes are used because no other package may be referenced.",
    "Types are mapped as follows: Java Integer on NOT NULL columns to int; Integer on the nullable ParentDepartmentId to int?; String on NOT NULL columns to string with an empty-string initializer; String on nullable columns to string?; BigDecimal to decimal; boolean to bool; LocalDateTime to DateTime (DATETIME2(3) carries no offset, and the server and process run in UTC).",
    "The Java field names are kept as C# property names, which match the column names exactly. The source writes no Java entity-level primary-key annotations other than those in the files, so each entity's key is documented only in its comment.",
    "The reply contains no files for the source's unused tables beyond those named in the input, and no repository, configuration or connection code, as the rules require."
  ]
}
```