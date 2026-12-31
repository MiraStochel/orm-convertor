FILE: Account.cs | CSharpEntity

```csharp
namespace Org.Mybatis.Jpetstore.Domain;

/// <summary>
/// The Class Account.
/// </summary>
public class Account
{

    /// <summary>
    /// The username.
    /// </summary>
    public string? Username { get; set; }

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
    public bool ListOption { get; set; }

    /// <summary>
    /// The banner option.
    /// </summary>
    public bool BannerOption { get; set; }

    /// <summary>
    /// The banner name.
    /// </summary>
    public string? BannerName { get; set; }

}
```

FILE: Category.cs | CSharpEntity

```csharp
namespace Org.Mybatis.Jpetstore.Domain;

/// <summary>
/// The Class Category.
/// </summary>
public class Category
{

    private string? _categoryId;

    /// <summary>
    /// The category id.
    /// </summary>
    public string? CategoryId
    {
        get => _categoryId;
        set => _categoryId = value?.Trim();
    }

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
namespace Org.Mybatis.Jpetstore.Domain;

/// <summary>
/// The Class Item.
/// </summary>
public class Item
{

    private string? _itemId;

    /// <summary>
    /// The item id.
    /// </summary>
    public string? ItemId
    {
        get => _itemId;
        set => _itemId = value?.Trim();
    }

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
    public int SupplierId { get; set; }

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
    /// The quantity.
    /// </summary>
    public int Quantity { get; set; }

}
```

FILE: LineItem.cs | CSharpEntity

```csharp
namespace Org.Mybatis.Jpetstore.Domain;

/// <summary>
/// The Class LineItem.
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
    /// The item id.
    /// </summary>
    public string? ItemId { get; set; }

    /// <summary>
    /// The quantity.
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// The unit price.
    /// </summary>
    public decimal? UnitPrice { get; set; }

}
```

FILE: Order.cs | CSharpEntity

```csharp
namespace Org.Mybatis.Jpetstore.Domain;

/// <summary>
/// The Class Order.
/// </summary>
public class Order
{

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
    /// The bill country.
    /// </summary>
    public string? BillCountry { get; set; }

    /// <summary>
    /// The bill state.
    /// </summary>
    public string? BillState { get; set; }

    /// <summary>
    /// The bill to first name.
    /// </summary>
    public string? BillToFirstName { get; set; }

    /// <summary>
    /// The bill to last name.
    /// </summary>
    public string? BillToLastName { get; set; }

    /// <summary>
    /// The bill zip.
    /// </summary>
    public string? BillZip { get; set; }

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
    /// The ship country.
    /// </summary>
    public string? ShipCountry { get; set; }

    /// <summary>
    /// The ship state.
    /// </summary>
    public string? ShipState { get; set; }

    /// <summary>
    /// The ship to first name.
    /// </summary>
    public string? ShipToFirstName { get; set; }

    /// <summary>
    /// The ship to last name.
    /// </summary>
    public string? ShipToLastName { get; set; }

    /// <summary>
    /// The ship zip.
    /// </summary>
    public string? ShipZip { get; set; }

    /// <summary>
    /// The card type.
    /// </summary>
    public string? CardType { get; set; }

    /// <summary>
    /// The courier.
    /// </summary>
    public string? Courier { get; set; }

    /// <summary>
    /// The credit card.
    /// </summary>
    public string? CreditCard { get; set; }

    /// <summary>
    /// The expiry date.
    /// </summary>
    public string? ExpiryDate { get; set; }

    /// <summary>
    /// The locale.
    /// </summary>
    public string? Locale { get; set; }

    /// <summary>
    /// The order date.
    /// </summary>
    public DateTime? OrderDate { get; set; }

    /// <summary>
    /// The order id.
    /// </summary>
    public int OrderId { get; set; }

    /// <summary>
    /// The total price.
    /// </summary>
    public decimal? TotalPrice { get; set; }

    /// <summary>
    /// The username.
    /// </summary>
    public string? Username { get; set; }

    /// <summary>
    /// The status.
    /// </summary>
    public string? Status { get; set; }

}
```

FILE: Product.cs | CSharpEntity

```csharp
namespace Org.Mybatis.Jpetstore.Domain;

/// <summary>
/// The Class Product.
/// </summary>
public class Product
{

    private string? _productId;

    /// <summary>
    /// The product id.
    /// </summary>
    public string? ProductId
    {
        get => _productId;
        set => _productId = value?.Trim();
    }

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
namespace Org.Mybatis.Jpetstore.Domain;

/// <summary>
/// The Class Sequence.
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
using System.Data;
using Dapper;

namespace Org.Mybatis.Jpetstore.Domain;

/// <summary>
/// The query getAccountByUsername of AccountMapper.
/// </summary>
public static class GetAccountByUsernameQuery
{

    /// <summary>
    /// Get account by username.
    /// </summary>
    /// <param name="connection">the open connection</param>
    /// <param name="username">the username</param>
    /// <returns>the accounts</returns>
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
          PROFILE.MYLISTOPT AS listOption,
          PROFILE.BANNEROPT AS bannerOption,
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
using System.Data;
using Dapper;

namespace Org.Mybatis.Jpetstore.Domain;

/// <summary>
/// The query getAccountByUsernameAndPassword of AccountMapper.
/// </summary>
public static class GetAccountByUsernameAndPasswordQuery
{

    /// <summary>
    /// Get account by username and password.
    /// </summary>
    /// <param name="connection">the open connection</param>
    /// <param name="username">the username</param>
    /// <param name="password">the password</param>
    /// <returns>the accounts</returns>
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
      PROFILE.MYLISTOPT AS listOption,
      PROFILE.BANNEROPT AS bannerOption,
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
using System.Data;
using Dapper;

namespace Org.Mybatis.Jpetstore.Domain;

/// <summary>
/// The query getCategory of CategoryMapper.
/// </summary>
public static class GetCategoryQuery
{

    /// <summary>
    /// Get category.
    /// </summary>
    /// <param name="connection">the open connection</param>
    /// <param name="categoryId">the category id</param>
    /// <returns>the categories</returns>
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
using System.Data;
using Dapper;

namespace Org.Mybatis.Jpetstore.Domain;

/// <summary>
/// The query getCategoryList of CategoryMapper.
/// </summary>
public static class GetCategoryListQuery
{

    /// <summary>
    /// Gets the category list.
    /// </summary>
    /// <param name="connection">the open connection</param>
    /// <returns>the categories</returns>
    public static List<Category> GetCategoryList(IDbConnection connection)
    {
        const string sql = @"
    SELECT
      CATID AS categoryId,
      NAME,
      DESCN AS description
    FROM {{schema}}.CATEGORY";

        return connection.Query<Category>(sql, new { }).ToList();
    }

}
```

FILE: GetItemListByProduct.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Org.Mybatis.Jpetstore.Domain;

/// <summary>
/// The query getItemListByProduct of ItemMapper.
/// </summary>
public static class GetItemListByProductQuery
{

    /// <summary>
    /// Get item list by product.
    /// </summary>
    /// <param name="connection">the open connection</param>
    /// <param name="productId">the product id</param>
    /// <returns>the items</returns>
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
using System.Data;
using Dapper;

namespace Org.Mybatis.Jpetstore.Domain;

/// <summary>
/// The query getItem of ItemMapper.
/// </summary>
public static class ItemQuery
{

    /// <summary>
    /// Get item.
    /// </summary>
    /// <param name="connection">the open connection</param>
    /// <param name="itemId">the item id</param>
    /// <returns>the items</returns>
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
using System.Data;
using Dapper;

namespace Org.Mybatis.Jpetstore.Domain;

/// <summary>
/// The query getInventoryQuantity of ItemMapper.
/// </summary>
public static class GetInventoryQuantityQuery
{

    /// <summary>
    /// Get inventory quantity.
    /// </summary>
    /// <param name="connection">the open connection</param>
    /// <param name="itemId">the item id</param>
    /// <returns>the rows, one column named value</returns>
    public static List<dynamic> GetInventoryQuantity(IDbConnection connection, string itemId)
    {
        const string sql = @"
    SELECT QTY AS value
    FROM {{schema}}.INVENTORY
    WHERE ITEMID = @itemId";

        return connection.Query<dynamic>(sql, new { itemId }).ToList();
    }

}
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery

```csharp
using System.Data;
using Dapper;

namespace Org.Mybatis.Jpetstore.Domain;

/// <summary>
/// The query getLineItemsByOrderId of LineItemMapper.
/// </summary>
public static class GetLineItemsByOrderIdQuery
{

    /// <summary>
    /// Get line items by order id.
    /// </summary>
    /// <param name="connection">the open connection</param>
    /// <param name="orderId">the order id</param>
    /// <returns>the line items</returns>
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
using System.Data;
using Dapper;

namespace Org.Mybatis.Jpetstore.Domain;

/// <summary>
/// The query getOrder of OrderMapper.
/// </summary>
public static class GetOrderQuery
{

    /// <summary>
    /// Get order.
    /// </summary>
    /// <param name="connection">the open connection</param>
    /// <param name="orderId">the order id</param>
    /// <returns>the orders</returns>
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
using System.Data;
using Dapper;

namespace Org.Mybatis.Jpetstore.Domain;

/// <summary>
/// The query getOrdersByUsername of OrderMapper.
/// </summary>
public static class GetOrdersByUsernameQuery
{

    /// <summary>
    /// Get orders by username.
    /// </summary>
    /// <param name="connection">the open connection</param>
    /// <param name="username">the username</param>
    /// <returns>the orders</returns>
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
using System.Data;
using Dapper;

namespace Org.Mybatis.Jpetstore.Domain;

/// <summary>
/// The query getProduct of ProductMapper.
/// </summary>
public static class GetProductQuery
{

    /// <summary>
    /// Get product.
    /// </summary>
    /// <param name="connection">the open connection</param>
    /// <param name="productId">the product id</param>
    /// <returns>the products</returns>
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
using System.Data;
using Dapper;

namespace Org.Mybatis.Jpetstore.Domain;

/// <summary>
/// The query getProductListByCategory of ProductMapper.
/// </summary>
public static class GetProductListByCategoryQuery
{

    /// <summary>
    /// Get product list by category.
    /// </summary>
    /// <param name="connection">the open connection</param>
    /// <param name="categoryId">the category id</param>
    /// <returns>the products</returns>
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
using System.Data;
using Dapper;

namespace Org.Mybatis.Jpetstore.Domain;

/// <summary>
/// The query searchProductList of ProductMapper.
/// </summary>
public static class SearchProductListQuery
{

    /// <summary>
    /// Search product list.
    /// </summary>
    /// <param name="connection">the open connection</param>
    /// <param name="keywords">the keywords</param>
    /// <returns>the products</returns>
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

REPORT:

```json
{
  "model": "Anthropic Claude Opus 4.5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: the input package org.mybatis.jpetstore.domain was rendered as the C# file-scoped namespace Org.Mybatis.Jpetstore.Domain, used by every entity file and every query file, as the form requires the query files to carry the namespace of the entity classes.",
    "Entity properties: each entity holds exactly the columns its queries read, named after them (Dapper matches column names to property names case-insensitively, MatchNamesWithUnderscores being false). Properties that no query in the caller's list reads were left out: Account.password, Item.product (and its nested productId/name/description/categoryId), LineItem.item and LineItem.total, Order.lineItems. Java-only members (serialVersionUID, constructors taking CartItem, calculateTotal, initOrder, getFormattedOrderDate, toString, ORDER_DATE_FORMATTER) were not translated, the entity being a plain data holder.",
    "Type mapping: BigDecimal became decimal?, int became int, boolean became bool (MYLISTOPT / BANNEROPT), LocalDateTime became DateTime? (ORDERS.ORDERDATE), String became string? (nullable reference types are enabled, so the reference-typed properties are nullable to keep the build warning free).",
    "Trimming: Category.setCategoryId, Item.setItemId and Product.setProductId trim their argument in the Java source, and MyBatis populates objects through those setters, so the source rows carry trimmed identifiers. The translation reproduces that with a backing field and a trimming setter (value?.Trim()), which is a no-op when the column is not space padded.",
    "Item queries: the columns aliased \"product.productId\", \"product.name\", \"product.description\", \"product.categoryId\" were left in the SQL exactly as written; Dapper does not map dotted column names to nested properties, and the caller does not read them, so the Item class has no Product property and those columns are simply not bound.",
    "SQL text: every statement is the T-SQL of the input unchanged, with the placeholder {{schema}} written literally before each table name and with #{} parameters replaced by @username, @password, @categoryId, @productId, @itemId, @orderId, @keywords, bound through anonymous objects. No query creates, alters or drops anything.",
    "Single-row MyBatis selects (getAccountByUsername, getAccountByUsernameAndPassword, getCategory, getItem, getOrder, getProduct) are declared to return one object; the caller asks for lists, so every method returns List<T> over all rows the statement produces.",
    "GetInventoryQuantity returns List<dynamic> from connection.Query<dynamic>(...); each row is a Dapper row whose only column is named value, as the source selects QTY AS value. The source declared resultType=\"int\"; the caller asks for the projection instead.",
    "The <cache /> elements of the mapper XMLs have no Dapper counterpart and were dropped.",
    "Sequence.java was translated as an entity (Name, NextId, from the columns name and nextid of {{schema}}.SEQUENCE), but SequenceMapper.getSequence was not turned into a query file because it is not among the queries the caller runs; the insert/update statements declared in the mapper interfaces (insertAccount, updateAccount, insertLineItem, insertOrder, updateSequence, ...) have no SQL in the input and so nothing to translate.",
    "Query class names are the query name plus the suffix Query (for example GetAccountByUsernameQuery) because a C# member cannot carry the same name as its enclosing type and one file is written per query; the method names are exactly the query names the caller uses, with the parameters in the order given.",
    "No tool, web access, repository, file or memory was used; everything above comes from this message and from general knowledge of Dapper, MyBatis and SQL Server."
  ]
}
```