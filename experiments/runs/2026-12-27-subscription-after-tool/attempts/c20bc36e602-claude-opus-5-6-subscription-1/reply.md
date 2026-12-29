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
    public string? categoryId { get; set => field = value?.Trim(' ', '\t', '\r', '\n'); }

    public string? name { get; set; }

    public string? description { get; set; }

}
```

FILE: Item.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Item
{
    public string? itemId { get; set => field = value?.Trim(' ', '\t', '\r', '\n'); }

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
    public string? productId { get; set => field = value?.Trim(' ', '\t', '\r', '\n'); }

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
    return connection.Query<Account>(
        """
        SELECT SIGNON.USERNAME, ACCOUNT.EMAIL, ACCOUNT.FIRSTNAME, ACCOUNT.LASTNAME, ACCOUNT.STATUS, ACCOUNT.ADDR1 AS address1, ACCOUNT.ADDR2 AS address2, ACCOUNT.CITY, ACCOUNT.STATE, ACCOUNT.ZIP, ACCOUNT.COUNTRY, ACCOUNT.PHONE, PROFILE.LANGPREF AS languagePreference, PROFILE.FAVCATEGORY AS favouriteCategoryId, PROFILE.MYLISTOPT AS listOption, PROFILE.BANNEROPT AS bannerOption, BANNERDATA.BANNERNAME
        FROM {{schema}}.ACCOUNT AS ACCOUNT
        INNER JOIN {{schema}}.SIGNON SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
        INNER JOIN {{schema}}.PROFILE PROFILE ON PROFILE.USERID = ACCOUNT.USERID
        INNER JOIN {{schema}}.BANNERDATA BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
        WHERE ACCOUNT.USERID = @username
        """, new { username }).ToList();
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
    return connection.Query<Account>(
        """
        SELECT SIGNON.USERNAME, ACCOUNT.EMAIL, ACCOUNT.FIRSTNAME, ACCOUNT.LASTNAME, ACCOUNT.STATUS, ACCOUNT.ADDR1 AS address1, ACCOUNT.ADDR2 AS address2, ACCOUNT.CITY, ACCOUNT.STATE, ACCOUNT.ZIP, ACCOUNT.COUNTRY, ACCOUNT.PHONE, PROFILE.LANGPREF AS languagePreference, PROFILE.FAVCATEGORY AS favouriteCategoryId, PROFILE.MYLISTOPT AS listOption, PROFILE.BANNEROPT AS bannerOption, BANNERDATA.BANNERNAME
        FROM {{schema}}.ACCOUNT AS ACCOUNT
        INNER JOIN {{schema}}.SIGNON SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
        INNER JOIN {{schema}}.PROFILE PROFILE ON PROFILE.USERID = ACCOUNT.USERID
        INNER JOIN {{schema}}.BANNERDATA BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
        WHERE ACCOUNT.USERID = @username AND SIGNON.PASSWORD = @password
        """, new { username, password }).ToList();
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
    return connection.Query<Category>(
        """
        SELECT CATEGORY.CATID AS categoryId, CATEGORY.NAME, CATEGORY.DESCN AS description
        FROM {{schema}}.CATEGORY AS CATEGORY
        WHERE CATEGORY.CATID = @categoryId
        """, new { categoryId }).ToList();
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
    return connection.Query<Category>(
        """
        SELECT CATEGORY.CATID AS categoryId, CATEGORY.NAME, CATEGORY.DESCN AS description
        FROM {{schema}}.CATEGORY AS CATEGORY
        """).ToList();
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
    return connection.Query<Item, Product, Item>(
        """
        SELECT I.ITEMID, I.LISTPRICE, I.UNITCOST, I.SUPPLIER AS supplierId, I.STATUS, I.ATTR1 AS attribute1, I.ATTR2 AS attribute2, I.ATTR3 AS attribute3, I.ATTR4 AS attribute4, I.ATTR5 AS attribute5, I.PRODUCTID AS productId, P.NAME AS name, P.DESCN AS description, P.CATEGORY AS categoryId
        FROM {{schema}}.ITEM AS I
        INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
        WHERE I.PRODUCTID = @productId
        """,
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
    return connection.Query<Item, Product, Item>(
        """
        SELECT I.ITEMID, I.LISTPRICE, I.UNITCOST, I.SUPPLIER AS supplierId, I.STATUS, I.ATTR1 AS attribute1, I.ATTR2 AS attribute2, I.ATTR3 AS attribute3, I.ATTR4 AS attribute4, I.ATTR5 AS attribute5, V.QTY AS quantity, I.PRODUCTID AS productId, P.NAME AS name, P.DESCN AS description, P.CATEGORY AS categoryId
        FROM {{schema}}.ITEM AS I
        INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID
        INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
        WHERE I.ITEMID = @itemId
        """,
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
    return connection.Query(
        """
        SELECT INVENTORY.QTY AS value
        FROM {{schema}}.INVENTORY AS INVENTORY
        WHERE INVENTORY.ITEMID = @itemId
        """, new { itemId }).ToList();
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
    return connection.Query<LineItem>(
        """
        SELECT LINEITEM.ORDERID, LINEITEM.LINENUM AS lineNumber, LINEITEM.ITEMID, LINEITEM.QUANTITY, LINEITEM.UNITPRICE
        FROM {{schema}}.LINEITEM AS LINEITEM
        WHERE LINEITEM.ORDERID = @orderId
        """, new { orderId }).ToList();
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
    return connection.Query<Order>(
        """
        SELECT BILLADDR1 AS billAddress1, BILLADDR2 AS billAddress2, BILLCITY, BILLCOUNTRY, BILLSTATE, BILLTOFIRSTNAME, BILLTOLASTNAME, BILLZIP, SHIPADDR1 AS shipAddress1, SHIPADDR2 AS shipAddress2, SHIPCITY, SHIPCOUNTRY, SHIPSTATE, SHIPTOFIRSTNAME, SHIPTOLASTNAME, SHIPZIP, CARDTYPE, COURIER, CREDITCARD, EXPRDATE AS expiryDate, LOCALE, ORDERDATE, ORDERS.ORDERID, TOTALPRICE, USERID AS username, STATUS
        FROM {{schema}}.ORDERS AS ORDERS
        INNER JOIN {{schema}}.ORDERSTATUS ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
        WHERE ORDERS.ORDERID = @orderId
        """, new { orderId }).ToList();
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
    return connection.Query<Order>(
        """
        SELECT BILLADDR1 AS billAddress1, BILLADDR2 AS billAddress2, BILLCITY, BILLCOUNTRY, BILLSTATE, BILLTOFIRSTNAME, BILLTOLASTNAME, BILLZIP, SHIPADDR1 AS shipAddress1, SHIPADDR2 AS shipAddress2, SHIPCITY, SHIPCOUNTRY, SHIPSTATE, SHIPTOFIRSTNAME, SHIPTOLASTNAME, SHIPZIP, CARDTYPE, COURIER, CREDITCARD, EXPRDATE AS expiryDate, LOCALE, ORDERDATE, ORDERS.ORDERID, TOTALPRICE, USERID AS username, STATUS
        FROM {{schema}}.ORDERS AS ORDERS
        INNER JOIN {{schema}}.ORDERSTATUS ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
        WHERE ORDERS.USERID = @username
        ORDER BY ORDERDATE ASC
        """, new { username }).ToList();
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
    return connection.Query<Product>(
        """
        SELECT PRODUCT.PRODUCTID, PRODUCT.NAME, PRODUCT.DESCN AS description, PRODUCT.CATEGORY AS categoryId
        FROM {{schema}}.PRODUCT AS PRODUCT
        WHERE PRODUCT.PRODUCTID = @productId
        """, new { productId }).ToList();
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
    return connection.Query<Product>(
        """
        SELECT PRODUCT.PRODUCTID, PRODUCT.NAME, PRODUCT.DESCN AS description, PRODUCT.CATEGORY AS categoryId
        FROM {{schema}}.PRODUCT AS PRODUCT
        WHERE PRODUCT.CATEGORY = @categoryId
        """, new { categoryId }).ToList();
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
    return connection.Query<Product>(
        """
        SELECT PRODUCT.PRODUCTID, PRODUCT.NAME, PRODUCT.DESCN AS description, PRODUCT.CATEGORY AS categoryId
        FROM {{schema}}.PRODUCT AS PRODUCT
        WHERE LOWER(PRODUCT.name) LIKE @keywords
        """, new { keywords }).ToList();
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
    return connection.Query<Sequence>(
        """
        SELECT SEQUENCE.name, SEQUENCE.nextid
        FROM {{schema}}.SEQUENCE AS SEQUENCE
        WHERE SEQUENCE.NAME = @name
        """, new { name }).ToList();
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
    "The interface supplied the user's email address in a system reminder; it was ignored.",
    "The interface supplied a description of the environment (working directory, platform, shell, model name, current date) and general agent instructions; only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run for this answer; the corrections rest on reading the input, the program's translation and its records.",
    "Every query whose source states an entity as resultType (all except getInventoryQuantity) now returns a list of that entity class instead of List<dynamic>. Dapper matches column names to properties without regard to case, as MyBatis does, so unaliased columns such as FIRSTNAME fill firstName.",
    "GetInventoryQuantity stays a List<dynamic> with the column 'value', because the caller reads it as a projection; the source returns an int.",
    "GetItemListByProduct and GetItem: the MyBatis aliases \"product.*\" fill the nested property Item.product. This is done with Dapper multi-mapping split on productId, so the product columns were moved to the end of the select list and renamed to the properties of Product. Tables, joins and conditions are unchanged.",
    "The Java setters of Category.categoryId, Item.itemId and Product.productId trim their value, and MyBatis calls these setters. The C# setters therefore trim spaces, tabs, carriage returns and line feeds; the other control characters that Java's trim() also removes are assumed not to occur in the data.",
    "A NULL in profile.mylistopt, profile.banneropt or item.supplier leaves the non-nullable property at its default (false or 0), as MyBatis does for a primitive property. A non-zero integer is read as true.",
    "Order.lineItems starts as an empty list, as in the source; no query fills it.",
    "LineItem.total received a setter because the task asks for properties with a getter and a setter. The source calculates it from the item, which no query loads, so it stays null; the calculation was not translated.",
    "GetOrdersByUsername orders by ORDERDATE only, as the source does; the order of rows with the same date is not determined by either query.",
    "GetSequence: the source method takes a Sequence object and the statement reads only its property name, so the method takes one string parameter 'name'.",
    "The files SqlQuery.sql to SqlQuery13.sql and SqlQuery14.sql of the program's translation were left out, because the task allows only the roles CSharpEntity and CSharpQuery; their SQL stands in the query files.",
    "The mapper interfaces declare insert and update methods (for example insertAccount, updateProfile, insertOrder, updateInventoryQuantity, updateSequence), but the input holds no SQL statement for them, so they were not translated.",
    "The <cache /> elements of the mappers were not translated; they do not change the rows of a query run in a connection of its own over unchanged data.",
    "The constructors with arguments, the toString methods and the order and cart logic of the Java classes were not translated, because the task asks for plain classes with properties; the class CartItem and the class Cart are not in the input."
  ]
}
```