FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

// NHibernate class ShopCustomer -> table {{schema}}.ShopCustomers
public class ShopCustomer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? Notes { get; set; }
}

// NHibernate class ShopOrder -> table {{schema}}.ShopOrders (composite id: CompanyId, OrderId)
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

// NHibernate class ShopOrderLine -> table {{schema}}.ShopOrderLines
// (composite id: CompanyId, OrderId, LineNumber)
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

// NHibernate class ShopOrderLineAllocation -> table {{schema}}.ShopOrderLineAllocations
// (composite id: CompanyId, OrderId, LineNumber, AllocationId)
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

// NHibernate class ShopProduct -> table {{schema}}.ShopProducts
public class ShopProduct
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public string Sku { get; set; } = null!;

    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}

// NHibernate class ShopDepartment -> table {{schema}}.ShopDepartments
public class ShopDepartment
{
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    public ShopDepartment? Parent { get; set; }

    public string Name { get; set; } = null!;
}

// NHibernate class ShopProductLink -> table {{schema}}.ShopProductLinks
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

public static class FindDepartmentsNotUnderToolsQuery
{
    private const string Sql = @"
SELECT d.DepartmentId AS DepartmentId
FROM {{schema}}.ShopDepartments AS d
INNER JOIN {{schema}}.ShopDepartments AS parent
        ON parent.DepartmentId = d.ParentDepartmentId
WHERE parent.Name <> 'Tools'";

    public static List<dynamic> FindDepartmentsNotUnderTools(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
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

public static class FindLineTotalsQuery
{
    private const string Sql = @"
SELECT ol.LineNumber AS LineNumber,
       ol.Quantity * ol.UnitPrice AS Total
FROM {{schema}}.ShopOrderLines AS ol";

    public static List<dynamic> FindLineTotals(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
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

public static class FindDepartmentsNotUnderQuery
{
    private const string Sql = @"
SELECT d.DepartmentId AS DepartmentId,
       d.Name AS Name
FROM {{schema}}.ShopDepartments AS d
INNER JOIN {{schema}}.ShopDepartments AS parent
        ON parent.DepartmentId = d.ParentDepartmentId
WHERE parent.Name <> @parentName";

    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string parentName)
    {
        return connection.Query<dynamic>(Sql, new { parentName }).ToList();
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

public static class FindOrderTotalsQuery
{
    private const string Sql = @"
SELECT ol.CompanyId AS CompanyId,
       ol.OrderId AS OrderId,
       SUM(ol.Quantity * ol.UnitPrice) AS Total
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.CompanyId, ol.OrderId";

    public static List<dynamic> FindOrderTotals(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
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

public static class FindDepartmentsBesideBranchQuery
{
    private const string Sql = @"
SELECT d.DepartmentId AS DepartmentId,
       d.Name AS Name
FROM {{schema}}.ShopDepartments AS d
INNER JOIN {{schema}}.ShopDepartments AS parent
        ON parent.DepartmentId = d.ParentDepartmentId
WHERE parent.ParentDepartmentId <> @departmentId";

    public static List<dynamic> FindDepartmentsBesideBranch(IDbConnection connection, int departmentId)
    {
        return connection.Query<dynamic>(Sql, new { departmentId }).ToList();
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

public static class FindTopLineValuesQuery
{
    private const string Sql = @"
SELECT ol.ProductId AS ProductId,
       MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.ProductId";

    public static List<dynamic> FindTopLineValues(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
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

public static class FindDepartmentsWithOtherGrandparentQuery
{
    private const string Sql = @"
SELECT d.DepartmentId AS DepartmentId,
       d.Name AS Name
FROM {{schema}}.ShopDepartments AS d
INNER JOIN {{schema}}.ShopDepartments AS parent
        ON parent.DepartmentId = d.ParentDepartmentId
INNER JOIN {{schema}}.ShopDepartments AS grandparent
        ON grandparent.DepartmentId = parent.ParentDepartmentId
WHERE grandparent.Name <> 'Tools'";

    public static List<dynamic> FindDepartmentsWithOtherGrandparent(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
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

public static class FindInstallmentsQuery
{
    private const string Sql = @"
SELECT p.ProductId AS ProductId,
       p.UnitPrice / 4 AS Installment
FROM {{schema}}.ShopProducts AS p";

    public static List<dynamic> FindInstallments(IDbConnection connection)
    {
        return connection.Query<dynamic>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "I am an AI language model assistant; my runtime did not disclose an exact model name or version to me, so I cannot name it more precisely than that.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "NHibernate translates the many-to-one path expressions (d.Parent..., d.Parent.Parent...) into joins on ShopDepartments.ParentDepartmentId -> ShopDepartments.DepartmentId. I wrote INNER JOIN; the returned row set is the same whether NHibernate emitted an inner or a left outer join, because a NULL parent makes the '<>' comparison unknown and the row is dropped either way.",
    "d.Parent.ParentDepartmentId reads the ParentDepartmentId column of the already-joined parent row, so FindDepartmentsBesideBranch needs only one self-join, while FindDepartmentsWithOtherGrandparent needs two (the grandparent's Name).",
    "The self-joins cannot duplicate rows: DepartmentId is the primary key of {{schema}}.ShopDepartments.",
    "'!=' was written as the T-SQL operator '<>'; the literals 'Tools' are plain string literals, assuming the Name column is a character type comparable with the database collation SQL_Latin1_General_CP1_CI_AS.",
    "No ORDER BY was added, because the source HQL/LINQ queries specify none; row order is whatever SQL Server returns.",
    "The arithmetic expressions were kept byte-for-byte ('ol.Quantity * ol.UnitPrice', 'p.UnitPrice / 4', SUM(...), MAX(...)) so SQL Server computes the same decimal values as for the original queries; the derived columns (Total, TopLineValue, Installment) are materialised as boxed decimals inside the dynamic rows.",
    "Every table reference is prefixed with {{schema}}, both in the entity comments and in every SQL text, as required.",
    "All eight source queries return anonymous-type projections, so every translated method returns List<dynamic> with the source column aliases as row member names (DepartmentId, Name, LineNumber, Total, CompanyId, OrderId, ProductId, TopLineValue, Installment).",
    "Method names are exactly the source query names and parameters keep their source names (parentName: string, departmentId: int), bound by Dapper as @parentName and @departmentId; the connection is the first parameter.",
    "Each query class is named '<QueryName>Query' while its single method is named '<QueryName>': C# forbids a member having the same name as its enclosing type (CS0542), so the class could not carry the query name.",
    "The entity classes are plain public classes with the same names and property names as the input; 'virtual' was dropped (Dapper needs no virtual members), non-nullable string properties are initialised with the null-forgiving operator so the build with nullable reference types enabled stays warning-free, and the [Serializable] attribute plus the composite-key Equals/GetHashCode overrides were kept as they were in the input.",
    "Shop.hbm.xml has no Dapper counterpart construct; its mapping information (class -> table, property -> column, nullability) is carried by the entity properties and by the explicit {{schema}}.table.column references in the SQL texts, so no separate mapping file is emitted.",
    "Dapper is used with its default settings only: no type handlers, no type maps, no SqlMapper.Settings changes, and connection.Query<TRow>(sql, parameters) as required by the shape."
  ]
}
```