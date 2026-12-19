FILE: Account.cs | CSharpEntity
```csharp
namespace Shop;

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
namespace Shop;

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
namespace Shop;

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

    public Product Product { get; set; } = new Product();
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
namespace Shop;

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
namespace Shop;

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
namespace Shop;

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
namespace Shop;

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

namespace Shop;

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
              CAST(ISNULL(PROFILE.MYLISTOPT, 0) AS bit) AS listOption,
              CAST(ISNULL(PROFILE.BANNEROPT, 0) AS bit) AS bannerOption,
              BANNERDATA.BANNERNAME
            FROM [{{schema}}].ACCOUNT
            INNER JOIN [{{schema}}].SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
            INNER JOIN [{{schema}}].PROFILE ON PROFILE.USERID = ACCOUNT.USERID
            INNER JOIN [{{schema}}].BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
            WHERE ACCOUNT.USERID = @username
            """;

        return connection.Query<Account>(sql, new { username }).ToList();
    }
}
```

FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static List<Account> GetAccountByUsernameAndPassword(IDbConnection connection, string username, string password)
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
              CAST(ISNULL(PROFILE.MYLISTOPT, 0) AS bit) AS listOption,
              CAST(ISNULL(PROFILE.BANNEROPT, 0) AS bit) AS bannerOption,
              BANNERDATA.BANNERNAME
            FROM [{{schema}}].ACCOUNT
            INNER JOIN [{{schema}}].SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
            INNER JOIN [{{schema}}].PROFILE ON PROFILE.USERID = ACCOUNT.USERID
            INNER JOIN [{{schema}}].BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
            WHERE ACCOUNT.USERID = @username
              AND SIGNON.PASSWORD = @password
            """;

        return connection.Query<Account>(sql, new { username, password }).ToList();
    }
}
```

FILE: GetCategory.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class GetCategoryQuery
{
    public static List<Category> GetCategory(IDbConnection connection, string categoryId)
    {
        const string sql = """
            SELECT
              CATID AS categoryId,
              NAME,
              DESCN AS description
            FROM [{{schema}}].CATEGORY
            WHERE CATID = @categoryId
            """;

        return connection.Query<Category>(sql, new { categoryId }).ToList();
    }
}
```

FILE: GetCategoryList.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class GetCategoryListQuery
{
    public static List<Category> GetCategoryList(IDbConnection connection)
    {
        const string sql = """
            SELECT
              CATID AS categoryId,
              NAME,
              DESCN AS description
            FROM [{{schema}}].CATEGORY
            """;

        return connection.Query<Category>(sql).ToList();
    }
}
```

FILE: GetItemListByProduct.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class GetItemListByProductQuery
{
    public static List<Item> GetItemListByProduct(IDbConnection connection, string productId)
    {
        const string sql = """
            SELECT
              I.ITEMID,
              LISTPRICE,
              UNITCOST,
              ISNULL(SUPPLIER, 0) AS supplierId,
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
            FROM [{{schema}}].ITEM I
            INNER JOIN [{{schema}}].PRODUCT P ON P.PRODUCTID = I.PRODUCTID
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
            splitOn: "productId").ToList();
    }
}
```

FILE: GetItem.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class GetItemQuery
{
    public static List<Item> GetItem(IDbConnection connection, string itemId)
    {
        const string sql = """
            SELECT
              I.ITEMID,
              LISTPRICE,
              UNITCOST,
              ISNULL(SUPPLIER, 0) AS supplierId,
              STATUS,
              ATTR1 AS attribute1,
              ATTR2 AS attribute2,
              ATTR3 AS attribute3,
              ATTR4 AS attribute4,
              ATTR5 AS attribute5,
              V.QTY AS quantity,
              I.PRODUCTID AS productId,
              P.NAME AS name,
              P.DESCN AS description,
              P.CATEGORY AS categoryId
            FROM [{{schema}}].ITEM I
            INNER JOIN [{{schema}}].INVENTORY V ON I.ITEMID = V.ITEMID
            INNER JOIN [{{schema}}].PRODUCT P ON P.PRODUCTID = I.PRODUCTID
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
            splitOn: "productId").ToList();
    }
}
```

FILE: GetInventoryQuantity.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class GetInventoryQuantityQuery
{
    public static List<int> GetInventoryQuantity(IDbConnection connection, string itemId)
    {
        const string sql = """
            SELECT QTY AS value
            FROM [{{schema}}].INVENTORY
            WHERE ITEMID = @itemId
            """;

        return connection.Query<int>(sql, new { itemId }).ToList();
    }
}
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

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
            FROM [{{schema}}].LINEITEM
            WHERE ORDERID = @orderId
            """;

        return connection.Query<LineItem>(sql, new { orderId }).ToList();
    }
}
```

FILE: GetOrder.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class GetOrderQuery
{
    public static List<Order> GetOrder(IDbConnection connection, int orderId)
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
            FROM [{{schema}}].ORDERS
            INNER JOIN [{{schema}}].ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
            WHERE ORDERS.ORDERID = @orderId
            """;

        return connection.Query<Order>(sql, new { orderId }).ToList();
    }
}
```

FILE: GetOrdersByUsername.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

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
            FROM [{{schema}}].ORDERS
            INNER JOIN [{{schema}}].ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
            WHERE ORDERS.USERID = @username
            ORDER BY ORDERDATE
            """;

        return connection.Query<Order>(sql, new { username }).ToList();
    }
}
```

FILE: GetProduct.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class GetProductQuery
{
    public static List<Product> GetProduct(IDbConnection connection, string productId)
    {
        const string sql = """
            SELECT
              PRODUCTID,
              NAME,
              DESCN AS description,
              CATEGORY AS categoryId
            FROM [{{schema}}].PRODUCT
            WHERE PRODUCTID = @productId
            """;

        return connection.Query<Product>(sql, new { productId }).ToList();
    }
}
```

FILE: GetProductListByCategory.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class GetProductListByCategoryQuery
{
    public static List<Product> GetProductListByCategory(IDbConnection connection, string categoryId)
    {
        const string sql = """
            SELECT
              PRODUCTID,
              NAME,
              DESCN AS description,
              CATEGORY AS categoryId
            FROM [{{schema}}].PRODUCT
            WHERE CATEGORY = @categoryId
            """;

        return connection.Query<Product>(sql, new { categoryId }).ToList();
    }
}
```

FILE: SearchProductList.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class SearchProductListQuery
{
    public static List<Product> SearchProductList(IDbConnection connection, string keywords)
    {
        const string sql = """
            SELECT
              PRODUCTID,
              NAME,
              DESCN AS description,
              CATEGORY AS categoryId
            FROM [{{schema}}].PRODUCT
            WHERE LOWER(NAME) LIKE @keywords
            """;

        return connection.Query<Product>(sql, new { keywords }).ToList();
    }
}
```

FILE: GetSequence.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Shop;

public static class GetSequenceQuery
{
    public static List<Sequence> GetSequence(IDbConnection connection, Sequence sequence)
    {
        const string sql = """
            SELECT name, nextid
            FROM [{{schema}}].SEQUENCE
            WHERE NAME = @name
            """;

        return connection.Query<Sequence>(sql, new { name = sequence.Name }).ToList();
    }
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
    "Namespace: all entity and query files use the file-scoped namespace Shop, as the query-file instruction's example states, not the Java package org.mybatis.jpetstore.domain.",
    "Entity classes carry only the properties that the queries read. Account.Password, Order.LineItems, LineItem.Item, LineItem.Total and Item.Quantity-less variants are not carried where no query selects them; Item.Quantity is present because getItem selects it.",
    "Properties of NOT NULL string columns are initialised to string.Empty; properties of nullable columns are string?. Properties that a query does not select keep these initial values rather than null as MyBatis leaves them.",
    "Nullable decimal columns LISTPRICE and UNITCOST map to decimal?, matching the nullable columns.",
    "ITEM.SUPPLIER is nullable; the SQL uses ISNULL(SUPPLIER, 0) so that the int property receives 0 for NULL, as MyBatis leaves a primitive int at 0 for a null column.",
    "MYLISTOPT and BANNEROPT are nullable int columns mapped to boolean; the SQL uses CAST(ISNULL(column, 0) AS bit), which gives false for NULL and true for any non-zero value, as MyBatis's boolean handler does.",
    "Domain setters that trim (Category.setCategoryId, Product.setProductId, Item.setItemId) are reproduced in the entity classes as trimming setters, because Dapper assigns through the setters as MyBatis does.",
    "Nested product mapping: MyBatis's dotted aliases (product.productId and similar) cannot be mapped by Dapper's single-type Query, so GetItemListByProduct and GetItem use Query<Item, Product, Item> with splitOn \"productId\". The SELECT lists were reordered so that the Item columns come first and the Product columns last, which keeps the split contiguous; the same rows result.",
    "In the item queries the bare columns LISTPRICE, UNITCOST, SUPPLIER, STATUS, ATTR1-5, NAME, DESCN and CATEGORY are unambiguous across the joined tables, so they are kept as the source has them, with the table qualifier added where the reordering needed it.",
    "GetInventoryQuantity returns List<int> via Query<int>, because it is a single scalar column rather than a projection onto an object, and the MyBatis return type is int.",
    "GetOrder: MyBatis's selectOne would throw when the join with ORDERSTATUS yields more than one row (the primary key of ORDERSTATUS is (orderid, linenum)). The translation returns all rows as a List<Order>, as the required method shape demands; a caller expecting one row must check the count.",
    "GetSequence keeps the source parameter name sequence of type Sequence; the SQL parameter @name is supplied as sequence.Name, since the SQL uses #{name} and not the object.",
    "The keywords parameter of SearchProductList is passed unchanged, including any % wildcards the caller supplies, as in the source.",
    "Comma-separated FROM lists in the source selects are written as INNER JOIN ... ON with the same conditions, as the source XML's own comment states; table names are used as their own qualifiers, with no aliases.",
    "All table references are written as [{{schema}}].table, matching the DDL; the placeholder is left as the literal text {{schema}} for later replacement.",
    "The <cache /> elements, and the insert and update statements, are not translated, as the input's own comments leave the writes out and caching is not a database concern.",
    "Queries without ORDER BY return rows in the order SQL Server returns them, as with MyBatis; no order is added.",
    "The Dapper queries return buffered lists through ToList(); each method is synchronous and takes an open IDbConnection.",
    "Dapper matches column names to property names case-insensitively, so the aliases and upper-case column names map to the properties named in the entities."
  ]
}
```