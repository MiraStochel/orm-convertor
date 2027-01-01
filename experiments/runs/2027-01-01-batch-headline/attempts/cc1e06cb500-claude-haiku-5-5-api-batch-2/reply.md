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

FILE: FindProductsByIdsQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsByIdsQuery
{
    public static IQueryable<ShopProduct> FindProductsByIds(DbContext ctx, List<int>? ids)
    {
        IQueryable<ShopProduct> query = ctx.Set<ShopProduct>();

        if (ids is { Count: > 0 } idList)
        {
            query = query.Where(p => idList.Contains(p.ProductId));
        }

        return query;
    }
}
```

FILE: FindProductsMatchingQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static IQueryable<ShopProduct> FindProductsMatching(DbContext ctx, string? text)
    {
        string pattern = "%" + text + "%";

        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the input entity ShopProduct and the two queries of the mapper are translated. The tables ShopCustomers and ShopOrders exist in the database but no input file maps them, so no entity classes were created for them.",
    "ShopProduct maps to [{{schema}}].[ShopProducts] with ProductId as primary key. ProductId is declared DatabaseGenerated None because the column has no IDENTITY. UnitPrice is declared decimal(18,4) and Sku varchar(32) explicitly, because EF Core's default decimal type differs and the default string type is nvarchar.",
    "The mapper has no ORDER BY, so no ordering is added; the result order is whatever SQL Server returns, as in MyBatis. The caller must compare rows without relying on order, or compare in the order the database returns.",
    "FindProductsByIds: MyBatis adds no WHERE clause when ids is null or empty, so the translation returns all rows in that case. A non-empty list becomes Contains, i.e. an IN filter. The List<int> cannot hold null elements, so the MyBatis case of a null id inside the list is not reproduced.",
    "The parameters are declared nullable (List<int>? and string?) to reflect that the Java parameters accept null. The runtime types stay List<int> and string.",
    "FindProductsMatching: MyBatis builds the pattern with OGNL concatenation and passes it raw to LIKE without escaping wildcards. The translation uses EF.Functions.Like with the same raw pattern, not string.Contains, because Contains escapes % and _ and would return different rows when text contains them.",
    "For a null text, the C# concatenation yields the pattern \"%%\". I did not verify what OGNL produces for a null operand in string concatenation; if it differs, the null case may not match MyBatis. The caller is assumed not to pass null, or to accept this difference.",
    "Matching is case-insensitive and accent-sensitive as the CI_AS collation of the database gives in both implementations.",
    "Queries use the default change tracking, as the environment specifies. No AsNoTracking is added.",
    "The entity and query files use the schema placeholder {{schema}} in the Table attribute only; no SQL text is written, so no SqlQuery file is needed.",
    "The translation was not compiled or run; its correctness rests on reading the code."
  ]
}
```