FILE: ShopCustomer.cs | CSharpEntity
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
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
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
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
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
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindConcatenationOverANullableColumn.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindConcatenationOverANullableColumnQuery
{
    public static List<dynamic> FindConcatenationOverANullableColumn(IDbConnection connection)
    {
        const string sql = """
            SELECT c.CustomerId AS CustomerId,
                   c.Name + N' (' + c.Notes + N')' AS Label
            FROM {{schema}}.ShopCustomers AS c
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The HQL concat(...) is translated to the T-SQL + operator, as the NHibernate MsSql dialect renders concat. With + a NULL Notes gives a NULL Label, so the translation keeps that behaviour and does not use COALESCE. If the source dialect rendered CONCAT(...) instead, NULL Notes would produce a label with an empty string, and the query would have to change to match.",
    "The Shop.hbm.xml mapping has no Dapper equivalent and the role list allows only CSharpEntity and CSharpQuery, so no file was produced for it. Its table and schema information is carried by a Table attribute (System.ComponentModel.DataAnnotations.Schema) on each entity, with schema {{schema}}, and its column names are the property names.",
    "The entity classes are split into one file per class (ShopCustomer.cs, ShopOrder.cs, and so on) and drop the 'virtual' modifiers, which existed only for NHibernate proxies.",
    "Non-nullable string properties are initialised to string.Empty so that the nullable-enabled build raises no warnings. Dapper overwrites these values on mapping, so the query results are unchanged.",
    "Composite keys and identity/assigned generators are not annotated with [Key] or similar attributes, since Dapper does not need them for reads.",
    "The query method returns List<dynamic> because the query is a projection; it uses connection.Query<dynamic>(sql).ToList() with no parameters, since the source query takes none.",
    "The SQL text uses the schema placeholder {{schema}} on the ShopCustomers table, as required. The literal ' (' and ')' from the HQL are written as N' (' and N')' so that the Unicode string literals match the nvarchar Name column.",
    "The query class is named FindConcatenationOverANullableColumnQuery, a name chosen to avoid clashing with the method of the same name. Its file is named FindConcatenationOverANullableColumn.cs, as required.",
    "Result order is not guaranteed by the query, and the caller compares rows without regard to order, so no ORDER BY was added.",
    "No tools, sources or external context were used; the translation was produced from the supplied message alone."
  ]
}
```