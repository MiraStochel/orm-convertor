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
    /// The category id. The setter trims the value the way the Java setter does (String.trim()).
    /// </summary>
    public string? CategoryId
    {
        get => _categoryId;
        set => _categoryId = value is null ? null : TrimLikeJava(value);
    }

    public string? Name { get; set; }

    public string? Description { get; set; }

    // java.lang.String.trim(): removes every leading and trailing char that is <= U+0020.
    private static string TrimLikeJava(string value)
    {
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
    /// The item id. The setter trims the value the way the Java setter does (String.trim()).
    /// </summary>
    public string? ItemId
    {
        get => _itemId;
        set => _itemId = value is null ? null : TrimLikeJava(value);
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

    // java.lang.String.trim(): removes every leading and trailing char that is <= U+0020.
    private static string TrimLikeJava(string value)
    {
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
    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public int Quantity { get; set; }

    public string? ItemId { get; set; }

    public decimal? UnitPrice { get; set; }

    public Item? Item { get; set; }

    /// <summary>
    /// The total: list price of the item times the quantity, null while no item (or no list price) is set.
    /// </summary>
    public decimal? Total => Item?.ListPrice * Quantity;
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
    /// The product id. The setter trims the value the way the Java setter does (String.trim()).
    /// </summary>
    public string? ProductId
    {
        get => _productId;
        set => _productId = value is null ? null : TrimLikeJava(value);
    }

    public string? CategoryId { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    // java.lang.String.trim(): removes every leading and trailing char that is <= U+0020.
    private static string TrimLikeJava(string value)
    {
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
          SIGNON.USERNAME AS [Username],
          ACCOUNT.EMAIL AS [Email],
          ACCOUNT.FIRSTNAME AS [FirstName],
          ACCOUNT.LASTNAME AS [LastName],
          ACCOUNT.STATUS AS [Status],
          ACCOUNT.ADDR1 AS [Address1],
          ACCOUNT.ADDR2 AS [Address2],
          ACCOUNT.CITY AS [City],
          ACCOUNT.STATE AS [State],
          ACCOUNT.ZIP AS [Zip],
          ACCOUNT.COUNTRY AS [Country],
          ACCOUNT.PHONE AS [Phone],
          PROFILE.LANGPREF AS [LanguagePreference],
          PROFILE.FAVCATEGORY AS [FavouriteCategoryId],
          CAST(CASE WHEN PROFILE.MYLISTOPT <> 0 THEN 1 ELSE 0 END AS bit) AS [ListOption],
          CAST(CASE WHEN PROFILE.BANNEROPT <> 0 THEN 1 ELSE 0 END AS bit) AS [BannerOption],
          BANNERDATA.BANNERNAME AS [BannerName]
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
          SIGNON.USERNAME AS [Username],
          ACCOUNT.EMAIL AS [Email],
          ACCOUNT.FIRSTNAME AS [FirstName],
          ACCOUNT.LASTNAME AS [LastName],
          ACCOUNT.STATUS AS [Status],
          ACCOUNT.ADDR1 AS [Address1],
          ACCOUNT.ADDR2 AS [Address2],
          ACCOUNT.CITY AS [City],
          ACCOUNT.STATE AS [State],
          ACCOUNT.ZIP AS [Zip],
          ACCOUNT.COUNTRY AS [Country],
          ACCOUNT.PHONE AS [Phone],
          PROFILE.LANGPREF AS [LanguagePreference],
          PROFILE.FAVCATEGORY AS [FavouriteCategoryId],
          CAST(CASE WHEN PROFILE.MYLISTOPT <> 0 THEN 1 ELSE 0 END AS bit) AS [ListOption],
          CAST(CASE WHEN PROFILE.BANNEROPT <> 0 THEN 1 ELSE 0 END AS bit) AS [BannerOption],
          BANNERDATA.BANNERNAME AS [BannerName]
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
          CATID AS [CategoryId],
          NAME AS [Name],
          DESCN AS [Description]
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
          CATID AS [CategoryId],
          NAME AS [Name],
          DESCN AS [Description]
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
    // The columns of the item stand first, the columns of the nested product
    // ("product.*" in the MyBatis mapping) follow from [ProductId] on (splitOn).
    private const string Sql = """
        SELECT
          I.ITEMID AS [ItemId],
          LISTPRICE AS [ListPrice],
          UNITCOST AS [UnitCost],
          SUPPLIER AS [SupplierId],
          STATUS AS [Status],
          ATTR1 AS [Attribute1],
          ATTR2 AS [Attribute2],
          ATTR3 AS [Attribute3],
          ATTR4 AS [Attribute4],
          ATTR5 AS [Attribute5],
          I.PRODUCTID AS [ProductId],
          NAME AS [Name],
          DESCN AS [Description],
          CATEGORY AS [CategoryId]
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
            splitOn: "ProductId").ToList();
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
    // The columns of the item stand first, the columns of the nested product
    // ("product.*" in the MyBatis mapping) follow from [ProductId] on (splitOn).
    private const string Sql = """
        SELECT
          I.ITEMID AS [ItemId],
          LISTPRICE AS [ListPrice],
          UNITCOST AS [UnitCost],
          SUPPLIER AS [SupplierId],
          STATUS AS [Status],
          ATTR1 AS [Attribute1],
          ATTR2 AS [Attribute2],
          ATTR3 AS [Attribute3],
          ATTR4 AS [Attribute4],
          ATTR5 AS [Attribute5],
          QTY AS [Quantity],
          I.PRODUCTID AS [ProductId],
          NAME AS [Name],
          DESCN AS [Description],
          CATEGORY AS [CategoryId]
        FROM {{schema}}.ITEM I
        INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID
        INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
        WHERE I.ITEMID = @itemId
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
            splitOn: "ProductId").ToList();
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
        SELECT CAST(QTY AS int) AS value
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
          ORDERID AS [OrderId],
          LINENUM AS [LineNumber],
          ITEMID AS [ItemId],
          QUANTITY AS [Quantity],
          UNITPRICE AS [UnitPrice]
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
        SELECT
          BILLADDR1 AS [BillAddress1],
          BILLADDR2 AS [BillAddress2],
          BILLCITY AS [BillCity],
          BILLCOUNTRY AS [BillCountry],
          BILLSTATE AS [BillState],
          BILLTOFIRSTNAME AS [BillToFirstName],
          BILLTOLASTNAME AS [BillToLastName],
          BILLZIP AS [BillZip],
          SHIPADDR1 AS [ShipAddress1],
          SHIPADDR2 AS [ShipAddress2],
          SHIPCITY AS [ShipCity],
          SHIPCOUNTRY AS [ShipCountry],
          SHIPSTATE AS [ShipState],
          SHIPTOFIRSTNAME AS [ShipToFirstName],
          SHIPTOLASTNAME AS [ShipToLastName],
          SHIPZIP AS [ShipZip],
          CARDTYPE AS [CardType],
          COURIER AS [Courier],
          CREDITCARD AS [CreditCard],
          EXPRDATE AS [ExpiryDate],
          LOCALE AS [Locale],
          ORDERDATE AS [OrderDate],
          ORDERS.ORDERID AS [OrderId],
          TOTALPRICE AS [TotalPrice],
          USERID AS [Username],
          STATUS AS [Status]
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
          BILLADDR1 AS [BillAddress1],
          BILLADDR2 AS [BillAddress2],
          BILLCITY AS [BillCity],
          BILLCOUNTRY AS [BillCountry],
          BILLSTATE AS [BillState],
          BILLTOFIRSTNAME AS [BillToFirstName],
          BILLTOLASTNAME AS [BillToLastName],
          BILLZIP AS [BillZip],
          SHIPADDR1 AS [ShipAddress1],
          SHIPADDR2 AS [ShipAddress2],
          SHIPCITY AS [ShipCity],
          SHIPCOUNTRY AS [ShipCountry],
          SHIPSTATE AS [ShipState],
          SHIPTOFIRSTNAME AS [ShipToFirstName],
          SHIPTOLASTNAME AS [ShipToLastName],
          SHIPZIP AS [ShipZip],
          CARDTYPE AS [CardType],
          COURIER AS [Courier],
          CREDITCARD AS [CreditCard],
          EXPRDATE AS [ExpiryDate],
          LOCALE AS [Locale],
          ORDERDATE AS [OrderDate],
          ORDERS.ORDERID AS [OrderId],
          TOTALPRICE AS [TotalPrice],
          USERID AS [Username],
          STATUS AS [Status]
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
          PRODUCTID AS [ProductId],
          NAME AS [Name],
          DESCN AS [Description],
          CATEGORY AS [CategoryId]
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
          PRODUCTID AS [ProductId],
          NAME AS [Name],
          DESCN AS [Description],
          CATEGORY AS [CategoryId]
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
        SELECT
          PRODUCTID AS [ProductId],
          NAME AS [Name],
          DESCN AS [Description],
          CATEGORY AS [CategoryId]
        FROM {{schema}}.PRODUCT
        WHERE lower(NAME) LIKE @keywords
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
        SELECT
          NAME AS [Name],
          NEXTID AS [NextId]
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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A note attached by the interface containing the user's account email address - ignored, not used anywhere in the answer.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, model name) - ignored except for the model name, which is used only in this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my knowledge of MyBatis 3.5.19, Dapper 2.1.79, mssql-jdbc and Microsoft.Data.SqlClient.",
    "Property and method names follow the C# spelling (PascalCase: firstName -> FirstName, getItem -> GetItem), as the call list already does for the query names; I assume the caller matches the listed field names (username, firstName, ...) to the entity properties without regard to the case of the first letter. Parameter names are kept exactly as in the source.",
    "All files use the namespace of the input entity classes, org.mybatis.jpetstore.domain, written as a C# file-scoped namespace; the query classes are placed in the same namespace.",
    "Each query method stands in a static class named <MethodName>Query (a C# class cannot contain a member with its own name); I assume the caller finds the method by its name.",
    "Only the statements present in the mapper XML files are translated. The mapper interfaces also declare insert/update methods (insertAccount, updateInventoryQuantity, insertOrder, updateSequence, ...) for which the input has no SQL, so nothing was produced for them.",
    "getSequence is not in the call list but exists in SequenceMapper.xml; it is translated as GetSequence(IDbConnection connection, Sequence sequence) and binds @name from sequence.Name, as #{name} does in the source.",
    "Mapper methods that return a single object in Java (getAccountByUsername, getCategory, getItem, getOrder, getProduct, getSequence) return the list of all rows of the query, as the required method shape demands.",
    "Java primitives (int, boolean) became non-nullable int/bool, so a NULL column leaves the default 0/false exactly as MyBatis does (it does not call setters for NULL); String, BigDecimal and LocalDateTime became string?, decimal? and DateTime?.",
    "PROFILE.MYLISTOPT and PROFILE.BANNEROPT are assumed to be numeric or bit columns; they are converted in SQL with CAST(CASE WHEN col <> 0 THEN 1 ELSE 0 END AS bit), which reproduces the JDBC getBoolean result (non-zero = true, NULL = false) into the bool properties.",
    "The Java setters setCategoryId, setItemId and setProductId call String.trim(); the corresponding C# property setters reproduce java.lang.String.trim() exactly (removal of leading/trailing characters <= U+0020), so padded values read from the database are trimmed as in the source. Other string properties are not trimmed, as in the source.",
    "The nested columns aliased \"product.productId\", \"product.name\", \"product.description\", \"product.categoryId\" in getItemListByProduct and getItem are mapped with Dapper multi-mapping (Query<Item, Product, Item>, splitOn: \"ProductId\") into Item.Product; for this the product columns were moved to the end of the select list, which does not change the rows.",
    "Column aliases were rewritten to the property names in brackets; FROM, JOIN, WHERE and ORDER BY clauses are unchanged. getOrdersByUsername keeps ORDER BY ORDERDATE without an added tie-breaker, so rows with an equal ORDERDATE are ordered by the server as in the source.",
    "getInventoryQuantity returns List<dynamic> with the single column named value; QTY is cast to int to mirror resultType=\"int\" (no effect if the column is already int).",
    "String parameters are sent by Dapper as nvarchar(4000), which is what mssql-jdbc sends by default (sendStringParametersAsUnicode=true), so comparisons and LIKE behave as in the source; the keywords of searchProductList are passed to LIKE unchanged, as in the source.",
    "Columns read into string properties are assumed to be character columns, ORDERDATE a date/datetime/datetime2 column, prices decimal/numeric/money columns.",
    "The MyBatis second-level cache (<cache />) has no counterpart and was dropped; every call queries the database.",
    "MyBatis returns null instead of an object for a row whose selected columns are all NULL; this can only matter for getCategoryList and is assumed not to occur (CATID is assumed NOT NULL).",
    "Members that are not data access and/or depend on classes missing from the input (Cart, CartItem) were omitted: Order.initOrder, Order.addLineItem, Order.getFormattedOrderDate, the LineItem(int, CartItem) constructor, the toString overrides and serialVersionUID. LineItem.Total is kept as a read-only computed property (item list price * quantity, null without item).",
    "The SQL texts are non-interpolated raw string literals, so {{schema}} is kept literally for the replacement before compilation."
  ]
}
```