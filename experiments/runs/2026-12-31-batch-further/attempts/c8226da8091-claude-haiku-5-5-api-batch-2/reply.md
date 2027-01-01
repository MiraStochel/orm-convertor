FILE: Account.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Account
{
    public virtual string username { get; set; } = string.Empty;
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
namespace org.mybatis.jpetstore.domain;

public class Category
{
    private string _categoryId = string.Empty;

    public virtual string categoryId
    {
        get => _categoryId;
        set => _categoryId = value.Trim();
    }

    public virtual string? name { get; set; }

    public virtual string? description { get; set; }
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Product
{
    private string _productId = string.Empty;

    public virtual string productId
    {
        get => _productId;
        set => _productId = value.Trim();
    }

    public virtual string? categoryId { get; set; }

    public virtual string? name { get; set; }

    public virtual string? description { get; set; }
}
```

FILE: Item.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Item
{
    private string _itemId = string.Empty;

    public virtual string itemId
    {
        get => _itemId;
        set => _itemId = value.Trim();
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

    public virtual decimal unitPrice { get; set; }

    public virtual Item? item { get; set; }

    public virtual decimal? total { get; set; }

    public override bool Equals(object? obj)
    {
        return obj is LineItem other && orderId == other.orderId && lineNumber == other.lineNumber;
    }

    public override int GetHashCode()
    {
        return System.HashCode.Combine(orderId, lineNumber);
    }
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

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

    public virtual decimal totalPrice { get; set; }

    public virtual string? billToFirstName { get; set; }

    public virtual string? billToLastName { get; set; }

    public virtual string? shipToFirstName { get; set; }

    public virtual string? shipToLastName { get; set; }

    public virtual string? creditCard { get; set; }

    public virtual string? expiryDate { get; set; }

    public virtual string? cardType { get; set; }

    public virtual string? locale { get; set; }

    public virtual string? status { get; set; }

    public virtual IList<LineItem> lineItems { get; set; } = new List<LineItem>();
}
```

FILE: Sequence.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Sequence
{
    public virtual string name { get; set; } = string.Empty;

    public virtual int nextId { get; set; }
}
```

FILE: Inventory.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Inventory
{
    public virtual string itemId { get; set; } = string.Empty;

    public virtual int quantity { get; set; }
}
```

FILE: Mapping.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">

  <class name="Account" table="account" schema="{{schema}}">
    <id name="username" column="userid" type="string" length="80">
      <generator class="assigned" />
    </id>
    <property name="email" column="email" type="string" length="80" />
    <property name="firstName" column="firstname" type="string" length="80" />
    <property name="lastName" column="lastname" type="string" length="80" />
    <property name="status" column="status" type="string" length="2" />
    <property name="address1" column="addr1" type="string" length="80" />
    <property name="address2" column="addr2" type="string" length="40" />
    <property name="city" column="city" type="string" length="80" />
    <property name="state" column="state" type="string" length="80" />
    <property name="zip" column="zip" type="string" length="20" />
    <property name="country" column="country" type="string" length="20" />
    <property name="phone" column="phone" type="string" length="80" />
  </class>

  <class name="Category" table="category" schema="{{schema}}">
    <id name="categoryId" column="catid" type="string" length="10">
      <generator class="assigned" />
    </id>
    <property name="name" column="name" type="string" length="80" />
    <property name="description" column="descn" type="string" length="255" />
  </class>

  <class name="Product" table="product" schema="{{schema}}">
    <id name="productId" column="productid" type="string" length="10">
      <generator class="assigned" />
    </id>
    <property name="categoryId" column="category" type="string" length="10" />
    <property name="name" column="name" type="string" length="80" />
    <property name="description" column="descn" type="string" length="255" />
  </class>

  <class name="Item" table="item" schema="{{schema}}">
    <id name="itemId" column="itemid" type="string" length="10">
      <generator class="assigned" />
    </id>
    <many-to-one name="product" column="productid" class="Product" not-null="true" />
    <property name="listPrice" column="listprice" />
    <property name="unitCost" column="unitcost" />
    <property name="supplierId" column="supplier" />
    <property name="status" column="status" type="string" length="2" />
    <property name="attribute1" column="attr1" type="string" length="80" />
    <property name="attribute2" column="attr2" type="string" length="80" />
    <property name="attribute3" column="attr3" type="string" length="80" />
    <property name="attribute4" column="attr4" type="string" length="80" />
    <property name="attribute5" column="attr5" type="string" length="80" />
  </class>

  <class name="Inventory" table="inventory" schema="{{schema}}">
    <id name="itemId" column="itemid" type="string" length="10">
      <generator class="assigned" />
    </id>
    <property name="quantity" column="qty" />
  </class>

  <class name="LineItem" table="lineitem" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="orderId" column="orderid" />
      <key-property name="lineNumber" column="linenum" />
    </composite-id>
    <property name="quantity" column="quantity" />
    <property name="itemId" column="itemid" type="string" length="10" />
    <property name="unitPrice" column="unitprice" />
  </class>

  <class name="Order" table="orders" schema="{{schema}}">
    <id name="orderId" column="orderid" type="int">
      <generator class="assigned" />
    </id>
    <property name="username" column="userid" type="string" length="80" />
    <property name="orderDate" column="orderdate" />
    <property name="shipAddress1" column="shipaddr1" type="string" length="80" />
    <property name="shipAddress2" column="shipaddr2" type="string" length="80" />
    <property name="shipCity" column="shipcity" type="string" length="80" />
    <property name="shipState" column="shipstate" type="string" length="80" />
    <property name="shipZip" column="shipzip" type="string" length="20" />
    <property name="shipCountry" column="shipcountry" type="string" length="20" />
    <property name="billAddress1" column="billaddr1" type="string" length="80" />
    <property name="billAddress2" column="billaddr2" type="string" length="80" />
    <property name="billCity" column="billcity" type="string" length="80" />
    <property name="billState" column="billstate" type="string" length="80" />
    <property name="billZip" column="billzip" type="string" length="20" />
    <property name="billCountry" column="billcountry" type="string" length="20" />
    <property name="courier" column="courier" type="string" length="80" />
    <property name="totalPrice" column="totalprice" />
    <property name="billToFirstName" column="billtofirstname" type="string" length="80" />
    <property name="billToLastName" column="billtolastname" type="string" length="80" />
    <property name="shipToFirstName" column="shiptofirstname" type="string" length="80" />
    <property name="shipToLastName" column="shiptolastname" type="string" length="80" />
    <property name="creditCard" column="creditcard" type="string" length="80" />
    <property name="expiryDate" column="exprdate" type="string" length="7" />
    <property name="cardType" column="cardtype" type="string" length="80" />
    <property name="locale" column="locale" type="string" length="80" />
  </class>

  <class name="Sequence" table="sequence" schema="{{schema}}">
    <id name="name" column="name" type="string" length="30">
      <generator class="assigned" />
    </id>
    <property name="nextId" column="nextid" />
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
                  CAST(ISNULL(PROFILE.MYLISTOPT, 0) AS bit) AS listOption,
                  CAST(ISNULL(PROFILE.BANNEROPT, 0) AS bit) AS bannerOption,
                  BANNERDATA.BANNERNAME AS bannerName
            FROM {{schema}}.ACCOUNT
            INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
            INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
            INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
            WHERE ACCOUNT.USERID = :username
            """;
        return session.CreateSQLQuery(sql)
            .SetString("username", username)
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
      CAST(ISNULL(PROFILE.MYLISTOPT, 0) AS bit) AS listOption,
      CAST(ISNULL(PROFILE.BANNEROPT, 0) AS bit) AS bannerOption,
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

namespace org.mybatis.jpetstore.domain;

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
                  CAST(ISNULL(PROFILE.MYLISTOPT, 0) AS bit) AS listOption,
                  CAST(ISNULL(PROFILE.BANNEROPT, 0) AS bit) AS bannerOption,
                  BANNERDATA.BANNERNAME AS bannerName
            FROM {{schema}}.ACCOUNT
            INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
            INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
            INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
            WHERE ACCOUNT.USERID = :username
              AND SIGNON.PASSWORD = :password
            """;
        return session.CreateSQLQuery(sql)
            .SetString("username", username)
            .SetString("password", password)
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

FILE: GetCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    public static IQuery GetCategory(ISession session, string categoryId)
    {
        const string hql = "from Category c where c.categoryId = :categoryId";
        return session.CreateQuery(hql).SetParameter("categoryId", categoryId);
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
        const string hql = "from Category c";
        return session.CreateQuery(hql);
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

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    public static IQuery GetItemListByProduct(ISession session, string productId)
    {
        const string hql = "from Item i where i.product.productId = :productId";
        return session.CreateQuery(hql).SetParameter("productId", productId);
    }
}
```

FILE: GetItemListByProduct.hql | HqlQuery
```hql
from Item i where i.product.productId = :productId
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
            .SetString("itemId", itemId)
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

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    public static IQuery GetInventoryQuantity(ISession session, string itemId)
    {
        const string hql = "select i.quantity from Inventory i where i.itemId = :itemId";
        return session.CreateQuery(hql).SetParameter("itemId", itemId);
    }
}
```

FILE: GetInventoryQuantity.hql | HqlQuery
```hql
select i.quantity from Inventory i where i.itemId = :itemId
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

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
            .SetInt32("orderId", orderId)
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

namespace org.mybatis.jpetstore.domain;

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
            .SetInt32("orderId", orderId)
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

namespace org.mybatis.jpetstore.domain;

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
            .SetString("username", username)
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

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
    public static IQuery GetProduct(ISession session, string productId)
    {
        const string hql = "from Product p where p.productId = :productId";
        return session.CreateQuery(hql).SetParameter("productId", productId);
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
        const string hql = "from Product p where p.categoryId = :categoryId";
        return session.CreateQuery(hql).SetParameter("categoryId", categoryId);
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
        const string hql = "from Product p where lower(p.name) like :keywords";
        return session.CreateQuery(hql).SetParameter("keywords", keywords);
    }
}
```

FILE: SearchProductList.hql | HqlQuery
```hql
from Product p where lower(p.name) like :keywords
```

REPORT:
```json
{
  "model": "Claude (Anthropic), exact version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "C# property names keep the camelCase names of the Java fields (username, firstName, billAddress1, ...), as rule 5 asks; the entity namespace is the Java package org.mybatis.jpetstore.domain.",
    "The query classes are named <MethodName>Query, one per file; the HQL/SQL text is written as a constant in the C# file and duplicated in the .hql/.sql file.",
    "Queries that join several tables and return whole entities (GetAccountByUsername, GetAccountByUsernameAndPassword, GetItem, GetOrder, GetOrdersByUsername, GetLineItemsByOrderId) are native SQL with Transformers.AliasToBean, so every alias is the exact property name; the transformer sets the properties that are not in the mapped table.",
    "Booleans listOption and bannerOption are read from int columns as CAST(ISNULL(col,0) AS bit), matching the Java getBoolean semantics (null is false).",
    "The HQL queries over single mapped tables are Category, Product and Item; Item.product is a many-to-one to Product on productid, so the item-by-product query filters on i.product.productId.",
    "GetInventoryQuantity uses an extra entity Inventory mapped to the inventory table; a single-column HQL select returns the scalar of each row, which NHibernate does not wrap in an array.",
    "Item.supplierId is an int and the supplier column is assumed non-null in the test data, since int cannot hold null.",
    "Account, Item, Order and LineItem are mapped to their own tables only; the joined columns (signon, profile, bannerdata, inventory, orderstatus) are read by native SQL, and Account.password, favouriteCategoryId, languagePreference, listOption, bannerOption, bannerName, Item.quantity, Order.status, LineItem.item and LineItem.total are not mapped.",
    "Order.lineItems is an unmapped list property; LineItem uses a composite id on the entity itself (composite-id mapped=\"true\") for orderid and linenum, with Equals and GetHashCode overridden on those two keys as NHibernate requires.",
    "For GetOrder the status comes from orderstatus; the source uses a single-result query, so the test data is assumed to hold at most one status row per order.",
    "Category, Product and Item ids are trimmed in their setters as the Java setters do.",
    "Order.orderDate, a LocalDateTime in Java over a date column, is a nullable DateTime; Order.totalPrice and LineItem.unitPrice are decimal.",
    "The Java methods (initOrder, addLineItem, calculateTotal, getFormattedOrderDate, toString), the write queries (insert/update) and getSequence are not translated, because the caller runs only the listed read queries; the Sequence entity and its mapping are kept.",
    "The search_documentation tool returned no documentation, so all NHibernate behaviour used here comes from my own knowledge and was not checked against the documentation."
  ]
}
```