FILE: Account.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("account", Schema = "{{schema}}")]
public class Account
{
    [Key]
    [Column("username")]
    public string username { get; set; } = null!;

    [NotMapped]
    public string? password { get; set; }

    [Column("email")]
    public string email { get; set; } = null!;

    [Column("firstname")]
    public string firstName { get; set; } = null!;

    [Column("lastname")]
    public string lastName { get; set; } = null!;

    [Column("status")]
    public string? status { get; set; }

    [Column("address1")]
    public string address1 { get; set; } = null!;

    [Column("address2")]
    public string? address2 { get; set; }

    [Column("city")]
    public string city { get; set; } = null!;

    [Column("state")]
    public string state { get; set; } = null!;

    [Column("zip")]
    public string zip { get; set; } = null!;

    [Column("country")]
    public string country { get; set; } = null!;

    [Column("phone")]
    public string phone { get; set; } = null!;

    [Column("languagePreference")]
    public string languagePreference { get; set; } = null!;

    [Column("favouriteCategoryId")]
    public string? favouriteCategoryId { get; set; }

    [Column("listOption")]
    public bool listOption { get; set; }

    [Column("bannerOption")]
    public bool bannerOption { get; set; }

    [Column("bannername")]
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
    [Column("catid")]
    public string categoryId { get; set; } = null!;

    [Column("name")]
    public string? name { get; set; }

    [Column("descn")]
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
    [Column("itemid")]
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
    [Column("itemid")]
    public string itemId { get; set; } = null!;

    [Column("listprice", TypeName = "decimal(10,2)")]
    public decimal? listPrice { get; set; }

    [Column("unitcost", TypeName = "decimal(10,2)")]
    public decimal? unitCost { get; set; }

    [Column("supplierId")]
    public int supplierId { get; set; }

    [Column("status")]
    public string? status { get; set; }

    [Column("attribute1")]
    public string? attribute1 { get; set; }

    [Column("attribute2")]
    public string? attribute2 { get; set; }

    [Column("attribute3")]
    public string? attribute3 { get; set; }

    [Column("attribute4")]
    public string? attribute4 { get; set; }

    [Column("attribute5")]
    public string? attribute5 { get; set; }

    [Column("quantity")]
    public int quantity { get; set; }

    [NotMapped]
    public Product? product { get; set; }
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

    [Column("itemid")]
    public string itemId { get; set; } = null!;

    [Column("unitprice", TypeName = "decimal(10,2)")]
    public decimal unitPrice { get; set; }

    [NotMapped]
    public Item? item { get; set; }

    [NotMapped]
    public decimal? total { get; set; }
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

    [Column("username")]
    public string username { get; set; } = null!;

    [Column("orderdate")]
    public DateTime orderDate { get; set; }

    [Column("shipAddress1")]
    public string shipAddress1 { get; set; } = null!;

    [Column("shipAddress2")]
    public string? shipAddress2 { get; set; }

    [Column("shipcity")]
    public string shipCity { get; set; } = null!;

    [Column("shipstate")]
    public string shipState { get; set; } = null!;

    [Column("shipzip")]
    public string shipZip { get; set; } = null!;

    [Column("shipcountry")]
    public string shipCountry { get; set; } = null!;

    [Column("billAddress1")]
    public string billAddress1 { get; set; } = null!;

    [Column("billAddress2")]
    public string? billAddress2 { get; set; }

    [Column("billcity")]
    public string billCity { get; set; } = null!;

    [Column("billstate")]
    public string billState { get; set; } = null!;

    [Column("billzip")]
    public string billZip { get; set; } = null!;

    [Column("billcountry")]
    public string billCountry { get; set; } = null!;

    [Column("courier")]
    public string courier { get; set; } = null!;

    [Column("totalprice", TypeName = "decimal(10,2)")]
    public decimal totalPrice { get; set; }

    [Column("billtofirstname")]
    public string billToFirstName { get; set; } = null!;

    [Column("billtolastname")]
    public string billToLastName { get; set; } = null!;

    [Column("shiptofirstname")]
    public string shipToFirstName { get; set; } = null!;

    [Column("shiptolastname")]
    public string shipToLastName { get; set; } = null!;

    [Column("creditcard")]
    public string creditCard { get; set; } = null!;

    [Column("expiryDate")]
    public string expiryDate { get; set; } = null!;

    [Column("cardtype")]
    public string cardType { get; set; } = null!;

    [Column("locale")]
    public string locale { get; set; } = null!;

    [Column("status")]
    public string status { get; set; } = null!;

    [NotMapped]
    public List<LineItem> lineItems { get; set; } = new();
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
    public string productId { get; set; } = null!;

    [Column("category")]
    public string categoryId { get; set; } = null!;

    [Column("name")]
    public string? name { get; set; }

    [Column("descn")]
    public string? description { get; set; }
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
    public string name { get; set; } = null!;

    [Column("nextid")]
    public int nextId { get; set; }
}
```

FILE: GetAccountByUsername.cs | CSharpQuery
```csharp
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameQuery
{
    public static IQueryable<Account> GetAccountByUsername(DbContext ctx, string username)
        => ctx.Set<Account>().FromSqlRaw("""
            SELECT
              SIGNON.USERNAME,
              ACCOUNT.EMAIL,
              ACCOUNT.FIRSTNAME,
              ACCOUNT.LASTNAME,
              ACCOUNT.STATUS,
              ACCOUNT.ADDR1 AS address1,
              ACCOUNT.ADDR2 AS address2,
              ACCOUNT.CITY,
              ACCOUNT.STATE,
              ACCOUNT.ZIP,
              ACCOUNT.COUNTRY,
              ACCOUNT.PHONE,
              PROFILE.LANGPREF AS languagePreference,
              PROFILE.FAVCATEGORY AS favouriteCategoryId,
              CAST(ISNULL(PROFILE.MYLISTOPT, 0) AS bit) AS listOption,
              CAST(ISNULL(PROFILE.BANNEROPT, 0) AS bit) AS bannerOption,
              BANNERDATA.BANNERNAME
            FROM [{{schema}}].[ACCOUNT]
            INNER JOIN [{{schema}}].[SIGNON] ON SIGNON.USERNAME = ACCOUNT.USERID
            INNER JOIN [{{schema}}].[PROFILE] ON PROFILE.USERID = ACCOUNT.USERID
            INNER JOIN [{{schema}}].[BANNERDATA] ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
            WHERE ACCOUNT.USERID = @username
            """, new SqlParameter("@username", username));
}
```

FILE: GetAccountByUsername.sql | SqlQuery
```sql
SELECT
  SIGNON.USERNAME,
  ACCOUNT.EMAIL,
  ACCOUNT.FIRSTNAME,
  ACCOUNT.LASTNAME,
  ACCOUNT.STATUS,
  ACCOUNT.ADDR1 AS address1,
  ACCOUNT.ADDR2 AS address2,
  ACCOUNT.CITY,
  ACCOUNT.STATE,
  ACCOUNT.ZIP,
  ACCOUNT.COUNTRY,
  ACCOUNT.PHONE,
  PROFILE.LANGPREF AS languagePreference,
  PROFILE.FAVCATEGORY AS favouriteCategoryId,
  CAST(ISNULL(PROFILE.MYLISTOPT, 0) AS bit) AS listOption,
  CAST(ISNULL(PROFILE.BANNEROPT, 0) AS bit) AS bannerOption,
  BANNERDATA.BANNERNAME
FROM [{{schema}}].[ACCOUNT]
INNER JOIN [{{schema}}].[SIGNON] ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN [{{schema}}].[PROFILE] ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN [{{schema}}].[BANNERDATA] ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = @username
```

FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static IQueryable<Account> GetAccountByUsernameAndPassword(DbContext ctx, string username, string password)
        => ctx.Set<Account>().FromSqlRaw("""
            SELECT
              SIGNON.USERNAME,
              ACCOUNT.EMAIL,
              ACCOUNT.FIRSTNAME,
              ACCOUNT.LASTNAME,
              ACCOUNT.STATUS,
              ACCOUNT.ADDR1 AS address1,
              ACCOUNT.ADDR2 AS address2,
              ACCOUNT.CITY,
              ACCOUNT.STATE,
              ACCOUNT.ZIP,
              ACCOUNT.COUNTRY,
              ACCOUNT.PHONE,
              PROFILE.LANGPREF AS languagePreference,
              PROFILE.FAVCATEGORY AS favouriteCategoryId,
              CAST(ISNULL(PROFILE.MYLISTOPT, 0) AS bit) AS listOption,
              CAST(ISNULL(PROFILE.BANNEROPT, 0) AS bit) AS bannerOption,
              BANNERDATA.BANNERNAME
            FROM [{{schema}}].[ACCOUNT]
            INNER JOIN [{{schema}}].[SIGNON] ON SIGNON.USERNAME = ACCOUNT.USERID
            INNER JOIN [{{schema}}].[PROFILE] ON PROFILE.USERID = ACCOUNT.USERID
            INNER JOIN [{{schema}}].[BANNERDATA] ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
            WHERE ACCOUNT.USERID = @username
              AND SIGNON.PASSWORD = @password
            """, new SqlParameter("@username", username), new SqlParameter("@password", password));
}
```

FILE: GetAccountByUsernameAndPassword.sql | SqlQuery
```sql
SELECT
  SIGNON.USERNAME,
  ACCOUNT.EMAIL,
  ACCOUNT.FIRSTNAME,
  ACCOUNT.LASTNAME,
  ACCOUNT.STATUS,
  ACCOUNT.ADDR1 AS address1,
  ACCOUNT.ADDR2 AS address2,
  ACCOUNT.CITY,
  ACCOUNT.STATE,
  ACCOUNT.ZIP,
  ACCOUNT.COUNTRY,
  ACCOUNT.PHONE,
  PROFILE.LANGPREF AS languagePreference,
  PROFILE.FAVCATEGORY AS favouriteCategoryId,
  CAST(ISNULL(PROFILE.MYLISTOPT, 0) AS bit) AS listOption,
  CAST(ISNULL(PROFILE.BANNEROPT, 0) AS bit) AS bannerOption,
  BANNERDATA.BANNERNAME
FROM [{{schema}}].[ACCOUNT]
INNER JOIN [{{schema}}].[SIGNON] ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN [{{schema}}].[PROFILE] ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN [{{schema}}].[BANNERDATA] ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = @username
  AND SIGNON.PASSWORD = @password
```

FILE: GetCategory.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    public static IQueryable<Category> GetCategory(DbContext ctx, string categoryId)
        => ctx.Set<Category>().Where(c => c.categoryId == categoryId);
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
    public static IQueryable<Item> GetItemListByProduct(DbContext ctx, string productId)
        => ctx.Set<Item>().FromSqlRaw("""
            SELECT
              I.ITEMID,
              LISTPRICE,
              UNITCOST,
              ISNULL(SUPPLIER, 0) AS supplierId,
              STATUS,
              ATTR1 AS attribute1,
              ATTR2 AS attribute2,
              ATTR3 AS attribute3,
              ATTR4 AS attribute4,
              ATTR5 AS attribute5,
              CAST(0 AS int) AS quantity
            FROM [{{schema}}].[ITEM] I
            INNER JOIN [{{schema}}].[PRODUCT] P ON P.PRODUCTID = I.PRODUCTID
            WHERE I.PRODUCTID = @productId
            """, new SqlParameter("@productId", productId));
}
```

FILE: GetItemListByProduct.sql | SqlQuery
```sql
SELECT
  I.ITEMID,
  LISTPRICE,
  UNITCOST,
  ISNULL(SUPPLIER, 0) AS supplierId,
  STATUS,
  ATTR1 AS attribute1,
  ATTR2 AS attribute2,
  ATTR3 AS attribute3,
  ATTR4 AS attribute4,
  ATTR5 AS attribute5,
  CAST(0 AS int) AS quantity
FROM [{{schema}}].[ITEM] I
INNER JOIN [{{schema}}].[PRODUCT] P ON P.PRODUCTID = I.PRODUCTID
WHERE I.PRODUCTID = @productId
```

FILE: GetItem.cs | CSharpQuery
```csharp
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    public static IQueryable<Item> GetItem(DbContext ctx, string itemId)
        => ctx.Set<Item>().FromSqlRaw("""
            SELECT
              I.ITEMID,
              LISTPRICE,
              UNITCOST,
              ISNULL(SUPPLIER, 0) AS supplierId,
              STATUS,
              ATTR1 AS attribute1,
              ATTR2 AS attribute2,
              ATTR3 AS attribute3,
              ATTR4 AS attribute4,
              ATTR5 AS attribute5,
              QTY AS quantity
            FROM [{{schema}}].[ITEM] I
            INNER JOIN [{{schema}}].[INVENTORY] V ON I.ITEMID = V.ITEMID
            INNER JOIN [{{schema}}].[PRODUCT] P ON P.PRODUCTID = I.PRODUCTID
            WHERE I.ITEMID = @itemId
            """, new SqlParameter("@itemId", itemId));
}
```

FILE: GetItem.sql | SqlQuery
```sql
SELECT
  I.ITEMID,
  LISTPRICE,
  UNITCOST,
  ISNULL(SUPPLIER, 0) AS supplierId,
  STATUS,
  ATTR1 AS attribute1,
  ATTR2 AS attribute2,
  ATTR3 AS attribute3,
  ATTR4 AS attribute4,
  ATTR5 AS attribute5,
  QTY AS quantity
FROM [{{schema}}].[ITEM] I
INNER JOIN [{{schema}}].[INVENTORY] V ON I.ITEMID = V.ITEMID
INNER JOIN [{{schema}}].[PRODUCT] P ON P.PRODUCTID = I.PRODUCTID
WHERE I.ITEMID = @itemId
```

FILE: GetInventoryQuantity.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    public static IQueryable GetInventoryQuantity(DbContext ctx, string itemId)
        => ctx.Set<Inventory>()
            .Where(v => v.itemId == itemId)
            .Select(v => new { value = v.qty });
}
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
    public static IQueryable<LineItem> GetLineItemsByOrderId(DbContext ctx, int orderId)
        => ctx.Set<LineItem>().Where(l => l.orderId == orderId);
}
```

FILE: GetOrder.cs | CSharpQuery
```csharp
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    public static IQueryable<Order> GetOrder(DbContext ctx, int orderId)
        => ctx.Set<Order>().FromSqlRaw("""
            SELECT
              BILLADDR1 AS billAddress1,
              BILLADDR2 AS billAddress2,
              BILLCITY,
              BILLCOUNTRY,
              BILLSTATE,
              BILLTOFIRSTNAME,
              BILLTOLASTNAME,
              BILLZIP,
              SHIPADDR1 AS shipAddress1,
              SHIPADDR2 AS shipAddress2,
              SHIPCITY,
              SHIPCOUNTRY,
              SHIPSTATE,
              SHIPTOFIRSTNAME,
              SHIPTOLASTNAME,
              SHIPZIP,
              CARDTYPE,
              COURIER,
              CREDITCARD,
              EXPRDATE AS expiryDate,
              LOCALE,
              ORDERDATE,
              ORDERS.ORDERID,
              TOTALPRICE,
              USERID AS username,
              STATUS
            FROM [{{schema}}].[ORDERS]
            INNER JOIN [{{schema}}].[ORDERSTATUS] ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
            WHERE ORDERS.ORDERID = @orderId
            """, new SqlParameter("@orderId", orderId));
}
```

FILE: GetOrder.sql | SqlQuery
```sql
SELECT
  BILLADDR1 AS billAddress1,
  BILLADDR2 AS billAddress2,
  BILLCITY,
  BILLCOUNTRY,
  BILLSTATE,
  BILLTOFIRSTNAME,
  BILLTOLASTNAME,
  BILLZIP,
  SHIPADDR1 AS shipAddress1,
  SHIPADDR2 AS shipAddress2,
  SHIPCITY,
  SHIPCOUNTRY,
  SHIPSTATE,
  SHIPTOFIRSTNAME,
  SHIPTOLASTNAME,
  SHIPZIP,
  CARDTYPE,
  COURIER,
  CREDITCARD,
  EXPRDATE AS expiryDate,
  LOCALE,
  ORDERDATE,
  ORDERS.ORDERID,
  TOTALPRICE,
  USERID AS username,
  STATUS
FROM [{{schema}}].[ORDERS]
INNER JOIN [{{schema}}].[ORDERSTATUS] ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
WHERE ORDERS.ORDERID = @orderId
```

FILE: GetOrdersByUsername.cs | CSharpQuery
```csharp
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    public static IQueryable<Order> GetOrdersByUsername(DbContext ctx, string username)
        => ctx.Set<Order>().FromSqlRaw("""
            SELECT
              BILLADDR1 AS billAddress1,
              BILLADDR2 AS billAddress2,
              BILLCITY,
              BILLCOUNTRY,
              BILLSTATE,
              BILLTOFIRSTNAME,
              BILLTOLASTNAME,
              BILLZIP,
              SHIPADDR1 AS shipAddress1,
              SHIPADDR2 AS shipAddress2,
              SHIPCITY,
              SHIPCOUNTRY,
              SHIPSTATE,
              SHIPTOFIRSTNAME,
              SHIPTOLASTNAME,
              SHIPZIP,
              CARDTYPE,
              COURIER,
              CREDITCARD,
              EXPRDATE AS expiryDate,
              LOCALE,
              ORDERDATE,
              ORDERS.ORDERID,
              TOTALPRICE,
              USERID AS username,
              STATUS
            FROM [{{schema}}].[ORDERS]
            INNER JOIN [{{schema}}].[ORDERSTATUS] ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
            WHERE ORDERS.USERID = @username
            """, new SqlParameter("@username", username))
        .OrderBy(o => o.orderDate);
}
```

FILE: GetOrdersByUsername.sql | SqlQuery
```sql
SELECT
  BILLADDR1 AS billAddress1,
  BILLADDR2 AS billAddress2,
  BILLCITY,
  BILLCOUNTRY,
  BILLSTATE,
  BILLTOFIRSTNAME,
  BILLTOLASTNAME,
  BILLZIP,
  SHIPADDR1 AS shipAddress1,
  SHIPADDR2 AS shipAddress2,
  SHIPCITY,
  SHIPCOUNTRY,
  SHIPSTATE,
  SHIPTOFIRSTNAME,
  SHIPTOLASTNAME,
  SHIPZIP,
  CARDTYPE,
  COURIER,
  CREDITCARD,
  EXPRDATE AS expiryDate,
  LOCALE,
  ORDERDATE,
  ORDERS.ORDERID,
  TOTALPRICE,
  USERID AS username,
  STATUS
FROM [{{schema}}].[ORDERS]
INNER JOIN [{{schema}}].[ORDERSTATUS] ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
WHERE ORDERS.USERID = @username
```

FILE: GetProduct.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
    public static IQueryable<Product> GetProduct(DbContext ctx, string productId)
        => ctx.Set<Product>().Where(p => p.productId == productId);
}
```

FILE: GetProductListByCategory.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
    public static IQueryable<Product> GetProductListByCategory(DbContext ctx, string categoryId)
        => ctx.Set<Product>().Where(p => p.categoryId == categoryId);
}
```

FILE: SearchProductList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
    public static IQueryable<Product> SearchProductList(DbContext ctx, string keywords)
        => ctx.Set<Product>().Where(p => EF.Functions.Like(p.name!.ToLower(), keywords));
}
```

FILE: GetSequence.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    public static IQueryable<Sequence> GetSequence(DbContext ctx, Sequence sequence)
        => ctx.Set<Sequence>().Where(s => s.name == sequence.name);
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not reliably known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace is org.mybatis.jpetstore.domain, the Java package of the input, used for entity and query files alike, instead of the example Shop.",
    "Entity property names are kept in the input's camelCase (username, firstName, orderId), as rule 5 requires; the caller reads fields by these names.",
    "Each query file holds one static class named <Method>Query with one method named <Method>; the class name differs from the method name because C# forbids a member named like its enclosing type.",
    "GetSequence is translated although the list of called queries omits it, because SequenceMapper.xml defines it; the caller may simply not run it.",
    "Queries whose result spans several tables (GetAccountByUsername, GetAccountByUsernameAndPassword, GetItem, GetItemListByProduct, GetOrder, GetOrdersByUsername) use FromSqlRaw on the DbSet, with SqlParameter objects for the parameters; their SQL files are identical to the statements in the .cs files.",
    "Columns coming from other tables are mapped with [Column] to the labels that the SQL statement returns (for example languagePreference, listOption, bannername, quantity). They do not exist in the entity's own table, so plain LINQ over the DbSets of Account, Item and Order would fail; no query uses such LINQ.",
    "Account.password, Item.product, LineItem.item, LineItem.total and Order.lineItems are [NotMapped] and are not populated, because the source queries do not fill them (the source Item query fills product, but product is not among the compared fields and its columns were dropped from the SQL to avoid duplicate names).",
    "Boolean columns PROFILE.MYLISTOPT and PROFILE.BANNEROPT are read as CAST(ISNULL(x, 0) AS bit), mirroring the JDBC/MyBatis getBoolean behaviour on int values (nonzero is true, null is false).",
    "Item.supplierId is read as ISNULL(SUPPLIER, 0), mirroring the Java primitive int default for a null supplier.",
    "GetItemListByProduct returns quantity as CAST(0 AS int), because the source query does not select quantity and the Java default is 0.",
    "GetOrdersByUsername keeps its ORDER BY ORDERDATE as LINQ OrderBy(orderDate), because EF Core wraps FromSqlRaw statements in a subquery, where SQL Server rejects ORDER BY. Rows with equal ORDERDATE have no defined relative order in either version.",
    "GetInventoryQuantity returns a non-generic IQueryable of an anonymous type with member value, as the spec allows for projections; it uses an Inventory entity for the inventory table, which the Java input does not declare, and Inventory.qty is a mapped property.",
    "Java setters that trim itemId, categoryId and productId are not reproduced; the translation returns the stored values, so rows differ only where the stored values have leading or trailing whitespace.",
    "Order keys use DatabaseGenerated(None). LineItem uses [PrimaryKey(orderId, lineNumber)] on the class, and no Key attribute.",
    "Inserts and updates (insertAccount, updateInventoryQuantity, etc.) and Java methods with logic (initOrder, calculateTotal, toString) are not translated: the input has no XML for them and they are not queries.",
    "The LineItem(int, CartItem) and Sequence(String, int) constructors are not translated, because CartItem is not in the input and the second constructor is unused by the queries; the parameterless constructors are kept implicitly.",
    "Supplier, Signon, Profile, BannerData and OrderStatus have no Java class in the input, so they get no entity classes; their columns are read only through the raw SQL of the queries.",
    "Decimal columns carry TypeName decimal(10,2) in the attributes; the entity and query files do not change any table, and no configuration or context class is supplied.",
    "SQL statements are written with bracketed schema and table names, [{{schema}}].[TABLE], and are otherwise the statements of the input XML, with the join, filter and parameter names preserved."
  ]
}
```