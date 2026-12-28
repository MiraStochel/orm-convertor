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
    public string? username { get; set; }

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

FILE: Category.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("category", Schema = "{{schema}}")]
public class Category
{
    private string trimmedCategoryId = null!;

    [Key]
    [Column("CATID", TypeName="varchar")]
    [MaxLength(10)]
    public string categoryId
    {
        get => trimmedCategoryId;
        set => trimmedCategoryId = TrimLikeJava(value);
    }

    [Column(TypeName="varchar")]
    [MaxLength(80)]
    public string? name { get; set; }

    [Column("DESCN", TypeName="varchar")]
    [MaxLength(255)]
    public string? description { get; set; }

    private static string TrimLikeJava(string value)
    {
        if (value is null)
        {
            return null!;
        }

        var start = 0;
        var end = value.Length;
        while (start < end && value[start] <= ' ')
        {
            start++;
        }

        while (start < end && value[end - 1] <= ' ')
        {
            end--;
        }

        return value.Substring(start, end - start);
    }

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
    private string trimmedItemId = null!;

    [Key]
    [Column("itemid", TypeName="varchar")]
    [MaxLength(10)]
    public string itemId
    {
        get => trimmedItemId;
        set => trimmedItemId = TrimLikeJava(value);
    }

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

    private static string TrimLikeJava(string value)
    {
        if (value is null)
        {
            return null!;
        }

        var start = 0;
        var end = value.Length;
        while (start < end && value[start] <= ' ')
        {
            start++;
        }

        while (start < end && value[end - 1] <= ' ')
        {
            end--;
        }

        return value.Substring(start, end - start);
    }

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

using System;
using System.Collections.Generic;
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

FILE: Product.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("product", Schema = "{{schema}}")]
public class Product
{
    private string trimmedProductId = null!;

    [Key]
    [Column("productid", TypeName="varchar")]
    [MaxLength(10)]
    public string productId
    {
        get => trimmedProductId;
        set => trimmedProductId = TrimLikeJava(value);
    }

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

    private static string TrimLikeJava(string value)
    {
        if (value is null)
        {
            return null!;
        }

        var start = 0;
        var end = value.Length;
        while (start < end && value[start] <= ' ')
        {
            start++;
        }

        while (start < end && value[end - 1] <= ' ')
        {
            end--;
        }

        return value.Substring(start, end - start);
    }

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
    public string? password { get; set; }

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
    public string? langpref { get; set; }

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
    public string itemid { get; set; } = null!;

    [Column("qty", TypeName="int")]
    public int qty { get; set; }

}
```

FILE: OrderStatus.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

using System;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("orderstatus", Schema = "{{schema}}")]
[PrimaryKey(nameof(orderid), nameof(linenum))]
public class OrderStatus
{
    [Column("orderid", TypeName="int")]
    public int orderid { get; set; }

    [Column("linenum", TypeName="int")]
    public int linenum { get; set; }

    [Column("timestamp", TypeName="date")]
    public DateTime timestamp { get; set; }

    [Required]
    [Column("status", TypeName="varchar")]
    [MaxLength(2)]
    public string? status { get; set; }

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
        .Select(CATEGORY => new Category { categoryId = CATEGORY.categoryId, name = CATEGORY.name, description = CATEGORY.description });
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
        .Select(CATEGORY => new Category { categoryId = CATEGORY.categoryId, name = CATEGORY.name, description = CATEGORY.description });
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
               itemId = i.itemId,
               listPrice = i.listPrice,
               unitCost = i.unitCost,
               supplierId = i.supplierId ?? 0,
               productproductId = i.productproductId,
               product = new Product
               {
                   productId = i.productproductId!,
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
           join v in ctx.Set<Inventory>() on i.itemId equals v.itemid
           join p in ctx.Set<Product>() on i.productproductId equals p.productId
           where i.itemId == itemId
           select new Item
           {
               itemId = i.itemId,
               listPrice = i.listPrice,
               unitCost = i.unitCost,
               supplierId = i.supplierId ?? 0,
               productproductId = i.productproductId,
               product = new Product
               {
                   productId = i.productproductId!,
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
               quantity = v.qty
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
        .Where(INVENTORY => INVENTORY.itemid == itemId)
        .Select(INVENTORY => new { value = INVENTORY.qty });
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
        .Where(LINEITEM => LINEITEM.orderId == orderId)
        .Select(LINEITEM => new LineItem { orderId = LINEITEM.orderId, lineNumber = LINEITEM.lineNumber, itemId = LINEITEM.itemId, quantity = LINEITEM.quantity, unitPrice = LINEITEM.unitPrice });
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
           join os in ctx.Set<OrderStatus>() on o.orderId equals os.orderid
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
               status = os.status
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
           join os in ctx.Set<OrderStatus>() on o.orderId equals os.orderid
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
               status = os.status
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
        .Select(PRODUCT => new Product { productId = PRODUCT.productId, name = PRODUCT.name, description = PRODUCT.description, categoryId = PRODUCT.categoryId });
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
        .Select(PRODUCT => new Product { productId = PRODUCT.productId, name = PRODUCT.name, description = PRODUCT.description, categoryId = PRODUCT.categoryId });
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
        .Select(PRODUCT => new Product { productId = PRODUCT.productId, name = PRODUCT.name, description = PRODUCT.description, categoryId = PRODUCT.categoryId });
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
        .Where(SEQUENCE => SEQUENCE.name == name)
        .Select(SEQUENCE => new Sequence { name = SEQUENCE.name, nextId = SEQUENCE.nextId });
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
    "The interface attached a system reminder holding the e-mail address of the user's account; it was ignored and is not repeated here.",
    "The system prompt of the interface described its environment (agent identity, working directory, platform, shell, OS version, current date); it was ignored.",
    "The translation of the rule-based program (tool 2.5.1), its records and the test notes arrived in the message itself; the program's own context entry was 'database catalog: Reached'."
  ],
  "assumptions": [
    "Nothing in this answer was compiled or run; every file is written from the message and from knowledge of MyBatis 3.5 and EF Core 10.",
    "Kept from the program: the namespace org.mybatis.jpetstore.domain, the file and class naming of the queries (<Name>Query.cs, class <Name>Query, method <Name>), the attribute style, and its Supplied records for table names, column types, lengths, precision, nullability and keys.",
    "Kept from the program: the <cache/> element of every mapper is dropped (how results are kept, not what they are); the initializer of Order.lineItems is dropped, so lineItems is null where Java holds an empty list (the caller does not read it).",
    "No MyBatis configuration file is in the input. Assumed defaults: the aliases Account, Category, Item, LineItem, Order, Product and Sequence resolve to the domain classes; auto-mapping matches column labels to properties case-insensitively; mapUnderscoreToCamelCase is off; callSettersOnNulls is off, so a NULL leaves a primitive at its Java default.",
    "The JDBC driver is not named in the input. Assumed the Microsoft JDBC driver: getBoolean on an int column gives true for any non-zero value, and a date column read as LocalDateTime is midnight of that day.",
    "All queries are written in LINQ, so there is no SqlQuery file. Each query that returns entities projects into a new instance of the entity class (Select(x => new T { ... })) with exactly the columns the source statement selects; the instances are not tracked. Properties the source statement does not select keep their default, as in MyBatis.",
    "GetCategory, GetCategoryList, GetLineItemsByOrderId, GetProduct, GetProductListByCategory, SearchProductList and GetSequence (the reserved queries): the program returned anonymous types through the non-generic IQueryable. The filters and columns were right, but the task asks for instances of the entity class, so they now return IQueryable<TEntity> with the same Where and the same columns.",
    "Category.setCategoryId, Item.setItemId and Product.setProductId call trim() in Java. The setters of Category.categoryId, Item.itemId and Product.productId reproduce it (characters up to U+0020 removed at both ends) over a field whose name EF Core does not match as a backing field. This changes a result only where a key value has surrounding whitespace.",
    "GetAccountByUsername, GetAccountByUsernameAndPassword: the input has no class for the tables signon, profile and bannerdata. The entity classes Signon, Profile and BannerData were added from the DDL of the task. Account.username is now mapped to account.userid as the key (replacing [Keyless]); password, favouriteCategoryId, languagePreference, listOption, bannerOption and bannerName are [NotMapped] because account has no such columns, and the queries fill them from the joined tables. username is read from SIGNON.USERNAME as in the source.",
    "GetAccountByUsername, GetAccountByUsernameAndPassword: listOption and bannerOption are Java boolean over the nullable int columns mylistopt and banneropt; they are translated as 'not NULL and not 0', so NULL gives false.",
    "GetAccountByUsername, GetAccountByUsernameAndPassword, GetOrder, GetItem: the mapper methods return a single object, but the queries return every row of the join, as the SQL statement does.",
    "GetItemListByProduct, GetItem: Item.supplierId is int in Java over the nullable column item.supplier. The property was changed from 'required int' to 'int?' mapped to column supplier, and the queries return COALESCE(supplier, 0), which is the value the Java primitive holds for NULL.",
    "GetItemListByProduct, GetItem: attribute1..attribute5 are now mapped to attr1..attr5; productproductId got its varchar(10) NOT NULL facts; quantity is [NotMapped] because item has no such column. The nested product (productId from ITEM.PRODUCTID, name, description, categoryId) is filled as the aliases \"product.*\" do in MyBatis; the caller does not read it.",
    "GetItemListByProduct: the source statement does not select a quantity, so quantity is 0, the Java default.",
    "GetItem, GetInventoryQuantity: the input has no class for the table inventory; the entity class Inventory was added from the DDL. GetInventoryQuantity returns a projection with the single member 'value'.",
    "GetOrder, GetOrdersByUsername: the input has no class for the table orderstatus; the entity class OrderStatus was added from the DDL. Order.username, shipAddress1, shipAddress2, billAddress1, billAddress2 and expiryDate are now mapped to userid, shipaddr1, shipaddr2, billaddr1, billaddr2 and exprdate. Order.status is [NotMapped] and filled from ORDERSTATUS.STATUS, the only table of the join with a STATUS column. An order with several orderstatus rows gives several rows, as in the source.",
    "GetOrdersByUsername: the source orders by ORDERDATE alone, which is not unique (several orders on one day, several status rows per order). The translation orders by the same single column and adds no tie-breaker; the order of rows with equal ORDERDATE is undetermined in the source and in the translation.",
    "GetLineItemsByOrderId: LineItem.total is derived in Java (no setter, null while item is null) and lineitem has no such column, so it was marked [NotMapped]; it stays null as in the source.",
    "GetSequence: the source parameter is a Sequence object whose property name is bound to #{name}; the method keeps the program's signature (DbContext ctx, string name). The task's list of calls does not name this query.",
    "SearchProductList: lower(name) like #{keywords} stays EF.Functions.Like(name.ToLower(), keywords). No escape character is added and the caller supplies the wildcards, as in the source.",
    "String parameters are sent as varchar, typed from the mapped columns, where the Microsoft JDBC driver sends them as nvarchar by default. Results can differ only for parameter values with characters outside code page 1252 or with trailing blanks in a LIKE pattern.",
    "The insert and update methods of the mapper interfaces have no statement in the given XML files and are not translated; only the select statements are."
  ]
}
```