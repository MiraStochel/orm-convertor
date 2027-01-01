FILE: Account.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Account
{
    public string Username { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string? Status { get; set; }
    public string Address1 { get; set; } = null!;
    public string? Address2 { get; set; }
    public string City { get; set; } = null!;
    public string State { get; set; } = null!;
    public string Zip { get; set; } = null!;
    public string Country { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string LanguagePreference { get; set; } = null!;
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
    private string _categoryId = null!;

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
    private string _itemId = null!;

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

    public string ItemId { get; set; } = null!;

    public decimal UnitPrice { get; set; }
}
```

FILE: Order.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Order
{
    public int OrderId { get; set; }

    public string Username { get; set; } = null!;

    public DateTime OrderDate { get; set; }

    public string ShipAddress1 { get; set; } = null!;

    public string? ShipAddress2 { get; set; }

    public string ShipCity { get; set; } = null!;

    public string ShipState { get; set; } = null!;

    public string ShipZip { get; set; } = null!;

    public string ShipCountry { get; set; } = null!;

    public string BillAddress1 { get; set; } = null!;

    public string? BillAddress2 { get; set; }

    public string BillCity { get; set; } = null!;

    public string BillState { get; set; } = null!;

    public string BillZip { get; set; } = null!;

    public string BillCountry { get; set; } = null!;

    public string Courier { get; set; } = null!;

    public decimal TotalPrice { get; set; }

    public string BillToFirstName { get; set; } = null!;

    public string BillToLastName { get; set; } = null!;

    public string ShipToFirstName { get; set; } = null!;

    public string ShipToLastName { get; set; } = null!;

    public string CreditCard { get; set; } = null!;

    public string ExpiryDate { get; set; } = null!;

    public string CardType { get; set; } = null!;

    public string Locale { get; set; } = null!;

    public string Status { get; set; } = null!;
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Product
{
    private string _productId = null!;

    public string ProductId
    {
        get => _productId;
        set => _productId = value.Trim();
    }

    public string CategoryId { get; set; } = null!;

    public string? Name { get; set; }

    public string? Description { get; set; }
}
```

FILE: Sequence.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Sequence
{
    public string Name { get; set; } = null!;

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
    private const string Sql = """
        SELECT
            [SIGNON].[USERNAME] AS [username],
            [ACCOUNT].[EMAIL] AS [email],
            [ACCOUNT].[FIRSTNAME] AS [firstName],
            [ACCOUNT].[LASTNAME] AS [lastName],
            [ACCOUNT].[STATUS] AS [status],
            [ACCOUNT].[ADDR1] AS [address1],
            [ACCOUNT].[ADDR2] AS [address2],
            [ACCOUNT].[CITY] AS [city],
            [ACCOUNT].[STATE] AS [state],
            [ACCOUNT].[ZIP] AS [zip],
            [ACCOUNT].[COUNTRY] AS [country],
            [ACCOUNT].[PHONE] AS [phone],
            [PROFILE].[LANGPREF] AS [languagePreference],
            [PROFILE].[FAVCATEGORY] AS [favouriteCategoryId],
            CAST(CASE WHEN ISNULL([PROFILE].[MYLISTOPT], 0) <> 0 THEN 1 ELSE 0 END AS bit) AS [listOption],
            CAST(CASE WHEN ISNULL([PROFILE].[BANNEROPT], 0) <> 0 THEN 1 ELSE 0 END AS bit) AS [bannerOption],
            [BANNERDATA].[BANNERNAME] AS [bannerName]
        FROM [{{schema}}].[ACCOUNT]
        INNER JOIN [{{schema}}].[SIGNON] ON [SIGNON].[USERNAME] = [ACCOUNT].[USERID]
        INNER JOIN [{{schema}}].[PROFILE] ON [PROFILE].[USERID] = [ACCOUNT].[USERID]
        INNER JOIN [{{schema}}].[BANNERDATA] ON [PROFILE].[FAVCATEGORY] = [BANNERDATA].[FAVCATEGORY]
        WHERE [ACCOUNT].[USERID] = @username
        """;

    public static List<Account> GetAccountByUsername(IDbConnection connection, string username)
    {
        return connection.Query<Account>(Sql, new { username }).ToList();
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
    private const string Sql = """
        SELECT
            [SIGNON].[USERNAME] AS [username],
            [ACCOUNT].[EMAIL] AS [email],
            [ACCOUNT].[FIRSTNAME] AS [firstName],
            [ACCOUNT].[LASTNAME] AS [lastName],
            [ACCOUNT].[STATUS] AS [status],
            [ACCOUNT].[ADDR1] AS [address1],
            [ACCOUNT].[ADDR2] AS [address2],
            [ACCOUNT].[CITY] AS [city],
            [ACCOUNT].[STATE] AS [state],
            [ACCOUNT].[ZIP] AS [zip],
            [ACCOUNT].[COUNTRY] AS [country],
            [ACCOUNT].[PHONE] AS [phone],
            [PROFILE].[LANGPREF] AS [languagePreference],
            [PROFILE].[FAVCATEGORY] AS [favouriteCategoryId],
            CAST(CASE WHEN ISNULL([PROFILE].[MYLISTOPT], 0) <> 0 THEN 1 ELSE 0 END AS bit) AS [listOption],
            CAST(CASE WHEN ISNULL([PROFILE].[BANNEROPT], 0) <> 0 THEN 1 ELSE 0 END AS bit) AS [bannerOption],
            [BANNERDATA].[BANNERNAME] AS [bannerName]
        FROM [{{schema}}].[ACCOUNT]
        INNER JOIN [{{schema}}].[SIGNON] ON [SIGNON].[USERNAME] = [ACCOUNT].[USERID]
        INNER JOIN [{{schema}}].[PROFILE] ON [PROFILE].[USERID] = [ACCOUNT].[USERID]
        INNER JOIN [{{schema}}].[BANNERDATA] ON [PROFILE].[FAVCATEGORY] = [BANNERDATA].[FAVCATEGORY]
        WHERE [ACCOUNT].[USERID] = @username
          AND [SIGNON].[PASSWORD] = @password
        """;

    public static List<Account> GetAccountByUsernameAndPassword(IDbConnection connection, string username, string password)
    {
        return connection.Query<Account>(Sql, new { username, password }).ToList();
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
    private const string Sql = """
        SELECT
            [CATID] AS [categoryId],
            [NAME] AS [name],
            [DESCN] AS [description]
        FROM [{{schema}}].[CATEGORY]
        WHERE [CATID] = @categoryId
        """;

    public static List<Category> GetCategory(IDbConnection connection, string categoryId)
    {
        return connection.Query<Category>(Sql, new { categoryId }).ToList();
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
    private const string Sql = """
        SELECT
            [CATID] AS [categoryId],
            [NAME] AS [name],
            [DESCN] AS [description]
        FROM [{{schema}}].[CATEGORY]
        """;

    public static List<Category> GetCategoryList(IDbConnection connection)
    {
        return connection.Query<Category>(Sql).ToList();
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
    private const string Sql = """
        SELECT
            [I].[ITEMID] AS [itemId],
            [I].[LISTPRICE] AS [listPrice],
            [I].[UNITCOST] AS [unitCost],
            ISNULL([I].[SUPPLIER], 0) AS [supplierId],
            [I].[STATUS] AS [status],
            [I].[ATTR1] AS [attribute1],
            [I].[ATTR2] AS [attribute2],
            [I].[ATTR3] AS [attribute3],
            [I].[ATTR4] AS [attribute4],
            [I].[ATTR5] AS [attribute5]
        FROM [{{schema}}].[ITEM] AS [I]
        INNER JOIN [{{schema}}].[PRODUCT] AS [P] ON [P].[PRODUCTID] = [I].[PRODUCTID]
        WHERE [I].[PRODUCTID] = @productId
        """;

    public static List<Item> GetItemListByProduct(IDbConnection connection, string productId)
    {
        return connection.Query<Item>(Sql, new { productId }).ToList();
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
    private const string Sql = """
        SELECT
            [I].[ITEMID] AS [itemId],
            [I].[LISTPRICE] AS [listPrice],
            [I].[UNITCOST] AS [unitCost],
            ISNULL([I].[SUPPLIER], 0) AS [supplierId],
            [I].[STATUS] AS [status],
            [I].[ATTR1] AS [attribute1],
            [I].[ATTR2] AS [attribute2],
            [I].[ATTR3] AS [attribute3],
            [I].[ATTR4] AS [attribute4],
            [I].[ATTR5] AS [attribute5],
            [V].[QTY] AS [quantity]
        FROM [{{schema}}].[ITEM] AS [I]
        INNER JOIN [{{schema}}].[INVENTORY] AS [V] ON [I].[ITEMID] = [V].[ITEMID]
        INNER JOIN [{{schema}}].[PRODUCT] AS [P] ON [P].[PRODUCTID] = [I].[PRODUCTID]
        WHERE [I].[ITEMID] = @itemId
        """;

    public static List<Item> GetItem(IDbConnection connection, string itemId)
    {
        return connection.Query<Item>(Sql, new { itemId }).ToList();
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
    private const string Sql = """
        SELECT [QTY] AS [value]
        FROM [{{schema}}].[INVENTORY]
        WHERE [ITEMID] = @itemId
        """;

    public static List<dynamic> GetInventoryQuantity(IDbConnection connection, string itemId)
    {
        return connection.Query<dynamic>(Sql, new { itemId }).ToList();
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
    private const string Sql = """
        SELECT
            [ORDERID] AS [orderId],
            [LINENUM] AS [lineNumber],
            [ITEMID] AS [itemId],
            [QUANTITY] AS [quantity],
            [UNITPRICE] AS [unitPrice]
        FROM [{{schema}}].[LINEITEM]
        WHERE [ORDERID] = @orderId
        """;

    public static List<LineItem> GetLineItemsByOrderId(IDbConnection connection, int orderId)
    {
        return connection.Query<LineItem>(Sql, new { orderId }).ToList();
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
    private const string Sql = """
        SELECT
            [ORDERS].[BILLADDR1] AS [billAddress1],
            [ORDERS].[BILLADDR2] AS [billAddress2],
            [ORDERS].[BILLCITY] AS [billCity],
            [ORDERS].[BILLCOUNTRY] AS [billCountry],
            [ORDERS].[BILLSTATE] AS [billState],
            [ORDERS].[BILLTOFIRSTNAME] AS [billToFirstName],
            [ORDERS].[BILLTOLASTNAME] AS [billToLastName],
            [ORDERS].[BILLZIP] AS [billZip],
            [ORDERS].[SHIPADDR1] AS [shipAddress1],
            [ORDERS].[SHIPADDR2] AS [shipAddress2],
            [ORDERS].[SHIPCITY] AS [shipCity],
            [ORDERS].[SHIPCOUNTRY] AS [shipCountry],
            [ORDERS].[SHIPSTATE] AS [shipState],
            [ORDERS].[SHIPTOFIRSTNAME] AS [shipToFirstName],
            [ORDERS].[SHIPTOLASTNAME] AS [shipToLastName],
            [ORDERS].[SHIPZIP] AS [shipZip],
            [ORDERS].[CARDTYPE] AS [cardType],
            [ORDERS].[COURIER] AS [courier],
            [ORDERS].[CREDITCARD] AS [creditCard],
            [ORDERS].[EXPRDATE] AS [expiryDate],
            [ORDERS].[LOCALE] AS [locale],
            [ORDERS].[ORDERDATE] AS [orderDate],
            [ORDERS].[ORDERID] AS [orderId],
            [ORDERS].[TOTALPRICE] AS [totalPrice],
            [ORDERS].[USERID] AS [username],
            [ORDERSTATUS].[STATUS] AS [status]
        FROM [{{schema}}].[ORDERS]
        INNER JOIN [{{schema}}].[ORDERSTATUS] ON [ORDERS].[ORDERID] = [ORDERSTATUS].[ORDERID]
        WHERE [ORDERS].[ORDERID] = @orderId
        """;

    public static List<Order> GetOrder(IDbConnection connection, int orderId)
    {
        return connection.Query<Order>(Sql, new { orderId }).ToList();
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
    private const string Sql = """
        SELECT
            [ORDERS].[BILLADDR1] AS [billAddress1],
            [ORDERS].[BILLADDR2] AS [billAddress2],
            [ORDERS].[BILLCITY] AS [billCity],
            [ORDERS].[BILLCOUNTRY] AS [billCountry],
            [ORDERS].[BILLSTATE] AS [billState],
            [ORDERS].[BILLTOFIRSTNAME] AS [billToFirstName],
            [ORDERS].[BILLTOLASTNAME] AS [billToLastName],
            [ORDERS].[BILLZIP] AS [billZip],
            [ORDERS].[SHIPADDR1] AS [shipAddress1],
            [ORDERS].[SHIPADDR2] AS [shipAddress2],
            [ORDERS].[SHIPCITY] AS [shipCity],
            [ORDERS].[SHIPCOUNTRY] AS [shipCountry],
            [ORDERS].[SHIPSTATE] AS [shipState],
            [ORDERS].[SHIPTOFIRSTNAME] AS [shipToFirstName],
            [ORDERS].[SHIPTOLASTNAME] AS [shipToLastName],
            [ORDERS].[SHIPZIP] AS [shipZip],
            [ORDERS].[CARDTYPE] AS [cardType],
            [ORDERS].[COURIER] AS [courier],
            [ORDERS].[CREDITCARD] AS [creditCard],
            [ORDERS].[EXPRDATE] AS [expiryDate],
            [ORDERS].[LOCALE] AS [locale],
            [ORDERS].[ORDERDATE] AS [orderDate],
            [ORDERS].[ORDERID] AS [orderId],
            [ORDERS].[TOTALPRICE] AS [totalPrice],
            [ORDERS].[USERID] AS [username],
            [ORDERSTATUS].[STATUS] AS [status]
        FROM [{{schema}}].[ORDERS]
        INNER JOIN [{{schema}}].[ORDERSTATUS] ON [ORDERS].[ORDERID] = [ORDERSTATUS].[ORDERID]
        WHERE [ORDERS].[USERID] = @username
        ORDER BY [ORDERS].[ORDERDATE]
        """;

    public static List<Order> GetOrdersByUsername(IDbConnection connection, string username)
    {
        return connection.Query<Order>(Sql, new { username }).ToList();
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
    private const string Sql = """
        SELECT
            [PRODUCTID] AS [productId],
            [NAME] AS [name],
            [DESCN] AS [description],
            [CATEGORY] AS [categoryId]
        FROM [{{schema}}].[PRODUCT]
        WHERE [PRODUCTID] = @productId
        """;

    public static List<Product> GetProduct(IDbConnection connection, string productId)
    {
        return connection.Query<Product>(Sql, new { productId }).ToList();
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
    private const string Sql = """
        SELECT
            [PRODUCTID] AS [productId],
            [NAME] AS [name],
            [DESCN] AS [description],
            [CATEGORY] AS [categoryId]
        FROM [{{schema}}].[PRODUCT]
        WHERE [CATEGORY] = @categoryId
        """;

    public static List<Product> GetProductListByCategory(IDbConnection connection, string categoryId)
    {
        return connection.Query<Product>(Sql, new { categoryId }).ToList();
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
    private const string Sql = """
        SELECT
            [PRODUCTID] AS [productId],
            [NAME] AS [name],
            [DESCN] AS [description],
            [CATEGORY] AS [categoryId]
        FROM [{{schema}}].[PRODUCT]
        WHERE LOWER([NAME]) LIKE @keywords
        """;

    public static List<Product> SearchProductList(IDbConnection connection, string keywords)
    {
        return connection.Query<Product>(Sql, new { keywords }).ToList();
    }
}
```

FILE: GetSequence.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    private const string Sql = """
        SELECT
            [name] AS [name],
            [nextid] AS [nextId]
        FROM [{{schema}}].[SEQUENCE]
        WHERE [name] = @name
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
  "model": "Claude (Anthropic), Claude Opus 4 family; exact version not verified",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity and query files use the namespace of the input's Java package, org.mybatis.jpetstore.domain, since the input has one; the Shop example was not used.",
    "Each query file holds one static class named <QueryName>Query with the method named as in the input; the insert and update methods, and updateInventoryQuantity, are writes and were not translated; GetSequence was translated as a read query although the caller does not list it.",
    "Nested Product data of Item (product.productId, product.name, product.description, product.categoryId) and the lineItems list of Order and the total of LineItem are not mapped, because the required field lists do not include them.",
    "Boolean properties ListOption and BannerOption are read as bit values computed in SQL (non-zero gives 1, NULL gives 0), matching MyBatis mapping of int to boolean and primitive default false.",
    "Nullable SUPPLIER is read with ISNULL(..., 0), matching MyBatis leaving the primitive int at 0 for NULL.",
    "Category.CategoryId, Item.ItemId and Product.ProductId trim their values in the setter, as the Java setters do.",
    "Nullable columns map to nullable C# types (string?, decimal?); not-null columns map to non-nullable types initialised with null! to avoid default-value differences.",
    "Dapper matches columns to properties case-insensitively; every SQL column is aliased to the exact property name.",
    "Every table name and column is bracketed, and the schema placeholder is written as [{{schema}}] in every table reference.",
    "Parameters are passed as strings or int, so Dapper sends them as the same SQL types MyBatis sends through JDBC; the keywords parameter is passed unchanged, with no wildcards added, as in the source.",
    "GetInventoryQuantity returns List<dynamic> rows with the single column value, as the required projection says, rather than a plain int.",
    "The MyBatis second-level cache (<cache />) is not translated; Dapper has no cache, so the translation always reads from the database.",
    "The ORDER BY of GetOrdersByUsername is kept as in the source; rows with equal order dates have no defined order in either version.",
    "The Password property of Account is kept although no query reads it, because the input class has it."
  ]
}
```