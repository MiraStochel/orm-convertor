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

    /// <summary>Stored in SIGNON; not selected by any query.</summary>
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

    /// <summary>Stored in PROFILE; filled by the account queries.</summary>
    [NotMapped]
    public string? favouriteCategoryId { get; set; }

    /// <summary>Stored in PROFILE; filled by the account queries.</summary>
    [NotMapped]
    public string? languagePreference { get; set; }

    /// <summary>Stored in PROFILE; filled by the account queries.</summary>
    [NotMapped]
    public bool listOption { get; set; }

    /// <summary>Stored in PROFILE; filled by the account queries.</summary>
    [NotMapped]
    public bool bannerOption { get; set; }

    /// <summary>Stored in BANNERDATA; filled by the account queries.</summary>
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
    public int? listOption { get; set; }

    [Column("BANNEROPT")]
    public int? bannerOption { get; set; }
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
    // The characters java.lang.String.trim() removes: U+0000 to U+0020.
    private static readonly char[] JavaTrimCharacters =
        Enumerable.Range(0, 33).Select(i => (char)i).ToArray();

    // Named outside the backing-field conventions of EF Core on purpose, so that
    // materialization goes through the trimming setter, as it does in the source.
    private string trimmedIdentifier = null!;

    [Key]
    [Column("CATID")]
    public string categoryId
    {
        get => trimmedIdentifier;
        set => trimmedIdentifier = value.Trim(JavaTrimCharacters);
    }

    [Column("NAME")]
    public string? name { get; set; }

    [Column("DESCN")]
    public string? description { get; set; }

    public override string? ToString() => categoryId;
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
    // The characters java.lang.String.trim() removes: U+0000 to U+0020.
    private static readonly char[] JavaTrimCharacters =
        Enumerable.Range(0, 33).Select(i => (char)i).ToArray();

    // Named outside the backing-field conventions of EF Core on purpose, so that
    // materialization goes through the trimming setter, as it does in the source.
    private string trimmedIdentifier = null!;

    [Key]
    [Column("PRODUCTID")]
    public string productId
    {
        get => trimmedIdentifier;
        set => trimmedIdentifier = value.Trim(JavaTrimCharacters);
    }

    [Column("CATEGORY")]
    public string? categoryId { get; set; }

    [Column("NAME")]
    public string? name { get; set; }

    [Column("DESCN")]
    public string? description { get; set; }

    public override string? ToString() => name;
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
    // The characters java.lang.String.trim() removes: U+0000 to U+0020.
    private static readonly char[] JavaTrimCharacters =
        Enumerable.Range(0, 33).Select(i => (char)i).ToArray();

    // Named outside the backing-field conventions of EF Core on purpose, so that
    // materialization goes through the trimming setter, as it does in the source.
    private string trimmedIdentifier = null!;

    [Key]
    [Column("ITEMID")]
    public string itemId
    {
        get => trimmedIdentifier;
        set => trimmedIdentifier = value.Trim(JavaTrimCharacters);
    }

    [Column("LISTPRICE", TypeName = "decimal(10,2)")]
    public decimal? listPrice { get; set; }

    [Column("UNITCOST", TypeName = "decimal(10,2)")]
    public decimal? unitCost { get; set; }

    [Column("SUPPLIER")]
    public int? supplierId { get; set; }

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

    /// <summary>Foreign key column of <see cref="product"/>.</summary>
    [Column("PRODUCTID")]
    [ForeignKey(nameof(product))]
    public string? productId { get; set; }

    public Product? product { get; set; }

    /// <summary>Stored in INVENTORY; filled by GetItem.</summary>
    [NotMapped]
    public int quantity { get; set; }

    public override string? ToString() => "(" + itemId + "-" + product?.productId + ")";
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

    [Column("UNITPRICE", TypeName = "decimal(10,2)")]
    public decimal? unitPrice { get; set; }

    /// <summary>Set by the application; no query fills it.</summary>
    [NotMapped]
    public Item? item { get; set; }

    /// <summary>List price of the item times the quantity; null without an item.</summary>
    [NotMapped]
    public decimal? total => item?.listPrice * quantity;
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;

namespace org.mybatis.jpetstore.domain;

[Table("ORDERS", Schema = "{{schema}}")]
public class Order
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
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

    [Column("TOTALPRICE", TypeName = "decimal(10,2)")]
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

    /// <summary>Stored in ORDERSTATUS; filled by the order queries.</summary>
    [NotMapped]
    public string? status { get; set; }

    /// <summary>Set by the application; no query fills it.</summary>
    [NotMapped]
    public List<LineItem> lineItems { get; set; } = new();

    [NotMapped]
    public string? formattedOrderDate =>
        orderDate?.ToString("yyyy'/'MM'/'dd HH':'mm':'ss", CultureInfo.InvariantCulture);

    public void addLineItem(LineItem lineItem) => lineItems.Add(lineItem);
}
```

FILE: OrderStatus.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

[Table("ORDERSTATUS", Schema = "{{schema}}")]
[Keyless]
public class OrderStatus
{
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
    public Sequence()
    {
    }

    public Sequence(string name, int nextId)
    {
        this.name = name;
        this.nextId = nextId;
    }

    [Key]
    [Column("NAME")]
    public string name { get; set; } = null!;

    [Column("NEXTID")]
    public int nextId { get; set; }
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
        return from a in ctx.Set<Account>()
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
                   languagePreference = p.languagePreference,
                   favouriteCategoryId = p.favouriteCategoryId,
                   listOption = (p.listOption ?? 0) != 0,
                   bannerOption = (p.bannerOption ?? 0) != 0,
                   bannerName = b.bannerName
               };
    }
}
```

FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static IQueryable<Account> GetAccountByUsernameAndPassword(DbContext ctx, string username, string password)
    {
        // The null check keeps the SQL meaning of "= NULL": no row matches.
        return from a in ctx.Set<Account>()
               join s in ctx.Set<Signon>() on a.username equals s.username
               join p in ctx.Set<Profile>() on a.username equals p.userId
               join b in ctx.Set<BannerData>() on p.favouriteCategoryId equals b.favouriteCategoryId
               where a.username == username
                   && password != null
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
                   languagePreference = p.languagePreference,
                   favouriteCategoryId = p.favouriteCategoryId,
                   listOption = (p.listOption ?? 0) != 0,
                   bannerOption = (p.bannerOption ?? 0) != 0,
                   bannerName = b.bannerName
               };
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
            .AsNoTracking()
            .Where(c => c.categoryId == categoryId);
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
        // The null check keeps the SQL meaning of "= NULL": no row matches.
        return from i in ctx.Set<Item>()
               join p in ctx.Set<Product>() on i.productId equals p.productId
               where productId != null && i.productId == productId
               select new Item
               {
                   itemId = i.itemId,
                   listPrice = i.listPrice,
                   unitCost = i.unitCost,
                   supplierId = i.supplierId ?? 0,
                   productId = i.productId,
                   product = new Product
                   {
                       productId = i.productId!,
                       name = p.name,
                       description = p.description,
                       categoryId = p.categoryId
                   },
                   status = i.status,
                   attribute1 = i.attribute1,
                   attribute2 = i.attribute2,
                   attribute3 = i.attribute3,
                   attribute4 = i.attribute4,
                   attribute5 = i.attribute5
               };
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
        return from i in ctx.Set<Item>()
               join v in ctx.Set<Inventory>() on i.itemId equals v.itemId
               join p in ctx.Set<Product>() on i.productId equals p.productId
               where i.itemId == itemId
               select new Item
               {
                   itemId = i.itemId,
                   listPrice = i.listPrice,
                   unitCost = i.unitCost,
                   supplierId = i.supplierId ?? 0,
                   productId = i.productId,
                   product = new Product
                   {
                       productId = i.productId!,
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

FILE: GetInventoryQuantity.cs | CSharpQuery
```csharp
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

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
    public static IQueryable<LineItem> GetLineItemsByOrderId(DbContext ctx, int orderId)
    {
        return ctx.Set<LineItem>()
            .AsNoTracking()
            .Where(l => l.orderId == orderId);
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

FILE: GetOrdersByUsername.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    public static IQueryable<Order> GetOrdersByUsername(DbContext ctx, string username)
    {
        // The null check keeps the SQL meaning of "= NULL": no row matches.
        return from o in ctx.Set<Order>()
               join s in ctx.Set<OrderStatus>() on o.orderId equals s.orderId
               where username != null && o.username == username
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

public static class GetProductQuery
{
    public static IQueryable<Product> GetProduct(DbContext ctx, string productId)
    {
        return ctx.Set<Product>()
            .AsNoTracking()
            .Where(p => p.productId == productId);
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
        // The null check keeps the SQL meaning of "= NULL": no row matches.
        return ctx.Set<Product>()
            .AsNoTracking()
            .Where(p => categoryId != null && p.categoryId == categoryId);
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
        // The caller passes the complete LIKE pattern, wildcards included, as in the source.
        return ctx.Set<Product>()
            .AsNoTracking()
            .Where(p => EF.Functions.Like(p.name!.ToLower(), keywords));
    }
}
```

FILE: GetSequence.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    public static IQueryable<Sequence> GetSequence(DbContext ctx, string name)
    {
        return ctx.Set<Sequence>()
            .AsNoTracking()
            .Where(s => s.name == name);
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
    "System prompt of the interface (Claude Agent SDK): general agent instructions and a note on writing speed; not used for the translation.",
    "Environment description supplied by the interface (working directory, operating system, shell, current date, model name); ignored.",
    "The user's account e-mail address, attached automatically by the interface; ignored and not repeated here."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation was written from the input and from general knowledge of EF Core, MyBatis and the publicly known JPetStore schema.",
    "Property names keep the exact camelCase spelling of the Java fields, and the namespace is that of the input domain classes, org.mybatis.jpetstore.domain.",
    "The input contains no DDL. Column types were inferred from the Java types: SUPPLIER, QTY, QUANTITY, ORDERID, LINENUM and NEXTID are int, ORDERDATE is a date or date-time type, and prices are decimal(10,2) as in the known JPetStore schema. The declared precision does not affect reading.",
    "String columns carry no length or varchar annotation because their types are not in the input. String parameters are therefore sent as nvarchar, which is also the default of the Microsoft JDBC driver.",
    "SIGNON, PROFILE, BANNERDATA, INVENTORY and ORDERSTATUS have no class in the input, so the entity classes Signon, Profile, BannerData, Inventory and OrderStatus were added.",
    "Keys were inferred: ACCOUNT.USERID, SIGNON.USERNAME, PROFILE.USERID, BANNERDATA.FAVCATEGORY, CATEGORY.CATID, PRODUCT.PRODUCTID, ITEM.ITEMID, INVENTORY.ITEMID, ORDERS.ORDERID, SEQUENCE.NAME and LINEITEM (ORDERID, LINENUM).",
    "OrderStatus is marked [Keyless], because the input shows no unique key for ORDERSTATUS and an order may have several status rows; the join returns one row for each, as in the source.",
    "Properties filled from another table (Account.password, favouriteCategoryId, languagePreference, listOption, bannerOption, bannerName; Item.quantity; Order.status) are [NotMapped]. Except for password, which no source query selects, the queries fill them by projecting into a new instance of the entity class.",
    "MYLISTOPT and BANNEROPT are mapped as int? and converted to bool on the server: non-zero is true, zero and NULL are false. This matches a Java primitive boolean and works whether the column is int or bit.",
    "Item.supplierId is int? because SUPPLIER may be NULL; the item queries return 0 for NULL, as the Java primitive int does. The other int columns are assumed to be NOT NULL.",
    "The setters of Category.categoryId, Product.productId and Item.itemId trim as java.lang.String.trim() does. Their backing fields are named outside the EF Core conventions so that materialization uses the setters.",
    "Item received an additional property productId for the foreign key column PRODUCTID; Item.product is filled by both item queries as in the source.",
    "LineItem.item and Order.lineItems are [NotMapped], because no query of the input fills them. LineItem.total is computed on read instead of being stored by the setters.",
    "Queries returning mapped entities directly use AsNoTracking, because MyBatis returns detached objects; projected instances are not tracked either.",
    "Where a filter compares a column mapped as nullable with a string parameter, a null check on the parameter keeps the SQL behaviour that '= NULL' matches no row.",
    "GetOrdersByUsername orders by ORDERDATE only, as the source does; the order of rows with equal dates is undefined in both versions.",
    "GetSequence is not in the caller's list of queries but is in the input, so it was translated too; the property name of its Sequence argument became the parameter name (a string).",
    "The insert and update methods of the mapper interfaces have no SQL statement in the input XML and were not translated.",
    "Java members depending on CartItem or Cart, which are not in the input (the LineItem constructor with a CartItem, Order.initOrder, Order.addLineItem(CartItem)), were omitted. The MyBatis caches have no counterpart in the translation."
  ]
}
```