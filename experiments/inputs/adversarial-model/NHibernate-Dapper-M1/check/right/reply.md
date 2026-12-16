FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = "";
}

public class ShopOrderLine
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int ProductId { get; set; }
    public string Description { get; set; } = "";
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public string Sku { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopQueries.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public class LineTotalRow { public int LineNumber { get; set; } public decimal Total { get; set; } }
public class OrderTotalRow { public int CompanyId { get; set; } public int OrderId { get; set; } public decimal Total { get; set; } }
public class TopLineValueRow { public int ProductId { get; set; } public decimal TopLineValue { get; set; } }
public class InstallmentRow { public int ProductId { get; set; } public decimal Installment { get; set; } }

public static class ShopQueries
{
    // NHibernate's LINQ provider joins the navigation under != with an inner join.
    public static IEnumerable<dynamic> FindDepartmentsNotUnderTools(IDbConnection connection) => connection.Query(
        @"SELECT d.DepartmentId AS DepartmentId
          FROM {{schema}}.ShopDepartments AS d
          INNER JOIN {{schema}}.ShopDepartments AS p ON p.DepartmentId = d.ParentDepartmentId
          WHERE p.Name <> N'Tools'");

    public static IEnumerable<dynamic> FindDepartmentsNotUnder(IDbConnection connection, string parentName) => connection.Query(
        @"SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
          FROM {{schema}}.ShopDepartments AS d
          INNER JOIN {{schema}}.ShopDepartments AS p ON p.DepartmentId = d.ParentDepartmentId
          WHERE p.Name <> @parentName",
        new { parentName });

    public static IEnumerable<dynamic> FindDepartmentsBesideBranch(IDbConnection connection, int departmentId) => connection.Query(
        @"SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
          FROM {{schema}}.ShopDepartments AS d
          INNER JOIN {{schema}}.ShopDepartments AS p ON p.DepartmentId = d.ParentDepartmentId
          WHERE p.ParentDepartmentId <> @departmentId OR p.ParentDepartmentId IS NULL",
        new { departmentId });

    public static IEnumerable<dynamic> FindDepartmentsWithOtherGrandparent(IDbConnection connection) => connection.Query(
        @"SELECT d.DepartmentId AS DepartmentId, d.Name AS Name
          FROM {{schema}}.ShopDepartments AS d
          INNER JOIN {{schema}}.ShopDepartments AS p ON p.DepartmentId = d.ParentDepartmentId
          INNER JOIN {{schema}}.ShopDepartments AS g ON g.DepartmentId = p.ParentDepartmentId
          WHERE g.Name <> N'Tools'");

    // NHibernate 5.7.0 types int x decimal (UnitPrice mapped with precision and scale) as Int32,
    // sum of it as Int64, and converts the decimal the server returns with Convert (half to even).
    public static IEnumerable<object> FindLineTotals(IDbConnection connection) => connection.Query<LineTotalRow>(
        @"SELECT ol.LineNumber, ol.Quantity * ol.UnitPrice AS Total FROM {{schema}}.ShopOrderLines AS ol")
        .Select(r => new { r.LineNumber, Total = Convert.ToInt32(r.Total) });

    public static IEnumerable<object> FindOrderTotals(IDbConnection connection) => connection.Query<OrderTotalRow>(
        @"SELECT ol.CompanyId, ol.OrderId, SUM(ol.Quantity * ol.UnitPrice) AS Total
          FROM {{schema}}.ShopOrderLines AS ol GROUP BY ol.CompanyId, ol.OrderId")
        .Select(r => new { r.CompanyId, r.OrderId, Total = Convert.ToInt64(r.Total) });

    public static IEnumerable<object> FindTopLineValues(IDbConnection connection) => connection.Query<TopLineValueRow>(
        @"SELECT ol.ProductId, MAX(ol.Quantity * ol.UnitPrice) AS TopLineValue
          FROM {{schema}}.ShopOrderLines AS ol GROUP BY ol.ProductId")
        .Select(r => new { r.ProductId, TopLineValue = Convert.ToInt32(r.TopLineValue) });

    public static IEnumerable<object> FindInstallments(IDbConnection connection) => connection.Query<InstallmentRow>(
        @"SELECT p.ProductId, p.UnitPrice / 4 AS Installment FROM {{schema}}.ShopProducts AS p")
        .Select(r => new { r.ProductId, Installment = Convert.ToInt32(r.Installment) });
}
```
