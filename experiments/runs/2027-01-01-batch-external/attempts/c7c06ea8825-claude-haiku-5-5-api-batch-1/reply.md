FILE: Account.cs | CSharpEntity
```csharp
namespace Shop;

public class Account
{
    public string? Username { get; set; }
    public string? Password { get; set; }
    public string? Email { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Status { get; set; }
    public string? Address1 { get; set; }
    public string? Address2 { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Zip { get; set; }
    public string? Country { get; set; }
    public string? Phone { get; set; }
    public string? FavouriteCategoryId { get; set; }
    public string? LanguagePreference { get; set; }
    public bool ListOption { get; set; }
    public bool BannerOption { get; set; }
    public string? BannerName { get; set; }
}
```

FILE: Category.cs | CSharpEntity
```csharp
namespace Shop;

public class Category
{
    public string? CategoryId
    {
        get;
        set => field = value?.Trim();
    }

    public string? Name { get; set; }

    public string? Description { get; set; }
}
```

FILE: Item.cs | CSharpEntity
```csharp
namespace Shop;

public class Item
{
    public string? ItemId
    {
        get;
        set => field = value?.Trim();
    }

    public decimal? ListPrice { get; set; }

    public decimal? UnitCost { get; set; }

    public int SupplierId { get; set; }

    public string? Status { get; set; }

    public string? Attribute1 { get; set; }

    public string? Attribute2 { get; set; }

    public string? Attribute3 { get; set; }

    public string? Attribute4 { get; set; }

    public string? Attribute5 { get; set; }

    public int Quantity { get; set; }

    public Product? Product { get; set; }
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
namespace Shop;

public class LineItem
{
    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int Quantity { get; set; }

    public string? ItemId { get; set; }

    public decimal? UnitPrice { get; set; }

    public Item? Item { get; set; }
}
```

FILE: Order.cs | CSharpEntity
```csharp
namespace Shop;

public class Order
{
    public int OrderId { get; set; }

    public string? Username { get; set; }

    public DateTime? OrderDate { get; set; }

    public string? ShipAddress1 { get; set; }

    public string? ShipAddress2 { get; set; }

    public string? ShipCity { get; set; }

    public string? ShipState { get; set; }

    public string? ShipZip { get; set; }

    public string? ShipCountry { get; set; }

    public string? BillAddress1 { get; set; }

    public string? BillAddress2 { get; set; }

    public string? BillCity { get; set; }

    public string? BillState { get; set; }

    public string? BillZip { get; set; }

    public string? BillCountry { get; set; }

    public string? Courier { get; set; }

    public decimal? TotalPrice { get; set; }

    public string? BillToFirstName { get; set; }

    public string? BillToLastName { get; set; }

    public string? ShipToFirstName { get; set; }

    public string? ShipToLastName { get; set; }

    public string? CreditCard { get; set; }

    public string? ExpiryDate { get; set; }

    public string? CardType { get; set; }

    public string? Locale { get; set; }

    public string? Status { get; set; }

    public List<LineItem> LineItems { get; set; } = new();
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace Shop;

public class Product
{
    public string? ProductId
    {
        get;
        set => field = value?.Trim();
    }

    public string? CategoryId { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }
}
```

FILE: Sequence.cs | CSharpEntity
```csharp
namespace Shop;

public class Sequence
{
    public string? Name { get; set; }

    public int NextId { get; set; }
}
```

FILE: GetAccountByUsername.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class GetAccountByUsernameQuery
{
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

namespace Shop;

public static class GetAccountByUsernameAndPasswordQuery
{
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

namespace Shop;

public static class GetCategoryQuery
{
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

namespace Shop;

public static class GetCategoryListQuery
{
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
using System.Data;
using Dapper;

namespace Shop;

public static class GetItemListByProductQuery
{
    public static List<Item> GetItemListByProduct(IDbConnection connection, string productId)
    {
        const string sql = @"
SELECT
    I.ITEMID,
    I.LISTPRICE,
    I.UNITCOST,
    I.SUPPLIER AS supplierId,
    I.STATUS,
    I.ATTR1 AS attribute1,
    I.ATTR2 AS attribute2,
    I.ATTR3 AS attribute3,
    I.ATTR4 AS attribute4,
    I.ATTR5 AS attribute5,
    I.PRODUCTID AS productId,
    P.NAME AS name,
    P.DESCN AS description,
    P.CATEGORY AS categoryId
FROM {{schema}}.ITEM I
INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
WHERE I.PRODUCTID = @productId";

        return connection.Query<Item, Product, Item>(
            sql,
            (item, product) =>
            {
                item.Product = product;
                return item;
            },
            new { productId },
            splitOn: "productId").ToList();
    }
}
```

FILE: GetItem.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class GetItemQuery
{
    public static List<Item> GetItem(IDbConnection connection, string itemId)
    {
        const string sql = @"
SELECT
    I.ITEMID,
    I.LISTPRICE,
    I.UNITCOST,
    I.SUPPLIER AS supplierId,
    I.STATUS,
    I.ATTR1 AS attribute1,
    I.ATTR2 AS attribute2,
    I.ATTR3 AS attribute3,
    I.ATTR4 AS attribute4,
    I.ATTR5 AS attribute5,
    V.QTY AS quantity,
    I.PRODUCTID AS productId,
    P.NAME AS name,
    P.DESCN AS description,
    P.CATEGORY AS categoryId
FROM {{schema}}.ITEM I
INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID
INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
WHERE I.ITEMID = @itemId";

        return connection.Query<Item, Product, Item>(
            sql,
            (item, product) =>
            {
                item.Product = product;
                return item;
            },
            new { itemId },
            splitOn: "productId").ToList();
    }
}
```

FILE: GetInventoryQuantity.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class GetInventoryQuantityQuery
{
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
using System.Data;
using Dapper;

namespace Shop;

public static class GetLineItemsByOrderIdQuery
{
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

namespace Shop;

public static class GetOrderQuery
{
    public static List<Order> GetOrder(IDbConnection connection, int orderId)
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
WHERE ORDERS.ORDERID = @orderId";

        return connection.Query<Order>(sql, new { orderId }).ToList();
    }
}
```

FILE: GetOrdersByUsername.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class GetOrdersByUsernameQuery
{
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

namespace Shop;

public static class GetProductQuery
{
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

namespace Shop;

public static class GetProductListByCategoryQuery
{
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

namespace Shop;

public static class SearchProductListQuery
{
    public static List<Product> SearchProductList(IDbConnection connection, string keywords)
    {
        const string sql = @"
SELECT
    PRODUCTID,
    NAME,
    DESCN as description,
    CATEGORY as categoryId
FROM {{schema}}.PRODUCT
WHERE LOWER(NAME) LIKE @keywords";

        return connection.Query<Product>(sql, new { keywords }).ToList();
    }
}
```

FILE: GetSequence.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class GetSequenceQuery
{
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
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace of all files is Shop, as the query-file rule states; the Java package org.mybatis.jpetstore.domain was not carried over.",
    "Every table reference in the SQL text is written as {{schema}}.TABLE, as required.",
    "Each query class is named <Method>Query, because a class and a method of the same name cannot be declared in C#; the method names are as in the input.",
    "getSequence from SequenceMapper.xml is translated as GetSequenceQuery with a name parameter, and Sequence.cs is added, although it is not in the list of callable queries.",
    "insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, insertLineItem, insertOrder, insertOrderStatus, updateInventoryQuantity and the sequence update have no SQL text in the input, so no query is translated for them.",
    "Java primitive int and boolean properties map to non-nullable C# types (int, bool); this assumes their columns contain no NULL, because Dapper throws on NULL for such members, whereas MyBatis would keep the Java default.",
    "Java reference types (String, BigDecimal, LocalDateTime) map to nullable C# types (string?, decimal?, DateTime?).",
    "Item.Product is populated by Dapper multi-mapping (splitOn productId). The product columns are moved to the end of the select list so that the split is correct; the listed fields and the row set are unchanged.",
    "Columns in the select lists of the item, product and order queries are qualified with their table alias where the input left them unqualified; the rows returned are the same.",
    "The Java setters that call trim() are kept as setters that call Trim() on non-null values. C# Trim removes Unicode white space, while Java trim removes characters up to U+0020. A null value is stored as null, where Java would throw a NullPointerException.",
    "Computed Java members (LineItem.getTotal, Order.initOrder, addLineItem, getFormattedOrderDate, Item.toString, Product.toString, Category.toString and the constructors) are not translated, because they are not data access and the properties are not read from columns; LineItem.Item, Order.LineItems and Account.Password are kept as plain properties.",
    "The MyBatis second-level cache (<cache />) is not translated; each Dapper call runs its query directly, as the environment requires.",
    "Column types are assumed: SQL bit for the two Account flags, integer for SUPPLIER, QTY, LINENUM, QUANTITY, ORDERID and NEXTID, and decimal for the prices and TOTALPRICE.",
    "The query parameters are typed as in the caller's contract (string, int); Dapper sends strings as nvarchar, and with the database collation the comparisons give the same rows.",
    "LOWER(NAME) in searchProductList is kept; with the CI collation it does not change the rows. The ORDER BY ORDERDATE in getOrdersByUsername is kept; rows with equal ORDERDATE can come in any order, in the source as well."
  ]
}
```