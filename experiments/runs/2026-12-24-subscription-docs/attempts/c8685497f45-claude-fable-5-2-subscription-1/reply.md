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
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsByIdsQuery
{
    public static IQueryable<ShopProduct> FindProductsByIds(DbContext ctx, List<int>? ids)
    {
        IQueryable<ShopProduct> query = ctx.Set<ShopProduct>();

        // MyBatis: the <where> element emits no WHERE clause at all when ids is null or empty,
        // so every row of the table is returned in that case.
        if (ids != null && ids.Count > 0)
        {
            var idList = new List<int>(ids);
            query = query.Where(p => idList.Contains(p.ProductId));
        }

        return query;
    }
}
```

FILE: FindProductsMatching.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static IQueryable<ShopProduct> FindProductsMatching(DbContext ctx, string text)
    {
        // MyBatis: the OGNL expression '%' + text + '%' fails for a null text
        // ("Can't add values % , null"), so a null argument is rejected here as well.
        ArgumentNullException.ThrowIfNull(text);

        // The pattern is built on the client exactly as the <bind> element builds it and is sent
        // as one parameter. Wildcard characters inside text (%, _, [ ]) stay active, as in the
        // input, so EF.Functions.Like is used and not string.Contains, which would escape them.
        var pattern = "%" + text + "%";

        return ctx.Set<ShopProduct>().Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached the user's email address as account context; it was ignored and is not reproduced here.",
    "The interface supplied environment information (working directory, platform, shell, OS version, model name, current date); apart from the model name reported above, it was ignored."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from the message and from prior knowledge only.",
    "ShopProduct.ProductId is mapped as a non-nullable int although the Java field is Integer, because the column is NOT NULL and is the primary key. It is marked DatabaseGeneratedOption.None because the column is not an IDENTITY column.",
    "The private Java fields are translated to public C# properties with getters and setters under the same names.",
    "Sku is mapped as varchar(32) and UnitPrice as decimal(18,4) through the Column attribute's TypeName, to match the existing columns.",
    "FindProductsByIds declares its parameter as List<int>? so that a null argument is accepted. As in the mapper's <where>/<if>, a null or empty list applies no filter and returns all rows.",
    "In FindProductsByIds the list is copied when the query is built, so later changes to the caller's list do not affect the query.",
    "FindProductsMatching builds the pattern on the client as \"%\" + text + \"%\" and passes it as a single parameter to LIKE through EF.Functions.Like. Wildcard characters in text (%, _, [ ]) are not escaped and act as wildcards, exactly as in the MyBatis statement.",
    "For a null text, MyBatis fails while evaluating the OGNL expression '%' + text + '%', because a char literal cannot be added to null. FindProductsMatching therefore throws ArgumentNullException for a null text instead of returning a query.",
    "Neither input query has an ORDER BY, so none was added; the order of the rows is undefined in both the original and the translation.",
    "The names of the static classes around the query methods (FindProductsByIdsQuery, FindProductsMatchingQuery) are free choices; the method names follow the mapper methods with an upper-case first letter.",
    "Both queries are written in LINQ, so there is no SqlQuery file.",
    "The query files repeat the using directives for System, System.Collections.Generic and System.Linq although the caller supplies them as implicit usings; this is redundant but compiles."
  ]
}
```