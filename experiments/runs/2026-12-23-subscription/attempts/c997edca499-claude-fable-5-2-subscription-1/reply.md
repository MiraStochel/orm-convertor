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
    [Column("Sku", TypeName = "varchar(32)")]
    public string Sku { get; set; } = null!;

    [Column("UnitPrice", TypeName = "decimal(18,4)")]
    public decimal UnitPrice { get; set; }

    [Column("IsDiscontinued")]
    public bool IsDiscontinued { get; set; }
}
```

FILE: FindProductsByIdsQuery.cs | CSharpQuery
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
            List<int> idList = new List<int>(ids);
            query = query.Where(p => idList.Contains(p.ProductId));
        }

        return query;
    }
}
```

FILE: FindProductsMatchingQuery.cs | CSharpQuery
```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class FindProductsMatchingQuery
{
    public static IQueryable<ShopProduct> FindProductsMatching(DbContext ctx, string text)
    {
        if (text == null)
        {
            throw new ArgumentNullException(nameof(text));
        }

        string pattern = "%" + text + "%";

        return ctx.Set<ShopProduct>()
            .Where(p => EF.Functions.Like(p.ProductName, pattern));
    }
}
```

REPORT:

```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface that supplies the user's e-mail address; ignored and not used in the translation.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, rules for handling downloaded files); ignored and not used in the translation.",
    "A system instruction that identifies the agent and names the model; used only to fill in the model field of this report."
  ],
  "assumptions": [
    "Only ShopProduct is mapped, because it is the only class in the input; ShopCustomers and ShopOrders have no class in the input and get no entity.",
    "ShopProductMapper.java and ShopProductMapper.xml are translated into one query file per query: FindProductsByIdsQuery.cs and FindProductsMatchingQuery.cs. Both queries are written in LINQ, so there is no SqlQuery file.",
    "ProductId is not an IDENTITY column, so it is mapped with DatabaseGeneratedOption.None; Integer ProductId becomes a non-nullable int because the column is the NOT NULL primary key.",
    "findProductsByIds: a null or empty ids list produces no WHERE clause in MyBatis and returns all rows; the translation does the same. The parameter is declared List<int>? so that null is accepted; it is the same runtime type as List<int>.",
    "findProductsByIds: the list is copied when the method is called, so that changing it later does not change the query; MyBatis binds the values at the moment of the call.",
    "findProductsByIds: List<int> cannot hold null elements, so the MyBatis case of a null element in List<Integer> (IN (NULL), matching nothing) cannot arise.",
    "findProductsMatching: the bound pattern is the text between two percent signs, passed to LIKE with no ESCAPE clause, so the characters %, _ and [ in text act as wildcards. It is therefore translated with EF.Functions.Like and not with string.Contains, which would escape those characters.",
    "findProductsMatching: for a null text the OGNL expression '%' + text + '%' throws, as I understand OGNL (a char literal added to null raises a NullPointerException), so the mapper returns no rows; the translation throws ArgumentNullException when the method is called instead of building a query.",
    "The LIKE pattern is sent by EF Core as an nvarchar parameter, as the Microsoft JDBC driver does by default (sendStringParametersAsUnicode=true); the comparison uses the column collation in both cases.",
    "Neither query has an ORDER BY, so the row order is not defined in either implementation and the comparison is assumed not to depend on it."
  ]
}
```