FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(400)]
    [Column("Notes")]
    public string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[PrimaryKey(nameof(CompanyId), nameof(OrderId))]
[Table("ShopOrders", Schema = "{{schema}}")]
public class ShopOrder
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("PlacedAt", TypeName = "datetime2(3)")]
    public DateTime PlacedAt { get; set; }

    [Column("IsCancelled")]
    public bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(200)]
    [Column("Description")]
    public string Description { get; set; } = string.Empty;

    [Column("Quantity")]
    public int Quantity { get; set; }

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("AllocationId")]
    public int AllocationId { get; set; }

    [Column("AllocatedQuantity")]
    public int AllocatedQuantity { get; set; }

    [MaxLength(400)]
    [Column("Notes")]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("ProductName")]
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [MaxLength(32)]
    [Column("Sku", TypeName = "varchar(32)")]
    public string Sku { get; set; } = string.Empty;

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("DepartmentId")]
    public int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public int? ParentDepartmentId { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("Name")]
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("LinkId")]
    public int LinkId { get; set; }

    [Column("FromProductId")]
    public int FromProductId { get; set; }

    [Column("ToProductId")]
    public int ToProductId { get; set; }
}
```

FILE: FindResult.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable<ShopProduct> FindResult(DbContext ctx, string prefix)
    {
        var pattern = prefix + "%";
        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic), large language model; exact version not stated by the interface and not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity properties keep the Java field names (CustomerId, Name, Notes, ...) in PascalCase, and every column is mapped with an explicit [Column] attribute carrying the database column name.",
    "The input has no navigation properties and no relationships, so none are mapped; the database foreign keys stay as they are and EF Core creates no relationships from the scalar FK columns.",
    "ShopCustomers.CustomerId is IDENTITY and is mapped with DatabaseGeneratedOption.Identity. The other keys have no identity in the database and are mapped with DatabaseGeneratedOption.None, including the single keys of ShopDepartments, ShopProducts and ShopProductLinks and every column of the composite keys.",
    "Composite keys use the [PrimaryKey] class attribute with the key properties in the order of the primary key constraints of the database: (CompanyId, OrderId) for ShopOrders, (CompanyId, OrderId, LineNumber) for ShopOrderLines and (CompanyId, OrderId, LineNumber, AllocationId) for ShopOrderLineAllocations.",
    "The Java @IdClass helper classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) have no counterpart; EF Core maps the composite key with [PrimaryKey] on the entity itself.",
    "Java boxed Integer key and non-null columns are mapped to int; nullable columns (Notes, ParentDepartmentId) are mapped to nullable C# types (string?, int?).",
    "The Java LocalDateTime of ShopOrder.PlacedAt is mapped to DateTime with the column type datetime2(3), because the default for DateTime in SQL Server is datetime2(7).",
    "The Java BigDecimal columns are mapped to decimal with the column type decimal(18,4), matching the database DECIMAL(18,4).",
    "ShopProduct.Sku is mapped with the column type varchar(32) (not the default nvarchar(max)) so that the mapping matches the database VARCHAR(32).",
    "ShopProduct.ProductName, ShopCustomer.Name, ShopOrderLine.Description and ShopDepartment.Name are mapped with their NVARCHAR lengths through MaxLength, and the non-nullable ones are also marked Required.",
    "The Java primitives boolean and int are mapped to bool and int, as their columns are NOT NULL.",
    "The JPQL 'like concat(:prefix, ''%'')' is translated with EF.Functions.Like(p.ProductName, prefix + \"%\") so that the pattern keeps the wildcard semantics of the source without escaping; a null prefix yields the pattern \"%\" in C#, which matches the result of concat(NULL, '%') in SQL Server.",
    "The query class is named FindResultQuery, because a C# class cannot carry the same name as the method FindResult it contains; the file is named FindResult.cs after the query.",
    "The query tracks its entities (the default of the context) and is not set to no-tracking, as the source query does not say otherwise.",
    "The table annotations carry the placeholder {{schema}} as the Schema argument, as required; no SQL text or FromSql query was needed, so no SqlQuery file was written.",
    "The class names, property names and the parameter name prefix are kept as in the input; the namespace Shop is taken from the package of the input files."
  ]
}
```