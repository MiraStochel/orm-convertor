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
    public string? password { get; set; }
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

FILE: Category.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("CATEGORY", Schema = "{{schema}}")]
public class Category
{
    [Key]
    [Column("CATID")]
    public string categoryId { get; set; } = null!;

    [Column("NAME")]
    public string? name { get; set; }

    [Column("DESCN")]
    public string? description { get; set; }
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
    [Key]
    [Column("PRODUCTID")]
    public string productId { get; set; } = null!;

    [Column("CATEGORY")]
    public string? categoryId { get; set; }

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
    [Key]
    [Column("ITEMID")]
    public string itemId { get; set; } = null!;

    [Column("LISTPRICE")]
    public decimal? listPrice { get; set; }

    [Column("UNITCOST")]
    public decimal? unitCost { get; set; }

    [Column("SUPPLIER")]
    public int supplierId { get; set; }

    [Column("PRODUCTID")]
    public string? productId { get; set; }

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

    [NotMapped]
    public int quantity { get; set; }

    [NotMapped]
    public Product? product { get; set; }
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
    public decimal? total => item?.listPrice * quantity;
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("ORDERS", Schema = "{{schema}}")]
public class Order
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [System.ComponentModel.DataAnnotations.Key]
    [Column("ORDERID")]
    public int orderId { get; set; }

    [Column("USERID")]
    public string? username { get; set; }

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

FILE: OrderStatus.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("ORDERSTATUS", Schema = "{{schema}}")]
public class OrderStatus
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("ORDERID")]
    public int orderId { get; set; }

    [Column("STATUS")]
    public string? status { get; set; }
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

FILE: getAccountByUsername.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameQuery
{
    public static IQueryable<Account> getAccountByUsername(DbContext ctx, string username) =>
        from a in ctx.Set<Account>()
        join s in ctx.Set<Signon>() on a.username equals s.username
        join p in ctx.Set<Profile>() on a.username equals p.userId
        join b in ctx.Set<BannerData>() on p.favouriteCategoryId equals b.favouriteCategoryId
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
            favouriteCategoryId = p.favouriteCategoryId,
            languagePreference = p.languagePreference,
            listOption = p.listOption,
            bannerOption = p.bannerOption,
            bannerName = b.bannerName
        };
}
```

FILE: getAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static IQueryable<Account> getAccountByUsernameAndPassword(DbContext ctx, string username, string password) =>
        from a in ctx.Set<Account>()
        join s in ctx.Set<Signon>() on a.username equals s.username
        join p in ctx.Set<Profile>() on a.username equals p.userId
        join b in ctx.Set<BannerData>() on p.favouriteCategoryId equals b.favouriteCategoryId
        where a.username == username
           && s.password == password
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
            favouriteCategoryId = p.favouriteCategoryId,
            languagePreference = p.languagePreference,
            listOption = p.listOption,
            bannerOption = p.bannerOption,
            bannerName = b.bannerName
        };
}
```

FILE: getCategoryList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryListQuery
{
    public static IQueryable<Category> getCategoryList(DbContext ctx) =>
        ctx.Set<Category>();
}
```

FILE: getCategory.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    public static IQueryable<Category> getCategory(DbContext ctx, string categoryId) =>
        ctx.Set<Category>().Where(c => c.categoryId == categoryId);
}
```

FILE: getItemListByProduct.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    public static IQueryable<Item> getItemListByProduct(DbContext ctx, string productId) =>
        from i in ctx.Set<Item>()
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
            product = new Product
            {
                productId = p.productId,
                categoryId = p.categoryId,
                name = p.name,
                description = p.description
            }
        };
}
```

FILE: getItem.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    public static IQueryable<Item> getItem(DbContext ctx, string itemId) =>
        from i in ctx.Set<Item>()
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
            quantity = v.quantity,
            product = new Product
            {
                productId = p.productId,
                categoryId = p.categoryId,
                name = p.name,
                description = p.description
            }
        };
}
```

FILE: getInventoryQuantity.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    public static IQueryable getInventoryQuantity(DbContext ctx, string itemId) =>
        ctx.Set<Inventory>()
            .Where(v => v.itemId == itemId)
            .Select(v => v.quantity);
}
```

FILE: getLineItemsByOrderId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
    public static IQueryable<LineItem> getLineItemsByOrderId(DbContext ctx, int orderId) =>
        ctx.Set<LineItem>().Where(l => l.orderId == orderId);
}
```

FILE: getOrder.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    public static IQueryable<Order> getOrder(DbContext ctx, int orderId) =>
        from o in ctx.Set<Order>()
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
```

FILE: getOrdersByUsername.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    public static IQueryable<Order> getOrdersByUsername(DbContext ctx, string username) =>
        from o in ctx.Set<Order>()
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
```

FILE: getProduct.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
    public static IQueryable<Product> getProduct(DbContext ctx, string productId) =>
        ctx.Set<Product>().Where(p => p.productId == productId);
}
```

FILE: getProductListByCategory.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
    public static IQueryable<Product> getProductListByCategory(DbContext ctx, string categoryId) =>
        ctx.Set<Product>().Where(p => p.categoryId == categoryId);
}
```

FILE: searchProductList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
    public static IQueryable<Product> searchProductList(DbContext ctx, string keywords) =>
        ctx.Set<Product>().Where(p => EF.Functions.Like(p.name!.ToLower(), keywords));
}
```

FILE: getSequence.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    public static IQueryable<Sequence> getSequence(DbContext ctx, Sequence sequence) =>
        ctx.Set<Sequence>().Where(s => s.name == sequence.name);
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: the Java package org.mybatis.jpetstore.domain is kept as the C# namespace org.mybatis.jpetstore.domain for all entity and query files.",
    "Names: class names and query names are kept as in the input; property names are kept in the Java spelling (camelCase, e.g. username, firstName, listOption) because rule 5 asks to keep them. Each query class is named GetXxxQuery because a static class cannot share its name with its method.",
    "Table names, column names and key columns are taken from the SQL of the input. Table attributes use Schema = \"{{schema}}\".",
    "Tables with no Java class in the input (SIGNON, PROFILE, BANNERDATA, INVENTORY, ORDERSTATUS) get new entity classes Signon, Profile, BannerData, Inventory and OrderStatus. They map only the columns the queries use.",
    "Assumed keys: ACCOUNT.USERID, SIGNON.USERNAME, PROFILE.USERID, BANNERDATA.FAVCATEGORY, INVENTORY.ITEMID, CATEGORY.CATID, PRODUCT.PRODUCTID, ITEM.ITEMID, ORDERS.ORDERID, SEQUENCE.NAME. ORDERSTATUS is mapped with ORDERID as key only, because its real key and its LINENUM-like columns are not visible in the input; this key is not guaranteed unique but the queries do not depend on uniqueness.",
    "LINEITEM has the composite key (ORDERID, LINENUM), mapped with [PrimaryKey].",
    "Column types are assumed: MYLISTOPT and BANNEROPT are bit (bool); QTY, QUANTITY, SUPPLIER, NEXTID, LINENUM, ORDERID are int; prices and totals are decimal without a TypeName. EF Core may log a default decimal precision warning for these.",
    "Account: the ACCOUNT table supplies the columns it holds; the other Java properties (password, favouriteCategoryId, languagePreference, listOption, bannerOption, bannerName) are [NotMapped] and filled only by the projections in the join queries. password is not selected by either query, as in the input, so it stays null.",
    "Account and Order projections use new Account / new Order inside the query, which EF Core does not track. Every column the input selects is listed in the Order projections.",
    "Order.status is NotMapped and is taken from the ORDERSTATUS join. Order.lineItems is NotMapped and stays an empty list, as the input's mapper never fills it.",
    "Item.productId is added as a mapped property for ITEM.PRODUCTID, because the Java class has no such property but the join needs it. Item.product is NotMapped and filled only in the projections, with a Product built from the joined PRODUCT row. Item.quantity is NotMapped and filled only by getItem from INVENTORY; in getItemListByProduct it stays 0, as in the input.",
    "LineItem.item is NotMapped and stays null, as the input query does not load it. LineItem.total is a read-only computed property; it is null whenever item is null, which matches the MyBatis result.",
    "getInventoryQuantity returns non-generic IQueryable that projects QTY; the input's int result is therefore a projection of int values.",
    "getSequence takes the Sequence object as its parameter and compares SEQUENCE.NAME with sequence.name, mirroring #{name} on that object.",
    "searchProductList: lower(name) like #{keywords} becomes EF.Functions.Like(name.ToLower(), keywords). The keywords value is used as the LIKE pattern exactly as the input uses it.",
    "ORDER BY ORDERDATE in getOrdersByUsername is kept as orderby o.orderDate, applied before the projection. Ties may come back in any order, as in the input.",
    "Joins are INNER JOINs with the same conditions as the input, so row multiplicity matches the input (for example, an order with several ORDERSTATUS rows gives several Order objects).",
    "Java setters that trim identifiers (Category.setCategoryId, Item.setItemId, Product.setProductId) are not reproduced. The rows returned are the same, but values from CHAR-typed columns may keep their padding or surrounding spaces.",
    "Not translated: the statements that write (insertAccount, updateAccount, insertProfile, updateProfile, insertSignon, updateSignon, updateInventoryQuantity, insertOrder, insertOrderStatus, insertLineItem, updateSequence), because the input's XML leaves them out or they have no SELECT. No query files exist for them.",
    "Not translated: the MyBatis <cache /> elements (no equivalent in EF Core), and Java helper methods such as toString, calculateTotal, initOrder, addLineItem, getFormattedOrderDate and the Java constructors, because they are not data access.",
    "All queries are written in LINQ, so no SqlQuery file is needed.",
    "The output carries no DbContext, no configuration and no connection string, as the rules require. The caller registers the public entity classes (Account, Signon, Profile, BannerData, Category, Product, Item, Inventory, LineItem, Order, OrderStatus, Sequence)."
  ]
}
```