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

FILE: FindArithmeticInAProjection.query.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using Dapper;

namespace Shop;

public static class FindArithmeticInAProjectionQuery
{
    private const string Sql =
        "SELECT [ol].[LineNumber] AS [LineNumber], [ol].[Quantity] * [ol].[UnitPrice] AS [Total] FROM [{{schema}}].[ShopOrderLines] AS [ol]";

    public static List<dynamic> FindArithmeticInAProjection(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated here; I cannot verify it)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the Table attributes and the [Key] attributes of the input are kept, with the schema written as {{schema}}; the EF Core [PrimaryKey] attributes are dropped because they belong to Microsoft.EntityFrameworkCore, which the translation must not reference. Dapper does not need keys, so composite keys are simply not expressed.",
    "Each entity class is written to its own file, named after the class, in namespace Shop; each carries only the usings it needs.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable warnings; nullable properties keep the input's nullable types (string?, int?).",
    "The EF Core query selects LineNumber and Quantity * UnitPrice from the table ShopOrderLines with no filter, no parameters and no ordering, so the Dapper SQL does the same: SELECT of LineNumber and Quantity * UnitPrice AS Total over [{{schema}}].[ShopOrderLines].",
    "The arithmetic is done by SQL Server on int and decimal columns; the result is a decimal, as in the EF Core projection, and no explicit cast is added.",
    "The class holding the query method is named FindArithmeticInAProjectionQuery because C# does not allow a member to have the same name as its enclosing class; the method keeps the name FindArithmeticInAProjection.",
    "The file name FindArithmeticInAProjection.query.cs is kept from the input and ends in .cs as required.",
    "The method returns List<dynamic> via the non-generic Dapper Query call, so the columns LineNumber and Total are available by those names.",
    "The row order is not compared, so no ORDER BY is added."
  ]
}
```