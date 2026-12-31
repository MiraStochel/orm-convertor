FILE: Account.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("account", Schema = "{{schema}}")]
public class Account
{
    [Key]
    [Column("userid")]
    public string username { get; set; } = null!;

    [NotMapped]
    public string? password { get; set; }

    [Column("email")]
    public string email { get; set; } = null!;

    [Column("firstname")]
    public string firstName { get; set; } = null!;

    [Column("lastname")]
    public string lastName { get; set; } = null!;

    [Column("status")]
    public string? status { get; set; }

    [Column("addr1")]
    public string address1 { get; set; } = null!;

    [Column("addr2")]
    public string? address2 { get; set; }

    [Column("city")]
    public string city { get; set; } = null!;

    [Column("state")]
    public string state { get; set; } = null!;

    [Column("zip")]
    public string zip { get; set; } = null!;

    [Column("country")]
    public string country { get; set; } = null!;

    [Column("phone")]
    public string phone { get; set; } = null!;

    [NotMapped]
    public string? favouriteCategoryId { get; set; }

    [NotMapped]
    public string? languagePreference { get; set; }

    [NotMapped]
    public bool listOption { get; set; }

    [NotMapped]
    public bool bannerOption { get; set; }

    [NotMapped]
    public string? bannerName { get; set; }
}
```

FILE: BannerData.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("bannerdata", Schema = "{{schema}}")]
public class BannerData
{
    [Key]
    [Column("favcategory")]
    public string favCategory { get; set; } = null!;

    [Column("bannername")]
    public string? bannerName { get; set; }
}
```

FILE: Category.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("category", Schema = "{{schema}}")]
public class Category
{
    private string categoryIdStorage = null!;

    [Key]
    [Column("catid")]
    public string categoryId
    {
        get => categoryIdStorage;
        set => categoryIdStorage = TrimJava(value);
    }

    [Column("name")]
    public string? name { get; set; }

    [Column("descn")]
    public string? description { get; set; }

    private static string TrimJava(string value)
    {
        var start = 0;
        var end = value.Length;
        while (start < end && value[start] <= '\u0020')
        {
            start++;
        }
        while (end > start && value[end - 1] <= '\u0020')
        {
            end--;
        }
        return value.Substring(start, end - start);
    }
}
```

FILE: Inventory.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("inventory", Schema = "{{schema}}")]
public class Inventory
{
    [Key]
    [Column("itemid")]
    public string itemId { get; set; } = null!;

    [Column("qty")]
    public int qty { get; set; }
}
```

FILE: Item.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("item", Schema = "{{schema}}")]
public class Item
{
    private string itemIdStorage = null!;
    private int? supplierStorage;

    [Key]
    [Column("itemid")]
    public string itemId
    {
        get => itemIdStorage;
        set => itemIdStorage = TrimJava(value);
    }

    [Column("productid")]
    public string productId { get; set; } = null!;

    [Column("listprice")]
    public decimal? listPrice { get; set; }

    [Column("unitcost")]
    public decimal? unitCost { get; set; }

    [Column("supplier")]
    public int? supplier
    {
        get => supplierStorage;
        set => supplierStorage = value;
    }

    [NotMapped]
    public int supplierId
    {
        get => supplierStorage ?? 0;
        set => supplierStorage = value;
    }

    [Column("status")]
    public string? status { get; set; }

    [Column("attr1")]
    public string? attribute1 { get; set; }

    [Column("attr2")]
    public string? attribute2 { get; set; }

    [Column("attr3")]
    public string? attribute3 { get; set; }

    [Column("attr4")]
    public string? attribute4 { get; set; }

    [Column("attr5")]
    public string? attribute5 { get; set; }

    [NotMapped]
    public Product? product { get; set; }

    [NotMapped]
    public int quantity { get; set; }

    private static string TrimJava(string value)
    {
        var start = 0;
        var end = value.Length;
        while (start < end && value[start] <= '\u0020')
        {
            start++;
        }
        while (end > start && value[end - 1] <= '\u0020')
        {
            end--;
        }
        return value.Substring(start, end - start);
    }
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

[Table("lineitem", Schema = "{{schema}}")]
[PrimaryKey(nameof(orderId), nameof(lineNumber))]
public class LineItem
{
    [Column("orderid")]
    public int orderId { get; set; }

    [Column("linenum")]
    public int lineNumber { get; set; }

    [Column("quantity")]
    public int quantity { get; set; }

    [Column("itemid")]
    public string itemId { get; set; } = null!;

    [Column("unitprice")]
    public decimal unitPrice { get; set; }

    [NotMapped]
    public Item? item { get; set; }

    [NotMapped]
    public decimal? total { get; set; }
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("orders", Schema = "{{schema}}")]
public class Order
{
    [Key]
    [Column("orderid")]
    public int orderId { get; set; }

    [Column("userid")]
    public string username { get; set; } = null!;

    [Column("orderdate")]
    public DateTime orderDate { get; set; }

    [Column("shipaddr1")]
    public string shipAddress1 { get; set; } = null!;

    [Column("shipaddr2")]
    public string? shipAddress2 { get; set; }

    [Column("shipcity")]
    public string shipCity { get; set; } = null!;

    [Column("shipstate")]
    public string shipState { get; set; } = null!;

    [Column("shipzip")]
    public string shipZip { get; set; } = null!;

    [Column("shipcountry")]
    public string shipCountry { get; set; } = null!;

    [Column("billaddr1")]
    public string billAddress1 { get; set; } = null!;

    [Column("billaddr2")]
    public string? billAddress2 { get; set; }

    [Column("billcity")]
    public string billCity { get; set; } = null!;

    [Column("billstate")]
    public string billState { get; set; } = null!;

    [Column("billzip")]
    public string billZip { get; set; } = null!;

    [Column("billcountry")]
    public string billCountry { get; set; } = null!;

    [Column("courier")]
    public string courier { get; set; } = null!;

    [Column("totalprice")]
    public decimal totalPrice { get; set; }

    [Column("billtofirstname")]
    public string billToFirstName { get; set; } = null!;

    [Column("billtolastname")]
    public string billToLastName { get; set; } = null!;

    [Column("shiptofirstname")]
    public string shipToFirstName { get; set; } = null!;

    [Column("shiptolastname")]
    public string shipToLastName { get; set; } = null!;

    [Column("creditcard")]
    public string creditCard { get; set; } = null!;

    [Column("exprdate")]
    public string expiryDate { get; set; } = null!;

    [Column("cardtype")]
    public string cardType { get; set; } = null!;

    [Column("locale")]
    public string locale { get; set; } = null!;

    [NotMapped]
    public string? status { get; set; }

    [NotMapped]
    public List<LineItem> lineItems { get; set; } = new();
}
```

FILE: OrderStatus.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

[Table("orderstatus", Schema = "{{schema}}")]
[PrimaryKey(nameof(orderId), nameof(lineNum))]
public class OrderStatus
{
    [Column("orderid")]
    public int orderId { get; set; }

    [Column("linenum")]
    public int lineNum { get; set; }

    [Column("timestamp")]
    public DateTime timestamp { get; set; }

    [Column("status")]
    public string status { get; set; } = null!;
}
```

FILE: Product.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("product", Schema = "{{schema}}")]
public class Product
{
    private string productIdStorage = null!;

    [Key]
    [Column("productid")]
    public string productId
    {
        get => productIdStorage;
        set => productIdStorage = TrimJava(value);
    }

    [Column("category")]
    public string categoryId { get; set; } = null!;

    [Column("name")]
    public string? name { get; set; }

    [Column("descn")]
    public string? description { get; set; }

    private static string TrimJava(string value)
    {
        var start = 0;
        var end = value.Length;
        while (start < end && value[start] <= '\u0020')
        {
            start++;
        }
        while (end > start && value[end - 1] <= '\u0020')
        {
            end--;
        }
        return value.Substring(start, end - start);
    }
}
```

FILE: Profile.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("profile", Schema = "{{schema}}")]
public class Profile
{
    [Key]
    [Column("userid")]
    public string userId { get; set; } = null!;

    [Column("langpref")]
    public string langPref { get; set; } = null!;

    [Column("favcategory")]
    public string? favCategory { get; set; }

    [Column("mylistopt")]
    public int? myListOpt { get; set; }

    [Column("banneropt")]
    public int? bannerOpt { get; set; }
}
```

FILE: Sequence.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("sequence", Schema = "{{schema}}")]
public class Sequence
{
    [Key]
    [Column("name")]
    public string name { get; set; } = null!;

    [Column("nextid")]
    public int nextId { get; set; }
}
```

FILE: Signon.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("signon", Schema = "{{schema}}")]
public class Signon
{
    [Key]
    [Column("username")]
    public string username { get; set; } = null!;

    [Column("password")]
    public string password { get; set; } = null!;
}
```

FILE: Supplier.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("supplier", Schema = "{{schema}}")]
public class Supplier
{
    [Key]
    [Column("suppid")]
    public int suppId { get; set; }

    [Column("name")]
    public string? name { get; set; }

    [Column("status")]
    public string status { get; set; } = null!;

    [Column("addr1")]
    public string? addr1 { get; set; }

    [Column("addr2")]
    public string? addr2 { get; set; }

    [Column("city")]
    public string? city { get; set; }

    [Column("state")]
    public string? state { get; set; }

    [Column("zip")]
    public string? zip { get; set; }

    [Column("phone")]
    public string? phone { get; set; }
}
```

FILE: GetAccountByUsername.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameQuery
{
    public static IQueryable<Account> GetAccountByUsername(DbContext ctx, string username)
    {
        return (from a in ctx.Set<Account>()
                join s in ctx.Set<Signon>() on a.username equals s.username
                join p in ctx.Set<Profile>() on a.username equals p.userId
                join b in ctx.Set<BannerData>() on p.favCategory equals b.favCategory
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
                    languagePreference = p.langPref,
                    favouriteCategoryId = p.favCategory,
                    listOption = (p.myListOpt ?? 0) != 0,
                    bannerOption = (p.bannerOpt ?? 0) != 0,
                    bannerName = b.bannerName
                }).AsNoTracking();
    }
}
```

FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static IQueryable<Account> GetAccountByUsernameAndPassword(
        DbContext ctx,
        string username,
        string password)
    {
        return (from a in ctx.Set<Account>()
                join s in ctx.Set<Signon>() on a.username equals s.username
                join p in ctx.Set<Profile>() on a.username equals p.userId
                join b in ctx.Set<BannerData>() on p.favCategory equals b.favCategory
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
                    languagePreference = p.langPref,
                    favouriteCategoryId = p.favCategory,
                    listOption = (p.myListOpt ?? 0) != 0,
                    bannerOption = (p.bannerOpt ?? 0) != 0,
                    bannerName = b.bannerName
                }).AsNoTracking();
    }
}
```

FILE: GetCategory.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    public static IQueryable<Category> GetCategory(DbContext ctx, string categoryId)
    {
        return ctx.Set<Category>()
            .Where(c => c.categoryId == categoryId)
            .AsNoTracking();
    }
}
```

FILE: GetCategoryList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryListQuery
{
    public static IQueryable<Category> GetCategoryList(DbContext ctx)
    {
        return ctx.Set<Category>().AsNoTracking();
    }
}
```

FILE: GetItemListByProduct.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    public static IQueryable<Item> GetItemListByProduct(DbContext ctx, string productId)
    {
        return (from i in ctx.Set<Item>()
                join p in ctx.Set<Product>() on i.productId equals p.productId
                where i.productId == productId
                select i).AsNoTracking();
    }
}
```

FILE: GetItem.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    public static IQueryable<Item> GetItem(DbContext ctx, string itemId)
    {
        return (from i in ctx.Set<Item>()
                join v in ctx.Set<Inventory>() on i.itemId equals v.itemId
                join p in ctx.Set<Product>() on i.productId equals p.productId
                where i.itemId == itemId
                select new Item
                {
                    itemId = i.itemId,
                    productId = p.productId,
                    listPrice = i.listPrice,
                    unitCost = i.unitCost,
                    supplier = i.supplier,
                    status = i.status,
                    attribute1 = i.attribute1,
                    attribute2 = i.attribute2,
                    attribute3 = i.attribute3,
                    attribute4 = i.attribute4,
                    attribute5 = i.attribute5,
                    quantity = v.qty
                }).AsNoTracking();
    }
}
```

FILE: GetInventoryQuantity.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    public static IQueryable GetInventoryQuantity(DbContext ctx, string itemId)
    {
        return ctx.Set<Inventory>()
            .Where(i => i.itemId == itemId)
            .Select(i => new { value = i.qty })
            .AsNoTracking();
    }
}
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
    public static IQueryable<LineItem> GetLineItemsByOrderId(DbContext ctx, int orderId)
    {
        return ctx.Set<LineItem>()
            .Where(l => l.orderId == orderId)
            .AsNoTracking();
    }
}
```

FILE: GetOrder.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    public static IQueryable<Order> GetOrder(DbContext ctx, int orderId)
    {
        return (from o in ctx.Set<Order>()
                join os in ctx.Set<OrderStatus>() on o.orderId equals os.orderId
                where o.orderId == orderId
                select new Order
                {
                    orderId = o.orderId,
                    username = o.username,
                    orderDate = o.orderDate,
                    shipAddress1 = o.shipAddress1,
                    shipAddress2 = o.shipAddress2,
                    shipCity = o.shipCity,
                    shipState = o.shipState,
                    shipZip = o.shipZip,
                    shipCountry = o.shipCountry,
                    billAddress1 = o.billAddress1,
                    billAddress2 = o.billAddress2,
                    billCity = o.billCity,
                    billState = o.billState,
                    billZip = o.billZip,
                    billCountry = o.billCountry,
                    courier = o.courier,
                    totalPrice = o.totalPrice,
                    billToFirstName = o.billToFirstName,
                    billToLastName = o.billToLastName,
                    shipToFirstName = o.shipToFirstName,
                    shipToLastName = o.shipToLastName,
                    creditCard = o.creditCard,
                    expiryDate = o.expiryDate,
                    cardType = o.cardType,
                    locale = o.locale,
                    status = os.status
                }).AsNoTracking();
    }
}
```

FILE: GetOrdersByUsername.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    public static IQueryable<Order> GetOrdersByUsername(DbContext ctx, string username)
    {
        return (from o in ctx.Set<Order>()
                join os in ctx.Set<OrderStatus>() on o.orderId equals os.orderId
                where o.username == username
                orderby o.orderDate
                select new Order
                {
                    orderId = o.orderId,
                    username = o.username,
                    orderDate = o.orderDate,
                    shipAddress1 = o.shipAddress1,
                    shipAddress2 = o.shipAddress2,
                    shipCity = o.shipCity,
                    shipState = o.shipState,
                    shipZip = o.shipZip,
                    shipCountry = o.shipCountry,
                    billAddress1 = o.billAddress1,
                    billAddress2 = o.billAddress2,
                    billCity = o.billCity,
                    billState = o.billState,
                    billZip = o.billZip,
                    billCountry = o.billCountry,
                    courier = o.courier,
                    totalPrice = o.totalPrice,
                    billToFirstName = o.billToFirstName,
                    billToLastName = o.billToLastName,
                    shipToFirstName = o.shipToFirstName,
                    shipToLastName = o.shipToLastName,
                    creditCard = o.creditCard,
                    expiryDate = o.expiryDate,
                    cardType = o.cardType,
                    locale = o.locale,
                    status = os.status
                }).AsNoTracking();
    }
}
```

FILE: GetProduct.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
    public static IQueryable<Product> GetProduct(DbContext ctx, string productId)
    {
        return ctx.Set<Product>()
            .Where(p => p.productId == productId)
            .AsNoTracking();
    }
}
```

FILE: GetProductListByCategory.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
    public static IQueryable<Product> GetProductListByCategory(DbContext ctx, string categoryId)
    {
        return ctx.Set<Product>()
            .Where(p => p.categoryId == categoryId)
            .AsNoTracking();
    }
}
```

FILE: SearchProductList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
    public static IQueryable<Product> SearchProductList(DbContext ctx, string keywords)
    {
        return ctx.Set<Product>()
            .Where(p => EF.Functions.Like(p.name!.ToLower(), keywords))
            .AsNoTracking();
    }
}
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The C# namespace is the input Java package org.mybatis.jpetstore.domain.",
    "Only the select queries listed by the caller are emitted as query files; insert, update, and the unlisted SequenceMapper.getSequence query are not emitted because the answer format has no command role and the caller runs only the listed queries.",
    "Tables without an input domain class are represented by public entity classes named after their tables or roles: Supplier, Signon, Profile, BannerData, OrderStatus, and Inventory.",
    "Nullable database integer flags are converted to the Java primitive boolean semantics: NULL is false and a nonzero value is true; nullable supplier is exposed through supplierId as 0 when NULL.",
    "The trimming performed by the Java categoryId, productId, and itemId setters is preserved with Java-compatible trimming of characters at or below U+0020.",
    "Projections into mapped entity classes are used where joined or non-table properties are required, with AsNoTracking so returned row multiplicity is preserved.",
    "GetOrdersByUsername orders only by orderDate, matching the source query without an added tie-breaker."
  ]
}
```