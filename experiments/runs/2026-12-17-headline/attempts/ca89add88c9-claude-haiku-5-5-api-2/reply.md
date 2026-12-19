FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    [Key, Column(Order = 0)]
    public int CompanyId { get; set; }
    [Key, Column(Order = 1)]
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    [Key, Column(Order = 0)]
    public int CompanyId { get; set; }
    [Key, Column(Order = 1)]
    public int OrderId { get; set; }
    [Key, Column(Order = 2)]
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    [Key, Column(Order = 0)]
    public int CompanyId { get; set; }
    [Key, Column(Order = 1)]
    public int OrderId { get; set; }
    [Key, Column(Order = 2)]
    public int LineNumber { get; set; }
    [Key, Column(Order = 3)]
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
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

FILE: FindSubqueryInAJoinCondition.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindSubqueryInAJoinConditionQuery
{
    public static List<dynamic> FindSubqueryInAJoinCondition(IDbConnection connection)
    {
        const string sql = """
            SELECT p.ProductName AS ProductName, ol.Description AS Description
            FROM [{{schema}}].[ShopProducts] AS p
            LEFT JOIN [{{schema}}].[ShopOrderLines] AS ol
                ON ol.ProductId = p.ProductId
               AND p.ProductId IN (SELECT l.ProductId FROM [{{schema}}].[ShopOrderLines] AS l WHERE l.Quantity > 5)
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude by Anthropic (exact version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.cs is translated to one entity file holding all six entity classes, as the input holds them in one file.",
    "The NHibernate attribute 'virtual' is dropped, since Dapper and plain classes need no proxies; properties keep getters and setters.",
    "Non-nullable string properties get the initializer string.Empty to avoid nullable-reference warnings (CS8618); nullable columns (Notes, ParentDepartmentId) use nullable types.",
    "Shop.hbm.xml has no file of its own in the output (only CSharpEntity and CSharpQuery roles exist). Its table and schema information is carried by [Table(..., Schema = \"{{schema}}\")] attributes, and its key information by [Key] and [Column(Order = n)] attributes on the entity classes. Dapper does not read these attributes; they document the mapping.",
    "Sku, mapped as AnsiString in the hbm.xml, becomes a C# string (VARCHAR column read as string).",
    "Composite keys get Column(Order) values in the order the hbm.xml lists the key-property elements.",
    "Dapper maps columns to properties by name; the property names equal the column names, so no column aliasing is needed in the entity-based queries (there are none in this input).",
    "The HQL query is translated to T-SQL keeping the same shape: the 'with' condition of the left join becomes the ON clause, the subquery stays in the ON clause, and the select aliases ProductName and Description are kept.",
    "The query method takes no parameters beyond the connection, since the source query has none, and it returns List<dynamic> because it is a projection.",
    "The query class is named FindSubqueryInAJoinConditionQuery, because a method cannot carry the same name as its enclosing class in C#.",
    "The SQL text uses the schema placeholder {{schema}} in every table reference, as required.",
    "Query<dynamic> returns the rows as dynamic objects whose members carry the column names ProductName and Description; the row order is not guaranteed and is not compared, as the caller specifies.",
    "The mapping's identity generator on ShopCustomer and the assigned generators on the other classes have no effect on the read-only query translation; no insert or update code was in the input and none is produced."
  ]
}
```