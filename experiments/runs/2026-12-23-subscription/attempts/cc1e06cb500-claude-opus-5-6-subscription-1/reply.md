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
    public string ProductName { get; set; } = null!;

    [Required]
    [MaxLength(32)]
    [Column("Sku", TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
    public bool IsDiscontinued { get; set; }
}
```

FILE: FindProductsByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsByIdsQuery
{
    public static IQueryable<ShopProduct> FindProductsByIds(DbContext ctx, List<int>? ids)
    {
        IQueryable<ShopProduct> products = ctx.Set<ShopProduct>();

        // As in the mapper: a null or empty list drops the WHERE clause and returns every product.
        if (ids is null || ids.Count == 0)
        {
            return products;
        }

        return products.Where(p => ids.Contains(p.ProductId));
    }
}
```

FILE: FindProductsMatching.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static IQueryable<ShopProduct> FindProductsMatching(DbContext ctx, string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        // As in the mapper: the text is not escaped, so %, _ and [ ] in it act as LIKE wildcards.
        string pattern = "%" + text + "%";

        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface (Claude Agent SDK): description of the environment (working directory, operating system, shell, current date), model name, and general instructions on handling files and on time estimates; only the model name was used, for this report",
    "The user's account e-mail address, attached automatically by the interface; not used in the translation and its value is not repeated here"
  ],
  "assumptions": [
    "Only ShopProducts is mapped, because the input has a class and queries for that table alone; ShopCustomers and ShopOrders appear only in the DDL, so no entity classes were invented for them.",
    "findProductsByIds with a null or empty list returns all products, because the mapper then omits the WHERE clause; the parameter is therefore declared as List<int>?. The list is assumed to contain no null elements.",
    "findProductsMatching passes the text into the LIKE pattern unescaped, as the mapper does, so the characters %, _ and [ in it remain wildcards; EF.Functions.Like is used instead of string.Contains, which would escape them. An empty text gives the pattern %% and matches every product.",
    "A null text is assumed not to be a valid argument: from my knowledge of OGNL, adding the character literal '%' and null in the bind expression throws an exception. The translation throws ArgumentNullException when the method is called.",
    "ProductId is a Java Integer but the NOT NULL primary key of the table, so it is mapped as a non-nullable int; it is not an IDENTITY column, hence DatabaseGeneratedOption.None.",
    "Neither mapper query has an ORDER BY, so the translation adds none and the order of the rows is unspecified.",
    "The private Java fields, which MyBatis fills by reflection, become public properties with the same names so that Entity Framework Core maps them by convention.",
    "Both queries are written in LINQ, so there is no file of role SqlQuery.",
    "The code was neither compiled nor run."
  ]
}
```