FILE: Account.cs | CSharpEntity
```csharp
namespace Shop;

public class Account
{
    public virtual string? username { get; set; }
    public virtual string? password { get; set; }
    public virtual string? email { get; set; }
    public virtual string? firstName { get; set; }
    public virtual string? lastName { get; set; }
    public virtual string? status { get; set; }
    public virtual string? address1 { get; set; }
    public virtual string? address2 { get; set; }
    public virtual string? city { get; set; }
    public virtual string? state { get; set; }
    public virtual string? zip { get; set; }
    public virtual string? country { get; set; }
    public virtual string? phone { get; set; }
    public virtual string? favouriteCategoryId { get; set; }
    public virtual string? languagePreference { get; set; }
    public virtual bool listOption { get; set; }
    public virtual bool bannerOption { get; set; }
    public virtual string? bannerName { get; set; }
}
```

FILE: Category.cs | CSharpEntity
```csharp
namespace Shop;

public class Category
{
    private string? _categoryId;

    public virtual string? categoryId
    {
        get => _categoryId;
        set => _categoryId = value?.Trim();
    }

    public virtual string? name { get; set; }
    public virtual string? description { get; set; }

    public override string ToString() => categoryId ?? string.Empty;
}
```

FILE: Item.cs | CSharpEntity
```csharp
namespace Shop;

public class Item
{
    private string? _itemId;

    public virtual string? itemId
    {
        get => _itemId;
        set => _itemId = value?.Trim();
    }

    public virtual decimal? listPrice { get; set; }
    public virtual decimal? unitCost { get; set; }
    public virtual int supplierId { get; set; }
    public virtual string? status { get; set; }
    public virtual string? attribute1 { get; set; }
    public virtual string? attribute2 { get; set; }
    public virtual string? attribute3 { get; set; }
    public virtual string? attribute4 { get; set; }
    public virtual string? attribute5 { get; set; }
    public virtual Product? product { get; set; }
    public virtual int quantity { get; set; }

    public override string ToString() => $"({itemId}-{product?.productId})";
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class LineItem
{
    public virtual int orderId { get; set; }
    public virtual int lineNumber { get; set; }
    public virtual int quantity { get; set; }
    public virtual string? itemId { get; set; }
    public virtual decimal? unitPrice { get; set; }
    public virtual Item? item { get; set; }

    public decimal? total => item?.listPrice * quantity;

    public override bool Equals(object? obj) =>
        obj is LineItem other && orderId == other.orderId && lineNumber == other.lineNumber;

    public override int GetHashCode() => HashCode.Combine(orderId, lineNumber);
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Shop;

public class Order
{
    public virtual int orderId { get; set; }
    public virtual string? username { get; set; }
    public virtual DateTime? orderDate { get; set; }
    public virtual string? shipAddress1 { get; set; }
    public virtual string? shipAddress2 { get; set; }
    public virtual string? shipCity { get; set; }
    public virtual string? shipState { get; set; }
    public virtual string? shipZip { get; set; }
    public virtual string? shipCountry { get; set; }
    public virtual string? billAddress1 { get; set; }
    public virtual string? billAddress2 { get; set; }
    public virtual string? billCity { get; set; }
    public virtual string? billState { get; set; }
    public virtual string? billZip { get; set; }
    public virtual string? billCountry { get; set; }
    public virtual string? courier { get; set; }
    public virtual decimal? totalPrice { get; set; }
    public virtual string? billToFirstName { get; set; }
    public virtual string? billToLastName { get; set; }
    public virtual string? shipToFirstName { get; set; }
    public virtual string? shipToLastName { get; set; }
    public virtual string? creditCard { get; set; }
    public virtual string? expiryDate { get; set; }
    public virtual string? cardType { get; set; }
    public virtual string? locale { get; set; }
    public virtual string? status { get; set; }
    public virtual List<LineItem> lineItems { get; set; } = new();

    public string? formattedOrderDate =>
        orderDate?.ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture);
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace Shop;

public class Product
{
    private string? _productId;

    public virtual string? productId
    {
        get => _productId;
        set => _productId = value?.Trim();
    }

    public virtual string? categoryId { get; set; }
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }

    public override string ToString() => name ?? string.Empty;
}
```

FILE: Sequence.cs | CSharpEntity
```csharp
namespace Shop;

public class Sequence
{
    public Sequence()
    {
    }

    public Sequence(string? name, int nextId)
    {
        this.name = name;
        this.nextId = nextId;
    }

    public virtual string? name { get; set; }
    public virtual int nextId { get; set; }
}
```

FILE: Mappings.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="Account" table="ACCOUNT" schema="{{schema}}">
    <id name="username" column="USERID" type="string">
      <generator class="assigned" />
    </id>
    <property name="email" column="EMAIL" />
    <property name="firstName" column="FIRSTNAME" />
    <property name="lastName" column="LASTNAME" />
    <property name="status" column="STATUS" />
    <property name="address1" column="ADDR1" />
    <property name="address2" column="ADDR2" />
    <property name="city" column="CITY" />
    <property name="state" column="STATE" />
    <property name="zip" column="ZIP" />
    <property name="country" column="COUNTRY" />
    <property name="phone" column="PHONE" />
    <join table="SIGNON" schema="{{schema}}">
      <key column="USERNAME" />
      <property name="password" column="PASSWORD" />
    </join>
    <join table="PROFILE" schema="{{schema}}">
      <key column="USERID" />
      <property name="languagePreference" column="LANGPREF" />
      <property name="favouriteCategoryId" column="FAVCATEGORY" />
      <property name="listOption" column="MYLISTOPT" type="boolean" />
      <property name="bannerOption" column="BANNEROPT" type="boolean" />
    </join>
  </class>

  <class name="Category" table="CATEGORY" schema="{{schema}}">
    <id name="categoryId" column="CATID" type="string">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" />
    <property name="description" column="DESCN" />
  </class>

  <class name="Product" table="PRODUCT" schema="{{schema}}">
    <id name="productId" column="PRODUCTID" type="string">
      <generator class="assigned" />
    </id>
    <property name="categoryId" column="CATEGORY" />
    <property name="name" column="NAME" />
    <property name="description" column="DESCN" />
  </class>

  <class name="Item" table="ITEM" schema="{{schema}}">
    <id name="itemId" column="ITEMID" type="string">
      <generator class="assigned" />
    </id>
    <property name="listPrice" column="LISTPRICE" />
    <property name="unitCost" column="UNITCOST" />
    <property name="supplierId" column="SUPPLIER" />
    <property name="status" column="STATUS" />
    <property name="attribute1" column="ATTR1" />
    <property name="attribute2" column="ATTR2" />
    <property name="attribute3" column="ATTR3" />
    <property name="attribute4" column="ATTR4" />
    <property name="attribute5" column="ATTR5" />
    <many-to-one name="product" class="Product" column="PRODUCTID" />
    <join table="INVENTORY" schema="{{schema}}">
      <key column="ITEMID" />
      <property name="quantity" column="QTY" />
    </join>
  </class>

  <class name="LineItem" table="LINEITEM" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="orderId" column="ORDERID" />
      <key-property name="lineNumber" column="LINENUM" />
    </composite-id>
    <property name="quantity" column="QUANTITY" />
    <property name="itemId" column="ITEMID" />
    <property name="unitPrice" column="UNITPRICE" />
  </class>

  <class name="Order" table="ORDERS" schema="{{schema}}">
    <id name="orderId" column="ORDERID" type="int">
      <generator class="identity" />
    </id>
    <property name="username" column="USERID" />
    <property name="orderDate" column="ORDERDATE" />
    <property name="shipAddress1" column="SHIPADDR1" />
    <property name="shipAddress2" column="SHIPADDR2" />
    <property name="shipCity" column="SHIPCITY" />
    <property name="shipState" column="SHIPSTATE" />
    <property name="shipZip" column="SHIPZIP" />
    <property name="shipCountry" column="SHIPCOUNTRY" />
    <property name="billAddress1" column="BILLADDR1" />
    <property name="billAddress2" column="BILLADDR2" />
    <property name="billCity" column="BILLCITY" />
    <property name="billState" column="BILLSTATE" />
    <property name="billZip" column="BILLZIP" />
    <property name="billCountry" column="BILLCOUNTRY" />
    <property name="courier" column="COURIER" />
    <property name="totalPrice" column="TOTALPRICE" />
    <property name="billToFirstName" column="BILLTOFIRSTNAME" />
    <property name="billToLastName" column="BILLTOLASTNAME" />
    <property name="shipToFirstName" column="SHIPTOFIRSTNAME" />
    <property name="shipToLastName" column="SHIPTOLASTNAME" />
    <property name="creditCard" column="CREDITCARD" />
    <property name="expiryDate" column="EXPRDATE" />
    <property name="cardType" column="CARDTYPE" />
    <property name="locale" column="LOCALE" />
    <join table="ORDERSTATUS" schema="{{schema}}">
      <key column="ORDERID" />
      <property name="status" column="STATUS" />
    </join>
  </class>

  <class name="Sequence" table="SEQUENCE" schema="{{schema}}">
    <id name="name" column="NAME" type="string">
      <generator class="assigned" />
    </id>
    <property name="nextId" column="NEXTID" />
  </class>

</hibernate-mapping>
```

FILE: GetAccountByUsername.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class GetAccountByUsernameQuery
{
    public static IQuery GetAccountByUsername(ISession session, string username)
    {
        const string sql = """
            SELECT
              SIGNON.USERNAME AS username,
              ACCOUNT.EMAIL AS email,
              ACCOUNT.FIRSTNAME AS firstName,
              ACCOUNT.LASTNAME AS lastName,
              ACCOUNT.STATUS AS status,
              ACCOUNT.ADDR1 AS address1,
              ACCOUNT.ADDR2 AS address2,
              ACCOUNT.CITY AS city,
              ACCOUNT.STATE AS state,
              ACCOUNT.ZIP AS zip,
              ACCOUNT.COUNTRY AS country,
              ACCOUNT.PHONE AS phone,
              PROFILE.LANGPREF AS languagePreference,
              PROFILE.FAVCATEGORY AS favouriteCategoryId,
              CAST(PROFILE.MYLISTOPT AS bit) AS listOption,
              CAST(PROFILE.BANNEROPT AS bit) AS bannerOption,
              BANNERDATA.BANNERNAME AS bannerName
            FROM {{schema}}.ACCOUNT
            INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
            INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
            INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
            WHERE ACCOUNT.USERID = :username
            """;

        return session.CreateSQLQuery(sql)
            .SetParameter("username", username)
            .SetResultTransformer(Transformers.AliasToBean<Account>());
    }
}
```

FILE: GetAccountByUsername.sql | SqlQuery
```sql
SELECT
  SIGNON.USERNAME AS username,
  ACCOUNT.EMAIL AS email,
  ACCOUNT.FIRSTNAME AS firstName,
  ACCOUNT.LASTNAME AS lastName,
  ACCOUNT.STATUS AS status,
  ACCOUNT.ADDR1 AS address1,
  ACCOUNT.ADDR2 AS address2,
  ACCOUNT.CITY AS city,
  ACCOUNT.STATE AS state,
  ACCOUNT.ZIP AS zip,
  ACCOUNT.COUNTRY AS country,
  ACCOUNT.PHONE AS phone,
  PROFILE.LANGPREF AS languagePreference,
  PROFILE.FAVCATEGORY AS favouriteCategoryId,
  CAST(PROFILE.MYLISTOPT AS bit) AS listOption,
  CAST(PROFILE.BANNEROPT AS bit) AS bannerOption,
  BANNERDATA.BANNERNAME AS bannerName
FROM {{schema}}.ACCOUNT
INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = :username
```

FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static IQuery GetAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        const string sql = """
            SELECT
              SIGNON.USERNAME AS username,
              ACCOUNT.EMAIL AS email,
              ACCOUNT.FIRSTNAME AS firstName,
              ACCOUNT.LASTNAME AS lastName,
              ACCOUNT.STATUS AS status,
              ACCOUNT.ADDR1 AS address1,
              ACCOUNT.ADDR2 AS address2,
              ACCOUNT.CITY AS city,
              ACCOUNT.STATE AS state,
              ACCOUNT.ZIP AS zip,
              ACCOUNT.COUNTRY AS country,
              ACCOUNT.PHONE AS phone,
              PROFILE.LANGPREF AS languagePreference,
              PROFILE.FAVCATEGORY AS favouriteCategoryId,
              CAST(PROFILE.MYLISTOPT AS bit) AS listOption,
              CAST(PROFILE.BANNEROPT AS bit) AS bannerOption,
              BANNERDATA.BANNERNAME AS bannerName
            FROM {{schema}}.ACCOUNT
            INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
            INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
            INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
            WHERE ACCOUNT.USERID = :username
              AND SIGNON.PASSWORD = :password
            """;

        return session.CreateSQLQuery(sql)
            .SetParameter("username", username)
            .SetParameter("password", password)
            .SetResultTransformer(Transformers.AliasToBean<Account>());
    }
}
```

FILE: GetAccountByUsernameAndPassword.sql | SqlQuery
```sql
SELECT
  SIGNON.USERNAME AS username,
  ACCOUNT.EMAIL AS email,
  ACCOUNT.FIRSTNAME AS firstName,
  ACCOUNT.LASTNAME AS lastName,
  ACCOUNT.STATUS AS status,
  ACCOUNT.ADDR1 AS address1,
  ACCOUNT.ADDR2 AS address2,
  ACCOUNT.CITY AS city,
  ACCOUNT.STATE AS state,
  ACCOUNT.ZIP AS zip,
  ACCOUNT.COUNTRY AS country,
  ACCOUNT.PHONE AS phone,
  PROFILE.LANGPREF AS languagePreference,
  PROFILE.FAVCATEGORY AS favouriteCategoryId,
  CAST(PROFILE.MYLISTOPT AS bit) AS listOption,
  CAST(PROFILE.BANNEROPT AS bit) AS bannerOption,
  BANNERDATA.BANNERNAME AS bannerName
FROM {{schema}}.ACCOUNT
INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = :username
  AND SIGNON.PASSWORD = :password
```

FILE: GetCategory.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class GetCategoryQuery
{
    public static IQuery GetCategory(ISession session, string categoryId)
    {
        const string sql = """
            SELECT
              CATID AS categoryId,
              NAME AS name,
              DESCN AS description
            FROM {{schema}}.CATEGORY
            WHERE CATID = :categoryId
            """;

        return session.CreateSQLQuery(sql)
            .SetParameter("categoryId", categoryId)
            .SetResultTransformer(Transformers.AliasToBean<Category>());
    }
}
```

FILE: GetCategory.sql | SqlQuery
```sql
SELECT
  CATID AS categoryId,
  NAME AS name,
  DESCN AS description
FROM {{schema}}.CATEGORY
WHERE CATID = :categoryId
```

FILE: GetCategoryList.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class GetCategoryListQuery
{
    public static IQuery GetCategoryList(ISession session)
    {
        const string sql = """
            SELECT
              CATID AS categoryId,
              NAME AS name,
              DESCN AS description
            FROM {{schema}}.CATEGORY
            """;

        return session.CreateSQLQuery(sql)
            .SetResultTransformer(Transformers.AliasToBean<Category>());
    }
}
```

FILE: GetCategoryList.sql | SqlQuery
```sql
SELECT
  CATID AS categoryId,
  NAME AS name,
  DESCN AS description
FROM {{schema}}.CATEGORY
```

FILE: GetItemListByProduct.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class GetItemListByProductQuery
{
    public static IQuery GetItemListByProduct(ISession session, string productId)
    {
        const string sql = """
            SELECT
              I.ITEMID AS itemId,
              I.LISTPRICE AS listPrice,
              I.UNITCOST AS unitCost,
              I.SUPPLIER AS supplierId,
              I.STATUS AS status,
              I.ATTR1 AS attribute1,
              I.ATTR2 AS attribute2,
              I.ATTR3 AS attribute3,
              I.ATTR4 AS attribute4,
              I.ATTR5 AS attribute5
            FROM {{schema}}.ITEM I
            INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
            WHERE I.PRODUCTID = :productId
            """;

        return session.CreateSQLQuery(sql)
            .SetParameter("productId", productId)
            .SetResultTransformer(Transformers.AliasToBean<Item>());
    }
}
```

FILE: GetItemListByProduct.sql | SqlQuery
```sql
SELECT
  I.ITEMID AS itemId,
  I.LISTPRICE AS listPrice,
  I.UNITCOST AS unitCost,
  I.SUPPLIER AS supplierId,
  I.STATUS AS status,
  I.ATTR1 AS attribute1,
  I.ATTR2 AS attribute2,
  I.ATTR3 AS attribute3,
  I.ATTR4 AS attribute4,
  I.ATTR5 AS attribute5
FROM {{schema}}.ITEM I
INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
WHERE I.PRODUCTID = :productId
```

FILE: GetItem.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class GetItemQuery
{
    public static IQuery GetItem(ISession session, string itemId)
    {
        const string sql = """
            SELECT
              I.ITEMID AS itemId,
              I.LISTPRICE AS listPrice,
              I.UNITCOST AS unitCost,
              I.SUPPLIER AS supplierId,
              I.STATUS AS status,
              I.ATTR1 AS attribute1,
              I.ATTR2 AS attribute2,
              I.ATTR3 AS attribute3,
              I.ATTR4 AS attribute4,
              I.ATTR5 AS attribute5,
              V.QTY AS quantity
            FROM {{schema}}.ITEM I
            INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID
            INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
            WHERE I.ITEMID = :itemId
            """;

        return session.CreateSQLQuery(sql)
            .SetParameter("itemId", itemId)
            .SetResultTransformer(Transformers.AliasToBean<Item>());
    }
}
```

FILE: GetItem.sql | SqlQuery
```sql
SELECT
  I.ITEMID AS itemId,
  I.LISTPRICE AS listPrice,
  I.UNITCOST AS unitCost,
  I.SUPPLIER AS supplierId,
  I.STATUS AS status,
  I.ATTR1 AS attribute1,
  I.ATTR2 AS attribute2,
  I.ATTR3 AS attribute3,
  I.ATTR4 AS attribute4,
  I.ATTR5 AS attribute5,
  V.QTY AS quantity
FROM {{schema}}.ITEM I
INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID
INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
WHERE I.ITEMID = :itemId
```

FILE: GetInventoryQuantity.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetInventoryQuantityQuery
{
    public static IQuery GetInventoryQuantity(ISession session, string itemId)
    {
        const string sql = """
            SELECT QTY AS value
            FROM {{schema}}.INVENTORY
            WHERE ITEMID = :itemId
            """;

        return session.CreateSQLQuery(sql)
            .SetParameter("itemId", itemId);
    }
}
```

FILE: GetInventoryQuantity.sql | SqlQuery
```sql
SELECT QTY AS value
FROM {{schema}}.INVENTORY
WHERE ITEMID = :itemId
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class GetLineItemsByOrderIdQuery
{
    public static IQuery GetLineItemsByOrderId(ISession session, int orderId)
    {
        const string sql = """
            SELECT
              ORDERID AS orderId,
              LINENUM AS lineNumber,
              ITEMID AS itemId,
              QUANTITY AS quantity,
              UNITPRICE AS unitPrice
            FROM {{schema}}.LINEITEM
            WHERE ORDERID = :orderId
            """;

        return session.CreateSQLQuery(sql)
            .SetParameter("orderId", orderId)
            .SetResultTransformer(Transformers.AliasToBean<LineItem>());
    }
}
```

FILE: GetLineItemsByOrderId.sql | SqlQuery
```sql
SELECT
  ORDERID AS orderId,
  LINENUM AS lineNumber,
  ITEMID AS itemId,
  QUANTITY AS quantity,
  UNITPRICE AS unitPrice
FROM {{schema}}.LINEITEM
WHERE ORDERID = :orderId
```

FILE: GetOrder.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class GetOrderQuery
{
    public static IQuery GetOrder(ISession session, int orderId)
    {
        const string sql = """
            SELECT
              ORDERS.BILLADDR1 AS billAddress1,
              ORDERS.BILLADDR2 AS billAddress2,
              ORDERS.BILLCITY AS billCity,
              ORDERS.BILLCOUNTRY AS billCountry,
              ORDERS.BILLSTATE AS billState,
              ORDERS.BILLTOFIRSTNAME AS billToFirstName,
              ORDERS.BILLTOLASTNAME AS billToLastName,
              ORDERS.BILLZIP AS billZip,
              ORDERS.SHIPADDR1 AS shipAddress1,
              ORDERS.SHIPADDR2 AS shipAddress2,
              ORDERS.SHIPCITY AS shipCity,
              ORDERS.SHIPCOUNTRY AS shipCountry,
              ORDERS.SHIPSTATE AS shipState,
              ORDERS.SHIPTOFIRSTNAME AS shipToFirstName,
              ORDERS.SHIPTOLASTNAME AS shipToLastName,
              ORDERS.SHIPZIP AS shipZip,
              ORDERS.CARDTYPE AS cardType,
              ORDERS.COURIER AS courier,
              ORDERS.CREDITCARD AS creditCard,
              ORDERS.EXPRDATE AS expiryDate,
              ORDERS.LOCALE AS locale,
              ORDERS.ORDERDATE AS orderDate,
              ORDERS.ORDERID AS orderId,
              ORDERS.TOTALPRICE AS totalPrice,
              ORDERS.USERID AS username,
              ORDERSTATUS.STATUS AS status
            FROM {{schema}}.ORDERS
            INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
            WHERE ORDERS.ORDERID = :orderId
            """;

        return session.CreateSQLQuery(sql)
            .SetParameter("orderId", orderId)
            .SetResultTransformer(Transformers.AliasToBean<Order>());
    }
}
```

FILE: GetOrder.sql | SqlQuery
```sql
SELECT
  ORDERS.BILLADDR1 AS billAddress1,
  ORDERS.BILLADDR2 AS billAddress2,
  ORDERS.BILLCITY AS billCity,
  ORDERS.BILLCOUNTRY AS billCountry,
  ORDERS.BILLSTATE AS billState,
  ORDERS.BILLTOFIRSTNAME AS billToFirstName,
  ORDERS.BILLTOLASTNAME AS billToLastName,
  ORDERS.BILLZIP AS billZip,
  ORDERS.SHIPADDR1 AS shipAddress1,
  ORDERS.SHIPADDR2 AS shipAddress2,
  ORDERS.SHIPCITY AS shipCity,
  ORDERS.SHIPCOUNTRY AS shipCountry,
  ORDERS.SHIPSTATE AS shipState,
  ORDERS.SHIPTOFIRSTNAME AS shipToFirstName,
  ORDERS.SHIPTOLASTNAME AS shipToLastName,
  ORDERS.SHIPZIP AS shipZip,
  ORDERS.CARDTYPE AS cardType,
  ORDERS.COURIER AS courier,
  ORDERS.CREDITCARD AS creditCard,
  ORDERS.EXPRDATE AS expiryDate,
  ORDERS.LOCALE AS locale,
  ORDERS.ORDERDATE AS orderDate,
  ORDERS.ORDERID AS orderId,
  ORDERS.TOTALPRICE AS totalPrice,
  ORDERS.USERID AS username,
  ORDERSTATUS.STATUS AS status
FROM {{schema}}.ORDERS
INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
WHERE ORDERS.ORDERID = :orderId
```

FILE: GetOrdersByUsername.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class GetOrdersByUsernameQuery
{
    public static IQuery GetOrdersByUsername(ISession session, string username)
    {
        const string sql = """
            SELECT
              ORDERS.BILLADDR1 AS billAddress1,
              ORDERS.BILLADDR2 AS billAddress2,
              ORDERS.BILLCITY AS billCity,
              ORDERS.BILLCOUNTRY AS billCountry,
              ORDERS.BILLSTATE AS billState,
              ORDERS.BILLTOFIRSTNAME AS billToFirstName,
              ORDERS.BILLTOLASTNAME AS billToLastName,
              ORDERS.BILLZIP AS billZip,
              ORDERS.SHIPADDR1 AS shipAddress1,
              ORDERS.SHIPADDR2 AS shipAddress2,
              ORDERS.SHIPCITY AS shipCity,
              ORDERS.SHIPCOUNTRY AS shipCountry,
              ORDERS.SHIPSTATE AS shipState,
              ORDERS.SHIPTOFIRSTNAME AS shipToFirstName,
              ORDERS.SHIPTOLASTNAME AS shipToLastName,
              ORDERS.SHIPZIP AS shipZip,
              ORDERS.CARDTYPE AS cardType,
              ORDERS.COURIER AS courier,
              ORDERS.CREDITCARD AS creditCard,
              ORDERS.EXPRDATE AS expiryDate,
              ORDERS.LOCALE AS locale,
              ORDERS.ORDERDATE AS orderDate,
              ORDERS.ORDERID AS orderId,
              ORDERS.TOTALPRICE AS totalPrice,
              ORDERS.USERID AS username,
              ORDERSTATUS.STATUS AS status
            FROM {{schema}}.ORDERS
            INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
            WHERE ORDERS.USERID = :username
            ORDER BY ORDERS.ORDERDATE
            """;

        return session.CreateSQLQuery(sql)
            .SetParameter("username", username)
            .SetResultTransformer(Transformers.AliasToBean<Order>());
    }
}
```

FILE: GetOrdersByUsername.sql | SqlQuery
```sql
SELECT
  ORDERS.BILLADDR1 AS billAddress1,
  ORDERS.BILLADDR2 AS billAddress2,
  ORDERS.BILLCITY AS billCity,
  ORDERS.BILLCOUNTRY AS billCountry,
  ORDERS.BILLSTATE AS billState,
  ORDERS.BILLTOFIRSTNAME AS billToFirstName,
  ORDERS.BILLTOLASTNAME AS billToLastName,
  ORDERS.BILLZIP AS billZip,
  ORDERS.SHIPADDR1 AS shipAddress1,
  ORDERS.SHIPADDR2 AS shipAddress2,
  ORDERS.SHIPCITY AS shipCity,
  ORDERS.SHIPCOUNTRY AS shipCountry,
  ORDERS.SHIPSTATE AS shipState,
  ORDERS.SHIPTOFIRSTNAME AS shipToFirstName,
  ORDERS.SHIPTOLASTNAME AS shipToLastName,
  ORDERS.SHIPZIP AS shipZip,
  ORDERS.CARDTYPE AS cardType,
  ORDERS.COURIER AS courier,
  ORDERS.CREDITCARD AS creditCard,
  ORDERS.EXPRDATE AS expiryDate,
  ORDERS.LOCALE AS locale,
  ORDERS.ORDERDATE AS orderDate,
  ORDERS.ORDERID AS orderId,
  ORDERS.TOTALPRICE AS totalPrice,
  ORDERS.USERID AS username,
  ORDERSTATUS.STATUS AS status
FROM {{schema}}.ORDERS
INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
WHERE ORDERS.USERID = :username
ORDER BY ORDERS.ORDERDATE
```

FILE: GetProduct.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class GetProductQuery
{
    public static IQuery GetProduct(ISession session, string productId)
    {
        const string sql = """
            SELECT
              PRODUCTID AS productId,
              NAME AS name,
              DESCN AS description,
              CATEGORY AS categoryId
            FROM {{schema}}.PRODUCT
            WHERE PRODUCTID = :productId
            """;

        return session.CreateSQLQuery(sql)
            .SetParameter("productId", productId)
            .SetResultTransformer(Transformers.AliasToBean<Product>());
    }
}
```

FILE: GetProduct.sql | SqlQuery
```sql
SELECT
  PRODUCTID AS productId,
  NAME AS name,
  DESCN AS description,
  CATEGORY AS categoryId
FROM {{schema}}.PRODUCT
WHERE PRODUCTID = :productId
```

FILE: GetProductListByCategory.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class GetProductListByCategoryQuery
{
    public static IQuery GetProductListByCategory(ISession session, string categoryId)
    {
        const string sql = """
            SELECT
              PRODUCTID AS productId,
              NAME AS name,
              DESCN AS description,
              CATEGORY AS categoryId
            FROM {{schema}}.PRODUCT
            WHERE CATEGORY = :categoryId
            """;

        return session.CreateSQLQuery(sql)
            .SetParameter("categoryId", categoryId)
            .SetResultTransformer(Transformers.AliasToBean<Product>());
    }
}
```

FILE: GetProductListByCategory.sql | SqlQuery
```sql
SELECT
  PRODUCTID AS productId,
  NAME AS name,
  DESCN AS description,
  CATEGORY AS categoryId
FROM {{schema}}.PRODUCT
WHERE CATEGORY = :categoryId
```

FILE: SearchProductList.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class SearchProductListQuery
{
    public static IQuery SearchProductList(ISession session, string keywords)
    {
        const string sql = """
            SELECT
              PRODUCTID AS productId,
              NAME AS name,
              DESCN AS description,
              CATEGORY AS categoryId
            FROM {{schema}}.PRODUCT
            WHERE lower(NAME) LIKE :keywords
            """;

        return session.CreateSQLQuery(sql)
            .SetParameter("keywords", keywords)
            .SetResultTransformer(Transformers.AliasToBean<Product>());
    }
}
```

FILE: SearchProductList.sql | SqlQuery
```sql
SELECT
  PRODUCTID AS productId,
  NAME AS name,
  DESCN AS description,
  CATEGORY AS categoryId
FROM {{schema}}.PRODUCT
WHERE lower(NAME) LIKE :keywords
```

FILE: GetSequence.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class GetSequenceQuery
{
    public static IQuery GetSequence(ISession session, string name)
    {
        const string sql = """
            SELECT NAME AS name, NEXTID AS nextId
            FROM {{schema}}.SEQUENCE
            WHERE NAME = :name
            """;

        return session.CreateSQLQuery(sql)
            .SetParameter("name", name)
            .SetResultTransformer(Transformers.AliasToBean<Sequence>());
    }
}
```

FILE: GetSequence.sql | SqlQuery
```sql
SELECT NAME AS name, NEXTID AS nextId
FROM {{schema}}.SEQUENCE
WHERE NAME = :name
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity and query files use the namespace Shop, as in the form example; the Java package org.mybatis.jpetstore.domain is not turned into a C# namespace.",
    "Every query is written as native SQL (session.CreateSQLQuery) with the MyBatis SQL kept, including its inner joins, so the row multiplicity of the source is kept (ORDERSTATUS, BANNERDATA and INVENTORY joins). Rows are materialised with Transformers.AliasToBean<T>(); every SQL column is aliased to the exact property name. Therefore there are no HQL or LINQ files.",
    "Entity properties keep the camelCase names of the Java properties (username, firstName, listPrice, ...), because NHibernate does not require another spelling.",
    "Entity mappings exist for all seven entities, but the translated queries do not read through them; they are valid mappings used for the session factory and for entity loading.",
    "Account.bannerName is set by the account queries from BANNERDATA but is not mapped, because the join from PROFILE.FAVCATEGORY to BANNERDATA cannot be expressed as an hbm join keyed on the root id.",
    "Account.password is not selected by the account queries, as in MyBatis, so it stays null in query results; it is mapped through the SIGNON join for completeness only.",
    "Item.product is not populated by the item queries (AliasToBean cannot set the nested product.* columns that MyBatis fills). The compared fields of those queries do not include product.",
    "LineItem.item, Order.lineItems and the computed LineItem.total and Order.formattedOrderDate are not populated by the queries, as in MyBatis; total and formattedOrderDate are computed from the mapped values.",
    "listOption and bannerOption are read with CAST(... AS bit) so that a bit or an integer column gives the boolean the entity needs.",
    "GetInventoryQuantity returns, for each row, the single int value as NHibernate returns a single-column native SQL result (a scalar, not a one-element array). This is a deviation from the array form described for projections.",
    "Category.categoryId, Product.productId and Item.itemId are trimmed in their setters, as the Java setters do; the AliasToBean assignment goes through the setter, so the trimming also applies to query results.",
    "Cart and CartItem are not part of the input, so LineItem(int, CartItem), Order.initOrder and Order.addLineItem(CartItem) are not translated.",
    "Mapper methods with no statement in the input XML (insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, updateInventoryQuantity, insertLineItem, insertOrder, insertOrderStatus, updateSequence) are not translated, because no SQL exists for them and the task asks only for the listed queries.",
    "GetSequence is translated although it is not in the caller's list, so that SequenceMapper.xml is fully covered.",
    "Keys assumed for the mapping (they do not change query results): ACCOUNT.USERID, CATEGORY.CATID, PRODUCT.PRODUCTID, ITEM.ITEMID, ORDERS.ORDERID as identity, LINEITEM(ORDERID, LINENUM) as composite key, SEQUENCE.NAME; INVENTORY.ITEMID, SIGNON.USERNAME, PROFILE.USERID and ORDERSTATUS.ORDERID are the join keys.",
    "LineItem uses a composite-id with mapped=\"true\" and therefore overrides Equals and GetHashCode on orderId and lineNumber.",
    "The hbm document has no assembly attribute; class names are resolved through the namespace attribute and the caller's build adds the assembly name.",
    "Every table reference, including the schema attributes of classes and joins and each FROM and JOIN in the SQL, uses {{schema}}.",
    "Each query method embeds the same SQL text as its .sql file; parameters are named as in the source (:username, :password, :categoryId, :productId, :itemId, :orderId, :keywords, :name) and are set with SetParameter.",
    "Query classes are named <Method>Query, so that the one-class-per-file rule does not create duplicate type names for the two account queries and the two order queries.",
    "Dates are read as datetime values without any time zone conversion; the server and process run in UTC, so no conversion is needed.",
    "The ORDER BY of GetOrdersByUsername is kept, so the row order of that query is the order of ORDERS.ORDERDATE as in MyBatis."
  ]
}
```