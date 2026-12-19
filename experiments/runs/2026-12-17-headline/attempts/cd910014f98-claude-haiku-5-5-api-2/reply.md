FILE: Shop.cs | CSharpEntity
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

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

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

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindSubqueryWithAJoinAsTheRightSideOfIn.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindSubqueryWithAJoinAsTheRightSideOfInQueries
{
    public static List<ShopOrderLine> FindSubqueryWithAJoinAsTheRightSideOfIn(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId],
                   ol.[Description], ol.[Quantity], ol.[UnitPrice]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            WHERE ol.[ProductId] IN (
                SELECT ol2.[ProductId]
                FROM [{{schema}}].[ShopOrderLines] AS ol2
                INNER JOIN [{{schema}}].[ShopOrders] AS o
                    ON o.[CompanyId] = ol2.[CompanyId]
                   AND o.[OrderId] = ol2.[OrderId]
                WHERE o.[CustomerId] > 1)
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no role in the answer form and no corresponding output file; its table and schema mapping is carried by System.ComponentModel.DataAnnotations.Schema [Table] attributes on the entity classes, and column-to-property mapping relies on Dapper's default name matching.",
    "The entity classes are all written into one file, Shop.cs, in the namespace Shop; the input's 'virtual' modifiers are dropped because Dapper does not need them and the classes are meant to be plain.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; nullable columns (Customers.Notes, OrderLineAllocations.Notes, Departments.ParentDepartmentId) map to string? and int?.",
    "The source uses NHibernate types: AnsiString for Sku is mapped to string, Int32 to int, Decimal to decimal, DateTime (DATETIME2(3)) to DateTime, Boolean (BIT) to bool.",
    "The HQL 'inner join ShopOrder o with ...' is translated to an INNER JOIN with the 'with' condition as the ON clause; the HQL aliases are kept as T-SQL aliases ol, ol2 and o.",
    "The HQL query has no parameters, so the query method takes only the IDbConnection, as the caller specification requires.",
    "The SELECT list names the seven columns explicitly so that Dapper maps them by the entity property names in the required order; column names equal property names, so no aliases are needed.",
    "The query returns List<ShopOrderLine> (whole entities) via connection.Query<ShopOrderLine>(sql).ToList(); the row order is not guaranteed and is not compared by the caller.",
    "The {{schema}} placeholder is written verbatim in the [Table] attributes and in the SQL text, as the rules require.",
    "The SQL uses a C# 11+ raw string literal, which is valid under the stated C# 14 build.",
    "The query class is named FindSubqueryWithAJoinAsTheRightSideOfInQueries, with the public static method of the same name as the source query; the query file name ends in .cs.",
    "The 'using' directives in the entity file cover only what is needed (DataAnnotations.Schema); System, System.Collections.Generic and System.Linq come from the implicit usings, so 'using System;' is omitted to avoid a duplicate."
  ]
}
```