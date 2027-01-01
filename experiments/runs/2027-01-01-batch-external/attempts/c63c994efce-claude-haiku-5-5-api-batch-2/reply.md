FILE: Account.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("account", Schema = "{{schema}}")]
public class Account
{
    [Key]
    [Column("userid")]
    [MaxLength(80)]
    public string Username { get; set; } = string.Empty;

    [NotMapped]
    public string? Password { get; set; }

    [Column("email")]
    [MaxLength(80)]
    public string Email { get; set; } = string.Empty;

    [Column("firstname")]
    [MaxLength(80)]
    public string FirstName { get; set; } = string.Empty;

    [Column("lastname")]
    [MaxLength(80)]
    public string LastName { get; set; } = string.Empty;

    [Column("status")]
    [MaxLength(2)]
    public string? Status { get; set; }

    [Column("addr1")]
    [MaxLength(80)]
    public string Address1 { get; set; } = string.Empty;

    [Column("addr2")]
    [MaxLength(40)]
    public string? Address2 { get; set; }

    [Column("city")]
    [MaxLength(80)]
    public string City { get; set; } = string.Empty;

    [Column("state")]
    [MaxLength(80)]
    public string State { get; set; } = string.Empty;

    [Column("zip")]
    [MaxLength(20)]
    public string Zip { get; set; } = string.Empty;

    [Column("country")]
    [MaxLength(20)]
    public string Country { get; set; } = string.Empty;

    [Column("phone")]
    [MaxLength(80)]
    public string Phone { get; set; } = string.Empty;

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

namespace Shop;

[Table("signon", Schema = "{{schema}}")]
public class Signon
{
    [Key]
    [Column("username")]
    [MaxLength(25)]
    public string Username { get; set; } = string.Empty;

    [Column("password")]
    [MaxLength(25)]
    public string Password { get; set; } = string.Empty;
}
```

FILE: Profile.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("profile", Schema = "{{schema}}")]
public class Profile
{
    [Key]
    [Column("userid")]
    [MaxLength(80)]
    public string UserId { get; set; } = string.Empty;

    [Column("langpref")]
    [MaxLength(80)]
    public string LangPref { get; set; } = string.Empty;

    [Column("favcategory")]
    [MaxLength(30)]
    public string? FavCategory { get; set; }

    [Column("mylistopt")]
    public int? ListOpt { get; set; }

    [Column("banneropt")]
    public int? BannerOpt { get; set; }
}
```

FILE: BannerData.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("bannerdata", Schema = "{{schema}}")]
public class BannerData
{
    [Key]
    [Column("favcategory")]
    [MaxLength(80)]
    public string FavCategory { get; set; } = string.Empty;

    [Column("bannername")]
    [MaxLength(255)]
    public string? BannerName { get; set; }
}
```

FILE: Category.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("category", Schema = "{{schema}}")]
public class Category
{
    [Key]
    [Column("catid")]
    [MaxLength(10)]
    public string CategoryId { get; set; } = string.Empty;

    [Column("name")]
    [MaxLength(80)]
    public string? Name { get; set; }

    [Column("descn")]
    [MaxLength(255)]
    public string? Description { get; set; }
}
```

FILE: Product.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("product", Schema = "{{schema}}")]
public class Product
{
    [Key]
    [Column("productid")]
    [MaxLength(10)]
    public string ProductId { get; set; } = string.Empty;

    [Column("category")]
    [MaxLength(10)]
    public string CategoryId { get; set; } = string.Empty;

    [Column("name")]
    [MaxLength(80)]
    public string? Name { get; set; }

    [Column("descn")]
    [MaxLength(255)]
    public string? Description { get; set; }
}
```

FILE: Item.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("item", Schema = "{{schema}}")]
public class Item
{
    [Key]
    [Column("itemid")]
    [MaxLength(10)]
    public string ItemId { get; set; } = string.Empty;

    [Column("productid")]
    [MaxLength(10)]
    public string ProductId { get; set; } = string.Empty;

    [Column("listprice", TypeName = "decimal(10,2)")]
    public decimal? ListPrice { get; set; }

    [Column("unitcost", TypeName = "decimal(10,2)")]
    public decimal? UnitCost { get; set; }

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

    [NotMapped]
    public int Quantity { get; set; }

    [NotMapped]
    public Product? Product { get; set; }
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[PrimaryKey(nameof(OrderId), nameof(LineNumber))]
[Table("lineitem", Schema = "{{schema}}")]
public class LineItem
{
    [Column("orderid")]
    public int OrderId { get; set; }

    [Column("linenum")]
    public int LineNumber { get; set; }

    [Column("itemid")]
    [MaxLength(10)]
    public string ItemId { get; set; } = string.Empty;

    [Column("quantity")]
    public int Quantity { get; set; }

    [Column("unitprice", TypeName = "decimal(10,2)")]
    public decimal UnitPrice { get; set; }

    [NotMapped]
    public decimal? Total { get; set; }

    [NotMapped]
    public Item? Item { get; set; }
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("orders", Schema = "{{schema}}")]
public class Order
{
    [Key]
    [Column("orderid")]
    public int OrderId { get; set; }

    [Column("userid")]
    [MaxLength(80)]
    public string Username { get; set; } = string.Empty;

    [Column("orderdate", TypeName = "date")]
    public DateTime OrderDate { get; set; }

    [Column("shipaddr1")]
    [MaxLength(80)]
    public string ShipAddress1 { get; set; } = string.Empty;

    [Column("shipaddr2")]
    [MaxLength(80)]
    public string? ShipAddress2 { get; set; }

    [Column("shipcity")]
    [MaxLength(80)]
    public string ShipCity { get; set; } = string.Empty;

    [Column("shipstate")]
    [MaxLength(80)]
    public string ShipState { get; set; } = string.Empty;

    [Column("shipzip")]
    [MaxLength(20)]
    public string ShipZip { get; set; } = string.Empty;

    [Column("shipcountry")]
    [MaxLength(20)]
    public string ShipCountry { get; set; } = string.Empty;

    [Column("billaddr1")]
    [MaxLength(80)]
    public string BillAddress1 { get; set; } = string.Empty;

    [Column("billaddr2")]
    [MaxLength(80)]
    public string? BillAddress2 { get; set; }

    [Column("billcity")]
    [MaxLength(80)]
    public string BillCity { get; set; } = string.Empty;

    [Column("billstate")]
    [MaxLength(80)]
    public string BillState { get; set; } = string.Empty;

    [Column("billzip")]
    [MaxLength(20)]
    public string BillZip { get; set; } = string.Empty;

    [Column("billcountry")]
    [MaxLength(20)]
    public string BillCountry { get; set; } = string.Empty;

    [Column("courier")]
    [MaxLength(80)]
    public string Courier { get; set; } = string.Empty;

    [Column("totalprice", TypeName = "decimal(10,2)")]
    public decimal TotalPrice { get; set; }

    [Column("billtofirstname")]
    [MaxLength(80)]
    public string BillToFirstName { get; set; } = string.Empty;

    [Column("billtolastname")]
    [MaxLength(80)]
    public string BillToLastName { get; set; } = string.Empty;

    [Column("shiptofirstname")]
    [MaxLength(80)]
    public string ShipToFirstName { get; set; } = string.Empty;

    [Column("shiptolastname")]
    [MaxLength(80)]
    public string ShipToLastName { get; set; } = string.Empty;

    [Column("creditcard")]
    [MaxLength(80)]
    public string CreditCard { get; set; } = string.Empty;

    [Column("exprdate")]
    [MaxLength(7)]
    public string ExpiryDate { get; set; } = string.Empty;

    [Column("cardtype")]
    [MaxLength(80)]
    public string CardType { get; set; } = string.Empty;

    [Column("locale")]
    [MaxLength(80)]
    public string Locale { get; set; } = string.Empty;

    [NotMapped]
    public string? Status { get; set; }

    [NotMapped]
    public List<LineItem> LineItems { get; set; } = new List<LineItem>();
}
```

FILE: OrderStatus.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[PrimaryKey(nameof(OrderId), nameof(LineNum))]
[Table("orderstatus", Schema = "{{schema}}")]
public class OrderStatus
{
    [Column("orderid")]
    public int OrderId { get; set; }

    [Column("linenum")]
    public int LineNum { get; set; }

    [Column("status")]
    [MaxLength(2)]
    public string Status { get; set; } = string.Empty;
}
```

FILE: Inventory.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("inventory", Schema = "{{schema}}")]
public class Inventory
{
    [Key]
    [Column("itemid")]
    [MaxLength(10)]
    public string ItemId { get; set; } = string.Empty;

    [Column("qty")]
    public int Qty { get; set; }
}
```

FILE: Sequence.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("sequence", Schema = "{{schema}}")]
public class Sequence
{
    [Key]
    [Column("name")]
    [MaxLength(30)]
    public string Name { get; set; } = string.Empty;

    [Column("nextid")]
    public int NextId { get; set; }
}
```

FILE: GetAccountByUsername.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetAccountByUsernameQuery
{
    public static IQueryable<Account> GetAccountByUsername(DbContext ctx, string username)
    {
        return from a in ctx.Set<Account>()
               join s in ctx.Set<Signon>() on a.Username equals s.Username
               join p in ctx.Set<Profile>() on a.Username equals p.UserId
               join b in ctx.Set<BannerData>() on p.FavCategory equals b.FavCategory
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
                   LanguagePreference = p.LangPref,
                   FavouriteCategoryId = p.FavCategory,
                   ListOption = (p.ListOpt ?? 0) != 0,
                   BannerOption = (p.BannerOpt ?? 0) != 0,
                   BannerName = b.BannerName
               };
    }
}
```

FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static IQueryable<Account> GetAccountByUsernameAndPassword(DbContext ctx, string username, string password)
    {
        return from a in ctx.Set<Account>()
               join s in ctx.Set<Signon>() on a.Username equals s.Username
               join p in ctx.Set<Profile>() on a.Username equals p.UserId
               join b in ctx.Set<BannerData>() on p.FavCategory equals b.FavCategory
               where a.Username == username
                     && s.Password == password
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
                   LanguagePreference = p.LangPref,
                   FavouriteCategoryId = p.FavCategory,
                   ListOption = (p.ListOpt ?? 0) != 0,
                   BannerOption = (p.BannerOpt ?? 0) != 0,
                   BannerName = b.BannerName
               };
    }
}
```

FILE: GetCategory.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetCategoryQuery
{
    public static IQueryable<Category> GetCategory(DbContext ctx, string categoryId)
    {
        return ctx.Set<Category>()
            .Where(c => c.CategoryId == categoryId)
            .Select(c => new Category
            {
                CategoryId = c.CategoryId.Trim(),
                Name = c.Name,
                Description = c.Description
            });
    }
}
```

FILE: GetCategoryList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetCategoryListQuery
{
    public static IQueryable<Category> GetCategoryList(DbContext ctx)
    {
        return ctx.Set<Category>()
            .Select(c => new Category
            {
                CategoryId = c.CategoryId.Trim(),
                Name = c.Name,
                Description = c.Description
            });
    }
}
```

FILE: GetItemListByProduct.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetItemListByProductQuery
{
    public static IQueryable<Item> GetItemListByProduct(DbContext ctx, string productId)
    {
        return from i in ctx.Set<Item>()
               join p in ctx.Set<Product>() on i.ProductId equals p.ProductId
               where i.ProductId == productId
               select new Item
               {
                   ItemId = i.ItemId.Trim(),
                   ProductId = i.ProductId.Trim(),
                   ListPrice = i.ListPrice,
                   UnitCost = i.UnitCost,
                   SupplierId = i.SupplierId ?? 0,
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
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetItemQuery
{
    public static IQueryable<Item> GetItem(DbContext ctx, string itemId)
    {
        return from i in ctx.Set<Item>()
               join v in ctx.Set<Inventory>() on i.ItemId equals v.ItemId
               join p in ctx.Set<Product>() on i.ProductId equals p.ProductId
               where i.ItemId == itemId
               select new Item
               {
                   ItemId = i.ItemId.Trim(),
                   ProductId = i.ProductId.Trim(),
                   ListPrice = i.ListPrice,
                   UnitCost = i.UnitCost,
                   SupplierId = i.SupplierId ?? 0,
                   Status = i.Status,
                   Attribute1 = i.Attribute1,
                   Attribute2 = i.Attribute2,
                   Attribute3 = i.Attribute3,
                   Attribute4 = i.Attribute4,
                   Attribute5 = i.Attribute5,
                   Quantity = v.Qty
               };
    }
}
```

FILE: GetInventoryQuantity.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetInventoryQuantityQuery
{
    public static IQueryable GetInventoryQuantity(DbContext ctx, string itemId)
    {
        return ctx.Set<Inventory>()
            .Where(v => v.ItemId == itemId)
            .Select(v => new { value = v.Qty });
    }
}
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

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
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetOrderQuery
{
    public static IQueryable<Order> GetOrder(DbContext ctx, int orderId)
    {
        return from o in ctx.Set<Order>()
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
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetOrdersByUsernameQuery
{
    public static IQueryable<Order> GetOrdersByUsername(DbContext ctx, string username)
    {
        return from o in ctx.Set<Order>()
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
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetProductQuery
{
    public static IQueryable<Product> GetProduct(DbContext ctx, string productId)
    {
        return ctx.Set<Product>()
            .Where(p => p.ProductId == productId)
            .Select(p => new Product
            {
                ProductId = p.ProductId.Trim(),
                CategoryId = p.CategoryId,
                Name = p.Name,
                Description = p.Description
            });
    }
}
```

FILE: GetProductListByCategory.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetProductListByCategoryQuery
{
    public static IQueryable<Product> GetProductListByCategory(DbContext ctx, string categoryId)
    {
        return ctx.Set<Product>()
            .Where(p => p.CategoryId == categoryId)
            .Select(p => new Product
            {
                ProductId = p.ProductId.Trim(),
                CategoryId = p.CategoryId,
                Name = p.Name,
                Description = p.Description
            });
    }
}
```

FILE: SearchProductList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class SearchProductListQuery
{
    public static IQueryable<Product> SearchProductList(DbContext ctx, string keywords)
    {
        return ctx.Set<Product>()
            .Where(p => EF.Functions.Like(p.Name!.ToLower(), keywords))
            .Select(p => new Product
            {
                ProductId = p.ProductId.Trim(),
                CategoryId = p.CategoryId,
                Name = p.Name,
                Description = p.Description
            });
    }
}
```

FILE: GetSequence.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetSequenceQuery
{
    public static IQueryable<Sequence> GetSequence(DbContext ctx, Sequence sequence)
    {
        return ctx.Set<Sequence>()
            .Where(s => s.Name == sequence.Name);
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The write statements of the source (insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, insertLineItem, insertOrder, insertOrderStatus, updateInventoryQuantity, updateSequence) are not translated: they are not queries, each file must be an IQueryable query that does not run, and the caller runs none of them.",
    "Domain behaviour of the Java classes (the LineItem constructors and total calculation, Order.initOrder, addLineItem, getFormattedOrderDate, toString methods, Sequence constructors) is not translated; only the properties are. Cart and CartItem are referenced by the Java source but are not among the input files.",
    "Item.product, LineItem.item, LineItem.total and Order.lineItems are kept as NotMapped properties that the queries leave at their defaults (null or empty list). The listed fields do not include them, so Item.product is not filled from the product columns as the MyBatis mapping would fill it.",
    "Account is the entity of the account table. The profile and bannerdata columns of the joins become NotMapped properties set in the query projection. This relies on EF Core translating a member-init projection into an entity type with unmapped members; it was not verified by running the code.",
    "Account.Password is NotMapped and stays null, as in the source, because the source query does not select the password column.",
    "Trimming: the Java setters of Category.categoryId, Item.itemId and Product.productId call trim(). The queries reproduce this with string.Trim() in the projection (SQL TRIM, or LTRIM and RTRIM, which remove spaces only, whereas Java trim also removes control characters up to code point 32). The WHERE clauses compare the untrimmed column, as the source does.",
    "Account.ListOption and Account.BannerOption: a null or zero value of mylistopt or banneropt gives false and any other value gives true, which matches the Java null skip and the BooleanTypeHandler.",
    "Item.SupplierId is int in Java, but the supplier column is nullable. The entity property is int? and the projection uses ?? 0, which gives the Java default for a null.",
    "Item.ProductId is mapped to productid, although the Java Item has no such field. It is needed for the join with product, and it carries the same value as the Java product.productId.",
    "Order.OrderDate is a DateTime mapped to a date column (TypeName date), the equivalent of the Java LocalDateTime read from a DATE column, with a time part of zero.",
    "getOrdersByUsername orders by orderdate only, as the source does. Rows with equal orderdate, and several orderstatus rows of one order, have no defined relative order in the source either, so the order among such rows is not fixed by this translation.",
    "getOrder and getOrdersByUsername join orderstatus without removing duplicates, so they return one row per orderstatus row, as the source SQL does. The Java single-object getOrder would fail on more than one row; the translation returns all rows.",
    "searchProductList passes keywords unchanged as a LIKE pattern without an ESCAPE clause, as the source does. The matched text is LOWER(name), written as ToLower(). Null names do not match, as in the source.",
    "getInventoryQuantity returns an anonymous type with the member value through a non-generic IQueryable return type. A named class would be a public type outside the entity files, and the form allows an anonymous type.",
    "getSequence is translated although the call list does not name it. Its parameter is the Sequence entity, and the source placeholder name reads the Sequence.Name property.",
    "Strings are mapped with MaxLength only, so EF Core sends nvarchar parameters, as the Java driver does. Column types remain the declared varchar types. Only decimal(10,2) and date carry an explicit TypeName.",
    "Nullability follows the schema: a NOT NULL column maps to a non-nullable CLR type, a nullable column to a nullable one. No entity has a navigation property, so EF Core discovers no relationship by convention, and every join is an explicit LINQ join.",
    "Columns not used by the queries are not mapped: the supplier table has no entity, and orderstatus.timestamp is not mapped. All other columns of the tables used by the queries are mapped.",
    "Query classes are named by adding Query to the method name, one per file, in namespace Shop. Each entity class is registered by the caller, and each has a key, either a single property or a composite key declared with PrimaryKey.",
    "Projections into entity types keep the key of the entity, so tracking identities are the trimmed key values. The MyBatis second-level cache element and the session settings of the source are not reproduced; the caller's context settings govern the behaviour.",
    "Non-nullable string properties start as empty strings. The projections overwrite these defaults for the listed fields, so no Java-visible null is replaced by an empty string in the query results."
  ]
}
```