FILE: Account.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("account", Schema = "{{schema}}")]
public class Account
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Required]
    [Column("userid", TypeName = "varchar(80)")]
    public string username { get; set; } = null!;

    [Required]
    [Column("email", TypeName = "varchar(80)")]
    public string email { get; set; } = null!;

    [Required]
    [Column("firstname", TypeName = "varchar(80)")]
    public string firstName { get; set; } = null!;

    [Required]
    [Column("lastname", TypeName = "varchar(80)")]
    public string lastName { get; set; } = null!;

    [Column("status", TypeName = "varchar(2)")]
    public string? status { get; set; }

    [Required]
    [Column("addr1", TypeName = "varchar(80)")]
    public string address1 { get; set; } = null!;

    [Column("addr2", TypeName = "varchar(40)")]
    public string? address2 { get; set; }

    [Required]
    [Column("city", TypeName = "varchar(80)")]
    public string city { get; set; } = null!;

    [Required]
    [Column("state", TypeName = "varchar(80)")]
    public string state { get; set; } = null!;

    [Required]
    [Column("zip", TypeName = "varchar(20)")]
    public string zip { get; set; } = null!;

    [Required]
    [Column("country", TypeName = "varchar(20)")]
    public string country { get; set; } = null!;

    [Required]
    [Column("phone", TypeName = "varchar(80)")]
    public string phone { get; set; } = null!;
}
```

FILE: Bannerdata.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("bannerdata", Schema = "{{schema}}")]
public class Bannerdata
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Required]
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
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Required]
    [Column("catid", TypeName = "varchar(10)")]
    public string categoryId { get; set; } = null!;

    [Column("name", TypeName = "varchar(80)")]
    public string? name { get; set; }

    [Column("descn", TypeName = "varchar(255)")]
    public string? description { get; set; }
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Required]
    [Column("itemid", TypeName = "varchar(10)")]
    public string itemId { get; set; } = null!;

    [Column("qty")]
    public int qty { get; set; }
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Required]
    [Column("itemid", TypeName = "varchar(10)")]
    public string itemId { get; set; } = null!;

    [Required]
    [Column("productid", TypeName = "varchar(10)")]
    public string productId { get; set; } = null!;

    [Column("listprice", TypeName = "decimal(10,2)")]
    public decimal? listPrice { get; set; }

    [Column("unitcost", TypeName = "decimal(10,2)")]
    public decimal? unitCost { get; set; }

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
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

[Table("lineitem", Schema = "{{schema}}")]
[PrimaryKey("orderId", "lineNumber")]
public class LineItem
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("orderid")]
    public int orderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("linenum")]
    public int lineNumber { get; set; }

    [Required]
    [Column("itemid", TypeName = "varchar(10)")]
    public string itemId { get; set; } = null!;

    [Column("quantity")]
    public int quantity { get; set; }

    [Column("unitprice", TypeName = "decimal(10,2)")]
    public decimal unitPrice { get; set; }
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
    public int orderId { get; set; }

    [Required]
    [Column("userid", TypeName = "varchar(80)")]
    public string username { get; set; } = null!;

    [Required]
    [Column("orderdate", TypeName = "date")]
    public DateOnly orderDate { get; set; }

    [Required]
    [Column("shipaddr1", TypeName = "varchar(80)")]
    public string shipAddress1 { get; set; } = null!;

    [Column("shipaddr2", TypeName = "varchar(80)")]
    public string? shipAddress2 { get; set; }

    [Required]
    [Column("shipcity", TypeName = "varchar(80)")]
    public string shipCity { get; set; } = null!;

    [Required]
    [Column("shipstate", TypeName = "varchar(80)")]
    public string shipState { get; set; } = null!;

    [Required]
    [Column("shipzip", TypeName = "varchar(20)")]
    public string shipZip { get; set; } = null!;

    [Required]
    [Column("shipcountry", TypeName = "varchar(20)")]
    public string shipCountry { get; set; } = null!;

    [Required]
    [Column("billaddr1", TypeName = "varchar(80)")]
    public string billAddress1 { get; set; } = null!;

    [Column("billaddr2", TypeName = "varchar(80)")]
    public string? billAddress2 { get; set; }

    [Required]
    [Column("billcity", TypeName = "varchar(80)")]
    public string billCity { get; set; } = null!;

    [Required]
    [Column("billstate", TypeName = "varchar(80)")]
    public string billState { get; set; } = null!;

    [Required]
    [Column("billzip", TypeName = "varchar(20)")]
    public string billZip { get; set; } = null!;

    [Required]
    [Column("billcountry", TypeName = "varchar(20)")]
    public string billCountry { get; set; } = null!;

    [Required]
    [Column("courier", TypeName = "varchar(80)")]
    public string courier { get; set; } = null!;

    [Column("totalprice", TypeName = "decimal(10,2)")]
    public decimal totalPrice { get; set; }

    [Required]
    [Column("billtofirstname", TypeName = "varchar(80)")]
    public string billToFirstName { get; set; } = null!;

    [Required]
    [Column("billtolastname", TypeName = "varchar(80)")]
    public string billToLastName { get; set; } = null!;

    [Required]
    [Column("shiptofirstname", TypeName = "varchar(80)")]
    public string shipToFirstName { get; set; } = null!;

    [Required]
    [Column("shiptolastname", TypeName = "varchar(80)")]
    public string shipToLastName { get; set; } = null!;

    [Required]
    [Column("creditcard", TypeName = "varchar(80)")]
    public string creditCard { get; set; } = null!;

    [Required]
    [Column("exprdate", TypeName = "varchar(7)")]
    public string expiryDate { get; set; } = null!;

    [Required]
    [Column("cardtype", TypeName = "varchar(80)")]
    public string cardType { get; set; } = null!;

    [Required]
    [Column("locale", TypeName = "varchar(80)")]
    public string locale { get; set; } = null!;
}
```

FILE: Orderstatus.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

[Table("orderstatus", Schema = "{{schema}}")]
[PrimaryKey("orderId", "lineNumber")]
public class Orderstatus
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("orderid")]
    public int orderId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("linenum")]
    public int lineNumber { get; set; }

    [Column("timestamp", TypeName = "date")]
    public DateOnly timestamp { get; set; }

    [Required]
    [Column("status", TypeName = "varchar(2)")]
    public string status { get; set; } = null!;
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Required]
    [Column("productid", TypeName = "varchar(10)")]
    public string productId { get; set; } = null!;

    [Required]
    [Column("category", TypeName = "varchar(10)")]
    public string categoryId { get; set; } = null!;

    [Column("name", TypeName = "varchar(80)")]
    public string? name { get; set; }

    [Column("descn", TypeName = "varchar(255)")]
    public string? description { get; set; }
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Required]
    [Column("userid", TypeName = "varchar(80)")]
    public string userid { get; set; } = null!;

    [Required]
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

FILE: Sequence.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("sequence", Schema = "{{schema}}")]
public class Sequence
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Required]
    [Column("name", TypeName = "varchar(30)")]
    public string name { get; set; } = null!;

    [Column("nextid")]
    public int nextId { get; set; }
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
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Required]
    [Column("username", TypeName = "varchar(25)")]
    public string username { get; set; } = null!;

    [Required]
    [Column("password", TypeName = "varchar(25)")]
    public string password { get; set; } = null!;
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

    [Required]
    [Column("status", TypeName = "varchar(2)")]
    public string status { get; set; } = null!;

    [Column("addr1", TypeName = "varchar(80)")]
    public string? addr1 { get; set; }

    [Column("addr2", TypeName = "varchar(80)")]
    public string? addr2 { get; set; }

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

FILE: getAccountByUsername.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameQuery
{
    public static IQueryable getAccountByUsername(DbContext ctx, string username)
    {
        var query =
            from a in ctx.Set<Account>()
            join s in ctx.Set<Signon>() on a.username equals s.username
            join p in ctx.Set<Profile>() on a.username equals p.userid
            join b in ctx.Set<Bannerdata>() on p.favouriteCategoryId equals b.favouriteCategoryId
            where a.username == username
            select new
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

        return query;
    }
}
```

FILE: getAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static IQueryable getAccountByUsernameAndPassword(DbContext ctx, string username, string password)
    {
        var query =
            from a in ctx.Set<Account>()
            join s in ctx.Set<Signon>() on a.username equals s.username
            join p in ctx.Set<Profile>() on a.username equals p.userid
            join b in ctx.Set<Bannerdata>() on p.favouriteCategoryId equals b.favouriteCategoryId
            where a.username == username
                && s.password == password
            select new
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

        return query;
    }
}
```

FILE: getCategory.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    public static IQueryable<Category> getCategory(DbContext ctx, string categoryId)
    {
        return ctx.Set<Category>().Where(c => c.categoryId == categoryId);
    }
}
```

FILE: getCategoryList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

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

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    public static IQueryable getItemListByProduct(DbContext ctx, string productId)
    {
        var query =
            from i in ctx.Set<Item>()
            join p in ctx.Set<Product>() on i.productId equals p.productId
            where i.productId == productId
            select new
            {
                itemId = i.itemId,
                listPrice = i.listPrice,
                unitCost = i.unitCost,
                supplierId = i.supplierId,
                product = new
                {
                    productId = p.productId,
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

        return query;
    }
}
```

FILE: getItem.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    public static IQueryable getItem(DbContext ctx, string itemId)
    {
        var query =
            from i in ctx.Set<Item>()
            join v in ctx.Set<Inventory>() on i.itemId equals v.itemId
            join p in ctx.Set<Product>() on i.productId equals p.productId
            where i.itemId == itemId
            select new
            {
                itemId = i.itemId,
                listPrice = i.listPrice,
                unitCost = i.unitCost,
                supplierId = i.supplierId,
                product = new
                {
                    productId = p.productId,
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
                quantity = v.qty
            };

        return query;
    }
}
```

FILE: getInventoryQuantity.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    public static IQueryable getInventoryQuantity(DbContext ctx, string itemId)
    {
        return ctx.Set<Inventory>()
            .Where(v => v.itemId == itemId)
            .Select(v => v.qty);
    }
}
```

FILE: getLineItemsByOrderId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
    public static IQueryable<LineItem> getLineItemsByOrderId(DbContext ctx, int orderId)
    {
        return ctx.Set<LineItem>().Where(l => l.orderId == orderId);
    }
}
```

FILE: getOrder.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    public static IQueryable getOrder(DbContext ctx, int orderId)
    {
        var query =
            from o in ctx.Set<Order>()
            join s in ctx.Set<Orderstatus>() on o.orderId equals s.orderId
            where o.orderId == orderId
            select new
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

        return query;
    }
}
```

FILE: getOrdersByUsername.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    public static IQueryable getOrdersByUsername(DbContext ctx, string username)
    {
        var query =
            from o in ctx.Set<Order>()
            join s in ctx.Set<Orderstatus>() on o.orderId equals s.orderId
            where o.username == username
            orderby o.orderDate
            select new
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

        return query;
    }
}
```

FILE: getProduct.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
    public static IQueryable<Product> getProduct(DbContext ctx, string productId)
    {
        return ctx.Set<Product>().Where(p => p.productId == productId);
    }
}
```

FILE: getProductListByCategory.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
    public static IQueryable<Product> getProductListByCategory(DbContext ctx, string categoryId)
    {
        return ctx.Set<Product>().Where(p => p.categoryId == categoryId);
    }
}
```

FILE: searchProductList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
    public static IQueryable<Product> searchProductList(DbContext ctx, string keywords)
    {
        return ctx.Set<Product>().Where(p => EF.Functions.Like(p.name!.ToLower(), keywords));
    }
}
```

FILE: getSequence.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    public static IQueryable<Sequence> getSequence(DbContext ctx, Sequence sequence)
    {
        return ctx.Set<Sequence>().Where(s => s.name == sequence.name);
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not reported to me by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the SELECT statements of the mapper XML files are translated. The insert and update statements, and the mapper methods that have no statement in the excerpt (insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, updateInventoryQuantity, insertLineItem, insertOrder, insertOrderStatus, updateSequence), are not translated.",
    "The namespace org.mybatis.jpetstore.domain of the input is used for all entity and query files.",
    "Property, parameter, class and query-method names keep the spelling of the input (camelCase, as the Java names), as rule 5 asks; no PascalCase renaming was applied. Query classes are named GetXQuery (or SearchProductListQuery) so that they differ from the method name.",
    "Each table is mapped by one entity class: account to Account, signon to Signon, profile to Profile, bannerdata to Bannerdata, category to Category, product to Product, item to Item, inventory to Inventory, lineitem to LineItem, orders to Order, orderstatus to Orderstatus, sequence to Sequence, supplier to Supplier. Every table is written as {{schema}} in its [Table] attribute.",
    "Java-only properties with no column in the table are not mapped: Account.password, favouriteCategoryId, languagePreference, listOption, bannerOption, bannerName (they come from the joined tables), Item.product and Item.quantity, Order.status and Order.lineItems, LineItem.item and LineItem.total, Product's CATEGORY column is mapped as categoryId.",
    "Queries that return joined columns or nested product data return a projection through an anonymous type, and the method is declared as the non-generic IQueryable, as the rule for projections allows. Queries that return the columns of one table return IQueryable<TEntity>.",
    "Comma-separated FROM lists in the selects are read as the INNER JOIN ... ON forms of the excerpt notes, with the same conditions. The joins are written as LINQ joins, which translate to inner joins.",
    "The join of getOrder and getOrdersByUsername to ORDERSTATUS is kept on ORDERID alone, as in the original SQL, so an order with several status lines yields several rows; the single-result getOrder then behaves as MyBatis does (an error in MyBatis when several rows come back).",
    "getOrdersByUsername orders by ORDERDATE only; rows with equal dates come back in an order the database chooses, as in the original.",
    "getAccountByUsername and getAccountByUsernameAndPassword: the Java boolean columns listOption and bannerOption are kept as the raw int? values, because the translation maps to the stored values and not to booleans.",
    "The Java setters that trim categoryId and itemId (Category.setCategoryId, Item.setItemId) and Product.setProductId are client-side behaviour; the query returns the stored values untrimmed.",
    "The date column orderdate and the column timestamp of orderstatus are mapped to DateOnly with TypeName date, not to the Java LocalDateTime of Order.orderDate.",
    "The varchar columns are mapped with TypeName varchar(n) so that EF Core sends non-Unicode parameters and compares like the original column type.",
    "Columns declared NOT NULL are mapped to non-nullable reference types with [Required]; nullable columns are mapped to nullable types.",
    "Every key property has [DatabaseGenerated(DatabaseGeneratedOption.None)], because the schema has no identity columns; the two composite keys use [PrimaryKey] at class level with the property names orderId and lineNumber.",
    "No navigation properties and no foreign-key configuration are mapped; the joins are written explicitly in the query methods.",
    "getInventoryQuantity returns a scalar projection of qty declared as the non-generic IQueryable; the Java int result is not forced to a value when no row exists.",
    "getSequence takes the Sequence object as its parameter named sequence, and filters on its name, as the statement binds #{name} from that object.",
    "searchProductList passes keywords unchanged into EF.Functions.Like over LOWER(name), as the original lower(name) like #{keywords} does; the pattern carries its own % wildcards.",
    "The MyBatis <cache /> element of each mapper is not translated; no caching is configured.",
    "The Java mapper interface methods have no separate C# files; only the statements in the XML files are translated into query files.",
    "No SqlQuery file was needed, because every query is written in LINQ.",
    "The namespace declaration is file-scoped and every file carries the using directives it needs: System.ComponentModel.DataAnnotations and System.ComponentModel.DataAnnotations.Schema for the entities, Microsoft.EntityFrameworkCore for the composite-key attribute and the query files.",
    "The schema placeholder {{schema}} is written literally in the Table attributes and was not substituted by the translator."
  ]
}
```