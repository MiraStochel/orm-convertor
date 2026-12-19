FILE: Shop.cs | CSharpEntity
```csharp
using System;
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

FILE: FindCorrelatedExistsOverThreeColumns.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCorrelatedExistsOverThreeColumnsQuery
{
    public static List<ShopOrderLine> FindCorrelatedExistsOverThreeColumns(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId], ol.[Description], ol.[Quantity], ol.[UnitPrice]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            WHERE EXISTS (
                SELECT a.[AllocationId]
                FROM [{{schema}}].[ShopOrderLineAllocations] AS a
                WHERE a.[CompanyId] = ol.[CompanyId]
                  AND a.[OrderId] = ol.[OrderId]
                  AND a.[LineNumber] = ol.[LineNumber]
            )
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
    "Shop.hbm.xml has no Dapper counterpart file, because the role list allows only entity and query files and no configuration. Its table, schema and column mappings are carried by [Table] attributes on the entity classes and by the property names, which equal the column names.",
    "The NHibernate-specific 'virtual' modifiers were dropped, since the entities are plain classes with no lazy loading or proxies.",
    "Non-nullable reference properties are initialised to string.Empty to avoid nullable-reference warnings. Nullable columns (Customers.Notes, OrderLineAllocations.Notes, Departments.ParentDepartmentId) are typed string? and int?.",
    "Type mapping: AnsiString Sku becomes string; DECIMAL(18,4) becomes decimal; DATETIME2(3) becomes DateTime; BIT becomes bool; INT becomes int.",
    "The HQL 'from ShopOrderLine ol where exists (...)' is translated as a SELECT over [{{schema}}].[ShopOrderLines] with a correlated EXISTS over [{{schema}}].[ShopOrderLineAllocations] on CompanyId, OrderId and LineNumber. The subquery's select list (AllocationId) is kept; it does not change which rows qualify.",
    "The query returns whole ShopOrderLine entities with all seven columns, in the field order given by the caller. The rows are read by Dapper's case-insensitive mapping of column names to properties. No ORDER BY is added, since the row order is not compared.",
    "The query method takes only the IDbConnection parameter, because the source query has no parameters. It uses buffered Query and ToList(); ToList comes from the implicit System.Linq using.",
    "The 'using System;' directive in Shop.cs is kept for DateTime, although System is already an implicit using. The System.ComponentModel.DataAnnotations.Schema namespace is part of the .NET 10 shared framework, so no extra package is needed.",
    "The {{schema}} placeholder is written literally in the [Table] attributes and in the SQL text, as the rules require, and is expected to be replaced before compilation.",
    "The query class is named FindCorrelatedExistsOverThreeColumnsQuery to hold the method FindCorrelatedExistsOverThreeColumns, because the file name is taken from the query name.",
    "No Dapper-specific key attributes were added, since the read-only query needs none. The identity and assigned generators of the mapping have no effect on a read."
  ]
}
```