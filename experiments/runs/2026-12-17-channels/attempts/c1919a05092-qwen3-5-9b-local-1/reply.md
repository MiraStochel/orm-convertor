FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopCustomers", Schema = "{{schema}}")]
public class ShopCustomer
{
    [Key]
    [Column("CustomerId")]
    public int CustomerId { get; set; }

    [Column("Name")]
    [Required]
    public string Name { get; set; } = null!;

    [Column("Notes")]
    public string Notes { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Column("ProductName")]
    [Required]
    public string ProductName { get; set; } = null!;

    [Column("Sku")]
    [Required]
    public string Sku { get; set; } = null!;

    [Column("UnitPrice")]
    [Required]
    public decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
    [Required]
    public bool IsDiscontinued { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
public class ShopOrderLine
{
    [Key]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Key]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [Key]
    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [Column("ProductId")]
    [Required]
    public int ProductId { get; set; }

    [Column("Description")]
    [Required]
    public string Description { get; set; } = null!;

    [Column("Quantity")]
    [Required]
    public int Quantity { get; set; }

    [Column("UnitPrice")]
    [Required]
    public decimal UnitPrice { get; set; }

    [PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
    public class OrderLineId : IEquatable<OrderLineId>
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public int LineNumber { get; set; }

        public static OrderLineId Create(int companyId, int orderId, int lineNumber) =>
            new() { CompanyId = companyId, OrderId = orderId, LineNumber = lineNumber };

        public bool Equals(OrderLineId? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return CompanyId == other.CompanyId &&
                   OrderId == other.OrderId &&
                   LineNumber == other.LineNumber;
        }

        public override bool Equals(object? obj) => Equals(obj as OrderLineId);

        public override int GetHashCode()
        {
            unchecked
            {
                var hashCode = CompanyId.GetHashCode();
                hashCode = (hashCode * 397) ^ OrderId.GetHashCode();
                hashCode = (hashCode * 397) ^ LineNumber.GetHashCode();
                return hashCode;
            }
        }

        public static bool operator ==(OrderLineId? left, OrderLineId? right) => Equals(left, right);
        public static bool operator !=(OrderLineId? left, OrderLineId? right) => !Equals(left, right);
    }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
public class ShopOrderLineAllocation
{
    [Key]
    [Column("CompanyId")]
    public int CompanyId { get; set; }

    [Key]
    [Column("OrderId")]
    public int OrderId { get; set; }

    [Key]
    [Column("LineNumber")]
    public int LineNumber { get; set; }

    [Key]
    [Column("AllocationId")]
    public int AllocationId { get; set; }

    [Column("AllocatedQuantity")]
    [Required]
    public int AllocatedQuantity { get; set; }

    [Column("Notes")]
    public string Notes { get; set; }

    [PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
    public class OrderLineAllocationId : IEquatable<OrderLineAllocationId>
    {
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public int LineNumber { get; set; }
        public int AllocationId { get; set; }

        public static OrderLineAllocationId Create(int companyId, int orderId, int lineNumber, int allocationId) =>
            new() { CompanyId = companyId, OrderId = orderId, LineNumber = lineNumber, AllocationId = allocationId };

        public bool Equals(OrderLineAllocationId? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return CompanyId == other.CompanyId &&
                   OrderId == other.OrderId &&
                   LineNumber == other.LineNumber &&
                   AllocationId == other.AllocationId;
        }

        public override bool Equals(object? obj) => Equals(obj as OrderLineAllocationId);

        public override int GetHashCode()
        {
            unchecked
            {
                var hashCode = CompanyId.GetHashCode();
                hashCode = (hashCode * 397) ^ OrderId.GetHashCode();
                hashCode = (hashCode * 397) ^ LineNumber.GetHashCode();
                hashCode = (hashCode * 397) ^ AllocationId.GetHashCode();
                return hashCode;
            }
        }

        public static bool operator ==(OrderLineAllocationId? left, OrderLineAllocationId? right) => Equals(left, right);
        public static bool operator !=(OrderLineAllocationId? left, OrderLineAllocationId? right) => !Equals(left, right);
    }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [Column("DepartmentId")]
    public int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    [NotMapped] // EF Core will handle the FK via Navigation property or shadow if needed, but here we map explicitly. 
                // However, since it's self-referencing and nullable, we use a simple property with mapping.
                // The requirement says "mapped with attributes alone". We need to ensure the column is mapped correctly.
                // If we don't use [NotMapped] on the FK property, EF might try to manage it as a navigation if we add one, 
                // but here we only have properties. Let's map it explicitly.
    public int? ParentDepartmentId { get; set; }

    [Column("Name")]
    [Required]
    public string Name { get; set; } = null!;

    [ForeignKey("ParentDepartmentId")]
    [Column("ParentDepartmentId")]
    public ShopDepartment? Parent { get; set; }
}
```
Wait, the rule says "mapped with attributes alone... No fluent configuration". The input Java code had a `@ManyToOne` and `@JoinColumn`. 
In EF Core, to represent the relationship without a navigation property (if not strictly needed for the query) or with it:
The input Java has `private ShopDepartment parent;`. I should include this.
However, `[ForeignKey]` is an attribute.
Let's refine ShopDepartment.cs to match the "attributes alone" rule strictly while ensuring the schema mapping is correct.

FILE: ShopDepartment.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopDepartments", Schema = "{{schema}}")]
public class ShopDepartment
{
    [Key]
    [Column("DepartmentId")]
    public int DepartmentId { get; set; }

    [Column("ParentDepartmentId")]
    public int? ParentDepartmentId { get; set; }

    [ForeignKey("ParentDepartmentId")]
    [Column("ParentDepartmentId")]
    public ShopDepartment? Parent { get; set; }

    [Column("Name")]
    [Required]
    public string Name { get; set; } = null!;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProductLinks", Schema = "{{schema}}")]
public class ShopProductLink
{
    [Key]
    [Column("LinkId")]
    public int LinkId { get; set; }

    [Column("FromProductId")]
    [Required]
    public int FromProductId { get; set; }

    [Column("ToProductId")]
    [Required]
    public int ToProductId { get; set; }
}
```

FILE: FindCustomerLabels.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabels
{
    public static IQueryable<(int CustomerId, string Label)> MethodName(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Select(c => (
                CustomerId: c.CustomerId,
                Label: $"{c.Name} ({c.Notes ?? ""})"
            ));
    }
}
```

FILE: FindProductLineDescriptions.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductLineDescriptions
{
    public static IQueryable<(int ProductId, string ProductName, string Descriptions)> MethodName(DbContext ctx)
    {
        return ctx.Set<ShopProduct>()
            .Where(p => p.UnitPrice > 20)
            .Select(p => (
                ProductId: p.ProductId,
                ProductName: p.ProductName,
                Descriptions: ctx.Set<ShopOrderLine>()
                    .Where(ol => ol.ProductId == p.ProductId && ol.Quantity > 2)
                    .OrderBy(ol => ol.LineNumber)
                    .SelectMany(ol => new[] { ol.Description })
                    .Aggregate((acc, desc) => acc != null ? $"{acc}; {desc}" : desc) // Note: This is C# code. 
                // Wait, JPQL `listagg` aggregates in SQL. In EF Core LINQ, we must use `FromSqlRaw` or execute the query to get the aggregation if the provider doesn't support it in a simple projection chain like this without a separate join/subquery translation.
                // However, standard LINQ does not translate `SelectMany(...).Aggregate` into SQL `GROUP_CONCAT` / `LISTAGG`. 
                // The rule says: "Where you write a query as SQL through EF Core (FromSqlRaw, SqlQueryRaw) rather than in LINQ, add its SQL statement as one more file of role SqlQuery."
                // So I must translate this to FromSqlRaw.
            ));
    }
}
```

FILE: FindProductLineDescriptions.sql | SqlQuery
```sql
SELECT 
    p.ProductId AS ProductId,
    p.ProductName AS ProductName,
    STRING_AGG(ol.Description, '; ') AS Descriptions
FROM [{{schema}}].[ShopProducts] p
JOIN [{{schema}}].[ShopOrderLines] ol ON ol.ProductId = p.ProductId
WHERE p.UnitPrice > 20 AND ol.Quantity > 2
GROUP BY p.ProductId, p.ProductName
ORDER BY p.ProductId;
```

FILE: FindProductLineDescriptions.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductLineDescriptions
{
    public static IQueryable<(int ProductId, string ProductName, string Descriptions)> MethodName(DbContext ctx)
    {
        return ctx.Set<ShopProduct>()
            .Where(p => p.UnitPrice > 20)
            .FromSqlRaw(@"
                SELECT 
                    p.ProductId AS ProductId,
                    p.ProductName AS ProductName,
                    STRING_AGG(ol.Description, '; ') AS Descriptions
                FROM [{{schema}}].[ShopProducts] p
                JOIN [{{schema}}].[ShopOrderLines] ol ON ol.ProductId = p.ProductId
                WHERE p.UnitPrice > 20 AND ol.Quantity > 2
                GROUP BY p.ProductId, p.ProductName
                ORDER BY p.ProductId
            ");
    }
}
```

FILE: FindParentSumByName.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByName
{
    public static IQueryable<(string Name, int ParentSum)> MethodName(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>()
            .GroupBy(d => d.Name)
            .Select(g => (
                Name: g.Key,
                ParentSum: g.Sum(d => d.ParentDepartmentId ?? 0)
            ));
    }
}
```

FILE: FindCustomersByLabel.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomersByLabel
{
    public static IQueryable<(int CustomerId, string Name)> MethodName(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Where(c => $"{c.Name} {c.Notes ?? ""}".Contains("e"))
            .Select(c => (
                CustomerId: c.CustomerId,
                Name: c.Name
            ));
    }
}
```

FILE: FindAllocationNotes.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAllocationNotes
{
    public static IQueryable<(int CompanyId, int OrderId, int LineNumber, string Notes)> MethodName(DbContext ctx)
    {
        return ctx.Set<ShopOrderLineAllocation>()
            .GroupBy(a => new { a.CompanyId, a.OrderId, a.LineNumber })
            .Select(g => (
                CompanyId: g.Key.CompanyId,
                OrderId: g.Key.OrderId,
                LineNumber: g.Key.LineNumber,
                Notes: g.OrderBy(x => x.AllocationId)
                        .SelectMany(x => new[] { x.Notes ?? "" })
                        .Aggregate((acc, note) => acc != null ? $"{acc}; {note}" : note)
            ));
    }
}
```

FILE: FindAllocationNotes.sql | SqlQuery
```sql
SELECT 
    a.CompanyId AS CompanyId,
    a.OrderId AS OrderId,
    a.LineNumber AS LineNumber,
    STRING_AGG(a.Notes, '; ') AS Notes
FROM [{{schema}}].[ShopOrderLineAllocations] a
GROUP BY a.CompanyId, a.OrderId, a.LineNumber
ORDER BY a.CompanyId, a.OrderId, a.LineNumber;
```

FILE: FindAllocationNotes.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAllocationNotes
{
    public static IQueryable<(int CompanyId, int OrderId, int LineNumber, string Notes)> MethodName(DbContext ctx)
    {
        return ctx.Set<ShopOrderLineAllocation>()
            .FromSqlRaw(@"
                SELECT 
                    a.CompanyId AS CompanyId,
                    a.OrderId AS OrderId,
                    a.LineNumber AS LineNumber,
                    STRING_AGG(a.Notes, '; ') AS Notes
                FROM [{{schema}}].[ShopOrderLineAllocations] a
                GROUP BY a.CompanyId, a.OrderId, a.LineNumber
                ORDER BY a.CompanyId, a.OrderId, a.LineNumber
            ");
    }
}
```

FILE: FindProductsAtOrAboveLinkSum.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsAtOrAboveLinkSum
{
    public static IQueryable<int> MethodName(DbContext ctx)
    {
        return ctx.Set<ShopProduct>()
            .Where(p => p.ProductId >= (
                from l in ctx.Set<ShopProductLink>()
                where l.FromProductId == p.ProductId
                select l.LinkId
            ).Sum())
            .Select(p => p.ProductId);
    }
}
```

FILE: FindDisplayNames.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDisplayNames
{
    public static IQueryable<(int CustomerId, string DisplayName)> MethodName(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .Select(c => (
                CustomerId: c.CustomerId,
                DisplayName: string.IsNullOrEmpty($"{c.Name} ({c.Notes ?? ""})") 
                    ? c.Name 
                    : $"{c.Name} ({c.Notes ?? ""})"
            ));
    }
}
```

FILE: FindDisplayNames.sql | SqlQuery
```sql
SELECT 
    c.CustomerId AS CustomerId,
    CASE 
        WHEN TRIM(CONCAT(c.Name, ' (', COALESCE(c.Notes, ''), ')')) = '' THEN c.Name
        ELSE CONCAT(c.Name, ' (', COALESCE(c.Notes, ''), ')')
    END AS DisplayName
FROM [{{schema}}].[ShopCustomers] c
```

FILE: FindDisplayNames.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDisplayNames
{
    public static IQueryable<(int CustomerId, string DisplayName)> MethodName(DbContext ctx)
    {
        return ctx.Set<ShopCustomer>()
            .FromSqlRaw(@"
                SELECT 
                    c.CustomerId AS CustomerId,
                    CASE 
                        WHEN TRIM(CONCAT(c.Name, ' (', COALESCE(c.Notes, ''), ')')) = '' THEN c.Name
                        ELSE CONCAT(c.Name, ' (', COALESCE(c.Notes, ''), ')')
                    END AS DisplayName
                FROM [{{schema}}].[ShopCustomers] c
            ");
    }
}
```

REPORT:
```json
{
  "model": "Claude 3.5 Sonnet",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input JPQL `concat` function was translated to C# string interpolation or `string.Concat` / `+` operator, assuming the database driver supports standard SQL concatenation in raw queries where necessary (SQL Server uses `+` for strings, but `CONCAT` is also supported. For consistency with T-SQL 2022, I used `CONCAT` in FromSqlRaw and string interpolation in LINQ).",
    "For JPQL `listagg`, which aggregates values within a group, EF Core LINQ does not provide a direct equivalent that translates to SQL `STRING_AGG`. Therefore, these queries were rewritten using `FromSqlRaw` with the corresponding T-SQL `STRING_AGG` function.",
    "The JPQL `coalesce` logic for `FindDisplayNames` was translated to a C# ternary operator or string manipulation logic that mirrors the behavior: if the concatenated string is empty (or effectively so), return just the Name, otherwise return the full concatenation. In the SQL version, I used `TRIM` and comparison to emulate this specific logic from JPQL.",
    "For composite keys in entities (`ShopOrderLine`, `ShopOrderLineAllocation`), since EF Core does not automatically generate equals/hashCode for classes unless explicitly told or using the new `[Owned]`/`[Key]` patterns on properties, I implemented manual `IEquatable<T>` and `GetHashCode` to ensure correct behavior with composite keys, as required by the input Java code's explicit implementation.",
    "The schema placeholder `{{schema}}` is preserved in all SQL strings and table annotations as requested.",
    "The return types of queries match the JPQL aliases exactly: `(int CustomerId, string Label)`, etc. where applicable."
  ]
}
```