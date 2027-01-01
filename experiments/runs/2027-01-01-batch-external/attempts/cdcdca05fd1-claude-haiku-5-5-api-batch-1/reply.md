FILE: Account.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("ACCOUNT", Schema = "{{schema}}")]
public class Account
{
    [Key]
    public string username { get; set; } = null!;

    public string? email { get; set; }
    public string? firstName { get; set; }
    public string? lastName { get; set; }
    public string? status { get; set; }
    public string? address1 { get; set; }
    public string? address2 { get; set; }
    public string? city { get; set; }
    public string? state { get; set; }
    public string? zip { get; set; }
    public string? country { get; set; }
    public string? phone { get; set; }
    public string? languagePreference { get; set; }
    public string? favouriteCategoryId { get; set; }
    public bool listOption { get; set; }
    public bool bannerOption { get; set; }
    public string? bannerName { get; set; }

    [NotMapped]
    public string? password { get; set; }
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
    [Key]
    [Column("CATID")]
    [MaxLength(10)]
    public string categoryId { get; set; } = null!;

    [Column("NAME")]
    [MaxLength(80)]
    public string? name { get; set; }

    [Column("DESCN")]
    [MaxLength(255)]
    public string? description { get; set; }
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
    [Key]
    [Column("ITEMID")]
    [MaxLength(10)]
    public string itemId { get; set; } = null!;

    [Column("LISTPRICE", TypeName = "decimal(10,2)")]
    public decimal? listPrice { get; set; }

    [Column("UNITCOST", TypeName = "decimal(10,2)")]
    public decimal? unitCost { get; set; }

    [Column("SUPPLIER")]
    public int supplierId { get; set; }

    [Column("STATUS")]
    public string? status { get; set; }

    [Column("ATTR1")]
    public string? attribute1 { get; set; }

    [Column("ATTR2")]
    public string? attribute2 { get; set; }

    [Column("ATTR3")]
    public string? attribute3 { get; set; }

    [Column("ATTR4")]
    public string? attribute4 { get; set; }

    [Column("ATTR5")]
    public string? attribute5 { get; set; }

    [Column("PRODUCTID")]
    [MaxLength(10)]
    public string? productId { get; set; }

    [ForeignKey(nameof(productId))]
    public Product? product { get; set; }

    [InverseProperty(nameof(Inventory.item))]
    public Inventory? inventory { get; set; }

    [NotMapped]
    public int quantity => inventory?.qty ?? 0;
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
    [MaxLength(10)]
    public string itemId { get; set; } = null!;

    [Column("QTY")]
    public int qty { get; set; }

    [ForeignKey(nameof(itemId))]
    public Item? item { get; set; }
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

[PrimaryKey(nameof(orderId), nameof(lineNumber))]
[Table("LINEITEM", Schema = "{{schema}}")]
public class LineItem
{
    [Column("ORDERID")]
    public int orderId { get; set; }

    [Column("LINENUM")]
    public int lineNumber { get; set; }

    [Column("QUANTITY")]
    public int quantity { get; set; }

    [Column("ITEMID")]
    public string? itemId { get; set; }

    [Column("UNITPRICE", TypeName = "decimal(10,2)")]
    public decimal? unitPrice { get; set; }

    [NotMapped]
    public Item? item { get; set; }

    [NotMapped]
    public decimal? total => item?.listPrice * quantity;
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

[Table("ORDERS", Schema = "{{schema}}")]
public class Order
{
    [Key]
    public int orderId { get; set; }

    public string? username { get; set; }
    public DateTime? orderDate { get; set; }
    public string? shipAddress1 { get; set; }
    public string? shipAddress2 { get; set; }
    public string? shipCity { get; set; }
    public string? shipState { get; set; }
    public string? shipZip { get; set; }
    public string? shipCountry { get; set; }
    public string? billAddress1 { get; set; }
    public string? billAddress2 { get; set; }
    public string? billCity { get; set; }
    public string? billState { get; set; }
    public string? billZip { get; set; }
    public string? billCountry { get; set; }
    public string? courier { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal? totalPrice { get; set; }

    public string? billToFirstName { get; set; }
    public string? billToLastName { get; set; }
    public string? shipToFirstName { get; set; }
    public string? shipToLastName { get; set; }
    public string? creditCard { get; set; }
    public string? expiryDate { get; set; }
    public string? cardType { get; set; }
    public string? locale { get; set; }
    public string? status { get; set; }

    [NotMapped]
    public List<LineItem> lineItems { get; set; } = new();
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
    [Key]
    [Column("PRODUCTID")]
    [MaxLength(10)]
    public string productId { get; set; } = null!;

    [Column("CATEGORY")]
    [MaxLength(10)]
    public string? categoryId { get; set; }

    [Column("NAME")]
    [MaxLength(80)]
    public string? name { get; set; }

    [Column("DESCN")]
    [MaxLength(255)]
    public string? description { get; set; }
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
    [Key]
    [Column("NAME")]
    [MaxLength(30)]
    public string name { get; set; } = null!;

    [Column("NEXTID")]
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
    {
        const string sql = """
            SELECT
              SIGNON.USERNAME AS username,
              ACCOUNT.EMAIL AS email,
              ACCOUNT.FIRSTNAME AS firstName,
              ACCOUNT.LASTNAME AS lastName,
              ACCOUNT.STATUS AS status,
              ACCOUNT.ADDR1 AS address1,
              ACCOUNT.ADDR2 AS address2,
              ACCOUNT.CITY AS city,
              ACCOUNT.STATE AS state,
              ACCOUNT.ZIP AS zip,
              ACCOUNT.COUNTRY AS country,
              ACCOUNT.PHONE AS phone,
              PROFILE.LANGPREF AS languagePreference,
              PROFILE.FAVCATEGORY AS favouriteCategoryId,
              CAST(CASE WHEN PROFILE.MYLISTOPT <> 0 THEN 1 ELSE 0 END AS bit) AS listOption,
              CAST(CASE WHEN PROFILE.BANNEROPT <> 0 THEN 1 ELSE 0 END AS bit) AS bannerOption,
              BANNERDATA.BANNERNAME AS bannerName
            FROM {{schema}}.ACCOUNT
            INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
            INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
            INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
            WHERE ACCOUNT.USERID = @username
            """;

        return ctx.Set<Account>()
            .FromSqlRaw(sql, new SqlParameter("@username", username))
            .AsNoTracking();
    }
}
```

FILE: GetAccountByUsername.sql | SqlQuery
```sql
SELECT
  SIGNON.USERNAME AS username,
  ACCOUNT.EMAIL AS email,
  ACCOUNT.FIRSTNAME AS firstName,
  ACCOUNT.LASTNAME AS lastName,
  ACCOUNT.STATUS AS status,
  ACCOUNT.ADDR1 AS address1,
  ACCOUNT.ADDR2 AS address2,
  ACCOUNT.CITY AS city,
  ACCOUNT.STATE AS state,
  ACCOUNT.ZIP AS zip,
  ACCOUNT.COUNTRY AS country,
  ACCOUNT.PHONE AS phone,
  PROFILE.LANGPREF AS languagePreference,
  PROFILE.FAVCATEGORY AS favouriteCategoryId,
  CAST(CASE WHEN PROFILE.MYLISTOPT <> 0 THEN 1 ELSE 0 END AS bit) AS listOption,
  CAST(CASE WHEN PROFILE.BANNEROPT <> 0 THEN 1 ELSE 0 END AS bit) AS bannerOption,
  BANNERDATA.BANNERNAME AS bannerName
FROM {{schema}}.ACCOUNT
INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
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
    {
        const string sql = """
            SELECT
              SIGNON.USERNAME AS username,
              ACCOUNT.EMAIL AS email,
              ACCOUNT.FIRSTNAME AS firstName,
              ACCOUNT.LASTNAME AS lastName,
              ACCOUNT.STATUS AS status,
              ACCOUNT.ADDR1 AS address1,
              ACCOUNT.ADDR2 AS address2,
              ACCOUNT.CITY AS city,
              ACCOUNT.STATE AS state,
              ACCOUNT.ZIP AS zip,
              ACCOUNT.COUNTRY AS country,
              ACCOUNT.PHONE AS phone,
              PROFILE.LANGPREF AS languagePreference,
              PROFILE.FAVCATEGORY AS favouriteCategoryId,
              CAST(CASE WHEN PROFILE.MYLISTOPT <> 0 THEN 1 ELSE 0 END AS bit) AS listOption,
              CAST(CASE WHEN PROFILE.BANNEROPT <> 0 THEN 1 ELSE 0 END AS bit) AS bannerOption,
              BANNERDATA.BANNERNAME AS bannerName
            FROM {{schema}}.ACCOUNT
            INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
            INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
            INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
            WHERE ACCOUNT.USERID = @username
              AND SIGNON.PASSWORD = @password
            """;

        return ctx.Set<Account>()
            .FromSqlRaw(sql,
                new SqlParameter("@username", username),
                new SqlParameter("@password", password))
            .AsNoTracking();
    }
}
```

FILE: GetAccountByUsernameAndPassword.sql | SqlQuery
```sql
SELECT
  SIGNON.USERNAME AS username,
  ACCOUNT.EMAIL AS email,
  ACCOUNT.FIRSTNAME AS firstName,
  ACCOUNT.LASTNAME AS lastName,
  ACCOUNT.STATUS AS status,
  ACCOUNT.ADDR1 AS address1,
  ACCOUNT.ADDR2 AS address2,
  ACCOUNT.CITY AS city,
  ACCOUNT.STATE AS state,
  ACCOUNT.ZIP AS zip,
  ACCOUNT.COUNTRY AS country,
  ACCOUNT.PHONE AS phone,
  PROFILE.LANGPREF AS languagePreference,
  PROFILE.FAVCATEGORY AS favouriteCategoryId,
  CAST(CASE WHEN PROFILE.MYLISTOPT <> 0 THEN 1 ELSE 0 END AS bit) AS listOption,
  CAST(CASE WHEN PROFILE.BANNEROPT <> 0 THEN 1 ELSE 0 END AS bit) AS bannerOption,
  BANNERDATA.BANNERNAME AS bannerName
FROM {{schema}}.ACCOUNT
INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = @username
  AND SIGNON.PASSWORD = @password
```

FILE: GetCategory.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    public static IQueryable<Category> GetCategory(DbContext ctx, string categoryId) =>
        ctx.Set<Category>()
            .AsNoTracking()
            .Where(c => c.categoryId == categoryId);
}
```

FILE: GetCategoryList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryListQuery
{
    public static IQueryable<Category> GetCategoryList(DbContext ctx) =>
        ctx.Set<Category>()
            .AsNoTracking();
}
```

FILE: GetItemListByProduct.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    public static IQueryable<Item> GetItemListByProduct(DbContext ctx, string productId) =>
        from i in ctx.Set<Item>().AsNoTracking()
        join p in ctx.Set<Product>() on i.productId equals p.productId
        where i.productId == productId
        select i;
}
```

FILE: GetItem.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    public static IQueryable<Item> GetItem(DbContext ctx, string itemId) =>
        ctx.Set<Item>()
            .Include(i => i.product)
            .Include(i => i.inventory)
            .Where(i => i.itemId == itemId && i.product != null && i.inventory != null)
            .AsNoTracking();
}
```

FILE: GetInventoryQuantity.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    public static IQueryable GetInventoryQuantity(DbContext ctx, string itemId) =>
        ctx.Set<Inventory>()
            .AsNoTracking()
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
    public static IQueryable<LineItem> GetLineItemsByOrderId(DbContext ctx, int orderId) =>
        ctx.Set<LineItem>()
            .AsNoTracking()
            .Where(l => l.orderId == orderId);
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
    {
        const string sql = """
            SELECT
              ORDERS.BILLADDR1 AS billAddress1,
              ORDERS.BILLADDR2 AS billAddress2,
              ORDERS.BILLCITY AS billCity,
              ORDERS.BILLCOUNTRY AS billCountry,
              ORDERS.BILLSTATE AS billState,
              ORDERS.BILLTOFIRSTNAME AS billToFirstName,
              ORDERS.BILLTOLASTNAME AS billToLastName,
              ORDERS.BILLZIP AS billZip,
              ORDERS.SHIPADDR1 AS shipAddress1,
              ORDERS.SHIPADDR2 AS shipAddress2,
              ORDERS.SHIPCITY AS shipCity,
              ORDERS.SHIPCOUNTRY AS shipCountry,
              ORDERS.SHIPSTATE AS shipState,
              ORDERS.SHIPTOFIRSTNAME AS shipToFirstName,
              ORDERS.SHIPTOLASTNAME AS shipToLastName,
              ORDERS.SHIPZIP AS shipZip,
              ORDERS.CARDTYPE AS cardType,
              ORDERS.COURIER AS courier,
              ORDERS.CREDITCARD AS creditCard,
              ORDERS.EXPRDATE AS expiryDate,
              ORDERS.LOCALE AS locale,
              ORDERS.ORDERDATE AS orderDate,
              ORDERS.ORDERID AS orderId,
              ORDERS.TOTALPRICE AS totalPrice,
              ORDERS.USERID AS username,
              ORDERSTATUS.STATUS AS status
            FROM {{schema}}.ORDERS
            INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
            WHERE ORDERS.ORDERID = @orderId
            """;

        return ctx.Set<Order>()
            .FromSqlRaw(sql, new SqlParameter("@orderId", orderId))
            .AsNoTracking();
    }
}
```

FILE: GetOrder.sql | SqlQuery
```sql
SELECT
  ORDERS.BILLADDR1 AS billAddress1,
  ORDERS.BILLADDR2 AS billAddress2,
  ORDERS.BILLCITY AS billCity,
  ORDERS.BILLCOUNTRY AS billCountry,
  ORDERS.BILLSTATE AS billState,
  ORDERS.BILLTOFIRSTNAME AS billToFirstName,
  ORDERS.BILLTOLASTNAME AS billToLastName,
  ORDERS.BILLZIP AS billZip,
  ORDERS.SHIPADDR1 AS shipAddress1,
  ORDERS.SHIPADDR2 AS shipAddress2,
  ORDERS.SHIPCITY AS shipCity,
  ORDERS.SHIPCOUNTRY AS shipCountry,
  ORDERS.SHIPSTATE AS shipState,
  ORDERS.SHIPTOFIRSTNAME AS shipToFirstName,
  ORDERS.SHIPTOLASTNAME AS shipToLastName,
  ORDERS.SHIPZIP AS shipZip,
  ORDERS.CARDTYPE AS cardType,
  ORDERS.COURIER AS courier,
  ORDERS.CREDITCARD AS creditCard,
  ORDERS.EXPRDATE AS expiryDate,
  ORDERS.LOCALE AS locale,
  ORDERS.ORDERDATE AS orderDate,
  ORDERS.ORDERID AS orderId,
  ORDERS.TOTALPRICE AS totalPrice,
  ORDERS.USERID AS username,
  ORDERSTATUS.STATUS AS status
FROM {{schema}}.ORDERS
INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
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
    {
        const string sql = """
            SELECT
              ORDERS.BILLADDR1 AS billAddress1,
              ORDERS.BILLADDR2 AS billAddress2,
              ORDERS.BILLCITY AS billCity,
              ORDERS.BILLCOUNTRY AS billCountry,
              ORDERS.BILLSTATE AS billState,
              ORDERS.BILLTOFIRSTNAME AS billToFirstName,
              ORDERS.BILLTOLASTNAME AS billToLastName,
              ORDERS.BILLZIP AS billZip,
              ORDERS.SHIPADDR1 AS shipAddress1,
              ORDERS.SHIPADDR2 AS shipAddress2,
              ORDERS.SHIPCITY AS shipCity,
              ORDERS.SHIPCOUNTRY AS shipCountry,
              ORDERS.SHIPSTATE AS shipState,
              ORDERS.SHIPTOFIRSTNAME AS shipToFirstName,
              ORDERS.SHIPTOLASTNAME AS shipToLastName,
              ORDERS.SHIPZIP AS shipZip,
              ORDERS.CARDTYPE AS cardType,
              ORDERS.COURIER AS courier,
              ORDERS.CREDITCARD AS creditCard,
              ORDERS.EXPRDATE AS expiryDate,
              ORDERS.LOCALE AS locale,
              ORDERS.ORDERDATE AS orderDate,
              ORDERS.ORDERID AS orderId,
              ORDERS.TOTALPRICE AS totalPrice,
              ORDERS.USERID AS username,
              ORDERSTATUS.STATUS AS status
            FROM {{schema}}.ORDERS
            INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
            WHERE ORDERS.USERID = @username
            """;

        return ctx.Set<Order>()
            .FromSqlRaw(sql, new SqlParameter("@username", username))
            .AsNoTracking()
            .OrderBy(o => o.orderDate);
    }
}
```

FILE: GetOrdersByUsername.sql | SqlQuery
```sql
SELECT
  ORDERS.BILLADDR1 AS billAddress1,
  ORDERS.BILLADDR2 AS billAddress2,
  ORDERS.BILLCITY AS billCity,
  ORDERS.BILLCOUNTRY AS billCountry,
  ORDERS.BILLSTATE AS billState,
  ORDERS.BILLTOFIRSTNAME AS billToFirstName,
  ORDERS.BILLTOLASTNAME AS billToLastName,
  ORDERS.BILLZIP AS billZip,
  ORDERS.SHIPADDR1 AS shipAddress1,
  ORDERS.SHIPADDR2 AS shipAddress2,
  ORDERS.SHIPCITY AS shipCity,
  ORDERS.SHIPCOUNTRY AS shipCountry,
  ORDERS.SHIPSTATE AS shipState,
  ORDERS.SHIPTOFIRSTNAME AS shipToFirstName,
  ORDERS.SHIPTOLASTNAME AS shipToLastName,
  ORDERS.SHIPZIP AS shipZip,
  ORDERS.CARDTYPE AS cardType,
  ORDERS.COURIER AS courier,
  ORDERS.CREDITCARD AS creditCard,
  ORDERS.EXPRDATE AS expiryDate,
  ORDERS.LOCALE AS locale,
  ORDERS.ORDERDATE AS orderDate,
  ORDERS.ORDERID AS orderId,
  ORDERS.TOTALPRICE AS totalPrice,
  ORDERS.USERID AS username,
  ORDERSTATUS.STATUS AS status
FROM {{schema}}.ORDERS
INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
WHERE ORDERS.USERID = @username
```

FILE: GetProduct.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
    public static IQueryable<Product> GetProduct(DbContext ctx, string productId) =>
        ctx.Set<Product>()
            .AsNoTracking()
            .Where(p => p.productId == productId);
}
```

FILE: GetProductListByCategory.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
    public static IQueryable<Product> GetProductListByCategory(DbContext ctx, string categoryId) =>
        ctx.Set<Product>()
            .AsNoTracking()
            .Where(p => p.categoryId == categoryId);
}
```

FILE: SearchProductList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
    public static IQueryable<Product> SearchProductList(DbContext ctx, string keywords) =>
        ctx.Set<Product>()
            .AsNoTracking()
            .Where(p => EF.Functions.Like(p.name!.ToLower(), keywords));
}
```

FILE: GetSequence.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    public static IQueryable<Sequence> GetSequence(DbContext ctx, Sequence sequence) =>
        ctx.Set<Sequence>()
            .AsNoTracking()
            .Where(s => s.name == sequence.name);
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated to me in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace org.mybatis.jpetstore.domain (the input package) is used as a file-scoped namespace in every file.",
    "Property names are kept in the input's camelCase spelling (username, firstName, ...), since EF Core does not require another spelling.",
    "Only the queries listed in the task plus getSequence (SequenceMapper.xml) are translated; the insert/update methods of the Java interfaces have no SQL in the XML files and are not translated.",
    "The schema placeholder {{schema}} is written literally in every [Table] annotation and in every SQL text.",
    "Account and Order rows come from several joined tables, so their queries are written as SQL (FromSqlRaw, SqlQuery files). Each SQL aliases its output columns to the camelCase names of the entity properties, and every mapped property of Account and Order is returned by its SQL.",
    "Order.status comes from ORDERSTATUS.STATUS, which is not a column of ORDERS. Order is therefore mapped to ORDERS with a status property whose column is not in ORDERS; Order must not be queried with LINQ, only through its SQL queries.",
    "ORDERSTATUS is assumed to hold ORDERID and STATUS and one row per order in the normal case. If several status rows exist for an order, the SQL returns one row per status row, as the input's join does.",
    "The ORDER BY ORDERDATE of getOrdersByUsername is expressed as a LINQ OrderBy(orderDate) on top of the SQL, because SQL Server rejects ORDER BY inside the subquery EF Core creates. Rows with equal ORDERDATE have no defined order, as in the input.",
    "PROFILE.MYLISTOPT and PROFILE.BANNEROPT are assumed to be integer columns. The SQL converts them with CAST(CASE WHEN col <> 0 THEN 1 ELSE 0 END AS bit), matching JDBC getBoolean (non-zero is true, NULL is false).",
    "The raw SQL is passed with SqlParameter objects named @username, @password and @orderId; each .sql file holds the same statement as the constant in its query file.",
    "Every query method ends in AsNoTracking(), so each result row is a separate instance even when keys repeat across rows. The context itself is not configured.",
    "Item.quantity is [NotMapped] and computed from the inventory navigation (INVENTORY.QTY, one row per item, assumed one-to-one by ITEMID). getItem includes the inventory and product navigations and filters with not-null tests, which gives the same inner-join rows as the input. getItemListByProduct returns quantity 0, since its field list does not contain quantity.",
    "Item to PRODUCT in getItemListByProduct is an inner join expressed as a LINQ join; PRODUCT.PRODUCTID is assumed to be the primary key of PRODUCT, so the join adds no duplicate rows.",
    "An Inventory entity class is added for the INVENTORY table, which the input only reads through SQL; it is a public mapped class and is registered with the other entities.",
    "getInventoryQuantity returns IQueryable of anonymous objects with the member value, as the task's projection rule requires, although the MyBatis source maps a single int.",
    "LineItem.item and LineItem.total are [NotMapped] and are not loaded by getLineItemsByOrderId; Order.lineItems is [NotMapped] as well. Account.password is [NotMapped] because the input's account queries do not select it.",
    "LINEITEM has the composite key (ORDERID, LINENUM), declared with [PrimaryKey].",
    "The setters in the Java classes that trim categoryId, itemId and productId are not reproduced; the key values are assumed to have no surrounding spaces.",
    "Money columns are declared as decimal(10,2) in the model for precision; this affects only the model, not the values read.",
    "Name matching of the raw SQL output columns to the entity properties relies on the case-insensitive collation SQL_Latin1_General_CP1_CI_AS of the database.",
    "SearchProductList uses EF.Functions.Like(LOWER(name), keywords), the same as lower(name) LIKE keywords; the keywords are used as the caller gives them, including any % wildcards.",
    "GetSequence is translated although the task's call list omits it, because SequenceMapper.xml defines it; its parameter keeps the input name sequence and the comparison uses sequence.name.",
    "The column types and key uniqueness of the input tables (CATEGORY.CATID, PRODUCT.PRODUCTID, ITEM.ITEMID, INVENTORY.ITEMID, ORDERS.ORDERID, SEQUENCE.NAME, ACCOUNT.USERID) are assumed from the JPetStore schema; no table was inspected.",
    "Nullable reference types are used: columns that may be null are typed as nullable; key properties are non-nullable with null! initialisers.",
    "No tool, search, repository, file or other context was used to produce this answer."
  ]
}
```