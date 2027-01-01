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

    public decimal listPrice { get; set; }
    public decimal unitCost { get; set; }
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
    public decimal unitPrice { get; set; }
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
    public decimal totalPrice { get; set; }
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
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameQuery
{
    private const string Sql = """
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
            BANNERDATA.BANNERNAME AS bannerName
        FROM {{schema}}.ACCOUNT
        INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
        INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
        INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
        WHERE ACCOUNT.USERID = @username
        """;

    public static List<Account> GetAccountByUsername(IDbConnection connection, string username)
    {
        return connection.Query<Account>(Sql, new { username }).ToList();
    }
}
```

FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    private const string Sql = """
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
            BANNERDATA.BANNERNAME AS bannerName
        FROM {{schema}}.ACCOUNT
        INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
        INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
        INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
        WHERE ACCOUNT.USERID = @username
          AND SIGNON.PASSWORD = @password
        """;

    public static List<Account> GetAccountByUsernameAndPassword(IDbConnection connection, string username, string password)
    {
        return connection.Query<Account>(Sql, new { username, password }).ToList();
    }
}
```

FILE: GetCategory.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    private const string Sql = """
        SELECT
            CATID AS categoryId,
            NAME AS name,
            DESCN AS description
        FROM {{schema}}.CATEGORY
        WHERE CATID = @categoryId
        """;

    public static List<Category> GetCategory(IDbConnection connection, string categoryId)
    {
        return connection.Query<Category>(Sql, new { categoryId }).ToList();
    }
}
```

FILE: GetCategoryList.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryListQuery
{
    private const string Sql = """
        SELECT
            CATID AS categoryId,
            NAME AS name,
            DESCN AS description
        FROM {{schema}}.CATEGORY
        """;

    public static List<Category> GetCategoryList(IDbConnection connection)
    {
        return connection.Query<Category>(Sql).ToList();
    }
}
```

FILE: GetItemListByProduct.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    private const string Sql = """
        SELECT
            I.ITEMID AS itemId,
            I.LISTPRICE AS listPrice,
            I.UNITCOST AS unitCost,
            I.SUPPLIER AS supplierId,
            I.STATUS AS status,
            I.ATTR1 AS attribute1,
            I.ATTR2 AS attribute2,
            I.ATTR3 AS attribute3,
            I.ATTR4 AS attribute4,
            I.ATTR5 AS attribute5
        FROM {{schema}}.ITEM I
        INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
        WHERE I.PRODUCTID = @productId
        """;

    public static List<Item> GetItemListByProduct(IDbConnection connection, string productId)
    {
        return connection.Query<Item>(Sql, new { productId }).ToList();
    }
}
```

FILE: GetItem.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    private const string Sql = """
        SELECT
            I.ITEMID AS itemId,
            I.LISTPRICE AS listPrice,
            I.UNITCOST AS unitCost,
            I.SUPPLIER AS supplierId,
            I.STATUS AS status,
            I.ATTR1 AS attribute1,
            I.ATTR2 AS attribute2,
            I.ATTR3 AS attribute3,
            I.ATTR4 AS attribute4,
            I.ATTR5 AS attribute5,
            V.QTY AS quantity
        FROM {{schema}}.ITEM I
        INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID
        INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
        WHERE I.ITEMID = @itemId
        """;

    public static List<Item> GetItem(IDbConnection connection, string itemId)
    {
        return connection.Query<Item>(Sql, new { itemId }).ToList();
    }
}
```

FILE: GetInventoryQuantity.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    private const string Sql = """
        SELECT QTY AS [value]
        FROM {{schema}}.INVENTORY
        WHERE ITEMID = @itemId
        """;

    public static List<dynamic> GetInventoryQuantity(IDbConnection connection, string itemId)
    {
        return connection.Query(Sql, new { itemId }).ToList();
    }
}
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
    private const string Sql = """
        SELECT
            LINEITEM.ORDERID AS orderId,
            LINEITEM.LINENUM AS lineNumber,
            LINEITEM.ITEMID AS itemId,
            LINEITEM.QUANTITY AS quantity,
            LINEITEM.UNITPRICE AS unitPrice
        FROM {{schema}}.LINEITEM
        WHERE LINEITEM.ORDERID = @orderId
        """;

    public static List<LineItem> GetLineItemsByOrderId(IDbConnection connection, int orderId)
    {
        return connection.Query<LineItem>(Sql, new { orderId }).ToList();
    }
}
```

FILE: GetOrder.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    private const string Sql = """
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

    public static List<Order> GetOrder(IDbConnection connection, int orderId)
    {
        return connection.Query<Order>(Sql, new { orderId }).ToList();
    }
}
```

FILE: GetOrdersByUsername.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    private const string Sql = """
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
        ORDER BY ORDERS.ORDERDATE
        """;

    public static List<Order> GetOrdersByUsername(IDbConnection connection, string username)
    {
        return connection.Query<Order>(Sql, new { username }).ToList();
    }
}
```

FILE: GetProduct.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
    private const string Sql = """
        SELECT
            PRODUCTID AS productId,
            NAME AS name,
            DESCN AS description,
            CATEGORY AS categoryId
        FROM {{schema}}.PRODUCT
        WHERE PRODUCTID = @productId
        """;

    public static List<Product> GetProduct(IDbConnection connection, string productId)
    {
        return connection.Query<Product>(Sql, new { productId }).ToList();
    }
}
```

FILE: GetProductListByCategory.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
    private const string Sql = """
        SELECT
            PRODUCTID AS productId,
            NAME AS name,
            DESCN AS description,
            CATEGORY AS categoryId
        FROM {{schema}}.PRODUCT
        WHERE CATEGORY = @categoryId
        """;

    public static List<Product> GetProductListByCategory(IDbConnection connection, string categoryId)
    {
        return connection.Query<Product>(Sql, new { categoryId }).ToList();
    }
}
```

FILE: SearchProductList.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
    private const string Sql = """
        SELECT
            PRODUCTID AS productId,
            NAME AS name,
            DESCN AS description,
            CATEGORY AS categoryId
        FROM {{schema}}.PRODUCT
        WHERE LOWER(NAME) LIKE @keywords
        """;

    public static List<Product> SearchProductList(IDbConnection connection, string keywords)
    {
        return connection.Query<Product>(Sql, new { keywords }).ToList();
    }
}
```

FILE: GetSequence.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    private const string Sql = """
        SELECT
            SEQUENCE.NAME AS name,
            SEQUENCE.NEXTID AS nextId
        FROM {{schema}}.[SEQUENCE] AS SEQUENCE
        WHERE SEQUENCE.NAME = @name
        """;

    public static List<Sequence> GetSequence(IDbConnection connection, string name)
    {
        return connection.Query<Sequence>(Sql, new { name }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity namespace and query namespace are org.mybatis.jpetstore.domain, the namespace of the input domain classes; query files use that namespace so they see the entity classes.",
    "Entity property names keep the Java property names (camelCase), per the rule to keep names unless Dapper requires otherwise; Dapper matches column names case-insensitively, so no other spelling is needed.",
    "Category.categoryId, Item.itemId and Product.productId are trimmed in their setters, mirroring the Java setters that call trim(); Dapper calls the public setter, so the trimming still applies. Null input yields null.",
    "Account.password is omitted from the entity: none of the translated queries selects it. Item.product is omitted: the listed field sets do not include product columns, and Dapper does not map nested names. LineItem.item and LineItem.total are omitted: they are not selected, and total is computed in Java from item. Order.lineItems is omitted: it is not a column.",
    "Item.quantity exists on the entity and is set only by GetItem; GetItemListByProduct leaves it at 0, as the Java mapping does.",
    "Column types assumed: MYLISTOPT and BANNEROPT are BIT, mapped to bool; ORDERDATE is DATETIME or DATE, mapped to DateTime (Dapper cannot map DateTime to LocalDateTime without a type handler, which the caller does not register); LISTPRICE, UNITCOST, TOTALPRICE and UNITPRICE are DECIMAL; ORDERID, LINENUM, QUANTITY, QTY, SUPPLIER and NEXTID are INT; text columns are character types whose values are not null for the mapped rows.",
    "Every method returns List<T>, as the query shape requires. The MyBatis source selects for getAccountByUsername, getAccountByUsernameAndPassword, getCategory, getItem, getOrder, getProduct and getSequence return one object; the translation returns every row, which is the same when the key is unique.",
    "GetSequence is translated although it is not in the list of queries, because SequenceMapper.xml contains it and every input file is to be translated. Its parameter is named name, the name of the #{name} placeholder.",
    "The input contains no SQL for the insert and update methods of the mapper interfaces (AccountMapper, ItemMapper, OrderMapper, LineItemMapper, SequenceMapper); they are not translated, since they have no SQL text and the required method shape returns a list.",
    "The source's <cache /> elements are not translated; Dapper has no cache, and each query runs on its own connection.",
    "Joins, filters and ORDER BY are kept as in the source. GetOrdersByUsername keeps ORDER BY ORDERDATE, as the row order is compared. Columns that were unqualified in the source (STATUS in getOrder) are qualified with their table; this yields the same result since the source worked only with a single match.",
    "The SQL uses the schema placeholder {{schema}} on every table. SEQUENCE is written as [SEQUENCE] in brackets, and the output column alias value is written as [value] in brackets, to avoid any keyword clash.",
    "Parameter names follow the source: @username, @password, @categoryId, @productId, @keywords, @itemId, @orderId, @name. The LIKE pattern in SearchProductList is used as the caller passes it, and the comparison uses the database collation SQL_Latin1_General_CP1_CI_AS, as the source does.",
    "Query class names are <Method>Query and file names are <Method>.cs. Each query file has no implicit-using duplicates: System, System.Collections.Generic and System.Linq come from the caller.",
    "No command timeout, transaction or connection setting is set in the code; the caller's 120-second timeout and the default Dapper settings apply."
  ]
}
```