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
    [MaxLength(80)]
    public string Username { get; set; } = null!;

    // Lives in the table signon; never selected by the queries.
    [NotMapped]
    public string? Password { get; set; }

    [Required]
    [Column("email")]
    [MaxLength(80)]
    public string Email { get; set; } = null!;

    [Required]
    [Column("firstname")]
    [MaxLength(80)]
    public string FirstName { get; set; } = null!;

    [Required]
    [Column("lastname")]
    [MaxLength(80)]
    public string LastName { get; set; } = null!;

    [Column("status")]
    [MaxLength(2)]
    public string? Status { get; set; }

    [Required]
    [Column("addr1")]
    [MaxLength(80)]
    public string Address1 { get; set; } = null!;

    [Column("addr2")]
    [MaxLength(40)]
    public string? Address2 { get; set; }

    [Required]
    [Column("city")]
    [MaxLength(80)]
    public string City { get; set; } = null!;

    [Required]
    [Column("state")]
    [MaxLength(80)]
    public string State { get; set; } = null!;

    [Required]
    [Column("zip")]
    [MaxLength(20)]
    public string Zip { get; set; } = null!;

    [Required]
    [Column("country")]
    [MaxLength(20)]
    public string Country { get; set; } = null!;

    [Required]
    [Column("phone")]
    [MaxLength(80)]
    public string Phone { get; set; } = null!;

    // The members below come from the tables profile and bannerdata; the queries fill them.
    [NotMapped]
    public string? FavouriteCategoryId { get; set; }

    [NotMapped]
    public string? LanguagePreference { get; set; }

    [NotMapped]
    public bool ListOption { get; set; }

    [NotMapped]
    public bool BannerOption { get; set; }

    [NotMapped]
    public string? BannerName { get; set; }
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
    [MaxLength(25)]
    public string Username { get; set; } = null!;

    [Required]
    [Column("password")]
    [MaxLength(25)]
    public string Password { get; set; } = null!;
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
    [MaxLength(80)]
    public string UserId { get; set; } = null!;

    [Required]
    [Column("langpref")]
    [MaxLength(80)]
    public string LanguagePreference { get; set; } = null!;

    [Column("favcategory")]
    [MaxLength(30)]
    public string? FavouriteCategoryId { get; set; }

    [Column("mylistopt")]
    public int? ListOption { get; set; }

    [Column("banneropt")]
    public int? BannerOption { get; set; }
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
    [MaxLength(80)]
    public string FavouriteCategoryId { get; set; } = null!;

    [Column("bannername")]
    [MaxLength(255)]
    public string? BannerName { get; set; }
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
    // Not named after a backing-field convention on purpose: EF Core has to go through the setter.
    private string trimmedCategoryId = null!;

    [Key]
    [Column("catid")]
    [MaxLength(10)]
    public string CategoryId
    {
        get => trimmedCategoryId;
        set => trimmedCategoryId = JavaTrim(value);
    }

    [Column("name")]
    [MaxLength(80)]
    public string? Name { get; set; }

    [Column("descn")]
    [MaxLength(255)]
    public string? Description { get; set; }

    public override string ToString() => CategoryId;

    // Same as java.lang.String.trim(): strips every char <= U+0020 from both ends.
    private static string JavaTrim(string value)
    {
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

FILE: Product.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("product", Schema = "{{schema}}")]
public class Product
{
    // Not named after a backing-field convention on purpose: EF Core has to go through the setter.
    private string trimmedProductId = null!;

    [Key]
    [Column("productid")]
    [MaxLength(10)]
    public string ProductId
    {
        get => trimmedProductId;
        set => trimmedProductId = JavaTrim(value);
    }

    [Required]
    [Column("category")]
    [MaxLength(10)]
    public string CategoryId { get; set; } = null!;

    [Column("name")]
    [MaxLength(80)]
    public string? Name { get; set; }

    [Column("descn")]
    [MaxLength(255)]
    public string? Description { get; set; }

    public override string? ToString() => Name;

    // Same as java.lang.String.trim(): strips every char <= U+0020 from both ends.
    private static string JavaTrim(string value)
    {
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
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("item", Schema = "{{schema}}")]
public class Item
{
    // Not named after a backing-field convention on purpose: EF Core has to go through the setter.
    private string trimmedItemId = null!;

    [Key]
    [Column("itemid")]
    [MaxLength(10)]
    public string ItemId
    {
        get => trimmedItemId;
        set => trimmedItemId = JavaTrim(value);
    }

    [Column("listprice", TypeName = "decimal(10,2)")]
    public decimal? ListPrice { get; set; }

    [Column("unitcost", TypeName = "decimal(10,2)")]
    public decimal? UnitCost { get; set; }

    // The column is nullable; the queries turn NULL into 0, as the Java int does.
    [Column("supplier")]
    public int? SupplierId { get; set; }

    [Column("status")]
    [MaxLength(2)]
    public string? Status { get; set; }

    [Column("attr1")]
    [MaxLength(80)]
    public string? Attribute1 { get; set; }

    [Column("attr2")]
    [MaxLength(80)]
    public string? Attribute2 { get; set; }

    [Column("attr3")]
    [MaxLength(80)]
    public string? Attribute3 { get; set; }

    [Column("attr4")]
    [MaxLength(80)]
    public string? Attribute4 { get; set; }

    [Column("attr5")]
    [MaxLength(80)]
    public string? Attribute5 { get; set; }

    // Foreign key column of the association "product" (fk_item_1).
    [Required]
    [Column("productid")]
    [MaxLength(10)]
    public string ProductId { get; set; } = null!;

    [ForeignKey(nameof(ProductId))]
    public Product Product { get; set; } = null!;

    // Lives in the table inventory; GetItem fills it.
    [NotMapped]
    public int Quantity { get; set; }

    public override string ToString() => "(" + ItemId + "-" + Product?.ProductId + ")";

    // Same as java.lang.String.trim(): strips every char <= U+0020 from both ends.
    private static string JavaTrim(string value)
    {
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
    [MaxLength(10)]
    public string ItemId { get; set; } = null!;

    [Column("qty")]
    public int Quantity { get; set; }
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

[Table("lineitem", Schema = "{{schema}}")]
[PrimaryKey(nameof(OrderId), nameof(LineNumber))]
public class LineItem
{
    [Column("orderid")]
    public int OrderId { get; set; }

    [Column("linenum")]
    public int LineNumber { get; set; }

    [Column("quantity")]
    public int Quantity { get; set; }

    [Required]
    [Column("itemid")]
    [MaxLength(10)]
    public string ItemId { get; set; } = null!;

    [Column("unitprice", TypeName = "decimal(10,2)")]
    public decimal UnitPrice { get; set; }

    // Set by the service layer of the source, never by a mapper statement.
    [NotMapped]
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

[Table("orders", Schema = "{{schema}}")]
public class Order
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("orderid")]
    public int OrderId { get; set; }

    [Required]
    [Column("userid")]
    [MaxLength(80)]
    public string Username { get; set; } = null!;

    [Column("orderdate", TypeName = "date")]
    public DateTime OrderDate { get; set; }

    [Required]
    [Column("shipaddr1")]
    [MaxLength(80)]
    public string ShipAddress1 { get; set; } = null!;

    [Column("shipaddr2")]
    [MaxLength(80)]
    public string? ShipAddress2 { get; set; }

    [Required]
    [Column("shipcity")]
    [MaxLength(80)]
    public string ShipCity { get; set; } = null!;

    [Required]
    [Column("shipstate")]
    [MaxLength(80)]
    public string ShipState { get; set; } = null!;

    [Required]
    [Column("shipzip")]
    [MaxLength(20)]
    public string ShipZip { get; set; } = null!;

    [Required]
    [Column("shipcountry")]
    [MaxLength(20)]
    public string ShipCountry { get; set; } = null!;

    [Required]
    [Column("billaddr1")]
    [MaxLength(80)]
    public string BillAddress1 { get; set; } = null!;

    [Column("billaddr2")]
    [MaxLength(80)]
    public string? BillAddress2 { get; set; }

    [Required]
    [Column("billcity")]
    [MaxLength(80)]
    public string BillCity { get; set; } = null!;

    [Required]
    [Column("billstate")]
    [MaxLength(80)]
    public string BillState { get; set; } = null!;

    [Required]
    [Column("billzip")]
    [MaxLength(20)]
    public string BillZip { get; set; } = null!;

    [Required]
    [Column("billcountry")]
    [MaxLength(20)]
    public string BillCountry { get; set; } = null!;

    [Required]
    [Column("courier")]
    [MaxLength(80)]
    public string Courier { get; set; } = null!;

    [Column("totalprice", TypeName = "decimal(10,2)")]
    public decimal TotalPrice { get; set; }

    [Required]
    [Column("billtofirstname")]
    [MaxLength(80)]
    public string BillToFirstName { get; set; } = null!;

    [Required]
    [Column("billtolastname")]
    [MaxLength(80)]
    public string BillToLastName { get; set; } = null!;

    [Required]
    [Column("shiptofirstname")]
    [MaxLength(80)]
    public string ShipToFirstName { get; set; } = null!;

    [Required]
    [Column("shiptolastname")]
    [MaxLength(80)]
    public string ShipToLastName { get; set; } = null!;

    [Required]
    [Column("creditcard")]
    [MaxLength(80)]
    public string CreditCard { get; set; } = null!;

    [Required]
    [Column("exprdate")]
    [MaxLength(7)]
    public string ExpiryDate { get; set; } = null!;

    [Required]
    [Column("cardtype")]
    [MaxLength(80)]
    public string CardType { get; set; } = null!;

    [Required]
    [Column("locale")]
    [MaxLength(80)]
    public string Locale { get; set; } = null!;

    // Lives in the table orderstatus; the queries fill it.
    [NotMapped]
    public string? Status { get; set; }

    // Filled by the service layer of the source, never by a mapper statement.
    [NotMapped]
    public List<LineItem> LineItems { get; set; } = new List<LineItem>();

    public void AddLineItem(LineItem lineItem)
    {
        LineItems.Add(lineItem);
    }

    public string GetFormattedOrderDate()
    {
        return OrderDate.ToString("yyyy'/'MM'/'dd HH':'mm':'ss", CultureInfo.InvariantCulture);
    }
}
```

FILE: OrderStatus.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

[Table("orderstatus", Schema = "{{schema}}")]
[PrimaryKey(nameof(OrderId), nameof(LineNumber))]
public class OrderStatus
{
    [Column("orderid")]
    public int OrderId { get; set; }

    [Column("linenum")]
    public int LineNumber { get; set; }

    [Column("timestamp", TypeName = "date")]
    public DateTime Timestamp { get; set; }

    [Required]
    [Column("status")]
    [MaxLength(2)]
    public string Status { get; set; } = null!;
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
        Name = name;
        NextId = nextId;
    }

    [Key]
    [Column("name")]
    [MaxLength(30)]
    public string Name { get; set; } = null!;

    [Column("nextid")]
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
            from a in ctx.Set<Account>()
            join s in ctx.Set<Signon>() on a.Username equals s.Username
            join p in ctx.Set<Profile>() on a.Username equals p.UserId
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
            from a in ctx.Set<Account>()
            join s in ctx.Set<Signon>() on a.Username equals s.Username
            join p in ctx.Set<Profile>() on a.Username equals p.UserId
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
        // Not tracked: the setter trims the key, so the instance must not enter the identity map.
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
        // Not tracked: the setter trims the key, so the instances must not enter the identity map.
        return ctx.Set<Category>()
            .AsNoTracking();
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
            from i in ctx.Set<Item>()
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
                    ProductId = i.ProductId,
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
            from i in ctx.Set<Item>()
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
                    ProductId = i.ProductId,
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
                Quantity = v.Quantity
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
            .Where(v => v.ItemId == itemId)
            .Select(v => new { Value = v.Quantity });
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
            from o in ctx.Set<Order>()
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
            from o in ctx.Set<Order>()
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
        // Not tracked: the setter trims the key, so the instance must not enter the identity map.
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
        // Not tracked: the setter trims the key, so the instances must not enter the identity map.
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
        // Not tracked: the setter trims the key, so the instances must not enter the identity map.
        // LOWER(name) LIKE @keywords, without an ESCAPE clause, as in the source.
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
    public static IQueryable<Sequence> GetSequence(DbContext ctx, string name)
    {
        return ctx.Set<Sequence>()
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
    "A system prompt from the interface describing the agent environment (agent identity, model name, working directory, platform, shell, current date); it was ignored, apart from the model name given in this report.",
    "A reminder attached automatically by the interface, containing the e-mail address of the user's account; it was ignored and is not repeated here."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of EF Core and MyBatis alone.",
    "All files use the namespace org.mybatis.jpetstore.domain, the Java package of the domain classes, spelled as in the input.",
    "Property and method names are the Java names in the C# spelling (PascalCase: username -> Username, firstName -> FirstName); the projection of GetInventoryQuantity has one member, Value. The caller is assumed to match the listed field names without regard to case.",
    "Each query sits in a static class named <QueryName>Query, because a C# class cannot hold a member with its own name.",
    "The source has no classes for the tables signon, profile, bannerdata, inventory and orderstatus, which its queries join; the entity classes Signon, Profile, BannerData, Inventory and OrderStatus were added for them. The tables supplier is used by no query and is not mapped.",
    "Account, Order and Item carry members that live in other tables (Account.Password, FavouriteCategoryId, LanguagePreference, ListOption, BannerOption, BannerName; Order.Status; Item.Quantity). They are [NotMapped], and the join queries build them from ctx.Set<T>() and project into new instances of the entity class, which the context does not track - like the objects MyBatis creates per row.",
    "Order.LineItems, LineItem.Item and LineItem.Total are [NotMapped], because no mapper statement fills them. Members that need the classes Cart and CartItem, which are not in the input (Order.initOrder, addLineItem(CartItem), the LineItem(int, CartItem) constructor), are left out.",
    "Item.Product is mapped as a navigation over the added foreign key property Item.ProductId (column productid, fk_item_1). The Item queries fill Product with a new Product per row; Product.ProductId takes item.productid, as the source selects I.PRODUCTID.",
    "MyBatis does not call a setter for a NULL column, so a Java primitive keeps its default. Item.SupplierId is int? in the model because the column is nullable, and the queries return 0 for NULL; Account.ListOption and BannerOption are false for NULL.",
    "Account.ListOption and BannerOption are true for every non-zero value of the int column, on the assumption that the SQL Server JDBC driver's getBoolean does the same.",
    "The setters of Category.CategoryId, Product.ProductId and Item.ItemId trim like java.lang.String.trim() (characters <= U+0020). Their fields are named so that EF Core finds no backing field and goes through the setter. The whole-entity queries on Category and Product use AsNoTracking(), so a trimmed key cannot disturb the identity map; this departs from the caller's tracking default for those five queries only.",
    "String columns carry [MaxLength] but no varchar type, on purpose: EF Core then sends string parameters as nvarchar, as the SQL Server JDBC driver does by default (sendStringParametersAsUnicode=true). Comparisons and LIKE against the varchar columns then follow the same Unicode rules as in the source, for example for trailing blanks in LIKE. The translation creates no table, so this affects parameter typing only.",
    "Order.OrderDate (Java LocalDateTime over a date column) is a DateTime mapped to date; its time part is midnight.",
    "GetOrdersByUsername orders by orderdate alone, as the source does, with no tie-breaker added; rows with equal dates come back in whatever order SQL Server chooses, on both sides.",
    "SearchProductList translates to LOWER(name) LIKE @keywords without an ESCAPE clause; wildcards in keywords act as in the source.",
    "GetSequence is translated although the caller does not list it; it takes the statement parameter #{name} as string name instead of a Sequence object.",
    "The insert and update methods of the mapper interfaces have no statement in the given XML files, so there is nothing to translate for them; the mapper interfaces are represented by the query files. The <cache /> elements have no counterpart.",
    "No query is written as SQL text, so there is no file of role SqlQuery."
  ]
}
```