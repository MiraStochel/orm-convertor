FILE: Account.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Account
{
    public virtual string? username { get; set; }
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
    public string? bannerName { get; set; }
}
```

FILE: Category.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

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
namespace org.mybatis.jpetstore.domain;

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

    public override string ToString() => "(" + itemId + "-" + product?.productId + ")";
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class LineItem
{
    public virtual int orderId { get; set; }
    public virtual int lineNumber { get; set; }
    public virtual int quantity { get; set; }
    public virtual string? itemId { get; set; }
    public virtual decimal? unitPrice { get; set; }
    public Item? item { get; set; }

    public decimal? total => item?.listPrice * quantity;

    public override bool Equals(object? obj) =>
        obj is LineItem other && orderId == other.orderId && lineNumber == other.lineNumber;

    public override int GetHashCode() => HashCode.Combine(orderId, lineNumber);
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System.Globalization;

namespace org.mybatis.jpetstore.domain;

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
    public string? status { get; set; }
    public List<LineItem> lineItems { get; set; } = new();

    public string? formattedOrderDate =>
        orderDate?.ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture);
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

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
namespace org.mybatis.jpetstore.domain;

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

FILE: Domain.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">

  <class name="Account" table="ACCOUNT" schema="{{schema}}">
    <id name="username" column="USERID">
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
    <join table="PROFILE" schema="{{schema}}" optional="false">
      <key column="USERID" />
      <property name="languagePreference" column="LANGPREF" />
      <property name="favouriteCategoryId" column="FAVCATEGORY" />
      <property name="listOption" column="MYLISTOPT" />
      <property name="bannerOption" column="BANNEROPT" />
    </join>
  </class>

  <class name="Category" table="CATEGORY" schema="{{schema}}">
    <id name="categoryId" column="CATID">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" />
    <property name="description" column="DESCN" />
  </class>

  <class name="Product" table="PRODUCT" schema="{{schema}}">
    <id name="productId" column="PRODUCTID">
      <generator class="assigned" />
    </id>
    <property name="categoryId" column="CATEGORY" />
    <property name="name" column="NAME" />
    <property name="description" column="DESCN" />
  </class>

  <class name="Item" table="ITEM" schema="{{schema}}">
    <id name="itemId" column="ITEMID">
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
    <join table="INVENTORY" schema="{{schema}}" optional="false">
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
    <id name="orderId" column="ORDERID">
      <generator class="assigned" />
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
  </class>

  <class name="Sequence" table="SEQUENCE" schema="{{schema}}">
    <id name="name" column="NAME">
      <generator class="assigned" />
    </id>
    <property name="nextId" column="NEXTID" />
  </class>

</hibernate-mapping>
```

FILE: getAccountByUsername.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class getAccountByUsernameQuery
{
    public static IQuery getAccountByUsername(ISession session, string username)
    {
        return session.CreateSQLQuery("""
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
              CAST(ISNULL(PROFILE.MYLISTOPT, 0) AS bit) AS listOption,
              CAST(ISNULL(PROFILE.BANNEROPT, 0) AS bit) AS bannerOption,
              BANNERDATA.BANNERNAME AS bannerName
            FROM {{schema}}.ACCOUNT
            INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
            INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
            INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
            WHERE ACCOUNT.USERID = :username
            """)
            .SetParameter("username", username)
            .SetResultTransformer(Transformers.AliasToBean(typeof(Account)));
    }
}
```

FILE: getAccountByUsername.sql | SqlQuery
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
  CAST(ISNULL(PROFILE.MYLISTOPT, 0) AS bit) AS listOption,
  CAST(ISNULL(PROFILE.BANNEROPT, 0) AS bit) AS bannerOption,
  BANNERDATA.BANNERNAME AS bannerName
FROM {{schema}}.ACCOUNT
INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = :username
```

FILE: getAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class getAccountByUsernameAndPasswordQuery
{
    public static IQuery getAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        return session.CreateSQLQuery("""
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
              CAST(ISNULL(PROFILE.MYLISTOPT, 0) AS bit) AS listOption,
              CAST(ISNULL(PROFILE.BANNEROPT, 0) AS bit) AS bannerOption,
              BANNERDATA.BANNERNAME AS bannerName
            FROM {{schema}}.ACCOUNT
            INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
            INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
            INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
            WHERE ACCOUNT.USERID = :username
              AND SIGNON.PASSWORD = :password
            """)
            .SetParameter("username", username)
            .SetParameter("password", password)
            .SetResultTransformer(Transformers.AliasToBean(typeof(Account)));
    }
}
```

FILE: getAccountByUsernameAndPassword.sql | SqlQuery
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
  CAST(ISNULL(PROFILE.MYLISTOPT, 0) AS bit) AS listOption,
  CAST(ISNULL(PROFILE.BANNEROPT, 0) AS bit) AS bannerOption,
  BANNERDATA.BANNERNAME AS bannerName
FROM {{schema}}.ACCOUNT
INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = :username
  AND SIGNON.PASSWORD = :password
```

FILE: getCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class getCategoryQuery
{
    public static IQuery getCategory(ISession session, string categoryId)
    {
        return session.CreateQuery("from Category c where c.categoryId = :categoryId")
            .SetParameter("categoryId", categoryId);
    }
}
```

FILE: getCategory.hql | HqlQuery
```
from Category c where c.categoryId = :categoryId
```

FILE: getCategoryList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class getCategoryListQuery
{
    public static IQuery getCategoryList(ISession session)
    {
        return session.CreateQuery("from Category c");
    }
}
```

FILE: getCategoryList.hql | HqlQuery
```
from Category c
```

FILE: getItemListByProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class getItemListByProductQuery
{
    public static IQuery getItemListByProduct(ISession session, string productId)
    {
        return session.CreateQuery("select i from Item i inner join i.product p where p.productId = :productId")
            .SetParameter("productId", productId);
    }
}
```

FILE: getItemListByProduct.hql | HqlQuery
```
select i from Item i inner join i.product p where p.productId = :productId
```

FILE: getItem.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class getItemQuery
{
    public static IQuery getItem(ISession session, string itemId)
    {
        return session.CreateQuery("select i from Item i inner join i.product p where i.itemId = :itemId")
            .SetParameter("itemId", itemId);
    }
}
```

FILE: getItem.hql | HqlQuery
```
select i from Item i inner join i.product p where i.itemId = :itemId
```

FILE: getInventoryQuantity.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class getInventoryQuantityQuery
{
    public static IQuery getInventoryQuantity(ISession session, string itemId)
    {
        return session.CreateSQLQuery("SELECT QTY AS value FROM {{schema}}.INVENTORY WHERE ITEMID = :itemId")
            .SetParameter("itemId", itemId);
    }
}
```

FILE: getInventoryQuantity.sql | SqlQuery
```sql
SELECT QTY AS value
FROM {{schema}}.INVENTORY
WHERE ITEMID = :itemId
```

FILE: getProductListByCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class getProductListByCategoryQuery
{
    public static IQuery getProductListByCategory(ISession session, string categoryId)
    {
        return session.CreateQuery("from Product p where p.categoryId = :categoryId")
            .SetParameter("categoryId", categoryId);
    }
}
```

FILE: getProductListByCategory.hql | HqlQuery
```
from Product p where p.categoryId = :categoryId
```

FILE: getProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class getProductQuery
{
    public static IQuery getProduct(ISession session, string productId)
    {
        return session.CreateQuery("from Product p where p.productId = :productId")
            .SetParameter("productId", productId);
    }
}
```

FILE: getProduct.hql | HqlQuery
```
from Product p where p.productId = :productId
```

FILE: searchProductList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class searchProductListQuery
{
    public static IQuery searchProductList(ISession session, string keywords)
    {
        return session.CreateQuery("from Product p where lower(p.name) like :keywords")
            .SetParameter("keywords", keywords);
    }
}
```

FILE: searchProductList.hql | HqlQuery
```
from Product p where lower(p.name) like :keywords
```

FILE: getLineItemsByOrderId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class getLineItemsByOrderIdQuery
{
    public static IQuery getLineItemsByOrderId(ISession session, int orderId)
    {
        return session.CreateQuery("from LineItem li where li.orderId = :orderId")
            .SetParameter("orderId", orderId);
    }
}
```

FILE: getLineItemsByOrderId.hql | HqlQuery
```
from LineItem li where li.orderId = :orderId
```

FILE: getOrder.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class getOrderQuery
{
    public static IQuery getOrder(ISession session, int orderId)
    {
        return session.CreateSQLQuery("""
            SELECT
              BILLADDR1 AS billAddress1,
              BILLADDR2 AS billAddress2,
              BILLCITY AS billCity,
              BILLCOUNTRY AS billCountry,
              BILLSTATE AS billState,
              BILLTOFIRSTNAME AS billToFirstName,
              BILLTOLASTNAME AS billToLastName,
              BILLZIP AS billZip,
              SHIPADDR1 AS shipAddress1,
              SHIPADDR2 AS shipAddress2,
              SHIPCITY AS shipCity,
              SHIPCOUNTRY AS shipCountry,
              SHIPSTATE AS shipState,
              SHIPTOFIRSTNAME AS shipToFirstName,
              SHIPTOLASTNAME AS shipToLastName,
              SHIPZIP AS shipZip,
              CARDTYPE AS cardType,
              COURIER AS courier,
              CREDITCARD AS creditCard,
              EXPRDATE AS expiryDate,
              LOCALE AS locale,
              ORDERDATE AS orderDate,
              ORDERS.ORDERID AS orderId,
              TOTALPRICE AS totalPrice,
              USERID AS username,
              STATUS AS status
            FROM {{schema}}.ORDERS
            INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
            WHERE ORDERS.ORDERID = :orderId
            """)
            .SetParameter("orderId", orderId)
            .SetResultTransformer(Transformers.AliasToBean(typeof(Order)));
    }
}
```

FILE: getOrder.sql | SqlQuery
```sql
SELECT
  BILLADDR1 AS billAddress1,
  BILLADDR2 AS billAddress2,
  BILLCITY AS billCity,
  BILLCOUNTRY AS billCountry,
  BILLSTATE AS billState,
  BILLTOFIRSTNAME AS billToFirstName,
  BILLTOLASTNAME AS billToLastName,
  BILLZIP AS billZip,
  SHIPADDR1 AS shipAddress1,
  SHIPADDR2 AS shipAddress2,
  SHIPCITY AS shipCity,
  SHIPCOUNTRY AS shipCountry,
  SHIPSTATE AS shipState,
  SHIPTOFIRSTNAME AS shipToFirstName,
  SHIPTOLASTNAME AS shipToLastName,
  SHIPZIP AS shipZip,
  CARDTYPE AS cardType,
  COURIER AS courier,
  CREDITCARD AS creditCard,
  EXPRDATE AS expiryDate,
  LOCALE AS locale,
  ORDERDATE AS orderDate,
  ORDERS.ORDERID AS orderId,
  TOTALPRICE AS totalPrice,
  USERID AS username,
  STATUS AS status
FROM {{schema}}.ORDERS
INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
WHERE ORDERS.ORDERID = :orderId
```

FILE: getOrdersByUsername.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class getOrdersByUsernameQuery
{
    public static IQuery getOrdersByUsername(ISession session, string username)
    {
        return session.CreateSQLQuery("""
            SELECT
              BILLADDR1 AS billAddress1,
              BILLADDR2 AS billAddress2,
              BILLCITY AS billCity,
              BILLCOUNTRY AS billCountry,
              BILLSTATE AS billState,
              BILLTOFIRSTNAME AS billToFirstName,
              BILLTOLASTNAME AS billToLastName,
              BILLZIP AS billZip,
              SHIPADDR1 AS shipAddress1,
              SHIPADDR2 AS shipAddress2,
              SHIPCITY AS shipCity,
              SHIPCOUNTRY AS shipCountry,
              SHIPSTATE AS shipState,
              SHIPTOFIRSTNAME AS shipToFirstName,
              SHIPTOLASTNAME AS shipToLastName,
              SHIPZIP AS shipZip,
              CARDTYPE AS cardType,
              COURIER AS courier,
              CREDITCARD AS creditCard,
              EXPRDATE AS expiryDate,
              LOCALE AS locale,
              ORDERDATE AS orderDate,
              ORDERS.ORDERID AS orderId,
              TOTALPRICE AS totalPrice,
              USERID AS username,
              STATUS AS status
            FROM {{schema}}.ORDERS
            INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
            WHERE ORDERS.USERID = :username
            ORDER BY ORDERDATE
            """)
            .SetParameter("username", username)
            .SetResultTransformer(Transformers.AliasToBean(typeof(Order)));
    }
}
```

FILE: getOrdersByUsername.sql | SqlQuery
```sql
SELECT
  BILLADDR1 AS billAddress1,
  BILLADDR2 AS billAddress2,
  BILLCITY AS billCity,
  BILLCOUNTRY AS billCountry,
  BILLSTATE AS billState,
  BILLTOFIRSTNAME AS billToFirstName,
  BILLTOLASTNAME AS billToLastName,
  BILLZIP AS billZip,
  SHIPADDR1 AS shipAddress1,
  SHIPADDR2 AS shipAddress2,
  SHIPCITY AS shipCity,
  SHIPCOUNTRY AS shipCountry,
  SHIPSTATE AS shipState,
  SHIPTOFIRSTNAME AS shipToFirstName,
  SHIPTOLASTNAME AS shipToLastName,
  SHIPZIP AS shipZip,
  CARDTYPE AS cardType,
  COURIER AS courier,
  CREDITCARD AS creditCard,
  EXPRDATE AS expiryDate,
  LOCALE AS locale,
  ORDERDATE AS orderDate,
  ORDERS.ORDERID AS orderId,
  TOTALPRICE AS totalPrice,
  USERID AS username,
  STATUS AS status
FROM {{schema}}.ORDERS
INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
WHERE ORDERS.USERID = :username
ORDER BY ORDERDATE
```

FILE: getSequence.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class getSequenceQuery
{
    public static IQuery getSequence(ISession session, Sequence sequence)
    {
        return session.CreateQuery("from Sequence s where s.name = :name")
            .SetParameter("name", sequence.name);
    }
}
```

FILE: getSequence.hql | HqlQuery
```
from Sequence s where s.name = :name
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: the Java package org.mybatis.jpetstore.domain is used as the C# namespace for entities and query files; file-scoped.",
    "Names kept as the input spells them: class names, lowercase camelCase property names, query method names and parameter names (e.g. username, categoryId, sequence).",
    "Writing statements are not translated (updateAccount, insertAccount, insertProfile, insertSignon, updateProfile, updateSignon, updateInventoryQuantity, insertLineItem, insertOrder, insertOrderStatus, updateSequence), as the input mapper documents already leave them out. The Java mapper interfaces are not translated as files; their read methods become the query files.",
    "Not translated: Order.initOrder, Order.addLineItem(CartItem), the LineItem(int, CartItem) constructor, because the input has no Cart or CartItem class. Serializable and serialVersionUID are dropped.",
    "Single mapping document Domain.hbm.xml with namespace set and no assembly attribute; every table and SQL table reference is written as {{schema}}.TABLE. The table SEQUENCE is not quoted; SEQUENCE is not a T-SQL reserved word.",
    "Queries using inner joins across several tables (getAccountByUsername, getAccountByUsernameAndPassword, getOrder, getOrdersByUsername) and the scalar getInventoryQuantity are native SQL, so their row filtering and duplicate rows (ORDERSTATUS can hold several rows per order) match MyBatis exactly. Their result classes are filled by Transformers.AliasToBean, which matches property names case-sensitively; therefore every selected column has an alias equal to the property name. Bare columns of the original (e.g. ORDERDATE, TOTALPRICE, STATUS) were given such aliases.",
    "The native SQL text is written once inline in the C# method and once in the matching .sql file; the HQL text is likewise inline and in the .hql file.",
    "Account: mapped to ACCOUNT (key USERID) with the PROFILE columns as an inner join (optional=false). SIGNON and BANNERDATA are not mapped; bannerName is not mapped and is filled only by the native queries. Assumed that every account has a PROFILE row.",
    "Account.listOption and bannerOption are assumed to be bit columns (or integer columns with 0/non-zero values); the native queries use CAST(ISNULL(column,0) AS bit) to reproduce MyBatis getBoolean, which treats NULL as false.",
    "Account has no password property, as in the input; the password is only filtered in getAccountByUsernameAndPassword.",
    "Item: mapped to ITEM with many-to-one product (PRODUCTID) and quantity from INVENTORY as a join with optional=false. Assumed that every ITEM has exactly one INVENTORY row and a matching PRODUCT row, so the HQL inner joins equal the MyBatis inner joins in getItem and getItemListByProduct.",
    "Order: mapped to ORDERS. status (from ORDERSTATUS) and lineItems are not mapped: the input's getOrder never fills lineItems, and status can come from several ORDERSTATUS rows per order. status is filled only by the native queries.",
    "Order.formattedOrderDate is kept as a computed read-only property with the same pattern yyyy/MM/dd HH:mm:ss; LocalDateTime is represented by DateTime.",
    "LineItem: composite key (ORDERID, LINENUM) mapped with composite-id mapped=true, which needs Equals and GetHashCode, provided. item and total are not mapped; total is computed from item as in the input, so it is null when item is not loaded, which matches the input's getLineItemsByOrderId result.",
    "Category, Product and Item trim their id in the setter (backing fields), as the Java setters do; null is passed through instead of throwing.",
    "Id mappings use the assigned generator because the input never writes through NHibernate.",
    "Nullability: nullable reference types are used for strings and for nullable columns; primitive columns are assumed NOT NULL (e.g. SUPPLIER, QTY, ORDERID, NEXTID, QUANTITY, LINENUM).",
    "getSequence takes the Sequence object as its parameter, named sequence as in the input, and binds its name property to the :name parameter, as the input's #{name} does.",
    "getInventoryQuantity returns a native SQL query with a scalar QTY; the caller reads the int with UniqueResult<int>(). No AddScalar is given; NHibernate infers the type.",
    "HQL uses the entity names Item, LineItem, Product, Category and Sequence with the entity properties; the HQL keyword-like name Order is not used in any HQL query.",
    "The Java toString overrides are kept as ToString overrides (Category, Item, Product).",
    "Nothing was compiled or run; NHibernate 5.7.0 API names (Transformers.AliasToBean(Type), CreateSQLQuery, SetResultTransformer, composite-id mapped) are used from memory and not verified."
  ]
}
```