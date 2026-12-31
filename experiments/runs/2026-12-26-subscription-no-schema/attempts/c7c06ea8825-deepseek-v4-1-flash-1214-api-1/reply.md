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
    public string? itemId { get; set; }
    public int quantity { get; set; }
    public decimal? unitPrice { get; set; }
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System;

namespace org.mybatis.jpetstore.domain;

public class Order
{
    public string? billAddress1 { get; set; }
    public string? billAddress2 { get; set; }
    public string? billCity { get; set; }
    public string? billCountry { get; set; }
    public string? billState { get; set; }
    public string? billToFirstName { get; set; }
    public string? billToLastName { get; set; }
    public string? billZip { get; set; }
    public string? shipAddress1 { get; set; }
    public string? shipAddress2 { get; set; }
    public string? shipCity { get; set; }
    public string? shipCountry { get; set; }
    public string? shipState { get; set; }
    public string? shipToFirstName { get; set; }
    public string? shipToLastName { get; set; }
    public string? shipZip { get; set; }
    public string? cardType { get; set; }
    public string? courier { get; set; }
    public string? creditCard { get; set; }
    public string? expiryDate { get; set; }
    public string? locale { get; set; }
    public DateTime? orderDate { get; set; }
    public int orderId { get; set; }
    public decimal? totalPrice { get; set; }
    public string? username { get; set; }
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

    public string? name { get; set; }
    public string? description { get; set; }
    public string? categoryId { get; set; }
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameQuery
{
    public static List<Account> GetAccountByUsername(IDbConnection connection, string username)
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

FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static List<Account> GetAccountByUsernameAndPassword(
        IDbConnection connection,
        string username,
        string password)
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

FILE: GetCategory.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    public static List<Category> GetCategory(IDbConnection connection, string categoryId)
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

FILE: GetCategoryList.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryListQuery
{
    public static List<Category> GetCategoryList(IDbConnection connection)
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

FILE: GetItemListByProduct.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    public static List<Item> GetItemListByProduct(IDbConnection connection, string productId)
    {
        const string sql = """
            SELECT
              I.ITEMID,
              LISTPRICE,
              UNITCOST,
              SUPPLIER AS supplierId,
              I.PRODUCTID AS "product.productId",
              NAME AS "product.name",
              DESCN AS "product.description",
              CATEGORY AS "product.categoryId",
              STATUS,
              ATTR1 AS attribute1,
              ATTR2 AS attribute2,
              ATTR3 AS attribute3,
              ATTR4 AS attribute4,
              ATTR5 AS attribute5
            FROM {{schema}}.ITEM I
            INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
            WHERE I.PRODUCTID = @productId
            """;

        return connection.Query<Item>(sql, new { productId }).ToList();
    }
}
```

FILE: GetItem.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    public static List<Item> GetItem(IDbConnection connection, string itemId)
    {
        const string sql = """
            select
              I.ITEMID,
              LISTPRICE,
              UNITCOST,
              SUPPLIER AS supplierId,
              I.PRODUCTID AS "product.productId",
              NAME AS "product.name",
              DESCN AS "product.description",
              CATEGORY AS "product.categoryId",
              STATUS,
              ATTR1 AS attribute1,
              ATTR2 AS attribute2,
              ATTR3 AS attribute3,
              ATTR4 AS attribute4,
              ATTR5 AS attribute5,
              QTY AS quantity
            from {{schema}}.ITEM I
            inner join {{schema}}.INVENTORY V on I.ITEMID = V.ITEMID
            inner join {{schema}}.PRODUCT P on P.PRODUCTID = I.PRODUCTID
            where I.ITEMID = @itemId
            """;

        return connection.Query<Item>(sql, new { itemId }).ToList();
    }
}
```

FILE: GetInventoryQuantity.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    public static List<dynamic> GetInventoryQuantity(IDbConnection connection, string itemId)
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

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
    public static List<LineItem> GetLineItemsByOrderId(IDbConnection connection, int orderId)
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

FILE: GetOrder.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    public static List<Order> GetOrder(IDbConnection connection, int orderId)
    {
        const string sql = """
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

        return connection.Query<Order>(sql, new { orderId }).ToList();
    }
}
```

FILE: GetOrdersByUsername.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    public static List<Order> GetOrdersByUsername(IDbConnection connection, string username)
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

FILE: GetProduct.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
    public static List<Product> GetProduct(IDbConnection connection, string productId)
    {
        const string sql = """
            SELECT
              PRODUCTID,
              NAME,
              DESCN as description,
              CATEGORY as categoryId
            FROM {{schema}}.PRODUCT
            WHERE PRODUCTID = @productId
            """;

        return connection.Query<Product>(sql, new { productId }).ToList();
    }
}
```

FILE: GetProductListByCategory.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
    public static List<Product> GetProductListByCategory(IDbConnection connection, string categoryId)
    {
        const string sql = """
            SELECT
              PRODUCTID,
              NAME,
              DESCN as description,
              CATEGORY as categoryId
            FROM {{schema}}.PRODUCT
            WHERE CATEGORY = @categoryId
            """;

        return connection.Query<Product>(sql, new { categoryId }).ToList();
    }
}
```

FILE: SearchProductList.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
    public static List<Product> SearchProductList(IDbConnection connection, string keywords)
    {
        const string sql = """
            select
              PRODUCTID,
              NAME,
              DESCN as description,
              CATEGORY as categoryId
            from {{schema}}.PRODUCT
            WHERE lower(name) like @keywords
            """;

        return connection.Query<Product>(sql, new { keywords }).ToList();
    }
}
```

FILE: GetSequence.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    public static List<Sequence> GetSequence(IDbConnection connection, Sequence sequence)
    {
        const string sql = """
            SELECT name, nextid
            FROM {{schema}}.SEQUENCE
            WHERE NAME = @name
            """;

        return connection.Query<Sequence>(sql, new { name = sequence.name }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input Java package org.mybatis.jpetstore.domain was used as the C# namespace.",
    "Method names follow the PascalCase names in the caller specification; source parameter names and entity property names were retained.",
    "Only properties read by the caller were included in the entity classes; unused source relationships and fields such as Item.product, LineItem.item, LineItem.total, Order.lineItems, and Account.password were omitted because the caller does not read them and Dapper does not nested-map dotted aliases by default.",
    "The trimming performed by the Java setters for Category.categoryId, Item.itemId, and Product.productId was preserved in the C# setters to match MyBatis result mapping of padded character columns.",
    "Nullable reference and nullable value types were used where the corresponding Java fields are references or may be database-null.",
    "Sequence and GetSequence were included because the input contains that query, although the caller specification does not exercise it."
  ]
}
```