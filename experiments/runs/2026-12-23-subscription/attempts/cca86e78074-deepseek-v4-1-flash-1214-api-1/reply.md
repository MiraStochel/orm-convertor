FILE: Domain.cs | CSharpEntity
```csharp
using System;

namespace org.mybatis.jpetstore.domain;

public class Account
{
    public virtual string username { get; set; } = default!;
    public virtual string? password { get; set; }
    public virtual string email { get; set; } = default!;
    public virtual string firstName { get; set; } = default!;
    public virtual string lastName { get; set; } = default!;
    public virtual string? status { get; set; }
    public virtual string address1 { get; set; } = default!;
    public virtual string? address2 { get; set; }
    public virtual string city { get; set; } = default!;
    public virtual string state { get; set; } = default!;
    public virtual string zip { get; set; } = default!;
    public virtual string country { get; set; } = default!;
    public virtual string phone { get; set; } = default!;
    public virtual string? favouriteCategoryId { get; set; }
    public virtual string languagePreference { get; set; } = default!;
    public virtual bool listOption { get; set; }
    public virtual bool bannerOption { get; set; }
    public virtual string? bannerName { get; set; }
}

public class Category
{
    public virtual string categoryId { get; set; } = default!;
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
}

public class Product
{
    public virtual string productId { get; set; } = default!;
    public virtual string categoryId { get; set; } = default!;
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
}

public class Item
{
    public virtual string itemId { get; set; } = default!;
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
}

[Serializable]
public class LineItem
{
    public virtual int orderId { get; set; }
    public virtual int lineNumber { get; set; }
    public virtual int quantity { get; set; }
    public virtual string itemId { get; set; } = default!;
    public virtual decimal? unitPrice { get; set; }
    public virtual Item? item { get; set; }
    public virtual decimal? total => item is null ? null : item.listPrice * quantity;

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not LineItem other)
        {
            return false;
        }

        return orderId == other.orderId && lineNumber == other.lineNumber;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(orderId, lineNumber);
    }
}

public class Order
{
    public virtual int orderId { get; set; }
    public virtual string username { get; set; } = default!;
    public virtual DateTime orderDate { get; set; }
    public virtual string shipAddress1 { get; set; } = default!;
    public virtual string? shipAddress2 { get; set; }
    public virtual string shipCity { get; set; } = default!;
    public virtual string shipState { get; set; } = default!;
    public virtual string shipZip { get; set; } = default!;
    public virtual string shipCountry { get; set; } = default!;
    public virtual string billAddress1 { get; set; } = default!;
    public virtual string? billAddress2 { get; set; }
    public virtual string billCity { get; set; } = default!;
    public virtual string billState { get; set; } = default!;
    public virtual string billZip { get; set; } = default!;
    public virtual string billCountry { get; set; } = default!;
    public virtual string courier { get; set; } = default!;
    public virtual decimal totalPrice { get; set; }
    public virtual string billToFirstName { get; set; } = default!;
    public virtual string billToLastName { get; set; } = default!;
    public virtual string shipToFirstName { get; set; } = default!;
    public virtual string shipToLastName { get; set; } = default!;
    public virtual string creditCard { get; set; } = default!;
    public virtual string expiryDate { get; set; } = default!;
    public virtual string cardType { get; set; } = default!;
    public virtual string locale { get; set; } = default!;
    public virtual string? status { get; set; }
    public virtual IList<LineItem> lineItems { get; set; } = new List<LineItem>();
}

public class Sequence
{
    public virtual string name { get; set; } = default!;
    public virtual int nextId { get; set; }
}

public class Inventory
{
    public virtual string itemId { get; set; } = default!;
    public virtual int quantity { get; set; }
}
```

FILE: Domain.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">
  <class name="Account" table="account" schema="{{schema}}">
    <id name="username" column="userid" type="AnsiString">
      <generator class="assigned" />
    </id>
    <property name="email" column="email" type="AnsiString" not-null="true" />
    <property name="firstName" column="firstname" type="AnsiString" not-null="true" />
    <property name="lastName" column="lastname" type="AnsiString" not-null="true" />
    <property name="status" column="status" type="AnsiString" />
    <property name="address1" column="addr1" type="AnsiString" not-null="true" />
    <property name="address2" column="addr2" type="AnsiString" />
    <property name="city" column="city" type="AnsiString" not-null="true" />
    <property name="state" column="state" type="AnsiString" not-null="true" />
    <property name="zip" column="zip" type="AnsiString" not-null="true" />
    <property name="country" column="country" type="AnsiString" not-null="true" />
    <property name="phone" column="phone" type="AnsiString" not-null="true" />
  </class>

  <class name="Category" table="category" schema="{{schema}}">
    <id name="categoryId" column="catid" type="AnsiString">
      <generator class="assigned" />
    </id>
    <property name="name" column="name" type="AnsiString" />
    <property name="description" column="descn" type="AnsiString" />
  </class>

  <class name="Product" table="product" schema="{{schema}}">
    <id name="productId" column="productid" type="AnsiString">
      <generator class="assigned" />
    </id>
    <property name="categoryId" column="category" type="AnsiString" not-null="true" />
    <property name="name" column="name" type="AnsiString" />
    <property name="description" column="descn" type="AnsiString" />
  </class>

  <class name="Item" table="item" schema="{{schema}}">
    <id name="itemId" column="itemid" type="AnsiString">
      <generator class="assigned" />
    </id>
    <property name="listPrice" column="listprice" type="Decimal" />
    <property name="unitCost" column="unitcost" type="Decimal" />
    <property name="supplierId" column="supplier" type="Int32" />
    <property name="status" column="status" type="AnsiString" />
    <property name="attribute1" column="attr1" type="AnsiString" />
    <property name="attribute2" column="attr2" type="AnsiString" />
    <property name="attribute3" column="attr3" type="AnsiString" />
    <property name="attribute4" column="attr4" type="AnsiString" />
    <property name="attribute5" column="attr5" type="AnsiString" />
    <many-to-one name="product" column="productid" class="Product" not-null="true" />
  </class>

  <class name="LineItem" table="lineitem" schema="{{schema}}">
    <composite-id>
      <key-property name="orderId" column="orderid" type="Int32" />
      <key-property name="lineNumber" column="linenum" type="Int32" />
    </composite-id>
    <property name="itemId" column="itemid" type="AnsiString" not-null="true" />
    <property name="quantity" column="quantity" type="Int32" not-null="true" />
    <property name="unitPrice" column="unitprice" type="Decimal" not-null="true" />
  </class>

  <class name="Order" table="orders" schema="{{schema}}">
    <id name="orderId" column="orderid" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="username" column="userid" type="AnsiString" not-null="true" />
    <property name="orderDate" column="orderdate" type="Date" not-null="true" />
    <property name="shipAddress1" column="shipaddr1" type="AnsiString" not-null="true" />
    <property name="shipAddress2" column="shipaddr2" type="AnsiString" />
    <property name="shipCity" column="shipcity" type="AnsiString" not-null="true" />
    <property name="shipState" column="shipstate" type="AnsiString" not-null="true" />
    <property name="shipZip" column="shipzip" type="AnsiString" not-null="true" />
    <property name="shipCountry" column="shipcountry" type="AnsiString" not-null="true" />
    <property name="billAddress1" column="billaddr1" type="AnsiString" not-null="true" />
    <property name="billAddress2" column="billaddr2" type="AnsiString" />
    <property name="billCity" column="billcity" type="AnsiString" not-null="true" />
    <property name="billState" column="billstate" type="AnsiString" not-null="true" />
    <property name="billZip" column="billzip" type="AnsiString" not-null="true" />
    <property name="billCountry" column="billcountry" type="AnsiString" not-null="true" />
    <property name="courier" column="courier" type="AnsiString" not-null="true" />
    <property name="totalPrice" column="totalprice" type="Decimal" not-null="true" />
    <property name="billToFirstName" column="billtofirstname" type="AnsiString" not-null="true" />
    <property name="billToLastName" column="billtolastname" type="AnsiString" not-null="true" />
    <property name="shipToFirstName" column="shiptofirstname" type="AnsiString" not-null="true" />
    <property name="shipToLastName" column="shiptolastname" type="AnsiString" not-null="true" />
    <property name="creditCard" column="creditcard" type="AnsiString" not-null="true" />
    <property name="expiryDate" column="exprdate" type="AnsiString" not-null="true" />
    <property name="cardType" column="cardtype" type="AnsiString" not-null="true" />
    <property name="locale" column="locale" type="AnsiString" not-null="true" />
  </class>

  <class name="Sequence" table="sequence" schema="{{schema}}">
    <id name="name" column="name" type="AnsiString">
      <generator class="assigned" />
    </id>
    <property name="nextId" column="nextid" type="Int32" not-null="true" />
  </class>

  <class name="Inventory" table="inventory" schema="{{schema}}">
    <id name="itemId" column="itemid" type="AnsiString">
      <generator class="assigned" />
    </id>
    <property name="quantity" column="qty" type="Int32" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: GetAccountByUsername.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameQuery
{
    public static IQuery GetAccountByUsername(ISession session, string username)
    {
        return session.CreateSQLQuery(
            "SELECT S.USERNAME AS username, "
            + "A.EMAIL AS email, "
            + "A.FIRSTNAME AS firstName, "
            + "A.LASTNAME AS lastName, "
            + "A.STATUS AS status, "
            + "A.ADDR1 AS address1, "
            + "A.ADDR2 AS address2, "
            + "A.CITY AS city, "
            + "A.STATE AS state, "
            + "A.ZIP AS zip, "
            + "A.COUNTRY AS country, "
            + "A.PHONE AS phone, "
            + "P.LANGPREF AS languagePreference, "
            + "P.FAVCATEGORY AS favouriteCategoryId, "
            + "ISNULL(CAST(P.MYLISTOPT AS bit), 0) AS listOption, "
            + "ISNULL(CAST(P.BANNEROPT AS bit), 0) AS bannerOption, "
            + "B.BANNERNAME AS bannerName "
            + "FROM {{schema}}.ACCOUNT A "
            + "INNER JOIN {{schema}}.SIGNON S ON S.USERNAME = A.USERID "
            + "INNER JOIN {{schema}}.PROFILE P ON P.USERID = A.USERID "
            + "INNER JOIN {{schema}}.BANNERDATA B ON P.FAVCATEGORY = B.FAVCATEGORY "
            + "WHERE A.USERID = :username")
            .SetParameter("username", username)
            .SetResultTransformer(Transformers.AliasToBean<Account>());
    }
}
```

FILE: GetAccountByUsername.sql | SqlQuery
```sql
SELECT S.USERNAME AS username,
       A.EMAIL AS email,
       A.FIRSTNAME AS firstName,
       A.LASTNAME AS lastName,
       A.STATUS AS status,
       A.ADDR1 AS address1,
       A.ADDR2 AS address2,
       A.CITY AS city,
       A.STATE AS state,
       A.ZIP AS zip,
       A.COUNTRY AS country,
       A.PHONE AS phone,
       P.LANGPREF AS languagePreference,
       P.FAVCATEGORY AS favouriteCategoryId,
       ISNULL(CAST(P.MYLISTOPT AS bit), 0) AS listOption,
       ISNULL(CAST(P.BANNEROPT AS bit), 0) AS bannerOption,
       B.BANNERNAME AS bannerName
FROM {{schema}}.ACCOUNT A
INNER JOIN {{schema}}.SIGNON S ON S.USERNAME = A.USERID
INNER JOIN {{schema}}.PROFILE P ON P.USERID = A.USERID
INNER JOIN {{schema}}.BANNERDATA B ON P.FAVCATEGORY = B.FAVCATEGORY
WHERE A.USERID = :username
```

FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static IQuery GetAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        return session.CreateSQLQuery(
            "SELECT S.USERNAME AS username, "
            + "A.EMAIL AS email, "
            + "A.FIRSTNAME AS firstName, "
            + "A.LASTNAME AS lastName, "
            + "A.STATUS AS status, "
            + "A.ADDR1 AS address1, "
            + "A.ADDR2 AS address2, "
            + "A.CITY AS city, "
            + "A.STATE AS state, "
            + "A.ZIP AS zip, "
            + "A.COUNTRY AS country, "
            + "A.PHONE AS phone, "
            + "P.LANGPREF AS languagePreference, "
            + "P.FAVCATEGORY AS favouriteCategoryId, "
            + "ISNULL(CAST(P.MYLISTOPT AS bit), 0) AS listOption, "
            + "ISNULL(CAST(P.BANNEROPT AS bit), 0) AS bannerOption, "
            + "B.BANNERNAME AS bannerName "
            + "FROM {{schema}}.ACCOUNT A "
            + "INNER JOIN {{schema}}.SIGNON S ON S.USERNAME = A.USERID "
            + "INNER JOIN {{schema}}.PROFILE P ON P.USERID = A.USERID "
            + "INNER JOIN {{schema}}.BANNERDATA B ON P.FAVCATEGORY = B.FAVCATEGORY "
            + "WHERE A.USERID = :username AND S.PASSWORD = :password")
            .SetParameter("username", username)
            .SetParameter("password", password)
            .SetResultTransformer(Transformers.AliasToBean<Account>());
    }
}
```

FILE: GetAccountByUsernameAndPassword.sql | SqlQuery
```sql
SELECT S.USERNAME AS username,
       A.EMAIL AS email,
       A.FIRSTNAME AS firstName,
       A.LASTNAME AS lastName,
       A.STATUS AS status,
       A.ADDR1 AS address1,
       A.ADDR2 AS address2,
       A.CITY AS city,
       A.STATE AS state,
       A.ZIP AS zip,
       A.COUNTRY AS country,
       A.PHONE AS phone,
       P.LANGPREF AS languagePreference,
       P.FAVCATEGORY AS favouriteCategoryId,
       ISNULL(CAST(P.MYLISTOPT AS bit), 0) AS listOption,
       ISNULL(CAST(P.BANNEROPT AS bit), 0) AS bannerOption,
       B.BANNERNAME AS bannerName
FROM {{schema}}.ACCOUNT A
INNER JOIN {{schema}}.SIGNON S ON S.USERNAME = A.USERID
INNER JOIN {{schema}}.PROFILE P ON P.USERID = A.USERID
INNER JOIN {{schema}}.BANNERDATA B ON P.FAVCATEGORY = B.FAVCATEGORY
WHERE A.USERID = :username
  AND S.PASSWORD = :password
```

FILE: GetCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    public static IQuery GetCategory(ISession session, string categoryId)
    {
        return session.CreateQuery(
            "from Category c where c.categoryId = :categoryId")
            .SetParameter("categoryId", categoryId);
    }
}
```

FILE: GetCategory.hql | HqlQuery
```hql
from Category c where c.categoryId = :categoryId
```

FILE: GetCategoryList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryListQuery
{
    public static IQuery GetCategoryList(ISession session)
    {
        return session.CreateQuery("from Category c");
    }
}
```

FILE: GetCategoryList.hql | HqlQuery
```hql
from Category c
```

FILE: GetItemListByProduct.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    public static IQuery GetItemListByProduct(ISession session, string productId)
    {
        return session.CreateSQLQuery(
            "SELECT I.ITEMID AS itemId, "
            + "I.LISTPRICE AS listPrice, "
            + "I.UNITCOST AS unitCost, "
            + "ISNULL(I.SUPPLIER, 0) AS supplierId, "
            + "I.STATUS AS status, "
            + "I.ATTR1 AS attribute1, "
            + "I.ATTR2 AS attribute2, "
            + "I.ATTR3 AS attribute3, "
            + "I.ATTR4 AS attribute4, "
            + "I.ATTR5 AS attribute5 "
            + "FROM {{schema}}.ITEM I "
            + "INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID "
            + "WHERE I.PRODUCTID = :productId")
            .SetParameter("productId", productId)
            .SetResultTransformer(Transformers.AliasToBean<Item>());
    }
}
```

FILE: GetItemListByProduct.sql | SqlQuery
```sql
SELECT I.ITEMID AS itemId,
       I.LISTPRICE AS listPrice,
       I.UNITCOST AS unitCost,
       ISNULL(I.SUPPLIER, 0) AS supplierId,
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

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    public static IQuery GetItem(ISession session, string itemId)
    {
        return session.CreateSQLQuery(
            "SELECT I.ITEMID AS itemId, "
            + "I.LISTPRICE AS listPrice, "
            + "I.UNITCOST AS unitCost, "
            + "ISNULL(I.SUPPLIER, 0) AS supplierId, "
            + "I.STATUS AS status, "
            + "I.ATTR1 AS attribute1, "
            + "I.ATTR2 AS attribute2, "
            + "I.ATTR3 AS attribute3, "
            + "I.ATTR4 AS attribute4, "
            + "I.ATTR5 AS attribute5, "
            + "V.QTY AS quantity "
            + "FROM {{schema}}.ITEM I "
            + "INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID "
            + "INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID "
            + "WHERE I.ITEMID = :itemId")
            .SetParameter("itemId", itemId)
            .SetResultTransformer(Transformers.AliasToBean<Item>());
    }
}
```

FILE: GetItem.sql | SqlQuery
```sql
SELECT I.ITEMID AS itemId,
       I.LISTPRICE AS listPrice,
       I.UNITCOST AS unitCost,
       ISNULL(I.SUPPLIER, 0) AS supplierId,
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

FILE: GetInventoryQuantity.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    public static IQueryable<object> GetInventoryQuantity(ISession session, string itemId)
    {
        return session.Query<Inventory>()
            .Where(i => i.itemId == itemId)
            .Select(i => new { value = i.quantity });
    }
}
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
    public static IQuery GetLineItemsByOrderId(ISession session, int orderId)
    {
        return session.CreateQuery(
            "from LineItem li where li.orderId = :orderId")
            .SetParameter("orderId", orderId);
    }
}
```

FILE: GetLineItemsByOrderId.hql | HqlQuery
```hql
from LineItem li where li.orderId = :orderId
```

FILE: GetOrder.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    public static IQuery GetOrder(ISession session, int orderId)
    {
        return session.CreateSQLQuery(
            "SELECT O.BILLADDR1 AS billAddress1, "
            + "O.BILLADDR2 AS billAddress2, "
            + "O.BILLCITY AS billCity, "
            + "O.BILLCOUNTRY AS billCountry, "
            + "O.BILLSTATE AS billState, "
            + "O.BILLTOFIRSTNAME AS billToFirstName, "
            + "O.BILLTOLASTNAME AS billToLastName, "
            + "O.BILLZIP AS billZip, "
            + "O.SHIPADDR1 AS shipAddress1, "
            + "O.SHIPADDR2 AS shipAddress2, "
            + "O.SHIPCITY AS shipCity, "
            + "O.SHIPCOUNTRY AS shipCountry, "
            + "O.SHIPSTATE AS shipState, "
            + "O.SHIPTOFIRSTNAME AS shipToFirstName, "
            + "O.SHIPTOLASTNAME AS shipToLastName, "
            + "O.SHIPZIP AS shipZip, "
            + "O.CARDTYPE AS cardType, "
            + "O.COURIER AS courier, "
            + "O.CREDITCARD AS creditCard, "
            + "O.EXPRDATE AS expiryDate, "
            + "O.LOCALE AS locale, "
            + "O.ORDERDATE AS orderDate, "
            + "O.ORDERID AS orderId, "
            + "O.TOTALPRICE AS totalPrice, "
            + "O.USERID AS username, "
            + "OS.STATUS AS status "
            + "FROM {{schema}}.ORDERS O "
            + "INNER JOIN {{schema}}.ORDERSTATUS OS ON O.ORDERID = OS.ORDERID "
            + "WHERE O.ORDERID = :orderId")
            .SetParameter("orderId", orderId)
            .SetResultTransformer(Transformers.AliasToBean<Order>());
    }
}
```

FILE: GetOrder.sql | SqlQuery
```sql
SELECT O.BILLADDR1 AS billAddress1,
       O.BILLADDR2 AS billAddress2,
       O.BILLCITY AS billCity,
       O.BILLCOUNTRY AS billCountry,
       O.BILLSTATE AS billState,
       O.BILLTOFIRSTNAME AS billToFirstName,
       O.BILLTOLASTNAME AS billToLastName,
       O.BILLZIP AS billZip,
       O.SHIPADDR1 AS shipAddress1,
       O.SHIPADDR2 AS shipAddress2,
       O.SHIPCITY AS shipCity,
       O.SHIPCOUNTRY AS shipCountry,
       O.SHIPSTATE AS shipState,
       O.SHIPTOFIRSTNAME AS shipToFirstName,
       O.SHIPTOLASTNAME AS shipToLastName,
       O.SHIPZIP AS shipZip,
       O.CARDTYPE AS cardType,
       O.COURIER AS courier,
       O.CREDITCARD AS creditCard,
       O.EXPRDATE AS expiryDate,
       O.LOCALE AS locale,
       O.ORDERDATE AS orderDate,
       O.ORDERID AS orderId,
       O.TOTALPRICE AS totalPrice,
       O.USERID AS username,
       OS.STATUS AS status
FROM {{schema}}.ORDERS O
INNER JOIN {{schema}}.ORDERSTATUS OS ON O.ORDERID = OS.ORDERID
WHERE O.ORDERID = :orderId
```

FILE: GetOrdersByUsername.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    public static IQuery GetOrdersByUsername(ISession session, string username)
    {
        return session.CreateSQLQuery(
            "SELECT O.BILLADDR1 AS billAddress1, "
            + "O.BILLADDR2 AS billAddress2, "
            + "O.BILLCITY AS billCity, "
            + "O.BILLCOUNTRY AS billCountry, "
            + "O.BILLSTATE AS billState, "
            + "O.BILLTOFIRSTNAME AS billToFirstName, "
            + "O.BILLTOLASTNAME AS billToLastName, "
            + "O.BILLZIP AS billZip, "
            + "O.SHIPADDR1 AS shipAddress1, "
            + "O.SHIPADDR2 AS shipAddress2, "
            + "O.SHIPCITY AS shipCity, "
            + "O.SHIPCOUNTRY AS shipCountry, "
            + "O.SHIPSTATE AS shipState, "
            + "O.SHIPTOFIRSTNAME AS shipToFirstName, "
            + "O.SHIPTOLASTNAME AS shipToLastName, "
            + "O.SHIPZIP AS shipZip, "
            + "O.CARDTYPE AS cardType, "
            + "O.COURIER AS courier, "
            + "O.CREDITCARD AS creditCard, "
            + "O.EXPRDATE AS expiryDate, "
            + "O.LOCALE AS locale, "
            + "O.ORDERDATE AS orderDate, "
            + "O.ORDERID AS orderId, "
            + "O.TOTALPRICE AS totalPrice, "
            + "O.USERID AS username, "
            + "OS.STATUS AS status "
            + "FROM {{schema}}.ORDERS O "
            + "INNER JOIN {{schema}}.ORDERSTATUS OS ON O.ORDERID = OS.ORDERID "
            + "WHERE O.USERID = :username "
            + "ORDER BY O.ORDERDATE")
            .SetParameter("username", username)
            .SetResultTransformer(Transformers.AliasToBean<Order>());
    }
}
```

FILE: GetOrdersByUsername.sql | SqlQuery
```sql
SELECT O.BILLADDR1 AS billAddress1,
       O.BILLADDR2 AS billAddress2,
       O.BILLCITY AS billCity,
       O.BILLCOUNTRY AS billCountry,
       O.BILLSTATE AS billState,
       O.BILLTOFIRSTNAME AS billToFirstName,
       O.BILLTOLASTNAME AS billToLastName,
       O.BILLZIP AS billZip,
       O.SHIPADDR1 AS shipAddress1,
       O.SHIPADDR2 AS shipAddress2,
       O.SHIPCITY AS shipCity,
       O.SHIPCOUNTRY AS shipCountry,
       O.SHIPSTATE AS shipState,
       O.SHIPTOFIRSTNAME AS shipToFirstName,
       O.SHIPTOLASTNAME AS shipToLastName,
       O.SHIPZIP AS shipZip,
       O.CARDTYPE AS cardType,
       O.COURIER AS courier,
       O.CREDITCARD AS creditCard,
       O.EXPRDATE AS expiryDate,
       O.LOCALE AS locale,
       O.ORDERDATE AS orderDate,
       O.ORDERID AS orderId,
       O.TOTALPRICE AS totalPrice,
       O.USERID AS username,
       OS.STATUS AS status
FROM {{schema}}.ORDERS O
INNER JOIN {{schema}}.ORDERSTATUS OS ON O.ORDERID = OS.ORDERID
WHERE O.USERID = :username
ORDER BY O.ORDERDATE
```

FILE: GetProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
    public static IQuery GetProduct(ISession session, string productId)
    {
        return session.CreateQuery(
            "from Product p where p.productId = :productId")
            .SetParameter("productId", productId);
    }
}
```

FILE: GetProduct.hql | HqlQuery
```hql
from Product p where p.productId = :productId
```

FILE: GetProductListByCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
    public static IQuery GetProductListByCategory(ISession session, string categoryId)
    {
        return session.CreateQuery(
            "from Product p where p.categoryId = :categoryId")
            .SetParameter("categoryId", categoryId);
    }
}
```

FILE: GetProductListByCategory.hql | HqlQuery
```hql
from Product p where p.categoryId = :categoryId
```

FILE: SearchProductList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
    public static IQuery SearchProductList(ISession session, string keywords)
    {
        return session.CreateQuery(
            "from Product p where lower(p.name) like :keywords")
            .SetParameter("keywords", keywords);
    }
}
```

FILE: SearchProductList.hql | HqlQuery
```hql
from Product p where lower(p.name) like :keywords
```

FILE: GetSequence.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    public static IQuery GetSequence(ISession session, Sequence sequence)
    {
        return session.CreateQuery(
            "from Sequence s where s.name = :name")
            .SetParameter("name", sequence.name);
    }
}
```

FILE: GetSequence.hql | HqlQuery
```hql
from Sequence s where s.name = :name
```

REPORT:

```json
{
  "model": "GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only SELECT operations are represented as query files; mapper insert/update methods have no counterpart in the required query-only answer shape.",
    "The unlisted SequenceMapper select was also translated as GetSequence to cover every SELECT in the input.",
    "Multi-table entity results are returned as entity-class instances via native SQL and NHibernate AliasToBean, preserving the source joins and duplicate rows; the inventory scalar projection uses NHibernate LINQ.",
    "Null SQL values read into Java primitive fields are reproduced as zero or false: nullable supplier is returned as 0, and nullable profile list/banner options are cast to bit and default to false.",
    "Item.product, LineItem.item/total and Order.lineItems are retained as entity properties but are not inspected by the caller; multi-table SQL therefore does not populate the nested Product property."
  ]
}
```