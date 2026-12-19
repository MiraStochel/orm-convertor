FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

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

public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}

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
        string sql = """
            SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId], ol.[Description], ol.[Quantity], ol.[UnitPrice]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            WHERE EXISTS (
                SELECT a.[AllocationId]
                FROM [{{schema}}].[ShopOrderLineAllocations] AS a
                WHERE a.[CompanyId] = ol.[CompanyId]
                  AND a.[OrderId] = ol.[OrderId]
                  AND a.[LineNumber] = ol.[LineNumber])
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not identified by the model itself",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no translated file: Dapper has no mapping files, the table and schema names are carried in the SQL text as [{{schema}}].[Table], and column names equal property names so Dapper maps them by name. The role list allows no configuration file.",
    "All entity classes are kept in one file, Shop.cs, which keeps the input file name and namespace Shop. The virtual modifiers of the NHibernate proxies are dropped, since the classes are plain classes with getters and setters.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; nullable columns (Notes, ParentDepartmentId) are typed string? and int?.",
    "The query class is named FindCorrelatedExistsOverThreeColumnsQuery because C# forbids a member having the same name as its enclosing type; the public static method keeps the query name FindCorrelatedExistsOverThreeColumns.",
    "The HQL is translated to a SELECT over [{{schema}}].[ShopOrderLines] with a correlated EXISTS over [{{schema}}].[ShopOrderLineAllocations] on CompanyId, OrderId and LineNumber; the subquery keeps the selected column AllocationId from the HQL. Rows are whole ShopOrderLine entities with no duplicates, since the primary key of ShopOrderLines is (CompanyId, OrderId, LineNumber).",
    "The method takes only the connection, as the caller specifies, so no SQL parameters are passed to Dapper.",
    "The ShopOrderLine entity is read by Dapper with the default parameterless constructor and property setters; the DECIMAL(18,4), BIT and DATETIME2 columns map to decimal, bool and DateTime without custom type handlers.",
    "The entity-only classes (ShopCustomer, ShopOrder, ShopOrderLineAllocation, ShopProduct, ShopDepartment, ShopProductLink) have no query in the input, so they are translated as entity classes only.",
    "Dapper's Query without a parameter object is used and the result is materialised with ToList(), which relies on the implicit System.Linq using of the caller's project."
  ]
}
```