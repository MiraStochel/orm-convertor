FILE: Shop.cs | CSharpEntity
```csharp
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
using System.Data;
using Dapper;

namespace Shop;

public static class FindCorrelatedExistsOverThreeColumnsQuery
{
    public static List<ShopOrderLine> FindCorrelatedExistsOverThreeColumns(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice
            FROM [{{schema}}].[ShopOrderLines] AS ol
            WHERE EXISTS (
                SELECT 1
                FROM [{{schema}}].[ShopOrderLineAllocations] AS a
                WHERE a.CompanyId = ol.CompanyId
                  AND a.OrderId = ol.OrderId
                  AND a.LineNumber = ol.LineNumber)
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, an Anthropic model (exact version not known to me with certainty)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The HQL query FindCorrelatedExistsOverThreeColumns is translated to T-SQL: the outer ShopOrderLines rows are kept where an ShopOrderLineAllocations row exists with the same CompanyId, OrderId and LineNumber. EXISTS does not duplicate rows, so the result matches the NHibernate query.",
    "Shop.hbm.xml has no Dapper counterpart and produces no file. Its table names, schema, and column names are carried into the SQL text and the entity property names. No mapping configuration, repository or connection string is created.",
    "The schema placeholder is written as [{{schema}}] (bracketed) in every table reference of the SQL text.",
    "All entity classes are kept in one file, Shop.cs, in the file-scoped namespace Shop. The virtual modifiers are dropped because Dapper needs no proxies. Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; nullable types are kept as in the input.",
    "The query class is named FindCorrelatedExistsOverThreeColumnsQuery, and the public static method keeps the source query name FindCorrelatedExistsOverThreeColumns. The query takes only the IDbConnection parameter, since the source query has no parameters.",
    "The SELECT lists the seven columns explicitly, with the same names as the entity properties, so Dapper maps them by name into ShopOrderLine instances.",
    "The connection is used as supplied. Dapper opens it if it is closed.",
    "The output uses List<T> and the System.Linq ToList() call, relying on the implicit System.Linq using the caller supplies.",
    "The SQL is written for SQL Server 2022 T-SQL, and ShopOrderLines and ShopOrderLineAllocations are assumed to exist in the schema {{schema}} with the columns named in the mapping."
  ]
}
```