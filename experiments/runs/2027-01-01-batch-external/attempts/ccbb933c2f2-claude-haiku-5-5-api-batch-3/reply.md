FILE: Account.cs | CSharpEntity
```csharp
namespace Shop;

public class Account
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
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
    public string? FavouriteCategoryId { get; set; }
    public string LanguagePreference { get; set; } = string.Empty;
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
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
namespace Shop;

public class LineItem
{
    private int _quantity;
    private Item? _item;

    public int OrderId { get; set; }

    public int LineNumber { get; set; }

    public string ItemId { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }

    public Item? Item
    {
        get => _item;
        set
        {
            _item = value;
            CalculateTotal();
        }
    }

    public int Quantity
    {
        get => _quantity;
        set
        {
            _quantity = value;
            CalculateTotal();
        }
    }

    public decimal? Total { get; set; }

    private void CalculateTotal()
    {
        Total = _item?.ListPrice is decimal price ? price * _quantity : null;
    }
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

    public List<LineItem> LineItems { get; set; } = new();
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
                sig.username AS username,
                acc.email AS email,
                acc.firstname AS firstName,
                acc.lastname AS lastName,
                acc.status AS status,
                acc.addr1 AS address1,
                acc.addr2 AS address2,
                acc.city AS city,
                acc.state AS state,
                acc.zip AS zip,
                acc.country AS country,
                acc.phone AS phone,
                prof.langpref AS languagePreference,
                prof.favcategory AS favouriteCategoryId,
                CAST(ISNULL(prof.mylistopt, 0) AS bit) AS listOption,
                CAST(ISNULL(prof.banneropt, 0) AS bit) AS bannerOption,
                ban.bannername AS bannerName
            FROM [{{schema}}].[account] AS acc
            INNER JOIN [{{schema}}].[signon] AS sig ON sig.username = acc.userid
            INNER JOIN [{{schema}}].[profile] AS prof ON prof.userid = acc.userid
            INNER JOIN [{{schema}}].[bannerdata] AS ban ON prof.favcategory = ban.favcategory
            WHERE acc.userid = @username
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
                sig.username AS username,
                acc.email AS email,
                acc.firstname AS firstName,
                acc.lastname AS lastName,
                acc.status AS status,
                acc.addr1 AS address1,
                acc.addr2 AS address2,
                acc.city AS city,
                acc.state AS state,
                acc.zip AS zip,
                acc.country AS country,
                acc.phone AS phone,
                prof.langpref AS languagePreference,
                prof.favcategory AS favouriteCategoryId,
                CAST(ISNULL(prof.mylistopt, 0) AS bit) AS listOption,
                CAST(ISNULL(prof.banneropt, 0) AS bit) AS bannerOption,
                ban.bannername AS bannerName
            FROM [{{schema}}].[account] AS acc
            INNER JOIN [{{schema}}].[signon] AS sig ON sig.username = acc.userid
            INNER JOIN [{{schema}}].[profile] AS prof ON prof.userid = acc.userid
            INNER JOIN [{{schema}}].[bannerdata] AS ban ON prof.favcategory = ban.favcategory
            WHERE acc.userid = @username
              AND sig.password = @password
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
                cat.catid AS categoryId,
                cat.name AS name,
                cat.descn AS description
            FROM [{{schema}}].[category] AS cat
            WHERE cat.catid = @categoryId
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
                cat.catid AS categoryId,
                cat.name AS name,
                cat.descn AS description
            FROM [{{schema}}].[category] AS cat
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
                i.itemid AS itemId,
                i.listprice AS listPrice,
                i.unitcost AS unitCost,
                ISNULL(i.supplier, 0) AS supplierId,
                i.status AS status,
                i.attr1 AS attribute1,
                i.attr2 AS attribute2,
                i.attr3 AS attribute3,
                i.attr4 AS attribute4,
                i.attr5 AS attribute5
            FROM [{{schema}}].[item] AS i
            INNER JOIN [{{schema}}].[product] AS p ON p.productid = i.productid
            WHERE i.productid = @productId
            """;
        return connection.Query<Item>(sql, new { productId }).ToList();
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
                i.itemid AS itemId,
                i.listprice AS listPrice,
                i.unitcost AS unitCost,
                ISNULL(i.supplier, 0) AS supplierId,
                i.status AS status,
                i.attr1 AS attribute1,
                i.attr2 AS attribute2,
                i.attr3 AS attribute3,
                i.attr4 AS attribute4,
                i.attr5 AS attribute5,
                v.qty AS quantity
            FROM [{{schema}}].[item] AS i
            INNER JOIN [{{schema}}].[inventory] AS v ON i.itemid = v.itemid
            INNER JOIN [{{schema}}].[product] AS p ON p.productid = i.productid
            WHERE i.itemid = @itemId
            """;
        return connection.Query<Item>(sql, new { itemId }).ToList();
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
    public static List<dynamic> GetInventoryQuantity(IDbConnection connection, string itemId)
    {
        const string sql = """
            SELECT inv.qty AS value
            FROM [{{schema}}].[inventory] AS inv
            WHERE inv.itemid = @itemId
            """;
        return connection.Query(sql, new { itemId }).ToList();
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
                li.orderid AS orderId,
                li.linenum AS lineNumber,
                li.itemid AS itemId,
                li.quantity AS quantity,
                li.unitprice AS unitPrice
            FROM [{{schema}}].[lineitem] AS li
            WHERE li.orderid = @orderId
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
                o.billaddr1 AS billAddress1,
                o.billaddr2 AS billAddress2,
                o.billcity AS billCity,
                o.billcountry AS billCountry,
                o.billstate AS billState,
                o.billtofirstname AS billToFirstName,
                o.billtolastname AS billToLastName,
                o.billzip AS billZip,
                o.shipaddr1 AS shipAddress1,
                o.shipaddr2 AS shipAddress2,
                o.shipcity AS shipCity,
                o.shipcountry AS shipCountry,
                o.shipstate AS shipState,
                o.shiptofirstname AS shipToFirstName,
                o.shiptolastname AS shipToLastName,
                o.shipzip AS shipZip,
                o.cardtype AS cardType,
                o.courier AS courier,
                o.creditcard AS creditCard,
                o.exprdate AS expiryDate,
                o.locale AS locale,
                o.orderdate AS orderDate,
                o.orderid AS orderId,
                o.totalprice AS totalPrice,
                o.userid AS username,
                s.status AS status
            FROM [{{schema}}].[orders] AS o
            INNER JOIN [{{schema}}].[orderstatus] AS s ON o.orderid = s.orderid
            WHERE o.orderid = @orderId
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
                o.billaddr1 AS billAddress1,
                o.billaddr2 AS billAddress2,
                o.billcity AS billCity,
                o.billcountry AS billCountry,
                o.billstate AS billState,
                o.billtofirstname AS billToFirstName,
                o.billtolastname AS billToLastName,
                o.billzip AS billZip,
                o.shipaddr1 AS shipAddress1,
                o.shipaddr2 AS shipAddress2,
                o.shipcity AS shipCity,
                o.shipcountry AS shipCountry,
                o.shipstate AS shipState,
                o.shiptofirstname AS shipToFirstName,
                o.shiptolastname AS shipToLastName,
                o.shipzip AS shipZip,
                o.cardtype AS cardType,
                o.courier AS courier,
                o.creditcard AS creditCard,
                o.exprdate AS expiryDate,
                o.locale AS locale,
                o.orderdate AS orderDate,
                o.orderid AS orderId,
                o.totalprice AS totalPrice,
                o.userid AS username,
                s.status AS status
            FROM [{{schema}}].[orders] AS o
            INNER JOIN [{{schema}}].[orderstatus] AS s ON o.orderid = s.orderid
            WHERE o.userid = @username
            ORDER BY o.orderdate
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
                p.productid AS productId,
                p.name AS name,
                p.descn AS description,
                p.category AS categoryId
            FROM [{{schema}}].[product] AS p
            WHERE p.productid = @productId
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
                p.productid AS productId,
                p.name AS name,
                p.descn AS description,
                p.category AS categoryId
            FROM [{{schema}}].[product] AS p
            WHERE p.category = @categoryId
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
                p.productid AS productId,
                p.name AS name,
                p.descn AS description,
                p.category AS categoryId
            FROM [{{schema}}].[product] AS p
            WHERE LOWER(p.name) LIKE @keywords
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
            SELECT
                seq.name AS name,
                seq.nextid AS nextId
            FROM [{{schema}}].[sequence] AS seq
            WHERE seq.name = @name
            """;
        return connection.Query<Sequence>(sql, new { name = sequence.Name }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace is Shop, as the caller specification states for the entity classes and query files, not the Java package org.mybatis.jpetstore.domain.",
    "Each query class is named with a Query suffix (for example GetAccountByUsernameQuery) because C# forbids a member with the same name as its enclosing type; the method name is the source query name.",
    "Entity classes keep the Java property names and map the Java types: String to string (string? where the column is nullable), BigDecimal to decimal (decimal? where nullable), LocalDateTime to DateTime, int and boolean to int and bool.",
    "SQL aliases equal the C# property names exactly, so Dapper maps columns without relying on case-insensitive matching.",
    "Item.Product and the nested product.* columns are not translated: Dapper has no nested mapping in the single-type Query call the caller specifies, and the listed fields of the queries do not include them. Item therefore has no Product property.",
    "Order.LineItems is kept with an empty default, because the source query never fills it either.",
    "Account.Password is kept as a property, but no query selects it, because the listed fields do not include it.",
    "Java primitive int supplierId is read as ISNULL(supplier, 0), which reproduces MyBatis skipping the setter on NULL and leaving the default 0.",
    "Java primitive boolean listOption and bannerOption are read as CAST(ISNULL(column, 0) AS bit), which reproduces MyBatis reading NULL as false and any non-zero int as true.",
    "The Java String.trim calls in the setters of Category.categoryId, Item.itemId and Product.productId are mirrored with C# Trim in the setters. Java trim removes every character up to U+0020, while C# Trim removes Unicode white space, so the two differ only for exotic control characters.",
    "LineItem.Total is recomputed in the setters of Item and Quantity as the Java class does. This query never sets Item, so Total stays null, as in the source.",
    "Java methods that carry behaviour (initOrder, addLineItem, getFormattedOrderDate, toString, constructors taking CartItem, and the Sequence constructors) are not translated, because they are not data access.",
    "Mapper methods with no SQL in the input (insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, updateInventoryQuantity, insertLineItem, insertOrder, insertOrderStatus, updateSequence) are not translated, because the input provides no statement for them and the translation creates no query for them.",
    "GetSequence is translated although the caller does not run it. Its Sequence parameter supplies the name through sequence.Name, which is what MyBatis reads from the #{name} placeholder.",
    "GetInventoryQuantity returns List<dynamic> rows with a column named value, as the caller specification requires, although the MyBatis mapper declares resultType int.",
    "GetOrder returns every row of the join with orderstatus, which can be more than one row per order, as a list, because the caller compares rows and the source would fail with a single-result call on several rows.",
    "Order dates: the orderdate column is of SQL type date and is read as DateTime at midnight, which I assume matches the LocalDateTime read in the source.",
    "GetOrdersByUsername orders only by orderdate, as the source does, so the order of rows with equal dates is left to the server in both versions.",
    "Dapper sends string parameters as nvarchar. Under the collation SQL_Latin1_General_CP1_CI_AS, the comparisons with varchar columns give the same rows as the source. The keywords parameter is passed unchanged to LIKE, as in the source, with no added % wildcards.",
    "Tables are written as [{{schema}}].[table] with brackets around the table name and aliases are used for readability. Every table is in the schema placeholder, as required.",
    "The queries use no transaction, no timeout setting and no Dapper type handler, and follow the default Dapper settings of the caller.",
    "Every file uses Dapper and System.Data as its only using directives. System, System.Collections.Generic and System.Linq come from the implicit usings the caller provides and are not repeated."
  ]
}
```