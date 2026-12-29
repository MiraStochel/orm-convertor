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
    // The characters java.lang.String.trim() removes: U+0000 to U+0020.
    private static readonly char[] TrimChars = Enumerable.Range(0, 33).Select(i => (char)i).ToArray();

    public string? categoryId { get; set => field = value?.Trim(TrimChars); }
    public string? name { get; set; }
    public string? description { get; set; }
}
```

FILE: Item.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Item
{
    // The characters java.lang.String.trim() removes: U+0000 to U+0020.
    private static readonly char[] TrimChars = Enumerable.Range(0, 33).Select(i => (char)i).ToArray();

    public string? itemId { get; set => field = value?.Trim(TrimChars); }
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

    public int quantity
    {
        get;
        set
        {
            field = value;
            CalculateTotal();
        }
    }

    public string? itemId { get; set; }
    public decimal? unitPrice { get; set; }

    public Item? item
    {
        get;
        set
        {
            field = value;
            CalculateTotal();
        }
    }

    public decimal? total { get; private set; }

    private void CalculateTotal()
    {
        total = item?.listPrice * quantity;
    }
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
    public List<LineItem> lineItems { get; set; } = new();
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Product
{
    // The characters java.lang.String.trim() removes: U+0000 to U+0020.
    private static readonly char[] TrimChars = Enumerable.Range(0, 33).Select(i => (char)i).ToArray();

    public string? productId { get; set => field = value?.Trim(TrimChars); }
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
              BANNERDATA.BANNERNAME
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
using System.Data;
using Dapper;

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
          BANNERDATA.BANNERNAME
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
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    private const string Sql = """
        SELECT
          CATID AS categoryId,
          NAME,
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
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryListQuery
{
    private const string Sql = """
        SELECT
          CATID AS categoryId,
          NAME,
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
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    // The columns from productId on belong to the nested Product.
    private const string Sql = """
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

    public static List<Item> GetItemListByProduct(IDbConnection connection, string productId)
    {
        return connection.Query<Item, Product, Item>(
            Sql,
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

FILE: GetItem.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    // The columns from productId on belong to the nested Product.
    private const string Sql = """
        select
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
        from {{schema}}.ITEM I
        inner join {{schema}}.INVENTORY V on I.ITEMID = V.ITEMID
        inner join {{schema}}.PRODUCT P on P.PRODUCTID = I.PRODUCTID
        where I.ITEMID = @itemId
        """;

    public static List<Item> GetItem(IDbConnection connection, string itemId)
    {
        return connection.Query<Item, Product, Item>(
            Sql,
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

FILE: GetInventoryQuantity.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    private const string Sql = """
        SELECT QTY AS value
        FROM {{schema}}.INVENTORY
        WHERE ITEMID = @itemId
        """;

    public static List<dynamic> GetInventoryQuantity(IDbConnection connection, string itemId)
    {
        return connection.Query<dynamic>(Sql, new { itemId }).ToList();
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
    private const string Sql = """
        SELECT
          ORDERID,
          LINENUM AS lineNumber,
          ITEMID,
          QUANTITY,
          UNITPRICE
        FROM {{schema}}.LINEITEM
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

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    private const string Sql = """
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

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    private const string Sql = """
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
    private const string Sql = """
        SELECT
          PRODUCTID,
          NAME,
          DESCN as description,
          CATEGORY as categoryId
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
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
    private const string Sql = """
        SELECT
          PRODUCTID,
          NAME,
          DESCN as description,
          CATEGORY as categoryId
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
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
    private const string Sql = """
        select
          PRODUCTID,
          NAME,
          DESCN as description,
          CATEGORY as categoryId
        from {{schema}}.PRODUCT
        WHERE lower(name) like @keywords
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

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    private const string Sql = """
        SELECT name, nextid
        FROM {{schema}}.SEQUENCE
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system prompt (agent identity, a note on time estimates, model name, current date); it was not used for the translation, except the model name for this report.",
    "The interface supplied environment information (working directory, platform, shell, OS version); ignored.",
    "The interface supplied the user's e-mail address as automatic context; ignored."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on reading the input and on knowledge of MyBatis, Dapper and SQL Server.",
    "The property names keep the exact camelCase spelling of the Java properties; Dapper matches the upper-case column names to them without regard to case.",
    "All files use the namespace of the Java entities, org.mybatis.jpetstore.domain. Each query class is named after its method with the suffix Query, because a C# class cannot contain a method of its own name.",
    "The Java setters of Category.categoryId, Item.itemId and Product.productId trim their value, and MyBatis calls those setters. The C# setters do the same and remove exactly the characters String.trim() removes (U+0000 to U+0020). Product.categoryId and LineItem.itemId are not trimmed in the source and are not trimmed here.",
    "Java reference types became nullable C# types (string?, decimal?, DateTime?), so a NULL column stays null. The Java primitives int and boolean became int and bool; a NULL column leaves them at 0 or false in MyBatis and in Dapper alike.",
    "PROFILE.MYLISTOPT and PROFILE.BANNEROPT are assumed to be integer or bit columns; Dapper converts a non-zero value to true, as the JDBC driver does.",
    "GetItem and GetItemListByProduct fill the nested Item.product, as the aliases product.productId etc. do in MyBatis. They use Dapper multi-mapping with splitOn productId, so the product columns were moved to the end of the select list and their aliases lost the prefix product. The rows and the other columns are unchanged.",
    "GetSequence is not in the list of called queries but is in the input, so it was translated too. Its source parameter is a Sequence object of which only the property name is used; the method takes that value as string name.",
    "The insert and update methods of the mapper interfaces have no SQL statement in the supplied XML files, so there was nothing to translate for them.",
    "Every method returns a list, also where the Java mapper method returns a single object; the exception MyBatis raises for more than one row is not reproduced.",
    "GetOrdersByUsername keeps ORDER BY ORDERDATE without a tie-breaker, as in the source; the order of rows with an equal date is therefore as undefined as in the source.",
    "The MyBatis second-level cache (<cache />) has no counterpart in Dapper and was dropped; it does not change the rows of a single query.",
    "Members without a role in data access were left out: serialVersionUID, toString, the additional constructors, Order.initOrder, Order.addLineItem and Order.getFormattedOrderDate. Some of them need the classes Cart and CartItem, which are not in the input. LineItem.total is kept, with a private setter, and is computed when item or quantity is set, as in Java."
  ]
}
```