FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int? CustomerId { get; set; }
    public string? Name { get; set; }
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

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
namespace Shop;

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
namespace Shop;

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
namespace Shop;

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
namespace Shop;

public class ShopDepartment
{
    public int? DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string? Name { get; set; }
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProductLink
{
    public int? LinkId { get; set; }
    public int? FromProductId { get; set; }
    public int? ToProductId { get; set; }
}
```

FILE: FindArithmeticInAProjectionQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindArithmeticInAProjectionQuery
{
    public static List<dynamic> FindArithmeticInAProjection(IDbConnection connection)
    {
        const string sql = "SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total FROM {{schema}}.ShopOrderLines AS ol";
        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java Integer maps to int?, String to string?, LocalDateTime to DateTime?, BigDecimal to decimal?; Java primitives int and boolean map to int and bool, non-nullable, since they cannot hold null in the source.",
    "The source's nullability of columns is unknown; a NULL in a non-nullable C# property (Quantity, AllocatedQuantity, IsCancelled, IsDiscontinued) would fail in Dapper just as it fails with a Java primitive in MyBatis, so the columns are assumed NOT NULL.",
    "Entity properties carry no attributes: column names equal property names, and Dapper matches column names to properties case-insensitively.",
    "MyBatis id/result distinctions in ShopMapper.xml have no Dapper equivalent (Dapper has no key mapping), so they are dropped; the resultMaps only define the entity classes, which are translated.",
    "ShopMapper.xml contains no query, so it produces no query file; only the seven entity classes derive from it.",
    "The only query, findArithmeticInAProjection, has no parameters, so its method takes only the connection and passes no anonymous parameter object.",
    "The query class is named FindArithmeticInAProjectionQuery because a member cannot share the name of its enclosing class; the method keeps the name FindArithmeticInAProjection.",
    "The projection is read as dynamic (List<dynamic>) with the columns LineNumber and Total, as the caller specifies; the result is buffered with ToList().",
    "The SQL text is kept as in the source, including the ShopOrderLines table, with {{schema}} written as the schema prefix of that table.",
    "The MyBatis resultType of ShopOrderLine on the projection query is not applied in Dapper; the query returns dynamic rows, and the Total column is decimal as SQL Server computes it.",
    "Row order is not guaranteed by the source query (no ORDER BY) and is not compared by the caller, so none is added.",
    "No interface tool, web search, memory, custom instruction or project context was used; none is listed as used."
  ]
}
```