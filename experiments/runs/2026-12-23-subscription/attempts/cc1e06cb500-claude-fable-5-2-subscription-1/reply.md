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
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsByIdsQuery
{
    public static IQueryable<ShopProduct> FindProductsByIds(DbContext ctx, List<int>? ids)
    {
        IQueryable<ShopProduct> query = ctx.Set<ShopProduct>();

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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static IQueryable<ShopProduct> FindProductsMatching(DbContext ctx, string text)
    {
        ArgumentNullException.ThrowIfNull(text);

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
    "The interface attached a context note containing the user's account email address; it was ignored and is not reproduced here.",
    "The interface supplied environment information (working directory, operating system, shell, current date, model name); it was ignored except for the model name reported above."
  ],
  "assumptions": [
    "ShopProductMapper.java and ShopProductMapper.xml are translated into the two query files; they produce no entity class. ShopProduct.java becomes the entity ShopProduct in namespace Shop.",
    "A static class cannot contain a method of its own name, and each query needs its own class, so the classes are named FindProductsByIdsQuery and FindProductsMatchingQuery; the methods keep the names FindProductsByIds and FindProductsMatching.",
    "ProductId is mapped as non-nullable int although the Java field is Integer, because the column is a NOT NULL primary key; it is marked DatabaseGeneratedOption.None because the column is not an identity column.",
    "FindProductsByIds: the parameter is declared List<int>? so that null can be passed; a null or empty list returns all products, as the MyBatis <where>/<if> emits no WHERE clause then. The list is copied when the method is called, so later changes to the caller's list do not affect the query.",
    "FindProductsByIds: a .NET List<int> cannot hold null elements, so the MyBatis case of a null element in the list has no counterpart. A list of more than 2100 ids, which fails in MyBatis because of the SQL Server parameter limit, is not expected.",
    "FindProductsMatching: the pattern is built on the client as % + text + % and passed as one parameter to LIKE through EF.Functions.Like without an ESCAPE clause, so the characters %, _, [ and ] in text act as LIKE wildcards exactly as in the MyBatis statement. string.Contains was deliberately not used because EF Core would escape these characters.",
    "FindProductsMatching: for a null text the OGNL expression in <bind> (char literal plus null) throws a NullPointerException in MyBatis, so the translation throws ArgumentNullException instead of building a query.",
    "Neither query has an ORDER BY in the input, so none was added; the row order is whatever SQL Server returns in both implementations.",
    "The pattern parameter is sent as nvarchar by both the JDBC driver (default sendStringParametersAsUnicode=true) and EF Core, so the comparison semantics against the nvarchar column ProductName are the same.",
    "The using directives for System, System.Collections.Generic and System.Linq are written out although the caller supplies them as implicit usings; the duplicate causes only a hidden diagnostic."
  ]
}
```