FILE: Shop.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; }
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
}

[Table("ShopOrderLines", Schema = "{{schema}}")]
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

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    public int CompanyId { get; set; }
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int AllocationId { get; set; }
    public int AllocatedQuantity { get; set; }
    public string? Notes { get; set; }
}

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public string Sku { get; set; }
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; }
}

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    public int LinkId { get; set; }
    public int FromProductId { get; set; }
    public int ToProductId { get; set; }
}
```

FILE: FindCorrelatedExistsOverThreeColumns.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class FindCorrelatedExistsOverThreeColumnsQueries
{
    public static List<ShopOrderLine> FindCorrelatedExistsOverThreeColumns(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId,
                   ol.Description, ol.Quantity, ol.UnitPrice
            FROM [{{schema}}].[ShopOrderLines] AS ol
            WHERE EXISTS (
                SELECT 1
                FROM [{{schema}}].[ShopOrderLineAllocations] AS a
                WHERE a.CompanyId = ol.CompanyId
                  AND a.OrderId = ol.OrderId
                  AND a.LineNumber = ol.LineNumber)
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.cs is translated to one entity file holding all seven entity classes in namespace Shop; the NHibernate 'virtual' modifiers are dropped because Dapper needs no proxies.",
    "Shop.hbm.xml has no Dapper equivalent and is not translated into a file; its table names and schema are carried into [Table(name, Schema = \"{{schema}}\")] attributes on the entity classes instead, and column names match property names so Dapper maps them directly.",
    "The [Table] attribute comes from System.ComponentModel.DataAnnotations.Schema, which is part of the .NET 10 shared framework, so no extra package is needed; Dapper does not read it, it only documents the mapping.",
    "The mapped type 'AnsiString' of ShopProduct.Sku is translated to string; Dapper reads it as a string from the varchar column.",
    "Non-nullable reference properties are left without initializers as in the input; with nullable reference types enabled this yields compiler warnings, not errors.",
    "The HQL query is translated to one T-SQL statement: the outer ShopOrderLines rows are returned where an allocation exists with matching CompanyId, OrderId and LineNumber; EXISTS semantics match the HQL exists subquery, so the select of AllocationId is dropped.",
    "The schema placeholder is written inside square brackets, [{{schema}}], in the SQL text and in the Table attributes, so the replacement yields a bracketed identifier.",
    "The query takes no parameters, so the method is called with the connection only and no anonymous parameter object is passed to Dapper.",
    "The result rows are returned in an unspecified order, as the caller does not compare order.",
    "The query method is placed in the static class FindCorrelatedExistsOverThreeColumnsQueries, because a class cannot share its name with a method it declares.",
    "The translation assumes the database connection is already open and that the caller manages the transaction."
  ]
}
```