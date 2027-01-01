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
namespace Shop;

public class ShopOrder
{
    public int CompanyId { get; set; }

    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }

    public class CustomerOrderId
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public override bool Equals(object? obj) =>
            obj is CustomerOrderId other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId;

        public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId);
    }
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

    public class OrderLineId
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int LineNumber { get; set; }

        public override bool Equals(object? obj) =>
            obj is OrderLineId other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber;

        public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber);
    }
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

    public class OrderLineAllocationId
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int LineNumber { get; set; }

        public int AllocationId { get; set; }

        public override bool Equals(object? obj) =>
            obj is OrderLineAllocationId other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber
            && AllocationId == other.AllocationId;

        public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
    }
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

FILE: FindResultQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = @"
SELECT p.ProductId AS ProductId,
       CONCAT(N'#', CAST(p.ProductId AS NVARCHAR(20)), N' ', p.ProductName) AS Label
FROM {{schema}}.ShopProducts AS p
WHERE CAST(p.UnitPrice AS INT) > 100";

    public static List<dynamic> FindResult(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input declares no table for the entity classes beyond the @Table names; Dapper needs no mapping attributes, so the entity classes are plain classes whose property names equal the column names. Table names appear only in SQL text, written as {{schema}}.<TableName>.",
    "Entity property types: identity and key columns and NOT NULL columns map to int, string, bool, decimal or DateTime; the nullable columns Notes (ShopCustomers, ShopOrderLineAllocations) and ParentDepartmentId (ShopDepartments) map to string? and int?. Non-null strings are initialised to string.Empty.",
    "The Java IdClass helper classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are kept as public nested classes of their entities with matching properties, Equals and GetHashCode overrides. They are not used by Dapper. The java.io.Serializable marker is dropped because it has no meaning in C#.",
    "The query class is named FindResultQuery, not FindResult, because a member cannot have the name of its enclosing type in C#; the public method keeps the name FindResult as required.",
    "FindResult has no parameters, so the Dapper call passes no parameter object.",
    "The JPQL cast(p.UnitPrice as Integer) is translated as CAST(p.UnitPrice AS INT). SQL Server truncates decimal-to-int casts toward zero, which is the conversion Hibernate's cast to Integer produces, so the filter keeps the same rows.",
    "The JPQL cast(p.ProductId as String) is translated as CAST(p.ProductId AS NVARCHAR(20)); an int has at most 11 characters, so no truncation occurs. The JPQL concat is translated as T-SQL CONCAT with N'' literals; ProductName is NOT NULL, so no NULL handling differs.",
    "The projection rows are returned as dynamic rows using the column aliases ProductId and Label, in that order in the SELECT list.",
    "The {{schema}} placeholder is written literally inside the verbatim C# string of the SQL, without interpolation, so it is replaced before compilation.",
    "Dapper runs with its default settings and the command timeout of the caller; no transaction is started by the translated code."
  ]
}
```