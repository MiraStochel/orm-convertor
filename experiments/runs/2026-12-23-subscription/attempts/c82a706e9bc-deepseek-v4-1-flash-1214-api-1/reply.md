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

    public string Name { get; set; }

    public string? Notes { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrderLines", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber))]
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
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[Table("ShopOrderLineAllocations", Schema = "{{schema}}")]
[PrimaryKey(nameof(CompanyId), nameof(OrderId), nameof(LineNumber), nameof(AllocationId))]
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

    public string ProductName { get; set; }

    public string Sku { get; set; }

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

    [ForeignKey(nameof(ParentDepartmentId))]
    public ShopDepartment? parent { get; set; }

    public string Name { get; set; }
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

FILE: FindCustomerLabelsQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomerLabelsQuery
{
    public static IQueryable FindCustomerLabels(DbContext ctx)
    {
        const string sql = """
            SELECT c.[CustomerId] AS [CustomerId],
                   c.[Name] + N' (' + c.[Notes] + N')' AS [Label]
            FROM [{{schema}}].[ShopCustomers] AS c
            """;

        return ctx.Database.SqlQueryRaw<CustomerLabelRow>(sql);
    }

    public sealed class CustomerLabelRow
    {
        public int CustomerId { get; set; }

        public string? Label { get; set; }
    }
}
```

FILE: FindCustomerLabels.sql | SqlQuery
```sql
SELECT c.[CustomerId] AS [CustomerId],
       c.[Name] + N' (' + c.[Notes] + N')' AS [Label]
FROM [{{schema}}].[ShopCustomers] AS c
```

FILE: FindProductLineDescriptionsQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductLineDescriptionsQuery
{
    public static IQueryable FindProductLineDescriptions(DbContext ctx)
    {
        const string sql = """
            SELECT p.[ProductId] AS [ProductId],
                   p.[ProductName] AS [ProductName],
                   (
                       SELECT STRING_AGG(ol.[Description], N'; ')
                              WITHIN GROUP (ORDER BY ol.[LineNumber] ASC)
                       FROM [{{schema}}].[ShopOrderLines] AS ol
                       WHERE ol.[ProductId] = p.[ProductId]
                         AND ol.[Quantity] > 2
                   ) AS [Descriptions]
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.[UnitPrice] > 20
            """;

        return ctx.Database.SqlQueryRaw<ProductLineDescriptionRow>(sql);
    }

    public sealed class ProductLineDescriptionRow
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; }

        public string? Descriptions { get; set; }
    }
}
```

FILE: FindProductLineDescriptions.sql | SqlQuery
```sql
SELECT p.[ProductId] AS [ProductId],
       p.[ProductName] AS [ProductName],
       (
           SELECT STRING_AGG(ol.[Description], N'; ')
                  WITHIN GROUP (ORDER BY ol.[LineNumber] ASC)
           FROM [{{schema}}].[ShopOrderLines] AS ol
           WHERE ol.[ProductId] = p.[ProductId]
             AND ol.[Quantity] > 2
       ) AS [Descriptions]
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.[UnitPrice] > 20
```

FILE: FindParentSumByNameQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindParentSumByNameQuery
{
    public static IQueryable FindParentSumByName(DbContext ctx)
    {
        return ctx.Set<ShopDepartment>()
            .GroupBy(d => d.Name)
            .Select(g => new
            {
                Name = g.Key,
                ParentSum = g.Sum(d => (long?)d.ParentDepartmentId)
            });
    }
}
```

FILE: FindCustomersByLabelQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindCustomersByLabelQuery
{
    public static IQueryable FindCustomersByLabel(DbContext ctx)
    {
        const string sql = """
            SELECT c.[CustomerId] AS [CustomerId],
                   c.[Name] AS [Name]
            FROM [{{schema}}].[ShopCustomers] AS c
            WHERE (c.[Name] + N' ' + c.[Notes]) LIKE N'%e%'
            """;

        return ctx.Database.SqlQueryRaw<CustomerNameRow>(sql);
    }

    public sealed class CustomerNameRow
    {
        public int CustomerId { get; set; }

        public string Name { get; set; }
    }
}
```

FILE: FindCustomersByLabel.sql | SqlQuery
```sql
SELECT c.[CustomerId] AS [CustomerId],
       c.[Name] AS [Name]
FROM [{{schema}}].[ShopCustomers] AS c
WHERE (c.[Name] + N' ' + c.[Notes]) LIKE N'%e%'
```

FILE: FindAllocationNotesQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindAllocationNotesQuery
{
    public static IQueryable FindAllocationNotes(DbContext ctx)
    {
        const string sql = """
            SELECT a.[CompanyId] AS [CompanyId],
                   a.[OrderId] AS [OrderId],
                   a.[LineNumber] AS [LineNumber],
                   STRING_AGG(a.[Notes], N'; ')
                       WITHIN GROUP (ORDER BY a.[AllocationId] ASC) AS [Notes]
            FROM [{{schema}}].[ShopOrderLineAllocations] AS a
            GROUP BY a.[CompanyId], a.[OrderId], a.[LineNumber]
            """;

        return ctx.Database.SqlQueryRaw<AllocationNotesRow>(sql);
    }

    public sealed class AllocationNotesRow
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int LineNumber { get; set; }

        public string? Notes { get; set; }
    }
}
```

FILE: FindAllocationNotes.sql | SqlQuery
```sql
SELECT a.[CompanyId] AS [CompanyId],
       a.[OrderId] AS [OrderId],
       a.[LineNumber] AS [LineNumber],
       STRING_AGG(a.[Notes], N'; ')
           WITHIN GROUP (ORDER BY a.[AllocationId] ASC) AS [Notes]
FROM [{{schema}}].[ShopOrderLineAllocations] AS a
GROUP BY a.[CompanyId], a.[OrderId], a.[LineNumber]
```

FILE: FindProductsAtOrAboveLinkSumQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsAtOrAboveLinkSumQuery
{
    public static IQueryable FindProductsAtOrAboveLinkSum(DbContext ctx)
    {
        return ctx.Set<ShopProduct>()
            .Where(p => p.ProductId >= ctx.Set<ShopProductLink>()
                .Where(l => l.FromProductId == p.ProductId)
                .Sum(l => (long?)l.LinkId))
            .Select(p => p.ProductId);
    }
}
```

FILE: FindDisplayNamesQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindDisplayNamesQuery
{
    public static IQueryable FindDisplayNames(DbContext ctx)
    {
        const string sql = """
            SELECT c.[CustomerId] AS [CustomerId],
                   COALESCE(c.[Name] + N' (' + c.[Notes] + N')', c.[Name]) AS [DisplayName]
            FROM [{{schema}}].[ShopCustomers] AS c
            """;

        return ctx.Database.SqlQueryRaw<CustomerDisplayNameRow>(sql);
    }

    public sealed class CustomerDisplayNameRow
    {
        public int CustomerId { get; set; }

        public string DisplayName { get; set; }
    }
}
```

FILE: FindDisplayNames.sql | SqlQuery
```sql
SELECT c.[CustomerId] AS [CustomerId],
       COALESCE(c.[Name] + N' (' + c.[Notes] + N')', c.[Name]) AS [DisplayName]
FROM [{{schema}}].[ShopCustomers] AS c
```

REPORT:

```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Hibernate ORM 7.4.5.Final on SQL Server renders HQL concat as null-propagating string concatenation using '+', so concat returns NULL when any argument is NULL; this is reflected in the raw T-SQL and in the LIKE and COALESCE queries.",
    "HQL listagg is translated with SQL Server STRING_AGG using the specified delimiter and WITHIN GROUP ordering; NULL Notes values are ignored and an aggregate with no non-NULL values returns NULL.",
    "JPQL SUM of the nullable Integer property ParentDepartmentId has a nullable Long result, represented as long?; the corresponding EF expression casts the summed values to bigint.",
    "The class and method names for each JPQL file are derived from its filename as <Name>Query and <Name>.",
    "Raw projections use public nested result classes whose property names match the source query aliases.",
    "The parent navigation of ShopDepartment shares the scalar ParentDepartmentId foreign-key property through [ForeignKey], matching the single database column."
  ]
}
```