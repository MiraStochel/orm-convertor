FILE: Account.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("account", Schema = "{{schema}}")]
public class Account
{
    [Key]
    [Required]
    [Column("userid", TypeName = "varchar(80)")]
    public string UserId { get; set; } = null!;

    [Required]
    [Column("email", TypeName = "varchar(80)")]
    public string Email { get; set; } = null!;

    [Required]
    [Column("firstname", TypeName = "varchar(80)")]
    public string FirstName { get; set; } = null!;

    [Required]
    [Column("lastname", TypeName = "varchar(80)")]
    public string LastName { get; set; } = null!;

    [Column("status", TypeName = "varchar(2)")]
    public string? Status { get; set; }

    [Required]
    [Column("addr1", TypeName = "varchar(80)")]
    public string Address1 { get; set; } = null!;

    [Column("addr2", TypeName = "varchar(40)")]
    public string? Address2 { get; set; }

    [Required]
    [Column("city", TypeName = "varchar(80)")]
    public string City { get; set; } = null!;

    [Required]
    [Column("state", TypeName = "varchar(80)")]
    public string State { get; set; } = null!;

    [Required]
    [Column("zip", TypeName = "varchar(20)")]
    public string Zip { get; set; } = null!;

    [Required]
    [Column("country", TypeName = "varchar(20)")]
    public string Country { get; set; } = null!;

    [Required]
    [Column("phone", TypeName = "varchar(80)")]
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
    [Required]
    [Column("username", TypeName = "varchar(25)")]
    public string Username { get; set; } = null!;

    [Required]
    [Column("password", TypeName = "varchar(25)")]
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
    [Required]
    [Column("userid", TypeName = "varchar(80)")]
    public string UserId { get; set; } = null!;

    [Required]
    [Column("langpref", TypeName = "varchar(80)")]
    public string LanguagePreference { get; set; } = null!;

    [Column("favcategory", TypeName = "varchar(30)")]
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
    [Required]
    [Column("favcategory", TypeName = "varchar(80)")]
    public string FavouriteCategoryId { get; set; } = null!;

    [Column("bannername", TypeName = "varchar(255)")]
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
    [Required]
    [Column("catid", TypeName = "varchar(10)")]
    public string CategoryId { get; set; } = null!;

    [Column("name", TypeName = "varchar(80)")]
    public string? Name { get; set; }

    [Column("descn", TypeName = "varchar(255)")]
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
    [Required]
    [Column("productid", TypeName = "varchar(10)")]
    public string ProductId { get; set; } = null!;

    [Required]
    [Column("category", TypeName = "varchar(10)")]
    public string CategoryId { get; set; } = null!;

    [Column("name", TypeName = "varchar(80)")]
    public string? Name { get; set; }

    [Column("descn", TypeName = "varchar(255)")]
    public string? Description { get; set; }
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
    [Key]
    [Required]
    [Column("itemid", TypeName = "varchar(10)")]
    public string ItemId { get; set; } = null!;

    [Required]
    [Column("productid", TypeName = "varchar(10)")]
    public string ProductId { get; set; } = null!;

    [Column("listprice", TypeName = "decimal(10,2)")]
    public decimal? ListPrice { get; set; }

    [Column("unitcost", TypeName = "decimal(10,2)")]
    public decimal? UnitCost { get; set; }

    [Column("supplier")]
    public int? SupplierId { get; set; }

    [Column("status", TypeName = "varchar(2)")]
    public string? Status { get; set; }

    [Column("attr1", TypeName = "varchar(80)")]
    public string? Attribute1 { get; set; }

    [Column("attr2", TypeName = "varchar(80)")]
    public string? Attribute2 { get; set; }

    [Column("attr3", TypeName = "varchar(80)")]
    public string? Attribute3 { get; set; }

    [Column("attr4", TypeName = "varchar(80)")]
    public string? Attribute4 { get; set; }

    [Column("attr5", TypeName = "varchar(80)")]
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
    [Required]
    [Column("itemid", TypeName = "varchar(10)")]
    public string ItemId { get; set; } = null!;

    [Column("qty")]
    public int Qty { get; set; }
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
    public int Suppid { get; set; }

    [Column("name", TypeName = "varchar(80)")]
    public string? Name { get; set; }

    [Required]
    [Column("status", TypeName = "varchar(2)")]
    public string Status { get; set; } = null!;

    [Column("addr1", TypeName = "varchar(80)")]
    public string? Addr1 { get; set; }

    [Column("addr2", TypeName = "varchar(80)")]
    public string? Addr2 { get; set; }

    [Column("city", TypeName = "varchar(80)")]
    public string? City { get; set; }

    [Column("state", TypeName = "varchar(80)")]
    public string? State { get; set; }

    [Column("zip", TypeName = "varchar(5)")]
    public string? Zip { get; set; }

    [Column("phone", TypeName = "varchar(80)")]
    public string? Phone { get; set; }
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("orders", Schema = "{{schema}}")]
public class Order
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("orderid")]
    public int OrderId { get; set; }

    [Required]
    [Column("userid", TypeName = "varchar(80)")]
    public string Username { get; set; } = null!;

    [Required]
    [Column("orderdate", TypeName = "date")]
    public DateOnly OrderDate { get; set; }

    [Required]
    [Column("shipaddr1", TypeName = "varchar(80)")]
    public string ShipAddress1 { get; set; } = null!;

    [Column("shipaddr2", TypeName = "varchar(80)")]
    public string? ShipAddress2 { get; set; }

    [Required]
    [Column("shipcity", TypeName = "varchar(80)")]
    public string ShipCity { get; set; } = null!;

    [Required]
    [Column("shipstate", TypeName = "varchar(80)")]
    public string ShipState { get; set; } = null!;

    [Required]
    [Column("shipzip", TypeName = "varchar(20)")]
    public string ShipZip { get; set; } = null!;

    [Required]
    [Column("shipcountry", TypeName = "varchar(20)")]
    public string ShipCountry { get; set; } = null!;

    [Required]
    [Column("billaddr1", TypeName = "varchar(80)")]
    public string BillAddress1 { get; set; } = null!;

    [Column("billaddr2", TypeName = "varchar(80)")]
    public string? BillAddress2 { get; set; }

    [Required]
    [Column("billcity", TypeName = "varchar(80)")]
    public string BillCity { get; set; } = null!;

    [Required]
    [Column("billstate", TypeName = "varchar(80)")]
    public string BillState { get; set; } = null!;

    [Required]
    [Column("billzip", TypeName = "varchar(20)")]
    public string BillZip { get; set; } = null!;

    [Required]
    [Column("billcountry", TypeName = "varchar(20)")]
    public string BillCountry { get; set; } = null!;

    [Required]
    [Column("courier", TypeName = "varchar(80)")]
    public string Courier { get; set; } = null!;

    [Required]
    [Column("totalprice", TypeName = "decimal(10,2)")]
    public decimal TotalPrice { get; set; }

    [Required]
    [Column("billtofirstname", TypeName = "varchar(80)")]
    public string BillToFirstName { get; set; } = null!;

    [Required]
    [Column("billtolastname", TypeName = "varchar(80)")]
    public string BillToLastName { get; set; } = null!;

    [Required]
    [Column("shiptofirstname", TypeName = "varchar(80)")]
    public string ShipToFirstName { get; set; } = null!;

    [Required]
    [Column("shiptolastname", TypeName = "varchar(80)")]
    public string ShipToLastName { get; set; } = null!;

    [Required]
    [Column("creditcard", TypeName = "varchar(80)")]
    public string CreditCard { get; set; } = null!;

    [Required]
    [Column("exprdate", TypeName = "varchar(7)")]
    public string ExpiryDate { get; set; } = null!;

    [Required]
    [Column("cardtype", TypeName = "varchar(80)")]
    public string CardType { get; set; } = null!;

    [Required]
    [Column("locale", TypeName = "varchar(80)")]
    public string Locale { get; set; } = null!;
}
```

FILE: OrderStatus.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

[Table("orderstatus", Schema = "{{schema}}")]
[PrimaryKey(nameof(OrderId), nameof(LineNumber))]
public class OrderStatus
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("orderid")]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("linenum")]
    public int LineNumber { get; set; }

    [Required]
    [Column("timestamp", TypeName = "date")]
    public DateOnly Timestamp { get; set; }

    [Required]
    [Column("status", TypeName = "varchar(2)")]
    public string Status { get; set; } = null!;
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("orderid")]
    public int OrderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("linenum")]
    public int LineNumber { get; set; }

    [Required]
    [Column("itemid", TypeName = "varchar(10)")]
    public string ItemId { get; set; } = null!;

    [Column("quantity")]
    public int Quantity { get; set; }

    [Column("unitprice", TypeName = "decimal(10,2)")]
    public decimal UnitPrice { get; set; }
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
    [Required]
    [Column("name", TypeName = "varchar(30)")]
    public string Name { get; set; } = null!;

    [Column("nextid")]
    public int NextId { get; set; }
}
```

FILE: GetAccountByUsername.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameQuery
{
    public static IQueryable GetAccountByUsername(DbContext ctx, string username)
    {
        return
            from a in ctx.Set<Account>()
            join s in ctx.Set<Signon>() on a.UserId equals s.Username
            join p in ctx.Set<Profile>() on a.UserId equals p.UserId
            join b in ctx.Set<BannerData>() on p.FavouriteCategoryId equals b.FavouriteCategoryId
            where a.UserId == username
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

FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static IQueryable GetAccountByUsernameAndPassword(DbContext ctx, string username, string password)
    {
        return
            from a in ctx.Set<Account>()
            join s in ctx.Set<Signon>() on a.UserId equals s.Username
            join p in ctx.Set<Profile>() on a.UserId equals p.UserId
            join b in ctx.Set<BannerData>() on p.FavouriteCategoryId equals b.FavouriteCategoryId
            where a.UserId == username && s.Password == password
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

FILE: GetCategory.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    public static IQueryable<Category> GetCategory(DbContext ctx, string categoryId)
    {
        return ctx.Set<Category>().Where(c => c.CategoryId == categoryId);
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
        return ctx.Set<Category>();
    }
}
```

FILE: GetItemListByProduct.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    public static IQueryable GetItemListByProduct(DbContext ctx, string productId)
    {
        return
            from i in ctx.Set<Item>()
            join p in ctx.Set<Product>() on i.ProductId equals p.ProductId
            where i.ProductId == productId
            select new
            {
                ItemId = i.ItemId,
                ListPrice = i.ListPrice,
                UnitCost = i.UnitCost,
                SupplierId = i.SupplierId,
                Product = new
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
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    public static IQueryable GetItem(DbContext ctx, string itemId)
    {
        return
            from i in ctx.Set<Item>()
            join v in ctx.Set<Inventory>() on i.ItemId equals v.ItemId
            join p in ctx.Set<Product>() on i.ProductId equals p.ProductId
            where i.ItemId == itemId
            select new
            {
                ItemId = i.ItemId,
                ListPrice = i.ListPrice,
                UnitCost = i.UnitCost,
                SupplierId = i.SupplierId,
                Product = new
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
                Quantity = v.Qty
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
            .Where(v => v.ItemId == itemId)
            .Select(v => v.Qty);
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
        return ctx.Set<LineItem>().Where(l => l.OrderId == orderId);
    }
}
```

FILE: GetOrder.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    public static IQueryable GetOrder(DbContext ctx, int orderId)
    {
        return
            from o in ctx.Set<Order>()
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

FILE: GetOrdersByUsername.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    public static IQueryable GetOrdersByUsername(DbContext ctx, string username)
    {
        return
            from o in ctx.Set<Order>()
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

FILE: GetProduct.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
    public static IQueryable<Product> GetProduct(DbContext ctx, string productId)
    {
        return ctx.Set<Product>().Where(p => p.ProductId == productId);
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
        return ctx.Set<Product>().Where(p => p.CategoryId == categoryId);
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
        return ctx.Set<Product>().Where(p => EF.Functions.Like(p.Name!.ToLower(), keywords));
    }
}
```

FILE: GetSequence.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    public static IQueryable<Sequence> GetSequence(DbContext ctx, Sequence sequence)
    {
        return ctx.Set<Sequence>().Where(s => s.Name == sequence.Name);
    }
}
```

REPORT:
```json
{
  "model": "Claude, an Anthropic model (exact version not stated by me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Write statements (insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, updateInventoryQuantity, insertLineItem, insertOrder, insertOrderStatus, updateSequence) are not translated: they are not queries, the query shape returns IQueryable, and the input XML files already leave them out.",
    "All queries are written in LINQ; no SqlQuery file was needed.",
    "Member and method names are PascalCase versions of the input names (categoryId becomes CategoryId, getCategory becomes GetCategory); parameter names are kept as the input gives them.",
    "Each query method is in its own static class named <Method>Query, because each file holds one class.",
    "Entity classes are one per table, in the namespace org.mybatis.jpetstore.domain of the input. Where the input has a domain class for the table, the name is kept (Account, Category, Item, LineItem, Order, Product, Sequence); the others are named Supplier, Signon, Profile, BannerData, OrderStatus and Inventory.",
    "The schema {{schema}} is written literally in every [Table] attribute.",
    "Entity classes have no navigation properties; every join is written explicitly as an inner join with the join conditions of the source.",
    "Column types are fixed with TypeName (varchar(n), decimal(10,2), date) so that the SQL types match the tables; varchar columns are not mapped to nvarchar. Dates map to DateOnly.",
    "Non-null string columns carry [Required] and a non-nullable C# type; nullable columns are nullable C# types. Nullable int columns (supplier, mylistopt, banneropt) are int?.",
    "Integer keys (supplier.suppid, orders.orderid, and the parts of the two composite keys) are marked DatabaseGenerated None, because the DDL declares no identity columns.",
    "Composite keys use [PrimaryKey] on the class, for lineitem (orderid, linenum) and orderstatus (orderid, linenum).",
    "Projections (getAccountByUsername, getAccountByUsernameAndPassword, getItemListByProduct, getItem, getOrder, getOrdersByUsername, getInventoryQuantity) return non-generic IQueryable of anonymous types. No DTO class was added, because a class without a key would be registered as an entity type by the caller.",
    "getItemListByProduct and getItem nest the product fields under Product, with product.productId read from ITEM.PRODUCTID, as the source aliases do.",
    "getOrder and getOrdersByUsername join ORDERSTATUS on orderid only, as the source does, so an order yields one row for each status line. getOrdersByUsername orders by ORDERDATE.",
    "getSequence takes the Sequence entity as its parameter named sequence and filters on sequence.Name, because the source reads #{name} from that object.",
    "getInventoryQuantity returns the scalar QTY as IQueryable of int, which the caller types as IQueryable.",
    "searchProductList uses EF.Functions.Like(lower(name), keywords); the keywords carry their wildcards from the caller, as in the source. The null-forgiving operator is used only for the compiler; the translation of ToLower is LOWER(), which yields the same NULL behaviour.",
    "The queries are not marked AsNoTracking; the caller may add it.",
    "The Java domain-only parts (CartItem, Cart, constructors, LineItem.total, toString, the trim in setters, the Account and Order bean helpers) are not translated; they are not data access.",
    "The entity files use the attribute namespaces of System.ComponentModel.DataAnnotations and System.ComponentModel.DataAnnotations.Schema; the composite-key files add Microsoft.EntityFrameworkCore for [PrimaryKey].",
    "The translation was not compiled or run; it relies on the Entity Framework Core 10 LINQ translation of joins, anonymous projections, ToLower and EF.Functions.Like."
  ]
}
```