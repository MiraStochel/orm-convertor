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
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int CustomerId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    [Key]
    [Column(Order = 0)]
    public int CompanyId { get; set; }

    [Key]
    [Column(Order = 1)]
    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    [Key]
    [Column(Order = 0)]
    public int CompanyId { get; set; }

    [Key]
    [Column(Order = 1)]
    public int OrderId { get; set; }

    [Key]
    [Column(Order = 2)]
    public int LineNumber { get; set; }

    public int ProductId { get; set; }

    public string Description { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    [Key]
    [Column(Order = 0)]
    public int CompanyId { get; set; }

    [Key]
    [Column(Order = 1)]
    public int OrderId { get; set; }

    [Key]
    [Column(Order = 2)]
    public int LineNumber { get; set; }

    [Key]
    [Column(Order = 3)]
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
using Dapper;
using System.Data;

namespace Shop;

public static class FindSubqueryInAJoinConditionQuery
{
    private const string Sql = @"
SELECT p.[ProductName] AS ProductName, ol.[Description] AS Description
FROM [{{schema}}].[ShopProducts] AS p
LEFT JOIN [{{schema}}].[ShopOrderLines] AS ol
    ON ol.[ProductId] = p.[ProductId]
   AND p.[ProductId] IN (
        SELECT l.[ProductId]
        FROM [{{schema}}].[ShopOrderLines] AS l
        WHERE l.[Quantity] > 5);";

    public static List<dynamic> FindSubqueryInAJoinCondition(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact version not stated here)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml has no XML role in the form, so its content is carried by the [Table], [Key], [Column(Order)] and [DatabaseGenerated] attributes in Shop.cs; no XML file is emitted.",
    "[Table] attributes come from System.ComponentModel.DataAnnotations.Schema, which is part of the .NET 10 shared framework and needs no package.",
    "Entity classes drop 'virtual' (NHibernate proxy marker) and are plain classes; non-nullable reference properties are initialised to string.Empty to avoid nullable warnings; nullable columns (Notes, ParentDepartmentId) keep nullable types.",
    "Sku (AnsiString in the mapping) is mapped to string; Dapper reads VARCHAR into string.",
    "The HQL 'left join ... with <condition>' is translated to a LEFT OUTER JOIN whose ON clause holds the with-condition, so every product row is kept, with null order-line columns where the join fails.",
    "The HQL entity names are mapped to their tables: ShopProduct to [ShopProducts], ShopOrderLine to [ShopOrderLines]; the subquery uses a second alias of [ShopOrderLines].",
    "The projection columns keep the names ProductName and Description; the query returns List<dynamic> from Query<dynamic>.",
    "The query class is named FindSubqueryInAJoinConditionQuery because C# forbids a member with the same name as its enclosing type; the public method keeps the query name FindSubqueryInAJoinCondition.",
    "The query has no parameters, so the method takes only the IDbConnection.",
    "Every SQL text and table attribute uses the placeholder {{schema}} as the schema.",
    "The entity files are named Shop.cs, keeping the input file name, and the query file is named FindSubqueryInAJoinCondition.cs."
  ]
}
```