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

    public override string ToString() => categoryId ?? string.Empty;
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

    public override string ToString() => $"({itemId}-{product?.productId})";
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class LineItem
{
    private int _quantity;
    private Item? _item;

    public int orderId { get; set; }
    public int lineNumber { get; set; }
    public string? itemId { get; set; }
    public decimal? unitPrice { get; set; }
    public decimal? total { get; set; }

    public Item? item
    {
        get => _item;
        set
        {
            _item = value;
            calculateTotal();
        }
    }

    public int quantity
    {
        get => _quantity;
        set
        {
            _quantity = value;
            calculateTotal();
        }
    }

    private void calculateTotal()
    {
        total = item?.listPrice is decimal price ? price * quantity : null;
    }
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System.Globalization;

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
    public List<LineItem> lineItems { get; set; } = new List<LineItem>();

    public void addLineItem(LineItem lineItem)
    {
        lineItems.Add(lineItem);
    }

    public string getFormattedOrderDate()
    {
        return orderDate.ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture);
    }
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

    public override string ToString() => name ?? string.Empty;
}
```

FILE: Sequence.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Sequence
{
    public Sequence()
    {
    }

    public Sequence(string? name, int nextId)
    {
        this.name = name;
        this.nextId = nextId;
    }

    public string? name { get; set; }
    public int nextId { get; set; }
}
```

FILE: GetAccountByUsernameQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameQuery
{
    public static List<Account> getAccountByUsername(IDbConnection connection, string username)
    {
        const string sql = """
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
            """;
        return connection.Query<Account>(sql, new { username }).ToList();
    }
}
```

FILE: GetAccountByUsernameAndPasswordQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static List<Account> getAccountByUsernameAndPassword(IDbConnection connection, string username, string password)
    {
        const string sql = """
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
            """;
        return connection.Query<Account>(sql, new { username, password }).ToList();
    }
}
```

FILE: GetCategoryQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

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

FILE: GetCategoryListQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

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

FILE: GetItemListByProductQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    public static List<Item> getItemListByProduct(IDbConnection connection, string productId)
    {
        const string sql = """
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
              I.PRODUCTID AS productId,
              NAME AS name,
              DESCN AS description,
              CATEGORY AS categoryId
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

FILE: GetItemQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    public static List<Item> getItem(IDbConnection connection, string itemId)
    {
        const string sql = """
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
              QTY AS quantity,
              I.PRODUCTID AS productId,
              NAME AS name,
              DESCN AS description,
              CATEGORY AS categoryId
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

FILE: GetInventoryQuantityQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    public static List<int> getInventoryQuantity(IDbConnection connection, string itemId)
    {
        const string sql = """
            SELECT QTY AS value
            FROM {{schema}}.INVENTORY
            WHERE ITEMID = @itemId
            """;
        return connection.Query<int>(sql, new { itemId }).ToList();
    }
}
```

FILE: GetLineItemsByOrderIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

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

FILE: GetOrderQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    public static List<Order> getOrder(IDbConnection connection, int orderId)
    {
        const string sql = """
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
            """;
        return connection.Query<Order>(sql, new { orderId }).ToList();
    }
}
```

FILE: GetOrdersByUsernameQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    public static List<Order> getOrdersByUsername(IDbConnection connection, string username)
    {
        const string sql = """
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
            """;
        return connection.Query<Order>(sql, new { username }).ToList();
    }
}
```

FILE: GetProductQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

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

FILE: GetProductListByCategoryQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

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

FILE: SearchProductListQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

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
            WHERE lower(name) LIKE @keywords
            """;
        return connection.Query<Product>(sql, new { keywords }).ToList();
    }
}
```

FILE: GetSequenceQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    public static List<Sequence> getSequence(IDbConnection connection, Sequence sequence)
    {
        const string sql = """
            SELECT name, nextid
            FROM {{schema}}.[SEQUENCE]
            WHERE NAME = @name
            """;
        return connection.Query<Sequence>(sql, new { name = sequence.name }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact model version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: all files use the input's domain package as a C# namespace, org.mybatis.jpetstore.domain, instead of the example name Shop.",
    "Names: classes, properties, query methods and parameters keep the Java spelling (camelCase), since Dapper matches columns to properties case-insensitively and the rules ask to keep names. Only the static query classes are named new (GetXxxQuery), because the input has no such class names.",
    "Cart and CartItem are not in the input. Order.initOrder, Order.addLineItem(CartItem) and the LineItem(int, CartItem) constructor are left out; LineItem.total is recomputed in the item and quantity setters as in the Java code.",
    "Only the select statements are translated; the statements that write (insert, update) are already left out of the input XML and no write methods are created. The MyBatis <cache /> elements are not reproduced; no caching is done.",
    "Java Serializable and serialVersionUID are dropped; they have no meaning for Dapper.",
    "Trimming: the Java setters of Item.itemId, Product.productId and Category.categoryId call trim(); the translated setters do the same, null-safe, because Dapper calls the setters as MyBatis does.",
    "Item.product is filled by Dapper multi-mapping (Query<Item, Product, Item> with splitOn \"productId\"). The dotted aliases (\"product.productId\" etc.) are replaced by plain aliases, and the product columns are moved after the item columns so the split works. The rows returned are the same.",
    "The MyBatis single-object selects (getAccountByUsername, getAccountByUsernameAndPassword, getCategory, getItem, getProduct, getOrder, getSequence) return the list of all matching rows, as the required shape demands; MyBatis selectOne would fail on more than one row.",
    "getInventoryQuantity returns List<int> (the scalar type is the TRow); the MyBatis method returns a single int.",
    "getSequence takes the Java parameter sequence (type Sequence) and binds @name to sequence.name, because the SQL reads #{name} from that object.",
    "Column types are assumed: MYLISTOPT and BANNEROPT are mapped to bool (Dapper converts a bit or an int); money columns to decimal?; ORDERDATE to DateTime; ITEMID, PRODUCTID, CATID and similar to string?.",
    "All string properties are nullable (string?) because the database columns may be NULL and Dapper does not check that.",
    "Order.orderDate is a non-nullable DateTime; getFormattedOrderDate() uses the invariant culture with the Java pattern yyyy/MM/dd HH:mm:ss.",
    "Java toString() overrides are translated as ToString(); Order.getFormattedOrderDate() stays a method because it has no setter.",
    "SEQUENCE is written as [SEQUENCE] in T-SQL to be safe; the other table and column names are used as given, each table written with the {{schema}} placeholder.",
    "searchProductList passes the keywords as the caller gives them; the caller adds any % wildcards, as in the MyBatis version.",
    "The query methods do not open or close the connection; they use the open connection they are given."
  ]
}
```