FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
[PrimaryKey("CompanyId", "OrderId")]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey("CompanyId", "OrderId", "LineNumber")]
public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey("CompanyId", "OrderId", "LineNumber", "AllocationId")]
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
    [Key]
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = null!;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public sealed class FindResultRow
    {
        public int ProductId { get; set; }
    }

    private const string Sql = """
WITH Walk AS (
    SELECT l.ToProductId AS ProductId, ',1,' + CAST(l.ToProductId AS NVARCHAR(MAX)) + ',' AS Path
    FROM {{schema}}.ShopProductLinks AS l
    WHERE l.FromProductId = 1
    UNION ALL
    SELECT n.ToProductId, w.Path + CAST(n.ToProductId AS NVARCHAR(MAX)) + ','
    FROM Walk AS w
    JOIN {{schema}}.ShopProductLinks AS n ON n.FromProductId = w.ProductId
    WHERE w.Path NOT LIKE '%,' + CAST(n.ToProductId AS NVARCHAR(MAX)) + ',%')
SELECT DISTINCT w.ProductId AS ProductId
FROM Walk AS w
OPTION (MAXRECURSION 10)
""";

    public static IQueryable<FindResultRow> FindResult(DbContext ctx)
    {
        return ReadRows(ctx).AsQueryable();
    }

    private static IEnumerable<FindResultRow> ReadRows(DbContext ctx)
    {
        DbConnection connection = ctx.Database.GetDbConnection();
        bool opened = false;
        if (connection.State != ConnectionState.Open)
        {
            connection.Open();
            opened = true;
        }

        try
        {
            using DbCommand command = connection.CreateCommand();
            command.CommandText = Sql;
            command.CommandTimeout = 120;
            using DbDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                yield return new FindResultRow { ProductId = reader.GetInt32(0) };
            }
        }
        finally
        {
            if (opened)
            {
                connection.Close();
            }
        }
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
WITH Walk AS (
    SELECT l.ToProductId AS ProductId, ',1,' + CAST(l.ToProductId AS NVARCHAR(MAX)) + ',' AS Path
    FROM {{schema}}.ShopProductLinks AS l
    WHERE l.FromProductId = 1
    UNION ALL
    SELECT n.ToProductId, w.Path + CAST(n.ToProductId AS NVARCHAR(MAX)) + ','
    FROM Walk AS w
    JOIN {{schema}}.ShopProductLinks AS n ON n.FromProductId = w.ProductId
    WHERE w.Path NOT LIKE '%,' + CAST(n.ToProductId AS NVARCHAR(MAX)) + ',%')
SELECT DISTINCT w.ProductId AS ProductId
FROM Walk AS w
OPTION (MAXRECURSION 10)
```

REPORT:
```json
{
  "model": "Claude (Anthropic), model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names of the entities other than ShopProductLink are not given in the input. They are assumed to be the plural of the class name (ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments), following the pattern of ShopProductLinks, which the SQL uses.",
    "Column names equal property names; column types are left to the conventions of Entity Framework Core (no TypeName or MaxLength given).",
    "Keys are not given in the input. ShopCustomer, ShopProduct, ShopDepartment and ShopProductLink use their single id property as [Key]. ShopOrder uses (CompanyId, OrderId), ShopOrderLine uses (CompanyId, OrderId, LineNumber) and ShopOrderLineAllocation uses (CompanyId, OrderId, LineNumber, AllocationId) as composite keys.",
    "No identity or value generation is declared; the queries only read rows, so this does not change results.",
    "No navigation properties or foreign keys are declared, because the input has none; the foreign-key-like id properties are mapped as plain columns.",
    "Non-nullable reference properties of the input are translated with '= null!' to avoid compiler warnings; nullable reference properties keep their '?' annotation. Nullability is the same as in the input.",
    "FindResult is a recursive common table expression with OPTION (MAXRECURSION 10). Entity Framework Core wraps FromSqlRaw and SqlQueryRaw text in a derived table, and SQL Server rejects a WITH clause and an OPTION clause inside a derived table. Therefore FindResult does not pass the SQL through FromSqlRaw or SqlQueryRaw. It runs the SQL verbatim on the DbConnection of the context, which is the same connection that Entity Framework Core uses, and it yields the rows lazily from an iterator, so the method returns an IQueryable without running the query. This is a deliberate deviation from the requested Entity Framework Core SQL methods.",
    "The SQL text is embedded in FindResult.cs as a raw string literal, because the compiled code cannot read FindResult.sql at run time. FindResult.sql holds the same statement for reference and is not compiled.",
    "The result type of FindResult is a nested public class FindResultQuery.FindResultRow with one int property ProductId. Because it is not in an entity file, the caller does not register it as an entity type.",
    "ProductId is read with GetInt32 at ordinal 0, assuming that the column is a non-null int, as the CTE's ToProductId column implies.",
    "The command timeout is set to 120 seconds on the command. The connection is opened by the query only if it is not already open, and it is closed again after the iteration.",
    "The traversal semantics (simple paths from product 1, the self-link case and the recursion limit of 10) are reproduced by keeping the original SQL unchanged, so they match the source query on the same data."
  ]
}
```