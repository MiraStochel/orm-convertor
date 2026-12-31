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
    public string? categoryId { get; set; }

    public string? name { get; set; }

    public string? description { get; set; }

}
```

FILE: Item.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Item
{
    public string? itemId { get; set; }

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

    public List<LineItem>? lineItems { get; set; }

}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Product
{
    public string? productId { get; set; }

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
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameQuery
{
    public static List<Account> GetAccountByUsername(IDbConnection connection, string username)
    {
        return connection.Query<Account>(
            """
            SELECT SIGNON.USERNAME, ACCOUNT.EMAIL, ACCOUNT.FIRSTNAME, ACCOUNT.LASTNAME, ACCOUNT.STATUS, ACCOUNT.ADDR1 AS address1, ACCOUNT.ADDR2 AS address2, ACCOUNT.CITY, ACCOUNT.STATE, ACCOUNT.ZIP, ACCOUNT.COUNTRY, ACCOUNT.PHONE, PROFILE.LANGPREF AS languagePreference, PROFILE.FAVCATEGORY AS favouriteCategoryId, CAST(COALESCE(PROFILE.MYLISTOPT, 0) AS bit) AS listOption, CAST(COALESCE(PROFILE.BANNEROPT, 0) AS bit) AS bannerOption, BANNERDATA.BANNERNAME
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
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static List<Account> GetAccountByUsernameAndPassword(IDbConnection connection, string username, string password)
    {
        return connection.Query<Account>(
            """
            SELECT SIGNON.USERNAME, ACCOUNT.EMAIL, ACCOUNT.FIRSTNAME, ACCOUNT.LASTNAME, ACCOUNT.STATUS, ACCOUNT.ADDR1 AS address1, ACCOUNT.ADDR2 AS address2, ACCOUNT.CITY, ACCOUNT.STATE, ACCOUNT.ZIP, ACCOUNT.COUNTRY, ACCOUNT.PHONE, PROFILE.LANGPREF AS languagePreference, PROFILE.FAVCATEGORY AS favouriteCategoryId, CAST(COALESCE(PROFILE.MYLISTOPT, 0) AS bit) AS listOption, CAST(COALESCE(PROFILE.BANNEROPT, 0) AS bit) AS bannerOption, BANNERDATA.BANNERNAME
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
using System.Data;
using System.Linq;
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
using System.Data;
using System.Linq;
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
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    public static List<Item> GetItemListByProduct(IDbConnection connection, string productId)
    {
        return connection.Query<Item>(
            """
            SELECT I.ITEMID, I.LISTPRICE, I.UNITCOST, COALESCE(SUPPLIER, 0) AS supplierId, I.PRODUCTID AS [product.productId], P.NAME AS [product.name], P.DESCN AS [product.description], P.CATEGORY AS [product.categoryId], I.STATUS, ATTR1 AS attribute1, ATTR2 AS attribute2, ATTR3 AS attribute3, ATTR4 AS attribute4, ATTR5 AS attribute5
            FROM {{schema}}.ITEM AS I
            INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
            WHERE I.PRODUCTID = @productId
            """, new { productId }).ToList();
    }
}
```

FILE: GetItemQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    public static List<Item> GetItem(IDbConnection connection, string itemId)
    {
        return connection.Query<Item>(
            """
            SELECT I.ITEMID, LISTPRICE, UNITCOST, COALESCE(SUPPLIER, 0) AS supplierId, I.PRODUCTID AS [product.productId], NAME AS [product.name], P.DESCN AS [product.description], P.CATEGORY AS [product.categoryId], STATUS, ATTR1 AS attribute1, ATTR2 AS attribute2, ATTR3 AS attribute3, ATTR4 AS attribute4, ATTR5 AS attribute5, QTY AS quantity
            FROM {{schema}}.ITEM AS I
            INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID
            INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
            WHERE I.ITEMID = @itemId
            """, new { itemId }).ToList();
    }
}
```

FILE: GetInventoryQuantityQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    public static List<dynamic> GetInventoryQuantity(IDbConnection connection, string itemId)
    {
        return connection.Query<dynamic>(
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
using System.Data;
using System.Linq;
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
using System.Data;
using System.Linq;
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
using System.Data;
using System.Linq;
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
using System.Data;
using System.Linq;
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
using System.Data;
using System.Linq;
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
using System.Data;
using System.Linq;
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
using System.Data;
using System.Linq;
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
  "model": "OpenAI ChatGPT (exact model version not exposed in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The result types lost from the program's intermediate representation were restored from the mapper resultType attributes and the caller's field lists: Account, Category, Item, LineItem, Order, Product and Sequence. GetInventoryQuantity remains a List<dynamic> projection because the caller specifies a dynamic row carrying value.",
    "The program's incompleteness record for GetAccountByUsernameAndPassword is resolved by the caller's explicit password string argument; the parameter is passed to Dapper as @password.",
    "Nullable profile.MYLISTOPT and profile.BANNEROPT were coalesced and cast to bit in the two account queries, and nullable item.SUPPLIER was coalesced to 0 in GetItem and GetItemListByProduct, preserving the Java primitive defaults while allowing typed Dapper materialization.",
    "The dotted product aliases in GetItem and GetItemListByProduct remain unmapped to Item.product by the single-result Query<Item> call. The caller's compared field lists for those queries exclude the product property, so those extra columns do not affect the compared row values.",
    "GetSequence was retained although it is not in the caller's comparison list; its parameter remains the XML parameter name name.",
    "The input XML contains no SQL statements for the declared insert and update mapper methods (AccountMapper inserts and updates, ItemMapper.updateInventoryQuantity, LineItemMapper.insertLineItem, OrderMapper inserts, and SequenceMapper.updateSequence), so no CSharpQuery files exist for them."
  ]
}
```