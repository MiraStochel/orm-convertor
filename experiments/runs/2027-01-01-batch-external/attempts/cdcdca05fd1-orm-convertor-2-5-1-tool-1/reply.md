FILE: Account.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ACCOUNT", Schema = "{{schema}}")]
[Keyless]
public class Account
{
    public string? username { get; set; }

    public string? password { get; set; }

    public string? email { get; set; }

    public string? firstName { get; set; }

    public string? lastName { get; set; }

    public string? status { get; set; }

    [Column("ADDR1")]
    public string? address1 { get; set; }

    [Column("ADDR2")]
    public string? address2 { get; set; }

    public string? city { get; set; }

    public string? state { get; set; }

    public string? zip { get; set; }

    public string? country { get; set; }

    public string? phone { get; set; }

    public string? favouriteCategoryId { get; set; }

    public string? languagePreference { get; set; }

    public required bool listOption { get; set; }

    public required bool bannerOption { get; set; }

    public string? bannerName { get; set; }

}
```

FILE: Category.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("CATEGORY", Schema = "{{schema}}")]
[Keyless]
public class Category
{
    [Column("CATID")]
    public string? categoryId { get; set; }

    public string? name { get; set; }

    [Column("DESCN")]
    public string? description { get; set; }

}
```

FILE: Item.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ITEM", Schema = "{{schema}}")]
[Keyless]
public class Item
{
    public string? itemId { get; set; }

    public decimal? listPrice { get; set; }

    public decimal? unitCost { get; set; }

    public required int supplierId { get; set; }

    public string? status { get; set; }

    public string? attribute1 { get; set; }

    public string? attribute2 { get; set; }

    public string? attribute3 { get; set; }

    public string? attribute4 { get; set; }

    public string? attribute5 { get; set; }

    [NotMapped]
    public Product? product { get; set; }

    public required int quantity { get; set; }

}
```

FILE: LineItem.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("LINEITEM", Schema = "{{schema}}")]
[Keyless]
public class LineItem
{
    public required int orderId { get; set; }

    [Column("LINENUM")]
    public required int lineNumber { get; set; }

    public required int quantity { get; set; }

    public string? itemId { get; set; }

    public decimal? unitPrice { get; set; }

    [NotMapped]
    public Item? item { get; set; }

    public decimal? total { get; private set; }

}
```

FILE: Order.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("ORDERS", Schema = "{{schema}}")]
[Keyless]
public class Order
{
    public required int orderId { get; set; }

    public string? username { get; set; }

    public DateTime? orderDate { get; set; }

    public string? shipAddress1 { get; set; }

    public string? shipAddress2 { get; set; }

    public string? shipCity { get; set; }

    public string? shipState { get; set; }

    public string? shipZip { get; set; }

    public string? shipCountry { get; set; }

    public string? billAddress1 { get; set; }

    public string? billAddress2 { get; set; }

    public string? billCity { get; set; }

    public string? billState { get; set; }

    public string? billZip { get; set; }

    public string? billCountry { get; set; }

    public string? courier { get; set; }

    public decimal? totalPrice { get; set; }

    public string? billToFirstName { get; set; }

    public string? billToLastName { get; set; }

    public string? shipToFirstName { get; set; }

    public string? shipToLastName { get; set; }

    public string? creditCard { get; set; }

    public string? expiryDate { get; set; }

    public string? cardType { get; set; }

    public string? locale { get; set; }

    public string? status { get; set; }

    [NotMapped]
    public List<LineItem>? lineItems { get; set; }

}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("PRODUCT", Schema = "{{schema}}")]
[Keyless]
public class Product
{
    public string? productId { get; set; }

    [Column("CATEGORY")]
    public string? categoryId { get; set; }

    public string? name { get; set; }

    [Column("DESCN")]
    public string? description { get; set; }

}
```

FILE: Sequence.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("SEQUENCE", Schema = "{{schema}}")]
[Keyless]
public class Sequence
{
    public string? name { get; set; }

    public required int nextId { get; set; }

}
```

FILE: GetCategoryQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
public static IQueryable GetCategory(DbContext ctx, string categoryId)
{
    return ctx.Set<Category>()
        .Where(CATEGORY => CATEGORY.categoryId == categoryId)
        .Select(CATEGORY => new { categoryId = CATEGORY.categoryId, name = CATEGORY.name, description = CATEGORY.description });
}
}
```

FILE: GetCategoryListQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryListQuery
{
public static IQueryable GetCategoryList(DbContext ctx)
{
    return ctx.Set<Category>()
        .Select(CATEGORY => new { categoryId = CATEGORY.categoryId, name = CATEGORY.name, description = CATEGORY.description });
}
}
```

FILE: GetLineItemsByOrderIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
public static IQueryable GetLineItemsByOrderId(DbContext ctx, int orderId)
{
    return ctx.Set<LineItem>()
        .Where(LINEITEM => LINEITEM.orderId == orderId)
        .Select(LINEITEM => new { orderId = LINEITEM.orderId, lineNumber = LINEITEM.lineNumber, itemId = LINEITEM.itemId, quantity = LINEITEM.quantity, unitPrice = LINEITEM.unitPrice });
}
}
```

FILE: GetProductQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
public static IQueryable GetProduct(DbContext ctx, string productId)
{
    return ctx.Set<Product>()
        .Where(PRODUCT => PRODUCT.productId == productId)
        .Select(PRODUCT => new { productId = PRODUCT.productId, name = PRODUCT.name, description = PRODUCT.description, categoryId = PRODUCT.categoryId });
}
}
```

FILE: GetProductListByCategoryQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
public static IQueryable GetProductListByCategory(DbContext ctx, string categoryId)
{
    return ctx.Set<Product>()
        .Where(PRODUCT => PRODUCT.categoryId == categoryId)
        .Select(PRODUCT => new { productId = PRODUCT.productId, name = PRODUCT.name, description = PRODUCT.description, categoryId = PRODUCT.categoryId });
}
}
```

FILE: SearchProductListQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
public static IQueryable SearchProductList(DbContext ctx, string keywords)
{
    return ctx.Set<Product>()
        .Where(PRODUCT => EF.Functions.Like(PRODUCT.name.ToLower(), keywords))
        .Select(PRODUCT => new { productId = PRODUCT.productId, name = PRODUCT.name, description = PRODUCT.description, categoryId = PRODUCT.categoryId });
}
}
```

FILE: GetSequenceQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
public static IQueryable GetSequence(DbContext ctx, string name)
{
    return ctx.Set<Sequence>()
        .Where(SEQUENCE => SEQUENCE.name == name)
        .Select(SEQUENCE => new { name = SEQUENCE.name, nextId = SEQUENCE.nextId });
}
}
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Loss (Order.lineItems, unit Order.java, artifact JavaEntity): The initializer 'new ArrayList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (unit AccountMapper.xml, artifact XML): <cache> switches on the second-level cache of the mapper's namespace, which is how results are kept rather than what they are; the intermediate representation does not carry it and it was dropped.",
    "Loss (unit CategoryMapper.xml, artifact XML): <cache> switches on the second-level cache of the mapper's namespace, which is how results are kept rather than what they are; the intermediate representation does not carry it and it was dropped.",
    "Loss (unit ItemMapper.xml, artifact XML): <cache> switches on the second-level cache of the mapper's namespace, which is how results are kept rather than what they are; the intermediate representation does not carry it and it was dropped.",
    "Loss (unit LineItemMapper.xml, artifact XML): <cache> switches on the second-level cache of the mapper's namespace, which is how results are kept rather than what they are; the intermediate representation does not carry it and it was dropped.",
    "Loss (unit OrderMapper.xml, artifact XML): <cache> switches on the second-level cache of the mapper's namespace, which is how results are kept rather than what they are; the intermediate representation does not carry it and it was dropped.",
    "Loss (unit ProductMapper.xml, artifact XML): <cache> switches on the second-level cache of the mapper's namespace, which is how results are kept rather than what they are; the intermediate representation does not carry it and it was dropped.",
    "Loss (unit SequenceMapper.xml, artifact XML): <cache> switches on the second-level cache of the mapper's namespace, which is how results are kept rather than what they are; the intermediate representation does not carry it and it was dropped.",
    "Incompleteness: No database connection is configured, so the catalog cannot supply the facts the target could express; missing facts fall back to conventions (decision 015).",
    "Incompleteness (Item.product, artifact CSharpEntity): 'Product' has no key, and EF Core maps no relationship without the key of its principal: over this navigation it would refuse the model, ignore the navigation or invent a foreign key column. The navigation is written [NotMapped]; the key, and with it the navigation, is what the catalog supplies (decisions 015 and 177).",
    "Incompleteness (LineItem.item, artifact CSharpEntity): 'Item' has no key, and EF Core maps no relationship without the key of its principal: over this navigation it would refuse the model, ignore the navigation or invent a foreign key column. The navigation is written [NotMapped]; the key, and with it the navigation, is what the catalog supplies (decisions 015 and 177).",
    "Incompleteness (Order.lineItems, artifact CSharpEntity): 'LineItem' has no key, and EF Core maps no relationship without the key of its principal: over this navigation it would refuse the model, ignore the navigation or invent a foreign key column. The navigation is written [NotMapped]; the key, and with it the navigation, is what the catalog supplies (decisions 015 and 177).",
    "Convention (Account, unit AccountMapper.xml): The source maps the entity to no table; it was mapped to '{{schema}}.ACCOUNT', the table its queries name and the naming rule pairs with the entity (decisions 050 and 264).",
    "Convention (Category, unit CategoryMapper.xml): The source maps the entity to no table; it was mapped to '{{schema}}.CATEGORY', the table its queries name and the naming rule pairs with the entity (decisions 050 and 264).",
    "Convention (Item, unit ItemMapper.xml): The source maps the entity to no table; it was mapped to '{{schema}}.ITEM', the table its queries name and the naming rule pairs with the entity (decisions 050 and 264).",
    "Convention (LineItem, unit LineItemMapper.xml): The source maps the entity to no table; it was mapped to '{{schema}}.LINEITEM', the table its queries name and the naming rule pairs with the entity (decisions 050 and 264).",
    "Convention (Order, unit OrderMapper.xml): The source maps the entity to no table; it was mapped to '{{schema}}.ORDERS', the table its queries name and the naming rule pairs with the entity (decisions 050 and 264).",
    "Convention (Product, unit ItemMapper.xml): The source maps the entity to no table; it was mapped to '{{schema}}.PRODUCT', the table its queries name and the naming rule pairs with the entity (decisions 050 and 264).",
    "Convention (Sequence, unit SequenceMapper.xml): The source maps the entity to no table; it was mapped to '{{schema}}.SEQUENCE', the table its queries name and the naming rule pairs with the entity (decisions 050 and 264).",
    "Loss (query getAccountByUsername, unit AccountMapper.xml, artifact XML): The statement states resultType=\"Account\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Failure (query getAccountByUsername, unit AccountMapper.xml, artifact CSharpQuery): The column 'USERNAME' of the result is typed by nothing the mapping states, so the row SqlQuery materializes into cannot declare it; no artifact was generated.",
    "Loss (query getAccountByUsernameAndPassword, unit AccountMapper.xml, artifact XML): The statement states resultType=\"Account\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Incompleteness (query getAccountByUsernameAndPassword, unit AccountMapper.xml): No database connection is configured, so the catalog cannot say which entity of the conversion the table '{{schema}}.SIGNON' is; the source states no mapping for it, and a parameter compared with one of its columns cannot be typed (decision 105).",
    "Failure (query getAccountByUsernameAndPassword, unit AccountMapper.xml, artifact CSharpQuery): The column 'USERNAME' of the result is typed by nothing the mapping states, so the row SqlQuery materializes into cannot declare it; no artifact was generated.",
    "Loss (query getCategory, unit CategoryMapper.xml, artifact XML): The statement states resultType=\"Category\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Loss (query getCategoryList, unit CategoryMapper.xml, artifact XML): The statement states resultType=\"Category\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Loss (query getItemListByProduct, unit ItemMapper.xml, artifact XML): The statement states resultType=\"Item\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Loss (query getItemListByProduct, unit ItemMapper.xml, artifact XML): The alias \"product.productId\" tells MyBatis to map the column into the nested property 'product.productId' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Loss (query getItemListByProduct, unit ItemMapper.xml, artifact XML): The alias \"product.name\" tells MyBatis to map the column into the nested property 'product.name' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Loss (query getItemListByProduct, unit ItemMapper.xml, artifact XML): The alias \"product.description\" tells MyBatis to map the column into the nested property 'product.description' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Loss (query getItemListByProduct, unit ItemMapper.xml, artifact XML): The alias \"product.categoryId\" tells MyBatis to map the column into the nested property 'product.categoryId' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Failure (query getItemListByProduct, unit ItemMapper.xml, artifact CSharpQuery): The column 'supplierId' of the result is typed by nothing the mapping states, so the row SqlQuery materializes into cannot declare it; no artifact was generated.",
    "Loss (query getItem, unit ItemMapper.xml, artifact XML): The statement states resultType=\"Item\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Loss (query getItem, unit ItemMapper.xml, artifact XML): The alias \"product.productId\" tells MyBatis to map the column into the nested property 'product.productId' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Loss (query getItem, unit ItemMapper.xml, artifact XML): The alias \"product.name\" tells MyBatis to map the column into the nested property 'product.name' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Loss (query getItem, unit ItemMapper.xml, artifact XML): The alias \"product.description\" tells MyBatis to map the column into the nested property 'product.description' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Loss (query getItem, unit ItemMapper.xml, artifact XML): The alias \"product.categoryId\" tells MyBatis to map the column into the nested property 'product.categoryId' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Failure (query getItem, unit ItemMapper.xml, artifact CSharpQuery): The column 'supplierId' of the result is typed by nothing the mapping states, so the row SqlQuery materializes into cannot declare it; no artifact was generated.",
    "Loss (query getInventoryQuantity, unit ItemMapper.xml, artifact XML): The statement states resultType=\"int\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Failure (query getInventoryQuantity, unit ItemMapper.xml, artifact CSharpQuery): The column 'value' of the result is typed by nothing the mapping states, so the row SqlQuery materializes into cannot declare it; no artifact was generated.",
    "Loss (query getLineItemsByOrderId, unit LineItemMapper.xml, artifact XML): The statement states resultType=\"LineItem\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Loss (query getOrder, unit OrderMapper.xml, artifact XML): The statement states resultType=\"Order\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Incompleteness (query getOrder, unit OrderMapper.xml): No database connection is configured, so the catalog cannot say which entity of the conversion the table '{{schema}}.ORDERS' is; the source states no mapping for it, and a parameter compared with one of its columns cannot be typed (decision 105).",
    "Failure (query getOrder, unit OrderMapper.xml, artifact CSharpQuery): The column 'billAddress1' of the result is typed by nothing the mapping states, so the row SqlQuery materializes into cannot declare it; no artifact was generated.",
    "Loss (query getOrdersByUsername, unit OrderMapper.xml, artifact XML): The statement states resultType=\"Order\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Failure (query getOrdersByUsername, unit OrderMapper.xml, artifact CSharpQuery): The column 'billAddress1' of the result is typed by nothing the mapping states, so the row SqlQuery materializes into cannot declare it; no artifact was generated.",
    "Loss (query getProduct, unit ProductMapper.xml, artifact XML): The statement states resultType=\"Product\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Loss (query getProductListByCategory, unit ProductMapper.xml, artifact XML): The statement states resultType=\"Product\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Loss (query searchProductList, unit ProductMapper.xml, artifact XML): The statement states resultType=\"Product\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Loss (query getSequence, unit SequenceMapper.xml, artifact XML): The statement states resultType=\"Sequence\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table."
  ]
}
```
