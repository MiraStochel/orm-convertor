FILE: Account.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Org.Mybatis.Jpetstore.Domain;

[Table("ACCOUNT", Schema = "{{schema}}")]
public class Account
{
    [Key]
    [Column("USERID")]
    public string Username { get; set; } = null!;

    [Column("EMAIL")]
    public string? Email { get; set; }

    [Column("FIRSTNAME")]
    public string? FirstName { get; set; }

    [Column("LASTNAME")]
    public string? LastName { get; set; }

    [Column("STATUS")]
    public string? Status { get; set; }

    [Column("ADDR1")]
    public string? Address1 { get; set; }

    [Column("ADDR2")]
    public string? Address2 { get; set; }

    [Column("CITY")]
    public string? City { get; set; }

    [Column("STATE")]
    public string? State { get; set; }

    [Column("ZIP")]
    public string? Zip { get; set; }

    [Column("COUNTRY")]
    public string? Country { get; set; }

    [Column("PHONE")]
    public string? Phone { get; set; }

    [NotMapped]
    public string? Password { get; set; }

    [NotMapped]
    public string? LanguagePreference { get; set; }

    [NotMapped]
    public string? FavouriteCategoryId { get; set; }

    [NotMapped]
    public bool ListOption { get; set; }

    [NotMapped]
    public bool BannerOption { get; set; }

    [NotMapped]
    public string? BannerName { get; set; }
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
    [Key]
    [Column("CATID")]
    public string CategoryId { get; set; } = null!;

    [Column("NAME")]
    public string? Name { get; set; }

    [Column("DESCN")]
    public string? Description { get; set; }
}
```

FILE: Item.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Org.Mybatis.Jpetstore.Domain;

[Table("ITEM", Schema = "{{schema}}")]
public class Item
{
    [Key]
    [Column("ITEMID")]
    public string ItemId { get; set; } = null!;

    [Column("LISTPRICE", TypeName = "decimal(10,2)")]
    public decimal? ListPrice { get; set; }

    [Column("UNITCOST", TypeName = "decimal(10,2)")]
    public decimal? UnitCost { get; set; }

    [Column("SUPPLIER")]
    public int SupplierId { get; set; }

    [Column("STATUS")]
    public string? Status { get; set; }

    [Column("ATTR1")]
    public string? Attribute1 { get; set; }

    [Column("ATTR2")]
    public string? Attribute2 { get; set; }

    [Column("ATTR3")]
    public string? Attribute3 { get; set; }

    [Column("ATTR4")]
    public string? Attribute4 { get; set; }

    [Column("ATTR5")]
    public string? Attribute5 { get; set; }

    [Column("PRODUCTID")]
    public string? ProductId { get; set; }

    [NotMapped]
    public Product? Product { get; set; }

    [NotMapped]
    public int Quantity { get; set; }
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

[Table("LINEITEM", Schema = "{{schema}}")]
[PrimaryKey(nameof(OrderId), nameof(LineNumber))]
public class LineItem
{
    public LineItem()
    {
    }

    [Column("ORDERID")]
    public int OrderId { get; set; }

    [Column("LINENUM")]
    public int LineNumber { get; set; }

    [Column("QUANTITY")]
    public int Quantity { get; set; }

    [Column("ITEMID")]
    public string? ItemId { get; set; }

    [Column("UNITPRICE", TypeName = "decimal(10,2)")]
    public decimal? UnitPrice { get; set; }

    [NotMapped]
    public Item? Item { get; set; }

    [NotMapped]
    public decimal? Total { get; set; }
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;

namespace Org.Mybatis.Jpetstore.Domain;

[Table("ORDERS", Schema = "{{schema}}")]
public class Order
{
    [Key]
    [Column("ORDERID")]
    public int OrderId { get; set; }

    [Column("USERID")]
    public string? Username { get; set; }

    [Column("ORDERDATE")]
    public DateTime? OrderDate { get; set; }

    [Column("SHIPADDR1")]
    public string? ShipAddress1 { get; set; }

    [Column("SHIPADDR2")]
    public string? ShipAddress2 { get; set; }

    [Column("SHIPCITY")]
    public string? ShipCity { get; set; }

    [Column("SHIPSTATE")]
    public string? ShipState { get; set; }

    [Column("SHIPZIP")]
    public string? ShipZip { get; set; }

    [Column("SHIPCOUNTRY")]
    public string? ShipCountry { get; set; }

    [Column("BILLADDR1")]
    public string? BillAddress1 { get; set; }

    [Column("BILLADDR2")]
    public string? BillAddress2 { get; set; }

    [Column("BILLCITY")]
    public string? BillCity { get; set; }

    [Column("BILLSTATE")]
    public string? BillState { get; set; }

    [Column("BILLZIP")]
    public string? BillZip { get; set; }

    [Column("BILLCOUNTRY")]
    public string? BillCountry { get; set; }

    [Column("COURIER")]
    public string? Courier { get; set; }

    [Column("TOTALPRICE", TypeName = "decimal(10,2)")]
    public decimal? TotalPrice { get; set; }

    [Column("BILLTOFIRSTNAME")]
    public string? BillToFirstName { get; set; }

    [Column("BILLTOLASTNAME")]
    public string? BillToLastName { get; set; }

    [Column("SHIPTOFIRSTNAME")]
    public string? ShipToFirstName { get; set; }

    [Column("SHIPTOLASTNAME")]
    public string? ShipToLastName { get; set; }

    [Column("CREDITCARD")]
    public string? CreditCard { get; set; }

    [Column("EXPRDATE")]
    public string? ExpiryDate { get; set; }

    [Column("CARDTYPE")]
    public string? CardType { get; set; }

    [Column("LOCALE")]
    public string? Locale { get; set; }

    [NotMapped]
    public string? Status { get; set; }

    [NotMapped]
    public List<LineItem> LineItems { get; set; } = new();

    [NotMapped]
    public string? FormattedOrderDate =>
        OrderDate?.ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture);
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
    [Key]
    [Column("PRODUCTID")]
    public string ProductId { get; set; } = null!;

    [Column("CATEGORY")]
    public string? CategoryId { get; set; }

    [Column("NAME")]
    public string? Name { get; set; }

    [Column("DESCN")]
    public string? Description { get; set; }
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
    public Sequence()
    {
    }

    public Sequence(string name, int nextId)
    {
        Name = name;
        NextId = nextId;
    }

    [Key]
    [Column("NAME")]
    public string Name { get; set; } = null!;

    [Column("NEXTID")]
    public int NextId { get; set; }
}
```

FILE: Signon.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Org.Mybatis.Jpetstore.Domain;

[Table("SIGNON", Schema = "{{schema}}")]
public class Signon
{
    [Key]
    [Column("USERNAME")]
    public string Username { get; set; } = null!;

    [Column("PASSWORD")]
    public string? Password { get; set; }
}
```

FILE: Profile.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Org.Mybatis.Jpetstore.Domain;

[Table("PROFILE", Schema = "{{schema}}")]
public class Profile
{
    [Key]
    [Column("USERID")]
    public string Username { get; set; } = null!;

    [Column("LANGPREF")]
    public string? LanguagePreference { get; set; }

    [Column("FAVCATEGORY")]
    public string? FavouriteCategoryId { get; set; }

    [Column("MYLISTOPT")]
    public bool ListOption { get; set; }

    [Column("BANNEROPT")]
    public bool BannerOption { get; set; }
}
```

FILE: BannerData.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Org.Mybatis.Jpetstore.Domain;

[Table("BANNERDATA", Schema = "{{schema}}")]
public class BannerData
{
    [Key]
    [Column("FAVCATEGORY")]
    public string FavouriteCategoryId { get; set; } = null!;

    [Column("BANNERNAME")]
    public string? BannerName { get; set; }
}
```

FILE: Inventory.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Org.Mybatis.Jpetstore.Domain;

[Table("INVENTORY", Schema = "{{schema}}")]
public class Inventory
{
    [Key]
    [Column("ITEMID")]
    public string ItemId { get; set; } = null!;

    [Column("QTY")]
    public int Quantity { get; set; }
}
```

FILE: OrderStatus.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

[Table("ORDERSTATUS", Schema = "{{schema}}")]
[Keyless]
public class OrderStatus
{
    [Column("ORDERID")]
    public int OrderId { get; set; }

    [Column("STATUS")]
    public string? Status { get; set; }
}
```

FILE: getAccountByUsername.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetAccountByUsernameQuery
{
    public static IQueryable getAccountByUsername(DbContext ctx, string username)
    {
        return from a in ctx.Set<Account>()
               join s in ctx.Set<Signon>() on a.Username equals s.Username
               join p in ctx.Set<Profile>() on a.Username equals p.Username
               join b in ctx.Set<BannerData>() on p.FavouriteCategoryId equals b.FavouriteCategoryId
               where a.Username == username
               select new
               {
                   Username = s.Username,
                   Email = a.Email,
                   FirstName = a.FirstName,
                   LastName = a.LastName,
                   Status = a.Status,
                   Address1 = a.Address1,
                   Address2 = a.Address2,
                   City = a.City,
                   State = a.State,
                   Zip = a.Zip,
                   Country = a.Country,
                   Phone = a.Phone,
                   LanguagePreference = p.LanguagePreference,
                   FavouriteCategoryId = p.FavouriteCategoryId,
                   ListOption = p.ListOption,
                   BannerOption = p.BannerOption,
                   BannerName = b.BannerName
               };
    }
}
```

FILE: getAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static IQueryable getAccountByUsernameAndPassword(DbContext ctx, string username, string password)
    {
        return from a in ctx.Set<Account>()
               join s in ctx.Set<Signon>() on a.Username equals s.Username
               join p in ctx.Set<Profile>() on a.Username equals p.Username
               join b in ctx.Set<BannerData>() on p.FavouriteCategoryId equals b.FavouriteCategoryId
               where a.Username == username && s.Password == password
               select new
               {
                   Username = s.Username,
                   Email = a.Email,
                   FirstName = a.FirstName,
                   LastName = a.LastName,
                   Status = a.Status,
                   Address1 = a.Address1,
                   Address2 = a.Address2,
                   City = a.City,
                   State = a.State,
                   Zip = a.Zip,
                   Country = a.Country,
                   Phone = a.Phone,
                   LanguagePreference = p.LanguagePreference,
                   FavouriteCategoryId = p.FavouriteCategoryId,
                   ListOption = p.ListOption,
                   BannerOption = p.BannerOption,
                   BannerName = b.BannerName
               };
    }
}
```

FILE: getCategory.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetCategoryQuery
{
    public static IQueryable<Category> getCategory(DbContext ctx, string categoryId)
    {
        return ctx.Set<Category>().Where(c => c.CategoryId == categoryId);
    }
}
```

FILE: getCategoryList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetCategoryListQuery
{
    public static IQueryable<Category> getCategoryList(DbContext ctx)
    {
        return ctx.Set<Category>();
    }
}
```

FILE: getItemListByProduct.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetItemListByProductQuery
{
    public static IQueryable getItemListByProduct(DbContext ctx, string productId)
    {
        return from i in ctx.Set<Item>()
               join p in ctx.Set<Product>() on i.ProductId equals p.ProductId
               where i.ProductId == productId
               select new
               {
                   ItemId = i.ItemId,
                   ListPrice = i.ListPrice,
                   UnitCost = i.UnitCost,
                   SupplierId = i.SupplierId,
                   Status = i.Status,
                   Attribute1 = i.Attribute1,
                   Attribute2 = i.Attribute2,
                   Attribute3 = i.Attribute3,
                   Attribute4 = i.Attribute4,
                   Attribute5 = i.Attribute5,
                   Product = new
                   {
                       ProductId = p.ProductId,
                       Name = p.Name,
                       Description = p.Description,
                       CategoryId = p.CategoryId
                   }
               };
    }
}
```

FILE: getItem.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetItemQuery
{
    public static IQueryable getItem(DbContext ctx, string itemId)
    {
        return from i in ctx.Set<Item>()
               join v in ctx.Set<Inventory>() on i.ItemId equals v.ItemId
               join p in ctx.Set<Product>() on i.ProductId equals p.ProductId
               where i.ItemId == itemId
               select new
               {
                   ItemId = i.ItemId,
                   ListPrice = i.ListPrice,
                   UnitCost = i.UnitCost,
                   SupplierId = i.SupplierId,
                   Status = i.Status,
                   Attribute1 = i.Attribute1,
                   Attribute2 = i.Attribute2,
                   Attribute3 = i.Attribute3,
                   Attribute4 = i.Attribute4,
                   Attribute5 = i.Attribute5,
                   Product = new
                   {
                       ProductId = p.ProductId,
                       Name = p.Name,
                       Description = p.Description,
                       CategoryId = p.CategoryId
                   },
                   Quantity = v.Quantity
               };
    }
}
```

FILE: getInventoryQuantity.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetInventoryQuantityQuery
{
    public static IQueryable getInventoryQuantity(DbContext ctx, string itemId)
    {
        return ctx.Set<Inventory>()
            .Where(v => v.ItemId == itemId)
            .Select(v => v.Quantity);
    }
}
```

FILE: getLineItemsByOrderId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetLineItemsByOrderIdQuery
{
    public static IQueryable<LineItem> getLineItemsByOrderId(DbContext ctx, int orderId)
    {
        return ctx.Set<LineItem>().Where(l => l.OrderId == orderId);
    }
}
```

FILE: getOrder.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetOrderQuery
{
    public static IQueryable getOrder(DbContext ctx, int orderId)
    {
        return from o in ctx.Set<Order>()
               join s in ctx.Set<OrderStatus>() on o.OrderId equals s.OrderId
               where o.OrderId == orderId
               select new
               {
                   BillAddress1 = o.BillAddress1,
                   BillAddress2 = o.BillAddress2,
                   BillCity = o.BillCity,
                   BillCountry = o.BillCountry,
                   BillState = o.BillState,
                   BillToFirstName = o.BillToFirstName,
                   BillToLastName = o.BillToLastName,
                   BillZip = o.BillZip,
                   ShipAddress1 = o.ShipAddress1,
                   ShipAddress2 = o.ShipAddress2,
                   ShipCity = o.ShipCity,
                   ShipCountry = o.ShipCountry,
                   ShipState = o.ShipState,
                   ShipToFirstName = o.ShipToFirstName,
                   ShipToLastName = o.ShipToLastName,
                   ShipZip = o.ShipZip,
                   CardType = o.CardType,
                   Courier = o.Courier,
                   CreditCard = o.CreditCard,
                   ExpiryDate = o.ExpiryDate,
                   Locale = o.Locale,
                   OrderDate = o.OrderDate,
                   OrderId = o.OrderId,
                   TotalPrice = o.TotalPrice,
                   Username = o.Username,
                   Status = s.Status
               };
    }
}
```

FILE: getOrdersByUsername.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetOrdersByUsernameQuery
{
    public static IQueryable getOrdersByUsername(DbContext ctx, string username)
    {
        return from o in ctx.Set<Order>()
               join s in ctx.Set<OrderStatus>() on o.OrderId equals s.OrderId
               where o.Username == username
               orderby o.OrderDate
               select new
               {
                   BillAddress1 = o.BillAddress1,
                   BillAddress2 = o.BillAddress2,
                   BillCity = o.BillCity,
                   BillCountry = o.BillCountry,
                   BillState = o.BillState,
                   BillToFirstName = o.BillToFirstName,
                   BillToLastName = o.BillToLastName,
                   BillZip = o.BillZip,
                   ShipAddress1 = o.ShipAddress1,
                   ShipAddress2 = o.ShipAddress2,
                   ShipCity = o.ShipCity,
                   ShipCountry = o.ShipCountry,
                   ShipState = o.ShipState,
                   ShipToFirstName = o.ShipToFirstName,
                   ShipToLastName = o.ShipToLastName,
                   ShipZip = o.ShipZip,
                   CardType = o.CardType,
                   Courier = o.Courier,
                   CreditCard = o.CreditCard,
                   ExpiryDate = o.ExpiryDate,
                   Locale = o.Locale,
                   OrderDate = o.OrderDate,
                   OrderId = o.OrderId,
                   TotalPrice = o.TotalPrice,
                   Username = o.Username,
                   Status = s.Status
               };
    }
}
```

FILE: getProduct.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetProductQuery
{
    public static IQueryable<Product> getProduct(DbContext ctx, string productId)
    {
        return ctx.Set<Product>().Where(p => p.ProductId == productId);
    }
}
```

FILE: getProductListByCategory.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetProductListByCategoryQuery
{
    public static IQueryable<Product> getProductListByCategory(DbContext ctx, string categoryId)
    {
        return ctx.Set<Product>().Where(p => p.CategoryId == categoryId);
    }
}
```

FILE: searchProductList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class SearchProductListQuery
{
    public static IQueryable<Product> searchProductList(DbContext ctx, string keywords)
    {
        return ctx.Set<Product>().Where(p => EF.Functions.Like(p.Name!.ToLower(), keywords));
    }
}
```

FILE: getSequence.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetSequenceQuery
{
    public static IQueryable<Sequence> getSequence(DbContext ctx, Sequence sequence)
    {
        return ctx.Set<Sequence>().Where(s => s.Name == sequence.Name);
    }
}
```

REPORT:

```json
{
  "model": "Claude, Anthropic model (exact version not reliably known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table annotation uses Schema = \"{{schema}}\"; no other schema text is written.",
    "The C# namespace is Org.Mybatis.Jpetstore.Domain, the input package org.mybatis.jpetstore.domain translated to C#; the mapper package has no classes and yields no namespace of its own.",
    "Only the SELECT statements of the mappers are translated; the write statements were already left out of the input XML and are not translated.",
    "Primary keys assumed: ACCOUNT.USERID, SIGNON.USERNAME, PROFILE.USERID, BANNERDATA.FAVCATEGORY, CATEGORY.CATID, PRODUCT.PRODUCTID, ITEM.ITEMID, INVENTORY.ITEMID, LINEITEM (ORDERID, LINENUM), ORDERS.ORDERID, SEQUENCE.NAME.",
    "Extra entity classes Signon, Profile, BannerData, Inventory and OrderStatus were added for the tables joined by the queries; they are registered as entity types like the others.",
    "OrderStatus is [Keyless] because the input does not name its key columns; only ORDERID and STATUS are mapped.",
    "Item gained a ProductId property mapped to ITEM.PRODUCTID, needed for the joins; it is not in the Java class.",
    "Properties that come from other tables or are not stored are [NotMapped]: Account.Password, LanguagePreference, FavouriteCategoryId, ListOption, BannerOption, BannerName; Item.Product and Item.Quantity; LineItem.Item and LineItem.Total; Order.Status and Order.LineItems.",
    "Account.Username is mapped to ACCOUNT.USERID; the join condition SIGNON.USERNAME = ACCOUNT.USERID makes it the same value as in the source.",
    "Queries that join several tables return projections as the non-generic IQueryable, using anonymous types; nested product data of Item is an anonymous object named Product. getItemListByProduct and getItem do not return Quantity in the way Item.quantity would be set by MyBatis: getItemListByProduct omits Quantity (MyBatis would leave it 0), getItem returns it from INVENTORY.QTY.",
    "Setter-side trimming in the Java classes (Category.setCategoryId, Item.setItemId, Product.setProductId) cannot be reproduced with attributes alone; the translation assumes the key columns do not carry padding, otherwise values can differ by trailing blanks.",
    "Decimal columns are assumed to be decimal(10,2); MYLISTOPT and BANNEROPT are assumed to be non-null bit columns read as bool; ORDERDATE is assumed to be a date-time column read as DateTime.",
    "Text columns other than keys are nullable (string?); key columns and the SEQUENCE name are non-null.",
    "getOrder and getOrdersByUsername join ORDERSTATUS on ORDERID only, as the source does, so an order with several status rows yields several rows.",
    "getOrdersByUsername orders by ORDERDATE ascending, as the source does; ties are left to the database as in the source.",
    "searchProductList passes keywords unchanged as the LIKE pattern, as the source does, and lowers NAME with ToLower(); the caller supplies the wildcards as before.",
    "getInventoryQuantity returns the QTY column as an IQueryable projection of int, and an empty result where MyBatis would return null.",
    "getSequence takes a Sequence object as its parameter and compares NAME to its Name property, as the source's #{name} does.",
    "Business methods that depend on classes outside the input (Order.initOrder, Order.addLineItem, the LineItem constructor taking a CartItem, LineItem.calculateTotal, the toString overrides) are not translated; Order.getFormattedOrderDate is kept as the NotMapped FormattedOrderDate property; LineItem keeps only its parameterless constructor.",
    "Queries are returned untracked-by-default as DbSet queries (tracked); no AsNoTracking is added, and no query is executed.",
    "Query classes are named with a Query suffix in PascalCase; the method names keep the mapper ids in camelCase, and the parameters keep the source names.",
    "No SqlQuery files were written, because every query is written in LINQ."
  ]
}
```