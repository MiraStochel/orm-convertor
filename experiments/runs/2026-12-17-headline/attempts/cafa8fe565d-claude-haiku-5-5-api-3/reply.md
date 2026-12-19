FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

/// <summary>Maps to table [{{schema}}].[ShopCustomers].</summary>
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

/// <summary>Maps to table [{{schema}}].[ShopOrders]. Key: (CompanyId, OrderId).</summary>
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

/// <summary>Maps to table [{{schema}}].[ShopOrderLines]. Key: (CompanyId, OrderId, LineNumber).</summary>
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

/// <summary>Maps to table [{{schema}}].[ShopOrderLineAllocations]. Key: (CompanyId, OrderId, LineNumber, AllocationId).</summary>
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

/// <summary>Maps to table [{{schema}}].[ShopProducts].</summary>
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

/// <summary>Maps to table [{{schema}}].[ShopDepartments].</summary>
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

/// <summary>Maps to table [{{schema}}].[ShopProductLinks].</summary>
public class ShopProductLink
{
    public int LinkId { get; set; }

    public int FromProductId { get; set; }

    public int ToProductId { get; set; }
}
```

FILE: FindCastInAConcatenation.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCastInAConcatenationQuery
{
    public static List<dynamic> FindCastInAConcatenation(IDbConnection connection)
    {
        const string sql = @"SELECT p.[ProductId] AS [ProductId], CONCAT(N'#', CAST(p.[ProductId] AS NVARCHAR(255)), N' ', p.[ProductName]) AS [Label] FROM [{{schema}}].[ShopProducts] AS p WHERE CAST(p.[UnitPrice] AS INT) > 100";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model); exact version not reported by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Dapper maps by column name and needs no attributes; table names live only in the SQL text and in XML doc comments, because the only permitted package is Dapper (Dapper.Contrib, which has a [Table] attribute, is not allowed).",
    "Each entity doc comment names its table as [{{schema}}].[TableName], so every table carries the placeholder even though no mapping attribute is possible.",
    "The composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation (the Java @IdClass classes) are not translated; Dapper needs no key declaration, and no query uses them.",
    "Java Integer on NOT NULL columns becomes int; Java Integer on the nullable column ParentDepartmentId becomes int?; the nullable Notes columns become string?.",
    "Java int/boolean become int/bool; Java BigDecimal becomes decimal (DECIMAL(18,4)); Java LocalDateTime becomes DateTime (DATETIME2(3)).",
    "Non-nullable string properties are initialised to string.Empty so the entities compile without nullable warnings.",
    "The JPQL concat(...) becomes T-SQL CONCAT with the literal N'#' and a space; cast(... as String) becomes CAST(... AS NVARCHAR(255)); cast(... as Integer) becomes CAST(... AS INT). CAST from DECIMAL to INT truncates, as Hibernate's cast does on SQL Server.",
    "The JPQL has no parameters, so the query method takes only the connection, as the call specification requires.",
    "The query class is named FindCastInAConcatenationQuery because C# does not allow a member to have the same name as its enclosing class; the method is named FindCastInAConcatenation as the specification requires.",
    "The projection is read with connection.Query<dynamic>(sql) and returned as List<dynamic> via ToList(); System.Linq comes from the implicit usings, so no extra using is written.",
    "The namespace Shop is used for every file, as in the input's package Shop.",
    "The schema placeholder {{schema}} is written in the SQL text and in the doc comments exactly as given, to be replaced before compilation.",
    "No repository, configuration, insert, update or delete code is produced, because the input contains only entity mappings and one query."
  ]
}
```