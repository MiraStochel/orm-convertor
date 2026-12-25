FILE: Account.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// Maps the table account. The members marked [NotMapped] come from signon, profile and bannerdata
/// and are filled by the queries.
/// </summary>
[Table("account", Schema = "{{schema}}")]
public class Account
{
    [Key]
    [Column("userid", TypeName = "varchar(80)")]
    public string username { get; set; } = null!;

    [NotMapped]
    public string? password { get; set; }

    [Column("email", TypeName = "varchar(80)")]
    public string email { get; set; } = null!;

    [Column("firstname", TypeName = "varchar(80)")]
    public string firstName { get; set; } = null!;

    [Column("lastname", TypeName = "varchar(80)")]
    public string lastName { get; set; } = null!;

    [Column("status", TypeName = "varchar(2)")]
    public string? status { get; set; }

    [Column("addr1", TypeName = "varchar(80)")]
    public string address1 { get; set; } = null!;

    [Column("addr2", TypeName = "varchar(40)")]
    public string? address2 { get; set; }

    [Column("city", TypeName = "varchar(80)")]
    public string city { get; set; } = null!;

    [Column("state", TypeName = "varchar(80)")]
    public string state { get; set; } = null!;

    [Column("zip", TypeName = "varchar(20)")]
    public string zip { get; set; } = null!;

    [Column("country", TypeName = "varchar(20)")]
    public string country { get; set; } = null!;

    [Column("phone", TypeName = "varchar(80)")]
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

FILE: Signon.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("signon", Schema = "{{schema}}")]
public class Signon
{
    [Key]
    [Column("username", TypeName = "varchar(25)")]
    public string username { get; set; } = null!;

    [Column("password", TypeName = "varchar(25)")]
    public string password { get; set; } = null!;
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
    [Column("userid", TypeName = "varchar(80)")]
    public string username { get; set; } = null!;

    [Column("langpref", TypeName = "varchar(80)")]
    public string languagePreference { get; set; } = null!;

    [Column("favcategory", TypeName = "varchar(30)")]
    public string? favouriteCategoryId { get; set; }

    [Column("mylistopt")]
    public int? listOption { get; set; }

    [Column("banneropt")]
    public int? bannerOption { get; set; }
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
    [Column("favcategory", TypeName = "varchar(80)")]
    public string favouriteCategoryId { get; set; } = null!;

    [Column("bannername", TypeName = "varchar(255)")]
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
    // The name matches none of the backing-field conventions of EF Core on purpose:
    // EF Core then materializes through the setter, which trims as the source does.
    private string trimmedCategoryId = null!;

    [Key]
    [Column("catid", TypeName = "varchar(10)")]
    public string categoryId
    {
        get => trimmedCategoryId;
        set => trimmedCategoryId = TrimLikeJava(value);
    }

    [Column("name", TypeName = "varchar(80)")]
    public string? name { get; set; }

    [Column("descn", TypeName = "varchar(255)")]
    public string? description { get; set; }

    public override string ToString() => categoryId;

    // String.trim() of Java removes the characters up to U+0020 at both ends.
    private static string TrimLikeJava(string text)
    {
        var start = 0;
        var end = text.Length;
        while (start < end && text[start] <= ' ')
        {
            start++;
        }

        while (end > start && text[end - 1] <= ' ')
        {
            end--;
        }

        return text.Substring(start, end - start);
    }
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
    // The name matches none of the backing-field conventions of EF Core on purpose:
    // EF Core then materializes through the setter, which trims as the source does.
    private string trimmedProductId = null!;

    [Key]
    [Column("productid", TypeName = "varchar(10)")]
    public string productId
    {
        get => trimmedProductId;
        set => trimmedProductId = TrimLikeJava(value);
    }

    [Column("category", TypeName = "varchar(10)")]
    public string categoryId { get; set; } = null!;

    [Column("name", TypeName = "varchar(80)")]
    public string? name { get; set; }

    [Column("descn", TypeName = "varchar(255)")]
    public string? description { get; set; }

    public override string? ToString() => name;

    // String.trim() of Java removes the characters up to U+0020 at both ends.
    private static string TrimLikeJava(string text)
    {
        var start = 0;
        var end = text.Length;
        while (start < end && text[start] <= ' ')
        {
            start++;
        }

        while (end > start && text[end - 1] <= ' ')
        {
            end--;
        }

        return text.Substring(start, end - start);
    }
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
    // The name matches none of the backing-field conventions of EF Core on purpose:
    // EF Core then materializes through the setter, which trims as the source does.
    private string trimmedItemId = null!;

    [Key]
    [Column("itemid", TypeName = "varchar(10)")]
    public string itemId
    {
        get => trimmedItemId;
        set => trimmedItemId = TrimLikeJava(value);
    }

    [Column("productid", TypeName = "varchar(10)")]
    public string productId { get; set; } = null!;

    [Column("listprice", TypeName = "decimal(10,2)")]
    public decimal? listPrice { get; set; }

    [Column("unitcost", TypeName = "decimal(10,2)")]
    public decimal? unitCost { get; set; }

    // The column is nullable; the queries return 0 for NULL, as the int field of the source does.
    [Column("supplier")]
    public int? supplierId { get; set; }

    [Column("status", TypeName = "varchar(2)")]
    public string? status { get; set; }

    [Column("attr1", TypeName = "varchar(80)")]
    public string? attribute1 { get; set; }

    [Column("attr2", TypeName = "varchar(80)")]
    public string? attribute2 { get; set; }

    [Column("attr3", TypeName = "varchar(80)")]
    public string? attribute3 { get; set; }

    [Column("attr4", TypeName = "varchar(80)")]
    public string? attribute4 { get; set; }

    [Column("attr5", TypeName = "varchar(80)")]
    public string? attribute5 { get; set; }

    [ForeignKey(nameof(productId))]
    public Product product { get; set; } = null!;

    // Comes from the table inventory; filled by GetItem.
    [NotMapped]
    public int quantity { get; set; }

    public override string ToString() => "(" + itemId + "-" + product.productId + ")";

    // String.trim() of Java removes the characters up to U+0020 at both ends.
    private static string TrimLikeJava(string text)
    {
        var start = 0;
        var end = text.Length;
        while (start < end && text[start] <= ' ')
        {
            start++;
        }

        while (end > start && text[end - 1] <= ' ')
        {
            end--;
        }

        return text.Substring(start, end - start);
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
    [Column("itemid", TypeName = "varchar(10)")]
    public string itemId { get; set; } = null!;

    [Column("qty")]
    public int quantity { get; set; }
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("suppid")]
    public int supplierId { get; set; }

    [Column("name", TypeName = "varchar(80)")]
    public string? name { get; set; }

    [Column("status", TypeName = "varchar(2)")]
    public string status { get; set; } = null!;

    [Column("addr1", TypeName = "varchar(80)")]
    public string? address1 { get; set; }

    [Column("addr2", TypeName = "varchar(80)")]
    public string? address2 { get; set; }

    [Column("city", TypeName = "varchar(80)")]
    public string? city { get; set; }

    [Column("state", TypeName = "varchar(80)")]
    public string? state { get; set; }

    [Column("zip", TypeName = "varchar(5)")]
    public string? zip { get; set; }

    [Column("phone", TypeName = "varchar(80)")]
    public string? phone { get; set; }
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

    [Column("itemid", TypeName = "varchar(10)")]
    public string itemId { get; set; } = null!;

    [Column("unitprice", TypeName = "decimal(10,2)")]
    public decimal unitPrice { get; set; }

    // Set by the application, not by a query.
    [NotMapped]
    public Item? item { get; set; }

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

[Table("orders", Schema = "{{schema}}")]
public class Order
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("orderid")]
    public int orderId { get; set; }

    [Column("userid", TypeName = "varchar(80)")]
    public string username { get; set; } = null!;

    [Column("orderdate", TypeName = "date")]
    public DateTime orderDate { get; set; }

    [Column("shipaddr1", TypeName = "varchar(80)")]
    public string shipAddress1 { get; set; } = null!;

    [Column("shipaddr2", TypeName = "varchar(80)")]
    public string? shipAddress2 { get; set; }

    [Column("shipcity", TypeName = "varchar(80)")]
    public string shipCity { get; set; } = null!;

    [Column("shipstate", TypeName = "varchar(80)")]
    public string shipState { get; set; } = null!;

    [Column("shipzip", TypeName = "varchar(20)")]
    public string shipZip { get; set; } = null!;

    [Column("shipcountry", TypeName = "varchar(20)")]
    public string shipCountry { get; set; } = null!;

    [Column("billaddr1", TypeName = "varchar(80)")]
    public string billAddress1 { get; set; } = null!;

    [Column("billaddr2", TypeName = "varchar(80)")]
    public string? billAddress2 { get; set; }

    [Column("billcity", TypeName = "varchar(80)")]
    public string billCity { get; set; } = null!;

    [Column("billstate", TypeName = "varchar(80)")]
    public string billState { get; set; } = null!;

    [Column("billzip", TypeName = "varchar(20)")]
    public string billZip { get; set; } = null!;

    [Column("billcountry", TypeName = "varchar(20)")]
    public string billCountry { get; set; } = null!;

    [Column("courier", TypeName = "varchar(80)")]
    public string courier { get; set; } = null!;

    [Column("totalprice", TypeName = "decimal(10,2)")]
    public decimal totalPrice { get; set; }

    [Column("billtofirstname", TypeName = "varchar(80)")]
    public string billToFirstName { get; set; } = null!;

    [Column("billtolastname", TypeName = "varchar(80)")]
    public string billToLastName { get; set; } = null!;

    [Column("shiptofirstname", TypeName = "varchar(80)")]
    public string shipToFirstName { get; set; } = null!;

    [Column("shiptolastname", TypeName = "varchar(80)")]
    public string shipToLastName { get; set; } = null!;

    [Column("creditcard", TypeName = "varchar(80)")]
    public string creditCard { get; set; } = null!;

    [Column("exprdate", TypeName = "varchar(7)")]
    public string expiryDate { get; set; } = null!;

    [Column("cardtype", TypeName = "varchar(80)")]
    public string cardType { get; set; } = null!;

    [Column("locale", TypeName = "varchar(80)")]
    public string locale { get; set; } = null!;

    // Comes from the table orderstatus; filled by the queries.
    [NotMapped]
    public string? status { get; set; }

    // Set by the application, not by a query.
    [NotMapped]
    public List<LineItem> lineItems { get; set; } = new();

    [NotMapped]
    public string formattedOrderDate =>
        orderDate.ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture);

    public void addLineItem(LineItem lineItem) => lineItems.Add(lineItem);
}
```

FILE: OrderStatus.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

[Table("orderstatus", Schema = "{{schema}}")]
[PrimaryKey(nameof(orderId), nameof(lineNumber))]
public class OrderStatus
{
    [Column("orderid")]
    public int orderId { get; set; }

    [Column("linenum")]
    public int lineNumber { get; set; }

    [Column("timestamp", TypeName = "date")]
    public DateTime timestamp { get; set; }

    [Column("status", TypeName = "varchar(2)")]
    public string status { get; set; } = null!;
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
    public Sequence()
    {
    }

    public Sequence(string name, int nextId)
    {
        this.name = name;
        this.nextId = nextId;
    }

    [Key]
    [Column("name", TypeName = "varchar(30)")]
    public string name { get; set; } = null!;

    [Column("nextid")]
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
               join p in ctx.Set<Profile>() on a.username equals p.username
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
                   listOption = p.listOption != null && p.listOption != 0,
                   bannerOption = p.bannerOption != null && p.bannerOption != 0,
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
        return from a in ctx.Set<Account>()
               join s in ctx.Set<Signon>() on a.username equals s.username
               join p in ctx.Set<Profile>() on a.username equals p.username
               join b in ctx.Set<BannerData>() on p.favouriteCategoryId equals b.favouriteCategoryId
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
                   languagePreference = p.languagePreference,
                   favouriteCategoryId = p.favouriteCategoryId,
                   listOption = p.listOption != null && p.listOption != 0,
                   bannerOption = p.bannerOption != null && p.bannerOption != 0,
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
        return from i in ctx.Set<Item>()
               join p in ctx.Set<Product>() on i.productId equals p.productId
               where i.productId == productId
               select new Item
               {
                   itemId = i.itemId,
                   productId = i.productId,
                   listPrice = i.listPrice,
                   unitCost = i.unitCost,
                   supplierId = i.supplierId ?? 0,
                   product = new Product
                   {
                       productId = i.productId,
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
                   productId = i.productId,
                   listPrice = i.listPrice,
                   unitCost = i.unitCost,
                   supplierId = i.supplierId ?? 0,
                   product = new Product
                   {
                       productId = i.productId,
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
        return ctx.Set<Product>()
            .AsNoTracking()
            .Where(p => p.categoryId == categoryId);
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
        // Convert.ToString becomes CONVERT(nvarchar(max), ...): the source sends the pattern as nvarchar,
        // and LIKE treats trailing blanks differently for varchar and nvarchar operands.
        return ctx.Set<Product>()
            .AsNoTracking()
            .Where(p => EF.Functions.Like(Convert.ToString(p.name!.ToLower()), keywords));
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
    "A system prompt of the interface (Claude Agent SDK / Claude Code) with general instructions, including one about time estimates; not used for the translation",
    "Environment details supplied by the interface: working directory, operating system, shell, current date, model name; only the model name was used, for this report",
    "The user's email address, supplied automatically by the interface; ignored"
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of MyBatis, the Microsoft JDBC driver and EF Core.",
    "Property names keep the camelCase spelling of the Java fields, because the caller reads the rows by these names; query methods use the PascalCase names of the call list. The namespace is org.mybatis.jpetstore.domain for all files.",
    "Signon, Profile, BannerData, Inventory, OrderStatus and Supplier have no class in the input; they were added so that all tables are mapped and the joins can be written in LINQ. No query uses Supplier.",
    "Members of Account, Item and Order that come from joined tables are [NotMapped] and are filled by projecting into a new instance of the entity class; such instances are not tracked. The other entity queries use AsNoTracking, since MyBatis returns detached objects.",
    "Account.username is read from signon.username, as in the source, and may differ in case from account.userid under the case-insensitive collation. Account.password is not selected by the source and stays null.",
    "profile.mylistopt and profile.banneropt are int columns read into Java booleans: a value other than 0 gives true, 0 and NULL give false.",
    "item.supplier is nullable while the Java field is a primitive int, which MyBatis leaves at 0 for NULL: the property is int? and the item queries return 0 for NULL.",
    "The Java setters of Category.categoryId, Product.productId and Item.itemId trim their value, and MyBatis calls them. The C# setters do the same with the rule of Java's String.trim(); their backing fields are named so that EF Core does not discover them and materializes through the setter.",
    "Item has an additional property productId for the foreign key column, needed for the join; the nested product is filled as in the source.",
    "orders.orderdate is a date column read into a LocalDateTime; it is mapped to DateTime at midnight.",
    "GetOrder and GetOrdersByUsername return one row per matching orderstatus row, as the join of the source does. GetOrdersByUsername sorts by orderDate only; the order of rows with equal dates is as undefined as in the source.",
    "String columns are mapped with their real varchar types, so EF Core sends varchar parameters for the equality comparisons, where the JDBC driver by default sends nvarchar; this is assumed to make no difference for ordinary data. In SearchProductList the comparison is forced to nvarchar, because LIKE handles trailing blanks differently for the two types.",
    "The caller supplies the wildcards in keywords; the pattern is passed unchanged, without escaping and without lower-casing.",
    "getSequence is in the input but not in the list of called queries; it was translated as GetSequence with the parameter name, the only property of the Sequence argument that its SQL uses.",
    "The mapper interfaces declare insert and update methods whose SQL is not in the input XML files; they were not translated.",
    "The LineItem constructor, Order.initOrder and Order.addLineItem that take Cart or CartItem were left out, because these classes are not in the input. LineItem.item, LineItem.total and Order.lineItems are [NotMapped], because no query of the source fills them; total is computed on reading.",
    "The MyBatis second-level cache (<cache />) has no counterpart in the translation and does not change the rows returned."
  ]
}
```