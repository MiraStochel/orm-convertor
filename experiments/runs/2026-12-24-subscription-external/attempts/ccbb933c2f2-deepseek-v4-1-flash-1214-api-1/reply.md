FILE: Account.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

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

public class Category
{
    private string? _categoryId;

    public string? CategoryId
    {
        get => _categoryId;
        set => _categoryId = value?.Trim();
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
    private string? _itemId;

    public string? ItemId
    {
        get => _itemId;
        set => _itemId = value?.Trim();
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
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class LineItem
{
    public int OrderId { get; set; }
    public int LineNumber { get; set; }
    public int Quantity { get; set; }
    public string? ItemId { get; set; }
    public decimal? UnitPrice { get; set; }
    public Item? Item { get; set; }
    public decimal? Total { get; set; }
}
```

FILE: Order.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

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
    public List<LineItem> LineItems { get; set; } = new();
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Product
{
    private string? _productId;

    public string? ProductId
    {
        get => _productId;
        set => _productId = value?.Trim();
    }

    public string? CategoryId { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
}
```

FILE: Sequence.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Sequence
{
    public string? Name { get; set; }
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
    public static List<Account> GetAccountByUsername(IDbConnection connection, string username)
    {
        const string sql = @"
SELECT
      SIGNON.USERNAME AS [username],
      ACCOUNT.EMAIL AS [email],
      ACCOUNT.FIRSTNAME AS [firstName],
      ACCOUNT.LASTNAME AS [lastName],
      ACCOUNT.STATUS AS [status],
      ACCOUNT.ADDR1 AS [address1],
      ACCOUNT.ADDR2 AS [address2],
      ACCOUNT.CITY AS [city],
      ACCOUNT.STATE AS [state],
      ACCOUNT.ZIP AS [zip],
      ACCOUNT.COUNTRY AS [country],
      ACCOUNT.PHONE AS [phone],
      PROFILE.LANGPREF AS [languagePreference],
      PROFILE.FAVCATEGORY AS [favouriteCategoryId],
      ISNULL(CAST(PROFILE.MYLISTOPT AS bit), CAST(0 AS bit)) AS [listOption],
      ISNULL(CAST(PROFILE.BANNEROPT AS bit), CAST(0 AS bit)) AS [bannerOption],
      BANNERDATA.BANNERNAME AS [bannerName]
FROM {{schema}}.ACCOUNT
INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = @username";

        return connection.Query<Account>(sql, new { username }).ToList();
    }
}
```

FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static List<Account> GetAccountByUsernameAndPassword(IDbConnection connection, string username, string password)
    {
        const string sql = @"
SELECT
      SIGNON.USERNAME AS [username],
      ACCOUNT.EMAIL AS [email],
      ACCOUNT.FIRSTNAME AS [firstName],
      ACCOUNT.LASTNAME AS [lastName],
      ACCOUNT.STATUS AS [status],
      ACCOUNT.ADDR1 AS [address1],
      ACCOUNT.ADDR2 AS [address2],
      ACCOUNT.CITY AS [city],
      ACCOUNT.STATE AS [state],
      ACCOUNT.ZIP AS [zip],
      ACCOUNT.COUNTRY AS [country],
      ACCOUNT.PHONE AS [phone],
      PROFILE.LANGPREF AS [languagePreference],
      PROFILE.FAVCATEGORY AS [favouriteCategoryId],
      ISNULL(CAST(PROFILE.MYLISTOPT AS bit), CAST(0 AS bit)) AS [listOption],
      ISNULL(CAST(PROFILE.BANNEROPT AS bit), CAST(0 AS bit)) AS [bannerOption],
      BANNERDATA.BANNERNAME AS [bannerName]
FROM {{schema}}.ACCOUNT
INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = @username
  AND SIGNON.PASSWORD = @password";

        return connection.Query<Account>(sql, new { username, password }).ToList();
    }
}
```

FILE: GetCategory.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    public static List<Category> GetCategory(IDbConnection connection, string categoryId)
    {
        const string sql = @"
SELECT
      CATID AS [categoryId],
      NAME AS [name],
      DESCN AS [description]
FROM {{schema}}.CATEGORY
WHERE CATID = @categoryId";

        return connection.Query<Category>(sql, new { categoryId }).ToList();
    }
}
```

FILE: GetCategoryList.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryListQuery
{
    public static List<Category> GetCategoryList(IDbConnection connection)
    {
        const string sql = @"
SELECT
      CATID AS [categoryId],
      NAME AS [name],
      DESCN AS [description]
FROM {{schema}}.CATEGORY";

        return connection.Query<Category>(sql).ToList();
    }
}
```

FILE: GetItemListByProduct.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    public static List<Item> GetItemListByProduct(IDbConnection connection, string productId)
    {
        const string sql = @"
SELECT
      I.ITEMID AS [itemId],
      LISTPRICE AS [listPrice],
      UNITCOST AS [unitCost],
      ISNULL(SUPPLIER, 0) AS [supplierId],
      I.STATUS AS [status],
      ATTR1 AS [attribute1],
      ATTR2 AS [attribute2],
      ATTR3 AS [attribute3],
      ATTR4 AS [attribute4],
      ATTR5 AS [attribute5]
FROM {{schema}}.ITEM I
INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
WHERE I.PRODUCTID = @productId";

        return connection.Query<Item>(sql, new { productId }).ToList();
    }
}
```

FILE: GetItem.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    public static List<Item> GetItem(IDbConnection connection, string itemId)
    {
        const string sql = @"
SELECT
      I.ITEMID AS [itemId],
      LISTPRICE AS [listPrice],
      UNITCOST AS [unitCost],
      ISNULL(SUPPLIER, 0) AS [supplierId],
      I.STATUS AS [status],
      ATTR1 AS [attribute1],
      ATTR2 AS [attribute2],
      ATTR3 AS [attribute3],
      ATTR4 AS [attribute4],
      ATTR5 AS [attribute5],
      V.QTY AS [quantity]
FROM {{schema}}.ITEM I
INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID
INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
WHERE I.ITEMID = @itemId";

        return connection.Query<Item>(sql, new { itemId }).ToList();
    }
}
```

FILE: GetInventoryQuantity.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    public static List<dynamic> GetInventoryQuantity(IDbConnection connection, string itemId)
    {
        const string sql = @"
SELECT QTY AS [value]
FROM {{schema}}.INVENTORY
WHERE ITEMID = @itemId";

        return connection.Query<dynamic>(sql, new { itemId }).ToList();
    }
}
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
    public static List<LineItem> GetLineItemsByOrderId(IDbConnection connection, int orderId)
    {
        const string sql = @"
SELECT
      ORDERID AS [orderId],
      LINENUM AS [lineNumber],
      ITEMID AS [itemId],
      QUANTITY AS [quantity],
      UNITPRICE AS [unitPrice]
FROM {{schema}}.LINEITEM
WHERE ORDERID = @orderId";

        return connection.Query<LineItem>(sql, new { orderId }).ToList();
    }
}
```

FILE: GetOrder.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    public static List<Order> GetOrder(IDbConnection connection, int orderId)
    {
        const string sql = @"
SELECT
      BILLADDR1 AS [billAddress1],
      BILLADDR2 AS [billAddress2],
      BILLCITY AS [billCity],
      BILLCOUNTRY AS [billCountry],
      BILLSTATE AS [billState],
      BILLTOFIRSTNAME AS [billToFirstName],
      BILLTOLASTNAME AS [billToLastName],
      BILLZIP AS [billZip],
      SHIPADDR1 AS [shipAddress1],
      SHIPADDR2 AS [shipAddress2],
      SHIPCITY AS [shipCity],
      SHIPCOUNTRY AS [shipCountry],
      SHIPSTATE AS [shipState],
      SHIPTOFIRSTNAME AS [shipToFirstName],
      SHIPTOLASTNAME AS [shipToLastName],
      SHIPZIP AS [shipZip],
      CARDTYPE AS [cardType],
      COURIER AS [courier],
      CREDITCARD AS [creditCard],
      EXPRDATE AS [expiryDate],
      LOCALE AS [locale],
      ORDERDATE AS [orderDate],
      ORDERS.ORDERID AS [orderId],
      TOTALPRICE AS [totalPrice],
      USERID AS [username],
      STATUS AS [status]
FROM {{schema}}.ORDERS
INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
WHERE ORDERS.ORDERID = @orderId";

        return connection.Query<Order>(sql, new { orderId }).ToList();
    }
}
```

FILE: GetOrdersByUsername.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    public static List<Order> GetOrdersByUsername(IDbConnection connection, string username)
    {
        const string sql = @"
SELECT
      BILLADDR1 AS [billAddress1],
      BILLADDR2 AS [billAddress2],
      BILLCITY AS [billCity],
      BILLCOUNTRY AS [billCountry],
      BILLSTATE AS [billState],
      BILLTOFIRSTNAME AS [billToFirstName],
      BILLTOLASTNAME AS [billToLastName],
      BILLZIP AS [billZip],
      SHIPADDR1 AS [shipAddress1],
      SHIPADDR2 AS [shipAddress2],
      SHIPCITY AS [shipCity],
      SHIPCOUNTRY AS [shipCountry],
      SHIPSTATE AS [shipState],
      SHIPTOFIRSTNAME AS [shipToFirstName],
      SHIPTOLASTNAME AS [shipToLastName],
      SHIPZIP AS [shipZip],
      CARDTYPE AS [cardType],
      COURIER AS [courier],
      CREDITCARD AS [creditCard],
      EXPRDATE AS [expiryDate],
      LOCALE AS [locale],
      ORDERDATE AS [orderDate],
      ORDERS.ORDERID AS [orderId],
      TOTALPRICE AS [totalPrice],
      USERID AS [username],
      STATUS AS [status]
FROM {{schema}}.ORDERS
INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
WHERE ORDERS.USERID = @username
ORDER BY ORDERDATE";

        return connection.Query<Order>(sql, new { username }).ToList();
    }
}
```

FILE: GetProduct.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
    public static List<Product> GetProduct(IDbConnection connection, string productId)
    {
        const string sql = @"
SELECT
      PRODUCTID AS [productId],
      NAME AS [name],
      DESCN AS [description],
      CATEGORY AS [categoryId]
FROM {{schema}}.PRODUCT
WHERE PRODUCTID = @productId";

        return connection.Query<Product>(sql, new { productId }).ToList();
    }
}
```

FILE: GetProductListByCategory.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
    public static List<Product> GetProductListByCategory(IDbConnection connection, string categoryId)
    {
        const string sql = @"
SELECT
      PRODUCTID AS [productId],
      NAME AS [name],
      DESCN AS [description],
      CATEGORY AS [categoryId]
FROM {{schema}}.PRODUCT
WHERE CATEGORY = @categoryId";

        return connection.Query<Product>(sql, new { categoryId }).ToList();
    }
}
```

FILE: SearchProductList.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
    public static List<Product> SearchProductList(IDbConnection connection, string keywords)
    {
        const string sql = @"
SELECT
      PRODUCTID AS [productId],
      NAME AS [name],
      DESCN AS [description],
      CATEGORY AS [categoryId]
FROM {{schema}}.PRODUCT
WHERE LOWER(NAME) LIKE @keywords";

        return connection.Query<Product>(sql, new { keywords }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Query method names use the PascalCase names shown in the caller's 'How the query is called' section; parameter names retain their source spellings.",
    "The C# namespace is the Java package namespace org.mybatis.jpetstore.domain, used consistently by entity and query files.",
    "Sequence.java is translated as an entity, but SequenceMapper.getSequence and all insert/update mapper statements are not translated as query files because they are not among the queries the caller runs and their calling conventions are not specified.",
    "MyBatis primitive int-to-boolean and null-to-zero behavior is preserved with SQL bit conversions for listOption/bannerOption and ISNULL for Item.supplierId.",
    "The nested product fields selected by the original Item queries are not projected because the caller does not read Item.Product; joins affecting row membership are retained.",
    "Dapper's default case-insensitive column-to-property matching is relied on, with explicit aliases matching the entity property names."
  ]
}
```