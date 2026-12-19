FILE: Shop.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("Name")]
    public string Name { get; set; } = string.Empty;

    [Column("Notes")]
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    [Key]
    [Column("CompanyId", Order = 0)]
    public int CompanyId { get; set; }

    [Key]
    [Column("OrderId", Order = 1)]
    public int OrderId { get; set; }

    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("PlacedAt")]
    public DateTime PlacedAt { get; set; }

    [Column("IsCancelled")]
    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    [Key]
    [Column("CompanyId", Order = 0)]
    public int CompanyId { get; set; }

    [Key]
    [Column("OrderId", Order = 1)]
    public int OrderId { get; set; }

    [Key]
    [Column("LineNumber", Order = 2)]
    public int LineNumber { get; set; }

    [Column("ProductId")]
    public int ProductId { get; set; }

    [Column("Description")]
    public string Description { get; set; } = string.Empty;

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice")]
    public decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    [Key]
    [Column("CompanyId", Order = 0)]
    public int CompanyId { get; set; }

    [Key]
    [Column("OrderId", Order = 1)]
    public int OrderId { get; set; }

    [Key]
    [Column("LineNumber", Order = 2)]
    public int LineNumber { get; set; }

    [Key]
    [Column("AllocationId", Order = 3)]
    public int AllocationId { get; set; }

    [Column("AllocatedQuantity")]
    public int AllocatedQuantity { get; set; }

    [Column("Notes")]
    public string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Column("ProductName")]
    public string ProductName { get; set; } = string.Empty;

    [Column("Sku", TypeName = "varchar")]
    public string Sku { get; set; } = string.Empty;

    [Column("UnitPrice")]
    public decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [Column("DepartmentId")]
    public int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public int? ParentDepartmentId { get; set; }

    [Column("Name")]
    public string Name { get; set; } = string.Empty;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    [Column("LinkId")]
    public int LinkId { get; set; }

    [Column("FromProductId")]
    public int FromProductId { get; set; }

    [Column("ToProductId")]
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
            FROM {{schema}}.ShopProducts AS p
            LEFT JOIN {{schema}}.ShopOrderLines AS ol
                ON ol.ProductId = p.ProductId
                AND p.ProductId IN (SELECT l.ProductId FROM {{schema}}.ShopOrderLines AS l WHERE l.Quantity > 5)
            """;

        return connection.Query<dynamic>(sql).ToList();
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
    "The mapping file Shop.hbm.xml has no counterpart in the output: Dapper needs no mapping file, so its table, schema, key and column information is carried as System.ComponentModel.DataAnnotations attributes ([Table] with Schema = \"{{schema}}\", [Key], [Column] with Order for composite keys) on the entity classes. No XML, configuration or repository class is produced.",
    "All entity classes of Shop.cs are written into one file Shop.cs with the namespace Shop; the class and property names are kept.",
    "The 'virtual' modifiers are dropped, since the entities are plain classes.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; nullable columns (Notes, ParentDepartmentId, Notes of the allocation) are typed string? and int?.",
    "The AnsiString mapping of ShopProduct.Sku is typed as string and annotated with TypeName = \"varchar\"; the other types follow the hbm types (Int32 to int, DateTime to DateTime, Boolean to bool, Decimal to decimal).",
    "Only the query FindSubqueryInAJoinCondition exists in the input, so only one query file is produced. It takes only the IDbConnection and no parameters, as the caller specifies.",
    "The class and method cannot share a name in C#, so the static class is named FindSubqueryInAJoinConditionQuery and the method is FindSubqueryInAJoinCondition; the file is named FindSubqueryInAJoinCondition.cs.",
    "The HQL 'left join ... with <condition>' is translated to a SQL LEFT JOIN whose ON clause is the HQL condition, with the uncorrelated IN subquery kept unchanged. The SELECT aliases ProductName and Description are kept so that the dynamic rows carry those column names.",
    "The table names are the mapped table names ShopProducts and ShopOrderLines, each written with the {{schema}} placeholder in the SQL text.",
    "The query returns List<dynamic> from connection.Query<dynamic>(sql).ToList(). Null Description values from the left join are returned as null.",
    "The implicit usings System, System.Collections.Generic and System.Linq are supplied by the caller and are therefore not written in the files; the files carry System.ComponentModel.DataAnnotations, System.ComponentModel.DataAnnotations.Schema, System.Data and Dapper where they need them.",
    "The entity attributes are descriptive only; Dapper maps columns to properties by name, which matches the column names here."
  ]
}
```