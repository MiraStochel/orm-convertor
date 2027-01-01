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
    public string Username { get; set; } = null!;

    [NotMapped]
    public string? Password { get; set; }

    [Column("email")]
    public string Email { get; set; } = null!;

    [Column("firstname")]
    public string FirstName { get; set; } = null!;

    [Column("lastname")]
    public string LastName { get; set; } = null!;

    [Column("status")]
    public string? Status { get; set; }

    [Column("addr1")]
    public string Address1 { get; set; } = null!;

    [Column("addr2")]
    public string? Address2 { get; set; }

    [Column("city")]
    public string City { get; set; } = null!;

    [Column("state")]
    public string State { get; set; } = null!;

    [Column("zip")]
    public string Zip { get; set; } = null!;

    [Column("country")]
    public string Country { get; set; } = null!;

    [Column("phone")]
    public string Phone { get; set; } = null!;

    [Column("langpref")]
    public string LanguagePreference { get; set; } = null!;

    [Column("favcategory")]
    public string? FavouriteCategoryId { get; set; }

    [Column("mylistopt")]
    public bool ListOption { get; set; }

    [Column("banneropt")]
    public bool BannerOption { get; set; }

    [Column("bannername")]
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
    public string CategoryId { get; set; } = null!;

    [Column("name")]
    public string? Name { get; set; }

    [Column("descn")]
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
    [Column("itemid")]
    public string ItemId { get; set; } = null!;

    [Column("listprice", TypeName = "decimal(10,2)")]
    public decimal? ListPrice { get; set; }

    [Column("unitcost", TypeName = "decimal(10,2)")]
    public decimal? UnitCost { get; set; }

    [Column("supplier")]
    public int SupplierId { get; set; }

    [Column("status")]
    public string? Status { get; set; }

    [Column("attr1")]
    public string? Attribute1 { get; set; }

    [Column("attr2")]
    public string? Attribute2 { get; set; }

    [Column("attr3")]
    public string? Attribute3 { get; set; }

    [Column("attr4")]
    public string? Attribute4 { get; set; }

    [Column("attr5")]
    public string? Attribute5 { get; set; }

    [Column("qty")]
    public int Quantity { get; set; }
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
    public string ItemId { get; set; } = null!;

    [Column("qty")]
    public int Quantity { get; set; }
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

[Table("lineitem", Schema = "{{schema}}")]
[PrimaryKey("OrderId", "LineNumber")]
public class LineItem
{
    [Column("orderid")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [Column("linenum")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int LineNumber { get; set; }

    [Column("itemid")]
    public string ItemId { get; set; } = null!;

    [Column("quantity")]
    public int Quantity { get; set; }

    [Column("unitprice", TypeName = "decimal(10,2)")]
    public decimal UnitPrice { get; set; }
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
    [Column("orderid")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderId { get; set; }

    [Column("userid")]
    public string Username { get; set; } = null!;

    [Column("orderdate", TypeName = "date")]
    public DateTime OrderDate { get; set; }

    [Column("shipaddr1")]
    public string ShipAddress1 { get; set; } = null!;

    [Column("shipaddr2")]
    public string? ShipAddress2 { get; set; }

    [Column("shipcity")]
    public string ShipCity { get; set; } = null!;

    [Column("shipstate")]
    public string ShipState { get; set; } = null!;

    [Column("shipzip")]
    public string ShipZip { get; set; } = null!;

    [Column("shipcountry")]
    public string ShipCountry { get; set; } = null!;

    [Column("billaddr1")]
    public string BillAddress1 { get; set; } = null!;

    [Column("billaddr2")]
    public string? BillAddress2 { get; set; }

    [Column("billcity")]
    public string BillCity { get; set; } = null!;

    [Column("billstate")]
    public string BillState { get; set; } = null!;

    [Column("billzip")]
    public string BillZip { get; set; } = null!;

    [Column("billcountry")]
    public string BillCountry { get; set; } = null!;

    [Column("courier")]
    public string Courier { get; set; } = null!;

    [Column("totalprice", TypeName = "decimal(10,2)")]
    public decimal TotalPrice { get; set; }

    [Column("billtofirstname")]
    public string BillToFirstName { get; set; } = null!;

    [Column("billtolastname")]
    public string BillToLastName { get; set; } = null!;

    [Column("shiptofirstname")]
    public string ShipToFirstName { get; set; } = null!;

    [Column("shiptolastname")]
    public string ShipToLastName { get; set; } = null!;

    [Column("creditcard")]
    public string CreditCard { get; set; } = null!;

    [Column("exprdate")]
    public string ExpiryDate { get; set; } = null!;

    [Column("cardtype")]
    public string CardType { get; set; } = null!;

    [Column("locale")]
    public string Locale { get; set; } = null!;

    [Column("status")]
    public string Status { get; set; } = null!;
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
    public string ProductId { get; set; } = null!;

    [Column("category")]
    public string CategoryId { get; set; } = null!;

    [Column("name")]
    public string? Name { get; set; }

    [Column("descn")]
    public string? Description { get; set; }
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
    public string Name { get; set; } = null!;

    [Column("nextid")]
    public int NextId { get; set; }
}
```

FILE: GetAccountByUsername.cs | CSharpQuery
```csharp
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameQuery
{
    private const string Sql = """
        SELECT
            s.username AS userid,
            a.email,
            a.firstname,
            a.lastname,
            a.status,
            a.addr1,
            a.addr2,
            a.city,
            a.state,
            a.zip,
            a.country,
            a.phone,
            p.langpref,
            p.favcategory,
            CAST(CASE WHEN p.mylistopt <> 0 THEN 1 ELSE 0 END AS bit) AS mylistopt,
            CAST(CASE WHEN p.banneropt <> 0 THEN 1 ELSE 0 END AS bit) AS banneropt,
            b.bannername
        FROM [{{schema}}].[account] AS a
        INNER JOIN [{{schema}}].[signon] AS s ON s.username = a.userid
        INNER JOIN [{{schema}}].[profile] AS p ON p.userid = a.userid
        INNER JOIN [{{schema}}].[bannerdata] AS b ON p.favcategory = b.favcategory
        WHERE a.userid = @username
        """;

    public static IQueryable<Account> GetAccountByUsername(DbContext ctx, string username)
        => ctx.Set<Account>().FromSqlRaw(Sql, new SqlParameter("@username", username));
}
```

FILE: GetAccountByUsername.sql | SqlQuery
```sql
SELECT
    s.username AS userid,
    a.email,
    a.firstname,
    a.lastname,
    a.status,
    a.addr1,
    a.addr2,
    a.city,
    a.state,
    a.zip,
    a.country,
    a.phone,
    p.langpref,
    p.favcategory,
    CAST(CASE WHEN p.mylistopt <> 0 THEN 1 ELSE 0 END AS bit) AS mylistopt,
    CAST(CASE WHEN p.banneropt <> 0 THEN 1 ELSE 0 END AS bit) AS banneropt,
    b.bannername
FROM [{{schema}}].[account] AS a
INNER JOIN [{{schema}}].[signon] AS s ON s.username = a.userid
INNER JOIN [{{schema}}].[profile] AS p ON p.userid = a.userid
INNER JOIN [{{schema}}].[bannerdata] AS b ON p.favcategory = b.favcategory
WHERE a.userid = @username
```

FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    private const string Sql = """
        SELECT
            s.username AS userid,
            a.email,
            a.firstname,
            a.lastname,
            a.status,
            a.addr1,
            a.addr2,
            a.city,
            a.state,
            a.zip,
            a.country,
            a.phone,
            p.langpref,
            p.favcategory,
            CAST(CASE WHEN p.mylistopt <> 0 THEN 1 ELSE 0 END AS bit) AS mylistopt,
            CAST(CASE WHEN p.banneropt <> 0 THEN 1 ELSE 0 END AS bit) AS banneropt,
            b.bannername
        FROM [{{schema}}].[account] AS a
        INNER JOIN [{{schema}}].[signon] AS s ON s.username = a.userid
        INNER JOIN [{{schema}}].[profile] AS p ON p.userid = a.userid
        INNER JOIN [{{schema}}].[bannerdata] AS b ON p.favcategory = b.favcategory
        WHERE a.userid = @username
          AND s.password = @password
        """;

    public static IQueryable<Account> GetAccountByUsernameAndPassword(DbContext ctx, string username, string password)
        => ctx.Set<Account>().FromSqlRaw(
            Sql,
            new SqlParameter("@username", username),
            new SqlParameter("@password", password));
}
```

FILE: GetAccountByUsernameAndPassword.sql | SqlQuery
```sql
SELECT
    s.username AS userid,
    a.email,
    a.firstname,
    a.lastname,
    a.status,
    a.addr1,
    a.addr2,
    a.city,
    a.state,
    a.zip,
    a.country,
    a.phone,
    p.langpref,
    p.favcategory,
    CAST(CASE WHEN p.mylistopt <> 0 THEN 1 ELSE 0 END AS bit) AS mylistopt,
    CAST(CASE WHEN p.banneropt <> 0 THEN 1 ELSE 0 END AS bit) AS banneropt,
    b.bannername
FROM [{{schema}}].[account] AS a
INNER JOIN [{{schema}}].[signon] AS s ON s.username = a.userid
INNER JOIN [{{schema}}].[profile] AS p ON p.userid = a.userid
INNER JOIN [{{schema}}].[bannerdata] AS b ON p.favcategory = b.favcategory
WHERE a.userid = @username
  AND s.password = @password
```

FILE: GetCategory.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    public static IQueryable<Category> GetCategory(DbContext ctx, string categoryId)
        => ctx.Set<Category>().Where(c => c.CategoryId == categoryId);
}
```

FILE: GetCategoryList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryListQuery
{
    public static IQueryable<Category> GetCategoryList(DbContext ctx)
        => ctx.Set<Category>();
}
```

FILE: GetItemListByProduct.cs | CSharpQuery
```csharp
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    private const string Sql = """
        SELECT
            i.itemid,
            i.listprice,
            i.unitcost,
            ISNULL(i.supplier, 0) AS supplier,
            i.status,
            i.attr1,
            i.attr2,
            i.attr3,
            i.attr4,
            i.attr5,
            0 AS qty
        FROM [{{schema}}].[item] AS i
        INNER JOIN [{{schema}}].[product] AS p ON p.productid = i.productid
        WHERE i.productid = @productId
        """;

    public static IQueryable<Item> GetItemListByProduct(DbContext ctx, string productId)
        => ctx.Set<Item>().FromSqlRaw(Sql, new SqlParameter("@productId", productId));
}
```

FILE: GetItemListByProduct.sql | SqlQuery
```sql
SELECT
    i.itemid,
    i.listprice,
    i.unitcost,
    ISNULL(i.supplier, 0) AS supplier,
    i.status,
    i.attr1,
    i.attr2,
    i.attr3,
    i.attr4,
    i.attr5,
    0 AS qty
FROM [{{schema}}].[item] AS i
INNER JOIN [{{schema}}].[product] AS p ON p.productid = i.productid
WHERE i.productid = @productId
```

FILE: GetItem.cs | CSharpQuery
```csharp
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    private const string Sql = """
        SELECT
            i.itemid,
            i.listprice,
            i.unitcost,
            ISNULL(i.supplier, 0) AS supplier,
            i.status,
            i.attr1,
            i.attr2,
            i.attr3,
            i.attr4,
            i.attr5,
            v.qty
        FROM [{{schema}}].[item] AS i
        INNER JOIN [{{schema}}].[inventory] AS v ON i.itemid = v.itemid
        INNER JOIN [{{schema}}].[product] AS p ON p.productid = i.productid
        WHERE i.itemid = @itemId
        """;

    public static IQueryable<Item> GetItem(DbContext ctx, string itemId)
        => ctx.Set<Item>().FromSqlRaw(Sql, new SqlParameter("@itemId", itemId));
}
```

FILE: GetItem.sql | SqlQuery
```sql
SELECT
    i.itemid,
    i.listprice,
    i.unitcost,
    ISNULL(i.supplier, 0) AS supplier,
    i.status,
    i.attr1,
    i.attr2,
    i.attr3,
    i.attr4,
    i.attr5,
    v.qty
FROM [{{schema}}].[item] AS i
INNER JOIN [{{schema}}].[inventory] AS v ON i.itemid = v.itemid
INNER JOIN [{{schema}}].[product] AS p ON p.productid = i.productid
WHERE i.itemid = @itemId
```

FILE: GetInventoryQuantity.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    public static IQueryable GetInventoryQuantity(DbContext ctx, string itemId)
        => ctx.Set<Inventory>()
            .Where(i => i.ItemId == itemId)
            .Select(i => new { value = i.Quantity });
}
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
    public static IQueryable<LineItem> GetLineItemsByOrderId(DbContext ctx, int orderId)
        => ctx.Set<LineItem>().Where(l => l.OrderId == orderId);
}
```

FILE: GetOrder.cs | CSharpQuery
```csharp
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    private const string Sql = """
        SELECT
            o.billaddr1,
            o.billaddr2,
            o.billcity,
            o.billcountry,
            o.billstate,
            o.billtofirstname,
            o.billtolastname,
            o.billzip,
            o.shipaddr1,
            o.shipaddr2,
            o.shipcity,
            o.shipcountry,
            o.shipstate,
            o.shiptofirstname,
            o.shiptolastname,
            o.shipzip,
            o.cardtype,
            o.courier,
            o.creditcard,
            o.exprdate,
            o.locale,
            o.orderdate,
            o.orderid,
            o.totalprice,
            o.userid,
            os.status
        FROM [{{schema}}].[orders] AS o
        INNER JOIN [{{schema}}].[orderstatus] AS os ON o.orderid = os.orderid
        WHERE o.orderid = @orderId
        """;

    public static IQueryable<Order> GetOrder(DbContext ctx, int orderId)
        => ctx.Set<Order>()
            .FromSqlRaw(Sql, new SqlParameter("@orderId", orderId))
            .AsNoTracking();
}
```

FILE: GetOrder.sql | SqlQuery
```sql
SELECT
    o.billaddr1,
    o.billaddr2,
    o.billcity,
    o.billcountry,
    o.billstate,
    o.billtofirstname,
    o.billtolastname,
    o.billzip,
    o.shipaddr1,
    o.shipaddr2,
    o.shipcity,
    o.shipcountry,
    o.shipstate,
    o.shiptofirstname,
    o.shiptolastname,
    o.shipzip,
    o.cardtype,
    o.courier,
    o.creditcard,
    o.exprdate,
    o.locale,
    o.orderdate,
    o.orderid,
    o.totalprice,
    o.userid,
    os.status
FROM [{{schema}}].[orders] AS o
INNER JOIN [{{schema}}].[orderstatus] AS os ON o.orderid = os.orderid
WHERE o.orderid = @orderId
```

FILE: GetOrdersByUsername.cs | CSharpQuery
```csharp
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    private const string Sql = """
        SELECT
            o.billaddr1,
            o.billaddr2,
            o.billcity,
            o.billcountry,
            o.billstate,
            o.billtofirstname,
            o.billtolastname,
            o.billzip,
            o.shipaddr1,
            o.shipaddr2,
            o.shipcity,
            o.shipcountry,
            o.shipstate,
            o.shiptofirstname,
            o.shiptolastname,
            o.shipzip,
            o.cardtype,
            o.courier,
            o.creditcard,
            o.exprdate,
            o.locale,
            o.orderdate,
            o.orderid,
            o.totalprice,
            o.userid,
            os.status
        FROM [{{schema}}].[orders] AS o
        INNER JOIN [{{schema}}].[orderstatus] AS os ON o.orderid = os.orderid
        WHERE o.userid = @username
        """;

    public static IQueryable<Order> GetOrdersByUsername(DbContext ctx, string username)
        => ctx.Set<Order>()
            .FromSqlRaw(Sql, new SqlParameter("@username", username))
            .AsNoTracking()
            .OrderBy(o => o.OrderDate);
}
```

FILE: GetOrdersByUsername.sql | SqlQuery
```sql
SELECT
    o.billaddr1,
    o.billaddr2,
    o.billcity,
    o.billcountry,
    o.billstate,
    o.billtofirstname,
    o.billtolastname,
    o.billzip,
    o.shipaddr1,
    o.shipaddr2,
    o.shipcity,
    o.shipcountry,
    o.shipstate,
    o.shiptofirstname,
    o.shiptolastname,
    o.shipzip,
    o.cardtype,
    o.courier,
    o.creditcard,
    o.exprdate,
    o.locale,
    o.orderdate,
    o.orderid,
    o.totalprice,
    o.userid,
    os.status
FROM [{{schema}}].[orders] AS o
INNER JOIN [{{schema}}].[orderstatus] AS os ON o.orderid = os.orderid
WHERE o.userid = @username
```

FILE: GetProduct.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
    public static IQueryable<Product> GetProduct(DbContext ctx, string productId)
        => ctx.Set<Product>().Where(p => p.ProductId == productId);
}
```

FILE: GetProductListByCategory.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
    public static IQueryable<Product> GetProductListByCategory(DbContext ctx, string categoryId)
        => ctx.Set<Product>().Where(p => p.CategoryId == categoryId);
}
```

FILE: SearchProductList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
    public static IQueryable<Product> SearchProductList(DbContext ctx, string keywords)
        => ctx.Set<Product>().Where(p => EF.Functions.Like(p.Name!.ToLower(), keywords));
}
```

FILE: GetSequence.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    public static IQueryable<Sequence> GetSequence(DbContext ctx, string name)
        => ctx.Set<Sequence>().Where(s => s.Name == name);
}
```

REPORT:

```json
{
  "model": "Claude, an Anthropic model (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace kept as the input's package, org.mybatis.jpetstore.domain, for entity and query files.",
    "Only the queries named in the call list are translated as query methods, plus GetSequence from SequenceMapper.xml (takes name as a string instead of a Sequence object). The insert and update statements of the mappers are not translated, because the caller runs no write and the task defines the queries to run.",
    "Multi-table queries (account with signon, profile and bannerdata; item with inventory and product; orders with orderstatus) are executed with FromSqlRaw through SQL files. Each entity is mapped to its base table, and its properties that come from joined tables carry the column names of those tables (langpref, favcategory, mylistopt, banneropt, bannername on account; qty on item; status on orders). The model therefore lists columns that do not belong to the base table. No fluent configuration is allowed, so this is the only way to fill those properties; the model is not validated by the caller.",
    "Every SQL statement is written twice: as a raw string constant in the query file and as the .sql file, because C# cannot read the .sql file at build time.",
    "SQL parameters are passed as SqlParameter objects named @username, @password, @itemId, @productId and @orderId. No MaxLength is set on strings, so parameters are not truncated.",
    "Account.Username is mapped to account.userid, and the SQL selects SIGNON.USERNAME under the alias userid; both hold the same value through the join.",
    "Account.Password is [NotMapped] and stays null, as in the Java query, which does not select it.",
    "ListOption and BannerOption are bool in C#. The SQL maps int columns to bit with CASE WHEN column <> 0 THEN 1 ELSE 0 END, so NULL becomes false, matching MyBatis, which leaves a primitive boolean at its default when the value is null.",
    "Item.SupplierId is int, and the SQL uses ISNULL(supplier, 0), matching MyBatis, which leaves a primitive int at 0 when the value is null.",
    "getItemListByProduct does not select quantity in Java, so the Item stays at quantity 0. The C# SQL returns 0 AS qty to fill the mapped column, matching that default.",
    "Item.Product, Order.LineItems and Item.ProductId are not mapped, because the caller's field lists do not include them.",
    "Java trims ids in the setters of Category, Item and Product (categoryId, itemId, productId). The translation does not trim, on the assumption that the stored ids have no leading or trailing spaces.",
    "GetOrder and GetOrdersByUsername call AsNoTracking, so that a status row duplicated by the orderstatus join yields its own instance with its own status, as in the source rows. Identity resolution would otherwise return the first instance for every duplicate.",
    "GetOrdersByUsername orders by OrderDate only, as the Java ORDER BY ORDERDATE does. Ties are not broken, so their relative order is not defined, as in the source.",
    "ORDERDATE and the date columns are mapped to DateTime with TypeName date, because the Java type is LocalDateTime and DateTime is its closest .NET equivalent.",
    "GetInventoryQuantity returns a non-generic IQueryable whose elements are an anonymous type with a member named value (int), because the result is a projection and not an entity. The Java method returns an int.",
    "Nullability of the C# properties follows the NOT NULL and NULL clauses of the DDL. Entities use = null! initialisers, because the entity classes must have parameterless constructors for EF Core.",
    "The Inventory entity class has no Java counterpart. It is added to map the inventory table for GetInventoryQuantity.",
    "Primary keys of int type are marked DatabaseGenerated(None), so EF Core does not treat them as identity columns. The composite key of lineitem is declared with [PrimaryKey].",
    "The .sql files contain SQL without a trailing semicolon and without ORDER BY, so that EF Core can compose them as derived tables."
  ]
}
```