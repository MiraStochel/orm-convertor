FILE: Account.cs | CSharpEntity
```csharp
namespace Shop;

public class Account
{
    public string username { get; set; } = string.Empty;
    public string email { get; set; } = string.Empty;
    public string firstName { get; set; } = string.Empty;
    public string lastName { get; set; } = string.Empty;
    public string? status { get; set; }
    public string address1 { get; set; } = string.Empty;
    public string? address2 { get; set; }
    public string city { get; set; } = string.Empty;
    public string state { get; set; } = string.Empty;
    public string zip { get; set; } = string.Empty;
    public string country { get; set; } = string.Empty;
    public string phone { get; set; } = string.Empty;
    public string languagePreference { get; set; } = string.Empty;
    public string? favouriteCategoryId { get; set; }
    public int? listOption { get; set; }
    public int? bannerOption { get; set; }
    public string? bannerName { get; set; }
}
```

FILE: Category.cs | CSharpEntity
```csharp
namespace Shop;

public class Category
{
    private string _categoryId = string.Empty;

    public string categoryId
    {
        get => _categoryId;
        set => _categoryId = value.Trim();
    }

    public string? name { get; set; }
    public string? description { get; set; }
}
```

FILE: Item.cs | CSharpEntity
```csharp
namespace Shop;

public class Item
{
    private string _itemId = string.Empty;

    public string itemId
    {
        get => _itemId;
        set => _itemId = value.Trim();
    }

    public decimal? listPrice { get; set; }
    public decimal? unitCost { get; set; }
    public int? supplierId { get; set; }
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
namespace Shop;

public class LineItem
{
    public int orderId { get; set; }
    public int lineNumber { get; set; }
    public string itemId { get; set; } = string.Empty;
    public int quantity { get; set; }
    public decimal unitPrice { get; set; }
}
```

FILE: Order.cs | CSharpEntity
```csharp
namespace Shop;

public class Order
{
    public string billAddress1 { get; set; } = string.Empty;
    public string? billAddress2 { get; set; }
    public string billCity { get; set; } = string.Empty;
    public string billCountry { get; set; } = string.Empty;
    public string billState { get; set; } = string.Empty;
    public string billToFirstName { get; set; } = string.Empty;
    public string billToLastName { get; set; } = string.Empty;
    public string billZip { get; set; } = string.Empty;
    public string shipAddress1 { get; set; } = string.Empty;
    public string? shipAddress2 { get; set; }
    public string shipCity { get; set; } = string.Empty;
    public string shipCountry { get; set; } = string.Empty;
    public string shipState { get; set; } = string.Empty;
    public string shipToFirstName { get; set; } = string.Empty;
    public string shipToLastName { get; set; } = string.Empty;
    public string shipZip { get; set; } = string.Empty;
    public string cardType { get; set; } = string.Empty;
    public string courier { get; set; } = string.Empty;
    public string creditCard { get; set; } = string.Empty;
    public string expiryDate { get; set; } = string.Empty;
    public string locale { get; set; } = string.Empty;
    public DateTime orderDate { get; set; }
    public int orderId { get; set; }
    public decimal totalPrice { get; set; }
    public string username { get; set; } = string.Empty;
    public string status { get; set; } = string.Empty;
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace Shop;

public class Product
{
    private string _productId = string.Empty;

    public string productId
    {
        get => _productId;
        set => _productId = value.Trim();
    }

    public string categoryId { get; set; } = string.Empty;
    public string? name { get; set; }
    public string? description { get; set; }
}
```

FILE: Sequence.cs | CSharpEntity
```csharp
namespace Shop;

public class Sequence
{
    public string name { get; set; } = string.Empty;
    public int nextId { get; set; }
}
```

FILE: GetAccountByUsername.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Shop;

public static class GetAccountByUsernameQuery
{
    private const string Sql = """
        SELECT
            SIGNON.USERNAME AS username,
            ACCOUNT.EMAIL AS email,
            ACCOUNT.FIRSTNAME AS firstName,
            ACCOUNT.LASTNAME AS lastName,
            ACCOUNT.STATUS AS status,
            ACCOUNT.ADDR1 AS address1,
            ACCOUNT.ADDR2 AS address2,
            ACCOUNT.CITY AS city,
            ACCOUNT.STATE AS state,
            ACCOUNT.ZIP AS zip,
            ACCOUNT.COUNTRY AS country,
            ACCOUNT.PHONE AS phone,
            PROFILE.LANGPREF AS languagePreference,
            PROFILE.FAVCATEGORY AS favouriteCategoryId,
            PROFILE.MYLISTOPT AS listOption,
            PROFILE.BANNEROPT AS bannerOption,
            BANNERDATA.BANNERNAME AS bannerName
        FROM [{{schema}}].[account] ACCOUNT
        INNER JOIN [{{schema}}].[signon] SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
        INNER JOIN [{{schema}}].[profile] PROFILE ON PROFILE.USERID = ACCOUNT.USERID
        INNER JOIN [{{schema}}].[bannerdata] BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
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
using System.Data;
using Dapper;

namespace Shop;

public static class GetAccountByUsernameAndPasswordQuery
{
    private const string Sql = """
        SELECT
            SIGNON.USERNAME AS username,
            ACCOUNT.EMAIL AS email,
            ACCOUNT.FIRSTNAME AS firstName,
            ACCOUNT.LASTNAME AS lastName,
            ACCOUNT.STATUS AS status,
            ACCOUNT.ADDR1 AS address1,
            ACCOUNT.ADDR2 AS address2,
            ACCOUNT.CITY AS city,
            ACCOUNT.STATE AS state,
            ACCOUNT.ZIP AS zip,
            ACCOUNT.COUNTRY AS country,
            ACCOUNT.PHONE AS phone,
            PROFILE.LANGPREF AS languagePreference,
            PROFILE.FAVCATEGORY AS favouriteCategoryId,
            PROFILE.MYLISTOPT AS listOption,
            PROFILE.BANNEROPT AS bannerOption,
            BANNERDATA.BANNERNAME AS bannerName
        FROM [{{schema}}].[account] ACCOUNT
        INNER JOIN [{{schema}}].[signon] SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
        INNER JOIN [{{schema}}].[profile] PROFILE ON PROFILE.USERID = ACCOUNT.USERID
        INNER JOIN [{{schema}}].[bannerdata] BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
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
using System.Data;
using Dapper;

namespace Shop;

public static class GetCategoryQuery
{
    private const string Sql = """
        SELECT
            CATID AS categoryId,
            NAME AS name,
            DESCN AS description
        FROM [{{schema}}].[category]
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
using System.Data;
using Dapper;

namespace Shop;

public static class GetCategoryListQuery
{
    private const string Sql = """
        SELECT
            CATID AS categoryId,
            NAME AS name,
            DESCN AS description
        FROM [{{schema}}].[category]
        """;

    public static List<Category> GetCategoryList(IDbConnection connection)
    {
        return connection.Query<Category>(Sql, new { }).ToList();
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
        FROM [{{schema}}].[item] I
        INNER JOIN [{{schema}}].[product] P ON P.PRODUCTID = I.PRODUCTID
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
using System.Data;
using Dapper;

namespace Shop;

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
        FROM [{{schema}}].[item] I
        INNER JOIN [{{schema}}].[inventory] V ON I.ITEMID = V.ITEMID
        INNER JOIN [{{schema}}].[product] P ON P.PRODUCTID = I.PRODUCTID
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
using System.Data;
using Dapper;

namespace Shop;

public static class GetInventoryQuantityQuery
{
    private const string Sql = """
        SELECT QTY AS [value]
        FROM [{{schema}}].[inventory]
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
using System.Data;
using Dapper;

namespace Shop;

public static class GetLineItemsByOrderIdQuery
{
    private const string Sql = """
        SELECT
            ORDERID AS orderId,
            LINENUM AS lineNumber,
            ITEMID AS itemId,
            QUANTITY AS quantity,
            UNITPRICE AS unitPrice
        FROM [{{schema}}].[lineitem]
        WHERE ORDERID = @orderId
        """;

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

namespace Shop;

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
        FROM [{{schema}}].[orders] ORDERS
        INNER JOIN [{{schema}}].[orderstatus] ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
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
using System.Data;
using Dapper;

namespace Shop;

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
        FROM [{{schema}}].[orders] ORDERS
        INNER JOIN [{{schema}}].[orderstatus] ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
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
using System.Data;
using Dapper;

namespace Shop;

public static class GetProductQuery
{
    private const string Sql = """
        SELECT
            PRODUCTID AS productId,
            NAME AS name,
            DESCN AS description,
            CATEGORY AS categoryId
        FROM [{{schema}}].[product]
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
using System.Data;
using Dapper;

namespace Shop;

public static class GetProductListByCategoryQuery
{
    private const string Sql = """
        SELECT
            PRODUCTID AS productId,
            NAME AS name,
            DESCN AS description,
            CATEGORY AS categoryId
        FROM [{{schema}}].[product]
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
using System.Data;
using Dapper;

namespace Shop;

public static class SearchProductListQuery
{
    private const string Sql = """
        SELECT
            PRODUCTID AS productId,
            NAME AS name,
            DESCN AS description,
            CATEGORY AS categoryId
        FROM [{{schema}}].[product]
        WHERE LOWER(name) LIKE @keywords
        """;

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

namespace Shop;

public static class GetSequenceQuery
{
    private const string Sql = """
        SELECT name AS name, nextid AS nextId
        FROM [{{schema}}].[sequence]
        WHERE NAME = @name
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
  "model": "Claude (Anthropic large language model); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The {{schema}} placeholder is written inside square brackets in every table reference, and every table name is bracketed; the column names are those of the tables, and every selected column is aliased to the property or field name the task lists.",
    "Property names are kept as the Java property names (camelCase), as rule 5 asks; the Java field password of Account is not read by any query and is therefore not a property.",
    "Column types decide the property types: NOT NULL varchar columns are string, nullable varchar columns are string?, decimal(10,2) is decimal or decimal?, the SQL date column is DateTime, and int columns are int or int? by nullability.",
    "Account.listOption and Account.bannerOption are int? because PROFILE.MYLISTOPT and PROFILE.BANNEROPT are nullable int columns; the Java source types them as boolean, so the values are 0/1/NULL and not true/false, which differs from MyBatis's boolean mapping. Item.supplierId is int? for the nullable SUPPLIER column, where Java has int.",
    "The Java setters of Category.categoryId, Item.itemId and Product.productId call trim(); the translated properties keep that behaviour in their setters, so Dapper produces the same trimmed values.",
    "Item and LineItem carry no product or item object: the requested field lists contain no product columns, so the nested product mapping of the source is not reproduced. The joins to PRODUCT are kept, so the same rows are selected.",
    "GetItemListByProduct does not read quantity, so Item.quantity is 0 in those rows, as it is when MyBatis does not set it.",
    "Order.lineItems is not filled: the source has no collection mapping for it, and no query reads line items into an order.",
    "Strings are sent by Dapper as nvarchar parameters; under the collation SQL_Latin1_General_CP1_CI_AS the comparisons give the same rows, though the conversion may prevent index seeks on varchar columns.",
    "The MyBatis cache element of each mapper is not reproduced; every query runs against the database.",
    "The ORDER BY of GetOrdersByUsername is kept as ORDER BY ORDERS.ORDERDATE with no tie-breaker; orders with the same date, or several ORDERSTATUS rows per order, can come back in a different order than the source.",
    "GetSequence is translated although the task does not list it, because the input has it; its parameter is name, the only SQL parameter, in place of the Java Sequence object.",
    "The insert and update methods (insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, insertLineItem, insertOrder, insertOrderStatus, updateSequence, updateInventoryQuantity, and the other updates) have no SQL in the input and are not translated; the Java mapper interfaces are replaced by the query files.",
    "GetInventoryQuantity returns List<dynamic> with the column alias [value]; the Java source returns an int per row, and the dynamic row exposes it as value.",
    "The Java date type LocalDateTime of Order.orderDate is replaced by DateTime, the type SqlClient returns for the SQL date column.",
    "GetOrder returns List<Order> because the task asks every query to read every row, although the Java source returns one Order.",
    "The query files are not compiled or run here; the code is written from the rules and the source alone."
  ]
}
```