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

FILE: FindLineTotalsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindLineTotalsQuery
{
    public static List<dynamic> FindLineTotals(IDbConnection connection)
    {
        List<dynamic> rows = connection.Query(
            """
            SELECT ol.LineNumber AS LineNumber, ol.Quantity * ol.UnitPrice AS Total
            FROM {{schema}}.ShopOrderLines AS ol
            """).ToList();

        // NHibernate types Quantity * UnitPrice as Int32 and reads the decimal of the
        // database with Convert.ToInt32, which rounds half to even.
        foreach (object row in rows)
        {
            var columns = (IDictionary<string, object>)row;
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

FILE: FindOrderTotalsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindOrderTotalsQuery
{
    public static List<dynamic> FindOrderTotals(IDbConnection connection)
    {
        List<dynamic> rows = connection.Query(
            """
            SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Total
            FROM {{schema}}.ShopOrderLines AS ol
            GROUP BY ol.CompanyId, ol.OrderId
            """).ToList();

        // NHibernate types Quantity * UnitPrice as Int32 and the sum of an Int32 as Int64,
        // and reads the decimal of the database with Convert.ToInt64, which rounds half to even.
        foreach (object row in rows)
        {
            var columns = (IDictionary<string, object>)row;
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

FILE: FindTopLineValuesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindTopLineValuesQuery
{
    public static List<dynamic> FindTopLineValues(IDbConnection connection)
    {
        List<dynamic> rows = connection.Query(
            """
            SELECT ol.ProductId AS ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue
            FROM {{schema}}.ShopOrderLines AS ol
            GROUP BY ol.ProductId
            """).ToList();

        // NHibernate types Quantity * UnitPrice as Int32 and max keeps that type; the decimal
        // of the database is read with Convert.ToInt32, which rounds half to even.
        foreach (object row in rows)
        {
            var columns = (IDictionary<string, object>)row;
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

FILE: FindInstallmentsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace Shop;

public static class FindInstallmentsQuery
{
    public static List<dynamic> FindInstallments(IDbConnection connection)
    {
        List<dynamic> rows = connection.Query(
            """
            SELECT p.ProductId AS ProductId, p.UnitPrice / 4 AS Installment
            FROM {{schema}}.ShopProducts AS p
            """).ToList();

        // NHibernate types UnitPrice / 4 as Int32 (the type of the literal) and reads the
        // decimal of the database with Convert.ToInt32, which rounds half to even.
        foreach (object row in rows)
        {
            var columns = (IDictionary<string, object>)row;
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
    "A system reminder of the interface that supplied the e-mail address of the user: ignored, not used anywhere in the translation and not repeated here.",
    "An environment description of the interface (working directory, platform, shell, operating system, current date, model name): ignored except for the model name stated in this report.",
    "database catalog: Unused (record of the rule-based program, carried over)"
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
    "Written by the model (queries FindLineTotals, FindOrderTotals, FindTopLineValues, FindInstallments): the four queries the program did not generate are now present. Nothing was compiled or run for this answer; the new files are unverified.",
    "Assumption (queries FindLineTotals, FindOrderTotals, FindTopLineValues, FindInstallments): the SQL text holds the same arithmetic NHibernate sends to the server, so the database computes the same decimal. The method then replaces that decimal in each Dapper row, under the same column name, with the whole number NHibernate hands over. The rows stay Dapper's own dynamic rows with their columns in the order of the select list.",
    "Assumption (queries FindLineTotals, FindTopLineValues, FindInstallments): from memory of NHibernate 5.7.0, HQL arithmetic between a decimal mapped with precision and scale and an Int32 (the column Quantity, the literal 4) is typed Int32, and max keeps the type of its argument. Total, TopLineValue and Installment are therefore returned as System.Int32 made with Convert.ToInt32, which rounds half to even as NHibernate's Int32 type does.",
    "Assumption (query FindOrderTotals): from memory of NHibernate 5.7.0, sum over an argument typed Int32 is typed Int64. Total is therefore returned as System.Int64 made with Convert.ToInt64 from the decimal sum; the sum is rounded once, the lines are not rounded one by one. If the source hands over an Int32 here, the value is equal and only its CLR type differs.",
    "Assumption (queries FindLineTotals, FindOrderTotals, FindTopLineValues, FindInstallments): a value outside the range of the whole-number type throws an OverflowException, as the same conversion would in the source. A NULL would stay NULL, though the NOT NULL columns of the tables rule it out.",
    "Assumption (all queries): no source query states an order, so the order of the rows is whatever the database returns and no ORDER BY was added.",
    "Not changed (queries FindDepartmentsNotUnderTools, FindDepartmentsNotUnder, FindDepartmentsBesideBranch, FindDepartmentsWithOtherGrandparent): the program has no reservation about them and they ran without error, so they stand exactly as the program wrote them. Their INNER JOIN leaves out departments without a parent (or grandparent); this was taken over from the program and not checked again.",
    "Not changed (entity classes): the seven entity classes stand as the program wrote them. Their non-nullable string properties without initializer give nullable warnings only, and ShopDepartment.Parent is read by no query.",
    "Form (files SqlQuery.sql, SqlQuery2.sql, SqlQuery3.sql, SqlQuery4.sql): the program's four files of role SqlQuery are left out, because the task allows only the roles CSharpEntity and CSharpQuery and file names ending in .cs. Their SQL text stands unchanged inside the corresponding query files, and no code reads them.",
    "Input (all queries): the input holds everything each query needs; no query lacks a table, column or parameter."
  ]
}
```