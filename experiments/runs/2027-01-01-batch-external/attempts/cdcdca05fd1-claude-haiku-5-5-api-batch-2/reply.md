FILE: Account.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("ACCOUNT", Schema = "{{schema}}")]
public class Account
{
    [Key]
    [Column("USERID")]
    public string Username { get; set; } = null!;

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

    [Column("FAVCATEGORY")]
    public string? FavouriteCategoryId { get; set; }

    [Column("LANGPREF")]
    public string? LanguagePreference { get; set; }

    [Column("MYLISTOPT")]
    public bool ListOption { get; set; }

    [Column("BANNEROPT")]
    public bool BannerOption { get; set; }

    [Column("BANNERNAME")]
    public string? BannerName { get; set; }
}
```

FILE: Category.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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

namespace Shop;

[Table("ITEM", Schema = "{{schema}}")]
public class Item
{
    [Key]
    [Column("ITEMID")]
    public string ItemId { get; set; } = null!;

    [Column("LISTPRICE", TypeName = "decimal(18,2)")]
    public decimal? ListPrice { get; set; }

    [Column("UNITCOST", TypeName = "decimal(18,2)")]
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

    [Column("QTY")]
    public int Quantity { get; set; }

    [NotMapped]
    public Product? Product { get; set; }
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Shop;

[PrimaryKey(nameof(OrderId), nameof(LineNumber))]
[Table("LINEITEM", Schema = "{{schema}}")]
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

    [Column("UNITPRICE", TypeName = "decimal(18,2)")]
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

namespace Shop;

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

    [Column("TOTALPRICE", TypeName = "decimal(18,2)")]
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

    [Column("STATUS")]
    public string? Status { get; set; }

    [NotMapped]
    public List<LineItem> LineItems { get; set; } = new();
}
```

FILE: Product.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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

FILE: Inventory.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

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

FILE: Sequence.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop;

[Table("SEQUENCE", Schema = "{{schema}}")]
public class Sequence
{
    [Key]
    [Column("NAME")]
    public string Name { get; set; } = null!;

    [Column("NEXTID")]
    public int NextId { get; set; }
}
```

FILE: GetAccountByUsername.cs | CSharpQuery
```csharp
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetAccountByUsernameQuery
{
    private const string Sql = """
        SELECT
          SIGNON.USERNAME AS USERID,
          ACCOUNT.EMAIL,
          ACCOUNT.FIRSTNAME,
          ACCOUNT.LASTNAME,
          ACCOUNT.STATUS,
          ACCOUNT.ADDR1,
          ACCOUNT.ADDR2,
          ACCOUNT.CITY,
          ACCOUNT.STATE,
          ACCOUNT.ZIP,
          ACCOUNT.COUNTRY,
          ACCOUNT.PHONE,
          PROFILE.FAVCATEGORY,
          PROFILE.LANGPREF,
          CAST(CASE WHEN PROFILE.MYLISTOPT <> 0 THEN 1 ELSE 0 END AS bit) AS MYLISTOPT,
          CAST(CASE WHEN PROFILE.BANNEROPT <> 0 THEN 1 ELSE 0 END AS bit) AS BANNEROPT,
          BANNERDATA.BANNERNAME
        FROM {{schema}}.ACCOUNT
        INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
        INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
        INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
        WHERE ACCOUNT.USERID = @username
        """;

    public static IQueryable<Account> GetAccountByUsername(DbContext ctx, string username)
    {
        return ctx.Set<Account>()
            .FromSqlRaw(Sql, new SqlParameter("@username", username))
            .AsNoTracking();
    }
}
```

FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetAccountByUsernameAndPasswordQuery
{
    private const string Sql = """
        SELECT
          SIGNON.USERNAME AS USERID,
          ACCOUNT.EMAIL,
          ACCOUNT.FIRSTNAME,
          ACCOUNT.LASTNAME,
          ACCOUNT.STATUS,
          ACCOUNT.ADDR1,
          ACCOUNT.ADDR2,
          ACCOUNT.CITY,
          ACCOUNT.STATE,
          ACCOUNT.ZIP,
          ACCOUNT.COUNTRY,
          ACCOUNT.PHONE,
          PROFILE.FAVCATEGORY,
          PROFILE.LANGPREF,
          CAST(CASE WHEN PROFILE.MYLISTOPT <> 0 THEN 1 ELSE 0 END AS bit) AS MYLISTOPT,
          CAST(CASE WHEN PROFILE.BANNEROPT <> 0 THEN 1 ELSE 0 END AS bit) AS BANNEROPT,
          BANNERDATA.BANNERNAME
        FROM {{schema}}.ACCOUNT
        INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
        INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
        INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
        WHERE ACCOUNT.USERID = @username
          AND SIGNON.PASSWORD = @password
        """;

    public static IQueryable<Account> GetAccountByUsernameAndPassword(DbContext ctx, string username, string password)
    {
        return ctx.Set<Account>()
            .FromSqlRaw(Sql,
                new SqlParameter("@username", username),
                new SqlParameter("@password", password))
            .AsNoTracking();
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
            .AsNoTracking()
            .Where(c => c.CategoryId == categoryId);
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
            .AsNoTracking();
    }
}
```

FILE: GetItemListByProduct.cs | CSharpQuery
```csharp
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetItemListByProductQuery
{
    private const string Sql = """
        SELECT
          I.ITEMID,
          I.LISTPRICE,
          I.UNITCOST,
          I.SUPPLIER,
          I.STATUS,
          I.ATTR1,
          I.ATTR2,
          I.ATTR3,
          I.ATTR4,
          I.ATTR5,
          0 AS QTY
        FROM {{schema}}.ITEM I
        INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
        WHERE I.PRODUCTID = @productId
        """;

    public static IQueryable<Item> GetItemListByProduct(DbContext ctx, string productId)
    {
        return ctx.Set<Item>()
            .FromSqlRaw(Sql, new SqlParameter("@productId", productId))
            .AsNoTracking();
    }
}
```

FILE: GetItem.cs | CSharpQuery
```csharp
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetItemQuery
{
    private const string Sql = """
        SELECT
          I.ITEMID,
          I.LISTPRICE,
          I.UNITCOST,
          I.SUPPLIER,
          I.STATUS,
          I.ATTR1,
          I.ATTR2,
          I.ATTR3,
          I.ATTR4,
          I.ATTR5,
          V.QTY
        FROM {{schema}}.ITEM I
        INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID
        INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
        WHERE I.ITEMID = @itemId
        """;

    public static IQueryable<Item> GetItem(DbContext ctx, string itemId)
    {
        return ctx.Set<Item>()
            .FromSqlRaw(Sql, new SqlParameter("@itemId", itemId))
            .AsNoTracking();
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
            .AsNoTracking()
            .Where(v => v.ItemId == itemId)
            .Select(v => new { value = v.Quantity });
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
            .AsNoTracking()
            .Where(li => li.OrderId == orderId);
    }
}
```

FILE: GetOrder.cs | CSharpQuery
```csharp
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetOrderQuery
{
    private const string Sql = """
        SELECT
          ORDERS.BILLADDR1,
          ORDERS.BILLADDR2,
          ORDERS.BILLCITY,
          ORDERS.BILLCOUNTRY,
          ORDERS.BILLSTATE,
          ORDERS.BILLTOFIRSTNAME,
          ORDERS.BILLTOLASTNAME,
          ORDERS.BILLZIP,
          ORDERS.SHIPADDR1,
          ORDERS.SHIPADDR2,
          ORDERS.SHIPCITY,
          ORDERS.SHIPCOUNTRY,
          ORDERS.SHIPSTATE,
          ORDERS.SHIPTOFIRSTNAME,
          ORDERS.SHIPTOLASTNAME,
          ORDERS.SHIPZIP,
          ORDERS.CARDTYPE,
          ORDERS.COURIER,
          ORDERS.CREDITCARD,
          ORDERS.EXPRDATE,
          ORDERS.LOCALE,
          ORDERS.ORDERDATE,
          ORDERS.ORDERID,
          ORDERS.TOTALPRICE,
          ORDERS.USERID,
          ORDERSTATUS.STATUS
        FROM {{schema}}.ORDERS
        INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
        WHERE ORDERS.ORDERID = @orderId
        """;

    public static IQueryable<Order> GetOrder(DbContext ctx, int orderId)
    {
        return ctx.Set<Order>()
            .FromSqlRaw(Sql, new SqlParameter("@orderId", orderId))
            .AsNoTracking();
    }
}
```

FILE: GetOrdersByUsername.cs | CSharpQuery
```csharp
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Shop;

public static class GetOrdersByUsernameQuery
{
    private const string Sql = """
        SELECT
          ORDERS.BILLADDR1,
          ORDERS.BILLADDR2,
          ORDERS.BILLCITY,
          ORDERS.BILLCOUNTRY,
          ORDERS.BILLSTATE,
          ORDERS.BILLTOFIRSTNAME,
          ORDERS.BILLTOLASTNAME,
          ORDERS.BILLZIP,
          ORDERS.SHIPADDR1,
          ORDERS.SHIPADDR2,
          ORDERS.SHIPCITY,
          ORDERS.SHIPCOUNTRY,
          ORDERS.SHIPSTATE,
          ORDERS.SHIPTOFIRSTNAME,
          ORDERS.SHIPTOLASTNAME,
          ORDERS.SHIPZIP,
          ORDERS.CARDTYPE,
          ORDERS.COURIER,
          ORDERS.CREDITCARD,
          ORDERS.EXPRDATE,
          ORDERS.LOCALE,
          ORDERS.ORDERDATE,
          ORDERS.ORDERID,
          ORDERS.TOTALPRICE,
          ORDERS.USERID,
          ORDERSTATUS.STATUS
        FROM {{schema}}.ORDERS
        INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
        WHERE ORDERS.USERID = @username
        """;

    public static IQueryable<Order> GetOrdersByUsername(DbContext ctx, string username)
    {
        return ctx.Set<Order>()
            .FromSqlRaw(Sql, new SqlParameter("@username", username))
            .AsNoTracking()
            .OrderBy(o => o.OrderDate);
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
            .AsNoTracking()
            .Where(p => p.ProductId == productId);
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
            .AsNoTracking()
            .Where(p => p.CategoryId == categoryId);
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
            .AsNoTracking()
            .Where(p => EF.Functions.Like(p.Name!.ToLower(), keywords));
    }
}
```

FILE: GetAccountByUsername.sql | SqlQuery
```sql
SELECT
  SIGNON.USERNAME AS USERID,
  ACCOUNT.EMAIL,
  ACCOUNT.FIRSTNAME,
  ACCOUNT.LASTNAME,
  ACCOUNT.STATUS,
  ACCOUNT.ADDR1,
  ACCOUNT.ADDR2,
  ACCOUNT.CITY,
  ACCOUNT.STATE,
  ACCOUNT.ZIP,
  ACCOUNT.COUNTRY,
  ACCOUNT.PHONE,
  PROFILE.FAVCATEGORY,
  PROFILE.LANGPREF,
  CAST(CASE WHEN PROFILE.MYLISTOPT <> 0 THEN 1 ELSE 0 END AS bit) AS MYLISTOPT,
  CAST(CASE WHEN PROFILE.BANNEROPT <> 0 THEN 1 ELSE 0 END AS bit) AS BANNEROPT,
  BANNERDATA.BANNERNAME
FROM {{schema}}.ACCOUNT
INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = @username
```

FILE: GetAccountByUsernameAndPassword.sql | SqlQuery
```sql
SELECT
  SIGNON.USERNAME AS USERID,
  ACCOUNT.EMAIL,
  ACCOUNT.FIRSTNAME,
  ACCOUNT.LASTNAME,
  ACCOUNT.STATUS,
  ACCOUNT.ADDR1,
  ACCOUNT.ADDR2,
  ACCOUNT.CITY,
  ACCOUNT.STATE,
  ACCOUNT.ZIP,
  ACCOUNT.COUNTRY,
  ACCOUNT.PHONE,
  PROFILE.FAVCATEGORY,
  PROFILE.LANGPREF,
  CAST(CASE WHEN PROFILE.MYLISTOPT <> 0 THEN 1 ELSE 0 END AS bit) AS MYLISTOPT,
  CAST(CASE WHEN PROFILE.BANNEROPT <> 0 THEN 1 ELSE 0 END AS bit) AS BANNEROPT,
  BANNERDATA.BANNERNAME
FROM {{schema}}.ACCOUNT
INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = @username
  AND SIGNON.PASSWORD = @password
```

FILE: GetItemListByProduct.sql | SqlQuery
```sql
SELECT
  I.ITEMID,
  I.LISTPRICE,
  I.UNITCOST,
  I.SUPPLIER,
  I.STATUS,
  I.ATTR1,
  I.ATTR2,
  I.ATTR3,
  I.ATTR4,
  I.ATTR5,
  0 AS QTY
FROM {{schema}}.ITEM I
INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
WHERE I.PRODUCTID = @productId
```

FILE: GetItem.sql | SqlQuery
```sql
SELECT
  I.ITEMID,
  I.LISTPRICE,
  I.UNITCOST,
  I.SUPPLIER,
  I.STATUS,
  I.ATTR1,
  I.ATTR2,
  I.ATTR3,
  I.ATTR4,
  I.ATTR5,
  V.QTY
FROM {{schema}}.ITEM I
INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID
INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
WHERE I.ITEMID = @itemId
```

FILE: GetOrder.sql | SqlQuery
```sql
SELECT
  ORDERS.BILLADDR1,
  ORDERS.BILLADDR2,
  ORDERS.BILLCITY,
  ORDERS.BILLCOUNTRY,
  ORDERS.BILLSTATE,
  ORDERS.BILLTOFIRSTNAME,
  ORDERS.BILLTOLASTNAME,
  ORDERS.BILLZIP,
  ORDERS.SHIPADDR1,
  ORDERS.SHIPADDR2,
  ORDERS.SHIPCITY,
  ORDERS.SHIPCOUNTRY,
  ORDERS.SHIPSTATE,
  ORDERS.SHIPTOFIRSTNAME,
  ORDERS.SHIPTOLASTNAME,
  ORDERS.SHIPZIP,
  ORDERS.CARDTYPE,
  ORDERS.COURIER,
  ORDERS.CREDITCARD,
  ORDERS.EXPRDATE,
  ORDERS.LOCALE,
  ORDERS.ORDERDATE,
  ORDERS.ORDERID,
  ORDERS.TOTALPRICE,
  ORDERS.USERID,
  ORDERSTATUS.STATUS
FROM {{schema}}.ORDERS
INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
WHERE ORDERS.ORDERID = @orderId
```

FILE: GetOrdersByUsername.sql | SqlQuery
```sql
SELECT
  ORDERS.BILLADDR1,
  ORDERS.BILLADDR2,
  ORDERS.BILLCITY,
  ORDERS.BILLCOUNTRY,
  ORDERS.BILLSTATE,
  ORDERS.BILLTOFIRSTNAME,
  ORDERS.BILLTOLASTNAME,
  ORDERS.BILLZIP,
  ORDERS.SHIPADDR1,
  ORDERS.SHIPADDR2,
  ORDERS.SHIPCITY,
  ORDERS.SHIPCOUNTRY,
  ORDERS.SHIPSTATE,
  ORDERS.SHIPTOFIRSTNAME,
  ORDERS.SHIPTOLASTNAME,
  ORDERS.SHIPZIP,
  ORDERS.CARDTYPE,
  ORDERS.COURIER,
  ORDERS.CREDITCARD,
  ORDERS.EXPRDATE,
  ORDERS.LOCALE,
  ORDERS.ORDERDATE,
  ORDERS.ORDERID,
  ORDERS.TOTALPRICE,
  ORDERS.USERID,
  ORDERSTATUS.STATUS
FROM {{schema}}.ORDERS
INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
WHERE ORDERS.USERID = @username
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Primary keys assumed: ACCOUNT.USERID, CATEGORY.CATID, PRODUCT.PRODUCTID, ITEM.ITEMID, INVENTORY.ITEMID, ORDERS.ORDERID, SEQUENCE.NAME, and the composite key (ORDERID, LINENUM) of LINEITEM. No DDL was given; these were inferred from the SQL.",
    "Column types assumed: MYLISTOPT and BANNEROPT are numeric flags (0 = false); the SQL converts them with CASE ... <> 0 and CAST to bit, which also gives false for NULL as MyBatis does. Decimal columns are assumed to fit decimal(18,2) (the TypeName only matters for schema generation, which is not used). Int columns are assumed NOT NULL.",
    "Entity classes map to their primary table. Properties whose columns live in other tables (PROFILE, SIGNON, BANNERDATA, ORDERSTATUS) are mapped with their source column names so that FromSqlRaw can read them. Plain LINQ over Account or Order would therefore reference columns that do not exist on the primary table; the translated queries never do that. Item.Quantity is mapped to QTY for the same reason, and GetItemListByProduct returns 0 AS QTY, matching the int default MyBatis leaves.",
    "Account.Password, Item.Product, LineItem.Item, LineItem.Total and Order.LineItems are [NotMapped]. MyBatis does not fill them in these queries (Password is not selected; Product and Item are not in the listed fields; Total is set only by calculateTotal and stays null when loaded by MyBatis; LineItems stays empty).",
    "Inventory is an entity added for the INVENTORY table, needed by GetInventoryQuantity. It is not an input class.",
    "Sequence.java is translated as an entity. Its getSequence query is not in the list of queries, so it has no query file.",
    "Not translated because they are not in the list of queries: insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, updateInventoryQuantity, insertLineItem, insertOrder, insertOrderStatus, getSequence, updateSequence. Java business methods (Order.initOrder, addLineItem, getFormattedOrderDate, LineItem.calculateTotal, toString methods) are not translated.",
    "AsNoTracking() is added to every query method so that rows duplicated by joins (for example several ORDERSTATUS rows for one order) are returned as many times as MyBatis returns them; identity resolution would otherwise merge them. The caller's context configuration is not changed.",
    "The ORDER BY of getOrdersByUsername is not in the SQL text, because SQL Server rejects ORDER BY in the derived table that EF Core wraps around FromSqlRaw. It is applied as OrderBy(OrderDate) on the outer query. Ties in ORDERDATE have no defined order in either version.",
    "Java setters that trim the identifiers (Category.setCategoryId, Item.setItemId, Product.setProductId) are not reproduced, because EF Core materializes through the backing field and does not call setters. The translation assumes the stored key values have no surrounding whitespace.",
    "Parameters are passed as SqlParameter values named @username, @password, @productId, @itemId, @orderId. String parameters are sent as nvarchar, and comparison follows the database collation SQL_Latin1_General_CP1_CI_AS, as in MyBatis.",
    "SearchProductList uses EF.Functions.Like(LOWER(NAME), keywords), which is equivalent to the source lower(name) like #{keywords}; the keywords are passed as given, with the same wildcards.",
    "Nullable reference types: key columns are non-nullable string or int; other string, decimal and DateTime columns are nullable. Non-key string columns are assumed nullable, as MyBatis would return null for them.",
    "The C# namespace is Shop. Every query class is named <Query>Query so that it does not clash with its method name. The SQL text of each FromSql query is kept identically in the .sql file and in the C# constant; the C# constant is the one that runs.",
    "The namespace Shop and the schema placeholder {{schema}} are written as specified; the Table attribute uses Schema = \"{{schema}}\" on every entity."
  ]
}
```