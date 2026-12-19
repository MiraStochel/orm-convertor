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

FILE: FindNestedInUnderADisjunctionAsTheRightSideOfIn.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindNestedInUnderADisjunctionAsTheRightSideOfInQuery
{
    public static List<ShopOrderLine> FindNestedInUnderADisjunctionAsTheRightSideOfIn(IDbConnection connection)
    {
        const string sql = """
            SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice
            FROM {{schema}}.ShopOrderLines AS ol
            WHERE ol.Quantity > 1
              AND ol.ProductId IN (
                SELECT l2.ToProductId
                FROM {{schema}}.ShopProductLinks AS l2
                WHERE l2.FromProductId = 3
                   OR l2.FromProductId IN (
                     SELECT l1.ToProductId
                     FROM {{schema}}.ShopProductLinks AS l1
                     WHERE l1.FromProductId = 3))
            """;

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The {{schema}} placeholder is written as the schema of every table in the SQL text and in the [Table] annotations, as the rules require.",
    "The table mapping of the .hbm.xml file is carried by [Table(name, Schema = \"{{schema}}\")] attributes from System.ComponentModel.DataAnnotations.Schema on each entity class; Dapper itself does not use them, and the SQL text names the tables.",
    "Entity properties are named after the columns, so Dapper's default column-to-property mapping (case-insensitive) is used; no column attributes are needed.",
    "The composite keys and the identity/assigned generators of the mapping are not translated into attributes, because Dapper does not use key metadata and the queries only read rows.",
    "Non-nullable string properties (Name, Description, ProductName, Sku) are initialised to string.Empty to avoid nullable warnings; their columns are NOT NULL in the mapping, so no value is changed. Nullable columns (Notes, ParentDepartmentId) are typed string? and int?.",
    "The AnsiString type of Sku is translated to string; the Decimal, Boolean, DateTime and Int32 types map to decimal, bool, DateTime and int.",
    "The HQL query is translated to T-SQL with the same nesting: Quantity > 1 on ShopOrderLines, and ProductId IN a subquery over ShopProductLinks that uses the literal 3 in the two places where the HQL uses 3, with the inner IN subquery under the OR.",
    "The literal 3 and the threshold 1 are kept as literals in the SQL text, because the query takes no parameter other than the connection.",
    "The query method is named after the source query and returns List<ShopOrderLine>, since the rows are whole entities. Its enclosing static class is named FindNestedInUnderADisjunctionAsTheRightSideOfInQuery, because C# does not allow a member with the same name as its enclosing type.",
    "The query is run with Dapper's buffered Query<T> and converted with ToList(); no transaction or command timeout is set.",
    "The entity classes are all placed in one file, Shop.cs, in the namespace Shop, as the input file has them.",
    "The row order is not guaranteed by the SQL (no ORDER BY), as the input query does not specify one either; the caller does not compare order."
  ]
}
```