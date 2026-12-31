FILE: Account.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("ACCOUNT", Schema = "{{schema}}")]
public class Account
{
    [Key]
    [Column("USERID")]
    public string username { get; set; } = null!;

    [NotMapped]
    public string? password { get; set; }

    [Column("EMAIL")]
    public string? email { get; set; }

    [Column("FIRSTNAME")]
    public string? firstName { get; set; }

    [Column("LASTNAME")]
    public string? lastName { get; set; }

    [Column("STATUS")]
    public string? status { get; set; }

    [Column("ADDR1")]
    public string? address1 { get; set; }

    [Column("ADDR2")]
    public string? address2 { get; set; }

    [Column("CITY")]
    public string? city { get; set; }

    [Column("STATE")]
    public string? state { get; set; }

    [Column("ZIP")]
    public string? zip { get; set; }

    [Column("COUNTRY")]
    public string? country { get; set; }

    [Column("PHONE")]
    public string? phone { get; set; }

    [NotMapped]
    public string? languagePreference { get; set; }

    [NotMapped]
    public string? favouriteCategoryId { get; set; }

    [NotMapped]
    public bool listOption { get; set; }

    [NotMapped]
    public bool bannerOption { get; set; }

    [NotMapped]
    public string? bannerName { get; set; }
}
```
FILE: Category.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("CATEGORY", Schema = "{{schema}}")]
public class Category
{
    private string categoryIdStorage = null!;

    [Key]
    [Column("CATID")]
    public string categoryId
    {
        get => categoryIdStorage;
        set => categoryIdStorage = value!.Trim();
    }

    [Column("NAME")]
    public string? name { get; set; }

    [Column("DESCN")]
    public string? description { get; set; }
}
```
FILE: Item.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("ITEM", Schema = "{{schema}}")]
public class Item
{
    private string itemIdStorage = null!;

    [Key]
    [Column("ITEMID")]
    public string itemId
    {
        get => itemIdStorage;
        set => itemIdStorage = value!.Trim();
    }

    [Column("LISTPRICE")]
    public decimal? listPrice { get; set; }

    [Column("UNITCOST")]
    public decimal? unitCost { get; set; }

    [Column("SUPPLIER")]
    public int supplierId { get; set; }

    [Column("STATUS")]
    public string? status { get; set; }

    [Column("ATTR1")]
    public string? attribute1 { get; set; }

    [Column("ATTR2")]
    public string? attribute2 { get; set; }

    [Column("ATTR3")]
    public string? attribute3 { get; set; }

    [Column("ATTR4")]
    public string? attribute4 { get; set; }

    [Column("ATTR5")]
    public string? attribute5 { get; set; }

    [Column("PRODUCTID")]
    public string productId { get; set; } = null!;

    [NotMapped]
    public Product? product { get; set; }

    [NotMapped]
    public int quantity { get; set; }
}
```
FILE: LineItem.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

[Table("LINEITEM", Schema = "{{schema}}")]
[PrimaryKey(nameof(orderId), nameof(lineNumber))]
public class LineItem
{
    [Column("ORDERID")]
    public int orderId { get; set; }

    [Column("LINENUM")]
    public int lineNumber { get; set; }

    [Column("QUANTITY")]
    public int quantity { get; set; }

    [Column("ITEMID")]
    public string? itemId { get; set; }

    [Column("UNITPRICE")]
    public decimal? unitPrice { get; set; }

    [NotMapped]
    public Item? item { get; set; }

    [NotMapped]
    public decimal? total { get; set; }
}
```
FILE: Order.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("ORDERS", Schema = "{{schema}}")]
public class Order
{
    [Key]
    [Column("ORDERID")]
    public int orderId { get; set; }

    [Column("USERID")]
    public string username { get; set; } = null!;

    [Column("ORDERDATE")]
    public DateTime? orderDate { get; set; }

    [Column("SHIPADDR1")]
    public string? shipAddress1 { get; set; }

    [Column("SHIPADDR2")]
    public string? shipAddress2 { get; set; }

    [Column("SHIPCITY")]
    public string? shipCity { get; set; }

    [Column("SHIPSTATE")]
    public string? shipState { get; set; }

    [Column("SHIPZIP")]
    public string? shipZip { get; set; }

    [Column("SHIPCOUNTRY")]
    public string? shipCountry { get; set; }

    [Column("BILLADDR1")]
    public string? billAddress1 { get; set; }

    [Column("BILLADDR2")]
    public string? billAddress2 { get; set; }

    [Column("BILLCITY")]
    public string? billCity { get; set; }

    [Column("BILLSTATE")]
    public string? billState { get; set; }

    [Column("BILLZIP")]
    public string? billZip { get; set; }

    [Column("BILLCOUNTRY")]
    public string? billCountry { get; set; }

    [Column("COURIER")]
    public string? courier { get; set; }

    [Column("TOTALPRICE")]
    public decimal? totalPrice { get; set; }

    [Column("BILLTOFIRSTNAME")]
    public string? billToFirstName { get; set; }

    [Column("BILLTOLASTNAME")]
    public string? billToLastName { get; set; }

    [Column("SHIPTOFIRSTNAME")]
    public string? shipToFirstName { get; set; }

    [Column("SHIPTOLASTNAME")]
    public string? shipToLastName { get; set; }

    [Column("CREDITCARD")]
    public string? creditCard { get; set; }

    [Column("EXPRDATE")]
    public string? expiryDate { get; set; }

    [Column("CARDTYPE")]
    public string? cardType { get; set; }

    [Column("LOCALE")]
    public string? locale { get; set; }

    [NotMapped]
    public string? status { get; set; }

    [NotMapped]
    public List<LineItem> lineItems { get; set; } = new();
}
```
FILE: Product.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("PRODUCT", Schema = "{{schema}}")]
public class Product
{
    private string productIdStorage = null!;

    [Key]
    [Column("PRODUCTID")]
    public string productId
    {
        get => productIdStorage;
        set => productIdStorage = value!.Trim();
    }

    [Column("NAME")]
    public string? name { get; set; }

    [Column("DESCN")]
    public string? description { get; set; }

    [Column("CATEGORY")]
    public string? categoryId { get; set; }
}
```
FILE: Sequence.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("SEQUENCE", Schema = "{{schema}}")]
public class Sequence
{
    [Key]
    [Column("NAME")]
    public string name { get; set; } = null!;

    [Column("NEXTID")]
    public int nextId { get; set; }
}
```
FILE: Signon.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("SIGNON", Schema = "{{schema}}")]
public class Signon
{
    [Key]
    [Column("USERNAME")]
    public string username { get; set; } = null!;

    [Column("PASSWORD")]
    public string password { get; set; } = null!;
}
```
FILE: Profile.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("PROFILE", Schema = "{{schema}}")]
public class Profile
{
    [Key]
    [Column("USERID")]
    public string userId { get; set; } = null!;

    [Column("LANGPREF")]
    public string? languagePreference { get; set; }

    [Column("FAVCATEGORY")]
    public string? favouriteCategoryId { get; set; }

    [Column("MYLISTOPT")]
    public bool listOption { get; set; }

    [Column("BANNEROPT")]
    public bool bannerOption { get; set; }
}
```
FILE: BannerData.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("BANNERDATA", Schema = "{{schema}}")]
public class BannerData
{
    [Key]
    [Column("FAVCATEGORY")]
    public string favouriteCategoryId { get; set; } = null!;

    [Column("BANNERNAME")]
    public string? bannerName { get; set; }
}
```
FILE: Inventory.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("INVENTORY", Schema = "{{schema}}")]
public class Inventory
{
    [Key]
    [Column("ITEMID")]
    public string itemId { get; set; } = null!;

    [Column("QTY")]
    public int quantity { get; set; }
}
```
FILE: OrderStatus.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("ORDERSTATUS", Schema = "{{schema}}")]
public class OrderStatus
{
    [Key]
    [Column("ORDERID")]
    public int orderId { get; set; }

    [Column("STATUS")]
    public string? status { get; set; }
}
```
FILE: GetAccountByUsername.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static partial class AccountMapper
{
    public static IQueryable<Account> GetAccountByUsername(DbContext ctx, string username)
    {
        return from a in ctx.Set<Account>().AsNoTracking()
               join s in ctx.Set<Signon>() on a.username equals s.username
               join p in ctx.Set<Profile>() on a.username equals p.userId
               join b in ctx.Set<BannerData>() on p.favouriteCategoryId equals b.favouriteCategoryId
               where a.username == username
                   && p.favouriteCategoryId != null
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
                   languagePreference = p.languagePreference,
                   favouriteCategoryId = p.favouriteCategoryId,
                   listOption = p.listOption,
                   bannerOption = p.bannerOption,
                   bannerName = b.bannerName
               };
    }
}
```
FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static partial class AccountMapper
{
    public static IQueryable<Account> GetAccountByUsernameAndPassword(
        DbContext ctx,
        string username,
        string password)
    {
        return from a in ctx.Set<Account>().AsNoTracking()
               join s in ctx.Set<Signon>() on a.username equals s.username
               join p in ctx.Set<Profile>() on a.username equals p.userId
               join b in ctx.Set<BannerData>() on p.favouriteCategoryId equals b.favouriteCategoryId
               where a.username == username
                   && s.password == password
                   && p.favouriteCategoryId != null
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
                   languagePreference = p.languagePreference,
                   favouriteCategoryId = p.favouriteCategoryId,
                   listOption = p.listOption,
                   bannerOption = p.bannerOption,
                   bannerName = b.bannerName
               };
    }
}
```
FILE: GetCategory.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static partial class CategoryMapper
{
    public static IQueryable<Category> GetCategory(DbContext ctx, string categoryId)
    {
        return ctx.Set<Category>().Where(c => c.categoryId == categoryId);
    }
}
```
FILE: GetCategoryList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static partial class CategoryMapper
{
    public static IQueryable<Category> GetCategoryList(DbContext ctx)
    {
        return ctx.Set<Category>();
    }
}
```
FILE: GetItemListByProduct.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static partial class ItemMapper
{
    public static IQueryable<Item> GetItemListByProduct(DbContext ctx, string productId)
    {
        return from i in ctx.Set<Item>().AsNoTracking()
               join p in ctx.Set<Product>() on i.productId equals p.productId
               where i.productId == productId
               select new Item
               {
                   itemId = i.itemId,
                   listPrice = i.listPrice,
                   unitCost = i.unitCost,
                   supplierId = i.supplierId,
                   status = i.status,
                   attribute1 = i.attribute1,
                   attribute2 = i.attribute2,
                   attribute3 = i.attribute3,
                   attribute4 = i.attribute4,
                   attribute5 = i.attribute5,
                   productId = i.productId,
                   quantity = 0
               };
    }
}
```
FILE: GetItem.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static partial class ItemMapper
{
    public static IQueryable<Item> GetItem(DbContext ctx, string itemId)
    {
        return from i in ctx.Set<Item>().AsNoTracking()
               join v in ctx.Set<Inventory>() on i.itemId equals v.itemId
               join p in ctx.Set<Product>() on i.productId equals p.productId
               where i.itemId == itemId
               select new Item
               {
                   itemId = i.itemId,
                   listPrice = i.listPrice,
                   unitCost = i.unitCost,
                   supplierId = i.supplierId,
                   status = i.status,
                   attribute1 = i.attribute1,
                   attribute2 = i.attribute2,
                   attribute3 = i.attribute3,
                   attribute4 = i.attribute4,
                   attribute5 = i.attribute5,
                   productId = i.productId,
                   quantity = v.quantity
               };
    }
}
```
FILE: GetInventoryQuantity.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static partial class ItemMapper
{
    public static IQueryable GetInventoryQuantity(DbContext ctx, string itemId)
    {
        return ctx.Set<Inventory>()
            .Where(i => i.itemId == itemId)
            .Select(i => new { value = i.quantity });
    }
}
```
FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static partial class LineItemMapper
{
    public static IQueryable<LineItem> GetLineItemsByOrderId(DbContext ctx, int orderId)
    {
        return ctx.Set<LineItem>().Where(li => li.orderId == orderId);
    }
}
```
FILE: GetOrder.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static partial class OrderMapper
{
    public static IQueryable<Order> GetOrder(DbContext ctx, int orderId)
    {
        return from o in ctx.Set<Order>().AsNoTracking()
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
FILE: GetOrdersByUsername.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static partial class OrderMapper
{
    public static IQueryable<Order> GetOrdersByUsername(DbContext ctx, string username)
    {
        return from o in ctx.Set<Order>().AsNoTracking()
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
FILE: GetProduct.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static partial class ProductMapper
{
    public static IQueryable<Product> GetProduct(DbContext ctx, string productId)
    {
        return ctx.Set<Product>().Where(p => p.productId == productId);
    }
}
```
FILE: GetProductListByCategory.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static partial class ProductMapper
{
    public static IQueryable<Product> GetProductListByCategory(DbContext ctx, string categoryId)
    {
        return ctx.Set<Product>().Where(
            p => p.categoryId != null && p.categoryId == categoryId);
    }
}
```
FILE: SearchProductList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static partial class ProductMapper
{
    public static IQueryable<Product> SearchProductList(DbContext ctx, string keywords)
    {
        return ctx.Set<Product>().Where(
            p => EF.Functions.Like(p.name!.ToLower(), keywords));
    }
}
```
FILE: GetSequence.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static partial class SequenceMapper
{
    public static IQueryable<Sequence> GetSequence(DbContext ctx, Sequence sequence)
    {
        return ctx.Set<Sequence>().Where(s => s.name == sequence.name);
    }
}
```
REPORT:
```json
{
  "model": "GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Query method names use the PascalCase spellings given in the caller contract, while entity property and method parameter names retain the camelCase spellings used by the input and caller contract.",
    "Only the select queries present in the mapper XML files are translated. Mapper methods for inserts and updates have no SQL in the supplied input and are not part of the caller contract, so they are omitted.",
    "The supplied getSequence select is translated as an additional query even though it is not in the caller's execution list.",
    "Additional public entity classes (Signon, Profile, BannerData, Inventory, OrderStatus) are introduced for the joined tables so that LINQ queries can be built from ctx.Set<TEntity>() without raw SQL.",
    "Joined result members that do not belong to an entity's base table (Account profile/banner members, Item.quantity, and Order.status) are marked NotMapped and populated by the query projections.",
    "Navigational and computed members not inspected by the caller (Account.password, Item.product, LineItem.item, LineItem.total, Order.lineItems) are marked NotMapped.",
    "The trimming performed by the Java Category, Product, and Item identifier setters is reproduced in the corresponding C# property setters.",
    "Null-comparison guards are added where needed so SQL equality semantics are preserved despite EF Core's default C# null semantics."
  ]
}
```