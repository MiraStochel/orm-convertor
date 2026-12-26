FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }

    public string Name { get; set; }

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

    public string Description { get; set; }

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

    public string ProductName { get; set; }

    public string Sku { get; set; }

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

    public string Name { get; set; }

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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindResultQuery
{
public static List<ShopOrderLine> FindResult(IDbConnection connection)
{
    return connection.Query<ShopOrderLine>(
        """
        SELECT *
        FROM {{schema}}.ShopOrderLines AS ol
        WHERE ol.Quantity > 1 AND ol.ProductId IN (SELECT l2.ToProductId FROM {{schema}}.ShopProductLinks AS l2 WHERE l2.FromProductId = 3 OR l2.FromProductId IN (SELECT l1.ToProductId FROM {{schema}}.ShopProductLinks AS l1 WHERE l1.FromProductId = 3))
        """).ToList();
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT *
FROM {{schema}}.ShopOrderLines AS ol
WHERE ol.Quantity > 1 AND ol.ProductId IN (SELECT l2.ToProductId FROM {{schema}}.ShopProductLinks AS l2 WHERE l2.FromProductId = 3 OR l2.FromProductId IN (SELECT l1.ToProductId FROM {{schema}}.ShopProductLinks AS l1 WHERE l1.FromProductId = 3))
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Unused"
  ],
  "assumptions": [
    "Loss (ShopCustomer): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.CustomerId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.Name): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.Notes): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.CustomerId): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.Name): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.Notes): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopCustomer.CustomerId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.CompanyId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.OrderId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.CustomerId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.PlacedAt): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.IsCancelled): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.CompanyId): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.OrderId): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.CustomerId): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.PlacedAt): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.IsCancelled): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.CustomerId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.PlacedAt): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.IsCancelled): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.CompanyId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrder.OrderId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.CompanyId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.OrderId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.LineNumber): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.ProductId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.Description): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.Quantity): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.UnitPrice): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.CompanyId): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.OrderId): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.LineNumber): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.ProductId): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.Description): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.Quantity): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.UnitPrice): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.ProductId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.Description): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.Quantity): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.UnitPrice): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.CompanyId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.OrderId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLine.LineNumber): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.CompanyId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.OrderId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.LineNumber): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.AllocationId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.AllocatedQuantity): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.Notes): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.CompanyId): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.OrderId): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.LineNumber): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.AllocationId): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.AllocatedQuantity): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.Notes): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.AllocatedQuantity): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.CompanyId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.OrderId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.LineNumber): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopOrderLineAllocation.AllocationId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.ProductId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.ProductName): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.Sku): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.UnitPrice): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.IsDiscontinued): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.ProductId): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.ProductName): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.Sku): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.UnitPrice): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.IsDiscontinued): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.ProductName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.Sku): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.UnitPrice): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.IsDiscontinued): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProduct.ProductId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopDepartment): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopDepartment): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopDepartment.DepartmentId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopDepartment.ParentDepartmentId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopDepartment.Name): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopDepartment.DepartmentId): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopDepartment.ParentDepartmentId): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopDepartment.Name): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopDepartment.Name): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopDepartment): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopDepartment.DepartmentId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProductLink): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProductLink): The source states SchemaName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProductLink.LinkId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProductLink.FromProductId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProductLink.ToProductId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProductLink.LinkId): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProductLink.FromProductId): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProductLink.ToProductId): The source states DatabaseType and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProductLink.FromProductId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProductLink.ToProductId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProductLink): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (ShopProductLink.LinkId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output."
  ]
}
```
