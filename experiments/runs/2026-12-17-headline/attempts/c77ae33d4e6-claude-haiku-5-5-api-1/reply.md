FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int? CustomerId { get; set; }
    public string? Name { get; set; }
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    public int? CompanyId { get; set; }
    public int? OrderId { get; set; }
    public int? CustomerId { get; set; }
    public DateTime? PlacedAt { get; set; }
    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    public int? CompanyId { get; set; }
    public int? OrderId { get; set; }
    public int? LineNumber { get; set; }
    public int? ProductId { get; set; }
    public string? Description { get; set; }
    public int Quantity { get; set; }
    public decimal? UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    public int? CompanyId { get; set; }
    public int? OrderId { get; set; }
    public int? LineNumber { get; set; }
    public int? AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    public int? ProductId { get; set; }
    public string? ProductName { get; set; }
    public string? Sku { get; set; }
    public decimal? UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    public int? DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string? Name { get; set; }
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    public int? LinkId { get; set; }
    public int? FromProductId { get; set; }
    public int? ToProductId { get; set; }
}
```

FILE: FindScalarSubquery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindScalarSubqueryMapper
{
    public static List<ShopOrderLine> FindScalarSubquery(IDbConnection connection)
    {
        const string sql = "SELECT * FROM {{schema}}.ShopOrderLines AS ol WHERE ol.UnitPrice > (SELECT AVG(p.UnitPrice) FROM {{schema}}.ShopProducts AS p WHERE p.UnitPrice > 1)";
        return connection.Query<ShopOrderLine>(sql, new { }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, an Anthropic model; the exact version is not known to me from this context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The Java classes map to C# entities in namespace Shop. Java Integer, String, BigDecimal and LocalDateTime become int?, string?, decimal? and DateTime? because they are nullable reference-type fields in Java. Java int becomes int and boolean becomes bool.",
    "Column names equal the Java field names, as the resultMaps state. Dapper matches columns to properties case-insensitively, as MyBatis auto-mapping does.",
    "ShopMapper.xml holds only resultMaps and no queries. Dapper has no resultMap concept, so the entity classes carry the mapping. No file is emitted for it, because the roles allowed are CSharpEntity and CSharpQuery only. Its id elements have no Dapper counterpart, and they do not affect the query, which uses resultType and not resultMap.",
    "The table names ShopOrderLines and ShopProducts come from the SQL text. The other table names (ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopDepartments, ShopProductLinks) are assumed to be the plural of the class names. They appear only in Table attributes and are not used by any query.",
    "The Table attributes come from System.ComponentModel.DataAnnotations.Schema, which is part of the shared framework. Dapper does not read them, so they have no effect on the query.",
    "The XML entity &gt; in the SQL is decoded to > in the C# string. The SQL text is otherwise kept verbatim, with SELECT * and the subquery unchanged.",
    "The query has no parameters, so the call passes an empty anonymous object, new { }.",
    "The query class is named FindScalarSubqueryMapper, after the source mapper, and the file is named FindScalarSubquery.cs. The method FindScalarSubquery returns List<ShopOrderLine>, because the source resultType is ShopOrderLine.",
    "Extra columns that SELECT * returns beyond the entity properties are ignored by Dapper, as they are by MyBatis auto-mapping. Dapper uses buffered reads by default, which yields the same rows.",
    "The {{schema}} placeholder is written in the SQL text and in the Table attributes, as the rules require."
  ]
}
```