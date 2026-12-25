FILE: Account.cs | CSharpEntity
```csharp
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was translated from the Java original.

namespace org.mybatis.jpetstore.domain;

public class Account
{
    public string username { get; set; } = null!;

    // Not selected by any of the queries, so it stays null as in the source.
    public string? password { get; set; }

    public string email { get; set; } = null!;

    public string firstName { get; set; } = null!;

    public string lastName { get; set; } = null!;

    public string? status { get; set; }

    public string address1 { get; set; } = null!;

    public string? address2 { get; set; }

    public string city { get; set; } = null!;

    public string state { get; set; } = null!;

    public string zip { get; set; } = null!;

    public string country { get; set; } = null!;

    public string phone { get; set; } = null!;

    public string? favouriteCategoryId { get; set; }

    public string languagePreference { get; set; } = null!;

    // int column: 0 and NULL read as false, every other value as true.
    public bool listOption { get; set; }

    // int column: 0 and NULL read as false, every other value as true.
    public bool bannerOption { get; set; }

    public string? bannerName { get; set; }
}
```

FILE: Category.cs | CSharpEntity
```csharp
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was translated from the Java original.

namespace org.mybatis.jpetstore.domain;

public class Category
{
    // The characters java.lang.String.trim() removes: U+0000 to U+0020.
    private static readonly char[] TrimChars = Enumerable.Range(0, 33).Select(i => (char)i).ToArray();

    public string categoryId
    {
        get;
        set => field = value.Trim(TrimChars);
    } = null!;

    public string? name { get; set; }

    public string? description { get; set; }
}
```

FILE: Item.cs | CSharpEntity
```csharp
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was translated from the Java original.

namespace org.mybatis.jpetstore.domain;

public class Item
{
    // The characters java.lang.String.trim() removes: U+0000 to U+0020.
    private static readonly char[] TrimChars = Enumerable.Range(0, 33).Select(i => (char)i).ToArray();

    public string itemId
    {
        get;
        set => field = value.Trim(TrimChars);
    } = null!;

    public decimal? listPrice { get; set; }

    public decimal? unitCost { get; set; }

    // Nullable column read into a primitive int by the source: NULL stays 0.
    public int supplierId { get; set; }

    public string? status { get; set; }

    public string? attribute1 { get; set; }

    public string? attribute2 { get; set; }

    public string? attribute3 { get; set; }

    public string? attribute4 { get; set; }

    public string? attribute5 { get; set; }

    public Product? product { get; set; }

    public int quantity { get; set; }
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was translated from the Java original.

namespace org.mybatis.jpetstore.domain;

public class LineItem
{
    public int orderId { get; set; }

    public int lineNumber { get; set; }

    public int quantity
    {
        get;
        set
        {
            field = value;
            CalculateTotal();
        }
    }

    public string itemId { get; set; } = null!;

    public decimal unitPrice { get; set; }

    // Not a column of the table; no query fills it.
    public Item? item
    {
        get;
        set
        {
            field = value;
            CalculateTotal();
        }
    }

    // Not a column of the table; derived from item and quantity.
    public decimal? total { get; private set; }

    private void CalculateTotal()
    {
        total = item?.listPrice * quantity;
    }
}
```

FILE: Order.cs | CSharpEntity
```csharp
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was translated from the Java original.

namespace org.mybatis.jpetstore.domain;

public class Order
{
    public int orderId { get; set; }

    public string username { get; set; } = null!;

    public DateTime orderDate { get; set; }

    public string shipAddress1 { get; set; } = null!;

    public string? shipAddress2 { get; set; }

    public string shipCity { get; set; } = null!;

    public string shipState { get; set; } = null!;

    public string shipZip { get; set; } = null!;

    public string shipCountry { get; set; } = null!;

    public string billAddress1 { get; set; } = null!;

    public string? billAddress2 { get; set; }

    public string billCity { get; set; } = null!;

    public string billState { get; set; } = null!;

    public string billZip { get; set; } = null!;

    public string billCountry { get; set; } = null!;

    public string courier { get; set; } = null!;

    public decimal totalPrice { get; set; }

    public string billToFirstName { get; set; } = null!;

    public string billToLastName { get; set; } = null!;

    public string shipToFirstName { get; set; } = null!;

    public string shipToLastName { get; set; } = null!;

    public string creditCard { get; set; } = null!;

    public string expiryDate { get; set; } = null!;

    public string cardType { get; set; } = null!;

    public string locale { get; set; } = null!;

    // Read from the joined table orderstatus.
    public string status { get; set; } = null!;

    // Not a column of the table; no query fills it.
    public List<LineItem> lineItems { get; set; } = new();
}
```

FILE: Product.cs | CSharpEntity
```csharp
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was translated from the Java original.

namespace org.mybatis.jpetstore.domain;

public class Product
{
    // The characters java.lang.String.trim() removes: U+0000 to U+0020.
    private static readonly char[] TrimChars = Enumerable.Range(0, 33).Select(i => (char)i).ToArray();

    public string productId
    {
        get;
        set => field = value.Trim(TrimChars);
    } = null!;

    public string categoryId { get; set; } = null!;

    public string? name { get; set; }

    public string? description { get; set; }
}
```

FILE: Sequence.cs | CSharpEntity
```csharp
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was translated from the Java original.

namespace org.mybatis.jpetstore.domain;

public class Sequence
{
    public string name { get; set; } = null!;

    public int nextId { get; set; }
}
```

FILE: GetAccountByUsername.cs | CSharpQuery
```csharp
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was translated from the MyBatis original.

using System.Data;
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
              PROFILE.MYLISTOPT AS listOption,
              PROFILE.BANNEROPT AS bannerOption,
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
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was translated from the MyBatis original.

using System.Data;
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

    public static List<Account> GetAccountByUsernameAndPassword(IDbConnection connection, string username, string password)
    {
        return connection.Query<Account>(Sql, new { username, password }).ToList();
    }
}
```

FILE: GetCategory.cs | CSharpQuery
```csharp
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was translated from the MyBatis original.

using System.Data;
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
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was translated from the MyBatis original.

using System.Data;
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
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was translated from the MyBatis original.

using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    // The columns from productId on fill Item.product.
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
                item.product = product;
                return item;
            },
            new { productId },
            splitOn: "productId").ToList();
    }
}
```

FILE: GetItem.cs | CSharpQuery
```csharp
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was translated from the MyBatis original.

using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    // The columns from productId on fill Item.product.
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
                item.product = product;
                return item;
            },
            new { itemId },
            splitOn: "productId").ToList();
    }
}
```

FILE: GetInventoryQuantity.cs | CSharpQuery
```csharp
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was translated from the MyBatis original.

using System.Data;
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
        return connection.Query<dynamic>(Sql, new { itemId }).ToList();
    }
}
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was translated from the MyBatis original.

using System.Data;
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
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was translated from the MyBatis original.

using System.Data;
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
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was translated from the MyBatis original.

using System.Data;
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
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was translated from the MyBatis original.

using System.Data;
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
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was translated from the MyBatis original.

using System.Data;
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
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was translated from the MyBatis original.

using System.Data;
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
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was translated from the MyBatis original.

using System.Data;
using Dapper;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    private const string Sql = """
        SELECT name, nextid
        FROM {{schema}}.SEQUENCE
        WHERE NAME = @name
        """;

    public static List<Sequence> GetSequence(IDbConnection connection, string name)
    {
        return connection.Query<Sequence>(Sql, new { name }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system prompt of the interface (Claude Agent SDK) with general instructions and environment details: working directory, platform, shell, model name, current date. Not used for the translation; only the model name was used, for this report.",
    "An automatically attached reminder containing the user's email address. Ignored, and the address is not repeated here."
  ],
  "assumptions": [
    "The Java package org.mybatis.jpetstore.domain is kept unchanged as the C# namespace of the entities and of the query classes.",
    "Property names keep the camelCase spelling of the Java properties (username, firstName, ...), which is also the spelling of the fields the caller reads. Method names are in PascalCase as the caller lists them.",
    "Each query class is named after its method with the suffix Query, because a C# class cannot contain a method of its own name.",
    "The setters of Category.categoryId, Item.itemId and Product.productId trim their value as the Java setters do, removing exactly the characters U+0000 to U+0020 that java.lang.String.trim() removes. Product.categoryId and LineItem.itemId are not trimmed, as in the source.",
    "Account.listOption, Account.bannerOption and Item.supplierId are non-nullable, like the Java primitives: Dapper leaves the default (false or 0) for a NULL column, as MyBatis does. Dapper converts the int columns to bool as value <> 0.",
    "Other properties are nullable where their column is nullable. Account.password is nullable because no query selects it.",
    "Order.orderDate is a DateTime (LocalDateTime in the source); the date column is read as midnight of that day.",
    "GetItem and GetItemListByProduct fill Item.product through Dapper multi-mapping. For that the product columns were moved to the end of the select list and their aliases \"product.xxx\" became xxx; the rows are unchanged.",
    "String parameters are sent as nvarchar, the default of Dapper, which matches the default of the Microsoft JDBC driver (sendStringParametersAsUnicode=true).",
    "Every method returns all rows of its SQL, also where the mapper method returns a single object; MyBatis would throw an exception there if more than one row came back (for example GetOrder with several orderstatus rows).",
    "GetOrdersByUsername keeps ORDER BY ORDERDATE without a tie-breaker, so the order of rows with the same date is as undefined as in the source.",
    "getSequence is not in the caller's list of queries but is translated because every input file has to be. Its method takes the string name, the only value the SQL uses, instead of the Sequence object.",
    "The insert and update methods of the mapper interfaces have no SQL statement in the input and are not translated.",
    "Java members that are not data mapping were left out: Serializable, the constructors with arguments, toString, Order.initOrder, Order.addLineItem and Order.getFormattedOrderDate; some of them need the classes Cart and CartItem, which are not in the input. LineItem.total is kept, recalculated in the setters of item and quantity, with a private setter because the source has no public one.",
    "The MyBatis <cache /> elements have no counterpart in Dapper and are dropped; every call reads the database.",
    "The schema placeholder is written without brackets, as in the input's queries.",
    "The code was neither compiled nor run."
  ]
}
```