FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    public int CustomerId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    [Key]
    [Column(Order = 0)]
    public int CompanyId { get; set; }

    [Key]
    [Column(Order = 1)]
    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public DateTime PlacedAt { get; set; }

    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    [Key]
    [Column(Order = 0)]
    public int CompanyId { get; set; }

    [Key]
    [Column(Order = 1)]
    public int OrderId { get; set; }

    [Key]
    [Column(Order = 2)]
    public int LineNumber { get; set; }

    public int ProductId { get; set; }

    public string Description { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    [Key]
    [Column(Order = 0)]
    public int CompanyId { get; set; }

    [Key]
    [Column(Order = 1)]
    public int OrderId { get; set; }

    [Key]
    [Column(Order = 2)]
    public int LineNumber { get; set; }

    [Key]
    [Column(Order = 3)]
    public int AllocationId { get; set; }

    public int AllocatedQuantity { get; set; }

    public string? Notes { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string Sku { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }

    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    public int DepartmentId { get; set; }

    public int? ParentDepartmentId { get; set; }

    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    public int LinkId { get; set; }

    public int FromProductId { get; set; }

    public int ToProductId { get; set; }
}
```

FILE: FindCorrelatedExistsOverThreeColumnsQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class FindCorrelatedExistsOverThreeColumnsQuery
{
    public static List<ShopOrderLine> FindCorrelatedExistsOverThreeColumns(IDbConnection connection)
    {
        const string sql = @"
SELECT ol.CompanyId, ol.OrderId, ol.LineNumber, ol.ProductId, ol.Description, ol.Quantity, ol.UnitPrice
FROM {{schema}}.ShopOrderLines AS ol
WHERE EXISTS (
    SELECT a.AllocationId
    FROM {{schema}}.ShopOrderLineAllocations AS a
    WHERE a.CompanyId = ol.CompanyId
      AND a.OrderId = ol.OrderId
      AND a.LineNumber = ol.LineNumber)";

        return connection.Query<ShopOrderLine>(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, Anthropic model (exact version not stated by the model)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes keep the input's names and property types; 'virtual' is dropped because the classes are plain, and the non-nullable string properties are initialised to string.Empty so that nullable reference types produce no warnings.",
    "The mapping in Shop.hbm.xml has no direct Dapper equivalent. Table names and schema are expressed with TableAttribute (System.ComponentModel.DataAnnotations.Schema, part of the .NET 10 shared framework) and key columns with KeyAttribute and ColumnAttribute(Order), so the mapping is documented in the entities. Dapper itself maps columns to properties by name and does not read these attributes.",
    "The {{schema}} placeholder is written literally in the attributes and in the SQL text, as the rules require; it is replaced before compilation.",
    "Only the entity classes and the one query of the input are translated into files. The hbm.xml file is represented by the attributes on the entities, and the .hql file is represented by the SQL of FindCorrelatedExistsOverThreeColumnsQuery.",
    "The HQL query 'from ShopOrderLine ol where exists (...)' is translated to a T-SQL SELECT over {{schema}}.ShopOrderLines with a correlated EXISTS subquery on {{schema}}.ShopOrderLineAllocations, matching on CompanyId, OrderId and LineNumber. The select list is the seven columns in the order the caller requires; the query returns whole ShopOrderLine rows.",
    "The query takes no parameters, so the method has only the IDbConnection argument and Dapper is called without a parameter object.",
    "Query<T> returns a buffered list, and .ToList() from the implicit System.Linq usings returns it as List<ShopOrderLine>.",
    "The input type AnsiString for Sku is translated as string, since Dapper maps the column to a string property either way.",
    "The mapping's 'identity' and 'assigned' generators have no counterpart in Dapper, since the translation does no inserts or updates; the primary keys are only marked with KeyAttribute.",
    "The query class is named FindCorrelatedExistsOverThreeColumnsQuery because a member may not share the name of its enclosing class, and the method keeps the query's name FindCorrelatedExistsOverThreeColumns."
  ]
}
```