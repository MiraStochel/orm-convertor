FILE: Account.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("account", Schema = "{{schema}}")]
public class Account
{
    [Key]
    [Column("userid", TypeName="varchar")]
    [MaxLength(80)]
    public string username { get; set; } = null!;

    [NotMapped]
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

    [NotMapped]
    public string? favouriteCategoryId { get; set; }

    [NotMapped]
    public string? languagePreference { get; set; }

    [NotMapped]
    public required bool listOption { get; set; }

    [NotMapped]
    public required bool bannerOption { get; set; }

    [NotMapped]
    public string? bannerName { get; set; }

}
```

FILE: Signon.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("signon", Schema = "{{schema}}")]
public class Signon
{
    [Key]
    [Column("username", TypeName="varchar")]
    [MaxLength(25)]
    public string username { get; set; } = null!;

    [Required]
    [Column("password", TypeName="varchar")]
    [MaxLength(25)]
    public string password { get; set; } = null!;

}
```

FILE: Profile.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("profile", Schema = "{{schema}}")]
public class Profile
{
    [Key]
    [Column("userid", TypeName="varchar")]
    [MaxLength(80)]
    public string userid { get; set; } = null!;

    [Required]
    [Column("langpref", TypeName="varchar")]
    [MaxLength(80)]
    public string langpref { get; set; } = null!;

    [Column("favcategory", TypeName="varchar")]
    [MaxLength(30)]
    public string? favcategory { get; set; }

    [Column("mylistopt", TypeName="int")]
    public int? mylistopt { get; set; }

    [Column("banneropt", TypeName="int")]
    public int? banneropt { get; set; }

}
```

FILE: BannerData.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("bannerdata", Schema = "{{schema}}")]
public class BannerData
{
    [Key]
    [Column("favcategory", TypeName="varchar")]
    [MaxLength(80)]
    public string favcategory { get; set; } = null!;

    [Column("bannername", TypeName="varchar")]
    [MaxLength(255)]
    public string? bannername { get; set; }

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

    [Column("supplier", TypeName="int")]
    public int? supplierId { get; set; }

    [Column(TypeName="varchar")]
    [MaxLength(2)]
    public string? status { get; set; }

    [Column("attr1", TypeName="varchar")]
    [MaxLength(80)]
    public string? attribute1 { get; set; }

    [Column("attr2", TypeName="varchar")]
    [MaxLength(80)]
    public string? attribute2 { get; set; }

    [Column("attr3", TypeName="varchar")]
    [MaxLength(80)]
    public string? attribute3 { get; set; }

    [Column("attr4", TypeName="varchar")]
    [MaxLength(80)]
    public string? attribute4 { get; set; }

    [Column("attr5", TypeName="varchar")]
    [MaxLength(80)]
    public string? attribute5 { get; set; }

    [NotMapped]
    public required int quantity { get; set; }

    [Required]
    [Column("productid", TypeName="varchar")]
    [MaxLength(10)]
    public string? productproductId { get; set; }

    [ForeignKey("productproductId")]
    public Product? product { get; set; }

}
```

FILE: Inventory.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("inventory", Schema = "{{schema}}")]
public class Inventory
{
    [Key]
    [Column("itemid", TypeName="varchar")]
    [MaxLength(10)]
    public string itemId { get; set; } = null!;

    [Column("qty", TypeName="int")]
    public int quantity { get; set; }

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

    [NotMapped]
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

    [Required]
    [Column("userid", TypeName="varchar")]
    [MaxLength(80)]
    public string? username { get; set; }

    [Required]
    [Column("orderdate", TypeName="date")]
    public DateTime? orderDate { get; set; }

    [Required]
    [Column("shipaddr1", TypeName="varchar")]
    [MaxLength(80)]
    public string? shipAddress1 { get; set; }

    [Column("shipaddr2", TypeName="varchar")]
    [MaxLength(80)]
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

    [Required]
    [Column("billaddr1", TypeName="varchar")]
    [MaxLength(80)]
    public string? billAddress1 { get; set; }

    [Column("billaddr2", TypeName="varchar")]
    [MaxLength(80)]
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

    [Required]
    [Column("exprdate", TypeName="varchar")]
    [MaxLength(7)]
    public string? expiryDate { get; set; }

    [Required]
    [Column("cardtype", TypeName="varchar")]
    [MaxLength(80)]
    public string? cardType { get; set; }

    [Required]
    [Column(TypeName="varchar")]
    [MaxLength(80)]
    public string? locale { get; set; }

    [NotMapped]
    public string? status { get; set; }

    public List<LineItem>? lineItems { get; set; }

}
```

FILE: OrderStatus.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("orderstatus", Schema = "{{schema}}")]
[PrimaryKey(nameof(orderId), nameof(lineNumber))]
public class OrderStatus
{
    [Column("orderid", TypeName="int")]
    public int orderId { get; set; }

    [Column("linenum", TypeName="int")]
    public int lineNumber { get; set; }

    [Column("timestamp", TypeName="date")]
    public DateTime timestamp { get; set; }

    [Required]
    [Column("status", TypeName="varchar")]
    [MaxLength(2)]
    public string status { get; set; } = null!;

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

FILE: GetAccountByUsernameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameQuery
{
    public static IQueryable<Account> GetAccountByUsername(DbContext ctx, string username)
    {
        return from a in ctx.Set<Account>()
               join s in ctx.Set<Signon>() on a.username equals s.username
               join p in ctx.Set<Profile>() on a.username equals p.userid
               join b in ctx.Set<BannerData>() on p.favcategory equals b.favcategory
               where a.username == username
               select new Account
               {
                   username = s.username,
                   email = a.email,
                   firstName = a.firstName,
                   lastName = a.lastName,
                   status = a.status,
                   address1 = a.address1,
                   address2 = a.address2,
                   city = a.city,
                   state = a.state,
                   zip = a.zip,
                   country = a.country,
                   phone = a.phone,
                   languagePreference = p.langpref,
                   favouriteCategoryId = p.favcategory,
                   listOption = p.mylistopt != null && p.mylistopt != 0,
                   bannerOption = p.banneropt != null && p.banneropt != 0,
                   bannerName = b.bannername
               };
    }
}
```

FILE: GetAccountByUsernameAndPasswordQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static IQueryable<Account> GetAccountByUsernameAndPassword(DbContext ctx, string username, string password)
    {
        return from a in ctx.Set<Account>()
               join s in ctx.Set<Signon>() on a.username equals s.username
               join p in ctx.Set<Profile>() on a.username equals p.userid
               join b in ctx.Set<BannerData>() on p.favcategory equals b.favcategory
               where a.username == username && s.password == password
               select new Account
               {
                   username = s.username,
                   email = a.email,
                   firstName = a.firstName,
                   lastName = a.lastName,
                   status = a.status,
                   address1 = a.address1,
                   address2 = a.address2,
                   city = a.city,
                   state = a.state,
                   zip = a.zip,
                   country = a.country,
                   phone = a.phone,
                   languagePreference = p.langpref,
                   favouriteCategoryId = p.favcategory,
                   listOption = p.mylistopt != null && p.mylistopt != 0,
                   bannerOption = p.banneropt != null && p.banneropt != 0,
                   bannerName = b.bannername
               };
    }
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
public static IQueryable<Category> GetCategory(DbContext ctx, string categoryId)
{
    return ctx.Set<Category>()
        .Where(CATEGORY => CATEGORY.categoryId == categoryId)
        .Select(CATEGORY => new Category { categoryId = CATEGORY.categoryId.Trim(), name = CATEGORY.name, description = CATEGORY.description });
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
public static IQueryable<Category> GetCategoryList(DbContext ctx)
{
    return ctx.Set<Category>()
        .Select(CATEGORY => new Category { categoryId = CATEGORY.categoryId.Trim(), name = CATEGORY.name, description = CATEGORY.description });
}
}
```

FILE: GetItemListByProductQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    public static IQueryable<Item> GetItemListByProduct(DbContext ctx, string productId)
    {
        return from i in ctx.Set<Item>()
               join p in ctx.Set<Product>() on i.productproductId equals p.productId
               where i.productproductId == productId
               select new Item
               {
                   itemId = i.itemId.Trim(),
                   listPrice = i.listPrice,
                   unitCost = i.unitCost,
                   supplierId = i.supplierId ?? 0,
                   productproductId = i.productproductId,
                   product = new Product
                   {
                       productId = p.productId.Trim(),
                       name = p.name,
                       description = p.description,
                       categoryId = p.categoryId
                   },
                   status = i.status,
                   attribute1 = i.attribute1,
                   attribute2 = i.attribute2,
                   attribute3 = i.attribute3,
                   attribute4 = i.attribute4,
                   attribute5 = i.attribute5,
                   quantity = 0
               };
    }
}
```

FILE: GetItemQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    public static IQueryable<Item> GetItem(DbContext ctx, string itemId)
    {
        return from i in ctx.Set<Item>()
               join v in ctx.Set<Inventory>() on i.itemId equals v.itemId
               join p in ctx.Set<Product>() on i.productproductId equals p.productId
               where i.itemId == itemId
               select new Item
               {
                   itemId = i.itemId.Trim(),
                   listPrice = i.listPrice,
                   unitCost = i.unitCost,
                   supplierId = i.supplierId ?? 0,
                   productproductId = i.productproductId,
                   product = new Product
                   {
                       productId = p.productId.Trim(),
                       name = p.name,
                       description = p.description,
                       categoryId = p.categoryId
                   },
                   status = i.status,
                   attribute1 = i.attribute1,
                   attribute2 = i.attribute2,
                   attribute3 = i.attribute3,
                   attribute4 = i.attribute4,
                   attribute5 = i.attribute5,
                   quantity = v.quantity
               };
    }
}
```

FILE: GetInventoryQuantityQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    public static IQueryable GetInventoryQuantity(DbContext ctx, string itemId)
    {
        return ctx.Set<Inventory>()
            .Where(v => v.itemId == itemId)
            .Select(v => new { value = v.quantity });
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
public static IQueryable<LineItem> GetLineItemsByOrderId(DbContext ctx, int orderId)
{
    return ctx.Set<LineItem>()
        .Where(LINEITEM => LINEITEM.orderId == orderId);
}
}
```

FILE: GetOrderQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    public static IQueryable<Order> GetOrder(DbContext ctx, int orderId)
    {
        return from o in ctx.Set<Order>()
               join s in ctx.Set<OrderStatus>() on o.orderId equals s.orderId
               where o.orderId == orderId
               select new Order
               {
                   billAddress1 = o.billAddress1,
                   billAddress2 = o.billAddress2,
                   billCity = o.billCity,
                   billCountry = o.billCountry,
                   billState = o.billState,
                   billToFirstName = o.billToFirstName,
                   billToLastName = o.billToLastName,
                   billZip = o.billZip,
                   shipAddress1 = o.shipAddress1,
                   shipAddress2 = o.shipAddress2,
                   shipCity = o.shipCity,
                   shipCountry = o.shipCountry,
                   shipState = o.shipState,
                   shipToFirstName = o.shipToFirstName,
                   shipToLastName = o.shipToLastName,
                   shipZip = o.shipZip,
                   cardType = o.cardType,
                   courier = o.courier,
                   creditCard = o.creditCard,
                   expiryDate = o.expiryDate,
                   locale = o.locale,
                   orderDate = o.orderDate,
                   orderId = o.orderId,
                   totalPrice = o.totalPrice,
                   username = o.username,
                   status = s.status
               };
    }
}
```

FILE: GetOrdersByUsernameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    public static IQueryable<Order> GetOrdersByUsername(DbContext ctx, string username)
    {
        return from o in ctx.Set<Order>()
               join s in ctx.Set<OrderStatus>() on o.orderId equals s.orderId
               where o.username == username
               orderby o.orderDate
               select new Order
               {
                   billAddress1 = o.billAddress1,
                   billAddress2 = o.billAddress2,
                   billCity = o.billCity,
                   billCountry = o.billCountry,
                   billState = o.billState,
                   billToFirstName = o.billToFirstName,
                   billToLastName = o.billToLastName,
                   billZip = o.billZip,
                   shipAddress1 = o.shipAddress1,
                   shipAddress2 = o.shipAddress2,
                   shipCity = o.shipCity,
                   shipCountry = o.shipCountry,
                   shipState = o.shipState,
                   shipToFirstName = o.shipToFirstName,
                   shipToLastName = o.shipToLastName,
                   shipZip = o.shipZip,
                   cardType = o.cardType,
                   courier = o.courier,
                   creditCard = o.creditCard,
                   expiryDate = o.expiryDate,
                   locale = o.locale,
                   orderDate = o.orderDate,
                   orderId = o.orderId,
                   totalPrice = o.totalPrice,
                   username = o.username,
                   status = s.status
               };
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
public static IQueryable<Product> GetProduct(DbContext ctx, string productId)
{
    return ctx.Set<Product>()
        .Where(PRODUCT => PRODUCT.productId == productId)
        .Select(PRODUCT => new Product { productId = PRODUCT.productId.Trim(), name = PRODUCT.name, description = PRODUCT.description, categoryId = PRODUCT.categoryId });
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
public static IQueryable<Product> GetProductListByCategory(DbContext ctx, string categoryId)
{
    return ctx.Set<Product>()
        .Where(PRODUCT => PRODUCT.categoryId == categoryId)
        .Select(PRODUCT => new Product { productId = PRODUCT.productId.Trim(), name = PRODUCT.name, description = PRODUCT.description, categoryId = PRODUCT.categoryId });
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
public static IQueryable<Product> SearchProductList(DbContext ctx, string keywords)
{
    return ctx.Set<Product>()
        .Where(PRODUCT => EF.Functions.Like(PRODUCT.name!.ToLower(), keywords))
        .Select(PRODUCT => new Product { productId = PRODUCT.productId.Trim(), name = PRODUCT.name, description = PRODUCT.description, categoryId = PRODUCT.categoryId });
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
public static IQueryable<Sequence> GetSequence(DbContext ctx, string name)
{
    return ctx.Set<Sequence>()
        .Where(SEQUENCE => SEQUENCE.name == name);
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
    "The interface supplied the user's e-mail address; it was ignored.",
    "The interface supplied a description of the environment (working directory, operating system, shell, date, model name); only the model name was used, for this report.",
    "The message itself supplied the translation of a rule-based program (tool 2.5.1) and its records; this answer completes that translation."
  ],
  "assumptions": [
    "Nothing was compiled or run for this answer; the code was written from the input and from knowledge of the two frameworks.",
    "Signon, Profile, BannerData, Inventory and OrderStatus are new entity classes. The source has no class for these tables, but its queries join them. The table supplier is read by no query and has no class in the input, so it is not mapped.",
    "Account: username is mapped to the key column userid. password, favouriteCategoryId, languagePreference, listOption, bannerOption and bannerName are no columns of the table account and are marked [NotMapped]; the queries fill all of them except password.",
    "GetAccountByUsername, GetAccountByUsernameAndPassword: username is read from SIGNON.USERNAME, as in the source. password stays null, because the source does not select it.",
    "GetAccountByUsername, GetAccountByUsernameAndPassword: mylistopt and banneropt are int columns read into boolean properties. A value other than 0 is taken as true; 0 and NULL are taken as false, because MyBatis leaves a primitive property at its default on NULL.",
    "Item: supplierId is mapped to the column supplier, and attribute1 to attribute5 to attr1 to attr5. quantity is no column of the table item and is marked [NotMapped]. The foreign key productproductId received the type, length and nullability of its column.",
    "Item.supplierId is int? instead of int, because the column supplier is nullable. GetItem and GetItemListByProduct return 0 for NULL, which is what the Java int property holds.",
    "GetItemListByProduct: the source does not select the quantity, so it is 0, the default of the Java int property.",
    "GetItem, GetItemListByProduct: the aliases product.productId, product.name, product.description and product.categoryId are translated into a nested Product object in the property product.",
    "Order: username, shipAddress1, shipAddress2, billAddress1, billAddress2 and expiryDate are mapped to userid, shipaddr1, shipaddr2, billaddr1, billaddr2 and exprdate. status is a column of orderstatus and is marked [NotMapped]; the queries fill it from the join.",
    "GetOrder, GetOrdersByUsername: an order with several rows in orderstatus gives one row for each of them, as in the source. The rows are built in a projection and not tracked, so that identity resolution does not merge them.",
    "GetOrdersByUsername: the rows are ordered by orderDate alone, as in the source; the order among orders of the same date is defined by neither side.",
    "LineItem.total is computed in Java and is no column of the table, so it is marked [NotMapped]; it stays null, as in the source, where no item is loaded with the line.",
    "GetCategory, GetCategoryList, GetLineItemsByOrderId, GetProduct, GetProductListByCategory, SearchProductList and GetSequence returned anonymous objects. They now return instances of the entity class, as the resultType of the source and the description of the calls require.",
    "The Java setters of Category.categoryId, Product.productId and Item.itemId trim their value, and MyBatis maps through the setters. The queries therefore apply Trim() to these values in the projection. It is translated to LTRIM and RTRIM, which remove spaces only, while the Java trim also removes control characters.",
    "Entities built in a projection are not tracked by the context; only GetLineItemsByOrderId and GetSequence return tracked entities.",
    "GetSequence: the source passes a Sequence object and reads its property name; the method takes that value as the parameter name. The query is not in the list of the calls and was kept because the input holds it.",
    "The insert and update methods of the mapper interfaces have no statement in the XML files of the input, so they are not translated.",
    "The <cache /> elements of the mappers concern how results are kept, not which rows are returned, and have no counterpart here.",
    "The methods of the Java classes that are not data access (initOrder, addLineItem, calculateTotal, getFormattedOrderDate, toString) and the initializer of Order.lineItems are not translated."
  ]
}
```