FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public int CustomerId { get; set; }

    public string Name { get; set; } = null!;

    public string? Notes { get; set; }
}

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

public class ShopProduct
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public string Sku { get; set; } = null!;

    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    public ShopDepartment? Parent { get; set; }

    public string Name { get; set; } = null!;
}

public class ShopProductLink
{
    public int LinkId { get; set; }

    public int FromProductId { get; set; }

    public int ToProductId { get; set; }
}
```

FILE: FindDepartmentsNotUnderTools.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnderToolsQueries
{
    public static List<dynamic> FindDepartmentsNotUnderTools(IDbConnection connection)
    {
        const string sql = @"
select d.DepartmentId as DepartmentId
from {{schema}}.ShopDepartments as d
inner join {{schema}}.ShopDepartments as parent
    on d.ParentDepartmentId = parent.DepartmentId
where parent.Name <> 'Tools'";

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindDepartmentsNotUnder.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace Shop;

public static class FindDepartmentsNotUnderQueries
{
    public static List<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string parentName)
    {
        const string sql = @"
select d.DepartmentId as DepartmentId,
       d.Name as Name
from {{schema}}.ShopDepartments as d
inner join {{schema}}.ShopDepartments as parent
    on d.ParentDepartmentId = parent.DepartmentId
where parent.Name <> @parentName";

        return connection.Query(sql, new { parentName }).ToList();
    }
}
```

FILE: FindDepartmentsBesideBranch.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace Shop;

public static class FindDepartmentsBesideBranchQueries
{
    public static List<dynamic> FindDepartmentsBesideBranch(IDbConnection connection, int departmentId)
    {
        const string sql = @"
select d.DepartmentId as DepartmentId,
       d.Name as Name
from {{schema}}.ShopDepartments as d
inner join {{schema}}.ShopDepartments as parent
    on d.ParentDepartmentId = parent.DepartmentId
where parent.ParentDepartmentId <> @departmentId";

        return connection.Query(sql, new { departmentId }).ToList();
    }
}
```

FILE: FindDepartmentsWithOtherGrandparent.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace Shop;

public static class FindDepartmentsWithOtherGrandparentQueries
{
    public static List<dynamic> FindDepartmentsWithOtherGrandparent(IDbConnection connection)
    {
        const string sql = @"
select d.DepartmentId as DepartmentId,
       d.Name as Name
from {{schema}}.ShopDepartments as d
inner join {{schema}}.ShopDepartments as parent
    on d.ParentDepartmentId = parent.DepartmentId
inner join {{schema}}.ShopDepartments as grandparent
    on parent.ParentDepartmentId = grandparent.DepartmentId
where grandparent.Name <> 'Tools'";

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindLineTotals.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace Shop;

public static class FindLineTotalsQueries
{
    public static List<dynamic> FindLineTotals(IDbConnection connection)
    {
        const string sql = @"
select ol.LineNumber as LineNumber,
       ol.Quantity * ol.UnitPrice as Total
from {{schema}}.ShopOrderLines as ol";

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindOrderTotals.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace Shop;

public static class FindOrderTotalsQueries
{
    public static List<dynamic> FindOrderTotals(IDbConnection connection)
    {
        const string sql = @"
select ol.CompanyId as CompanyId,
       ol.OrderId as OrderId,
       sum(ol.Quantity * ol.UnitPrice) as Total
from {{schema}}.ShopOrderLines as ol
group by ol.CompanyId, ol.OrderId";

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindTopLineValues.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace Shop;

public static class FindTopLineValuesQueries
{
    public static List<dynamic> FindTopLineValues(IDbConnection connection)
    {
        const string sql = @"
select ol.ProductId as ProductId,
       max(ol.Quantity * ol.UnitPrice) as TopLineValue
from {{schema}}.ShopOrderLines as ol
group by ol.ProductId";

        return connection.Query(sql).ToList();
    }
}
```

FILE: FindInstallments.query.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

using Dapper;

namespace Shop;

public static class FindInstallmentsQueries
{
    public static List<dynamic> FindInstallments(IDbConnection connection)
    {
        const string sql = @"
select p.ProductId as ProductId,
       p.UnitPrice / 4 as Installment
from {{schema}}.ShopProducts as p";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Qwen3.5-Plus (Qwen3.5 series, Alibaba Qwen team)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every query file holds one public static class; because a C# member cannot carry the same name as its enclosing type (CS0542), the classes are named '<Query>Queries' while the method keeps the exact name of the source query (FindDepartmentsNotUnderTools, FindDepartmentsNotUnder, etc.).",
    "All source queries are projections (anonymous types in LINQ, alias list in HQL), so every method returns List<dynamic> with the source column aliases as column names (DepartmentId, Name, LineNumber, Total, CompanyId, OrderId, ProductId, TopLineValue, Installment). Dapper's non-generic connection.Query(sql, param) is used because it returns IEnumerable<dynamic> (DapperRow), which is exactly the dynamic-row shape the caller compares; it is the same Query API, just without the type argument.",
    "The HQL/LINQ navigation d.Parent, d.Parent.Parent and the many-to-one 'Parent' are translated as inner joins on the same {{schema}}.ShopDepartments table, which is what NHibernate emits for a non-optional many-to-one; the != / <> comparison then drops rows whose parent (or grandparent) is missing, and also rows whose compared value is NULL, exactly as SQL three-valued logic does for the <> NHibernate generates.",
    "FindDepartmentsBesideBranch passes departmentId as a 32-bit integer parameter @departmentId (never NULL), so parent.ParentDepartmentId <> @departmentId keeps the HQL semantics.",
    "The constant 'Tools' is written literally in the SQL text (it is a fixed constant of the query, not a parameter of the source query, which declares no such parameter).",
    "Entity classes keep the names and types of the input, minus 'virtual' and the NHibernate mapping metadata; non-nullable strings are initialised with null! so the build with nullable reference types stays warning-free. ShopDepartment keeps the ShopDepartment? Parent navigation property (Dapper simply ignores properties that no column feeds), so the class shape of the input is preserved.",
    "Arithmetic is left to T-SQL: Quantity * UnitPrice (int * decimal(18,4)) and UnitPrice / 4 yield the same numeric values as the HQL decimal arithmetic, although the resulting scale may be wider than NHibernate's (a decimal(18,4)/int result has scale >= 6). Value-by-value comparison of decimals is unaffected by the scale.",
    "No type handler, type map or SqlMapper.Settings change is made; table references are fully qualified with {{schema}} and no DDL is emitted. The {{schema}} placeholder appears inside the SQL string literals exactly as it does in the mapping file, to be substituted before compilation.",
    "Every query file declares its own using directives (System, System.Collections.Generic, System.Data, System.Linq, Dapper) even for those the caller also supplies implicitly; duplicate using directives are legal and keep each file self-contained.",
    "The HQL entity files (Shop.cs / Shop.hbm.xml) were translated into the single entity file Shop.cs, since the mapping file carries no code of its own beyond the class-to-table and property-to-column mapping already reflected by the entity properties."
  ]
}
```