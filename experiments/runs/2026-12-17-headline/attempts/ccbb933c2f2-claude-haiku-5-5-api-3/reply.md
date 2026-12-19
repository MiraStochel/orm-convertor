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
    public int? ListOption { get; set; }
    public int? BannerOption { get; set; }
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

    public int? SupplierId { get; set; }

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

FILE: AccountMapper_getAccountByUsername.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class AccountMapper_getAccountByUsername
{
    public static List<Account> getAccountByUsername(IDbConnection connection, string username)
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
            FROM [{{schema}}].[account] AS ACCOUNT
            INNER JOIN [{{schema}}].[signon] AS SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
            INNER JOIN [{{schema}}].[profile] AS PROFILE ON PROFILE.USERID = ACCOUNT.USERID
            INNER JOIN [{{schema}}].[bannerdata] AS BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
            WHERE ACCOUNT.USERID = @username
            """;

        return connection.Query<Account>(sql, new { username }).ToList();
    }
}
```

FILE: AccountMapper_getAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class AccountMapper_getAccountByUsernameAndPassword
{
    public static List<Account> getAccountByUsernameAndPassword(IDbConnection connection, string username, string password)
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
            FROM [{{schema}}].[account] AS ACCOUNT
            INNER JOIN [{{schema}}].[signon] AS SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
            INNER JOIN [{{schema}}].[profile] AS PROFILE ON PROFILE.USERID = ACCOUNT.USERID
            INNER JOIN [{{schema}}].[bannerdata] AS BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
            WHERE ACCOUNT.USERID = @username
              AND SIGNON.PASSWORD = @password
            """;

        return connection.Query<Account>(sql, new { username, password }).ToList();
    }
}
```

FILE: CategoryMapper_getCategory.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class CategoryMapper_getCategory
{
    public static List<Category> getCategory(IDbConnection connection, string categoryId)
    {
        const string sql = """
            SELECT
              CATID AS categoryId,
              NAME,
              DESCN AS description
            FROM [{{schema}}].[category]
            WHERE CATID = @categoryId
            """;

        return connection.Query<Category>(sql, new { categoryId }).ToList();
    }
}
```

FILE: CategoryMapper_getCategoryList.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class CategoryMapper_getCategoryList
{
    public static List<Category> getCategoryList(IDbConnection connection)
    {
        const string sql = """
            SELECT
              CATID AS categoryId,
              NAME,
              DESCN AS description
            FROM [{{schema}}].[category]
            """;

        return connection.Query<Category>(sql).ToList();
    }
}
```

FILE: ItemMapper_getItemListByProduct.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class ItemMapper_getItemListByProduct
{
    public static List<Item> getItemListByProduct(IDbConnection connection, string productId)
    {
        const string sql = """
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
              I.PRODUCTID AS ProductId,
              NAME AS Name,
              DESCN AS Description,
              CATEGORY AS CategoryId
            FROM [{{schema}}].[item] AS I
            INNER JOIN [{{schema}}].[product] AS P ON P.PRODUCTID = I.PRODUCTID
            WHERE I.PRODUCTID = @productId
            """;

        return connection.Query<Item, Product, Item>(
            sql,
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

FILE: ItemMapper_getItem.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class ItemMapper_getItem
{
    public static List<Item> getItem(IDbConnection connection, string itemId)
    {
        const string sql = """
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
              QTY AS quantity,
              I.PRODUCTID AS ProductId,
              NAME AS Name,
              DESCN AS Description,
              CATEGORY AS CategoryId
            FROM [{{schema}}].[item] AS I
            INNER JOIN [{{schema}}].[inventory] AS V ON I.ITEMID = V.ITEMID
            INNER JOIN [{{schema}}].[product] AS P ON P.PRODUCTID = I.PRODUCTID
            WHERE I.ITEMID = @itemId
            """;

        return connection.Query<Item, Product, Item>(
            sql,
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

FILE: ItemMapper_getInventoryQuantity.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class ItemMapper_getInventoryQuantity
{
    public static List<dynamic> getInventoryQuantity(IDbConnection connection, string itemId)
    {
        const string sql = """
            SELECT QTY AS value
            FROM [{{schema}}].[inventory]
            WHERE ITEMID = @itemId
            """;

        return connection.Query<dynamic>(sql, new { itemId }).ToList();
    }
}
```

FILE: LineItemMapper_getLineItemsByOrderId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class LineItemMapper_getLineItemsByOrderId
{
    public static List<LineItem> getLineItemsByOrderId(IDbConnection connection, int orderId)
    {
        const string sql = """
            SELECT
              ORDERID,
              LINENUM AS lineNumber,
              ITEMID,
              QUANTITY,
              UNITPRICE
            FROM [{{schema}}].[lineitem]
            WHERE ORDERID = @orderId
            """;

        return connection.Query<LineItem>(sql, new { orderId }).ToList();
    }
}
```

FILE: OrderMapper_getOrder.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class OrderMapper_getOrder
{
    public static List<Order> getOrder(IDbConnection connection, int orderId)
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
            FROM [{{schema}}].[orders] AS ORDERS
            INNER JOIN [{{schema}}].[orderstatus] AS ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
            WHERE ORDERS.ORDERID = @orderId
            """;

        return connection.Query<Order>(sql, new { orderId }).ToList();
    }
}
```

FILE: OrderMapper_getOrdersByUsername.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class OrderMapper_getOrdersByUsername
{
    public static List<Order> getOrdersByUsername(IDbConnection connection, string username)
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
            FROM [{{schema}}].[orders] AS ORDERS
            INNER JOIN [{{schema}}].[orderstatus] AS ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
            WHERE ORDERS.USERID = @username
            ORDER BY ORDERDATE
            """;

        return connection.Query<Order>(sql, new { username }).ToList();
    }
}
```

FILE: ProductMapper_getProduct.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class ProductMapper_getProduct
{
    public static List<Product> getProduct(IDbConnection connection, string productId)
    {
        const string sql = """
            SELECT
              PRODUCTID,
              NAME,
              DESCN as description,
              CATEGORY as categoryId
            FROM [{{schema}}].[product]
            WHERE PRODUCTID = @productId
            """;

        return connection.Query<Product>(sql, new { productId }).ToList();
    }
}
```

FILE: ProductMapper_getProductListByCategory.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class ProductMapper_getProductListByCategory
{
    public static List<Product> getProductListByCategory(IDbConnection connection, string categoryId)
    {
        const string sql = """
            SELECT
              PRODUCTID,
              NAME,
              DESCN as description,
              CATEGORY as categoryId
            FROM [{{schema}}].[product]
            WHERE CATEGORY = @categoryId
            """;

        return connection.Query<Product>(sql, new { categoryId }).ToList();
    }
}
```

FILE: ProductMapper_searchProductList.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class ProductMapper_searchProductList
{
    public static List<Product> searchProductList(IDbConnection connection, string keywords)
    {
        const string sql = """
            SELECT
              PRODUCTID,
              NAME,
              DESCN as description,
              CATEGORY as categoryId
            FROM [{{schema}}].[product]
            WHERE lower(name) like @keywords
            """;

        return connection.Query<Product>(sql, new { keywords }).ToList();
    }
}
```

FILE: SequenceMapper_getSequence.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.mybatis.jpetstore.domain;

public static class SequenceMapper_getSequence
{
    public static List<Sequence> getSequence(IDbConnection connection, Sequence sequence)
    {
        const string sql = """
            SELECT name, nextid
            FROM [{{schema}}].[sequence]
            WHERE name = @name
            """;

        return connection.Query<Sequence>(sql, new { name = sequence.Name }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace of every file is org.mybatis.jpetstore.domain, the Java package of the input. Entities and query files share it, so the query files need no using for the entities.",
    "Each query file holds one public static class named <Mapper>_<query> with one method named after the query, keeping the input spelling. The class name differs from the method name because C# forbids a member with the name of its enclosing type.",
    "Write statements have no SQL in the input: AccountMapper.xml, ItemMapper.xml, LineItemMapper.xml, OrderMapper.xml and SequenceMapper.xml leave them out. The interface methods insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, updateInventoryQuantity, insertLineItem, insertOrder, insertOrderStatus and updateSequence are therefore not translated; no query file exists for them.",
    "Every query returns List<TRow>, as the required signature demands. MyBatis returns a single object for getAccountByUsername, getAccountByUsernameAndPassword, getCategory, getProduct, getItem, getInventoryQuantity, getOrder and getSequence; the translation returns every matching row in a list, and the caller takes the first. MyBatis would fail on several rows for the single-object queries.",
    "getInventoryQuantity returns a single int in MyBatis. It is a projection with the column alias value, so it returns List<dynamic>.",
    "getSequence takes the Sequence object as its source parameter, as the mapper interface declares it. The SQL parameter @name is bound from sequence.Name, since the source SQL reads #{name}.",
    "getAccountByUsernameAndPassword binds @username and @password from its two parameters, which the Java interface names with @Param.",
    "Entity properties follow the columns the queries read, as the rule requires. Nullable columns map to nullable C# types: nullable varchar to string?, nullable int to int?, nullable decimal to decimal?. Not-null varchar maps to string with an empty default. The date column maps to DateTime.",
    "The Java boolean listOption and bannerOption become int? ListOption and int? BannerOption, because the columns MYLISTOPT and BANNEROPT are int and the rule types properties after the columns. MyBatis would have converted them to boolean.",
    "The Java int supplierId becomes int? SupplierId, because the column SUPPLIER is a nullable int.",
    "Account.password is not read by any query and is left out of the entity. Order.lineItems, LineItem.item and LineItem.total are not columns and are left out. Item.quantity is kept because getItem reads QTY into it; getItemListByProduct leaves it at 0, as MyBatis does.",
    "The domain behaviour of the Java classes (toString, initOrder, addLineItem, calculateTotal, getFormattedOrderDate, the constructors that take other domain objects) is not data access and is not translated.",
    "The setters that trim (Category.categoryId, Item.itemId, Product.productId) are kept as trimming setters in the entity classes; Dapper calls the setters, as MyBatis does.",
    "The nested result of Item.product is built by Dapper multi-mapping, Query<Item, Product, Item> with splitOn \"ProductId\". For this the product columns are placed after the item columns in the SELECT lists of getItem and getItemListByProduct. Only the column order changes; the rows stay the same.",
    "Dapper maps result columns to properties by case-insensitive name, so the aliases of the input (for example billAddress1, favouriteCategoryId) keep working.",
    "Every table is written as [{{schema}}].[table] with a table alias, so the qualified column references of the input (ACCOUNT.EMAIL, ORDERS.ORDERID and so on) keep working. The table sequence is bracketed.",
    "The joins are the INNER JOIN ... ON forms that the input already uses; the conditions, the WHERE clauses and the ORDER BY are kept as they are.",
    "The MyBatis second-level cache (<cache />) has no counterpart in Dapper and is not translated; each call goes to the database.",
    "Parameters are passed as anonymous objects, so each parameter name matches the @name of the SQL text. Dapper sends strings as nvarchar, and comparing them to the varchar columns follows SQL Server's implicit conversion rules.",
    "The connection is the caller's: the methods do not open, close or transact it."
  ]
}
```