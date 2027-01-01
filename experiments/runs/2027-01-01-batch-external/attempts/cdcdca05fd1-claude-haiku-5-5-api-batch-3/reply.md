FILE: Account.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Org.Mybatis.Jpetstore.Domain;

[Table("ACCOUNT", Schema = "{{schema}}")]
public class Account
{
    [Key]
    [Column("USERID")]
    public string Username { get; set; } = string.Empty;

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

    [Column("LANGPREF")]
    public string? LanguagePreference { get; set; }

    [Column("FAVCATEGORY")]
    public string? FavouriteCategoryId { get; set; }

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

namespace Org.Mybatis.Jpetstore.Domain;

[Table("CATEGORY", Schema = "{{schema}}")]
public class Category
{
    [Key]
    [Column("CATID")]
    public string CategoryId { get; set; } = string.Empty;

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

namespace Org.Mybatis.Jpetstore.Domain;

[Table("ITEM", Schema = "{{schema}}")]
public class Item
{
    [Key]
    [Column("ITEMID")]
    public string ItemId { get; set; } = string.Empty;

    [Column("LISTPRICE")]
    public decimal? ListPrice { get; set; }

    [Column("UNITCOST")]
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

    // QTY is not a column of ITEM; the queries that return Item select it from INVENTORY
    // and supply it under this name (see the SQL of the queries).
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

namespace Org.Mybatis.Jpetstore.Domain;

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

    [Column("UNITPRICE")]
    public decimal? UnitPrice { get; set; }

    [NotMapped]
    public Item? Item { get; set; }

    [NotMapped]
    public decimal? Total => Item?.ListPrice * Quantity;
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Globalization;

namespace Org.Mybatis.Jpetstore.Domain;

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

    [Column("TOTALPRICE")]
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

    // STATUS is not a column of ORDERS; the queries that return Order select it from ORDERSTATUS.
    [Column("STATUS")]
    public string? Status { get; set; }

    [NotMapped]
    public List<LineItem> LineItems { get; set; } = new();

    [NotMapped]
    public string? FormattedOrderDate => OrderDate?.ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture);
}
```

FILE: Product.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Org.Mybatis.Jpetstore.Domain;

[Table("PRODUCT", Schema = "{{schema}}")]
public class Product
{
    [Key]
    [Column("PRODUCTID")]
    public string ProductId { get; set; } = string.Empty;

    [Column("CATEGORY")]
    public string? CategoryId { get; set; }

    [Column("NAME")]
    public string? Name { get; set; }

    [Column("DESCN")]
    public string? Description { get; set; }
}
```

FILE: Sequence.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Org.Mybatis.Jpetstore.Domain;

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
    public string Name { get; set; } = string.Empty;

    [Column("NEXTID")]
    public int NextId { get; set; }
}
```

FILE: Inventory.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Org.Mybatis.Jpetstore.Domain;

[Table("INVENTORY", Schema = "{{schema}}")]
public class Inventory
{
    [Key]
    [Column("ITEMID")]
    public string ItemId { get; set; } = string.Empty;

    [Column("QTY")]
    public int Quantity { get; set; }
}
```

FILE: GetAccountByUsernameQuery.cs | CSharpQuery
```csharp
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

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
          PROFILE.LANGPREF,
          PROFILE.FAVCATEGORY,
          CAST(ISNULL(PROFILE.MYLISTOPT, 0) AS BIT) AS MYLISTOPT,
          CAST(ISNULL(PROFILE.BANNEROPT, 0) AS BIT) AS BANNEROPT,
          BANNERDATA.BANNERNAME
        FROM {{schema}}.ACCOUNT
        INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
        INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
        INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
        WHERE ACCOUNT.USERID = @username
        """;

    public static IQueryable<Account> GetAccountByUsername(DbContext ctx, string username)
        => ctx.Set<Account>().FromSqlRaw(Sql, new SqlParameter("username", username));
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
  PROFILE.LANGPREF,
  PROFILE.FAVCATEGORY,
  CAST(ISNULL(PROFILE.MYLISTOPT, 0) AS BIT) AS MYLISTOPT,
  CAST(ISNULL(PROFILE.BANNEROPT, 0) AS BIT) AS BANNEROPT,
  BANNERDATA.BANNERNAME
FROM {{schema}}.ACCOUNT
INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = @username
```

FILE: GetAccountByUsernameAndPasswordQuery.cs | CSharpQuery
```csharp
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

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
          PROFILE.LANGPREF,
          PROFILE.FAVCATEGORY,
          CAST(ISNULL(PROFILE.MYLISTOPT, 0) AS BIT) AS MYLISTOPT,
          CAST(ISNULL(PROFILE.BANNEROPT, 0) AS BIT) AS BANNEROPT,
          BANNERDATA.BANNERNAME
        FROM {{schema}}.ACCOUNT
        INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
        INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
        INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
        WHERE ACCOUNT.USERID = @username
          AND SIGNON.PASSWORD = @password
        """;

    public static IQueryable<Account> GetAccountByUsernameAndPassword(DbContext ctx, string username, string password)
        => ctx.Set<Account>().FromSqlRaw(
            Sql,
            new SqlParameter("username", username),
            new SqlParameter("password", password));
}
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
  PROFILE.LANGPREF,
  PROFILE.FAVCATEGORY,
  CAST(ISNULL(PROFILE.MYLISTOPT, 0) AS BIT) AS MYLISTOPT,
  CAST(ISNULL(PROFILE.BANNEROPT, 0) AS BIT) AS BANNEROPT,
  BANNERDATA.BANNERNAME
FROM {{schema}}.ACCOUNT
INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = @username
  AND SIGNON.PASSWORD = @password
```

FILE: GetCategoryQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetCategoryQuery
{
    public static IQueryable<Category> GetCategory(DbContext ctx, string categoryId)
        => ctx.Set<Category>().Where(c => c.CategoryId == categoryId);
}
```

FILE: GetCategoryListQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetCategoryListQuery
{
    public static IQueryable<Category> GetCategoryList(DbContext ctx)
        => ctx.Set<Category>();
}
```

FILE: GetItemListByProductQuery.cs | CSharpQuery
```csharp
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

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
          ISNULL(V.QTY, 0) AS QTY
        FROM {{schema}}.ITEM I
        INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
        LEFT OUTER JOIN {{schema}}.INVENTORY V ON V.ITEMID = I.ITEMID
        WHERE I.PRODUCTID = @productId
        """;

    public static IQueryable<Item> GetItemListByProduct(DbContext ctx, string productId)
        => ctx.Set<Item>().FromSqlRaw(Sql, new SqlParameter("productId", productId));
}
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
  ISNULL(V.QTY, 0) AS QTY
FROM {{schema}}.ITEM I
INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
LEFT OUTER JOIN {{schema}}.INVENTORY V ON V.ITEMID = I.ITEMID
WHERE I.PRODUCTID = @productId
```

FILE: GetItemQuery.cs | CSharpQuery
```csharp
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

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
        => ctx.Set<Item>().FromSqlRaw(Sql, new SqlParameter("itemId", itemId));
}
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

FILE: GetInventoryQuantityQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetInventoryQuantityQuery
{
    public static IQueryable GetInventoryQuantity(DbContext ctx, string itemId)
        => ctx.Set<Inventory>()
            .Where(i => i.ItemId == itemId)
            .Select(i => new { value = i.Quantity });
}
```

FILE: GetLineItemsByOrderIdQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetLineItemsByOrderIdQuery
{
    public static IQueryable<LineItem> GetLineItemsByOrderId(DbContext ctx, int orderId)
        => ctx.Set<LineItem>().Where(l => l.OrderId == orderId);
}
```

FILE: GetOrderQuery.cs | CSharpQuery
```csharp
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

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
        => ctx.Set<Order>()
            .FromSqlRaw(Sql, new SqlParameter("orderId", orderId))
            .AsNoTracking();
}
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

FILE: GetOrdersByUsernameQuery.cs | CSharpQuery
```csharp
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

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
        => ctx.Set<Order>()
            .FromSqlRaw(Sql, new SqlParameter("username", username))
            .AsNoTracking()
            .OrderBy(o => o.OrderDate);
}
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

FILE: GetProductQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetProductQuery
{
    public static IQueryable<Product> GetProduct(DbContext ctx, string productId)
        => ctx.Set<Product>().Where(p => p.ProductId == productId);
}
```

FILE: GetProductListByCategoryQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetProductListByCategoryQuery
{
    public static IQueryable<Product> GetProductListByCategory(DbContext ctx, string categoryId)
        => ctx.Set<Product>().Where(p => p.CategoryId == categoryId);
}
```

FILE: SearchProductListQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class SearchProductListQuery
{
    public static IQueryable<Product> SearchProductList(DbContext ctx, string keywords)
        => ctx.Set<Product>().Where(p => EF.Functions.Like(p.Name!.ToLower(), keywords));
}
```

FILE: GetSequenceQuery.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetSequenceQuery
{
    public static IQueryable<Sequence> GetSequence(DbContext ctx, Sequence sequence)
        => ctx.Set<Sequence>().Where(s => s.Name == sequence.Name);
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact model version not certain to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: the input package org.mybatis.jpetstore.domain is translated to the C# namespace Org.Mybatis.Jpetstore.Domain, used by all entity and query files.",
    "Column types are not given in the input; no TypeName or MaxLength is set, so string parameters use the EF Core default mapping. Text and ID columns are assumed to carry no padding.",
    "Java setters that trim categoryId, productId and itemId are not reproduced: EF Core materializes through backing fields, and the trim is assumed to be a no-op on the data.",
    "ITEM has no QTY column; Item.Quantity is mapped to QTY and the two Item queries select QTY from INVENTORY, so that the FromSqlRaw composition finds every mapped column.",
    "GetItemListByProduct does not select quantity in its field list; it uses LEFT OUTER JOIN to INVENTORY with ISNULL(QTY, 0), which keeps the row set of the source because INVENTORY.ITEMID is assumed to be its primary key.",
    "GetItem uses INNER JOIN to INVENTORY, as the source query does.",
    "Order.status comes from ORDERSTATUS.STATUS, as in the source; ORDERS has no STATUS column. The Order entity maps the STATUS column, and the Order queries supply it from the join.",
    "ORDERSTATUS may hold several rows per order; the Order queries use AsNoTracking so that each row yields its own instance. This departs from the tracking default stated for the caller.",
    "GetOrdersByUsername: the ORDER BY ORDERDATE of the source is expressed with LINQ OrderBy, because an ORDER BY inside the SQL of FromSqlRaw is wrapped in a derived table, which SQL Server rejects. Ties in ORDERDATE are ordered arbitrarily, as in the source.",
    "Account: the joined columns (LANGPREF, FAVCATEGORY, MYLISTOPT, BANNEROPT, BANNERNAME) are mapped on the Account entity but exist only in the SQL text of the queries. Username maps to USERID, and the SQL outputs SIGNON.USERNAME AS USERID, as the source returns SIGNON.USERNAME.",
    "MYLISTOPT and BANNEROPT are cast to BIT with ISNULL(..., 0), so that an integer column yields bool and a NULL yields false, as MyBatis does for a primitive boolean.",
    "Account.password is not selected by any query of the source and is not populated here either; it is marked NotMapped.",
    "The SQL-based queries (FromSqlRaw) carry the SQL once in a C# raw string literal and once in the matching .sql file; parameters are passed as SqlParameter objects named after the query parameters.",
    "searchProductList: lower(name) like #{keywords} is translated to EF.Functions.Like(ToLower(Name), keywords); the caller passes the LIKE pattern, as the source expects.",
    "getInventoryQuantity returns the projection new { value = Quantity } from the Inventory entity, which is not in the input; it is added as an entity class for the INVENTORY table. The return type is the non-generic IQueryable.",
    "LineItem: the composite key (ORDERID, LINENUM) is declared with PrimaryKey. Item, and the computed Total, are NotMapped, as is Order.LineItems; the constructors taking Cart or CartItem are omitted because Cart and CartItem are not in the input.",
    "Order.FormattedOrderDate is kept as a computed NotMapped property; the init, addLineItem and calculateTotal business methods are omitted, because they depend on Cart and CartItem, which are not in the input, and they are not data access.",
    "Item.Product, the navigation to Product, is NotMapped, so that no relationship or shadow foreign key is created by convention.",
    "Order.OrderId is declared with DatabaseGenerated None, so that EF Core does not treat it as an identity column.",
    "Serializable and serialVersionUID are dropped: they have no meaning for EF Core.",
    "Mapper insert and update methods of the Java interfaces have no SQL in the XML files and are outside the list of queries; they are not translated. The MyBatis cache element is not translated.",
    "GetSequence is not in the list of queries, but its XML select is an input; it is translated as an extra LINQ query file taking a Sequence parameter named sequence, which matches the source parameter.",
    "Nullable reference types: string columns are declared string?, except keys, which are non-nullable. Decimal columns use decimal?, datetime uses DateTime?, and int and bool columns use non-nullable types, as the Java primitives do.",
    "The SQL uses the table names of the input with the {{schema}} placeholder, and every table annotation carries Schema = {{schema}}."
  ]
}
```