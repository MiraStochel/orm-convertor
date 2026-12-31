FILE: Shop.cs | CSharpEntity

```csharp
using System;

namespace Shop;

// Table: {{schema}}.ShopCustomers
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = null!;
    public string? Notes { get; set; }
}

// Table: {{schema}}.ShopOrders
[Serializable]
public class ShopOrder
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public DateTime PlacedAt { get; set; }
    public bool IsCancelled { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ShopOrder other)
        {
            return false;
        }

        return Equals(CompanyId, other.CompanyId)
            && Equals(OrderId, other.OrderId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId);
    }
}

// Table: {{schema}}.ShopOrderLines
[Serializable]
public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ShopOrderLine other)
        {
            return false;
        }

        return Equals(CompanyId, other.CompanyId)
            && Equals(OrderId, other.OrderId)
            && Equals(LineNumber, other.LineNumber);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId, LineNumber);
    }
}

// Table: {{schema}}.ShopOrderLineAllocations
[Serializable]
public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ShopOrderLineAllocation other)
        {
            return false;
        }

        return Equals(CompanyId, other.CompanyId)
            && Equals(OrderId, other.OrderId)
            && Equals(LineNumber, other.LineNumber)
            && Equals(AllocationId, other.AllocationId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
    }
}

// Table: {{schema}}.ShopProducts
public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public string Sku { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

// Table: {{schema}}.ShopDepartments
public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    // many-to-one navigation on {{schema}}.ShopDepartments.ParentDepartmentId
    public ShopDepartment? Parent { get; set; }
    public string Name { get; set; } = null!;
}

// Table: {{schema}}.ShopProductLinks
public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindDepartmentsNotUnderTools.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnderTools
{
    public static List<dynamic> FindDepartmentsNotUnderTools(IDbConnection connection)
    {
        const string sql = @"SELECT d.DepartmentId AS DepartmentId
FROM {{schema}}.ShopDepartments AS d
INNER JOIN {{schema}}.ShopDepartments AS parent
        ON parent.DepartmentId = d.ParentDepartmentId
WHERE parent.Name <> 'Tools'";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindLineTotals.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindLineTotals
{
    public static List<dynamic> FindLineTotals(IDbConnection connection)
    {
        const string sql = @"SELECT ol.LineNumber AS LineNumber,
       ol.Quantity * ol.UnitPrice AS Total
FROM {{schema}}.ShopOrderLines AS ol";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindDepartmentsNotUnder.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnder
{
    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string parentName)
    {
        const string sql = @"SELECT d.DepartmentId AS DepartmentId,
       d.Name AS Name
FROM {{schema}}.ShopDepartments AS d
INNER JOIN {{schema}}.ShopDepartments AS parent
        ON parent.DepartmentId = d.ParentDepartmentId
WHERE parent.Name <> @parentName";

        return connection.Query<dynamic>(sql, new { parentName }).ToList();
    }
}
```

FILE: FindOrderTotals.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrderTotals
{
    public static List<dynamic> FindOrderTotals(IDbConnection connection)
    {
        const string sql = @"SELECT ol.CompanyId AS CompanyId,
       ol.OrderId AS OrderId,
       SUM(ol.Quantity * ol.UnitPrice) AS Total
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.CompanyId, ol.OrderId";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindDepartmentsBesideBranch.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDepartmentsBesideBranch
{
    public static List<dynamic> FindDepartmentsBesideBranch(IDbConnection connection, int departmentId)
    {
        const string sql = @"SELECT d.DepartmentId AS DepartmentId,
       d.Name AS Name
FROM {{schema}}.ShopDepartments AS d
INNER JOIN {{schema}}.ShopDepartments AS parent
        ON parent.DepartmentId = d.ParentDepartmentId
WHERE parent.ParentDepartmentId <> @departmentId";

        return connection.Query<dynamic>(sql, new { departmentId }).ToList();
    }
}
```

FILE: FindTopLineValues.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindTopLineValues
{
    public static List<dynamic> FindTopLineValues(IDbConnection connection)
    {
        const string sql = @"SELECT ol.ProductId AS ProductId,
       MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.ProductId";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindDepartmentsWithOtherGrandparent.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindDepartmentsWithOtherGrandparent
{
    public static List<dynamic> FindDepartmentsWithOtherGrandparent(IDbConnection connection)
    {
        const string sql = @"SELECT d.DepartmentId AS DepartmentId,
       d.Name AS Name
FROM {{schema}}.ShopDepartments AS d
INNER JOIN {{schema}}.ShopDepartments AS parent
        ON parent.DepartmentId = d.ParentDepartmentId
INNER JOIN {{schema}}.ShopDepartments AS grandparent
        ON grandparent.DepartmentId = parent.ParentDepartmentId
WHERE grandparent.Name <> 'Tools'";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: FindInstallments.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindInstallments
{
    public static List<dynamic> FindInstallments(IDbConnection connection)
    {
        const string sql = @"SELECT p.ProductId AS ProductId,
       p.UnitPrice / 4 AS Installment
FROM {{schema}}.ShopProducts AS p";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Qwen3.7-Max",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every source query is a projection (an anonymous type or an HQL select list), so every translated method returns List<dynamic>; each dynamic row carries the source column names as SQL aliases (DepartmentId, Name, LineNumber, Total, CompanyId, OrderId, ProductId, TopLineValue, Installment).",
    "The method names and the file base names are the source query names (FindDepartmentsNotUnderTools, FindLineTotals, FindDepartmentsNotUnder, FindOrderTotals, FindDepartmentsBesideBranch, FindTopLineValues, FindDepartmentsWithOtherGrandparent, FindInstallments); each query is one public static class of the same name in namespace Shop.",
    "Query parameter names and types are kept as the source gives them: parentName is a string, departmentId is a 32-bit integer. Parameterless queries call connection.Query<dynamic>(sql) with no parameter object.",
    "The LINQ paths d.Parent..., i.e. the many-to-one navigations, are translated as INNER JOINs on {{schema}}.ShopDepartments.DepartmentId = d.ParentDepartmentId, which is what the NHibernate LINQ provider emits. Because every predicate on those paths is an inequality, a LEFT JOIN would exclude the same rows (NULL <> value is UNKNOWN), so the join type cannot change the row set.",
    "Arithmetic and aggregate expressions are copied verbatim into T-SQL (ol.Quantity * ol.UnitPrice, SUM(...), MAX(...), p.UnitPrice / 4) so that the T-SQL typing of the computed columns matches what the HQL produced over the same columns; any decimal scale difference is numerically equal.",
    "The literal comparison values (\"Tools\") and the table/schema names are inlined in the SQL text with {{schema}} as the schema prefix; the query files contain no other object references.",
    "Entity classes are plain public POCOs with getter/setter properties named and typed after the mapped columns; the composite-key Equals/GetHashCode overrides of the input are kept unchanged, the NHibernate 'virtual' modifiers are dropped, and non-nullable string columns are initialised with null! to suit nullable reference types.",
    "The ShopDepartment.Parent navigation is kept as a property (ShopDepartment?) even though it reads no column of its own, because it is part of the input mapping; it is used only to express the joins, never materialised.",
    "No query returns an entity type, so no Dapper type map, table attribute or entity-level SQL is needed; the {{schema}} prefix appears in every SQL text. The entity files carry the mapped table and schema only as comments.",
    "The caller's implicit usings (System, System.Collections.Generic, System.Linq) are available; the query files additionally declare using System.Collections.Generic, using System.Data, using System.Linq and using Dapper, and the entity file declares using System.",
    "Dapper runs with default settings: DECIMAL columns arrive as decimal, BIT as bool, NVARCHAR/VARCHAR as string, all of which is left to the default type map; no type handler, type map or SqlMapper.Settings change is made."
  ]
}
```