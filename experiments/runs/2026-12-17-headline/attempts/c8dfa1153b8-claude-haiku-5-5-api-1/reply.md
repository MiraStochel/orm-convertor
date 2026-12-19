FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;

namespace Shop;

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
namespace Shop;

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
namespace Shop;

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
namespace Shop;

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
namespace Shop;

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindCollectionParameter.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCollectionParameterQuery
{
    public static List<ShopOrderLine> FindCollectionParameter(IDbConnection connection, List<int> ids)
    {
        const string sql = """
            SELECT [CompanyId], [OrderId], [LineNumber], [ProductId], [Description], [Quantity], [UnitPrice]
            FROM [{{schema}}].[ShopOrderLines]
            WHERE [ProductId] IN @ids
            """;

        return connection.Query<ShopOrderLine>(sql, new { ids }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The HQL query 'from ShopOrderLine ol where ol.ProductId in (:ids)' maps to the table [{{schema}}].[ShopOrderLines] with the columns CompanyId, OrderId, LineNumber, ProductId, Description, Quantity, UnitPrice, as in Shop.hbm.xml; the query selects all seven mapped columns explicitly.",
    "Dapper has no mapping file; the hbm.xml mapping is translated into the SQL column list and into Dapper's case-insensitive name matching between columns and entity properties. No Dapper.Contrib attributes are used, because no package other than Dapper is allowed.",
    "The schema placeholder {{schema}} is written in the SQL text inside square brackets, as the schema of the table.",
    "The IN list is passed as a List<int> parameter named ids and expanded by Dapper into IN @ids; an empty list is handled by Dapper's own expansion (no rows), which is assumed to match the NHibernate result for an empty collection.",
    "Each entity class is written to its own file, named after the class; the NHibernate identifier and composite-key information is not expressed in the entity classes, since Dapper does not use it.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; nullable columns (Notes, ParentDepartmentId) are declared nullable as in the input.",
    "Date, boolean and decimal columns are typed as DateTime, bool and decimal, as in the input classes; the AnsiString type of Sku is mapped to string, since the database driver's conversion is not part of the translated code.",
    "The query class is named FindCollectionParameterQuery, because a member cannot have the same name as its enclosing type; the method keeps the name FindCollectionParameter.",
    "Entity classes use no virtual members, since Dapper does not need lazy-loading proxies."
  ]
}
```