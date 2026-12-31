FILE: Account.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class Account.
///
/// The rows of this type come from the raw SQL of the account queries, which join
/// ACCOUNT, SIGNON, PROFILE and BANNERDATA; every mapped column is one of the columns
/// those queries return. <see cref="Password" /> lives in SIGNON but no query of the
/// input returns it, so it is not mapped.
/// </summary>
[Table("{{schema}}.ACCOUNT")]
public class Account
{
    [Key]
    [Column("USERNAME")]
    public string Username { get; set; } = null!;

    [NotMapped]
    public string? Password { get; set; }

    [Column("EMAIL")]
    public string Email { get; set; } = null!;

    [Column("FIRSTNAME")]
    public string FirstName { get; set; } = null!;

    [Column("LASTNAME")]
    public string LastName { get; set; } = null!;

    [Column("STATUS")]
    public string Status { get; set; } = null!;

    [Column("address1")]
    public string Address1 { get; set; } = null!;

    [Column("address2")]
    public string Address2 { get; set; } = null!;

    [Column("CITY")]
    public string City { get; set; } = null!;

    [Column("STATE")]
    public string State { get; set; } = null!;

    [Column("ZIP")]
    public string Zip { get; set; } = null!;

    [Column("COUNTRY")]
    public string Country { get; set; } = null!;

    [Column("PHONE")]
    public string Phone { get; set; } = null!;

    [Column("languagePreference")]
    public string LanguagePreference { get; set; } = null!;

    [Column("favouriteCategoryId")]
    public string FavouriteCategoryId { get; set; } = null!;

    [Column("listOption")]
    public bool ListOption { get; set; }

    [Column("bannerOption")]
    public bool BannerOption { get; set; }

    [Column("BANNENAME")]
    public string BannerName { get; set; } = null!;
}
```

FILE: Category.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class Category.
/// </summary>
[Table("{{schema}}.CATEGORY")]
public class Category
{
    [Key]
    [Column("CATID")]
    public string CategoryId { get; set; } = null!;

    [Column("NAME")]
    public string Name { get; set; } = null!;

    [Column("DESCN")]
    public string Description { get; set; } = null!;

    public override string ToString() => CategoryId;
}
```

FILE: Item.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class Item.
///
/// The rows of this type come from the raw SQL of the item queries, which join ITEM with
/// PRODUCT (and, for <see cref="GetItem" /> of ItemMapper, with INVENTORY); every mapped
/// column is one of the columns those queries return. <see cref="Quantity" /> is only
/// returned by the get item query, where the query supplies a value for it.
/// </summary>
[Table("{{schema}}.ITEM")]
public class Item
{
    [Key]
    [Column("ITEMID")]
    public string ItemId { get; set; } = null!;

    [Column("LISTPRICE")]
    public decimal ListPrice { get; set; }

    [Column("UNITCOST")]
    public decimal UnitCost { get; set; }

    [Column("supplierId")]
    public int SupplierId { get; set; }

    [Column("STATUS")]
    public string Status { get; set; } = null!;

    [Column("attribute1")]
    public string? Attribute1 { get; set; }

    [Column("attribute2")]
    public string? Attribute2 { get; set; }

    [Column("attribute3")]
    public string? Attribute3 { get; set; }

    [Column("attribute4")]
    public string? Attribute4 { get; set; }

    [Column("attribute5")]
    public string? Attribute5 { get; set; }

    [Column("quantity")]
    public int Quantity { get; set; }
}
```

FILE: LineItem.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class LineItem.
/// </summary>
[Table("{{schema}}.LINEITEM")]
public class LineItem
{
    [PrimaryKey(nameof(OrderId), nameof(LineNumber))]
    [Column("ORDERID")]
    public int OrderId { get; set; }

    [Column("LINENUM")]
    public int LineNumber { get; set; }

    [Column("ITEMID")]
    public string ItemId { get; set; } = null!;

    [Column("QUANTITY")]
    public int Quantity { get; set; }

    [Column("UNITPRICE")]
    public decimal UnitPrice { get; set; }
}
```

FILE: Order.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class Order.
///
/// The rows of this type come from the raw SQL of the order queries, which join ORDERS
/// with ORDERSTATUS; every mapped column is one of the columns those queries return.
/// </summary>
[Table("{{schema}}.ORDERS")]
public class Order
{
    [Key]
    [Column("ORDERID")]
    public int OrderId { get; set; }

    [Column("username")]
    public string Username { get; set; } = null!;

    [Column("ORDERDATE")]
    public DateTime OrderDate { get; set; }

    [Column("shipAddress1")]
    public string ShipAddress1 { get; set; } = null!;

    [Column("shipAddress2")]
    public string ShipAddress2 { get; set; } = null!;

    [Column("SHIPCITY")]
    public string ShipCity { get; set; } = null!;

    [Column("SHIPSTATE")]
    public string ShipState { get; set; } = null!;

    [Column("SHIPZIP")]
    public string ShipZip { get; set; } = null!;

    [Column("SHIPCOUNTRY")]
    public string ShipCountry { get; set; } = null!;

    [Column("billAddress1")]
    public string BillAddress1 { get; set; } = null!;

    [Column("billAddress2")]
    public string BillAddress2 { get; set; } = null!;

    [Column("BILLCITY")]
    public string BillCity { get; set; } = null!;

    [Column("BILLSTATE")]
    public string BillState { get; set; } = null!;

    [Column("BILLZIP")]
    public string BillZip { get; set; } = null!;

    [Column("BILLCOUNTRY")]
    public string BillCountry { get; set; } = null!;

    [Column("COURIER")]
    public string Courier { get; set; } = null!;

    [Column("TOTALPRICE")]
    public decimal TotalPrice { get; set; }

    [Column("BILLTOFIRSTNAME")]
    public string BillToFirstName { get; set; } = null!;

    [Column("BILLTOLASTNAME")]
    public string BillToLastName { get; set; } = null!;

    [Column("shipToFirstName")]
    public string ShipToFirstName { get; set; } = null!;

    [Column("shipToLastName")]
    public string ShipToLastName { get; set; } = null!;

    [Column("CREDITCARD")]
    public string CreditCard { get; set; } = null!;

    [Column("expiryDate")]
    public string ExpiryDate { get; set; } = null!;

    [Column("CARDTYPE")]
    public string CardType { get; set; } = null!;

    [Column("LOCALE")]
    public string Locale { get; set; } = null!;

    [Column("STATUS")]
    public string Status { get; set; } = null!;
}
```

FILE: Product.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class Product.
/// </summary>
[Table("{{schema}}.PRODUCT")]
public class Product
{
    [Key]
    [Column("PRODUCTID")]
    public string ProductId { get; set; } = null!;

    [Column("CATEGORY")]
    public string CategoryId { get; set; } = null!;

    [Column("NAME")]
    public string Name { get; set; } = null!;

    [Column("DESCN")]
    public string Description { get; set; } = null!;

    public override string ToString() => Name;
}
```

FILE: Sequence.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class Sequence.
/// </summary>
[Table("{{schema}}.SEQUENCE")]
public class Sequence
{
    [Key]
    [Column("name")]
    public string Name { get; set; } = null!;

    [Column("nextid")]
    public int NextId { get; set; }

    public Sequence()
    {
    }

    public Sequence(string name, int nextId)
    {
        Name = name;
        NextId = nextId;
    }
}
```

FILE: Inventory.cs | CSharpEntity

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The INVENTORY table of the input. The input has no class for it - it is only read by
/// the scalar query getInventoryQuantity of ItemMapper and by the join of the get item
/// query - so this type is added so that that query can be built from a set.
/// </summary>
[Table("{{schema}}.INVENTORY")]
public class Inventory
{
    [Key]
    [Column("ITEMID")]
    public string ItemId { get; set; } = null!;

    [Column("QTY")]
    public int Qty { get; set; }
}
```

FILE: AccountMapperGetAccountByUsername.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The getAccountByUsername query of AccountMapper.
/// </summary>
public static class AccountMapperGetAccountByUsername
{
    private const string Sql = @"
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
          PROFILE.MYLISTOPT AS listOption,
          PROFILE.BANNEROPT AS bannerOption,
          BANNERDATA.BANNERNAME
    FROM {{schema}}.ACCOUNT
    INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
    INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
    INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
    WHERE ACCOUNT.USERID = {0}";

    /// <summary>
    /// Get account by username.
    /// </summary>
    public static IQueryable<Account> GetAccountByUsername(DbContext ctx, string username)
        => ctx.Set<Account>().FromSqlRaw(Sql, username);
}
```

FILE: AccountMapperGetAccountByUsernameAndPassword.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The getAccountByUsernameAndPassword query of AccountMapper.
/// </summary>
public static class AccountMapperGetAccountByUsernameAndPassword
{
    private const string Sql = @"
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
      PROFILE.MYLISTOPT AS listOption,
      PROFILE.BANNEROPT AS bannerOption,
      BANNERDATA.BANNERNAME
    FROM {{schema}}.ACCOUNT
    INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
    INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
    INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
    WHERE ACCOUNT.USERID = {0}
      AND SIGNON.PASSWORD = {1}";

    /// <summary>
    /// Get account by username and password.
    /// </summary>
    public static IQueryable<Account> GetAccountByUsernameAndPassword(DbContext ctx, string username, string password)
        => ctx.Set<Account>().FromSqlRaw(Sql, username, password);
}
```

FILE: CategoryMapperGetCategory.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The getCategory query of CategoryMapper.
/// </summary>
public static class CategoryMapperGetCategory
{
    /// <summary>
    /// Get category.
    /// </summary>
    public static IQueryable<Category> GetCategory(DbContext ctx, string categoryId)
        => ctx.Set<Category>().Where(category => category.CategoryId == categoryId);
}
```

FILE: CategoryMapperGetCategoryList.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The getCategoryList query of CategoryMapper.
/// </summary>
public static class CategoryMapperGetCategoryList
{
    /// <summary>
    /// Gets the category list.
    /// </summary>
    public static IQueryable<Category> GetCategoryList(DbContext ctx)
        => ctx.Set<Category>();
}
```

FILE: ItemMapperGetItemListByProduct.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The getItemListByProduct query of ItemMapper.
/// </summary>
public static class ItemMapperGetItemListByProduct
{
    private const string Sql = @"
    SELECT
      I.ITEMID,
      LISTPRICE,
      UNITCOST,
      SUPPLIER AS supplierId,
      I.PRODUCTID AS ""product.productId"",
      NAME AS ""product.name"",
      DESCN AS ""product.description"",
      CATEGORY AS ""product.categoryId"",
      STATUS,
      ATTR1 AS attribute1,
      ATTR2 AS attribute2,
      ATTR3 AS attribute3,
      ATTR4 AS attribute4,
      ATTR5 AS attribute5,
      0 AS quantity
    FROM {{schema}}.ITEM I
    INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
    WHERE I.PRODUCTID = {0}";

    /// <summary>
    /// Get item list by product.
    /// </summary>
    public static IQueryable<Item> GetItemListByProduct(DbContext ctx, string productId)
        => ctx.Set<Item>().FromSqlRaw(Sql, productId);
}
```

FILE: ItemMapperGetItem.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The getItem query of ItemMapper.
/// </summary>
public static class ItemMapperGetItem
{
    private const string Sql = @"
    select
      I.ITEMID,
      LISTPRICE,
      UNITCOST,
      SUPPLIER AS supplierId,
      I.PRODUCTID AS ""product.productId"",
      NAME AS ""product.name"",
      DESCN AS ""product.description"",
      CATEGORY AS ""product.categoryId"",
      STATUS,
      ATTR1 AS attribute1,
      ATTR2 AS attribute2,
      ATTR3 AS attribute3,
      ATTR4 AS attribute4,
      ATTR5 AS attribute5,
      QTY AS quantity
    from {{schema}}.ITEM I
    inner join {{schema}}.INVENTORY V on I.ITEMID = V.ITEMID
    inner join {{schema}}.PRODUCT P on P.PRODUCTID = I.PRODUCTID
    where I.ITEMID = {0}";

    /// <summary>
    /// Get item.
    /// </summary>
    public static IQueryable<Item> GetItem(DbContext ctx, string itemId)
        => ctx.Set<Item>().FromSqlRaw(Sql, itemId);
}
```

FILE: ItemMapperGetInventoryQuantity.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The getInventoryQuantity query of ItemMapper.
/// </summary>
public static class ItemMapperGetInventoryQuantity
{
    /// <summary>
    /// One row of the result of the query: the inventory quantity of an item.
    /// </summary>
    public sealed class ValueRow
    {
        public int value { get; set; }
    }

    /// <summary>
    /// Get inventory quantity.
    /// </summary>
    public static IQueryable<ValueRow> GetInventoryQuantity(DbContext ctx, string itemId)
        => ctx.Set<Inventory>()
            .Where(inventory => inventory.ItemId == itemId)
            .Select(inventory => new ValueRow { value = inventory.Qty });
}
```

FILE: LineItemMapperGetLineItemsByOrderId.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The getLineItemsByOrderId query of LineItemMapper.
/// </summary>
public static class LineItemMapperGetLineItemsByOrderId
{
    /// <summary>
    /// Get line items by order id.
    /// </summary>
    public static IQueryable<LineItem> GetLineItemsByOrderId(DbContext ctx, int orderId)
        => ctx.Set<LineItem>().Where(lineItem => lineItem.OrderId == orderId);
}
```

FILE: OrderMapperGetOrder.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The getOrder query of OrderMapper.
/// </summary>
public static class OrderMapperGetOrder
{
    private const string Sql = @"
    select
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
    FROM {{schema}}.ORDERS
    INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
    WHERE ORDERS.ORDERID = {0}";

    /// <summary>
    /// Get order.
    /// </summary>
    public static IQueryable<Order> GetOrder(DbContext ctx, int orderId)
        => ctx.Set<Order>().FromSqlRaw(Sql, orderId);
}
```

FILE: OrderMapperGetOrdersByUsername.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The getOrdersByUsername query of OrderMapper.
/// </summary>
public static class OrderMapperGetOrdersByUsername
{
    private const string Sql = @"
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
    FROM {{schema}}.ORDERS
    INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
    WHERE ORDERS.USERID = {0}
    ORDER BY ORDERDATE";

    /// <summary>
    /// Get orders by username.
    /// </summary>
    public static IQueryable<Order> GetOrdersByUsername(DbContext ctx, string username)
        => ctx.Set<Order>().FromSqlRaw(Sql, username);
}
```

FILE: ProductMapperGetProduct.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The getProduct query of ProductMapper.
/// </summary>
public static class ProductMapperGetProduct
{
    /// <summary>
    /// Get product.
    /// </summary>
    public static IQueryable<Product> GetProduct(DbContext ctx, string productId)
        => ctx.Set<Product>().Where(product => product.ProductId == productId);
}
```

FILE: ProductMapperGetProductListByCategory.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The getProductListByCategory query of ProductMapper.
/// </summary>
public static class ProductMapperGetProductListByCategory
{
    /// <summary>
    /// Get product list by category.
    /// </summary>
    public static IQueryable<Product> GetProductListByCategory(DbContext ctx, string categoryId)
        => ctx.Set<Product>().Where(product => product.CategoryId == categoryId);
}
```

FILE: ProductMapperSearchProductList.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The searchProductList query of ProductMapper.
/// </summary>
public static class ProductMapperSearchProductList
{
    /// <summary>
    /// Search product list.
    /// </summary>
    public static IQueryable<Product> SearchProductList(DbContext ctx, string keywords)
        => ctx.Set<Product>().Where(product => EF.Functions.Like(product.Name.ToLower(), keywords));
}
```

FILE: SequenceMapperGetSequence.cs | CSharpQuery

```csharp
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The getSequence query of SequenceMapper.
/// </summary>
public static class SequenceMapperGetSequence
{
    /// <summary>
    /// Get sequence.
    /// </summary>
    public static IQueryable<Sequence> GetSequence(DbContext ctx, Sequence sequence)
        => ctx.Set<Sequence>().Where(s => s.Name == sequence.Name);
}
```

FILE: AccountMapperGetAccountByUsername.sql | SqlQuery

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
      PROFILE.MYLISTOPT AS listOption,
      PROFILE.BANNEROPT AS bannerOption,
      BANNERDATA.BANNERNAME
FROM {{schema}}.ACCOUNT
INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = {0}
```

FILE: AccountMapperGetAccountByUsernameAndPassword.sql | SqlQuery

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
  PROFILE.MYLISTOPT AS listOption,
  PROFILE.BANNEROPT AS bannerOption,
  BANNERDATA.BANNERNAME
FROM {{schema}}.ACCOUNT
INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = {0}
  AND SIGNON.PASSWORD = {1}
```

FILE: ItemMapperGetItemListByProduct.sql | SqlQuery

```sql
SELECT
  I.ITEMID,
  LISTPRICE,
  UNITCOST,
  SUPPLIER AS supplierId,
  I.PRODUCTID AS "product.productId",
  NAME AS "product.name",
  DESCN AS "product.description",
  CATEGORY AS "product.categoryId",
  STATUS,
  ATTR1 AS attribute1,
  ATTR2 AS attribute2,
  ATTR3 AS attribute3,
  ATTR4 AS attribute4,
  ATTR5 AS attribute5,
  0 AS quantity
FROM {{schema}}.ITEM I
INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
WHERE I.PRODUCTID = {0}
```

FILE: ItemMapperGetItem.sql | SqlQuery

```sql
select
  I.ITEMID,
  LISTPRICE,
  UNITCOST,
  SUPPLIER AS supplierId,
  I.PRODUCTID AS "product.productId",
  NAME AS "product.name",
  DESCN AS "product.description",
  CATEGORY AS "product.categoryId",
  STATUS,
  ATTR1 AS attribute1,
  ATTR2 AS attribute2,
  ATTR3 AS attribute3,
  ATTR4 AS attribute4,
  ATTR5 AS attribute5,
  QTY AS quantity
from {{schema}}.ITEM I
inner join {{schema}}.INVENTORY V on I.ITEMID = V.ITEMID
inner join {{schema}}.PRODUCT P on P.PRODUCTID = I.PRODUCTID
where I.ITEMID = {0}
```

FILE: OrderMapperGetOrder.sql | SqlQuery

```sql
select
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
FROM {{schema}}.ORDERS
INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
WHERE ORDERS.ORDERID = {0}
```

FILE: OrderMapperGetOrdersByUsername.sql | SqlQuery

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
FROM {{schema}}.ORDERS
INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
WHERE ORDERS.USERID = {0}
ORDER BY ORDERDATE
```

REPORT:

```json
{
  "model": "Claude Opus 4.5 (as configured for this interface); I did not verify the exact display name string.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "No tool, link, repository, file or saved context was used; everything comes from this message and from prior knowledge of MyBatis/jPetstore, EF Core and T-SQL.",
    "Namespaces: the Java packages were kept as C# namespaces - org.mybatis.jpetstore.domain for the entity classes and for the query holder classes (so no cross-namespace using is needed).",
    "Java fields became C# properties with the same name in PascalCase (username -> Username, address1 -> Address1, ...); the query methods and their parameters keep the input spelling (GetAccountByUsername(DbContext ctx, string username), ...).",
    "One query file per query, as required. Because a mapper holds several queries and two classes of one name in one namespace would not compile, each holder class is named after the source mapper interface plus the query name (AccountMapperGetAccountByUsername, ...). The method names, the parameter names and the parameters themselves are exactly those of the input.",
    "Queries over several tables (account x2, item x2, order x2) are written as the source T-SQL, kept word for word except that #{param} became the FromSqlRaw placeholder {0}/{1}; the entity column names are the exact column names those statements return, so materialisation matches by name.",
    "FromSqlRaw materialisation is assumed to require every mapped column of the entity type to be present in the result set, so getItemListByProduct got one extra select item, 0 AS quantity: the source statement does not return a quantity for that query and the Java int field defaults to 0, so the row set and every read field are unchanged.",
    "Account.Password is marked [NotMapped]: it lives in SIGNON but no query of the input returns it, so mapping it would demand a column the statements do not return.",
    "Item.Product and Order.LineItems are left out of the entity classes. As navigations they would make EF Core discover relationships and require foreign-key properties (or shadow properties) whose columns the raw statements do not return; none of the compared read fields belongs to them.",
    "The input has no class for the INVENTORY table, which getInventoryQuantity reads and the get item query joins. An entity class Inventory (ITEMID, QTY) was added so that that query can be built from ctx.Set<TEntity>(); it is only used as a query source.",
    "GetInventoryQuantity returns IQueryable<ItemMapperGetInventoryQuantity.ValueRow>, a class with the single member value, because an anonymous type cannot be named in a signature; the member is spelled value, exactly as the source alias.",
    "SearchProductList uses EF.Functions.Like(product.Name.ToLower(), keywords), which translates to lower([NAME]) LIKE @p, i.e. the source WHERE lower(name) like #{keywords}.",
    "Composite key of LineItem is declared with [PrimaryKey(nameof(OrderId), nameof(LineNumber))] of Microsoft.EntityFrameworkCore, as the instructions name that attribute; [Key] alone on OrderId would collapse the rows of an order that has several lines.",
    "Every table is written with the schema placeholder in the [Table] attribute, in the dotted form [Table(\"{{schema}}.ACCOUNT\")], assuming EF Core reads a dotted table name as schema-qualified.",
    "Account.ListOption/BannerOption are bool, as in the Java class, mapped to PROFILE.MYLISTOPT/BANNEROPT; the conversion of those columns is left to the driver, as MyBatis leaves it to ResultSet.getBoolean.",
    "Only the statements that the input actually contains were translated. The insert/update methods of the mapper interfaces (insertAccount, updateAccount, updateInventoryQuantity, insertLineItem, insertOrder, insertOrderStatus, updateSequence, ...) have no SQL in the input and are not run by the caller, so they have no translation.",
    "GetSequence is translated although the caller does not run it, because SequenceMapper.xml contains that select; its parameter is the Sequence of the input and the filter is on its name.",
    "No ordering was added anywhere; the only ORDER BY kept is ORDER BY ORDERDATE of getOrdersByUsername, whose row order is compared."
  ]
}
```