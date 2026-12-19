FILE: Account.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Account
{
    public string? username { get; set; }
    public string? password { get; set; }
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
    public string? favouriteCategoryId { get; set; }
    public string? languagePreference { get; set; }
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
    public Product? product { get; set; }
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
    public Item? item { get; set; }
    public decimal? total { get; set; }
}
```

FILE: Order.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Order
{
    public int orderId { get; set; }
    public string? username { get; set; }
    public DateTime orderDate { get; set; }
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
    public List<LineItem> lineItems { get; set; } = new();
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

FILE: getAccountByUsername.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameQuery
{
    public static List<Account> getAccountByUsername(IDbConnection connection, string username)
    {
        const string sql = """
            SELECT
                S.USERNAME,
                A.EMAIL,
                A.FIRSTNAME,
                A.LASTNAME,
                A.STATUS,
                A.ADDR1 AS address1,
                A.ADDR2 AS address2,
                A.CITY,
                A.STATE,
                A.ZIP,
                A.COUNTRY,
                A.PHONE,
                P.LANGPREF AS languagePreference,
                P.FAVCATEGORY AS favouriteCategoryId,
                P.MYLISTOPT AS listOption,
                P.BANNEROPT AS bannerOption,
                B.BANNERNAME
            FROM {{schema}}.ACCOUNT A
            INNER JOIN {{schema}}.SIGNON S ON S.USERNAME = A.USERID
            INNER JOIN {{schema}}.PROFILE P ON P.USERID = A.USERID
            INNER JOIN {{schema}}.BANNERDATA B ON P.FAVCATEGORY = B.FAVCATEGORY
            WHERE A.USERID = @username
            """;

        return connection.Query<Account>(sql, new { username }).ToList();
    }
}
```

FILE: getAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static List<Account> getAccountByUsernameAndPassword(IDbConnection connection, string username, string password)
    {
        const string sql = """
            SELECT
                S.USERNAME,
                A.EMAIL,
                A.FIRSTNAME,
                A.LASTNAME,
                A.STATUS,
                A.ADDR1 AS address1,
                A.ADDR2 AS address2,
                A.CITY,
                A.STATE,
                A.ZIP,
                A.COUNTRY,
                A.PHONE,
                P.LANGPREF AS languagePreference,
                P.FAVCATEGORY AS favouriteCategoryId,
                P.MYLISTOPT AS listOption,
                P.BANNEROPT AS bannerOption,
                B.BANNERNAME
            FROM {{schema}}.ACCOUNT A
            INNER JOIN {{schema}}.SIGNON S ON S.USERNAME = A.USERID
            INNER JOIN {{schema}}.PROFILE P ON P.USERID = A.USERID
            INNER JOIN {{schema}}.BANNERDATA B ON P.FAVCATEGORY = B.FAVCATEGORY
            WHERE A.USERID = @username
              AND S.PASSWORD = @password
            """;

        return connection.Query<Account>(sql, new { username, password }).ToList();
    }
}
```

FILE: getCategory.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    public static List<Category> getCategory(IDbConnection connection, string categoryId)
    {
        const string sql = """
            SELECT
                CATID AS categoryId,
                NAME,
                DESCN AS description
            FROM {{schema}}.CATEGORY
            WHERE CATID = @categoryId
            """;

        return connection.Query<Category>(sql, new { categoryId }).ToList();
    }
}
```

FILE: getCategoryList.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryListQuery
{
    public static List<Category> getCategoryList(IDbConnection connection)
    {
        const string sql = """
            SELECT
                CATID AS categoryId,
                NAME,
                DESCN AS description
            FROM {{schema}}.CATEGORY
            """;

        return connection.Query<Category>(sql).ToList();
    }
}
```

FILE: getItem.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    public static List<Item> getItem(IDbConnection connection, string itemId)
    {
        const string sql = """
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
                P.NAME,
                P.DESCN AS description,
                P.CATEGORY AS categoryId
            FROM {{schema}}.ITEM I
            INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID
            INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
            WHERE I.ITEMID = @itemId
            """;

        return connection.Query<Item, Product, Item>(
            sql,
            (item, product) =>
            {
                item.product = product;
                return item;
            },
            new { itemId },
            splitOn: "productId").ToList();
    }
}
```

FILE: getItemListByProduct.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    public static List<Item> getItemListByProduct(IDbConnection connection, string productId)
    {
        const string sql = """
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
                P.NAME,
                P.DESCN AS description,
                P.CATEGORY AS categoryId
            FROM {{schema}}.ITEM I
            INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
            WHERE I.PRODUCTID = @productId
            """;

        return connection.Query<Item, Product, Item>(
            sql,
            (item, product) =>
            {
                item.product = product;
                return item;
            },
            new { productId },
            splitOn: "productId").ToList();
    }
}
```

FILE: getInventoryQuantity.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    public static List<dynamic> getInventoryQuantity(IDbConnection connection, string itemId)
    {
        const string sql = """
            SELECT QTY AS value
            FROM {{schema}}.INVENTORY
            WHERE ITEMID = @itemId
            """;

        return connection.Query<dynamic>(sql, new { itemId }).ToList();
    }
}
```

FILE: getLineItemsByOrderId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
    public static List<LineItem> getLineItemsByOrderId(IDbConnection connection, int orderId)
    {
        const string sql = """
            SELECT
                ORDERID,
                LINENUM AS lineNumber,
                ITEMID,
                QUANTITY,
                UNITPRICE
            FROM {{schema}}.LINEITEM
            WHERE ORDERID = @orderId
            """;

        return connection.Query<LineItem>(sql, new { orderId }).ToList();
    }
}
```

FILE: getOrder.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    public static List<Order> getOrder(IDbConnection connection, int orderId)
    {
        const string sql = """
            SELECT
                O.BILLADDR1 AS billAddress1,
                O.BILLADDR2 AS billAddress2,
                O.BILLCITY,
                O.BILLCOUNTRY,
                O.BILLSTATE,
                O.BILLTOFIRSTNAME,
                O.BILLTOLASTNAME,
                O.BILLZIP,
                O.SHIPADDR1 AS shipAddress1,
                O.SHIPADDR2 AS shipAddress2,
                O.SHIPCITY,
                O.SHIPCOUNTRY,
                O.SHIPSTATE,
                O.SHIPTOFIRSTNAME,
                O.SHIPTOLASTNAME,
                O.SHIPZIP,
                O.CARDTYPE,
                O.COURIER,
                O.CREDITCARD,
                O.EXPRDATE AS expiryDate,
                O.LOCALE,
                O.ORDERDATE,
                O.ORDERID,
                O.TOTALPRICE,
                O.USERID AS username,
                S.STATUS
            FROM {{schema}}.ORDERS O
            INNER JOIN {{schema}}.ORDERSTATUS S ON O.ORDERID = S.ORDERID
            WHERE O.ORDERID = @orderId
            """;

        return connection.Query<Order>(sql, new { orderId }).ToList();
    }
}
```

FILE: getOrdersByUsername.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    public static List<Order> getOrdersByUsername(IDbConnection connection, string username)
    {
        const string sql = """
            SELECT
                O.BILLADDR1 AS billAddress1,
                O.BILLADDR2 AS billAddress2,
                O.BILLCITY,
                O.BILLCOUNTRY,
                O.BILLSTATE,
                O.BILLTOFIRSTNAME,
                O.BILLTOLASTNAME,
                O.BILLZIP,
                O.SHIPADDR1 AS shipAddress1,
                O.SHIPADDR2 AS shipAddress2,
                O.SHIPCITY,
                O.SHIPCOUNTRY,
                O.SHIPSTATE,
                O.SHIPTOFIRSTNAME,
                O.SHIPTOLASTNAME,
                O.SHIPZIP,
                O.CARDTYPE,
                O.COURIER,
                O.CREDITCARD,
                O.EXPRDATE AS expiryDate,
                O.LOCALE,
                O.ORDERDATE,
                O.ORDERID,
                O.TOTALPRICE,
                O.USERID AS username,
                S.STATUS
            FROM {{schema}}.ORDERS O
            INNER JOIN {{schema}}.ORDERSTATUS S ON O.ORDERID = S.ORDERID
            WHERE O.USERID = @username
            ORDER BY O.ORDERDATE
            """;

        return connection.Query<Order>(sql, new { username }).ToList();
    }
}
```

FILE: getProduct.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
    public static List<Product> getProduct(IDbConnection connection, string productId)
    {
        const string sql = """
            SELECT
                PRODUCTID,
                NAME,
                DESCN AS description,
                CATEGORY AS categoryId
            FROM {{schema}}.PRODUCT
            WHERE PRODUCTID = @productId
            """;

        return connection.Query<Product>(sql, new { productId }).ToList();
    }
}
```

FILE: getProductListByCategory.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
    public static List<Product> getProductListByCategory(IDbConnection connection, string categoryId)
    {
        const string sql = """
            SELECT
                PRODUCTID,
                NAME,
                DESCN AS description,
                CATEGORY AS categoryId
            FROM {{schema}}.PRODUCT
            WHERE CATEGORY = @categoryId
            """;

        return connection.Query<Product>(sql, new { categoryId }).ToList();
    }
}
```

FILE: searchProductList.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
    public static List<Product> searchProductList(IDbConnection connection, string keywords)
    {
        const string sql = """
            SELECT
                PRODUCTID,
                NAME,
                DESCN AS description,
                CATEGORY AS categoryId
            FROM {{schema}}.PRODUCT
            WHERE LOWER(NAME) LIKE @keywords
            """;

        return connection.Query<Product>(sql, new { keywords }).ToList();
    }
}
```

FILE: getSequence.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    public static List<Sequence> getSequence(IDbConnection connection, string name)
    {
        const string sql = """
            SELECT name, nextid
            FROM {{schema}}.SEQUENCE
            WHERE NAME = @name
            """;

        return connection.Query<Sequence>(sql, new { name }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is written as {{schema}}.TABLE, with a table alias in each query (A, P, S, B, I, V, O, ...); the column references were qualified with those aliases, which does not change the rows returned.",
    "Entity and query files use the input's Java package as namespace (org.mybatis.jpetstore.domain), and the query files use the entity namespace as the specification asks.",
    "Class names of the entities are kept. Each query file holds one static class named after the query with the suffix Query (for example GetItemQuery) so that it does not clash with the method name.",
    "Property, method and parameter names are kept in the camelCase spelling of the input, because Dapper maps columns to properties case-insensitively and does not require another spelling.",
    "String properties are nullable (string?) because the columns may be NULL. The setters that trim (Category.categoryId, Item.itemId, Product.productId) keep the trimming and are null-safe; MyBatis did not call the setter for NULL values, so the null case is handled the same way.",
    "The int columns (SUPPLIER, QTY, ORDERID, LINENUM, QUANTITY, NEXTID) are assumed NOT NULL; the bit columns MYLISTOPT and BANNEROPT are assumed NOT NULL bit; ORDERDATE is assumed NOT NULL datetime; BigDecimal columns map to nullable decimal.",
    "Item with its Product is read with Dapper multi-mapping (Query<Item, Product, Item> with splitOn \"productId\"). The product columns come last in the SELECT, after the item and inventory columns, because the split needs that order. This is the one place where the call does not have the plain form connection.Query<TRow>(sql, new { ... }).",
    "getInventoryQuantity is a projection (SELECT QTY AS value), so it returns List<dynamic>, as the specification says for projections. The MyBatis source returned a single int; the translation returns a list with one row per match.",
    "The single-result MyBatis selects (getAccountByUsername, getAccountByUsernameAndPassword, getCategory, getItem, getOrder, getProduct, getSequence) return a list here, as the specification requires; the caller takes the first row if it needs one.",
    "Query parameters are named as the translated SQL names them: username, password, categoryId, itemId, productId, orderId, keywords, name. The name of the getSequence parameter is name, the SQL parameter, not the Java parameter sequence.",
    "searchProductList passes the keywords pattern to LIKE unchanged, as the source does, and uses LOWER(NAME) in place of lower(name); case behaviour depends on the database collation, as before.",
    "The <cache /> element of each mapper is not translated: Dapper has no second-level cache.",
    "The statements that write (updateAccount, insertAccount, updateProfile, insertProfile, updateSignon, insertSignon, updateInventoryQuantity, insertLineItem, insertOrder, insertOrderStatus, updateSequence) were already left out of the input and are not translated.",
    "The domain classes are translated as data entities. Behaviour that needs types not in the input (Cart, CartItem) is dropped: LineItem constructors, LineItem.calculateTotal, Order.initOrder, Order.addLineItem, Order.getFormattedOrderDate and the toString methods. LineItem.total is kept as a settable decimal? property that no query fills.",
    "Account.password is kept as a property even though no query reads it.",
    "Order.lineItems is kept as a List<LineItem> initialised to an empty list; no query fills it, as in the source.",
    "Order.orderDate is typed DateTime (the Java type was LocalDateTime).",
    "The queries have no ORDER BY except getOrdersByUsername; row order where none is given is not guaranteed, in MyBatis as in Dapper.",
    "The caller opens the connection; the methods do not open, close or transact it."
  ]
}
```