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
    public int ProductId { get; set; }

    [Required]
    [MaxLength(100)]
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [MaxLength(32)]
    [Column(TypeName = "varchar(32)")]
    public string Sku { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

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
        string pattern = "%" + (text ?? "null") + "%";
        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated in this context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the table ShopProducts is mapped, because only it is used by the input mapper; ShopCustomers and ShopOrders have no input class or query and are not mapped.",
    "The entity ShopProduct is in namespace Shop, from package Shop; its columns have the same names as its properties, so no column-name attribute is written.",
    "ProductId is marked DatabaseGenerated None, because the table column is not an identity column.",
    "Type attributes (decimal(18,4), varchar(32), nvarchar length 100) describe the existing table; they do not change the values read.",
    "The parameter ids of FindProductsByIds is declared List<int>? so that null can be passed; the type is still List<int>. A null or empty list applies no filter, which matches MyBatis, where the <where> clause is omitted when the <if> test is false, so all rows are returned.",
    "A List<int> cannot contain null, so the MyBatis case of a null element in the IN list does not arise.",
    "The IN condition is written with Contains on the list; EF Core may translate it to IN or to OPENJSON, and both return the same rows.",
    "The LIKE condition uses EF.Functions.Like with the pattern built in C#, with no ESCAPE clause, matching the raw LIKE of the mapper, so % and _ in text keep their wildcard meaning in both.",
    "The OGNL bind '%' + text + '%' is replicated as \"%\" + text + \"%\"; for a null text, the assumption is that OGNL concatenates the null as the string \"null\", giving \"%null%\", which the translation replicates with text ?? \"null\". This is not verified.",
    "The input has no ORDER BY, so neither the MyBatis query nor the LINQ query orders its rows; the row order is not guaranteed and the caller must compare rows in a way that does not depend on order, or rely on the same plan.",
    "The queries select all columns of ShopProducts, which are exactly the columns selected by the mapper, so the entity values equal the mapper's values.",
    "The string properties use an empty-string initializer to avoid nullable warnings; the NOT NULL columns are read as non-null strings.",
    "No fluent configuration, context, or connection string is written, as the form requires."
  ]
}
```