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
        set => _categoryId = JavaTrim(value);
    }

    public string? name { get; set; }

    public string? description { get; set; }

    private static string? JavaTrim(string? value)
    {
        if (value is null)
        {
            return null;
        }

        int start = 0;
        int end = value.Length;
        while (start < end && value[start] <= ' ')
        {
            start++;
        }

        while (end > start && value[end - 1] <= ' ')
        {
            end--;
        }

        return value.Substring(start, end - start);
    }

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
        set => _itemId = JavaTrim(value);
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

    private static string? JavaTrim(string? value)
    {
        if (value is null)
        {
            return null;
        }

        int start = 0;
        int end = value.Length;
        while (start < end && value[start] <= ' ')
        {
            start++;
        }

        while (end > start && value[end - 1] <= ' ')
        {
            end--;
        }

        return value.Substring(start, end - start);
    }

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

    public decimal? total { get; }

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

    public List<LineItem>? lineItems { get; set; } = new List<LineItem>();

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
        set => _productId = JavaTrim(value);
    }

    public string? categoryId { get; set; }

    public string? name { get; set; }

    public string? description { get; set; }

    private static string? JavaTrim(string? value)
    {
        if (value is null)
        {
            return null;
        }

        int start = 0;
        int end = value.Length;
        while (start < end && value[start] <= ' ')
        {
            start++;
        }

        while (end > start && value[end - 1] <= ' ')
        {
            end--;
        }

        return value.Substring(start, end - start);
    }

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

FILE: GetAccountByUsernameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameQuery
{
    public static List<Account> GetAccountByUsername(IDbConnection connection, string username)
    {
        const string sql = """
            SELECT SIGNON.USERNAME, ACCOUNT.EMAIL, ACCOUNT.FIRSTNAME, ACCOUNT.LASTNAME, ACCOUNT.STATUS, ACCOUNT.ADDR1 AS address1, ACCOUNT.ADDR2 AS address2, ACCOUNT.CITY, ACCOUNT.STATE, ACCOUNT.ZIP, ACCOUNT.COUNTRY, ACCOUNT.PHONE, PROFILE.LANGPREF AS languagePreference, PROFILE.FAVCATEGORY AS favouriteCategoryId, CAST(CASE WHEN PROFILE.MYLISTOPT <> 0 THEN 1 ELSE 0 END AS bit) AS listOption, CAST(CASE WHEN PROFILE.BANNEROPT <> 0 THEN 1 ELSE 0 END AS bit) AS bannerOption, BANNERDATA.BANNERNAME
            FROM {{schema}}.ACCOUNT AS ACCOUNT
            INNER JOIN {{schema}}.SIGNON SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
            INNER JOIN {{schema}}.PROFILE PROFILE ON PROFILE.USERID = ACCOUNT.USERID
            INNER JOIN {{schema}}.BANNERDATA BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
            WHERE ACCOUNT.USERID = @username
            """;
        return connection.Query<Account>(sql, new { username }).ToList();
    }
}
```

FILE: GetAccountByUsernameAndPasswordQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static List<Account> GetAccountByUsernameAndPassword(IDbConnection connection, string username, string password)
    {
        const string sql = """
            SELECT SIGNON.USERNAME, ACCOUNT.EMAIL, ACCOUNT.FIRSTNAME, ACCOUNT.LASTNAME, ACCOUNT.STATUS, ACCOUNT.ADDR1 AS address1, ACCOUNT.ADDR2 AS address2, ACCOUNT.CITY, ACCOUNT.STATE, ACCOUNT.ZIP, ACCOUNT.COUNTRY, ACCOUNT.PHONE, PROFILE.LANGPREF AS languagePreference, PROFILE.FAVCATEGORY AS favouriteCategoryId, CAST(CASE WHEN PROFILE.MYLISTOPT <> 0 THEN 1 ELSE 0 END AS bit) AS listOption, CAST(CASE WHEN PROFILE.BANNEROPT <> 0 THEN 1 ELSE 0 END AS bit) AS bannerOption, BANNERDATA.BANNERNAME
            FROM {{schema}}.ACCOUNT AS ACCOUNT
            INNER JOIN {{schema}}.SIGNON SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
            INNER JOIN {{schema}}.PROFILE PROFILE ON PROFILE.USERID = ACCOUNT.USERID
            INNER JOIN {{schema}}.BANNERDATA BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
            WHERE ACCOUNT.USERID = @username AND SIGNON.PASSWORD = @password
            """;
        return connection.Query<Account>(sql, new { username, password }).ToList();
    }
}
```

FILE: GetCategoryQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    public static List<Category> GetCategory(IDbConnection connection, string categoryId)
    {
        const string sql = """
            SELECT CATEGORY.CATID AS categoryId, CATEGORY.NAME, CATEGORY.DESCN AS description
            FROM {{schema}}.CATEGORY AS CATEGORY
            WHERE CATEGORY.CATID = @categoryId
            """;
        return connection.Query<Category>(sql, new { categoryId }).ToList();
    }
}
```

FILE: GetCategoryListQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryListQuery
{
    public static List<Category> GetCategoryList(IDbConnection connection)
    {
        const string sql = """
            SELECT CATEGORY.CATID AS categoryId, CATEGORY.NAME, CATEGORY.DESCN AS description
            FROM {{schema}}.CATEGORY AS CATEGORY
            """;
        return connection.Query<Category>(sql).ToList();
    }
}
```

FILE: GetItemListByProductQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    public static List<Item> GetItemListByProduct(IDbConnection connection, string productId)
    {
        const string sql = """
            SELECT I.ITEMID, I.LISTPRICE, I.UNITCOST, SUPPLIER AS supplierId, I.STATUS, ATTR1 AS attribute1, ATTR2 AS attribute2, ATTR3 AS attribute3, ATTR4 AS attribute4, ATTR5 AS attribute5, I.PRODUCTID AS productId, P.NAME AS name, P.DESCN AS description, P.CATEGORY AS categoryId
            FROM {{schema}}.ITEM AS I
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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    public static List<Item> GetItem(IDbConnection connection, string itemId)
    {
        const string sql = """
            SELECT I.ITEMID, LISTPRICE, UNITCOST, SUPPLIER AS supplierId, STATUS, ATTR1 AS attribute1, ATTR2 AS attribute2, ATTR3 AS attribute3, ATTR4 AS attribute4, ATTR5 AS attribute5, QTY AS quantity, I.PRODUCTID AS productId, P.NAME AS name, P.DESCN AS description, P.CATEGORY AS categoryId
            FROM {{schema}}.ITEM AS I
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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    public static List<dynamic> GetInventoryQuantity(IDbConnection connection, string itemId)
    {
        const string sql = """
            SELECT INVENTORY.QTY AS value
            FROM {{schema}}.INVENTORY AS INVENTORY
            WHERE INVENTORY.ITEMID = @itemId
            """;
        return connection.Query(sql, new { itemId }).ToList();
    }
}
```

FILE: GetLineItemsByOrderIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
    public static List<LineItem> GetLineItemsByOrderId(IDbConnection connection, int orderId)
    {
        const string sql = """
            SELECT LINEITEM.ORDERID, LINEITEM.LINENUM AS lineNumber, LINEITEM.ITEMID, LINEITEM.QUANTITY, LINEITEM.UNITPRICE
            FROM {{schema}}.LINEITEM AS LINEITEM
            WHERE LINEITEM.ORDERID = @orderId
            """;
        return connection.Query<LineItem>(sql, new { orderId }).ToList();
    }
}
```

FILE: GetOrderQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    public static List<Order> GetOrder(IDbConnection connection, int orderId)
    {
        const string sql = """
            SELECT BILLADDR1 AS billAddress1, BILLADDR2 AS billAddress2, BILLCITY, BILLCOUNTRY, BILLSTATE, BILLTOFIRSTNAME, BILLTOLASTNAME, BILLZIP, SHIPADDR1 AS shipAddress1, SHIPADDR2 AS shipAddress2, SHIPCITY, SHIPCOUNTRY, SHIPSTATE, SHIPTOFIRSTNAME, SHIPTOLASTNAME, SHIPZIP, CARDTYPE, COURIER, CREDITCARD, EXPRDATE AS expiryDate, LOCALE, ORDERDATE, ORDERS.ORDERID, TOTALPRICE, USERID AS username, STATUS
            FROM {{schema}}.ORDERS AS ORDERS
            INNER JOIN {{schema}}.ORDERSTATUS ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
            WHERE ORDERS.ORDERID = @orderId
            """;
        return connection.Query<Order>(sql, new { orderId }).ToList();
    }
}
```

FILE: GetOrdersByUsernameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    public static List<Order> GetOrdersByUsername(IDbConnection connection, string username)
    {
        const string sql = """
            SELECT BILLADDR1 AS billAddress1, BILLADDR2 AS billAddress2, BILLCITY, BILLCOUNTRY, BILLSTATE, BILLTOFIRSTNAME, BILLTOLASTNAME, BILLZIP, SHIPADDR1 AS shipAddress1, SHIPADDR2 AS shipAddress2, SHIPCITY, SHIPCOUNTRY, SHIPSTATE, SHIPTOFIRSTNAME, SHIPTOLASTNAME, SHIPZIP, CARDTYPE, COURIER, CREDITCARD, EXPRDATE AS expiryDate, LOCALE, ORDERDATE, ORDERS.ORDERID, TOTALPRICE, USERID AS username, STATUS
            FROM {{schema}}.ORDERS AS ORDERS
            INNER JOIN {{schema}}.ORDERSTATUS ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
            WHERE ORDERS.USERID = @username
            ORDER BY ORDERDATE ASC
            """;
        return connection.Query<Order>(sql, new { username }).ToList();
    }
}
```

FILE: GetProductQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
    public static List<Product> GetProduct(IDbConnection connection, string productId)
    {
        const string sql = """
            SELECT PRODUCT.PRODUCTID, PRODUCT.NAME, PRODUCT.DESCN AS description, PRODUCT.CATEGORY AS categoryId
            FROM {{schema}}.PRODUCT AS PRODUCT
            WHERE PRODUCT.PRODUCTID = @productId
            """;
        return connection.Query<Product>(sql, new { productId }).ToList();
    }
}
```

FILE: GetProductListByCategoryQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
    public static List<Product> GetProductListByCategory(IDbConnection connection, string categoryId)
    {
        const string sql = """
            SELECT PRODUCT.PRODUCTID, PRODUCT.NAME, PRODUCT.DESCN AS description, PRODUCT.CATEGORY AS categoryId
            FROM {{schema}}.PRODUCT AS PRODUCT
            WHERE PRODUCT.CATEGORY = @categoryId
            """;
        return connection.Query<Product>(sql, new { categoryId }).ToList();
    }
}
```

FILE: SearchProductListQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
    public static List<Product> SearchProductList(IDbConnection connection, string keywords)
    {
        const string sql = """
            SELECT PRODUCT.PRODUCTID, PRODUCT.NAME, PRODUCT.DESCN AS description, PRODUCT.CATEGORY AS categoryId
            FROM {{schema}}.PRODUCT AS PRODUCT
            WHERE LOWER(PRODUCT.name) LIKE @keywords
            """;
        return connection.Query<Product>(sql, new { keywords }).ToList();
    }
}
```

FILE: GetSequenceQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    public static List<Sequence> GetSequence(IDbConnection connection, string name)
    {
        const string sql = """
            SELECT SEQUENCE.name, SEQUENCE.nextid
            FROM {{schema}}.SEQUENCE AS SEQUENCE
            WHERE SEQUENCE.NAME = @name
            """;
        return connection.Query<Sequence>(sql, new { name }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface that carries the user's email address; it was ignored and not used.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, model name); it was ignored apart from naming the model in this report."
  ],
  "assumptions": [
    "Nothing was compiled or run for this answer; the corrections come from reading the input, the program's translation and its records. The rows were not compared with the rows of the source queries.",
    "All entity queries (GetAccountByUsername, GetAccountByUsernameAndPassword, GetCategory, GetCategoryList, GetItemListByProduct, GetItem, GetLineItemsByOrderId, GetOrder, GetOrdersByUsername, GetProduct, GetProductListByCategory, SearchProductList, GetSequence): the program dropped resultType and returned List<dynamic>; the task says these queries return whole entities, so each now returns a List of its entity class through connection.Query<T>. Dapper matches column names to properties without regard to case (USERNAME -> username, FIRSTNAME -> firstName, nextid -> nextId), so the select lists keep the source names and aliases.",
    "GetInventoryQuantity: left as the program wrote it, a List<dynamic> whose rows carry the column 'value', as the task describes for this projection.",
    "GetAccountByUsername and GetAccountByUsernameAndPassword: PROFILE.MYLISTOPT and PROFILE.BANNEROPT are int columns read into the boolean properties listOption and bannerOption. MyBatis reads them with getBoolean (non-zero is true, NULL leaves false). Dapper's int-to-bool conversion is only reliable for 0 and 1, so the SQL now converts with CAST(CASE WHEN col <> 0 THEN 1 ELSE 0 END AS bit), which gives the same values including for NULL.",
    "GetItemListByProduct and GetItem: the source aliases \"product.productId\", \"product.name\", \"product.description\" and \"product.categoryId\" fill the nested Item.product. The program's record says nothing was nested. Both queries now use Dapper multi-mapping (Query<Item, Product, Item> with splitOn \"productId\"); the product columns were moved to the end of the select list and renamed productId, name, description, categoryId for that. The joins and filters are unchanged, so the rows are the same.",
    "Item.itemId, Product.productId and Category.categoryId: the Java setters call trim(), which MyBatis invokes when it maps a row. The program dropped this without a record. The three properties now trim in their setters with Java's rule (leading and trailing characters up to U+0020), so identifiers with surrounding blanks come back as in the source.",
    "Order.lineItems: the initializer the program dropped (new ArrayList<>()) is restored as new List<LineItem>(), so a mapped Order carries an empty list as in the source. The caller does not read this property.",
    "GetOrdersByUsername: the source orders by ORDERDATE only, a date column, and the join with ORDERSTATUS can give several rows per order. Rows with the same ORDERDATE have no defined order in the source either. No tie-breaker was added, so that the statement stays the source statement and gets the same plan; the order among ties is not guaranteed.",
    "String parameters are passed as plain .NET strings (nvarchar), which matches the Microsoft JDBC driver's default of sending strings as Unicode; comparisons with the varchar columns therefore behave as in the source.",
    "GetSequence: the task's list of called queries does not name it, but the input holds it, so it is translated. The Java method takes a Sequence object and the statement reads #{name} from it; the method keeps the program's choice of one parameter 'string name', the name the statement uses. The input does not say how a caller would pass it.",
    "The program's fourteen SqlQuery .sql files are left out: the task allows only the roles CSharpEntity and CSharpQuery and nothing else, and each SQL text stands in its query file.",
    "The namespace org.mybatis.jpetstore.domain is the Java package of the entity classes, kept as the program wrote it for entities and query classes alike.",
    "<cache /> in every mapper XML has no counterpart in Dapper and is dropped; it governs how results are kept, not which rows are returned.",
    "The mapper interfaces declare insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, updateInventoryQuantity, insertLineItem, insertOrder, insertOrderStatus and updateSequence, but the input XML holds no statement for any of them. The input does not hold what these queries need, so they are not translated.",
    "The Java-only members (serialVersionUID, toString, the LineItem(int, CartItem) constructor, Order.initOrder, addLineItem, getFormattedOrderDate, the Sequence(String, int) constructor) are not carried over; Cart and CartItem are not in the input. LineItem.total stays a read-only property that is always null, which matches the source for getLineItemsByOrderId, where no item is set.",
    "Order.orderDate stays DateTime?: the column is a date, which MyBatis reads as a LocalDateTime at midnight and SqlClient as a DateTime at midnight."
  ]
}
```