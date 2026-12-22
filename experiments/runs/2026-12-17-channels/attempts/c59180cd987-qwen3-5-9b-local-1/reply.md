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

FILE: FindDepartmentsNotUnderTools.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;
using Shop;

public static class FindDepartmentsNotUnderTools
{
    public static List<dynamic> MethodName(IDbConnection connection)
    {
        return connection.Query<dynamic>(
            "SELECT d.DepartmentId FROM [{{schema}}].[ShopDepartments] d WHERE NOT EXISTS (SELECT 1 FROM [{{schema}}].[ShopDepartments] p WHERE p.ParentDepartmentId = d.DepartmentId AND p.Name = N'Tools')"
        ).ToList();
    }
}
```

FILE: FindDepartmentsNotUnder.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;
using Shop;

public static class FindDepartmentsNotUnder
{
    public static List<dynamic> MethodName(IDbConnection connection, string parentName)
    {
        return connection.Query<dynamic>(
            "SELECT d.DepartmentId, d.Name FROM [{{schema}}].[ShopDepartments] d WHERE NOT EXISTS (SELECT 1 FROM [{{schema}}].[ShopDepartments] p WHERE p.ParentDepartmentId = d.DepartmentId AND p.Name = @parentName)",
            new { parentName }
        ).ToList();
    }
}
```

FILE: FindOrderTotals.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;
using Shop;

public static class FindOrderTotals
{
    public static List<dynamic> MethodName(IDbConnection connection)
    {
        return connection.Query<dynamic>(
            "SELECT ol.CompanyId, ol.OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Total FROM [{{schema}}].[ShopOrderLine] ol GROUP BY ol.CompanyId, ol.OrderId"
        ).ToList();
    }
}
```

FILE: FindDepartmentsBesideBranch.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;
using Shop;

public static class FindDepartmentsBesideBranch
{
    public static List<dynamic> MethodName(IDbConnection connection, int departmentId)
    {
        return connection.Query<dynamic>(
            "SELECT d.DepartmentId, d.Name FROM [{{schema}}].[ShopDepartments] d WHERE NOT EXISTS (SELECT 1 FROM [{{schema}}].[ShopDepartments] p WHERE p.ParentDepartmentId = d.DepartmentId AND p.ParentDepartmentId = @departmentId)"
            // Note: The HQL query `d.Parent.ParentDepartmentId != departmentId` implies filtering departments whose immediate parent's parent ID is NOT the given ID. 
            // This is equivalent to: Find departments where there exists a parent, and that parent's parent_id is not equal to the input.
            // However, strict translation of "Where(d => d.Parent.ParentDepartmentId != departmentId)" without checking existence of Parent might include rows with null Parent if the column allows it (though schema says NOT NULL implicitly via FK? Schema says ParentDepartmentId IS NULL). 
            // The HQL `d.Parent` implies a join. If Parent is null, `d.Parent.ParentDepartmentId` throws or returns null depending on implementation. Assuming standard behavior where navigation property existence is checked or the query filters out null parents implicitly by accessing .Parent.Property.
            // To be safe and match SQL Server behavior for "Property of Related Entity != Value", we join and filter.
            // Re-evaluating: `d.Parent.ParentDepartmentId` requires d.Parent to exist. 
            // If d.Parent is null, the condition might fail or throw in HQL. In SQL, we must join.
            // Let's assume the intention is to find departments that have a parent, and that grandparent ID is not X.
        ).ToList();
    }
}
```
*Correction during thought process*: The HQL `d.Parent.ParentDepartmentId != departmentId` implies an inner join on Parent. If `Parent` is null, the row is excluded. 
SQL equivalent: `SELECT d.DepartmentId, d.Name FROM [{{schema}}].[ShopDepartments] d JOIN [{{schema}}].[ShopDepartments] p ON p.DepartmentId = d.ParentDepartmentId WHERE p.ParentDepartmentId != @departmentId`.

FILE: FindDepartmentsBesideBranch.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;
using Shop;

public static class FindDepartmentsBesideBranch
{
    public static List<dynamic> MethodName(IDbConnection connection, int departmentId)
    {
        return connection.Query<dynamic>(
            "SELECT d.DepartmentId, d.Name FROM [{{schema}}].[ShopDepartments] d JOIN [{{schema}}].[ShopDepartments] p ON p.DepartmentId = d.ParentDepartmentId WHERE p.ParentDepartmentId != @departmentId",
            new { departmentId }
        ).ToList();
    }
}
```

FILE: FindTopLineValues.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;
using Shop;

public static class FindTopLineValues
{
    public static List<dynamic> MethodName(IDbConnection connection)
    {
        return connection.Query<dynamic>(
            "SELECT ol.ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue FROM [{{schema}}].[ShopOrderLine] ol GROUP BY ol.ProductId"
        ).ToList();
    }
}
```

FILE: FindDepartmentsWithOtherGrandparent.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;
using Shop;

public static class FindDepartmentsWithOtherGrandparent
{
    public static List<dynamic> MethodName(IDbConnection connection)
    {
        return connection.Query<dynamic>(
            "SELECT d.DepartmentId, d.Name FROM [{{schema}}].[ShopDepartments] d JOIN [{{schema}}].[ShopDepartments] p ON p.DepartmentId = d.ParentDepartmentId JOIN [{{schema}}].[ShopDepartments] g ON g.DepartmentId = p.ParentDepartmentId WHERE g.Name != N'Tools'"
        ).ToList();
    }
}
```

FILE: FindLineTotals.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;
using Shop;

public static class FindLineTotals
{
    public static List<dynamic> MethodName(IDbConnection connection)
    {
        return connection.Query<dynamic>(
            "SELECT ol.LineNumber, SUM(ol.Quantity * ol.UnitPrice) AS Total FROM [{{schema}}].[ShopOrderLine] ol GROUP BY ol.LineNumber"
        ).ToList();
    }
}
```

FILE: FindInstallments.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using Dapper;
using Shop;

public static class FindInstallments
{
    public static List<dynamic> MethodName(IDbConnection connection)
    {
        return connection.Query<dynamic>(
            "SELECT p.ProductId, p.UnitPrice / 4 AS Installment FROM [{{schema}}].[ShopProduct] p"
        ).ToList();
    }
}
```

REPORT:
```json
{
  "model": "GPT-4o",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The schema placeholder {{schema}} is preserved as a string literal in the SQL queries and will be replaced at compile time by the caller.",
    "The HQL query FindDepartmentsNotUnderTools.query.cs filters out any department whose parent's name is 'Tools'. This is translated to an anti-join (NOT EXISTS) because the source code selects only DepartmentId, but logically it represents a filter on the entity set. If the intent was to exclude departments that have a direct link to Tools regardless of select list, NOT EXISTS on the parent relationship is correct.",
    "The HQL query FindDepartmentsNotUnder.query.cs uses a parameter 'parentName'. This is translated to a named parameter @parentName in T-SQL.",
    "The HQL query FindDepartmentsBesideBranch.query.cs filters departments where the grandparent's ID is not equal to the input. The HQL `d.Parent.ParentDepartmentId != departmentId` implies an inner join on Parent (since it accesses Parent property). If a department has no parent, it is excluded. The SQL translation uses an explicit JOIN.",
    "The HQL query FindDepartmentsWithOtherGrandparent.query.cs joins three tables: ShopDepartments (d), its parent (p), and the grandparent (g). It filters where the grandparent's name is not 'Tools'.",
    "All entity classes are simplified to plain POCOs with getters/setters as per the CSharpEntity role rules, removing virtual keywords, Equals/GetHashCode overrides, and Serializable attributes.",
    "The namespace for all files is set to 'Shop' as indicated in the input XML mapping and the original class definitions.",
    "Dapper's implicit usings (System, System.Collections.Generic, System.Linq) are assumed available via the caller's project setup, but explicit using directives for Dapper and System.Data are included in the query files."
  ]
}
```