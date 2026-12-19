FILE: Account.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Org.Mybatis.Jpetstore.Domain;

[NotMapped]
public class Account
{
    public string? username { get; set; }
    public string? password { get; set; }
    public string? email { get; set; }
    public string? firstName { get; set; }
    public string? lastName { get; set; }
    public string? status { get; set; }
    public string? address1 { get; set; }
    public string? address2 { get; set; }
    public string? city { get; set; }
    public string? state { get; set; }
    public string? zip { get; set; }
    public string? country { get; set; }
    public string? phone { get; set; }
    public string? favouriteCategoryId { get; set; }
    public string? languagePreference { get; set; }
    public bool listOption { get; set; }
    public bool bannerOption { get; set; }
    public string? bannerName { get; set; }
}
```

FILE: AccountRecord.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Org.Mybatis.Jpetstore.Domain;

[Table("ACCOUNT", Schema = "{{schema}}")]
public class AccountRecord
{
    [Key] [Column("USERID")] public string userId { get; set; } = string.Empty;
    [Column("EMAIL")] public string? email { get; set; }
    [Column("FIRSTNAME")] public string? firstName { get; set; }
    [Column("LASTNAME")] public string? lastName { get; set; }
    [Column("STATUS")] public string? status { get; set; }
    [Column("ADDR1")] public string? address1 { get; set; }
    [Column("ADDR2")] public string? address2 { get; set; }
    [Column("CITY")] public string? city { get; set; }
    [Column("STATE")] public string? state { get; set; }
    [Column("ZIP")] public string? zip { get; set; }
    [Column("COUNTRY")] public string? country { get; set; }
    [Column("PHONE")] public string? phone { get; set; }
}
```

FILE: Category.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Org.Mybatis.Jpetstore.Domain;

[Table("CATEGORY", Schema = "{{schema}}")]
public class Category
{
    [Key] [Column("CATID")] public string categoryId { get; set; } = string.Empty;
    [Column("NAME")] public string? name { get; set; }
    [Column("DESCN")] public string? description { get; set; }
}
```

FILE: Item.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Org.Mybatis.Jpetstore.Domain;

[NotMapped]
public class Item
{
    public string? itemId { get; set; }
    public decimal? listPrice { get; set; }
    public decimal? unitCost { get; set; }
    public int supplierId { get; set; }
    public string? status { get; set; }
    public string? attribute1 { get; set; }
    public string? attribute2 { get; set; }
    public string? attribute3 { get; set; }
    public string? attribute4 { get; set; }
    public string? attribute5 { get; set; }
    public Product? product { get; set; }
    public int quantity { get; set; }
}
```

FILE: ItemRecord.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Org.Mybatis.Jpetstore.Domain;

[Table("ITEM", Schema = "{{schema}}")]
public class ItemRecord
{
    [Key] [Column("ITEMID")] public string itemId { get; set; } = string.Empty;
    [Column("LISTPRICE")] public decimal? listPrice { get; set; }
    [Column("UNITCOST")] public decimal? unitCost { get; set; }
    [Column("SUPPLIER")] public int supplierId { get; set; }
    [Column("PRODUCTID")] public string? productId { get; set; }
    [Column("STATUS")] public string? status { get; set; }
    [Column("ATTR1")] public string? attribute1 { get; set; }
    [Column("ATTR2")] public string? attribute2 { get; set; }
    [Column("ATTR3")] public string? attribute3 { get; set; }
    [Column("ATTR4")] public string? attribute4 { get; set; }
    [Column("ATTR5")] public string? attribute5 { get; set; }
}
```

FILE: InventoryRecord.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Org.Mybatis.Jpetstore.Domain;

[Table("INVENTORY", Schema = "{{schema}}")]
public class InventoryRecord
{
    [Key] [Column("ITEMID")] public string itemId { get; set; } = string.Empty;
    [Column("QTY")] public int quantity { get; set; }
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

[Table("LINEITEM", Schema = "{{schema}}")]
[PrimaryKey(nameof(orderId), nameof(lineNumber))]
public class LineItem
{
    [Column("ORDERID")] public int orderId { get; set; }
    [Column("LINENUM")] public int lineNumber { get; set; }
    [Column("QUANTITY")] public int quantity { get; set; }
    [Column("ITEMID")] public string? itemId { get; set; }
    [Column("UNITPRICE")] public decimal? unitPrice { get; set; }
    [NotMapped] public Item? item { get; set; }
    [NotMapped] public decimal? total { get; set; }
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Org.Mybatis.Jpetstore.Domain;

[NotMapped]
public class Order
{
    public int orderId { get; set; }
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
    public List<LineItem> lineItems { get; set; } = new List<LineItem>();
}
```

FILE: OrderRecord.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Org.Mybatis.Jpetstore.Domain;

[Table("ORDERS", Schema = "{{schema}}")]
public class OrderRecord
{
    [Key] [Column("ORDERID")] public int orderId { get; set; }
    [Column("USERID")] public string? username { get; set; }
    [Column("ORDERDATE")] public DateTime? orderDate { get; set; }
    [Column("SHIPADDR1")] public string? shipAddress1 { get; set; }
    [Column("SHIPADDR2")] public string? shipAddress2 { get; set; }
    [Column("SHIPCITY")] public string? shipCity { get; set; }
    [Column("SHIPSTATE")] public string? shipState { get; set; }
    [Column("SHIPZIP")] public string? shipZip { get; set; }
    [Column("SHIPCOUNTRY")] public string? shipCountry { get; set; }
    [Column("BILLADDR1")] public string? billAddress1 { get; set; }
    [Column("BILLADDR2")] public string? billAddress2 { get; set; }
    [Column("BILLCITY")] public string? billCity { get; set; }
    [Column("BILLSTATE")] public string? billState { get; set; }
    [Column("BILLZIP")] public string? billZip { get; set; }
    [Column("BILLCOUNTRY")] public string? billCountry { get; set; }
    [Column("COURIER")] public string? courier { get; set; }
    [Column("TOTALPRICE")] public decimal? totalPrice { get; set; }
    [Column("BILLTOFIRSTNAME")] public string? billToFirstName { get; set; }
    [Column("BILLTOLASTNAME")] public string? billToLastName { get; set; }
    [Column("SHIPTOFIRSTNAME")] public string? shipToFirstName { get; set; }
    [Column("SHIPTOLASTNAME")] public string? shipToLastName { get; set; }
    [Column("CREDITCARD")] public string? creditCard { get; set; }
    [Column("EXPRDATE")] public string? expiryDate { get; set; }
    [Column("CARDTYPE")] public string? cardType { get; set; }
    [Column("LOCALE")] public string? locale { get; set; }
}
```

FILE: OrderStatusRecord.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

[Table("ORDERSTATUS", Schema = "{{schema}}")]
[PrimaryKey(nameof(orderId), nameof(lineNumber))]
public class OrderStatusRecord
{
    [Column("ORDERID")] public int orderId { get; set; }
    [Column("LINENUM")] public int lineNumber { get; set; }
    [Column("STATUS")] public string? status { get; set; }
}
```

FILE: Product.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Org.Mybatis.Jpetstore.Domain;

[Table("PRODUCT", Schema = "{{schema}}")]
public class Product
{
    [Key] [Column("PRODUCTID")] public string productId { get; set; } = string.Empty;
    [Column("CATEGORY")] public string? categoryId { get; set; }
    [Column("NAME")] public string? name { get; set; }
    [Column("DESCN")] public string? description { get; set; }
}
```

FILE: Sequence.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Org.Mybatis.Jpetstore.Domain;

[Table("SEQUENCE", Schema = "{{schema}}")]
public class Sequence
{
    [Key] [Column("NAME")] public string name { get; set; } = string.Empty;
    [Column("NEXTID")] public int nextId { get; set; }
}
```

FILE: SignonRecord.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Org.Mybatis.Jpetstore.Domain;

[Table("SIGNON", Schema = "{{schema}}")]
public class SignonRecord
{
    [Key] [Column("USERNAME")] public string username { get; set; } = string.Empty;
    [Column("PASSWORD")] public string? password { get; set; }
}
```

FILE: ProfileRecord.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Org.Mybatis.Jpetstore.Domain;

[Table("PROFILE", Schema = "{{schema}}")]
public class ProfileRecord
{
    [Key] [Column("USERID")] public string userId { get; set; } = string.Empty;
    [Column("LANGPREF")] public string? languagePreference { get; set; }
    [Column("FAVCATEGORY")] public string? favouriteCategoryId { get; set; }
    [Column("MYLISTOPT")] public bool listOption { get; set; }
    [Column("BANNEROPT")] public bool bannerOption { get; set; }
}
```

FILE: BannerDataRecord.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Org.Mybatis.Jpetstore.Domain;

[Table("BANNERDATA", Schema = "{{schema}}")]
public class BannerDataRecord
{
    [Key] [Column("FAVCATEGORY")] public string favouriteCategoryId { get; set; } = string.Empty;
    [Column("BANNERNAME")] public string? bannerName { get; set; }
}
```

FILE: AccountMapper.getAccountByUsername.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class getAccountByUsernameQuery
{
    public static IQueryable getAccountByUsername(DbContext ctx, string username)
    {
        return from a in ctx.Set<AccountRecord>()
               join s in ctx.Set<SignonRecord>() on a.userId equals s.username
               join p in ctx.Set<ProfileRecord>() on a.userId equals p.userId
               join b in ctx.Set<BannerDataRecord>() on p.favouriteCategoryId equals b.favouriteCategoryId
               where a.userId == username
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

FILE: AccountMapper.getAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class getAccountByUsernameAndPasswordQuery
{
    public static IQueryable getAccountByUsernameAndPassword(DbContext ctx, string username, string password)
    {
        return from a in ctx.Set<AccountRecord>()
               join s in ctx.Set<SignonRecord>() on a.userId equals s.username
               join p in ctx.Set<ProfileRecord>() on a.userId equals p.userId
               join b in ctx.Set<BannerDataRecord>() on p.favouriteCategoryId equals b.favouriteCategoryId
               where a.userId == username && s.password == password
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

FILE: CategoryMapper.getCategory.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class getCategoryQuery
{
    public static IQueryable<Category> getCategory(DbContext ctx, string categoryId)
    {
        return ctx.Set<Category>()
            .Where(c => c.categoryId == categoryId)
            .Select(c => new Category
            {
                categoryId = c.categoryId.Trim(),
                name = c.name,
                description = c.description
            });
    }
}
```

FILE: CategoryMapper.getCategoryList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class getCategoryListQuery
{
    public static IQueryable<Category> getCategoryList(DbContext ctx)
    {
        return ctx.Set<Category>()
            .Select(c => new Category
            {
                categoryId = c.categoryId.Trim(),
                name = c.name,
                description = c.description
            });
    }
}
```

FILE: ItemMapper.getItemListByProduct.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class getItemListByProductQuery
{
    public static IQueryable getItemListByProduct(DbContext ctx, string productId)
    {
        return from i in ctx.Set<ItemRecord>()
               join p in ctx.Set<Product>() on i.productId equals p.productId
               where i.productId == productId
               select new Item
               {
                   itemId = i.itemId.Trim(),
                   listPrice = i.listPrice,
                   unitCost = i.unitCost,
                   supplierId = i.supplierId,
                   status = i.status,
                   attribute1 = i.attribute1,
                   attribute2 = i.attribute2,
                   attribute3 = i.attribute3,
                   attribute4 = i.attribute4,
                   attribute5 = i.attribute5,
                   product = new Product
                   {
                       productId = p.productId.Trim(),
                       name = p.name,
                       description = p.description,
                       categoryId = p.categoryId
                   }
               };
    }
}
```

FILE: ItemMapper.getItem.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class getItemQuery
{
    public static IQueryable getItem(DbContext ctx, string itemId)
    {
        return from i in ctx.Set<ItemRecord>()
               join v in ctx.Set<InventoryRecord>() on i.itemId equals v.itemId
               join p in ctx.Set<Product>() on i.productId equals p.productId
               where i.itemId == itemId
               select new Item
               {
                   itemId = i.itemId.Trim(),
                   listPrice = i.listPrice,
                   unitCost = i.unitCost,
                   supplierId = i.supplierId,
                   status = i.status,
                   attribute1 = i.attribute1,
                   attribute2 = i.attribute2,
                   attribute3 = i.attribute3,
                   attribute4 = i.attribute4,
                   attribute5 = i.attribute5,
                   quantity = v.quantity,
                   product = new Product
                   {
                       productId = p.productId.Trim(),
                       name = p.name,
                       description = p.description,
                       categoryId = p.categoryId
                   }
               };
    }
}
```

FILE: ItemMapper.getInventoryQuantity.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class getInventoryQuantityQuery
{
    public static IQueryable getInventoryQuantity(DbContext ctx, string itemId)
    {
        return ctx.Set<InventoryRecord>()
            .Where(v => v.itemId == itemId)
            .Select(v => v.quantity);
    }
}
```

FILE: LineItemMapper.getLineItemsByOrderId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class getLineItemsByOrderIdQuery
{
    public static IQueryable<LineItem> getLineItemsByOrderId(DbContext ctx, int orderId)
    {
        return ctx.Set<LineItem>()
            .Where(l => l.orderId == orderId);
    }
}
```

FILE: OrderMapper.getOrder.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class getOrderQuery
{
    public static IQueryable getOrder(DbContext ctx, int orderId)
    {
        return from o in ctx.Set<OrderRecord>()
               join s in ctx.Set<OrderStatusRecord>() on o.orderId equals s.orderId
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

FILE: OrderMapper.getOrdersByUsername.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class getOrdersByUsernameQuery
{
    public static IQueryable getOrdersByUsername(DbContext ctx, string username)
    {
        return from o in ctx.Set<OrderRecord>()
               join s in ctx.Set<OrderStatusRecord>() on o.orderId equals s.orderId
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

FILE: ProductMapper.getProduct.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class getProductQuery
{
    public static IQueryable<Product> getProduct(DbContext ctx, string productId)
    {
        return ctx.Set<Product>()
            .Where(p => p.productId == productId)
            .Select(p => new Product
            {
                productId = p.productId.Trim(),
                categoryId = p.categoryId,
                name = p.name,
                description = p.description
            });
    }
}
```

FILE: ProductMapper.getProductListByCategory.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class getProductListByCategoryQuery
{
    public static IQueryable<Product> getProductListByCategory(DbContext ctx, string categoryId)
    {
        return ctx.Set<Product>()
            .Where(p => p.categoryId == categoryId)
            .Select(p => new Product
            {
                productId = p.productId.Trim(),
                categoryId = p.categoryId,
                name = p.name,
                description = p.description
            });
    }
}
```

FILE: ProductMapper.searchProductList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class searchProductListQuery
{
    public static IQueryable<Product> searchProductList(DbContext ctx, string keywords)
    {
        return ctx.Set<Product>()
            .Where(p => EF.Functions.Like(p.name!.ToLower(), keywords))
            .Select(p => new Product
            {
                productId = p.productId.Trim(),
                categoryId = p.categoryId,
                name = p.name,
                description = p.description
            });
    }
}
```

FILE: SequenceMapper.getSequence.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class getSequenceQuery
{
    public static IQueryable<Sequence> getSequence(DbContext ctx, Sequence sequence)
    {
        return ctx.Set<Sequence>()
            .Where(s => s.name == sequence.name);
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The C# namespace is Org.Mybatis.Jpetstore.Domain, the PascalCased Java package of the input, used by all entity and query files.",
    "All tables are mapped with Schema = \"{{schema}}\".",
    "Keys were inferred from the usual JPetStore schema and not verified: CATEGORY(CATID), PRODUCT(PRODUCTID), ITEM(ITEMID), INVENTORY(ITEMID), SEQUENCE(NAME), ACCOUNT(USERID), PROFILE(USERID), SIGNON(USERNAME), BANNERDATA(FAVCATEGORY), ORDERS(ORDERID), LINEITEM(ORDERID, LINENUM), ORDERSTATUS(ORDERID, LINENUM).",
    "Column types were inferred: int for ORDERID, LINENUM, QUANTITY, SUPPLIER, QTY, NEXTID; bool for MYLISTOPT and BANNEROPT (assumed BIT); DateTime for ORDERDATE; decimal for prices and TOTALPRICE (EF default store type); string for the other columns.",
    "Columns the queries do not select (ORDERSTATUS.TIMESTAMP, ITEM columns beyond those selected, and so on) are not mapped.",
    "Account, Item and Order are [NotMapped] projection classes, because each of their queries reads several tables. They are therefore not registered as entity types, and their queries return the non-generic IQueryable the specification allows for projections.",
    "The tables used only through joins are mapped by the Record classes (AccountRecord, SignonRecord, ProfileRecord, BannerDataRecord, ItemRecord, InventoryRecord, OrderRecord, OrderStatusRecord). The Record suffix keeps the Java names for the result classes.",
    "Category, Product, Sequence and LineItem map a single table each and are used directly as entity types. LineItem has a composite key through [PrimaryKey(orderId, lineNumber)].",
    "Member names keep the Java JavaBean property names (for example username, firstName), and query and parameter names keep the input spelling (for example getAccountByUsername, username).",
    "The Java setters that trim categoryId, itemId and productId are translated as Trim() in the projection. Other columns are copied unchanged.",
    "Joins are INNER JOINs with the same ON conditions and WHERE conditions as the MyBatis SQL. ORDER BY ORDERDATE is kept for getOrdersByUsername. The projection has no tracking option, so the caller decides the tracking.",
    "Account.password is not selected by the MyBatis statements, so it stays null in the projection. The password condition in getAccountByUsernameAndPassword is kept in the WHERE clause.",
    "Item.quantity is not selected by getItemListByProduct and stays 0, as in MyBatis. LineItem.item and LineItem.total are not mapped and stay null, because MyBatis never sets them in this query. Order.lineItems stays an empty list, as the input has no collection mapping.",
    "getOrder joins ORDERSTATUS on ORDERID only, as the input does. If several status rows exist, the query returns several rows, and the caller has to take one.",
    "getSequence keeps the parameter named sequence of type Sequence, and compares NAME with sequence.name, as #{name} did.",
    "getInventoryQuantity returns the QTY values as a scalar sequence; the MyBatis behaviour for a missing row with a primitive int return is not replicated.",
    "searchProductList passes keywords unchanged to LIKE, with the name lowered through ToLower(), which translates to LOWER(name).",
    "The write statements were already excluded from the input excerpt, so no DML is translated. The MyBatis second-level cache (<cache />) is not translated, since EF Core has no equivalent here.",
    "No raw SQL is used, so no SqlQuery files are present.",
    "The Java serialVersionUID, Serializable, toString and getFormattedOrderDate members are not translated, since they have no mapping role here.",
    "Decimal precision is not specified in the attributes, so the EF Core default decimal(18,2) store type applies to reads and comparisons."
  ]
}
```