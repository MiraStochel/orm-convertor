FILE: Account.cs | CSharpEntity

```csharp
namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The class Account.
/// </summary>
public class Account
{
    /// <summary>
    /// The username.
    /// </summary>
    public string? Username { get; set; }

    /// <summary>
    /// The password.
    /// </summary>
    public string? Password { get; set; }

    /// <summary>
    /// The email.
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// The first name.
    /// </summary>
    public string? FirstName { get; set; }

    /// <summary>
    /// The last name.
    /// </summary>
    public string? LastName { get; set; }

    /// <summary>
    /// The status.
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// The address1.
    /// </summary>
    public string? Address1 { get; set; }

    /// <summary>
    /// The address2.
    /// </summary>
    public string? Address2 { get; set; }

    /// <summary>
    /// The city.
    /// </summary>
    public string? City { get; set; }

    /// <summary>
    /// The state.
    /// </summary>
    public string? State { get; set; }

    /// <summary>
    /// The zip.
    /// </summary>
    public string? Zip { get; set; }

    /// <summary>
    /// The country.
    /// </summary>
    public string? Country { get; set; }

    /// <summary>
    /// The phone.
    /// </summary>
    public string? Phone { get; set; }

    /// <summary>
    /// The favourite category id.
    /// </summary>
    public string? FavouriteCategoryId { get; set; }

    /// <summary>
    /// The language preference.
    /// </summary>
    public string? LanguagePreference { get; set; }

    /// <summary>
    /// The list option.
    /// </summary>
    public bool? ListOption { get; set; }

    /// <summary>
    /// The banner option.
    /// </summary>
    public bool? BannerOption { get; set; }

    /// <summary>
    /// The banner name.
    /// </summary>
    public string? BannerName { get; set; }
}
```

FILE: Category.cs | CSharpEntity

```csharp
namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The class Category.
/// </summary>
public class Category
{
    /// <summary>
    /// The category id.
    /// </summary>
    public string? CategoryId { get; set; }

    /// <summary>
    /// The name.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The description.
    /// </summary>
    public string? Description { get; set; }
}
```

FILE: Item.cs | CSharpEntity

```csharp
namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The class Item.
/// </summary>
public class Item
{
    /// <summary>
    /// The item id.
    /// </summary>
    public string? ItemId { get; set; }

    /// <summary>
    /// The list price.
    /// </summary>
    public decimal? ListPrice { get; set; }

    /// <summary>
    /// The unit cost.
    /// </summary>
    public decimal? UnitCost { get; set; }

    /// <summary>
    /// The supplier id.
    /// </summary>
    public int? SupplierId { get; set; }

    /// <summary>
    /// The status.
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// The attribute1.
    /// </summary>
    public string? Attribute1 { get; set; }

    /// <summary>
    /// The attribute2.
    /// </summary>
    public string? Attribute2 { get; set; }

    /// <summary>
    /// The attribute3.
    /// </summary>
    public string? Attribute3 { get; set; }

    /// <summary>
    /// The attribute4.
    /// </summary>
    public string? Attribute4 { get; set; }

    /// <summary>
    /// The attribute5.
    /// </summary>
    public string? Attribute5 { get; set; }

    /// <summary>
    /// The product.
    /// </summary>
    public Product? Product { get; set; }

    /// <summary>
    /// The quantity.
    /// </summary>
    public int Quantity { get; set; }
}
```

FILE: LineItem.cs | CSharpEntity

```csharp
namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The class LineItem.
/// </summary>
public class LineItem
{
    /// <summary>
    /// The order id.
    /// </summary>
    public int OrderId { get; set; }

    /// <summary>
    /// The line number.
    /// </summary>
    public int LineNumber { get; set; }

    /// <summary>
    /// The quantity.
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// The item id.
    /// </summary>
    public string? ItemId { get; set; }

    /// <summary>
    /// The unit price.
    /// </summary>
    public decimal UnitPrice { get; set; }

    /// <summary>
    /// The item.
    /// </summary>
    public Item? Item { get; set; }
}
```

FILE: Order.cs | CSharpEntity

```csharp
using System;
using System.Collections.Generic;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The class Order.
/// </summary>
public class Order
{
    /// <summary>
    /// The order id.
    /// </summary>
    public int OrderId { get; set; }

    /// <summary>
    /// The username.
    /// </summary>
    public string? Username { get; set; }

    /// <summary>
    /// The order date.
    /// </summary>
    public DateTime OrderDate { get; set; }

    /// <summary>
    /// The ship address1.
    /// </summary>
    public string? ShipAddress1 { get; set; }

    /// <summary>
    /// The ship address2.
    /// </summary>
    public string? ShipAddress2 { get; set; }

    /// <summary>
    /// The ship city.
    /// </summary>
    public string? ShipCity { get; set; }

    /// <summary>
    /// The ship state.
    /// </summary>
    public string? ShipState { get; set; }

    /// <summary>
    /// The ship zip.
    /// </summary>
    public string? ShipZip { get; set; }

    /// <summary>
    /// The ship country.
    /// </summary>
    public string? ShipCountry { get; set; }

    /// <summary>
    /// The bill address1.
    /// </summary>
    public string? BillAddress1 { get; set; }

    /// <summary>
    /// The bill address2.
    /// </summary>
    public string? BillAddress2 { get; set; }

    /// <summary>
    /// The bill city.
    /// </summary>
    public string? BillCity { get; set; }

    /// <summary>
    /// The bill state.
    /// </summary>
    public string? BillState { get; set; }

    /// <summary>
    /// The bill zip.
    /// </summary>
    public string? BillZip { get; set; }

    /// <summary>
    /// The bill country.
    /// </summary>
    public string? BillCountry { get; set; }

    /// <summary>
    /// The courier.
    /// </summary>
    public string? Courier { get; set; }

    /// <summary>
    /// The total price.
    /// </summary>
    public decimal TotalPrice { get; set; }

    /// <summary>
    /// The bill to first name.
    /// </summary>
    public string? BillToFirstName { get; set; }

    /// <summary>
    /// The bill to last name.
    /// </summary>
    public string? BillToLastName { get; set; }

    /// <summary>
    /// The ship to first name.
    /// </summary>
    public string? ShipToFirstName { get; set; }

    /// <summary>
    /// The ship to last name.
    /// </summary>
    public string? ShipToLastName { get; set; }

    /// <summary>
    /// The credit card.
    /// </summary>
    public string? CreditCard { get; set; }

    /// <summary>
    /// The expiry date.
    /// </summary>
    public string? ExpiryDate { get; set; }

    /// <summary>
    /// The card type.
    /// </summary>
    public string? CardType { get; set; }

    /// <summary>
    /// The locale.
    /// </summary>
    public string? Locale { get; set; }

    /// <summary>
    /// The status.
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// The line items.
    /// </summary>
    public List<LineItem> LineItems { get; set; } = new List<LineItem>();
}
```

FILE: Product.cs | CSharpEntity

```csharp
namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The class Product.
/// </summary>
public class Product
{
    /// <summary>
    /// The product id.
    /// </summary>
    public string? ProductId { get; set; }

    /// <summary>
    /// The category id.
    /// </summary>
    public string? CategoryId { get; set; }

    /// <summary>
    /// The name.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The description.
    /// </summary>
    public string? Description { get; set; }
}
```

FILE: Sequence.cs | CSharpEntity

```csharp
namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The class Sequence.
/// </summary>
public class Sequence
{
    /// <summary>
    /// The name.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The next id.
    /// </summary>
    public int NextId { get; set; }
}
```

FILE: GetAccountByUsername.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The query getAccountByUsername of the AccountMapper.
/// </summary>
public static class GetAccountByUsernameQuery
{
    /// <summary>
    /// Get account by username.
    /// </summary>
    /// <param name="connection">the connection</param>
    /// <param name="username">the username</param>
    /// <returns>the account</returns>
    public static List<Account> GetAccountByUsername(IDbConnection connection, string username)
    {
        const string sql = @"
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
          CAST(PROFILE.MYLISTOPT AS bit) AS listOption,
          CAST(PROFILE.BANNEROPT AS bit) AS bannerOption,
          BANNERDATA.BANNERNAME
    FROM {{schema}}.ACCOUNT
    INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
    INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
    INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
    WHERE ACCOUNT.USERID = @username";

        return connection.Query<Account>(sql, new { username }).ToList();
    }
}
```

FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The query getAccountByUsernameAndPassword of the AccountMapper.
/// </summary>
public static class GetAccountByUsernameAndPasswordQuery
{
    /// <summary>
    /// Get account by username and password.
    /// </summary>
    /// <param name="connection">the connection</param>
    /// <param name="username">the username</param>
    /// <param name="password">the password</param>
    /// <returns>the account</returns>
    public static List<Account> GetAccountByUsernameAndPassword(IDbConnection connection, string username, string password)
    {
        const string sql = @"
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
      CAST(PROFILE.MYLISTOPT AS bit) AS listOption,
      CAST(PROFILE.BANNEROPT AS bit) AS bannerOption,
      BANNERDATA.BANNERNAME
    FROM {{schema}}.ACCOUNT
    INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
    INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
    INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
    WHERE ACCOUNT.USERID = @username
      AND SIGNON.PASSWORD = @password";

        return connection.Query<Account>(sql, new { username, password }).ToList();
    }
}
```

FILE: GetCategory.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The query getCategory of the CategoryMapper.
/// </summary>
public static class GetCategoryQuery
{
    /// <summary>
    /// Get category.
    /// </summary>
    /// <param name="connection">the connection</param>
    /// <param name="categoryId">the category id</param>
    /// <returns>the category</returns>
    public static List<Category> GetCategory(IDbConnection connection, string categoryId)
    {
        const string sql = @"
    SELECT
      CATID AS categoryId,
      NAME,
      DESCN AS description
    FROM {{schema}}.CATEGORY
    WHERE CATID = @categoryId";

        return connection.Query<Category>(sql, new { categoryId }).ToList();
    }
}
```

FILE: GetCategoryList.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The query getCategoryList of the CategoryMapper.
/// </summary>
public static class GetCategoryListQuery
{
    /// <summary>
    /// Gets the category list.
    /// </summary>
    /// <param name="connection">the connection</param>
    /// <returns>the category list</returns>
    public static List<Category> GetCategoryList(IDbConnection connection)
    {
        const string sql = @"
    SELECT
      CATID AS categoryId,
      NAME,
      DESCN AS description
    FROM {{schema}}.CATEGORY";

        return connection.Query<Category>(sql).ToList();
    }
}
```

FILE: GetItemListByProduct.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The query getItemListByProduct of the ItemMapper.
/// </summary>
public static class GetItemListByProductQuery
{
    /// <summary>
    /// Get item list by product.
    /// </summary>
    /// <param name="connection">the connection</param>
    /// <param name="productId">the product id</param>
    /// <returns>the list</returns>
    public static List<Item> GetItemListByProduct(IDbConnection connection, string productId)
    {
        const string sql = @"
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
      ATTR5 AS attribute5
    FROM {{schema}}.ITEM I
    INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
    WHERE I.PRODUCTID = @productId";

        return connection.Query<Item>(sql, new { productId }).ToList();
    }
}
```

FILE: GetItem.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The query getItem of the ItemMapper.
/// </summary>
public static class GetItemQuery
{
    /// <summary>
    /// Get item.
    /// </summary>
    /// <param name="connection">the connection</param>
    /// <param name="itemId">the item id</param>
    /// <returns>the item</returns>
    public static List<Item> GetItem(IDbConnection connection, string itemId)
    {
        const string sql = @"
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
    where I.ITEMID = @itemId";

        return connection.Query<Item>(sql, new { itemId }).ToList();
    }
}
```

FILE: GetInventoryQuantity.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The query getInventoryQuantity of the ItemMapper.
/// </summary>
public static class GetInventoryQuantityQuery
{
    /// <summary>
    /// Get inventory quantity.
    /// </summary>
    /// <param name="connection">the connection</param>
    /// <param name="itemId">the item id</param>
    /// <returns>the rows, each with the column value</returns>
    public static List<dynamic> GetInventoryQuantity(IDbConnection connection, string itemId)
    {
        const string sql = @"
    SELECT QTY AS value
    FROM {{schema}}.INVENTORY
    WHERE ITEMID = @itemId";

        return connection.Query(sql, new { itemId }).ToList();
    }
}
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The query getLineItemsByOrderId of the LineItemMapper.
/// </summary>
public static class GetLineItemsByOrderIdQuery
{
    /// <summary>
    /// Get line items by order id.
    /// </summary>
    /// <param name="connection">the connection</param>
    /// <param name="orderId">the order id</param>
    /// <returns>the list</returns>
    public static List<LineItem> GetLineItemsByOrderId(IDbConnection connection, int orderId)
    {
        const string sql = @"
    SELECT
      ORDERID,
      LINENUM AS lineNumber,
      ITEMID,
      QUANTITY,
      UNITPRICE
    FROM {{schema}}.LINEITEM
    WHERE ORDERID = @orderId";

        return connection.Query<LineItem>(sql, new { orderId }).ToList();
    }
}
```

FILE: GetOrder.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The query getOrder of the OrderMapper.
/// </summary>
public static class GetOrderQuery
{
    /// <summary>
    /// Get order.
    /// </summary>
    /// <param name="connection">the connection</param>
    /// <param name="orderId">the order id</param>
    /// <returns>the order</returns>
    public static List<Order> GetOrder(IDbConnection connection, int orderId)
    {
        const string sql = @"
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
    WHERE ORDERS.ORDERID = @orderId";

        return connection.Query<Order>(sql, new { orderId }).ToList();
    }
}
```

FILE: GetOrdersByUsername.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The query getOrdersByUsername of the OrderMapper.
/// </summary>
public static class GetOrdersByUsernameQuery
{
    /// <summary>
    /// Get orders by username.
    /// </summary>
    /// <param name="connection">the connection</param>
    /// <param name="username">the username</param>
    /// <returns>the list</returns>
    public static List<Order> GetOrdersByUsername(IDbConnection connection, string username)
    {
        const string sql = @"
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
    WHERE ORDERS.USERID = @username
    ORDER BY ORDERDATE";

        return connection.Query<Order>(sql, new { username }).ToList();
    }
}
```

FILE: GetProduct.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The query getProduct of the ProductMapper.
/// </summary>
public static class GetProductQuery
{
    /// <summary>
    /// Get product.
    /// </summary>
    /// <param name="connection">the connection</param>
    /// <param name="productId">the product id</param>
    /// <returns>the product</returns>
    public static List<Product> GetProduct(IDbConnection connection, string productId)
    {
        const string sql = @"
    SELECT
      PRODUCTID,
      NAME,
      DESCN as description,
      CATEGORY as categoryId
    FROM {{schema}}.PRODUCT
    WHERE PRODUCTID = @productId";

        return connection.Query<Product>(sql, new { productId }).ToList();
    }
}
```

FILE: GetProductListByCategory.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The query getProductListByCategory of the ProductMapper.
/// </summary>
public static class GetProductListByCategoryQuery
{
    /// <summary>
    /// Get product list by category.
    /// </summary>
    /// <param name="connection">the connection</param>
    /// <param name="categoryId">the category id</param>
    /// <returns>the list</returns>
    public static List<Product> GetProductListByCategory(IDbConnection connection, string categoryId)
    {
        const string sql = @"
    SELECT
      PRODUCTID,
      NAME,
      DESCN as description,
      CATEGORY as categoryId
    FROM {{schema}}.PRODUCT
    WHERE CATEGORY = @categoryId";

        return connection.Query<Product>(sql, new { categoryId }).ToList();
    }
}
```

FILE: SearchProductList.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The query searchProductList of the ProductMapper.
/// </summary>
public static class SearchProductListQuery
{
    /// <summary>
    /// Search product list.
    /// </summary>
    /// <param name="connection">the connection</param>
    /// <param name="keywords">the keywords</param>
    /// <returns>the list</returns>
    public static List<Product> SearchProductList(IDbConnection connection, string keywords)
    {
        const string sql = @"
    select
      PRODUCTID,
      NAME,
      DESCN as description,
      CATEGORY as categoryId
    from {{schema}}.PRODUCT
    WHERE lower(name) like @keywords";

        return connection.Query<Product>(sql, new { keywords }).ToList();
    }
}
```

FILE: GetSequence.cs | CSharpQuery

```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The query getSequence of the SequenceMapper.
/// </summary>
public static class GetSequenceQuery
{
    /// <summary>
    /// Get sequence.
    /// </summary>
    /// <param name="connection">the connection</param>
    /// <param name="name">the sequence name</param>
    /// <returns>the sequence</returns>
    public static List<Sequence> GetSequence(IDbConnection connection, string name)
    {
        const string sql = @"
    SELECT name, nextid
    FROM {{schema}}.SEQUENCE
    WHERE NAME = @name";

        return connection.Query<Sequence>(sql, new { name }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude Opus 4.5 (claude-opus-4-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: every file uses the file-scoped namespace taken from the input package, 'org.mybatis.jpetstore.domain'; the prompt shows 'Shop' only as a placeholder for 'the namespace of the input'.",
    "Nullable reference types are enabled, so every string property is declared 'string?' to avoid non-nullable-property warnings; this does not change how Dapper maps a column.",
    "Properties that read a column which allows NULL are nullable value types (decimal? ListPrice/UnitCost, int? SupplierId), matching the object-typed Java fields (BigDecimal, and the null-able supplier column); Dapper cannot reliably assign NULL to a non-nullable value type.",
    "listOption / bannerOption: the columns PROFILE.MYLISTOPT and PROFILE.BANNEROPT are int (NULL allowed) while the Java fields are primitive boolean, which MyBatis fills with the JDBC driver's getBoolean (0 -> false, non-zero -> true). Dapper has no reliable int -> bool conversion, so the two account selects cast the columns with 'CAST(... AS bit)' and the C# properties are 'bool?'. For 0/1 data the returned rows are the same booleans; only a NULL value would differ (null instead of false), and it avoids a mapping failure.",
    "Nested mapping: MyBatis maps the flat columns 'product.productId', 'product.name', 'product.description', 'product.categoryId' into Item.Product. Dapper has no nested-property mapping, so those columns are kept in the SQL exactly as in the source (they are simply not matched to any property) and Item.Product stays null; the same applies to LineItem.Item and Order.LineItems, none of which are among the fields the caller reads.",
    "Only the SELECT statements that exist in the input mapper XML files were translated. The insert/update/delete methods declared in the mapper interfaces (insertAccount, updateAccount, insertOrder, insertLineItem, updateSequence, updateInventoryQuantity, ...) carry no SQL in the input, so no command was written for them.",
    "SequenceMapper.getSequence is an input file, so it was translated as GetSequence(connection, name) even though it is not among the queries the caller lists; its only parameter in the source SQL is #{name}.",
    "Java java.time.LocalDateTime orderDate maps to System.DateTime for the SQL Server 'date' column ORDERDATE; java.math.BigDecimal maps to decimal / decimal?; java.lang.String maps to string?.",
    "Members that are neither columns nor settable properties were not translated: LineItem.total (computed), the toString overrides of Category/Item/Product, Order.initOrder, Order.addLineItem, Order.getFormattedOrderDate and the ORDER_DATE_FORMATTER constant.",
    "The placeholder {{schema}} is written literally in front of every table name in every SQL text; no table is created, altered or dropped and no schema is generated.",
    "Every query is a public static method of one public static class per file, the class being named '<Query>Query' because the input does not fix a C# class name; the method name, its parameters and their names follow the source query exactly.",
    "searchProductList keeps 'lower(name) like @keywords', i.e. the caller supplies the LIKE pattern (including any '%' wildcards) as the single 'keywords' parameter.",
    "getOrder returns a List<Order> (the source returns a single Order); the caller compares rows, so the first row of the list is the source's Order. getOrdersByUsername keeps 'ORDER BY ORDERDATE' so the row order is the same.",
    "getInventoryQuantity returns List<dynamic> whose rows carry the single column 'value', because the source result is a scalar 'int' read as the field 'value' and Dapper's untyped Query yields a dynamic row per record."
  ]
}
```