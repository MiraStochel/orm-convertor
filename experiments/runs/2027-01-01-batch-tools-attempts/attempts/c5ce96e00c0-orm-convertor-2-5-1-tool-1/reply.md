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

    public ShopDepartment? Parent { get; set; }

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

FILE: FindDepartmentsNotUnderToolsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnderToolsQuery
{
public static List<dynamic> FindDepartmentsNotUnderTools(IDbConnection connection)
{
    return connection.Query(
        """
        SELECT d.DepartmentId AS DepartmentId
        FROM {{schema}}.ShopDepartments AS d
        INNER JOIN {{schema}}.ShopDepartments d_Parent ON d.ParentDepartmentId = d_Parent.DepartmentId
        WHERE d_Parent.Name <> 'Tools' OR d_Parent.Name IS NULL
        """).ToList();
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT d.DepartmentId AS DepartmentId
FROM {{schema}}.ShopDepartments AS d
INNER JOIN {{schema}}.ShopDepartments d_Parent ON d.ParentDepartmentId = d_Parent.DepartmentId
WHERE d_Parent.Name <> 'Tools' OR d_Parent.Name IS NULL
```

FILE: FindDepartmentsNotUnderQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnderQuery
{
public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string parentName)
{
    return connection.Query(
        """
        SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
        FROM {{schema}}.ShopDepartments AS d
        INNER JOIN {{schema}}.ShopDepartments d_Parent ON d.ParentDepartmentId = d_Parent.DepartmentId
        WHERE d_Parent.Name <> @parentName OR d_Parent.Name IS NULL
        """, new { parentName }).ToList();
}
}
```

FILE: SqlQuery2.sql | SqlQuery
```sql
SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
FROM {{schema}}.ShopDepartments AS d
INNER JOIN {{schema}}.ShopDepartments d_Parent ON d.ParentDepartmentId = d_Parent.DepartmentId
WHERE d_Parent.Name <> @parentName OR d_Parent.Name IS NULL
```

FILE: FindDepartmentsBesideBranchQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsBesideBranchQuery
{
public static List<dynamic> FindDepartmentsBesideBranch(IDbConnection connection, int departmentId)
{
    return connection.Query(
        """
        SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
        FROM {{schema}}.ShopDepartments AS d
        INNER JOIN {{schema}}.ShopDepartments d_Parent ON d.ParentDepartmentId = d_Parent.DepartmentId
        WHERE d_Parent.ParentDepartmentId <> @departmentId OR d_Parent.ParentDepartmentId IS NULL
        """, new { departmentId }).ToList();
}
}
```

FILE: SqlQuery3.sql | SqlQuery
```sql
SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
FROM {{schema}}.ShopDepartments AS d
INNER JOIN {{schema}}.ShopDepartments d_Parent ON d.ParentDepartmentId = d_Parent.DepartmentId
WHERE d_Parent.ParentDepartmentId <> @departmentId OR d_Parent.ParentDepartmentId IS NULL
```

FILE: FindDepartmentsWithOtherGrandparentQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindDepartmentsWithOtherGrandparentQuery
{
public static List<dynamic> FindDepartmentsWithOtherGrandparent(IDbConnection connection)
{
    return connection.Query(
        """
        SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
        FROM {{schema}}.ShopDepartments AS d
        INNER JOIN {{schema}}.ShopDepartments d_Parent ON d.ParentDepartmentId = d_Parent.DepartmentId
        INNER JOIN {{schema}}.ShopDepartments d_Parent_Parent ON d_Parent.ParentDepartmentId = d_Parent_Parent.DepartmentId
        WHERE d_Parent_Parent.Name <> 'Tools' OR d_Parent_Parent.Name IS NULL
        """).ToList();
}
}
```

FILE: SqlQuery4.sql | SqlQuery
```sql
SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
FROM {{schema}}.ShopDepartments AS d
INNER JOIN {{schema}}.ShopDepartments d_Parent ON d.ParentDepartmentId = d_Parent.DepartmentId
INNER JOIN {{schema}}.ShopDepartments d_Parent_Parent ON d_Parent.ParentDepartmentId = d_Parent_Parent.DepartmentId
WHERE d_Parent_Parent.Name <> 'Tools' OR d_Parent_Parent.Name IS NULL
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
    "Loss (ShopOrder, unit Shop.cs, artifact CSharp): The annotation [Serializable] on the class 'ShopOrder' is not read: the source framework carries no mapping in the class, so the reading takes its structure alone and what the annotation states is dropped.",
    "Loss (ShopOrderLine, unit Shop.cs, artifact CSharp): The annotation [Serializable] on the class 'ShopOrderLine' is not read: the source framework carries no mapping in the class, so the reading takes its structure alone and what the annotation states is dropped.",
    "Loss (ShopOrderLineAllocation, unit Shop.cs, artifact CSharp): The annotation [Serializable] on the class 'ShopOrderLineAllocation' is not read: the source framework carries no mapping in the class, so the reading takes its structure alone and what the annotation states is dropped.",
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
    "Loss (ShopOrderLine.UnitPrice): The source states PrecisionAndScale and the target has no way to record it; the fact is dropped from the output.",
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
    "Loss (ShopProduct.UnitPrice): The source states PrecisionAndScale and the target has no way to record it; the fact is dropped from the output.",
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
    "Loss (ShopDepartment.Parent): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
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
    "Loss (ShopProductLink.LinkId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Failure (query FindLineTotals, unit FindLineTotals.hql, artifact HqlQuery): NHibernate 5.7.0 hands the projected value '(ol.Quantity Multiply ol.UnitPrice)' over as a whole number: arithmetic over a decimal whose mapping states a precision or a scale and a whole number is typed as the whole number, and the decimal the database computes is rounded half to even on the client, which no target does; writing cast(… as decimal) in the source keeps the fraction. No artifact was generated.",
    "Failure (query FindOrderTotals, unit FindOrderTotals.hql, artifact HqlQuery): NHibernate 5.7.0 hands the projected value 'SUM((ol.Quantity Multiply ol.UnitPrice))' over as a whole number: arithmetic over a decimal whose mapping states a precision or a scale and a whole number is typed as the whole number, and the decimal the database computes is rounded half to even on the client, which no target does; writing cast(… as decimal) in the source keeps the fraction. No artifact was generated.",
    "Failure (query FindTopLineValues, unit FindTopLineValues.hql, artifact HqlQuery): NHibernate 5.7.0 hands the projected value 'MAX((ol.Quantity Multiply ol.UnitPrice))' over as a whole number: arithmetic over a decimal whose mapping states a precision or a scale and a whole number is typed as the whole number, and the decimal the database computes is rounded half to even on the client, which no target does; writing cast(… as decimal) in the source keeps the fraction. No artifact was generated.",
    "Failure (query FindInstallments, unit FindInstallments.hql, artifact HqlQuery): NHibernate 5.7.0 hands the projected value '(p.UnitPrice Divide 4)' over as a whole number: arithmetic over a decimal whose mapping states a precision or a scale and a whole number is typed as the whole number, and the decimal the database computes is rounded half to even on the client, which no target does; writing cast(… as decimal) in the source keeps the fraction. No artifact was generated."
  ]
}
```
