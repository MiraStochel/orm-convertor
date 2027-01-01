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

FILE: FindResult.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
    public static List<ShopOrder> FindResult(IDbConnection connection)
    {
        const string sql = """
            SELECT [CompanyId], [OrderId], [CustomerId], [PlacedAt], [IsCancelled]
            FROM [{{schema}}].[ShopOrders]
            WHERE [PlacedAt] > '2025-01-01'
            """;

        return connection.Query<ShopOrder>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic model; exact version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All entity classes from Shop.cs are translated into one file, Shop.cs, in namespace Shop with file-scoped syntax. The virtual modifiers are dropped because Dapper needs no proxies.",
    "Shop.hbm.xml has no Dapper counterpart and gets no file of its own. Its table and schema mapping is expressed by [Table(name, Schema = \"{{schema}}\")] attributes on the entity classes, which Dapper ignores, and by the schema-qualified SQL text. Its column mapping is expressed by matching property names to column names, which Dapper does by default.",
    "The [Table] attribute comes from System.ComponentModel.DataAnnotations.Schema, which is part of the .NET 10 shared framework. It is used only as documentation of the mapping.",
    "Non-nullable reference properties (Name, Description, Sku, ProductName) are initialised to string.Empty to avoid nullable warnings. Nullable columns (Notes, ParentDepartmentId) are mapped to string? and int?.",
    "Types follow the mapping: Int32 to int, String and AnsiString to string, DateTime to DateTime, Boolean to bool, Decimal to decimal. The AnsiString Sku column (VARCHAR(32)) is read as string.",
    "The HQL file FindResult.hql becomes the query file FindResult.cs. Its method is FindResult, so the enclosing static class is named FindResultQuery to avoid a member named like its type.",
    "The HQL string literal '2025-01-01' is kept as a SQL literal in the WHERE clause. SQL Server converts it to datetime2 in the same way NHibernate's inlined literal would be converted, and the query has no parameters.",
    "The query has no ORDER BY, matching the source, and the caller does not compare row order.",
    "Dapper reads the selected columns directly into ShopOrder through property-name matching. PlacedAt (DATETIME2(3)) is read as DateTime with Kind Unspecified, as NHibernate reads it.",
    "The query file uses only using Dapper; and using System.Data;. List<T> and ToList() come from the implicit usings System.Collections.Generic and System.Linq supplied by the caller, so they are not repeated. The entity file needs no using System; because System is an implicit using.",
    "The query uses connection.Query<ShopOrder>(sql) without a parameter object, because the source query has no parameters.",
    "File names use the .cs extension for both roles, and the schema placeholder {{schema}} is written in every table annotation and SQL text."
  ]
}
```