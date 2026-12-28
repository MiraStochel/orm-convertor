FILE: Account.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("account", Schema = "{{schema}}")]
[Keyless]
public class Account
{
    public string? username { get; set; }

    public string? password { get; set; }

    [Required]
    [Column(TypeName="varchar")]
    [MaxLength(80)]
    public string? email { get; set; }

    [Required]
    [Column("firstname", TypeName="varchar")]
    [MaxLength(80)]
    public string? firstName { get; set; }

    [Required]
    [Column("lastname", TypeName="varchar")]
    [MaxLength(80)]
    public string? lastName { get; set; }

    [Column(TypeName="varchar")]
    [MaxLength(2)]
    public string? status { get; set; }

    [Required]
    [Column("ADDR1", TypeName="varchar")]
    [MaxLength(80)]
    public string? address1 { get; set; }

    [Column("ADDR2", TypeName="varchar")]
    [MaxLength(40)]
    public string? address2 { get; set; }

    [Required]
    [Column(TypeName="varchar")]
    [MaxLength(80)]
    public string? city { get; set; }

    [Required]
    [Column(TypeName="varchar")]
    [MaxLength(80)]
    public string? state { get; set; }

    [Required]
    [Column(TypeName="varchar")]
    [MaxLength(20)]
    public string? zip { get; set; }

    [Required]
    [Column(TypeName="varchar")]
    [MaxLength(20)]
    public string? country { get; set; }

    [Required]
    [Column(TypeName="varchar")]
    [MaxLength(80)]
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

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("category", Schema = "{{schema}}")]
public class Category
{
    [Key]
    [Column("CATID", TypeName="varchar")]
    [MaxLength(10)]
    public string categoryId { get; set; }

    [Column(TypeName="varchar")]
    [MaxLength(80)]
    public string? name { get; set; }

    [Column("DESCN", TypeName="varchar")]
    [MaxLength(255)]
    public string? description { get; set; }

}
```

FILE: Item.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("item", Schema = "{{schema}}")]
public class Item
{
    [Key]
    [Column("itemid", TypeName="varchar")]
    [MaxLength(10)]
    public string itemId { get; set; }

    [Column("listprice", TypeName="decimal")]
    [Precision(10, 2)]
    public decimal? listPrice { get; set; }

    [Column("unitcost", TypeName="decimal")]
    [Precision(10, 2)]
    public decimal? unitCost { get; set; }

    public required int supplierId { get; set; }

    [Column(TypeName="varchar")]
    [MaxLength(2)]
    public string? status { get; set; }

    public string? attribute1 { get; set; }

    public string? attribute2 { get; set; }

    public string? attribute3 { get; set; }

    public string? attribute4 { get; set; }

    public string? attribute5 { get; set; }

    public required int quantity { get; set; }

    [Column("productid")]
    public string? productproductId { get; set; }

    [ForeignKey("productproductId")]
    public Product? product { get; set; }

}
```

FILE: LineItem.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("lineitem", Schema = "{{schema}}")]
[PrimaryKey(nameof(orderId), nameof(lineNumber))]
public class LineItem
{
    [Column("orderid", TypeName="int")]
    public required int orderId { get; set; }

    [Column("LINENUM", TypeName="int")]
    public required int lineNumber { get; set; }

    [Column(TypeName="int")]
    public required int quantity { get; set; }

    [Required]
    [Column("itemid", TypeName="varchar")]
    [MaxLength(10)]
    public string? itemId { get; set; }

    [Required]
    [Column("unitprice", TypeName="decimal")]
    [Precision(10, 2)]
    public decimal? unitPrice { get; set; }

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

[Table("orders", Schema = "{{schema}}")]
public class Order
{
    [Key]
    [Column("orderid", TypeName="int")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required int orderId { get; set; }

    public string? username { get; set; }

    [Required]
    [Column("orderdate", TypeName="date")]
    public DateTime? orderDate { get; set; }

    public string? shipAddress1 { get; set; }

    public string? shipAddress2 { get; set; }

    [Required]
    [Column("shipcity", TypeName="varchar")]
    [MaxLength(80)]
    public string? shipCity { get; set; }

    [Required]
    [Column("shipstate", TypeName="varchar")]
    [MaxLength(80)]
    public string? shipState { get; set; }

    [Required]
    [Column("shipzip", TypeName="varchar")]
    [MaxLength(20)]
    public string? shipZip { get; set; }

    [Required]
    [Column("shipcountry", TypeName="varchar")]
    [MaxLength(20)]
    public string? shipCountry { get; set; }

    public string? billAddress1 { get; set; }

    public string? billAddress2 { get; set; }

    [Required]
    [Column("billcity", TypeName="varchar")]
    [MaxLength(80)]
    public string? billCity { get; set; }

    [Required]
    [Column("billstate", TypeName="varchar")]
    [MaxLength(80)]
    public string? billState { get; set; }

    [Required]
    [Column("billzip", TypeName="varchar")]
    [MaxLength(20)]
    public string? billZip { get; set; }

    [Required]
    [Column("billcountry", TypeName="varchar")]
    [MaxLength(20)]
    public string? billCountry { get; set; }

    [Required]
    [Column(TypeName="varchar")]
    [MaxLength(80)]
    public string? courier { get; set; }

    [Required]
    [Column("totalprice", TypeName="decimal")]
    [Precision(10, 2)]
    public decimal? totalPrice { get; set; }

    [Required]
    [Column("billtofirstname", TypeName="varchar")]
    [MaxLength(80)]
    public string? billToFirstName { get; set; }

    [Required]
    [Column("billtolastname", TypeName="varchar")]
    [MaxLength(80)]
    public string? billToLastName { get; set; }

    [Required]
    [Column("shiptofirstname", TypeName="varchar")]
    [MaxLength(80)]
    public string? shipToFirstName { get; set; }

    [Required]
    [Column("shiptolastname", TypeName="varchar")]
    [MaxLength(80)]
    public string? shipToLastName { get; set; }

    [Required]
    [Column("creditcard", TypeName="varchar")]
    [MaxLength(80)]
    public string? creditCard { get; set; }

    public string? expiryDate { get; set; }

    [Required]
    [Column("cardtype", TypeName="varchar")]
    [MaxLength(80)]
    public string? cardType { get; set; }

    [Required]
    [Column(TypeName="varchar")]
    [MaxLength(80)]
    public string? locale { get; set; }

    public string? status { get; set; }

    public List<LineItem>? lineItems { get; set; }

}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("product", Schema = "{{schema}}")]
public class Product
{
    [Key]
    [Column("productid", TypeName="varchar")]
    [MaxLength(10)]
    public string productId { get; set; }

    [Required]
    [Column("CATEGORY", TypeName="varchar")]
    [MaxLength(10)]
    public string? categoryId { get; set; }

    [Column(TypeName="varchar")]
    [MaxLength(80)]
    public string? name { get; set; }

    [Column("DESCN", TypeName="varchar")]
    [MaxLength(255)]
    public string? description { get; set; }

}
```

FILE: Sequence.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("sequence", Schema = "{{schema}}")]
public class Sequence
{
    [Key]
    [Column(TypeName="varchar")]
    [MaxLength(30)]
    public string name { get; set; }

    [Column("nextid", TypeName="int")]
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
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Loss (Order.lineItems, unit Order.java, artifact JavaEntity): The initializer 'new ArrayList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (unit AccountMapper.xml, artifact XML): <cache> switches on the second-level cache of the mapper's namespace, which is how results are kept rather than what they are; the intermediate representation does not carry it and it was dropped.",
    "Loss (unit CategoryMapper.xml, artifact XML): <cache> switches on the second-level cache of the mapper's namespace, which is how results are kept rather than what they are; the intermediate representation does not carry it and it was dropped.",
    "Loss (unit ItemMapper.xml, artifact XML): <cache> switches on the second-level cache of the mapper's namespace, which is how results are kept rather than what they are; the intermediate representation does not carry it and it was dropped.",
    "Loss (unit LineItemMapper.xml, artifact XML): <cache> switches on the second-level cache of the mapper's namespace, which is how results are kept rather than what they are; the intermediate representation does not carry it and it was dropped.",
    "Loss (unit OrderMapper.xml, artifact XML): <cache> switches on the second-level cache of the mapper's namespace, which is how results are kept rather than what they are; the intermediate representation does not carry it and it was dropped.",
    "Loss (unit ProductMapper.xml, artifact XML): <cache> switches on the second-level cache of the mapper's namespace, which is how results are kept rather than what they are; the intermediate representation does not carry it and it was dropped.",
    "Loss (unit SequenceMapper.xml, artifact XML): <cache> switches on the second-level cache of the mapper's namespace, which is how results are kept rather than what they are; the intermediate representation does not carry it and it was dropped.",
    "Supplied (Account): Table name 'account' supplied by the database catalog.",
    "Supplied (Account): Schema '{{schema}}' supplied by the database catalog.",
    "Incompleteness (Account.username): No column of '{{schema}}.account' matches the property; the catalog cannot complete its mapping facts.",
    "Incompleteness (Account.password): No column of '{{schema}}.account' matches the property; the catalog cannot complete its mapping facts.",
    "Supplied (Account.email): Database type VarChar supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.email): Length 80 supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.email): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.firstName): Column name 'firstname' supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.firstName): Database type VarChar supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.firstName): Length 80 supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.firstName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.lastName): Column name 'lastname' supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.lastName): Database type VarChar supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.lastName): Length 80 supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.lastName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.status): Database type VarChar supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.status): Length 2 supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.status): Nullability (NULL) supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.address1): Database type VarChar supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.address1): Length 80 supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.address1): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.address2): Database type VarChar supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.address2): Length 40 supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.address2): Nullability (NULL) supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.city): Database type VarChar supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.city): Length 80 supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.city): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.state): Database type VarChar supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.state): Length 80 supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.state): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.zip): Database type VarChar supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.zip): Length 20 supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.zip): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.country): Database type VarChar supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.country): Length 20 supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.country): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.phone): Database type VarChar supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.phone): Length 80 supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.phone): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.account'.",
    "Incompleteness (Account.favouriteCategoryId): No column of '{{schema}}.account' matches the property; the catalog cannot complete its mapping facts.",
    "Incompleteness (Account.languagePreference): No column of '{{schema}}.account' matches the property; the catalog cannot complete its mapping facts.",
    "Incompleteness (Account.listOption): No column of '{{schema}}.account' matches the property; the catalog cannot complete its mapping facts.",
    "Incompleteness (Account.bannerOption): No column of '{{schema}}.account' matches the property; the catalog cannot complete its mapping facts.",
    "Incompleteness (Account.bannerName): No column of '{{schema}}.account' matches the property; the catalog cannot complete its mapping facts.",
    "Incompleteness (Account): The catalog states the primary key (userid) of '{{schema}}.account', but no property matches the key column 'userid'; the key is not supplied.",
    "Supplied (Category): Table name 'category' supplied by the database catalog.",
    "Supplied (Category): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Category.categoryId): Database type VarChar supplied by the database catalog from '{{schema}}.category'.",
    "Supplied (Category.categoryId): Length 10 supplied by the database catalog from '{{schema}}.category'.",
    "Supplied (Category.categoryId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.category'.",
    "Supplied (Category.name): Database type VarChar supplied by the database catalog from '{{schema}}.category'.",
    "Supplied (Category.name): Length 80 supplied by the database catalog from '{{schema}}.category'.",
    "Supplied (Category.name): Nullability (NULL) supplied by the database catalog from '{{schema}}.category'.",
    "Supplied (Category.description): Database type VarChar supplied by the database catalog from '{{schema}}.category'.",
    "Supplied (Category.description): Length 255 supplied by the database catalog from '{{schema}}.category'.",
    "Supplied (Category.description): Nullability (NULL) supplied by the database catalog from '{{schema}}.category'.",
    "Supplied (Category): Primary key (catid) supplied by the database catalog from '{{schema}}.category'.",
    "Supplied (Item): Table name 'item' supplied by the database catalog.",
    "Supplied (Item): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Item.itemId): Column name 'itemid' supplied by the database catalog from '{{schema}}.item'.",
    "Supplied (Item.itemId): Database type VarChar supplied by the database catalog from '{{schema}}.item'.",
    "Supplied (Item.itemId): Length 10 supplied by the database catalog from '{{schema}}.item'.",
    "Supplied (Item.itemId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.item'.",
    "Supplied (Item.listPrice): Column name 'listprice' supplied by the database catalog from '{{schema}}.item'.",
    "Supplied (Item.listPrice): Database type Decimal supplied by the database catalog from '{{schema}}.item'.",
    "Supplied (Item.listPrice): Precision and scale (10, 2) supplied by the database catalog from '{{schema}}.item'.",
    "Supplied (Item.listPrice): Nullability (NULL) supplied by the database catalog from '{{schema}}.item'.",
    "Supplied (Item.unitCost): Column name 'unitcost' supplied by the database catalog from '{{schema}}.item'.",
    "Supplied (Item.unitCost): Database type Decimal supplied by the database catalog from '{{schema}}.item'.",
    "Supplied (Item.unitCost): Precision and scale (10, 2) supplied by the database catalog from '{{schema}}.item'.",
    "Supplied (Item.unitCost): Nullability (NULL) supplied by the database catalog from '{{schema}}.item'.",
    "Incompleteness (Item.supplierId): No column of '{{schema}}.item' matches the property; the catalog cannot complete its mapping facts.",
    "Supplied (Item.status): Database type VarChar supplied by the database catalog from '{{schema}}.item'.",
    "Supplied (Item.status): Length 2 supplied by the database catalog from '{{schema}}.item'.",
    "Supplied (Item.status): Nullability (NULL) supplied by the database catalog from '{{schema}}.item'.",
    "Incompleteness (Item.attribute1): No column of '{{schema}}.item' matches the property; the catalog cannot complete its mapping facts.",
    "Incompleteness (Item.attribute2): No column of '{{schema}}.item' matches the property; the catalog cannot complete its mapping facts.",
    "Incompleteness (Item.attribute3): No column of '{{schema}}.item' matches the property; the catalog cannot complete its mapping facts.",
    "Incompleteness (Item.attribute4): No column of '{{schema}}.item' matches the property; the catalog cannot complete its mapping facts.",
    "Incompleteness (Item.attribute5): No column of '{{schema}}.item' matches the property; the catalog cannot complete its mapping facts.",
    "Incompleteness (Item.quantity): No column of '{{schema}}.item' matches the property; the catalog cannot complete its mapping facts.",
    "Supplied (Item): Primary key (itemid) supplied by the database catalog from '{{schema}}.item'.",
    "Supplied (LineItem): Table name 'lineitem' supplied by the database catalog.",
    "Supplied (LineItem): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (LineItem.orderId): Column name 'orderid' supplied by the database catalog from '{{schema}}.lineitem'.",
    "Supplied (LineItem.orderId): Database type Integer supplied by the database catalog from '{{schema}}.lineitem'.",
    "Supplied (LineItem.orderId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.lineitem'.",
    "Supplied (LineItem.lineNumber): Database type Integer supplied by the database catalog from '{{schema}}.lineitem'.",
    "Supplied (LineItem.lineNumber): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.lineitem'.",
    "Supplied (LineItem.quantity): Database type Integer supplied by the database catalog from '{{schema}}.lineitem'.",
    "Supplied (LineItem.quantity): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.lineitem'.",
    "Supplied (LineItem.itemId): Column name 'itemid' supplied by the database catalog from '{{schema}}.lineitem'.",
    "Supplied (LineItem.itemId): Database type VarChar supplied by the database catalog from '{{schema}}.lineitem'.",
    "Supplied (LineItem.itemId): Length 10 supplied by the database catalog from '{{schema}}.lineitem'.",
    "Supplied (LineItem.itemId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.lineitem'.",
    "Supplied (LineItem.unitPrice): Column name 'unitprice' supplied by the database catalog from '{{schema}}.lineitem'.",
    "Supplied (LineItem.unitPrice): Database type Decimal supplied by the database catalog from '{{schema}}.lineitem'.",
    "Supplied (LineItem.unitPrice): Precision and scale (10, 2) supplied by the database catalog from '{{schema}}.lineitem'.",
    "Supplied (LineItem.unitPrice): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.lineitem'.",
    "Incompleteness (LineItem.total): No column of '{{schema}}.lineitem' matches the property; the catalog cannot complete its mapping facts.",
    "Supplied (LineItem): Primary key (orderid, linenum) supplied by the database catalog from '{{schema}}.lineitem'.",
    "Supplied (Order): Table name 'orders' supplied by the database catalog.",
    "Supplied (Order): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Order.orderId): Column name 'orderid' supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.orderId): Database type Integer supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.orderId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Incompleteness (Order.username): No column of '{{schema}}.orders' matches the property; the catalog cannot complete its mapping facts.",
    "Supplied (Order.orderDate): Column name 'orderdate' supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.orderDate): Database type Date supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.orderDate): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Incompleteness (Order.shipAddress1): No column of '{{schema}}.orders' matches the property; the catalog cannot complete its mapping facts.",
    "Incompleteness (Order.shipAddress2): No column of '{{schema}}.orders' matches the property; the catalog cannot complete its mapping facts.",
    "Supplied (Order.shipCity): Column name 'shipcity' supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipCity): Database type VarChar supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipCity): Length 80 supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipCity): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipState): Column name 'shipstate' supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipState): Database type VarChar supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipState): Length 80 supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipState): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipZip): Column name 'shipzip' supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipZip): Database type VarChar supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipZip): Length 20 supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipZip): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipCountry): Column name 'shipcountry' supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipCountry): Database type VarChar supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipCountry): Length 20 supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipCountry): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Incompleteness (Order.billAddress1): No column of '{{schema}}.orders' matches the property; the catalog cannot complete its mapping facts.",
    "Incompleteness (Order.billAddress2): No column of '{{schema}}.orders' matches the property; the catalog cannot complete its mapping facts.",
    "Supplied (Order.billCity): Column name 'billcity' supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billCity): Database type VarChar supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billCity): Length 80 supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billCity): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billState): Column name 'billstate' supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billState): Database type VarChar supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billState): Length 80 supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billState): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billZip): Column name 'billzip' supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billZip): Database type VarChar supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billZip): Length 20 supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billZip): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billCountry): Column name 'billcountry' supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billCountry): Database type VarChar supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billCountry): Length 20 supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billCountry): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.courier): Database type VarChar supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.courier): Length 80 supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.courier): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.totalPrice): Column name 'totalprice' supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.totalPrice): Database type Decimal supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.totalPrice): Precision and scale (10, 2) supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.totalPrice): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billToFirstName): Column name 'billtofirstname' supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billToFirstName): Database type VarChar supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billToFirstName): Length 80 supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billToFirstName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billToLastName): Column name 'billtolastname' supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billToLastName): Database type VarChar supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billToLastName): Length 80 supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billToLastName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipToFirstName): Column name 'shiptofirstname' supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipToFirstName): Database type VarChar supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipToFirstName): Length 80 supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipToFirstName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipToLastName): Column name 'shiptolastname' supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipToLastName): Database type VarChar supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipToLastName): Length 80 supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipToLastName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.creditCard): Column name 'creditcard' supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.creditCard): Database type VarChar supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.creditCard): Length 80 supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.creditCard): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Incompleteness (Order.expiryDate): No column of '{{schema}}.orders' matches the property; the catalog cannot complete its mapping facts.",
    "Supplied (Order.cardType): Column name 'cardtype' supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.cardType): Database type VarChar supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.cardType): Length 80 supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.cardType): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.locale): Database type VarChar supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.locale): Length 80 supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.locale): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Incompleteness (Order.status): No column of '{{schema}}.orders' matches the property; the catalog cannot complete its mapping facts.",
    "Supplied (Order): Primary key (orderid) supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Product): Table name 'product' supplied by the database catalog.",
    "Supplied (Product): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Product.productId): Column name 'productid' supplied by the database catalog from '{{schema}}.product'.",
    "Supplied (Product.productId): Database type VarChar supplied by the database catalog from '{{schema}}.product'.",
    "Supplied (Product.productId): Length 10 supplied by the database catalog from '{{schema}}.product'.",
    "Supplied (Product.productId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.product'.",
    "Supplied (Product.categoryId): Database type VarChar supplied by the database catalog from '{{schema}}.product'.",
    "Supplied (Product.categoryId): Length 10 supplied by the database catalog from '{{schema}}.product'.",
    "Supplied (Product.categoryId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.product'.",
    "Supplied (Product.name): Database type VarChar supplied by the database catalog from '{{schema}}.product'.",
    "Supplied (Product.name): Length 80 supplied by the database catalog from '{{schema}}.product'.",
    "Supplied (Product.name): Nullability (NULL) supplied by the database catalog from '{{schema}}.product'.",
    "Supplied (Product.description): Database type VarChar supplied by the database catalog from '{{schema}}.product'.",
    "Supplied (Product.description): Length 255 supplied by the database catalog from '{{schema}}.product'.",
    "Supplied (Product.description): Nullability (NULL) supplied by the database catalog from '{{schema}}.product'.",
    "Supplied (Product): Primary key (productid) supplied by the database catalog from '{{schema}}.product'.",
    "Supplied (Sequence): Table name 'sequence' supplied by the database catalog.",
    "Supplied (Sequence): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Sequence.name): Database type VarChar supplied by the database catalog from '{{schema}}.sequence'.",
    "Supplied (Sequence.name): Length 30 supplied by the database catalog from '{{schema}}.sequence'.",
    "Supplied (Sequence.name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.sequence'.",
    "Supplied (Sequence.nextId): Column name 'nextid' supplied by the database catalog from '{{schema}}.sequence'.",
    "Supplied (Sequence.nextId): Database type Integer supplied by the database catalog from '{{schema}}.sequence'.",
    "Supplied (Sequence.nextId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.sequence'.",
    "Supplied (Sequence): Primary key (name) supplied by the database catalog from '{{schema}}.sequence'.",
    "Supplied (Item.product): Foreign key (productid) towards 'Product' supplied by the database catalog (fk_item_1).",
    "Incompleteness (Product): The catalog states the foreign key fk_product_1 towards 'Category', but the entity has no navigation property of that type; the relation is not generated.",
    "Loss (Category.categoryId, artifact CSharpEntity): The source declares the key part as nullable; an identifier cannot be nullable in the target, so the property is emitted without the language nullability.",
    "Loss (Item.itemId, artifact CSharpEntity): The source declares the key part as nullable; an identifier cannot be nullable in the target, so the property is emitted without the language nullability.",
    "Loss (Product.productId, artifact CSharpEntity): The source declares the key part as nullable; an identifier cannot be nullable in the target, so the property is emitted without the language nullability.",
    "Loss (Sequence.name, artifact CSharpEntity): The source declares the key part as nullable; an identifier cannot be nullable in the target, so the property is emitted without the language nullability.",
    "Loss (query getAccountByUsername, unit AccountMapper.xml, artifact XML): The statement states resultType=\"Account\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Failure (query getAccountByUsername, unit AccountMapper.xml, artifact CSharpQuery): The column 'USERNAME' of the result is typed by nothing the mapping states, so the row SqlQuery materializes into cannot declare it; no artifact was generated.",
    "Loss (query getAccountByUsernameAndPassword, unit AccountMapper.xml, artifact XML): The statement states resultType=\"Account\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Incompleteness (query getAccountByUsernameAndPassword, unit AccountMapper.xml): No entity of the conversion is named so that the naming rule would put it in the table '{{schema}}.SIGNON', so the catalog was not asked about it; the source states no mapping for the table, and a parameter compared with one of its columns cannot be typed (decisions 050 and 105).",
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
