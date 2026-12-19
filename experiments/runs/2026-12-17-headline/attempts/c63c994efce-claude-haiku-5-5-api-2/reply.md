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

    [Column("email")]
    [MaxLength(80)]
    public string Email { get; set; } = null!;

    [Column("firstname")]
    [MaxLength(80)]
    public string FirstName { get; set; } = null!;

    [Column("lastname")]
    [MaxLength(80)]
    public string LastName { get; set; } = null!;

    [Column("status")]
    [MaxLength(2)]
    public string? Status { get; set; }

    [Column("addr1")]
    [MaxLength(80)]
    public string Address1 { get; set; } = null!;

    [Column("addr2")]
    [MaxLength(40)]
    public string? Address2 { get; set; }

    [Column("city")]
    [MaxLength(80)]
    public string City { get; set; } = null!;

    [Column("state")]
    [MaxLength(80)]
    public string State { get; set; } = null!;

    [Column("zip")]
    [MaxLength(20)]
    public string Zip { get; set; } = null!;

    [Column("country")]
    [MaxLength(20)]
    public string Country { get; set; } = null!;

    [Column("phone")]
    [MaxLength(80)]
    public string Phone { get; set; } = null!;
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

    [Column("langpref")]
    [MaxLength(80)]
    public string LangPref { get; set; } = null!;

    [Column("favcategory")]
    [MaxLength(30)]
    public string? FavCategory { get; set; }

    [Column("mylistopt")]
    public int? MyListOpt { get; set; }

    [Column("banneropt")]
    public int? BannerOpt { get; set; }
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
    public string FavCategory { get; set; } = null!;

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
    [Key]
    [Column("catid")]
    [MaxLength(10)]
    public string CategoryId { get; set; } = null!;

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

namespace org.mybatis.jpetstore.domain;

[Table("product", Schema = "{{schema}}")]
public class Product
{
    [Key]
    [Column("productid")]
    [MaxLength(10)]
    public string ProductId { get; set; } = null!;

    [Column("category")]
    [MaxLength(10)]
    public string CategoryId { get; set; } = null!;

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
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

[Table("item", Schema = "{{schema}}")]
public class Item
{
    [Key]
    [Column("itemid")]
    [MaxLength(10)]
    public string ItemId { get; set; } = null!;

    [Column("productid")]
    [MaxLength(10)]
    public string ProductId { get; set; } = null!;

    [Column("listprice")]
    [Precision(10, 2)]
    public decimal? ListPrice { get; set; }

    [Column("unitcost")]
    [Precision(10, 2)]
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
    public int Qty { get; set; }
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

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
    public string ItemId { get; set; } = null!;

    [Column("quantity")]
    public int Quantity { get; set; }

    [Column("unitprice")]
    [Precision(10, 2)]
    public decimal UnitPrice { get; set; }
}
```

FILE: OrderStatus.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

[PrimaryKey(nameof(OrderId), nameof(LineNumber))]
[Table("orderstatus", Schema = "{{schema}}")]
public class OrderStatus
{
    [Column("orderid")]
    public int OrderId { get; set; }

    [Column("linenum")]
    public int LineNumber { get; set; }

    [Column("timestamp")]
    public DateOnly Timestamp { get; set; }

    [Column("status")]
    [MaxLength(2)]
    public string Status { get; set; } = null!;
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

[Table("orders", Schema = "{{schema}}")]
public class Order
{
    [Key]
    [Column("orderid")]
    public int OrderId { get; set; }

    [Column("userid")]
    [MaxLength(80)]
    public string Username { get; set; } = null!;

    [Column("orderdate")]
    public DateOnly OrderDate { get; set; }

    [Column("shipaddr1")]
    [MaxLength(80)]
    public string ShipAddress1 { get; set; } = null!;

    [Column("shipaddr2")]
    [MaxLength(80)]
    public string? ShipAddress2 { get; set; }

    [Column("shipcity")]
    [MaxLength(80)]
    public string ShipCity { get; set; } = null!;

    [Column("shipstate")]
    [MaxLength(80)]
    public string ShipState { get; set; } = null!;

    [Column("shipzip")]
    [MaxLength(20)]
    public string ShipZip { get; set; } = null!;

    [Column("shipcountry")]
    [MaxLength(20)]
    public string ShipCountry { get; set; } = null!;

    [Column("billaddr1")]
    [MaxLength(80)]
    public string BillAddress1 { get; set; } = null!;

    [Column("billaddr2")]
    [MaxLength(80)]
    public string? BillAddress2 { get; set; }

    [Column("billcity")]
    [MaxLength(80)]
    public string BillCity { get; set; } = null!;

    [Column("billstate")]
    [MaxLength(80)]
    public string BillState { get; set; } = null!;

    [Column("billzip")]
    [MaxLength(20)]
    public string BillZip { get; set; } = null!;

    [Column("billcountry")]
    [MaxLength(20)]
    public string BillCountry { get; set; } = null!;

    [Column("courier")]
    [MaxLength(80)]
    public string Courier { get; set; } = null!;

    [Column("totalprice")]
    [Precision(10, 2)]
    public decimal TotalPrice { get; set; }

    [Column("billtofirstname")]
    [MaxLength(80)]
    public string BillToFirstName { get; set; } = null!;

    [Column("billtolastname")]
    [MaxLength(80)]
    public string BillToLastName { get; set; } = null!;

    [Column("shiptofirstname")]
    [MaxLength(80)]
    public string ShipToFirstName { get; set; } = null!;

    [Column("shiptolastname")]
    [MaxLength(80)]
    public string ShipToLastName { get; set; } = null!;

    [Column("creditcard")]
    [MaxLength(80)]
    public string CreditCard { get; set; } = null!;

    [Column("exprdate")]
    [MaxLength(7)]
    public string ExpiryDate { get; set; } = null!;

    [Column("cardtype")]
    [MaxLength(80)]
    public string CardType { get; set; } = null!;

    [Column("locale")]
    [MaxLength(80)]
    public string Locale { get; set; } = null!;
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
    [MaxLength(30)]
    public string Name { get; set; } = null!;

    [Column("nextid")]
    public int NextId { get; set; }
}
```

FILE: GetAccountByUsernameQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameQuery
{
    public static IQueryable getAccountByUsername(DbContext ctx, string username)
    {
        return from a in ctx.Set<Account>()
               join s in ctx.Set<Signon>() on a.Username equals s.Username
               join p in ctx.Set<Profile>() on a.Username equals p.UserId
               join b in ctx.Set<BannerData>() on p.FavCategory equals b.FavCategory
               where a.Username == username
               select new
               {
                   s.Username,
                   a.Email,
                   a.FirstName,
                   a.LastName,
                   a.Status,
                   a.Address1,
                   a.Address2,
                   a.City,
                   a.State,
                   a.Zip,
                   a.Country,
                   a.Phone,
                   LanguagePreference = p.LangPref,
                   FavouriteCategoryId = p.FavCategory,
                   ListOption = (p.MyListOpt ?? 0) != 0,
                   BannerOption = (p.BannerOpt ?? 0) != 0,
                   b.BannerName
               };
    }
}
```

FILE: GetAccountByUsernameAndPasswordQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static IQueryable getAccountByUsernameAndPassword(DbContext ctx, string username, string password)
    {
        return from a in ctx.Set<Account>()
               join s in ctx.Set<Signon>() on a.Username equals s.Username
               join p in ctx.Set<Profile>() on a.Username equals p.UserId
               join b in ctx.Set<BannerData>() on p.FavCategory equals b.FavCategory
               where a.Username == username && s.Password == password
               select new
               {
                   s.Username,
                   a.Email,
                   a.FirstName,
                   a.LastName,
                   a.Status,
                   a.Address1,
                   a.Address2,
                   a.City,
                   a.State,
                   a.Zip,
                   a.Country,
                   a.Phone,
                   LanguagePreference = p.LangPref,
                   FavouriteCategoryId = p.FavCategory,
                   ListOption = (p.MyListOpt ?? 0) != 0,
                   BannerOption = (p.BannerOpt ?? 0) != 0,
                   b.BannerName
               };
    }
}
```

FILE: GetCategoryQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    public static IQueryable<Category> getCategory(DbContext ctx, string categoryId)
        => ctx.Set<Category>().Where(c => c.CategoryId == categoryId);
}
```

FILE: GetCategoryListQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryListQuery
{
    public static IQueryable<Category> getCategoryList(DbContext ctx)
        => ctx.Set<Category>();
}
```

FILE: GetItemListByProductQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    public static IQueryable getItemListByProduct(DbContext ctx, string productId)
    {
        return from i in ctx.Set<Item>()
               join p in ctx.Set<Product>() on i.ProductId equals p.ProductId
               where i.ProductId == productId
               select new
               {
                   i.ItemId,
                   i.ListPrice,
                   i.UnitCost,
                   i.SupplierId,
                   Product = new
                   {
                       ProductId = i.ProductId,
                       p.Name,
                       p.Description,
                       CategoryId = p.CategoryId
                   },
                   i.Status,
                   i.Attribute1,
                   i.Attribute2,
                   i.Attribute3,
                   i.Attribute4,
                   i.Attribute5
               };
    }
}
```

FILE: GetItemQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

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
                   i.ItemId,
                   i.ListPrice,
                   i.UnitCost,
                   i.SupplierId,
                   Product = new
                   {
                       ProductId = i.ProductId,
                       p.Name,
                       p.Description,
                       CategoryId = p.CategoryId
                   },
                   i.Status,
                   i.Attribute1,
                   i.Attribute2,
                   i.Attribute3,
                   i.Attribute4,
                   i.Attribute5,
                   Quantity = v.Qty
               };
    }
}
```

FILE: GetInventoryQuantityQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    public static IQueryable getInventoryQuantity(DbContext ctx, string itemId)
        => ctx.Set<Inventory>().Where(v => v.ItemId == itemId).Select(v => v.Qty);
}
```

FILE: GetLineItemsByOrderIdQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
    public static IQueryable<LineItem> getLineItemsByOrderId(DbContext ctx, int orderId)
        => ctx.Set<LineItem>().Where(l => l.OrderId == orderId);
}
```

FILE: GetOrderQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    public static IQueryable getOrder(DbContext ctx, int orderId)
    {
        return from o in ctx.Set<Order>()
               join s in ctx.Set<OrderStatus>() on o.OrderId equals s.OrderId
               where o.OrderId == orderId
               select new
               {
                   Order = o,
                   Status = s.Status
               };
    }
}
```

FILE: GetOrdersByUsernameQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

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
                   Order = o,
                   Status = s.Status
               };
    }
}
```

FILE: GetProductQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
    public static IQueryable<Product> getProduct(DbContext ctx, string productId)
        => ctx.Set<Product>().Where(p => p.ProductId == productId);
}
```

FILE: GetProductListByCategoryQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
    public static IQueryable<Product> getProductListByCategory(DbContext ctx, string categoryId)
        => ctx.Set<Product>().Where(p => p.CategoryId == categoryId);
}
```

FILE: SearchProductListQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
    public static IQueryable<Product> searchProductList(DbContext ctx, string keywords)
        => ctx.Set<Product>().Where(p => EF.Functions.Like(p.Name!.ToLower(), keywords));
}
```

FILE: GetSequenceQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    public static IQueryable<Sequence> getSequence(DbContext ctx, Sequence sequence)
        => ctx.Set<Sequence>().Where(s => s.Name == sequence.Name);
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace of the input (org.mybatis.jpetstore.domain) is used for every entity and query file.",
    "Entities are mapped only for the tables the mappers read (account, signon, profile, bannerdata, category, product, item, inventory, lineitem, orders, orderstatus, sequence). The supplier table is not used by any query and has no entity.",
    "Entity property names follow the domain classes where the domain has the property (for example Account.Username mapped to userid); otherwise they follow the column in PascalCase (for example Profile.LangPref, Inventory.Qty, OrderStatus.Timestamp).",
    "Queries that join several tables or return fields from several tables are projections into anonymous types and are typed as the non-generic IQueryable, as the rules require. The domain classes Account, Item and Order are therefore not built as entity instances by these queries.",
    "Each query method keeps its source name (for example getAccountByUsername); each is held in a static class named after it with the suffix Query, since a class and its method cannot share a name.",
    "MyBatis joins written with commas and WHERE conditions are translated to LINQ joins with the same conditions. Inner joins drop rows exactly as the MyBatis statements do, including profile rows whose FAVCATEGORY has no BANNERDATA row.",
    "The MyBatis domain setters that trim categoryId, productId and itemId are not reproduced. The translation assumes the stored key values have no leading or trailing spaces; otherwise the returned key strings could differ.",
    "PROFILE.MYLISTOPT and PROFILE.BANNEROPT are int columns mapped to boolean fields in the domain. The projection uses (value ?? 0) != 0, which gives false for NULL and true for any non-zero value, as JDBC getBoolean does.",
    "ITEM.SUPPLIER is nullable and is projected as int?; MyBatis would leave the primitive int at its default for NULL.",
    "ORDERS.ORDERDATE is a date column and is mapped as DateOnly, not LocalDateTime as in the domain class. The query results keep the same date values.",
    "ORDERSTATUS can hold several rows per order, so getOrder and getOrdersByUsername return one row per joined status row, as the MyBatis joins do. The caller chooses First, Single or a list; MyBatis selectOne would raise an error for more than one row.",
    "getOrder and getOrdersByUsername project the Order entity together with the status column, since the status comes from ORDERSTATUS and the domain Order carries it.",
    "The parameter of getSequence keeps the source type Sequence; the SQL parameter #{name} is read as sequence.Name.",
    "getInventoryQuantity returns the projection of QTY as IQueryable (not IQueryable<int>), as the rules require for projections.",
    "getItemListByProduct and getItem reproduce the bare and aliased columns of the source, including the nested product object built from PRODUCT columns.",
    "searchProductList uses EF.Functions.Like on the lower-cased name, which the database evaluates as LOWER(name) LIKE @keywords. The keywords are passed as the caller supplies them.",
    "String properties are given MaxLength, so EF sends nvarchar parameters against the varchar columns. For these tables the comparisons return the same rows.",
    "NOT NULL columns are non-nullable reference types, so EF Core infers them as required; NULL columns are nullable. decimal(10,2) columns carry the Precision(10, 2) attribute.",
    "Composite keys (lineitem and orderstatus) use the PrimaryKey attribute on the class.",
    "The mapper <cache /> elements have no counterpart in EF Core and are not translated.",
    "The mapper write statements are not translated, as the input's excerpt notes leave them out; no DDL is generated and the existing tables are assumed to exist in the schema {{schema}}.",
    "The table names are written in the lowercase form of the DDL; SQL Server collation is assumed to be case-insensitive, as the MyBatis SQL relies on.",
    "No SQL-text queries are used, so no SqlQuery file is produced.",
    "The result order of getCategoryList, getProductListByCategory and getItemListByProduct is not defined in the input and is not defined here; only getOrdersByUsername has an ORDER BY, which is kept as orderby OrderDate."
  ]
}
```