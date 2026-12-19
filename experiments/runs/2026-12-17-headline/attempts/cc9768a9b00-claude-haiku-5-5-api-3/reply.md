FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    public int CustomerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopOrders", Schema = "{{schema}}")]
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
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    public int DepartmentId { get; set; }
    public int? ParentDepartmentId { get; set; }
    public string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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

public static class FindCorrelatedExistsOverThreeColumnsQuery
{
    private const string Sql = """
        SELECT ol.[CompanyId], ol.[OrderId], ol.[LineNumber], ol.[ProductId],
               ol.[Description], ol.[Quantity], ol.[UnitPrice]
        FROM [{{schema}}].[ShopOrderLines] AS ol
        WHERE EXISTS (
            SELECT 1
            FROM [{{schema}}].[ShopOrderLineAllocations] AS a
            WHERE a.[CompanyId] = ol.[CompanyId]
              AND a.[OrderId] = ol.[OrderId]
              AND a.[LineNumber] = ol.[LineNumber]
        )
        """;

    public static List<ShopOrderLine> FindCorrelatedExistsOverThreeColumns(IDbConnection connection)
    {
        return connection.Query<ShopOrderLine>(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.cs is split into one entity file per class (ShopCustomer.cs, ShopOrder.cs, ShopOrderLine.cs, ShopOrderLineAllocation.cs, ShopProduct.cs, ShopDepartment.cs, ShopProductLink.cs), each in namespace Shop with file-scoped syntax.",
    "Shop.hbm.xml has no Dapper counterpart and produces no file. Its table, schema and column mappings are carried over by the [Table(..., Schema = \"{{schema}}\")] attributes on the entities and by the SQL text; Dapper maps columns to properties by name, so the property names equal the column names.",
    "The [Table] attributes are documentation only: Dapper does not read them. They come from System.ComponentModel.DataAnnotations.Schema, which is part of the .NET framework and needs no package.",
    "The 'virtual' modifiers are dropped because Dapper needs no proxies. Non-nullable string properties are initialised to string.Empty so that nullable reference types produce no warnings; nullable columns (Notes, ParentDepartmentId) map to string? and int?.",
    "Type mapping: INT to int, NVARCHAR and VARCHAR to string, DECIMAL(18,4) to decimal, BIT to bool, DATETIME2(3) to DateTime.",
    "Only FindCorrelatedExistsOverThreeColumns.hql is a query in the input, so only one query file is produced. The other entities are present only because Shop.cs defines them.",
    "The query method is FindCorrelatedExistsOverThreeColumns, as the caller requires. Its class is named FindCorrelatedExistsOverThreeColumnsQuery, because C# does not allow a member to have the same name as its enclosing type.",
    "The HQL 'from ShopOrderLine ol where exists (select a.AllocationId from ShopOrderLineAllocation a ...)' is translated to a SELECT over [{{schema}}].[ShopOrderLines] with a correlated WHERE EXISTS over [{{schema}}].[ShopOrderLineAllocations] on the three columns CompanyId, OrderId and LineNumber. The selected AllocationId in the subquery does not affect EXISTS, so the translation uses SELECT 1.",
    "The query takes no parameters, so the Dapper call passes no parameter object. The caller owns and opens the connection; the method does not close it.",
    "The result is returned as List<ShopOrderLine> via Query<ShopOrderLine>(...).ToList(), using the implicit System.Linq. Row order is not compared, so no ORDER BY is added.",
    "The SQL is T-SQL for SQL Server 2022 and uses only the placeholder {{schema}} for the schema, as required; no table is created, altered or dropped.",
    "The Dapper version 2.1.79 supports the raw string literal used in the SQL constant, given the C# 14 language version.",
    "Dapper's Query<T> returns the rows through the IDbConnection extension, so the file's 'using Dapper;' and 'using System.Data;' directives are needed."
  ]
}
```