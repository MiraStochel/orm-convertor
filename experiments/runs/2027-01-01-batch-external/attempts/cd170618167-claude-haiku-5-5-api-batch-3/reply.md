FILE: Account.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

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
namespace org.mybatis.jpetstore.domain;

public class Category
{
    public virtual string? categoryId { get; set => field = value?.Trim(); }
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
    public virtual string? itemId { get; set => field = value?.Trim(); }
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

FILE: Inventory.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Inventory
{
    public virtual string? itemId { get; set; }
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
    public virtual int quantity { get; set { field = value; calculateTotal(); } }
    public virtual string? itemId { get; set; }
    public virtual decimal? unitPrice { get; set; }
    public virtual Item? item { get; set { field = value; calculateTotal(); } }
    public virtual decimal? total { get; private set; }

    private void calculateTotal() => total = item?.listPrice * quantity;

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
    public virtual string? status { get; set; }
    public virtual List<LineItem> lineItems { get; set; } = new();

    public virtual void addLineItem(LineItem lineItem) => lineItems.Add(lineItem);

    public virtual string? formattedOrderDate =>
        orderDate?.ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture);
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Product
{
    public virtual string? productId { get; set => field = value?.Trim(); }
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
    public Sequence() { }

    public Sequence(string name, int nextId)
    {
        this.name = name;
        this.nextId = nextId;
    }

    public virtual string? name { get; set; }
    public virtual int nextId { get; set; }
}
```

FILE: JPetStore.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">

  <!-- Native SQL queries read rows through their own column aliases; this mapping documents the tables. -->
  <!-- BANNERDATA is joined on PROFILE.FAVCATEGORY, which is not a key of BANNERDATA, so it is not mapped here. -->
  <!-- ORDERSTATUS has one row per line status, so Order.status is not mapped here. -->

  <class name="Account" table="ACCOUNT" schema="{{schema}}">
    <id name="username" column="USERID" type="string">
      <generator class="assigned" />
    </id>
    <property name="email" column="EMAIL" type="string" />
    <property name="firstName" column="FIRSTNAME" type="string" />
    <property name="lastName" column="LASTNAME" type="string" />
    <property name="status" column="STATUS" type="string" />
    <property name="address1" column="ADDR1" type="string" />
    <property name="address2" column="ADDR2" type="string" />
    <property name="city" column="CITY" type="string" />
    <property name="state" column="STATE" type="string" />
    <property name="zip" column="ZIP" type="string" />
    <property name="country" column="COUNTRY" type="string" />
    <property name="phone" column="PHONE" type="string" />
    <join table="SIGNON" schema="{{schema}}" optional="false">
      <key column="USERNAME" />
      <property name="password" column="PASSWORD" type="string" />
    </join>
    <join table="PROFILE" schema="{{schema}}" optional="false">
      <key column="USERID" />
      <property name="languagePreference" column="LANGPREF" type="string" />
      <property name="favouriteCategoryId" column="FAVCATEGORY" type="string" />
      <property name="listOption" column="MYLISTOPT" type="boolean" />
      <property name="bannerOption" column="BANNEROPT" type="boolean" />
    </join>
  </class>

  <class name="Category" table="CATEGORY" schema="{{schema}}">
    <id name="categoryId" column="CATID" type="string">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="string" />
    <property name="description" column="DESCN" type="string" />
  </class>

  <class name="Product" table="PRODUCT" schema="{{schema}}">
    <id name="productId" column="PRODUCTID" type="string">
      <generator class="assigned" />
    </id>
    <property name="categoryId" column="CATEGORY" type="string" />
    <property name="name" column="NAME" type="string" />
    <property name="description" column="DESCN" type="string" />
  </class>

  <class name="Item" table="ITEM" schema="{{schema}}">
    <id name="itemId" column="ITEMID" type="string">
      <generator class="assigned" />
    </id>
    <many-to-one name="product" column="PRODUCTID" class="Product" not-null="true" />
    <property name="listPrice" column="LISTPRICE" type="decimal" precision="10" scale="2" />
    <property name="unitCost" column="UNITCOST" type="decimal" precision="10" scale="2" />
    <property name="supplierId" column="SUPPLIER" type="int" />
    <property name="status" column="STATUS" type="string" />
    <property name="attribute1" column="ATTR1" type="string" />
    <property name="attribute2" column="ATTR2" type="string" />
    <property name="attribute3" column="ATTR3" type="string" />
    <property name="attribute4" column="ATTR4" type="string" />
    <property name="attribute5" column="ATTR5" type="string" />
    <join table="INVENTORY" schema="{{schema}}" optional="false">
      <key column="ITEMID" />
      <property name="quantity" column="QTY" type="int" />
    </join>
  </class>

  <class name="Inventory" table="INVENTORY" schema="{{schema}}">
    <id name="itemId" column="ITEMID" type="string">
      <generator class="assigned" />
    </id>
    <property name="quantity" column="QTY" type="int" />
  </class>

  <class name="LineItem" table="LINEITEM" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="orderId" column="ORDERID" type="int" />
      <key-property name="lineNumber" column="LINENUM" type="int" />
    </composite-id>
    <property name="quantity" column="QUANTITY" type="int" />
    <property name="itemId" column="ITEMID" type="string" />
    <property name="unitPrice" column="UNITPRICE" type="decimal" precision="10" scale="2" />
  </class>

  <class name="Order" table="ORDERS" schema="{{schema}}">
    <id name="orderId" column="ORDERID" type="int">
      <generator class="assigned" />
    </id>
    <property name="username" column="USERID" type="string" />
    <property name="orderDate" column="ORDERDATE" type="DateTime" />
    <property name="shipAddress1" column="SHIPADDR1" type="string" />
    <property name="shipAddress2" column="SHIPADDR2" type="string" />
    <property name="shipCity" column="SHIPCITY" type="string" />
    <property name="shipState" column="SHIPSTATE" type="string" />
    <property name="shipZip" column="SHIPZIP" type="string" />
    <property name="shipCountry" column="SHIPCOUNTRY" type="string" />
    <property name="billAddress1" column="BILLADDR1" type="string" />
    <property name="billAddress2" column="BILLADDR2" type="string" />
    <property name="billCity" column="BILLCITY" type="string" />
    <property name="billState" column="BILLSTATE" type="string" />
    <property name="billZip" column="BILLZIP" type="string" />
    <property name="billCountry" column="BILLCOUNTRY" type="string" />
    <property name="courier" column="COURIER" type="string" />
    <property name="totalPrice" column="TOTALPRICE" type="decimal" precision="10" scale="2" />
    <property name="billToFirstName" column="BILLTOFIRSTNAME" type="string" />
    <property name="billToLastName" column="BILLTOLASTNAME" type="string" />
    <property name="shipToFirstName" column="SHIPTOFIRSTNAME" type="string" />
    <property name="shipToLastName" column="SHIPTOLASTNAME" type="string" />
    <property name="creditCard" column="CREDITCARD" type="string" />
    <property name="expiryDate" column="EXPRDATE" type="string" />
    <property name="cardType" column="CARDTYPE" type="string" />
    <property name="locale" column="LOCALE" type="string" />
  </class>

  <class name="Sequence" table="SEQUENCE" schema="{{schema}}">
    <id name="name" column="NAME" type="string">
      <generator class="assigned" />
    </id>
    <property name="nextId" column="NEXTID" type="int" />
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
    private const string sql = @"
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
      PROFILE.MYLISTOPT AS listOption,
      PROFILE.BANNEROPT AS bannerOption,
      BANNERDATA.BANNERNAME AS bannerName
FROM {{schema}}.ACCOUNT
INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = :username
";

    public static IQuery GetAccountByUsername(ISession session, string username) =>
        session.CreateSQLQuery(sql)
            .SetParameter("username", username)
            .SetResultTransformer(Transformers.AliasToBean<Account>());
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
      PROFILE.MYLISTOPT AS listOption,
      PROFILE.BANNEROPT AS bannerOption,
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
    private const string sql = @"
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
      PROFILE.MYLISTOPT AS listOption,
      PROFILE.BANNEROPT AS bannerOption,
      BANNERDATA.BANNERNAME AS bannerName
FROM {{schema}}.ACCOUNT
INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = :username
  AND SIGNON.PASSWORD = :password
";

    public static IQuery GetAccountByUsernameAndPassword(ISession session, string username, string password) =>
        session.CreateSQLQuery(sql)
            .SetParameter("username", username)
            .SetParameter("password", password)
            .SetResultTransformer(Transformers.AliasToBean<Account>());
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
      PROFILE.MYLISTOPT AS listOption,
      PROFILE.BANNEROPT AS bannerOption,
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
    private const string hql = "from Category c where c.categoryId = :categoryId";

    public static IQuery GetCategory(ISession session, string categoryId) =>
        session.CreateQuery(hql).SetParameter("categoryId", categoryId);
}
```

FILE: GetCategory.hql | HqlQuery
```text
from Category c where c.categoryId = :categoryId
```

FILE: GetCategoryList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryListQuery
{
    private const string hql = "from Category";

    public static IQuery GetCategoryList(ISession session) =>
        session.CreateQuery(hql);
}
```

FILE: GetCategoryList.hql | HqlQuery
```text
from Category
```

FILE: GetItemListByProduct.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    private const string sql = @"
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
";

    public static IQuery GetItemListByProduct(ISession session, string productId) =>
        session.CreateSQLQuery(sql)
            .SetParameter("productId", productId)
            .SetResultTransformer(Transformers.AliasToBean<Item>());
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

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    private const string sql = @"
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
";

    public static IQuery GetItem(ISession session, string itemId) =>
        session.CreateSQLQuery(sql)
            .SetParameter("itemId", itemId)
            .SetResultTransformer(Transformers.AliasToBean<Item>());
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
    private const string hql = "select new list(i.quantity) from Inventory i where i.itemId = :itemId";

    public static IQuery GetInventoryQuantity(ISession session, string itemId) =>
        session.CreateQuery(hql).SetParameter("itemId", itemId);
}
```

FILE: GetInventoryQuantity.hql | HqlQuery
```text
select new list(i.quantity) from Inventory i where i.itemId = :itemId
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
    private const string sql = @"
SELECT
  ORDERID AS orderId,
  LINENUM AS lineNumber,
  ITEMID AS itemId,
  QUANTITY AS quantity,
  UNITPRICE AS unitPrice
FROM {{schema}}.LINEITEM
WHERE ORDERID = :orderId
";

    public static IQuery GetLineItemsByOrderId(ISession session, int orderId) =>
        session.CreateSQLQuery(sql)
            .SetParameter("orderId", orderId)
            .SetResultTransformer(Transformers.AliasToBean<LineItem>());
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
    private const string sql = @"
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
";

    public static IQuery GetOrder(ISession session, int orderId) =>
        session.CreateSQLQuery(sql)
            .SetParameter("orderId", orderId)
            .SetResultTransformer(Transformers.AliasToBean<Order>());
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
    private const string sql = @"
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
";

    public static IQuery GetOrdersByUsername(ISession session, string username) =>
        session.CreateSQLQuery(sql)
            .SetParameter("username", username)
            .SetResultTransformer(Transformers.AliasToBean<Order>());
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
    private const string hql = "from Product p where p.productId = :productId";

    public static IQuery GetProduct(ISession session, string productId) =>
        session.CreateQuery(hql).SetParameter("productId", productId);
}
```

FILE: GetProduct.hql | HqlQuery
```text
from Product p where p.productId = :productId
```

FILE: GetProductListByCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
    private const string hql = "from Product p where p.categoryId = :categoryId";

    public static IQuery GetProductListByCategory(ISession session, string categoryId) =>
        session.CreateQuery(hql).SetParameter("categoryId", categoryId);
}
```

FILE: GetProductListByCategory.hql | HqlQuery
```text
from Product p where p.categoryId = :categoryId
```

FILE: SearchProductList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
    private const string hql = "from Product p where lower(p.name) like :keywords";

    public static IQuery SearchProductList(ISession session, string keywords) =>
        session.CreateQuery(hql).SetParameter("keywords", keywords);
}
```

FILE: SearchProductList.hql | HqlQuery
```text
from Product p where lower(p.name) like :keywords
```

FILE: GetSequence.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    private const string hql = "from Sequence s where s.name = :name";

    public static IQuery GetSequence(ISession session, Sequence sequence) =>
        session.CreateQuery(hql).SetParameter("name", sequence.name);
}
```

FILE: GetSequence.hql | HqlQuery
```text
from Sequence s where s.name = :name
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Column types, lengths and primary keys are not given in the input and were assumed from the usual JPetStore schema: SIGNON.USERNAME, PROFILE.USERID, BANNERDATA.FAVCATEGORY, INVENTORY.ITEMID, CATEGORY.CATID, PRODUCT.PRODUCTID, ITEM.ITEMID, SEQUENCE.NAME are keys; LINEITEM and ORDERSTATUS are keyed by (ORDERID, LINENUM); MYLISTOPT and BANNEROPT are bit; prices are decimal(10,2); ORDERDATE is datetime.",
    "The multi-table queries (account, item, order lists) are native T-SQL copied from the MyBatis statements with their joins, so inner-join filters and row duplicates are kept. Each MyBatis column alias is written as an explicit alias equal to the camelCase property name, and rows are read with Transformers.AliasToBean<T>(). This assumes NHibernate's AliasToBean<T>() exists in 5.7 and matches aliases to properties case-sensitively.",
    "Rows produced by AliasToBean are plain instances of the entity class, not session-managed entities; the caller's comparison is by the listed fields, so this is consistent with the required output.",
    "Native SQL parameters use the :name form, and string parameters bind as Unicode strings; comparisons against the varchar columns under SQL_Latin1_General_CP1_CI_AS are assumed to give the same rows as MyBatis/JDBC.",
    "Item.product, LineItem.item and Order.lineItems are not populated by the native queries (MyBatis filled product.* and nested objects); none of these nested values is among the compared fields.",
    "GetItem and GetItemListByProduct keep the PRODUCT inner join from the source, because it filters rows; its columns are not selected because they are not compared.",
    "Account.password is not selected by the account queries, as in MyBatis, so it stays null in the results.",
    "Account.username is taken from SIGNON.USERNAME, as in the source; its join to ACCOUNT.USERID is case-insensitive under the collation, as in the source.",
    "BANNERDATA is not mapped as a join in the hbm.xml because it is joined on a non-key column; its BANNERNAME is read only by the native SQL.",
    "Order.status is not mapped in the hbm.xml because ORDERSTATUS has one row per line status; the native query reads ORDERSTATUS.STATUS, preserving the source's row duplication.",
    "The hbm.xml uses inner joins (optional=false) for SIGNON, PROFILE and INVENTORY, with the key column equal to the primary table's key. These mappings are used only by HQL and are not used by the native queries.",
    "GetInventoryQuantity is HQL over a new Inventory entity (not present in the input) mapped to INVENTORY. The projection 'select new list(...)' returns an IList per row, standing in for the array the task describes; the name 'value' is not carried into the HQL.",
    "GetSequence is an extra query translating SequenceMapper.getSequence, which is not in the caller's list. It takes the Sequence argument and binds its name property, as the MyBatis #{name} does.",
    "The insert and update methods of AccountMapper, ItemMapper, LineItemMapper, OrderMapper and SequenceMapper have no SQL in the input XML, so no query files were written for them.",
    "LineItem(int, CartItem), Order.initOrder(Account, Cart) and Order.addLineItem(CartItem) depend on Cart and CartItem, which were not supplied; they are omitted. Order.getFormattedOrderDate() is translated as the computed property formattedOrderDate, using the invariant culture.",
    "LineItem is mapped with a composite id (mapped=true) and overrides Equals and GetHashCode on (orderId, lineNumber), as an entity that is its own composite identifier requires.",
    "The setters of Category.categoryId, Item.itemId and Product.productId trim the value as the Java setters do; null is kept as null instead of raising an exception.",
    "Java names are kept: classes, properties (camelCase), query methods (PascalCase as given) and parameters. Each static query class is named with a Query suffix, because a type cannot share its name with a member.",
    "The Java package org.mybatis.jpetstore.domain is kept as the C# namespace org.mybatis.jpetstore.domain. Serializable and serialVersionUID are dropped.",
    "Java primitive int and boolean map to int and bool; Java BigDecimal, LocalDateTime and String map to decimal?, DateTime? and string?.",
    "The session factory settings (dialect, driver, default schema, and so on) are not configured here, and the root element of the mapping has no assembly attribute, as required.",
    "No LINQ query was written, so no CSharpLinqQuery file exists. Every query is either HQL or native SQL."
  ]
}
```