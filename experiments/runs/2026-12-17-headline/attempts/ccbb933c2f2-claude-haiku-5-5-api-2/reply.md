FILE: Account.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Account
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Status { get; set; }
    public string Address1 { get; set; } = string.Empty;
    public string? Address2 { get; set; }
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Zip { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string LanguagePreference { get; set; } = string.Empty;
    public string? FavouriteCategoryId { get; set; }
    public bool ListOption { get; set; }
    public bool BannerOption { get; set; }
    public string? BannerName { get; set; }
}
```

FILE: Category.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Category
{
    private string _categoryId = string.Empty;

    public string CategoryId
    {
        get => _categoryId;
        set => _categoryId = value.Trim();
    }

    public string? Name { get; set; }

    public string? Description { get; set; }
}
```

FILE: Item.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Item
{
    private string _itemId = string.Empty;

    public string ItemId
    {
        get => _itemId;
        set => _itemId = value.Trim();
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

    public int Quantity { get; set; }

    public Product? Product { get; set; }
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class LineItem
{
    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public string ItemId { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }
}
```

FILE: Order.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Order
{
    public int OrderId { get; set; }

    public string Username { get; set; } = string.Empty;

    public DateTime OrderDate { get; set; }

    public string ShipAddress1 { get; set; } = string.Empty;

    public string? ShipAddress2 { get; set; }

    public string ShipCity { get; set; } = string.Empty;

    public string ShipState { get; set; } = string.Empty;

    public string ShipZip { get; set; } = string.Empty;

    public string ShipCountry { get; set; } = string.Empty;

    public string BillAddress1 { get; set; } = string.Empty;

    public string? BillAddress2 { get; set; }

    public string BillCity { get; set; } = string.Empty;

    public string BillState { get; set; } = string.Empty;

    public string BillZip { get; set; } = string.Empty;

    public string BillCountry { get; set; } = string.Empty;

    public string Courier { get; set; } = string.Empty;

    public decimal TotalPrice { get; set; }

    public string BillToFirstName { get; set; } = string.Empty;

    public string BillToLastName { get; set; } = string.Empty;

    public string ShipToFirstName { get; set; } = string.Empty;

    public string ShipToLastName { get; set; } = string.Empty;

    public string CreditCard { get; set; } = string.Empty;

    public string ExpiryDate { get; set; } = string.Empty;

    public string CardType { get; set; } = string.Empty;

    public string Locale { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Product
{
    private string _productId = string.Empty;

    public string ProductId
    {
        get => _productId;
        set => _productId = value.Trim();
    }

    public string CategoryId { get; set; } = string.Empty;

    public string? Name { get; set; }

    public string? Description { get; set; }
}
```

FILE: Sequence.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Sequence
{
    public string Name { get; set; } = string.Empty;

    public int NextId { get; set; }
}
```

FILE: GetAccountByUsername.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameQuery
{
    private const string Sql = @"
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
    CAST(COALESCE(PROFILE.MYLISTOPT, 0) AS bit) AS listOption,
    CAST(COALESCE(PROFILE.BANNEROPT, 0) AS bit) AS bannerOption,
    BANNERDATA.BANNERNAME
FROM [{{schema}}].ACCOUNT
INNER JOIN [{{schema}}].SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN [{{schema}}].PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN [{{schema}}].BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = @username
";

    public static List<Account> GetAccountByUsername(IDbConnection connection, string username)
        => connection.Query<Account>(Sql, new { username }).ToList();
}
```

FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    private const string Sql = @"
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
    CAST(COALESCE(PROFILE.MYLISTOPT, 0) AS bit) AS listOption,
    CAST(COALESCE(PROFILE.BANNEROPT, 0) AS bit) AS bannerOption,
    BANNERDATA.BANNERNAME
FROM [{{schema}}].ACCOUNT
INNER JOIN [{{schema}}].SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN [{{schema}}].PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN [{{schema}}].BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = @username
  AND SIGNON.PASSWORD = @password
";

    public static List<Account> GetAccountByUsernameAndPassword(IDbConnection connection, string username, string password)
        => connection.Query<Account>(Sql, new { username, password }).ToList();
}
```

FILE: GetCategory.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    private const string Sql = @"
SELECT
    CATID AS categoryId,
    NAME,
    DESCN AS description
FROM [{{schema}}].CATEGORY
WHERE CATID = @categoryId
";

    public static List<Category> GetCategory(IDbConnection connection, string categoryId)
        => connection.Query<Category>(Sql, new { categoryId }).ToList();
}
```

FILE: GetCategoryList.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryListQuery
{
    private const string Sql = @"
SELECT
    CATID AS categoryId,
    NAME,
    DESCN AS description
FROM [{{schema}}].CATEGORY
";

    public static List<Category> GetCategoryList(IDbConnection connection)
        => connection.Query<Category>(Sql).ToList();
}
```

FILE: GetItemListByProduct.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    private const string Sql = @"
SELECT
    I.ITEMID,
    LISTPRICE,
    UNITCOST,
    COALESCE(SUPPLIER, 0) AS supplierId,
    STATUS,
    ATTR1 AS attribute1,
    ATTR2 AS attribute2,
    ATTR3 AS attribute3,
    ATTR4 AS attribute4,
    ATTR5 AS attribute5,
    I.PRODUCTID AS productId,
    NAME,
    DESCN AS description,
    CATEGORY AS categoryId
FROM [{{schema}}].ITEM I
INNER JOIN [{{schema}}].PRODUCT P ON P.PRODUCTID = I.PRODUCTID
WHERE I.PRODUCTID = @productId
";

    public static List<Item> GetItemListByProduct(IDbConnection connection, string productId)
        => connection.Query<Item, Product, Item>(
                Sql,
                (item, product) =>
                {
                    item.Product = product;
                    return item;
                },
                new { productId },
                splitOn: "productId")
            .ToList();
}
```

FILE: GetItem.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    private const string Sql = @"
SELECT
    I.ITEMID,
    LISTPRICE,
    UNITCOST,
    COALESCE(SUPPLIER, 0) AS supplierId,
    STATUS,
    ATTR1 AS attribute1,
    ATTR2 AS attribute2,
    ATTR3 AS attribute3,
    ATTR4 AS attribute4,
    ATTR5 AS attribute5,
    QTY AS quantity,
    I.PRODUCTID AS productId,
    NAME,
    DESCN AS description,
    CATEGORY AS categoryId
FROM [{{schema}}].ITEM I
INNER JOIN [{{schema}}].INVENTORY V ON I.ITEMID = V.ITEMID
INNER JOIN [{{schema}}].PRODUCT P ON P.PRODUCTID = I.PRODUCTID
WHERE I.ITEMID = @itemId
";

    public static List<Item> GetItem(IDbConnection connection, string itemId)
        => connection.Query<Item, Product, Item>(
                Sql,
                (item, product) =>
                {
                    item.Product = product;
                    return item;
                },
                new { itemId },
                splitOn: "productId")
            .ToList();
}
```

FILE: GetInventoryQuantity.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    private const string Sql = @"
SELECT QTY AS value
FROM [{{schema}}].INVENTORY
WHERE ITEMID = @itemId
";

    public static List<dynamic> GetInventoryQuantity(IDbConnection connection, string itemId)
        => connection.Query(Sql, new { itemId }).ToList();
}
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
    private const string Sql = @"
SELECT
    ORDERID,
    LINENUM AS lineNumber,
    ITEMID,
    QUANTITY,
    UNITPRICE
FROM [{{schema}}].LINEITEM
WHERE ORDERID = @orderId
";

    public static List<LineItem> GetLineItemsByOrderId(IDbConnection connection, int orderId)
        => connection.Query<LineItem>(Sql, new { orderId }).ToList();
}
```

FILE: GetOrder.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    private const string Sql = @"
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
FROM [{{schema}}].ORDERS
INNER JOIN [{{schema}}].ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
WHERE ORDERS.ORDERID = @orderId
";

    public static List<Order> GetOrder(IDbConnection connection, int orderId)
        => connection.Query<Order>(Sql, new { orderId }).ToList();
}
```

FILE: GetOrdersByUsername.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    private const string Sql = @"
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
FROM [{{schema}}].ORDERS
INNER JOIN [{{schema}}].ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
WHERE ORDERS.USERID = @username
ORDER BY ORDERDATE
";

    public static List<Order> GetOrdersByUsername(IDbConnection connection, string username)
        => connection.Query<Order>(Sql, new { username }).ToList();
}
```

FILE: GetProduct.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
    private const string Sql = @"
SELECT
    PRODUCTID,
    NAME,
    DESCN AS description,
    CATEGORY AS categoryId
FROM [{{schema}}].PRODUCT
WHERE PRODUCTID = @productId
";

    public static List<Product> GetProduct(IDbConnection connection, string productId)
        => connection.Query<Product>(Sql, new { productId }).ToList();
}
```

FILE: GetProductListByCategory.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
    private const string Sql = @"
SELECT
    PRODUCTID,
    NAME,
    DESCN AS description,
    CATEGORY AS categoryId
FROM [{{schema}}].PRODUCT
WHERE CATEGORY = @categoryId
";

    public static List<Product> GetProductListByCategory(IDbConnection connection, string categoryId)
        => connection.Query<Product>(Sql, new { categoryId }).ToList();
}
```

FILE: SearchProductList.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
    private const string Sql = @"
SELECT
    PRODUCTID,
    NAME,
    DESCN AS description,
    CATEGORY AS categoryId
FROM [{{schema}}].PRODUCT
WHERE lower(name) like @keywords
";

    public static List<Product> SearchProductList(IDbConnection connection, string keywords)
        => connection.Query<Product>(Sql, new { keywords }).ToList();
}
```

FILE: GetSequence.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    private const string Sql = @"
SELECT name, nextid
FROM [{{schema}}].sequence
WHERE NAME = @name
";

    public static List<Sequence> GetSequence(IDbConnection connection, Sequence sequence)
        => connection.Query<Sequence>(Sql, new { name = sequence.Name }).ToList();
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: the Java package org.mybatis.jpetstore.domain is kept as the namespace of the entity classes and of the query classes; the query files use it as well.",
    "Only the SELECT statements present in the XML mappers are translated (14 queries). The write methods declared in the Java mapper interfaces (updateAccount, insertAccount, insertProfile, insertSignon, updateProfile, updateSignon, updateInventoryQuantity, insertOrder, insertOrderStatus, insertLineItem, updateSequence) have no statement in the XML, which leaves them out, so they are not translated.",
    "Every query method returns List<TRow>, as the required signature says, including the ones that MyBatis declares as single-object results (getAccountByUsername, getAccountByUsernameAndPassword, getCategory, getItem, getProduct, getSequence, getOrder). MyBatis selectOne would return one object or fail on several rows; the caller takes the first or the single row. The rows returned are the same rows the SQL selects.",
    "The comma-separated FROM lists were already rewritten as INNER JOIN ... ON in the input; the joins are kept as they are. Table references are written as [{{schema}}].TABLE; column qualifiers such as ACCOUNT.EMAIL refer to the unaliased table name, which SQL Server accepts.",
    "Dotted aliases of the input (product.productId, product.name, product.description, product.categoryId) are not column names Dapper can fill. The Item queries use Dapper multi-mapping: Query<Item, Product, Item> with splitOn \"productId\", and the product columns are placed last in the SELECT list. The row set is unchanged; only the column order differs.",
    "Nullable columns mapped to non-nullable primitives in the domain (PROFILE.MYLISTOPT, PROFILE.BANNEROPT, ITEM.SUPPLIER) are wrapped in COALESCE(..., 0) so that a NULL becomes the primitive default, as MyBatis leaves the primitive at its default when the value is null.",
    "The boolean options listOption and bannerOption are read as CAST(COALESCE(column, 0) AS bit), which gives the same truth value as JDBC getBoolean on an int (non-zero is true).",
    "The Java setters that trim (Category.setCategoryId, Item.setItemId, Product.setProductId) are kept as trimming setters. Java String.trim and .NET string.Trim differ only for some control and Unicode whitespace characters.",
    "Entity properties are limited to the columns each query reads, named as the domain names them (for example address1, listOption, supplierId, attribute1, quantity). Not translated because no query reads them: Account.password, Order.lineItems, LineItem.item, LineItem.total, Item.product's other fields beyond the four read, and the Java behaviour (toString, initOrder, addLineItem, calculateTotal, getFormattedOrderDate, constructors with arguments). The parameterless constructor is the one Dapper needs.",
    "Dates: the DATE columns ORDERS.ORDERDATE map to DateTime, instead of the Java LocalDateTime.",
    "getInventoryQuantity returns a projection of one column aliased value, so it returns List<dynamic>, as the rule for projections says. A single int could also be read as List<int>; the dynamic form was chosen because the rule names it.",
    "getOrder and getOrdersByUsername join ORDERSTATUS, which has one row per line status, so one order can produce several rows; the rows are returned as the SQL selects them, as the source's selectOne would fail on several rows.",
    "The <cache /> element of each MyBatis mapper is not translated; Dapper has no statement cache.",
    "The Sequence query takes a Sequence object as its parameter, as the source does, and passes sequence.Name as @name, because the source writes #{name} against that object.",
    "The parameter names of the query methods are the names of the source parameters (username, password, categoryId, productId, keywords, itemId, orderId, sequence); the SQL parameters have the same names with @ in front.",
    "The table SEQUENCE is written unbracketed, as the DDL writes it; the DDL creates it that way.",
    "Dapper matches columns to properties case-insensitively, so columns such as FIRSTNAME, BILLTOFIRSTNAME and ORDERID are read into FirstName, BillToFirstName and OrderId.",
    "Non-nullable database columns are declared as non-nullable C# properties with empty-string initial values; nullable columns are declared string? or decimal?.",
    "Query methods without parameters (getCategoryList) call connection.Query<T>(sql) without a parameter object.",
    "The methods do not open, close or dispose the connection; the caller supplies an open IDbConnection, and no transaction is used.",
    "No file was compiled or run; the translation was written by reading the input and the DDL only."
  ]
}
```