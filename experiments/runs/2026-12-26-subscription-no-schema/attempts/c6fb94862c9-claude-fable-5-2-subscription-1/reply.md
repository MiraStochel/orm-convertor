FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

[Table("ShopOrders", Schema = "{{schema}}")]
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

        return CompanyId == other.CompanyId
            && OrderId == other.OrderId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId);
    }
}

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

        return CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId, LineNumber);
    }
}

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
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

        return CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber
            && AllocationId == other.AllocationId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
    }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }

    [NotMapped]
    public ShopDepartment? Parent { get; set; }

    public string Name { get; set; } = string.Empty;
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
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
    public static List<dynamic> FindDepartmentsNotUnderTools(IDbConnection connection)
    {
        const string sql = @"
SELECT d.DepartmentId AS DepartmentId
FROM {{schema}}.ShopDepartments d
INNER JOIN {{schema}}.ShopDepartments p ON d.ParentDepartmentId = p.DepartmentId
WHERE p.Name <> @p0 OR p.Name IS NULL";

        return connection.Query(sql, new { p0 = "Tools" }).ToList();
    }
}
```

FILE: FindLineTotals.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindLineTotalsQuery
{
    public static List<dynamic> FindLineTotals(IDbConnection connection)
    {
        const string sql = @"
SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total
FROM {{schema}}.ShopOrderLines ol";

        List<dynamic> rows = connection.Query(sql).ToList();

        // NHibernate types "Int32 * Decimal(18,4)" as Int32 and reads the column with Convert.ToInt32.
        foreach (object row in rows)
        {
            var columns = (IDictionary<string, object?>)row;
            object? value = columns["Total"];
            if (value is not null)
            {
                columns["Total"] = Convert.ToInt32(value);
            }
        }

        return rows;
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
    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string parentName)
    {
        const string select = @"
SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
FROM {{schema}}.ShopDepartments d
INNER JOIN {{schema}}.ShopDepartments p ON d.ParentDepartmentId = p.DepartmentId
";

        if (parentName is null)
        {
            // NHibernate renders "!= null" as "is not null".
            return connection.Query(select + "WHERE p.Name IS NOT NULL").ToList();
        }

        return connection.Query(
            select + "WHERE p.Name <> @parentName OR p.Name IS NULL",
            new { parentName }).ToList();
    }
}
```

FILE: FindOrderTotals.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindOrderTotalsQuery
{
    public static List<dynamic> FindOrderTotals(IDbConnection connection)
    {
        const string sql = @"
SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Total
FROM {{schema}}.ShopOrderLines ol
GROUP BY ol.CompanyId, ol.OrderId";

        List<dynamic> rows = connection.Query(sql).ToList();

        // NHibernate types sum() over an Int32-typed expression as Int64 and reads the column with Convert.ToInt64.
        foreach (object row in rows)
        {
            var columns = (IDictionary<string, object?>)row;
            object? value = columns["Total"];
            if (value is not null)
            {
                columns["Total"] = Convert.ToInt64(value);
            }
        }

        return rows;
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
    public static List<dynamic> FindDepartmentsBesideBranch(IDbConnection connection, int departmentId)
    {
        const string sql = @"
SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
FROM {{schema}}.ShopDepartments d
INNER JOIN {{schema}}.ShopDepartments p ON d.ParentDepartmentId = p.DepartmentId
WHERE p.ParentDepartmentId <> @departmentId OR p.ParentDepartmentId IS NULL";

        return connection.Query(sql, new { departmentId }).ToList();
    }
}
```

FILE: FindTopLineValues.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindTopLineValuesQuery
{
    public static List<dynamic> FindTopLineValues(IDbConnection connection)
    {
        const string sql = @"
SELECT ol.ProductId AS ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue
FROM {{schema}}.ShopOrderLines ol
GROUP BY ol.ProductId";

        List<dynamic> rows = connection.Query(sql).ToList();

        // NHibernate types max() over an Int32-typed expression as Int32 and reads the column with Convert.ToInt32.
        foreach (object row in rows)
        {
            var columns = (IDictionary<string, object?>)row;
            object? value = columns["TopLineValue"];
            if (value is not null)
            {
                columns["TopLineValue"] = Convert.ToInt32(value);
            }
        }

        return rows;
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
    public static List<dynamic> FindDepartmentsWithOtherGrandparent(IDbConnection connection)
    {
        const string sql = @"
SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
FROM {{schema}}.ShopDepartments d
INNER JOIN {{schema}}.ShopDepartments p ON d.ParentDepartmentId = p.DepartmentId
INNER JOIN {{schema}}.ShopDepartments g ON p.ParentDepartmentId = g.DepartmentId
WHERE g.Name <> @p0 OR g.Name IS NULL";

        return connection.Query(sql, new { p0 = "Tools" }).ToList();
    }
}
```

FILE: FindInstallments.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Shop;

public static class FindInstallmentsQuery
{
    public static List<dynamic> FindInstallments(IDbConnection connection)
    {
        const string sql = @"
SELECT p.ProductId AS ProductId, p.UnitPrice / 4 AS Installment
FROM {{schema}}.ShopProducts p";

        List<dynamic> rows = connection.Query(sql).ToList();

        // NHibernate types "Decimal(18,4) / integer literal" as Int32 and reads the column with Convert.ToInt32.
        foreach (object row in rows)
        {
            var columns = (IDictionary<string, object?>)row;
            object? value = columns["Installment"];
            if (value is not null)
            {
                columns["Installment"] = Convert.ToInt32(value);
            }
        }

        return rows;
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder carrying the user's email address; it was ignored and is not used anywhere in the translation.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on recalled behaviour of NHibernate 5.x and Dapper 2.1.",
    "LINQ '!=' through a many-to-one path (d.Parent.Name, d.Parent.ParentDepartmentId, d.Parent.Parent.Name): I assume NHibernate's where-join detection makes every such join an INNER JOIN and renders the comparison as 'x <> @p or x is null'. So departments without a parent (or without a grandparent in FindDepartmentsWithOtherGrandparent) are not returned, while in FindDepartmentsBesideBranch a department whose parent has a NULL ParentDepartmentId is returned. If NHibernate used a LEFT JOIN instead, these four queries would also have to return the parentless rows.",
    "FindDepartmentsNotUnder: a null parentName is translated the way NHibernate renders '!= null' (p.Name IS NOT NULL, still with the inner join).",
    "HQL arithmetic: UnitPrice is mapped as Decimal with precision 18 and scale 4, which I assume is a type instance different from NHibernate's default Decimal type, so the HQL type inference falls through to Int32 for 'Quantity * UnitPrice' and for 'UnitPrice / 4'. On that assumption NHibernate reads Total (FindLineTotals), TopLineValue and Installment with Convert.ToInt32 and the sum in FindOrderTotals with Convert.ToInt64 (sum over an Int32-typed expression is Int64). The translation runs the same SQL arithmetic and then applies the same Convert call (round half to even) to that column of each Dapper row, in place. If NHibernate 5.7.0 instead returns these columns as decimals, the conversion loops must be removed.",
    "The in-place conversion relies on Dapper's dynamic row implementing a writable IDictionary<string, object>.",
    "The constant \"Tools\" is sent as an nvarchar parameter (@p0), as NHibernate parameterizes LINQ constants.",
    "No ORDER BY is added because the source queries have none; row order is whatever SQL Server returns.",
    "Shop.hbm.xml has no Dapper counterpart file: its table and schema mapping is carried by the [Table(..., Schema = \"{{schema}}\")] attributes (System.ComponentModel.DataAnnotations.Schema, part of the .NET 10 framework, ignored by Dapper) and by the SQL texts.",
    "Entity classes: 'virtual' and [Serializable] were dropped, Equals/GetHashCode were kept, non-nullable string properties are initialized to string.Empty to avoid nullable warnings, and ShopDepartment.Parent is kept as an unpopulated [NotMapped] property.",
    "Each query class is named <MethodName>Query because a C# method cannot have the name of its enclosing class; the method names and parameter names are those of the source.",
    "The schema placeholder is written unbracketed ({{schema}}.Table), as the NHibernate mapping emits it.",
    "No command timeout, transaction or connection setting is set by the translation."
  ]
}
```