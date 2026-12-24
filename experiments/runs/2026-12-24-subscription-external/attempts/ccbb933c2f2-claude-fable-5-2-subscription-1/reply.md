FILE: Account.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class Account.
/// </summary>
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
namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class Category.
/// </summary>
public class Category
{
    private string? _categoryId;

    /// <summary>
    /// The category id. The setter trims the value the way the Java setter does.
    /// </summary>
    public string? CategoryId
    {
        get => _categoryId;
        set => _categoryId = JavaTrim(value);
    }

    public string? Name { get; set; }

    public string? Description { get; set; }

    // Same rule as java.lang.String.trim(): strips leading and trailing characters <= U+0020.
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

/// <summary>
/// The Class Item.
/// </summary>
public class Item
{
    private string? _itemId;

    /// <summary>
    /// The item id. The setter trims the value the way the Java setter does.
    /// </summary>
    public string? ItemId
    {
        get => _itemId;
        set => _itemId = JavaTrim(value);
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

    public Product? Product { get; set; }

    public int Quantity { get; set; }

    // Same rule as java.lang.String.trim(): strips leading and trailing characters <= U+0020.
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

/// <summary>
/// The Class LineItem.
/// </summary>
public class LineItem
{
    private int _quantity;
    private Item? _item;

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int Quantity
    {
        get => _quantity;
        set
        {
            _quantity = value;
            CalculateTotal();
        }
    }

    public string? ItemId { get; set; }

    public decimal? UnitPrice { get; set; }

    public Item? Item
    {
        get => _item;
        set
        {
            _item = value;
            CalculateTotal();
        }
    }

    /// <summary>
    /// The total: list price of the item times the quantity, null without an item or a list price.
    /// </summary>
    public decimal? Total { get; private set; }

    private void CalculateTotal()
    {
        decimal? listPrice = _item?.ListPrice;
        Total = listPrice.HasValue ? listPrice.Value * _quantity : null;
    }
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class Order.
/// </summary>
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

    public List<LineItem> LineItems { get; set; } = new List<LineItem>();
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class Product.
/// </summary>
public class Product
{
    private string? _productId;

    /// <summary>
    /// The product id. The setter trims the value the way the Java setter does.
    /// </summary>
    public string? ProductId
    {
        get => _productId;
        set => _productId = JavaTrim(value);
    }

    public string? CategoryId { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    // Same rule as java.lang.String.trim(): strips leading and trailing characters <= U+0020.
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

/// <summary>
/// The Class Sequence.
/// </summary>
public class Sequence
{
    public Sequence()
    {
    }

    public Sequence(string? name, int nextId)
    {
        Name = name;
        NextId = nextId;
    }

    public string? Name { get; set; }

    public int NextId { get; set; }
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
              CAST(CASE WHEN PROFILE.MYLISTOPT <> 0 THEN 1 ELSE 0 END AS bit) AS listOption,
              CAST(CASE WHEN PROFILE.BANNEROPT <> 0 THEN 1 ELSE 0 END AS bit) AS bannerOption,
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
          CAST(CASE WHEN PROFILE.MYLISTOPT <> 0 THEN 1 ELSE 0 END AS bit) AS listOption,
          CAST(CASE WHEN PROFILE.BANNEROPT <> 0 THEN 1 ELSE 0 END AS bit) AS bannerOption,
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    // The columns of the item come first, the columns of the nested product follow from "productId" on:
    // Dapper splits the row there and the product is assigned to Item.Product, as the source does with
    // its "product.*" column labels.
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    // The columns of the item come first, the columns of the nested product follow from "productId" on:
    // Dapper splits the row there and the product is assigned to Item.Product, as the source does with
    // its "product.*" column labels.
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
        return connection.Query(Sql, new { itemId }).ToList();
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    private const string Sql = """
        SELECT name, nextid
        FROM {{schema}}.SEQUENCE
        WHERE NAME = @name
        """;

    public static List<Sequence> GetSequence(IDbConnection connection, Sequence sequence)
    {
        return connection.Query<Sequence>(Sql, new { name = sequence.Name }).ToList();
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
    "The interface attached a system reminder carrying the user's e-mail address. It was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name). It was ignored except for the model name, which is reported in the field model."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on this message and on prior knowledge of MyBatis 3.5, the Microsoft JDBC driver, Dapper 2.1 and Microsoft.Data.SqlClient.",
    "The source runs with MyBatis default settings (autoMappingBehavior PARTIAL, mapUnderscoreToCamelCase false, callSettersOnNulls false) and the Microsoft JDBC driver with its defaults (sendStringParametersAsUnicode true), so string parameters reach the server as nvarchar. Dapper also sends .NET strings as nvarchar(4000), so the comparisons follow the same rules; no DbString or ANSI parameter is used.",
    "The C# namespace is the Java package of the entity classes, written unchanged: org.mybatis.jpetstore.domain. The query classes live in that namespace too, as the task asks, not in the mapper package.",
    "Properties are written in PascalCase (Username, FirstName, ...), the C# spelling of the Java property names, as the query names in the task are PascalCase. Dapper matches the result columns to them case-insensitively. The caller is assumed to read the fields (username, firstName, ...) case-insensitively or through a camel-case naming policy; a caller that needs an exact lower-camel-case property name would not find them.",
    "Each query sits in a public static class named after the method with the suffix Query (for example GetAccountByUsernameQuery.GetAccountByUsername), because a C# member cannot carry the name of its enclosing type.",
    "Java String, BigDecimal and LocalDateTime properties became string?, decimal? and DateTime? so that an unset property is null as in Java; Java int and boolean became int and bool. A NULL column leaves such a property at 0 or false in both MyBatis and Dapper (for example item.supplier NULL gives supplierId 0).",
    "Account.listOption and Account.bannerOption are Java booleans read from int columns. The JDBC driver's getBoolean yields true for any non-zero value and MyBatis leaves the primitive at false for NULL, so the SQL computes CAST(CASE WHEN col <> 0 THEN 1 ELSE 0 END AS bit); this changes no row.",
    "Category.setCategoryId, Item.setItemId and Product.setProductId trim their value in Java, and MyBatis fills the objects through these setters. The C# setters, which Dapper calls, trim with the rule of java.lang.String.trim (characters up to U+0020 at both ends), not with .NET Trim.",
    "orders.orderdate is a date column mapped to LocalDateTime in the source, which gives midnight of that date; in C# it is a DateTime at 00:00:00 with Kind Unspecified.",
    "The source fills Item.product through the column labels product.productId, product.name, product.description and product.categoryId. GetItemListByProduct and GetItem therefore use Dapper multi-mapping (Query<Item, Product, Item> with splitOn productId) instead of the plain Query<Item> form, and the product columns were moved to the end of the select list under the aliases productId, name, description, categoryId. Column order is not observable on entity rows, and the row set is unchanged.",
    "GetOrdersByUsername keeps ORDER BY ORDERDATE without an added tie-breaker, so that it runs the same statement as the source; the order of rows with equal ORDERDATE is undefined in the source and in the translation alike.",
    "The schema placeholder is written unbracketed, {{schema}}.TABLE, exactly as the source mapper files write it, so it behaves like the source after replacement.",
    "GetInventoryQuantity returns dynamic rows with the single column value (an Int32), as the source labels it.",
    "SequenceMapper.xml contains the query getSequence, which the caller's list does not name. It is translated as GetSequence(IDbConnection connection, Sequence sequence) and reads the parameter name from sequence.Name, as #{name} does in the source.",
    "The mapper interfaces declare insert and update methods (insertAccount, updateAccount, insertOrder, updateSequence, updateInventoryQuantity and others) for which the input contains no SQL statement; they are not translated.",
    "Entity members that are not data mapping were left out: serialVersionUID, toString, Order.initOrder, Order.addLineItem, Order.getFormattedOrderDate and the constructor LineItem(int, CartItem), which depend on Cart and CartItem, classes the input does not contain. LineItem.Total is kept as a read-only computed property with a private setter, recalculated when Item or Quantity is set, as in the source.",
    "The MyBatis cache elements have no Dapper counterpart and do not change the rows returned; they were dropped.",
    "No command timeout, transaction, type handler or Dapper setting is set in the translation; the queries use the connection as the caller gives it and the default buffered mode."
  ]
}
```