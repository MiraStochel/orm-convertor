FILE: Account.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Account
{
    public string? Username { get; set; }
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
    public string? LanguagePreference { get; set; }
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

    public string? ItemId { get; set; }

    public int Quantity { get; set; }

    public decimal? UnitPrice { get; set; }
}
```

FILE: Order.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Order
{
    public string? BillAddress1 { get; set; }

    public string? BillAddress2 { get; set; }

    public string? BillCity { get; set; }

    public string? BillCountry { get; set; }

    public string? BillState { get; set; }

    public string? BillToFirstName { get; set; }

    public string? BillToLastName { get; set; }

    public string? BillZip { get; set; }

    public string? ShipAddress1 { get; set; }

    public string? ShipAddress2 { get; set; }

    public string? ShipCity { get; set; }

    public string? ShipCountry { get; set; }

    public string? ShipState { get; set; }

    public string? ShipToFirstName { get; set; }

    public string? ShipToLastName { get; set; }

    public string? ShipZip { get; set; }

    public string? CardType { get; set; }

    public string? Courier { get; set; }

    public string? CreditCard { get; set; }

    public string? ExpiryDate { get; set; }

    public string? Locale { get; set; }

    public DateTime OrderDate { get; set; }

    public int OrderId { get; set; }

    public decimal? TotalPrice { get; set; }

    public string? Username { get; set; }

    public string? Status { get; set; }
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

FILE: GetAccountByUsernameQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameQuery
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

FILE: GetAccountByUsernameAndPasswordQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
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

FILE: GetCategoryQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    public static List<Category> getCategory(IDbConnection connection, string categoryId)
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

FILE: GetCategoryListQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryListQuery
{
    public static List<Category> getCategoryList(IDbConnection connection)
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

FILE: GetItemListByProductQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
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
              NAME AS name,
              DESCN AS description,
              CATEGORY AS categoryId
            FROM {{schema}}.ITEM I
            INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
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

FILE: GetItemQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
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
              NAME AS name,
              DESCN AS description,
              CATEGORY AS categoryId
            FROM {{schema}}.ITEM I
            INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID
            INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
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

FILE: GetInventoryQuantityQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    public static List<int> getInventoryQuantity(IDbConnection connection, string itemId)
    {
        const string sql = """
            SELECT QTY AS value
            FROM {{schema}}.INVENTORY
            WHERE ITEMID = @itemId
            """;
        return connection.Query<int>(sql, new { itemId }).ToList();
    }
}
```

FILE: GetLineItemsByOrderIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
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
            FROM {{schema}}.LINEITEM
            WHERE ORDERID = @orderId
            """;
        return connection.Query<LineItem>(sql, new { orderId }).ToList();
    }
}
```

FILE: GetOrderQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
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
            FROM {{schema}}.ORDERS
            INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
            WHERE ORDERS.ORDERID = @orderId
            """;
        return connection.Query<Order>(sql, new { orderId }).ToList();
    }
}
```

FILE: GetOrdersByUsernameQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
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
            FROM {{schema}}.ORDERS
            INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
            WHERE ORDERS.USERID = @username
            ORDER BY ORDERDATE
            """;
        return connection.Query<Order>(sql, new { username }).ToList();
    }
}
```

FILE: GetProductQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
    public static List<Product> getProduct(IDbConnection connection, string productId)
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

FILE: GetProductListByCategoryQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
    public static List<Product> getProductListByCategory(IDbConnection connection, string categoryId)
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

FILE: SearchProductListQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
    public static List<Product> searchProductList(IDbConnection connection, string keywords)
    {
        const string sql = """
            SELECT
              PRODUCTID,
              NAME,
              DESCN as description,
              CATEGORY as categoryId
            FROM {{schema}}.PRODUCT
            WHERE lower(name) like @keywords
            """;
        return connection.Query<Product>(sql, new { keywords }).ToList();
    }
}
```

FILE: GetSequenceQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    public static List<Sequence> getSequence(IDbConnection connection, Sequence sequence)
    {
        const string sql = """
            SELECT name, nextid
            FROM {{schema}}.SEQUENCE
            WHERE NAME = @name
            """;
        return connection.Query<Sequence>(sql, new { name = sequence.Name }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the SELECT statements of the mapper XML files were translated. The write statements (insertAccount, updateAccount, insertProfile, updateProfile, insertSignon, updateSignon, updateInventoryQuantity, insertLineItem, insertOrder, insertOrderStatus, updateSequence) are absent from the XML, so no SQL exists for them and none was written.",
    "The Java mapper interfaces and the MyBatis <cache /> elements have no Dapper counterpart and were not translated as files; each interface method that has SQL is represented by one query file.",
    "The domain classes were translated into entity classes containing only the properties that the queries read. Java-only members (Account.password, Order.lineItems, LineItem.total and item, Item.toString, Product.toString, Category.toString, constructors, initOrder, addLineItem, calculateTotal, getFormattedOrderDate) were not carried over.",
    "Namespace org.mybatis.jpetstore.domain is used for all entity and query files, taken from the package of the domain classes.",
    "Method names were kept as in the input (camelCase), and each query class is named <QueryName>Query, because a C# class cannot share its name with a member.",
    "Every query method returns List<TRow> as required. Queries that MyBatis declares to return one object (getAccountByUsername, getAccountByUsernameAndPassword, getCategory, getItem, getOrder, getProduct, getSequence) return every matching row here; MyBatis would fail on more than one row for those, this translation does not.",
    "getInventoryQuantity returns List<int> through Query<int>, since the input returns a single int, and the column alias value was kept.",
    "getSequence takes the Sequence object as its parameter, named sequence as in the Java signature; the SQL parameter @name is bound from sequence.Name, because the input's #{name} reads that property.",
    "MyBatis #{...} placeholders became Dapper @... parameters with the same names; each query method takes its parameters under the names of the source (username, password, categoryId, productId, itemId, orderId, keywords).",
    "Joins written with commas in the input were kept as INNER JOIN ... ON with the same conditions, as the input's own comments describe; the table aliases and unqualified columns of the input were kept.",
    "In getItemListByProduct and getItem, the product columns were moved to the end of the select list and aliased ProductId, name, description and categoryId, so that Dapper's multi-mapping with splitOn ProductId fills Item.Product. The quantity column of getItem was placed before them. The column order changes, the returned rows do not.",
    "The dotted aliases of the input (product.productId and the others) were replaced by the plain names above, because Dapper does not map dotted aliases to nested properties.",
    "The Java setters that call trim() (Category.categoryId, Item.itemId, Product.productId) were kept as trimming setters with null-safe Trim(). Java trim() removes characters up to U+0020, C# Trim() removes Unicode whitespace; this difference was not compensated.",
    "Nullability: text columns are string?, BigDecimal columns are decimal?, while Java primitives int and boolean stay non-nullable (int, bool). Column nullability is assumed to match; a NULL in a non-nullable column makes Dapper fail, as MyBatis does for primitives.",
    "Column types were assumed: LISTPRICE, UNITCOST, UNITPRICE and TOTALPRICE as decimal-compatible; ORDERDATE as DateTime; ORDERID, ITEMID-related QTY, SUPPLIER, LINENUM, QUANTITY and NEXTID as int-compatible; MYLISTOPT and BANNEROPT as bit-compatible with bool.",
    "The Java property LocalDateTime orderDate was mapped to DateTime; the Java string expiryDate was mapped to string.",
    "Dapper matches columns to properties case-insensitively; the column names and aliases of the input were kept, and the Dapper names in the entity classes were chosen to match them.",
    "The DDL-free rule was applied: the statements use {{schema}} as the schema of every table, and column qualifiers use the bare table names, which T-SQL accepts for schema-qualified tables.",
    "lower(name) in searchProductList was kept; the keyword value, including any % wildcards, is supplied by the caller exactly as the MyBatis caller supplied it.",
    "ORDER BY ORDERDATE in getOrdersByUsername was kept; the other queries have no ORDER BY, as in the input, so their row order is not guaranteed.",
    "Raw string literals (C# 11 and later) were used for the SQL text, which is compiled as C# 14 for .NET 10 as the rules require.",
    "The original file headers and the Apache license notices were not copied into the output files; the excerpt notes of the input were not reproduced."
  ]
}
```