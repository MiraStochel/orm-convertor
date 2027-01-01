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
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<ShopDepartment> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT d.DepartmentId, d.ParentDepartmentId, d.Name
            FROM {{schema}}.ShopDepartments AS d
            WHERE d.ParentDepartmentId < ANY (
                SELECT c.DepartmentId
                FROM {{schema}}.ShopDepartments AS c
                WHERE c.ParentDepartmentId = d.DepartmentId)
            """;

        return connection.Query<ShopDepartment>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The HQL query FindResult.hql is translated to T-SQL with the comparison '< ANY (subquery)', which is the SQL form of HQL 'some'; ANY and SOME are synonyms in T-SQL, so the row set is the same.",
    "Rows whose ParentDepartmentId is NULL are excluded, as the comparison yields unknown in both the source and the translation.",
    "The table is written as {{schema}}.ShopDepartments (unquoted, with aliases d and c); the placeholder is assumed to expand to a plain identifier.",
    "Table names come from the mapping: ShopDepartments. Column names equal property names, so Dapper maps them without a column-name mapping.",
    "The query class is named FindResultQuery because a C# class cannot have the same name as its member method FindResult; the method itself is named FindResult as specified.",
    "The query has no parameters, so the method takes only IDbConnection connection.",
    "No ORDER BY is added, since the order of rows is not compared.",
    "The 'virtual' modifiers of the NHibernate entities are dropped: Dapper needs no proxies or lazy loading.",
    "Entity classes were written for every input class, one file each, with property types taken from the mapping (Int32 to int, String to string, AnsiString to string, Decimal to decimal, DateTime to DateTime, Boolean to bool); nullable columns are nullable in C# as in the input.",
    "Non-nullable string properties are initialized to string.Empty to avoid nullable-reference warnings; this does not change the mapped column or its values.",
    "The id generators, composite keys and not-null constraints of the mapping are not represented in the C# code, since Dapper does not use them for reading; they remain in the database.",
    "The DateTime column is assumed to be read as DateTime by the SQL Server driver, and the decimal columns as decimal; no type handler is registered, as the environment requires.",
    "The entity files carry 'using System;' where DateTime is used, although System is also an implicit using of the caller; the duplicate is harmless."
  ]
}
```