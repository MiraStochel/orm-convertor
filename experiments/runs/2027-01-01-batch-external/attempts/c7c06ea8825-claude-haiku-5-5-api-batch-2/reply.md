FILE: Account.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Account
{
    public string? username { get; set; }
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
}
```

FILE: Category.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Category
{
    private string? _categoryId;

    public string? categoryId
    {
        get => _categoryId;
        set => _categoryId = value?.Trim();
    }

    public string? name { get; set; }
    public string? description { get; set; }
}
```

FILE: Item.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Item
{
    private string? _itemId;

    public string? itemId
    {
        get => _itemId;
        set => _itemId = value?.Trim();
    }

    public decimal? listPrice { get; set; }
    public decimal? unitCost { get; set; }
    public int supplierId { get; set; }
    public string? status { get; set; }
    public string? attribute1 { get; set; }
    public string? attribute2 { get; set; }
    public string? attribute3 { get; set; }
    public string? attribute4 { get; set; }
    public string? attribute5 { get; set; }
    public int quantity { get; set; }
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class LineItem
{
    public int orderId { get; set; }
    public int lineNumber { get; set; }
    public int quantity { get; set; }
    public string? itemId { get; set; }
    public decimal? unitPrice { get; set; }
}
```

FILE: Order.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Order
{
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
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Product
{
    private string? _productId;

    public string? productId
    {
        get => _productId;
        set => _productId = value?.Trim();
    }

    public string? categoryId { get; set; }
    public string? name { get; set; }
    public string? description { get; set; }
}
```

FILE: Sequence.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Sequence
{
    public string? name { get; set; }
    public int nextId { get; set; }
}
```

FILE: GetAccountByUsername.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameQuery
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
    WHERE ACCOUNT.USERID = @username
    ";

    public static List<Account> GetAccountByUsername(IDbConnection connection, string username)
    {
        return connection.Query<Account>(Sql, new { username }).ToList();
    }
}
```

FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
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
    WHERE ACCOUNT.USERID = @username
      AND SIGNON.PASSWORD = @password
    ";

    public static List<Account> GetAccountByUsernameAndPassword(IDbConnection connection, string username, string password)
    {
        return connection.Query<Account>(Sql, new { username, password }).ToList();
    }
}
```

FILE: GetCategory.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    private const string Sql = @"
    SELECT
      CATID AS categoryId,
      NAME,
      DESCN AS description
    FROM {{schema}}.CATEGORY
    WHERE CATID = @categoryId
    ";

    public static List<Category> GetCategory(IDbConnection connection, string categoryId)
    {
        return connection.Query<Category>(Sql, new { categoryId }).ToList();
    }
}
```

FILE: GetCategoryList.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryListQuery
{
    private const string Sql = @"
    SELECT
      CATID AS categoryId,
      NAME,
      DESCN AS description
    FROM {{schema}}.CATEGORY
    ";

    public static List<Category> GetCategoryList(IDbConnection connection)
    {
        return connection.Query<Category>(Sql).ToList();
    }
}
```

FILE: GetItemListByProduct.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    private const string Sql = @"
    SELECT
      I.ITEMID,
      LISTPRICE,
      UNITCOST,
      SUPPLIER AS supplierId,
      STATUS,
      ATTR1 AS attribute1,
      ATTR2 AS attribute2,
      ATTR3 AS attribute3,
      ATTR4 AS attribute4,
      ATTR5 AS attribute5
    FROM {{schema}}.ITEM I
    INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
    WHERE I.PRODUCTID = @productId
    ";

    public static List<Item> GetItemListByProduct(IDbConnection connection, string productId)
    {
        return connection.Query<Item>(Sql, new { productId }).ToList();
    }
}
```

FILE: GetItem.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    private const string Sql = @"
    SELECT
      I.ITEMID,
      LISTPRICE,
      UNITCOST,
      SUPPLIER AS supplierId,
      STATUS,
      ATTR1 AS attribute1,
      ATTR2 AS attribute2,
      ATTR3 AS attribute3,
      ATTR4 AS attribute4,
      ATTR5 AS attribute5,
      QTY AS quantity
    FROM {{schema}}.ITEM I
    INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID
    INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
    WHERE I.ITEMID = @itemId
    ";

    public static List<Item> GetItem(IDbConnection connection, string itemId)
    {
        return connection.Query<Item>(Sql, new { itemId }).ToList();
    }
}
```

FILE: GetInventoryQuantity.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    private const string Sql = @"
    SELECT QTY AS value
    FROM {{schema}}.INVENTORY
    WHERE ITEMID = @itemId
    ";

    public static List<dynamic> GetInventoryQuantity(IDbConnection connection, string itemId)
    {
        return connection.Query(Sql, new { itemId }).ToList();
    }
}
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
    private const string Sql = @"
    SELECT
      ORDERID,
      LINENUM AS lineNumber,
      ITEMID,
      QUANTITY,
      UNITPRICE
    FROM {{schema}}.LINEITEM
    WHERE ORDERID = @orderId
    ";

    public static List<LineItem> GetLineItemsByOrderId(IDbConnection connection, int orderId)
    {
        return connection.Query<LineItem>(Sql, new { orderId }).ToList();
    }
}
```

FILE: GetOrder.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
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
    WHERE ORDERS.ORDERID = @orderId
    ";

    public static List<Order> GetOrder(IDbConnection connection, int orderId)
    {
        return connection.Query<Order>(Sql, new { orderId }).ToList();
    }
}
```

FILE: GetOrdersByUsername.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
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
    WHERE ORDERS.USERID = @username
    ORDER BY ORDERDATE
    ";

    public static List<Order> GetOrdersByUsername(IDbConnection connection, string username)
    {
        return connection.Query<Order>(Sql, new { username }).ToList();
    }
}
```

FILE: GetProduct.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
    private const string Sql = @"
    SELECT
      PRODUCTID,
      NAME,
      DESCN as description,
      CATEGORY as categoryId
    FROM {{schema}}.PRODUCT
    WHERE PRODUCTID = @productId
    ";

    public static List<Product> GetProduct(IDbConnection connection, string productId)
    {
        return connection.Query<Product>(Sql, new { productId }).ToList();
    }
}
```

FILE: GetProductListByCategory.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
    private const string Sql = @"
    SELECT
      PRODUCTID,
      NAME,
      DESCN as description,
      CATEGORY as categoryId
    FROM {{schema}}.PRODUCT
    WHERE CATEGORY = @categoryId
    ";

    public static List<Product> GetProductListByCategory(IDbConnection connection, string categoryId)
    {
        return connection.Query<Product>(Sql, new { categoryId }).ToList();
    }
}
```

FILE: SearchProductList.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
    private const string Sql = @"
    SELECT
      PRODUCTID,
      NAME,
      DESCN as description,
      CATEGORY as categoryId
    FROM {{schema}}.PRODUCT
    WHERE lower(name) like @keywords
    ";

    public static List<Product> SearchProductList(IDbConnection connection, string keywords)
    {
        return connection.Query<Product>(Sql, new { keywords }).ToList();
    }
}
```

FILE: GetSequence.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    private const string Sql = @"
    SELECT name, nextid
    FROM {{schema}}.SEQUENCE
    WHERE NAME = @name
    ";

    public static List<Sequence> GetSequence(IDbConnection connection, string name)
    {
        return connection.Query<Sequence>(Sql, new { name }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity and query namespace is org.mybatis.jpetstore.domain, the namespace of the input classes.",
    "Property names are kept exactly as the input has them (camelCase, e.g. firstName). Dapper matches columns to properties case-insensitively, so no other spelling is required.",
    "Query classes are named <Method>Query so that the class name does not clash with the method name.",
    "GetSequence is not in the caller's list of queries, but SequenceMapper.xml and Sequence.java are input files, so it is translated as an extra query file with parameter name.",
    "Not translated because the input XML holds no SQL for them: AccountMapper insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon; ItemMapper updateInventoryQuantity; LineItemMapper insertLineItem; OrderMapper insertOrder, insertOrderStatus. Domain behaviour methods (Order.initOrder, addLineItem, getFormattedOrderDate, Item.toString, LineItem calculateTotal, etc.) are not data access and are not translated.",
    "Product columns of Item (product.productId, product.name, product.description, product.categoryId) are dropped from the SQL: Dapper does not map dotted aliases to a nested object without multi-mapping, and those fields are not among the fields the caller reads. The joins with PRODUCT are kept so the row set is unchanged. Item therefore has no product property.",
    "LineItem.total is not translated: it is computed in Java and is not read from a column.",
    "Java setters that trim (Item.setItemId, Category.setCategoryId, Product.setProductId) are reproduced as C# setters calling Trim(), so Dapper produces the same trimmed values MyBatis does. Java's trim removes all characters up to U+0020 while C# Trim removes Unicode whitespace; this difference is assumed not to matter for the data. Java would throw on a null value in these setters; the C# setter accepts null.",
    "String properties are nullable; int properties (orderId, lineNumber, quantity, supplierId, nextId, and the booleans listOption and bannerOption) are non-nullable, mirroring the Java primitives. Java BigDecimal maps to decimal?, Java LocalDateTime to DateTime?.",
    "listOption and bannerOption are bool; the assumption is that the PROFILE columns are bit or an integer type that Dapper converts, and that they are not NULL.",
    "Query parameters are passed by name with anonymous objects (new { username }), matching the @-parameters of the SQL text. The keywords parameter is passed as the LIKE pattern unchanged, as MyBatis does.",
    "SQL text is kept as in the input, with {{schema}} written before every table name. Its identifiers are assumed to be valid T-SQL and unambiguous across the joined tables (for example the unqualified STATUS in GetOrder and GetItem).",
    "The Java mapper XML files declare <cache />, a MyBatis second-level cache. It is not reproduced; Dapper has no cache, and the caller runs every query in a fresh connection.",
    "GetInventoryQuantity returns List<dynamic> from Query(...). The input declares resultType int; for an input with no matching row, Dapper returns an empty list, whereas MyBatis would return null for a primitive int return type.",
    "Dapper's default command timeout is used (no commandTimeout argument). The 120-second timeout is assumed to be set by the caller on the connection, since the translation must not change the environment.",
    "GetOrdersByUsername keeps ORDER BY ORDERDATE, so the returned row order matches the database order."
  ]
}
```