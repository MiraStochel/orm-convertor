FILE: ShopProduct.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ShopProducts", Schema = "{{schema}}")]
public class ShopProduct
{
    [Key]
    [Column("ProductId")]
    public int ProductId { get; set; }

    [Column("ProductName")]
    public string? ProductName { get; set; }

    [Column("Sku")]
    public string? Sku { get; set; }

    [Column("UnitPrice")]
    public decimal? UnitPrice { get; set; }

    [Column("IsDiscontinued")]
    public bool IsDiscontinued { get; set; }
}
```

FILE: FindProductsByIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsByIdsQuery
{
    public static IQueryable<ShopProduct> FindProductsByIds(DbContext ctx, List<int> ids)
    {
        IQueryable<ShopProduct> query = ctx.Set<ShopProduct>();

        // MyBatis <where>/<if>: the IN filter exists only for a non-null, non-empty list;
        // otherwise the statement has no WHERE clause and returns every row.
        if (ids is { Count: > 0 })
        {
            query = query.Where(p => ids.Contains(p.ProductId));
        }

        return query;
    }
}
```

FILE: FindProductsMatching.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static IQueryable<ShopProduct> FindProductsMatching(DbContext ctx, string text)
    {
        // The OGNL bind '%' + text + '%' fails for a null text (char + null), so no query exists for it.
        ArgumentNullException.ThrowIfNull(text);

        // The pattern is passed to LIKE unescaped, exactly as MyBatis binds it:
        // wildcard characters inside text (%, _, [ ]) stay active.
        string pattern = "%" + text + "%";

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
    "The interface automatically attached the user's email address as account context; it was ignored and is not used anywhere in the translation.",
    "The interface's system prompt supplied environment information (working directory, platform, shell, OS version, current date) and the model identity; all of it was ignored except the model identity, which fills the \"model\" field of this report."
  ],
  "assumptions": [
    "ShopProduct.java maps to ShopProduct.cs. ShopProductMapper.java and ShopProductMapper.xml map together to FindProductsByIds.cs and FindProductsMatching.cs. Both queries are written in LINQ, so there is no SqlQuery file.",
    "The static classes are named FindProductsByIdsQuery and FindProductsMatchingQuery, because a C# member cannot have the name of its enclosing type; the method names are those the task prescribes.",
    "ProductId is the primary key of {{schema}}.ShopProducts (unique and NOT NULL). The input declares no key; EF Core requires one, and tracking queries rely on its uniqueness.",
    "ProductName and Sku are character columns that may be NULL, so they are mapped as string?. No [Required], [MaxLength] or Unicode annotation is set, so the LIKE parameter is sent as nvarchar, as the Microsoft JDBC driver sends a Java String by default.",
    "UnitPrice is a decimal, numeric or money column, mapped as decimal? because BigDecimal may be null. No precision or store type is declared because the input does not give one; this only produces EF Core's logged model-validation warning for decimal properties and does not change the values read.",
    "IsDiscontinued is a bit NOT NULL column, as the primitive Java boolean implies. A NULL there would give false in MyBatis but a materialisation error in EF Core.",
    "FindProductsByIds: a null or empty ids list returns all rows, as the MyBatis <where>/<if> drops the WHERE clause. Otherwise the filter is ProductId IN (the list values), which EF Core sends as parameters. The list is not modified between building and running the query.",
    "FindProductsByIds: a list too long for SQL Server's limit of 2100 parameters is not expected. The MyBatis statement fails there, whereas EF Core 10 may translate the list differently.",
    "FindProductsMatching: the pattern is \"%\" + text + \"%\" passed to EF.Functions.Like without ESCAPE and without escaping wildcard characters in text, as MyBatis binds #{pattern}. A string Contains translation was deliberately avoided because it would escape %, _ and [.",
    "FindProductsMatching with a null text: in OGNL, '%' is a char literal and char + null throws a NullPointerException, so the mapper method fails. The translation throws ArgumentNullException instead of returning a query.",
    "Neither query has an ORDER BY in the input, so none is added; row order is unspecified in both the original and the translation.",
    "AsNoTracking is not applied; the caller's tracking default is left unchanged."
  ]
}
```