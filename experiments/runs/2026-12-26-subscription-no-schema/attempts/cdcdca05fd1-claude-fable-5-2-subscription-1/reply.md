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
    public string Username { get; set; } = null!;

    // SIGNON.PASSWORD; never selected by the queries.
    [NotMapped]
    public string? Password { get; set; }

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

    // PROFILE.FAVCATEGORY; filled by the queries.
    [NotMapped]
    public string? FavouriteCategoryId { get; set; }

    // PROFILE.LANGPREF; filled by the queries.
    [NotMapped]
    public string? LanguagePreference { get; set; }

    // PROFILE.MYLISTOPT; filled by the queries.
    [NotMapped]
    public bool ListOption { get; set; }

    // PROFILE.BANNEROPT; filled by the queries.
    [NotMapped]
    public bool BannerOption { get; set; }

    // BANNERDATA.BANNERNAME; filled by the queries.
    [NotMapped]
    public string? BannerName { get; set; }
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
    public string Username { get; set; } = null!;

    [Column("PASSWORD")]
    public string? Password { get; set; }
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
    public string Username { get; set; } = null!;

    [Column("LANGPREF")]
    public string? LanguagePreference { get; set; }

    [Column("FAVCATEGORY")]
    public string? FavouriteCategoryId { get; set; }

    [Column("MYLISTOPT")]
    public int? ListOption { get; set; }

    [Column("BANNEROPT")]
    public int? BannerOption { get; set; }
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
    public string FavouriteCategoryId { get; set; } = null!;

    [Column("BANNERNAME")]
    public string? BannerName { get; set; }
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
    // Not named by an EF Core backing-field convention, so that the trimming setter is used.
    private string _categoryIdValue = null!;

    [Key]
    [Column("CATID")]
    public string CategoryId
    {
        get => _categoryIdValue;
        set => _categoryIdValue = value is null ? null! : TrimLikeJava(value);
    }

    [Column("NAME")]
    public string? Name { get; set; }

    [Column("DESCN")]
    public string? Description { get; set; }

    public override string ToString() => CategoryId;

    // Same as java.lang.String.trim(): removes leading and trailing characters <= U+0020.
    private static string TrimLikeJava(string value)
    {
        var start = 0;
        var end = value.Length;
        while (start < end && value[start] <= ' ')
        {
            start++;
        }

        while (end > start && value[end - 1] <= ' ')
        {
            end--;
        }

        return value.Substring(start, end - start);
    }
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
    // Not named by an EF Core backing-field convention, so that the trimming setter is used.
    private string _productIdValue = null!;

    [Key]
    [Column("PRODUCTID")]
    public string ProductId
    {
        get => _productIdValue;
        set => _productIdValue = value is null ? null! : TrimLikeJava(value);
    }

    [Column("CATEGORY")]
    public string? CategoryId { get; set; }

    [Column("NAME")]
    public string? Name { get; set; }

    [Column("DESCN")]
    public string? Description { get; set; }

    public override string? ToString() => Name;

    // Same as java.lang.String.trim(): removes leading and trailing characters <= U+0020.
    private static string TrimLikeJava(string value)
    {
        var start = 0;
        var end = value.Length;
        while (start < end && value[start] <= ' ')
        {
            start++;
        }

        while (end > start && value[end - 1] <= ' ')
        {
            end--;
        }

        return value.Substring(start, end - start);
    }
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
    // Not named by an EF Core backing-field convention, so that the trimming setter is used.
    private string _itemIdValue = null!;

    [Key]
    [Column("ITEMID")]
    public string ItemId
    {
        get => _itemIdValue;
        set => _itemIdValue = value is null ? null! : TrimLikeJava(value);
    }

    [Column("LISTPRICE", TypeName = "decimal(10,2)")]
    public decimal? ListPrice { get; set; }

    [Column("UNITCOST", TypeName = "decimal(10,2)")]
    public decimal? UnitCost { get; set; }

    [Column("SUPPLIER")]
    public int? SupplierId { get; set; }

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

    // Foreign key column of the product association.
    [Column("PRODUCTID")]
    public string? ProductId { get; set; }

    [ForeignKey(nameof(ProductId))]
    public Product? Product { get; set; }

    // INVENTORY.QTY; filled by GetItem.
    [NotMapped]
    public int Quantity { get; set; }

    public override string ToString() => "(" + ItemId + "-" + Product?.ProductId + ")";

    // Same as java.lang.String.trim(): removes leading and trailing characters <= U+0020.
    private static string TrimLikeJava(string value)
    {
        var start = 0;
        var end = value.Length;
        while (start < end && value[start] <= ' ')
        {
            start++;
        }

        while (end > start && value[end - 1] <= ' ')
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

[Table("INVENTORY", Schema = "{{schema}}")]
public class Inventory
{
    [Key]
    [Column("ITEMID")]
    public string ItemId { get; set; } = null!;

    [Column("QTY")]
    public int? Quantity { get; set; }
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

[Table("LINEITEM", Schema = "{{schema}}")]
[PrimaryKey(nameof(OrderId), nameof(LineNumber))]
public class LineItem
{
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

    [ForeignKey(nameof(ItemId))]
    public Item? Item { get; set; }

    [NotMapped]
    public decimal? Total => Item?.ListPrice * Quantity;
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;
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

    // ORDERSTATUS.STATUS; filled by the queries.
    [NotMapped]
    public string? Status { get; set; }

    // One-to-many over LineItem.OrderId, found by convention.
    public List<LineItem> LineItems { get; set; } = new List<LineItem>();

    public void AddLineItem(LineItem lineItem)
    {
        LineItems.Add(lineItem);
    }

    public string GetFormattedOrderDate()
    {
        if (OrderDate is not { } orderDate)
        {
            throw new InvalidOperationException("The order date is not set.");
        }

        return orderDate.ToString("yyyy'/'MM'/'dd HH':'mm':'ss", CultureInfo.InvariantCulture);
    }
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
    public int OrderId { get; set; }

    [Column("STATUS")]
    public string? Status { get; set; }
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

FILE: GetAccountByUsername.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameQuery
{
    public static IQueryable<Account> GetAccountByUsername(DbContext ctx, string username)
    {
        return
            from a in ctx.Set<Account>().AsNoTracking()
            join s in ctx.Set<Signon>() on a.Username equals s.Username
            join p in ctx.Set<Profile>() on a.Username equals p.Username
            join b in ctx.Set<BannerData>() on p.FavouriteCategoryId equals b.FavouriteCategoryId
            where a.Username == username
            select new Account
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
                ListOption = (p.ListOption ?? 0) != 0,
                BannerOption = (p.BannerOption ?? 0) != 0,
                BannerName = b.BannerName
            };
    }
}
```

FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static IQueryable<Account> GetAccountByUsernameAndPassword(DbContext ctx, string username, string password)
    {
        return
            from a in ctx.Set<Account>().AsNoTracking()
            join s in ctx.Set<Signon>() on a.Username equals s.Username
            join p in ctx.Set<Profile>() on a.Username equals p.Username
            join b in ctx.Set<BannerData>() on p.FavouriteCategoryId equals b.FavouriteCategoryId
            where a.Username == username && s.Password == password
            select new Account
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
                ListOption = (p.ListOption ?? 0) != 0,
                BannerOption = (p.BannerOption ?? 0) != 0,
                BannerName = b.BannerName
            };
    }
}
```

FILE: GetCategory.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    public static IQueryable<Category> GetCategory(DbContext ctx, string categoryId)
    {
        return ctx.Set<Category>()
            .AsNoTracking()
            .Where(c => c.CategoryId == categoryId);
    }
}
```

FILE: GetCategoryList.cs | CSharpQuery
```csharp
using System.Linq;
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
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    public static IQueryable<Item> GetItemListByProduct(DbContext ctx, string productId)
    {
        return
            from i in ctx.Set<Item>().AsNoTracking()
            join p in ctx.Set<Product>() on i.ProductId equals p.ProductId
            where i.ProductId == productId
            select new Item
            {
                ItemId = i.ItemId,
                ListPrice = i.ListPrice,
                UnitCost = i.UnitCost,
                SupplierId = i.SupplierId ?? 0,
                ProductId = i.ProductId,
                Product = new Product
                {
                    ProductId = i.ProductId!,
                    Name = p.Name,
                    Description = p.Description,
                    CategoryId = p.CategoryId
                },
                Status = i.Status,
                Attribute1 = i.Attribute1,
                Attribute2 = i.Attribute2,
                Attribute3 = i.Attribute3,
                Attribute4 = i.Attribute4,
                Attribute5 = i.Attribute5
            };
    }
}
```

FILE: GetItem.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    public static IQueryable<Item> GetItem(DbContext ctx, string itemId)
    {
        return
            from i in ctx.Set<Item>().AsNoTracking()
            join v in ctx.Set<Inventory>() on i.ItemId equals v.ItemId
            join p in ctx.Set<Product>() on i.ProductId equals p.ProductId
            where i.ItemId == itemId
            select new Item
            {
                ItemId = i.ItemId,
                ListPrice = i.ListPrice,
                UnitCost = i.UnitCost,
                SupplierId = i.SupplierId ?? 0,
                ProductId = i.ProductId,
                Product = new Product
                {
                    ProductId = i.ProductId!,
                    Name = p.Name,
                    Description = p.Description,
                    CategoryId = p.CategoryId
                },
                Status = i.Status,
                Attribute1 = i.Attribute1,
                Attribute2 = i.Attribute2,
                Attribute3 = i.Attribute3,
                Attribute4 = i.Attribute4,
                Attribute5 = i.Attribute5,
                Quantity = v.Quantity ?? 0
            };
    }
}
```

FILE: GetInventoryQuantity.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    public static IQueryable GetInventoryQuantity(DbContext ctx, string itemId)
    {
        return ctx.Set<Inventory>()
            .AsNoTracking()
            .Where(v => v.ItemId == itemId)
            .Select(v => new { value = v.Quantity });
    }
}
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
    public static IQueryable<LineItem> GetLineItemsByOrderId(DbContext ctx, int orderId)
    {
        return ctx.Set<LineItem>()
            .AsNoTracking()
            .Where(l => l.OrderId == orderId);
    }
}
```

FILE: GetOrder.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    public static IQueryable<Order> GetOrder(DbContext ctx, int orderId)
    {
        return
            from o in ctx.Set<Order>().AsNoTracking()
            join s in ctx.Set<OrderStatus>() on o.OrderId equals s.OrderId
            where o.OrderId == orderId
            select new Order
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

FILE: GetOrdersByUsername.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    public static IQueryable<Order> GetOrdersByUsername(DbContext ctx, string username)
    {
        return
            from o in ctx.Set<Order>().AsNoTracking()
            join s in ctx.Set<OrderStatus>() on o.OrderId equals s.OrderId
            where o.Username == username
            orderby o.OrderDate
            select new Order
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

FILE: GetProduct.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
    public static IQueryable<Product> GetProduct(DbContext ctx, string productId)
    {
        return ctx.Set<Product>()
            .AsNoTracking()
            .Where(p => p.ProductId == productId);
    }
}
```

FILE: GetProductListByCategory.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
    public static IQueryable<Product> GetProductListByCategory(DbContext ctx, string categoryId)
    {
        return ctx.Set<Product>()
            .AsNoTracking()
            .Where(p => p.CategoryId == categoryId);
    }
}
```

FILE: SearchProductList.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
    public static IQueryable<Product> SearchProductList(DbContext ctx, string keywords)
    {
        return ctx.Set<Product>()
            .AsNoTracking()
            .Where(p => EF.Functions.Like(p.Name!.ToLower(), keywords));
    }
}
```

FILE: GetSequence.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    public static IQueryable<Sequence> GetSequence(DbContext ctx, Sequence sequence)
    {
        var name = sequence.Name;
        return ctx.Set<Sequence>()
            .AsNoTracking()
            .Where(s => s.Name == name);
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
    "A system reminder attached by the interface that contains the user's e-mail address; it was ignored and is not used anywhere in the translation.",
    "A system prompt from the interface that describes the environment (working directory, platform, shell, OS version, current date) and names the model; only the model name was used, for the 'model' field of this report."
  ],
  "assumptions": [
    "Nothing was searched, opened, run, read or written; the translation rests on this message and on general knowledge of MyBatis, EF Core and the JPetStore sample schema. Nothing was compiled or executed.",
    "All classes live in the namespace 'org.mybatis.jpetstore.domain', the Java package of the domain classes; the query classes use it too.",
    "Property names are the Java bean property names in C# PascalCase (username -> Username, firstName -> FirstName). The caller is assumed to match the listed field names to properties case-insensitively or by this convention. The projection member of GetInventoryQuantity is spelled 'value' exactly.",
    "Each query method stands in a static class named '<MethodName>Query', because a C# member cannot carry the name of its enclosing type.",
    "Account, Order and Item take columns from several tables, which attributes alone cannot map onto one entity. The tables SIGNON, PROFILE, BANNERDATA, ORDERSTATUS and INVENTORY therefore have entity classes of their own (Signon, Profile, BannerData, OrderStatus, Inventory). The account, order and item queries are LINQ inner joins that project into new, untracked instances of Account, Order and Item.",
    "The properties filled from other tables are [NotMapped] on their entity: Account.Password, LanguagePreference, FavouriteCategoryId, ListOption, BannerOption and BannerName; Order.Status; Item.Quantity.",
    "Unqualified columns are assigned to tables as in the JPetStore schema: STATUS of the order queries is in ORDERSTATUS; LISTPRICE, UNITCOST, SUPPLIER, STATUS and ATTR1-5 are in ITEM; NAME, DESCN and CATEGORY are in PRODUCT; QTY is in INVENTORY.",
    "Only columns that occur in the input are mapped. Keys are taken from the JPetStore schema: ACCOUNT.USERID, SIGNON.USERNAME, PROFILE.USERID, BANNERDATA.FAVCATEGORY, CATEGORY.CATID, PRODUCT.PRODUCTID, ITEM.ITEMID, INVENTORY.ITEMID, ORDERS.ORDERID, LINEITEM (ORDERID, LINENUM), SEQUENCE.NAME. OrderStatus is keyed on ORDERID alone because the input shows no other key column of ORDERSTATUS.",
    "Every query uses AsNoTracking, so that each database row becomes its own instance even if key values repeat; no identity resolution can merge rows.",
    "String properties are left as Unicode with no length, so string arguments are sent as nvarchar, as the JDBC driver sends them by default. Non-key strings, decimals and the order date are nullable so that NULL values do not throw.",
    "LINEITEM.QUANTITY and SEQUENCE.NEXTID are assumed NOT NULL, as in JPetStore; a NULL there would throw in EF Core, where MyBatis leaves 0.",
    "MyBatis leaves a Java primitive at its default when the column is NULL. The queries reproduce this: SupplierId and Quantity of Item are coalesced to 0, and ListOption and BannerOption are true only for a non-NULL, non-zero value. Item.SupplierId is declared int? for this reason. The expression for the two options works whether MYLISTOPT and BANNEROPT are int or bit.",
    "The setters of Category.CategoryId, Product.ProductId and Item.ItemId trim like java.lang.String.trim(), as the Java setters do. Their backing fields carry names that EF Core conventions do not recognise, so that EF Core materialises through the setter.",
    "Decimal columns are declared decimal(10,2) as in JPetStore; this does not affect the values read. ORDERDATE is read as DateTime, which works for date, datetime and datetime2 columns.",
    "Item.Product, LineItem.Item and Order.LineItems are EF Core navigations, over the added foreign key property Item.ProductId (PRODUCTID), over LineItem.ItemId and over LineItem.OrderId. The item queries fill Item.Product from the joined row as the source does; the other two are not loaded, as in the source.",
    "LineItem.Total is computed on read from Item.ListPrice and Quantity and is not mapped.",
    "Cart and CartItem are not part of the input, so Order.initOrder, Order.addLineItem(CartItem) and the constructor LineItem(int, CartItem) are not translated. The insert and update methods of the mapper interfaces have no statement in the XML files and are not translated either.",
    "GetSequence is translated although the caller's list does not name it, because every input file is to be translated; it takes the Sequence parameter object of the mapper method and filters on its Name.",
    "Query arguments are assumed to be non-null. For a null argument EF Core would emit IS NULL where the source compares with '=' and returns no row.",
    "GetOrdersByUsername orders by ORDERDATE only, as the source does; the order of rows with equal ORDERDATE is undefined in both."
  ]
}
```