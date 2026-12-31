FILE: Account.cs | CSharpEntity
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class Account. Translated from Account.java.
///
/// The source SELECTs build an account from the ACCOUNT, SIGNON, PROFILE and
/// BANNERDATA tables, so this type is not a single-table entity: it is mapped as
/// a keyless entity type and is filled by the raw SQL queries in the query files
/// (every result column is aliased to the name of the property it fills).
/// </summary>
[Keyless]
public class Account
{
    /// <summary> The username. </summary>
    public string? Username { get; set; }

    /// <summary>
    /// The password. It lives in the SIGNON table and none of the translated
    /// SELECT statements returns it, so it is not part of the mapped shape.
    /// </summary>
    [NotMapped]
    public string? Password { get; set; }

    /// <summary> The email. </summary>
    public string? Email { get; set; }

    /// <summary> The first name. </summary>
    public string? FirstName { get; set; }

    /// <summary> The last name. </summary>
    public string? LastName { get; set; }

    /// <summary> The status. </summary>
    public string? Status { get; set; }

    /// <summary> The address1. </summary>
    public string? Address1 { get; set; }

    /// <summary> The address2. </summary>
    public string? Address2 { get; set; }

    /// <summary> The city. </summary>
    public string? City { get; set; }

    /// <summary> The state. </summary>
    public string? State { get; set; }

    /// <summary> The zip. </summary>
    public string? Zip { get; set; }

    /// <summary> The country. </summary>
    public string? Country { get; set; }

    /// <summary> The phone. </summary>
    public string? Phone { get; set; }

    /// <summary> The favourite category id. </summary>
    public string? FavouriteCategoryId { get; set; }

    /// <summary> The language preference. </summary>
    public string? LanguagePreference { get; set; }

    /// <summary> The list option. </summary>
    public bool ListOption { get; set; }

    /// <summary> The banner option. </summary>
    public bool BannerOption { get; set; }

    /// <summary> The banner name. </summary>
    public string? BannerName { get; set; }
}
```

FILE: Category.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class Category, translated from Category.java and mapped to
/// [{{schema}}].CATEGORY.
/// </summary>
[Table("CATEGORY", Schema = "{{schema}}")]
public class Category
{
    /// <summary> The category id. </summary>
    [Key]
    [Column("catid")]
    public string? CategoryId { get; set; }

    /// <summary> The name. </summary>
    [Column("name")]
    public string? Name { get; set; }

    /// <summary> The description. </summary>
    [Column("descn")]
    public string? Description { get; set; }
}
```

FILE: Inventory.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The inventory table ([{{schema}}].INVENTORY). The input has no domain class
/// for this table, but ItemMapper.getInventoryQuantity and ItemMapper.getItem
/// read it, so it is mapped here; it is only used by the query files.
/// </summary>
[Table("INVENTORY", Schema = "{{schema}}")]
public class Inventory
{
    /// <summary> The item id. </summary>
    [Key]
    [Column("itemid")]
    public string? ItemId { get; set; }

    /// <summary> The quantity. </summary>
    [Column("qty")]
    public int Qty { get; set; }
}
```

FILE: Item.cs | CSharpEntity
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class Item. Translated from Item.java.
///
/// The source SELECTs build an item from the ITEM table joined to PRODUCT (and,
/// for getItem, to INVENTORY), so this type is mapped as a keyless entity type
/// and is filled by the raw SQL queries in the query files.
/// </summary>
[Keyless]
public class Item
{
    /// <summary> The item id. </summary>
    public string? ItemId { get; set; }

    /// <summary> The list price. </summary>
    public decimal? ListPrice { get; set; }

    /// <summary> The unit cost. </summary>
    public decimal? UnitCost { get; set; }

    /// <summary> The supplier id. </summary>
    public int SupplierId { get; set; }

    /// <summary> The status. </summary>
    public string? Status { get; set; }

    /// <summary> The attribute1. </summary>
    public string? Attribute1 { get; set; }

    /// <summary> The attribute2. </summary>
    public string? Attribute2 { get; set; }

    /// <summary> The attribute3. </summary>
    public string? Attribute3 { get; set; }

    /// <summary> The attribute4. </summary>
    public string? Attribute4 { get; set; }

    /// <summary> The attribute5. </summary>
    public string? Attribute5 { get; set; }

    /// <summary>
    /// The product. The source queries select the product columns into this
    /// property, but no caller reads them and the product columns are not
    /// columns of the ITEM table, so the property is not mapped.
    /// </summary>
    [NotMapped]
    public Product? Product { get; set; }

    /// <summary> The quantity. Filled from the INVENTORY join of getItem. </summary>
    public int Quantity { get; set; }
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class LineItem, translated from LineItem.java and mapped to
/// [{{schema}}].LINEITEM with the composite key (orderid, linenum).
/// </summary>
[Table("LINEITEM", Schema = "{{schema}}")]
[PrimaryKey(nameof(OrderId), nameof(LineNumber))]
public class LineItem
{
    /// <summary> The order id. </summary>
    [Column("orderid")]
    public int OrderId { get; set; }

    /// <summary> The line number. </summary>
    [Column("linenum")]
    public int LineNumber { get; set; }

    /// <summary> The item id. </summary>
    [Column("itemid")]
    public string? ItemId { get; set; }

    /// <summary> The unit price. </summary>
    [Column("unitprice")]
    public decimal UnitPrice { get; set; }

    /// <summary>
    /// The item. It is a navigation of the Java class, not a column of the
    /// LINEITEM table, and no caller reads it.
    /// </summary>
    [NotMapped]
    public Item? Item { get; set; }

    /// <summary> The total. Computed from the item and the quantity. </summary>
    [NotMapped]
    public decimal? Total { get; set; }
}
```

FILE: Order.cs | CSharpEntity
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class Order. Translated from Order.java.
///
/// The source SELECTs build an order from the ORDERS table joined to
/// ORDERSTATUS (the status column comes from ORDERSTATUS), so this type is
/// mapped as a keyless entity type and is filled by the raw SQL queries in the
/// query files.
/// </summary>
[Keyless]
public class Order
{
    /// <summary> The order id. </summary>
    public int OrderId { get; set; }

    /// <summary> The username. </summary>
    public string? Username { get; set; }

    /// <summary> The order date. </summary>
    public DateTime OrderDate { get; set; }

    /// <summary> The ship address1. </summary>
    public string? ShipAddress1 { get; set; }

    /// <summary> The ship address2. </summary>
    public string? ShipAddress2 { get; set; }

    /// <summary> The ship city. </summary>
    public string? ShipCity { get; set; }

    /// <summary> The ship state. </summary>
    public string? ShipState { get; set; }

    /// <summary> The ship zip. </summary>
    public string? ShipZip { get; set; }

    /// <summary> The ship country. </summary>
    public string? ShipCountry { get; set; }

    /// <summary> The bill address1. </summary>
    public string? BillAddress1 { get; set; }

    /// <summary> The bill address2. </summary>
    public string? BillAddress2 { get; set; }

    /// <summary> The bill city. </summary>
    public string? BillCity { get; set; }

    /// <summary> The bill state. </summary>
    public string? BillState { get; set; }

    /// <summary> The bill zip. </summary>
    public string? BillZip { get; set; }

    /// <summary> The bill country. </summary>
    public string? BillCountry { get; set; }

    /// <summary> The courier. </summary>
    public string? Courier { get; set; }

    /// <summary> The total price. </summary>
    public decimal TotalPrice { get; set; }

    /// <summary> The bill to first name. </summary>
    public string? BillToFirstName { get; set; }

    /// <summary> The bill to last name. </summary>
    public string? BillToLastName { get; set; }

    /// <summary> The ship to first name. </summary>
    public string? ShipToFirstName { get; set; }

    /// <summary> The ship to last name. </summary>
    public string? ShipToLastName { get; set; }

    /// <summary> The credit card. </summary>
    public string? CreditCard { get; set; }

    /// <summary> The expiry date. </summary>
    public string? ExpiryDate { get; set; }

    /// <summary> The card type. </summary>
    public string? CardType { get; set; }

    /// <summary> The locale. </summary>
    public string? Locale { get; set; }

    /// <summary> The status. </summary>
    public string? Status { get; set; }

    /// <summary>
    /// The line items. They are a collection of the Java class, not a column of
    /// the ORDERS table, and no caller reads them.
    /// </summary>
    [NotMapped]
    public List<LineItem> LineItems { get; set; } = new List<LineItem>();
}
```

FILE: Product.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class Product, translated from Product.java and mapped to
/// [{{schema}}].PRODUCT.
/// </summary>
[Table("PRODUCT", Schema = "{{schema}}")]
public class Product
{
    /// <summary> The product id. </summary>
    [Key]
    [Column("productid")]
    public string? ProductId { get; set; }

    /// <summary> The category id. </summary>
    [Column("category")]
    public string? CategoryId { get; set; }

    /// <summary> The name. </summary>
    [Column("name")]
    public string? Name { get; set; }

    /// <summary> The description. </summary>
    [Column("descn")]
    public string? Description { get; set; }
}
```

FILE: Sequence.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class Sequence, translated from Sequence.java and mapped to
/// [{{schema}}].SEQUENCE.
/// </summary>
[Table("SEQUENCE", Schema = "{{schema}}")]
public class Sequence
{
    /// <summary> The name. </summary>
    [Key]
    [Column("name")]
    public string? Name { get; set; }

    /// <summary> The next id. </summary>
    [Column("nextid")]
    public int NextId { get; set; }
}
```

FILE: GetAccountByUsername.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsername
{
    private const string Sql = @"
    SELECT
          SIGNON.USERNAME AS [Username],
          ACCOUNT.EMAIL AS [Email],
          ACCOUNT.FIRSTNAME AS [FirstName],
          ACCOUNT.LASTNAME AS [LastName],
          ACCOUNT.STATUS AS [Status],
          ACCOUNT.ADDR1 AS [Address1],
          ACCOUNT.ADDR2 AS [Address2],
          ACCOUNT.CITY AS [City],
          ACCOUNT.STATE AS [State],
          ACCOUNT.ZIP AS [Zip],
          ACCOUNT.COUNTRY AS [Country],
          ACCOUNT.PHONE AS [Phone],
          PROFILE.LANGPREF AS [LanguagePreference],
          PROFILE.FAVCATEGORY AS [FavouriteCategoryId],
          CASE WHEN PROFILE.MYLISTOPT <> 0 THEN 1 ELSE 0 END AS [ListOption],
          CASE WHEN PROFILE.BANNEROPT <> 0 THEN 1 ELSE 0 END AS [BannerOption],
          BANNERDATA.BANNERNAME AS [BannerName]
    FROM [{{schema}}].ACCOUNT
    INNER JOIN [{{schema}}].SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
    INNER JOIN [{{schema}}].PROFILE ON PROFILE.USERID = ACCOUNT.USERID
    INNER JOIN [{{schema}}].BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
    WHERE ACCOUNT.USERID = {0}";

    public static IQueryable<Account> GetAccountByUsername(DbContext ctx, string username) =>
        ctx.Set<Account>().FromSqlRaw(Sql, username);
}
```

FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPassword
{
    private const string Sql = @"
    SELECT
          SIGNON.USERNAME AS [Username],
          ACCOUNT.EMAIL AS [Email],
          ACCOUNT.FIRSTNAME AS [FirstName],
          ACCOUNT.LASTNAME AS [LastName],
          ACCOUNT.STATUS AS [Status],
          ACCOUNT.ADDR1 AS [Address1],
          ACCOUNT.ADDR2 AS [Address2],
          ACCOUNT.CITY AS [City],
          ACCOUNT.STATE AS [State],
          ACCOUNT.ZIP AS [Zip],
          ACCOUNT.COUNTRY AS [Country],
          ACCOUNT.PHONE AS [Phone],
          PROFILE.LANGPREF AS [LanguagePreference],
          PROFILE.FAVCATEGORY AS [FavouriteCategoryId],
          CASE WHEN PROFILE.MYLISTOPT <> 0 THEN 1 ELSE 0 END AS [ListOption],
          CASE WHEN PROFILE.BANNEROPT <> 0 THEN 1 ELSE 0 END AS [BannerOption],
          BANNERDATA.BANNERNAME AS [BannerName]
    FROM [{{schema}}].ACCOUNT
    INNER JOIN [{{schema}}].SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
    INNER JOIN [{{schema}}].PROFILE ON PROFILE.USERID = ACCOUNT.USERID
    INNER JOIN [{{schema}}].BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
    WHERE ACCOUNT.USERID = {0}
      AND SIGNON.PASSWORD = {1}";

    public static IQueryable<Account> GetAccountByUsernameAndPassword(DbContext ctx, string username, string password) =>
        ctx.Set<Account>().FromSqlRaw(Sql, username, password);
}
```

FILE: GetCategory.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetCategory
{
    public static IQueryable<Category> GetCategory(DbContext ctx, string categoryId) =>
        ctx.Set<Category>().Where(c => c.CategoryId == categoryId);
}
```

FILE: GetCategoryList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryList
{
    public static IQueryable<Category> GetCategoryList(DbContext ctx) =>
        ctx.Set<Category>();
}
```

FILE: GetItem.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetItem
{
    private const string Sql = @"
    select
      I.ITEMID AS [ItemId],
      I.LISTPRICE AS [ListPrice],
      I.UNITCOST AS [UnitCost],
      I.SUPPLIER AS [SupplierId],
      I.STATUS AS [Status],
      I.ATTR1 AS [Attribute1],
      I.ATTR2 AS [Attribute2],
      I.ATTR3 AS [Attribute3],
      I.ATTR4 AS [Attribute4],
      I.ATTR5 AS [Attribute5],
      V.QTY AS [Quantity]
    from [{{schema}}].ITEM I
    inner join [{{schema}}].INVENTORY V on I.ITEMID = V.ITEMID
    inner join [{{schema}}].PRODUCT P on P.PRODUCTID = I.PRODUCTID
    where I.ITEMID = {0}";

    public static IQueryable<Item> GetItem(DbContext ctx, string itemId) =>
        ctx.Set<Item>().FromSqlRaw(Sql, itemId);
}
```

FILE: GetInventoryQuantity.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantity
{
    public static IQueryable GetInventoryQuantity(DbContext ctx, string itemId) =>
        ctx.Set<Inventory>()
            .Where(i => i.ItemId == itemId)
            .Select(i => new { value = i.Qty });
}
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderId
{
    public static IQueryable<LineItem> GetLineItemsByOrderId(DbContext ctx, int orderId) =>
        ctx.Set<LineItem>().Where(l => l.OrderId == orderId);
}
```

FILE: GetOrder.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetOrder
{
    private const string Sql = @"
    select
      O.BILLADDR1 AS [BillAddress1],
      O.BILLADDR2 AS [BillAddress2],
      O.BILLCITY AS [BillCity],
      O.BILLCOUNTRY AS [BillCountry],
      O.BILLSTATE AS [BillState],
      O.BILLTOFIRSTNAME AS [BillToFirstName],
      O.BILLTOLASTNAME AS [BillToLastName],
      O.BILLZIP AS [BillZip],
      O.SHIPADDR1 AS [ShipAddress1],
      O.SHIPADDR2 AS [ShipAddress2],
      O.SHIPCITY AS [ShipCity],
      O.SHIPCOUNTRY AS [ShipCountry],
      O.SHIPSTATE AS [ShipState],
      O.SHIPTOFIRSTNAME AS [ShipToFirstName],
      O.SHIPTOLASTNAME AS [ShipToLastName],
      O.SHIPZIP AS [ShipZip],
      O.CARDTYPE AS [CardType],
      O.COURIER AS [Courier],
      O.CREDITCARD AS [CreditCard],
      O.EXPRDATE AS [ExpiryDate],
      O.LOCALE AS [Locale],
      O.ORDERDATE AS [OrderDate],
      O.ORDERID AS [OrderId],
      O.TOTALPRICE AS [TotalPrice],
      O.USERID AS [Username],
      OS.STATUS AS [Status]
    FROM [{{schema}}].ORDERS O
    INNER JOIN [{{schema}}].ORDERSTATUS OS ON O.ORDERID = OS.ORDERID
    WHERE O.ORDERID = {0}";

    public static IQueryable<Order> GetOrder(DbContext ctx, int orderId) =>
        ctx.Set<Order>().FromSqlRaw(Sql, orderId);
}
```

FILE: GetOrdersByUsername.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsername
{
    private const string Sql = @"
    SELECT
      O.BILLADDR1 AS [BillAddress1],
      O.BILLADDR2 AS [BillAddress2],
      O.BILLCITY AS [BillCity],
      O.BILLCOUNTRY AS [BillCountry],
      O.BILLSTATE AS [BillState],
      O.BILLTOFIRSTNAME AS [BillToFirstName],
      O.BILLTOLASTNAME AS [BillToLastName],
      O.BILLZIP AS [BillZip],
      O.SHIPADDR1 AS [ShipAddress1],
      O.SHIPADDR2 AS [ShipAddress2],
      O.SHIPCITY AS [ShipCity],
      O.SHIPCOUNTRY AS [ShipCountry],
      O.SHIPSTATE AS [ShipState],
      O.SHIPTOFIRSTNAME AS [ShipToFirstName],
      O.SHIPTOLASTNAME AS [ShipToLastName],
      O.SHIPZIP AS [ShipZip],
      O.CARDTYPE AS [CardType],
      O.COURIER AS [Courier],
      O.CREDITCARD AS [CreditCard],
      O.EXPRDATE AS [ExpiryDate],
      O.LOCALE AS [Locale],
      O.ORDERDATE AS [OrderDate],
      O.ORDERID AS [OrderId],
      O.TOTALPRICE AS [TotalPrice],
      O.USERID AS [Username],
      OS.STATUS AS [Status]
    FROM [{{schema}}].ORDERS O
    INNER JOIN [{{schema}}].ORDERSTATUS OS ON O.ORDERID = OS.ORDERID
    WHERE O.USERID = {0}
    ORDER BY O.ORDERDATE";

    public static IQueryable<Order> GetOrdersByUsername(DbContext ctx, string username) =>
        ctx.Set<Order>().FromSqlRaw(Sql, username);
}
```

FILE: GetProduct.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetProduct
{
    public static IQueryable<Product> GetProduct(DbContext ctx, string productId) =>
        ctx.Set<Product>().Where(p => p.ProductId == productId);
}
```

FILE: GetProductListByCategory.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategory
{
    public static IQueryable<Product> GetProductListByCategory(DbContext ctx, string categoryId) =>
        ctx.Set<Product>().Where(p => p.CategoryId == categoryId);
}
```

FILE: GetItemListByProduct.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProduct
{
    private const string Sql = @"
    SELECT
      I.ITEMID AS [ItemId],
      I.LISTPRICE AS [ListPrice],
      I.UNITCOST AS [UnitCost],
      I.SUPPLIER AS [SupplierId],
      I.STATUS AS [Status],
      I.ATTR1 AS [Attribute1],
      I.ATTR2 AS [Attribute2],
      I.ATTR3 AS [Attribute3],
      I.ATTR4 AS [Attribute4],
      I.ATTR5 AS [Attribute5],
      0 AS [Quantity]
    FROM [{{schema}}].ITEM I
    INNER JOIN [{{schema}}].PRODUCT P ON P.PRODUCTID = I.PRODUCTID
    WHERE I.PRODUCTID = {0}";

    public static IQueryable<Item> GetItemListByProduct(DbContext ctx, string productId) =>
        ctx.Set<Item>().FromSqlRaw(Sql, productId);
}
```

FILE: SearchProductList.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductList
{
    public static IQueryable<Product> SearchProductList(DbContext ctx, string keywords) =>
        ctx.Set<Product>().Where(p => EF.Functions.Like(p.Name!.ToLower(), keywords));
}
```

FILE: GetAccountByUsername.sql | SqlQuery
```sql
SELECT
      SIGNON.USERNAME AS [Username],
      ACCOUNT.EMAIL AS [Email],
      ACCOUNT.FIRSTNAME AS [FirstName],
      ACCOUNT.LASTNAME AS [LastName],
      ACCOUNT.STATUS AS [Status],
      ACCOUNT.ADDR1 AS [Address1],
      ACCOUNT.ADDR2 AS [Address2],
      ACCOUNT.CITY AS [City],
      ACCOUNT.STATE AS [State],
      ACCOUNT.ZIP AS [Zip],
      ACCOUNT.COUNTRY AS [Country],
      ACCOUNT.PHONE AS [Phone],
      PROFILE.LANGPREF AS [LanguagePreference],
      PROFILE.FAVCATEGORY AS [FavouriteCategoryId],
      CASE WHEN PROFILE.MYLISTOPT <> 0 THEN 1 ELSE 0 END AS [ListOption],
      CASE WHEN PROFILE.BANNEROPT <> 0 THEN 1 ELSE 0 END AS [BannerOption],
      BANNERDATA.BANNERNAME AS [BannerName]
FROM [{{schema}}].ACCOUNT
INNER JOIN [{{schema}}].SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN [{{schema}}].PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN [{{schema}}].BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = {0}
```

FILE: GetAccountByUsernameAndPassword.sql | SqlQuery
```sql
SELECT
      SIGNON.USERNAME AS [Username],
      ACCOUNT.EMAIL AS [Email],
      ACCOUNT.FIRSTNAME AS [FirstName],
      ACCOUNT.LASTNAME AS [LastName],
      ACCOUNT.STATUS AS [Status],
      ACCOUNT.ADDR1 AS [Address1],
      ACCOUNT.ADDR2 AS [Address2],
      ACCOUNT.CITY AS [City],
      ACCOUNT.STATE AS [State],
      ACCOUNT.ZIP AS [Zip],
      ACCOUNT.COUNTRY AS [Country],
      ACCOUNT.PHONE AS [Phone],
      PROFILE.LANGPREF AS [LanguagePreference],
      PROFILE.FAVCATEGORY AS [FavouriteCategoryId],
      CASE WHEN PROFILE.MYLISTOPT <> 0 THEN 1 ELSE 0 END AS [ListOption],
      CASE WHEN PROFILE.BANNEROPT <> 0 THEN 1 ELSE 0 END AS [BannerOption],
      BANNERDATA.BANNERNAME AS [BannerName]
FROM [{{schema}}].ACCOUNT
INNER JOIN [{{schema}}].SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN [{{schema}}].PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN [{{schema}}].BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = {0}
  AND SIGNON.PASSWORD = {1}
```

FILE: GetItem.sql | SqlQuery
```sql
select
  I.ITEMID AS [ItemId],
  I.LISTPRICE AS [ListPrice],
  I.UNITCOST AS [UnitCost],
  I.SUPPLIER AS [SupplierId],
  I.STATUS AS [Status],
  I.ATTR1 AS [Attribute1],
  I.ATTR2 AS [Attribute2],
  I.ATTR3 AS [Attribute3],
  I.ATTR4 AS [Attribute4],
  I.ATTR5 AS [Attribute5],
  V.QTY AS [Quantity]
from [{{schema}}].ITEM I
inner join [{{schema}}].INVENTORY V on I.ITEMID = V.ITEMID
inner join [{{schema}}].PRODUCT P on P.PRODUCTID = I.PRODUCTID
where I.ITEMID = {0}
```

FILE: GetItemListByProduct.sql | SqlQuery
```sql
SELECT
  I.ITEMID AS [ItemId],
  I.LISTPRICE AS [ListPrice],
  I.UNITCOST AS [UnitCost],
  I.SUPPLIER AS [SupplierId],
  I.STATUS AS [Status],
  I.ATTR1 AS [Attribute1],
  I.ATTR2 AS [Attribute2],
  I.ATTR3 AS [Attribute3],
  I.ATTR4 AS [Attribute4],
  I.ATTR5 AS [Attribute5],
  0 AS [Quantity]
FROM [{{schema}}].ITEM I
INNER JOIN [{{schema}}].PRODUCT P ON P.PRODUCTID = I.PRODUCTID
WHERE I.PRODUCTID = {0}
```

FILE: GetOrder.sql | SqlQuery
```sql
select
  O.BILLADDR1 AS [BillAddress1],
  O.BILLADDR2 AS [BillAddress2],
  O.BILLCITY AS [BillCity],
  O.BILLCOUNTRY AS [BillCountry],
  O.BILLSTATE AS [BillState],
  O.BILLTOFIRSTNAME AS [BillToFirstName],
  O.BILLTOLASTNAME AS [BillToLastName],
  O.BILLZIP AS [BillZip],
  O.SHIPADDR1 AS [ShipAddress1],
  O.SHIPADDR2 AS [ShipAddress2],
  O.SHIPCITY AS [ShipCity],
  O.SHIPCOUNTRY AS [ShipCountry],
  O.SHIPSTATE AS [ShipState],
  O.SHIPTOFIRSTNAME AS [ShipToFirstName],
  O.SHIPTOLASTNAME AS [ShipToLastName],
  O.SHIPZIP AS [ShipZip],
  O.CARDTYPE AS [CardType],
  O.COURIER AS [Courier],
  O.CREDITCARD AS [CreditCard],
  O.EXPRDATE AS [ExpiryDate],
  O.LOCALE AS [Locale],
  O.ORDERDATE AS [OrderDate],
  O.ORDERID AS [OrderId],
  O.TOTALPRICE AS [TotalPrice],
  O.USERID AS [Username],
  OS.STATUS AS [Status]
FROM [{{schema}}].ORDERS O
INNER JOIN [{{schema}}].ORDERSTATUS OS ON O.ORDERID = OS.ORDERID
WHERE O.ORDERID = {0}
```

FILE: GetOrdersByUsername.sql | SqlQuery
```sql
SELECT
  O.BILLADDR1 AS [BillAddress1],
  O.BILLADDR2 AS [BillAddress2],
  O.BILLCITY AS [BillCity],
  O.BILLCOUNTRY AS [BillCountry],
  O.BILLSTATE AS [BillState],
  O.BILLTOFIRSTNAME AS [BillToFirstName],
  O.BILLTOLASTNAME AS [BillToLastName],
  O.BILLZIP AS [BillZip],
  O.SHIPADDR1 AS [ShipAddress1],
  O.SHIPADDR2 AS [ShipAddress2],
  O.SHIPCITY AS [ShipCity],
  O.SHIPCOUNTRY AS [ShipCountry],
  O.SHIPSTATE AS [ShipState],
  O.SHIPTOFIRSTNAME AS [ShipToFirstName],
  O.SHIPTOLASTNAME AS [ShipToLastName],
  O.SHIPZIP AS [ShipZip],
  O.CARDTYPE AS [CardType],
  O.COURIER AS [Courier],
  O.CREDITCARD AS [CreditCard],
  O.EXPRDATE AS [ExpiryDate],
  O.LOCALE AS [Locale],
  O.ORDERDATE AS [OrderDate],
  O.ORDERID AS [OrderId],
  O.TOTALPRICE AS [TotalPrice],
  O.USERID AS [Username],
  OS.STATUS AS [Status]
FROM [{{schema}}].ORDERS O
INNER JOIN [{{schema}}].ORDERSTATUS OS ON O.ORDERID = OS.ORDERID
WHERE O.USERID = {0}
ORDER BY O.ORDERDATE
```

REPORT:

```json
{
  "model": "Claude Opus 4.5 (as exposed through this interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "No tool, no repository, no file and no memory outside this message was used; the interface did not search or browse anything.",
    "Namespace: the input has two Java packages (org.mybatis.jpetstore.domain and org.mybatis.jpetstore.mapper). Because the required form puts the entity classes and the query classes in the same namespace, every file uses 'namespace org.mybatis.jpetstore.domain;'.",
    "Only the thirteen SELECT statements listed under 'How the query is called' were translated. The insert/update statements of AccountMapper, LineItemMapper, OrderMapper and SequenceMapper and the getSequence statement of SequenceMapper are not queried by the caller, so no method was written for them; Sequence.cs is still translated as an entity file.",
    "Account, Item and Order are projections over several tables (ACCOUNT+SIGNON+PROFILE+BANNERDATA, ITEM+PRODUCT[+INVENTORY], ORDERS+ORDERSTATUS), so they are mapped with [Keyless] and filled with FromSqlRaw. Each raw statement aliases every result column to the exact name of the property it fills, and returns every mapped scalar property, so materialisation does not depend on column matching or on extra columns being ignored.",
    "Account.Password is marked [NotMapped]: it belongs to the SIGNON table and none of the two source SELECTs returns it. Order.LineItems and Item.Product are [NotMapped] (collections/navigation properties that are not columns of the queried tables and that the caller does not read); LineItem.Total is a computed get-only property and is [NotMapped] as well.",
    "Account.ListOption and Account.BannerOption stay non-nullable bool as in Java. The SQL converts MYLISTOPT/BANNEROPT with 'CASE WHEN x <> 0 THEN 1 ELSE 0 END' so the result column is bit: this reproduces JDBC/MyBatis getBoolean semantics (non-zero becomes true, NULL becomes false) and avoids relying on an int-to-bool reader conversion or on a CAST that could overflow.",
    "Item.Quantity is a mapped property because getItem must fill it from the INVENTORY join. getItemListByProduct does not select a quantity, so its statement supplies the constant column '0 AS [Quantity]'; this keeps every mapped property present in the raw result and reproduces the Java default of 0. The quantity of that query is not read by the caller, so no compared value changes.",
    "Item.SupplierId is declared int as in Java although the ITEM.SUPPLIER column is nullable; a NULL is read as 0, which is what the Java code would produce. LineItem.OrderId/LineNumber/Quantity/UnitPrice, Order.OrderId/OrderDate/TotalPrice and Inventory.Qty are non-nullable because their columns are NOT NULL.",
    "All reference-type properties are declared 'string?' so that the nullable-enabled build produces no uninitialized-non-nullable warnings; this does not change the mapping or the returned values.",
    "An Inventory entity class was added for the INVENTORY table because the input contains no class for it and both getItem (join) and getInventoryQuantity read that table. It is only used by the query files.",
    "GetInventoryQuantity returns the non-generic IQueryable, as allowed for projections, and projects to an anonymous type whose single member is named 'value' (lower case) to match the field the caller reads.",
    "GetOrdersByUsername keeps 'ORDER BY ORDERDATE' (written as ORDER BY O.ORDERDATE) exactly as the source; rows that tie on ORDERDATE have no defined order in T-SQL, so their relative order is not guaranteed, as in the source.",
    "One file per query was used, so each query holder class has a unique name taken from the query (for example class GetAccountByUsername holding method GetAccountByUsername); the input's mapper interfaces cannot be reused as class names because several of them hold more than one translated query and two files cannot declare the same class name.",
    "Every raw statement is repeated in a SqlQuery file next to the CSharpQuery file that embeds the same text for FromSqlRaw.",
    "The INNER JOIN to PRODUCT in the two item statements is kept even though its columns are no longer selected: ITEM.PRODUCTID has a foreign key to PRODUCT, so the join does not remove or add rows."
  ]
}
```