FILE: Account.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Account
{
    public virtual string? Username { get; set; }
    public virtual string? Password { get; set; }
    public virtual string? Email { get; set; }
    public virtual string? FirstName { get; set; }
    public virtual string? LastName { get; set; }
    public virtual string? Status { get; set; }
    public virtual string? Address1 { get; set; }
    public virtual string? Address2 { get; set; }
    public virtual string? City { get; set; }
    public virtual string? State { get; set; }
    public virtual string? Zip { get; set; }
    public virtual string? Country { get; set; }
    public virtual string? Phone { get; set; }
    public virtual string? FavouriteCategoryId { get; set; }
    public virtual string? LanguagePreference { get; set; }
    public virtual bool ListOption { get; set; }
    public virtual bool BannerOption { get; set; }
    public virtual string? BannerName { get; set; }
}
```

FILE: Category.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Category
{
    public virtual string? CategoryId
    {
        get;
        set { field = value?.Trim(); }
    }

    public virtual string? Name { get; set; }
    public virtual string? Description { get; set; }
}
```

FILE: Item.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Item
{
    public virtual string? ItemId
    {
        get;
        set { field = value?.Trim(); }
    }

    public virtual decimal? ListPrice { get; set; }
    public virtual decimal? UnitCost { get; set; }
    public virtual int SupplierId { get; set; }
    public virtual string? Status { get; set; }
    public virtual string? Attribute1 { get; set; }
    public virtual string? Attribute2 { get; set; }
    public virtual string? Attribute3 { get; set; }
    public virtual string? Attribute4 { get; set; }
    public virtual string? Attribute5 { get; set; }
    public virtual Product? Product { get; set; }
    public virtual int? Quantity { get; set; }
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class LineItem
{
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual int Quantity { get; set; }
    public virtual string? ItemId { get; set; }
    public virtual decimal? UnitPrice { get; set; }
    public virtual Item? Item { get; set; }
    public virtual decimal? Total { get; set; }

    public override bool Equals(object? obj) =>
        obj is LineItem other && other.OrderId == OrderId && other.LineNumber == LineNumber;

    public override int GetHashCode() => HashCode.Combine(OrderId, LineNumber);
}
```

FILE: Order.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Order
{
    public virtual int OrderId { get; set; }
    public virtual string? Username { get; set; }
    public virtual DateTime OrderDate { get; set; }
    public virtual string? ShipAddress1 { get; set; }
    public virtual string? ShipAddress2 { get; set; }
    public virtual string? ShipCity { get; set; }
    public virtual string? ShipState { get; set; }
    public virtual string? ShipZip { get; set; }
    public virtual string? ShipCountry { get; set; }
    public virtual string? BillAddress1 { get; set; }
    public virtual string? BillAddress2 { get; set; }
    public virtual string? BillCity { get; set; }
    public virtual string? BillState { get; set; }
    public virtual string? BillZip { get; set; }
    public virtual string? BillCountry { get; set; }
    public virtual string? Courier { get; set; }
    public virtual decimal? TotalPrice { get; set; }
    public virtual string? BillToFirstName { get; set; }
    public virtual string? BillToLastName { get; set; }
    public virtual string? ShipToFirstName { get; set; }
    public virtual string? ShipToLastName { get; set; }
    public virtual string? CreditCard { get; set; }
    public virtual string? ExpiryDate { get; set; }
    public virtual string? CardType { get; set; }
    public virtual string? Locale { get; set; }
    public virtual string? Status { get; set; }
    public virtual IList<LineItem> LineItems { get; set; } = new List<LineItem>();
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Product
{
    public virtual string? ProductId
    {
        get;
        set { field = value?.Trim(); }
    }

    public virtual string? CategoryId { get; set; }
    public virtual string? Name { get; set; }
    public virtual string? Description { get; set; }
}
```

FILE: Sequence.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Sequence
{
    public virtual string? Name { get; set; }
    public virtual int NextId { get; set; }
}
```

FILE: JPetStore.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="org.mybatis.jpetstore.domain.Account" mutable="false">
    <subselect>
      SELECT SIGNON.USERNAME AS username,
             SIGNON.PASSWORD AS password,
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
             CAST(CASE WHEN PROFILE.MYLISTOPT &lt;&gt; 0 THEN 1 ELSE 0 END AS bit) AS listOption,
             CAST(CASE WHEN PROFILE.BANNEROPT &lt;&gt; 0 THEN 1 ELSE 0 END AS bit) AS bannerOption,
             BANNERDATA.BANNERNAME AS bannerName
      FROM {{schema}}.ACCOUNT
      INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
      INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
      INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
    </subselect>
    <id name="Username" column="username" type="string">
      <generator class="assigned" />
    </id>
    <property name="Password" column="password" type="string" />
    <property name="Email" column="email" type="string" />
    <property name="FirstName" column="firstName" type="string" />
    <property name="LastName" column="lastName" type="string" />
    <property name="Status" column="status" type="string" />
    <property name="Address1" column="address1" type="string" />
    <property name="Address2" column="address2" type="string" />
    <property name="City" column="city" type="string" />
    <property name="State" column="state" type="string" />
    <property name="Zip" column="zip" type="string" />
    <property name="Country" column="country" type="string" />
    <property name="Phone" column="phone" type="string" />
    <property name="LanguagePreference" column="languagePreference" type="string" />
    <property name="FavouriteCategoryId" column="favouriteCategoryId" type="string" />
    <property name="ListOption" column="listOption" type="boolean" />
    <property name="BannerOption" column="bannerOption" type="boolean" />
    <property name="BannerName" column="bannerName" type="string" />
  </class>

  <class name="org.mybatis.jpetstore.domain.Category" table="category" schema="{{schema}}">
    <id name="CategoryId" column="catid" type="string">
      <generator class="assigned" />
    </id>
    <property name="Name" column="name" type="string" />
    <property name="Description" column="descn" type="string" />
  </class>

  <class name="org.mybatis.jpetstore.domain.Product" table="product" schema="{{schema}}">
    <id name="ProductId" column="productid" type="string">
      <generator class="assigned" />
    </id>
    <property name="CategoryId" column="category" type="string" />
    <property name="Name" column="name" type="string" />
    <property name="Description" column="descn" type="string" />
  </class>

  <class name="org.mybatis.jpetstore.domain.Item" mutable="false">
    <subselect>
      SELECT I.ITEMID AS itemId,
             I.LISTPRICE AS listPrice,
             I.UNITCOST AS unitCost,
             I.SUPPLIER AS supplierId,
             I.STATUS AS status,
             I.ATTR1 AS attribute1,
             I.ATTR2 AS attribute2,
             I.ATTR3 AS attribute3,
             I.ATTR4 AS attribute4,
             I.ATTR5 AS attribute5,
             I.PRODUCTID AS productId,
             V.QTY AS quantity
      FROM {{schema}}.ITEM I
      INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
      LEFT OUTER JOIN {{schema}}.INVENTORY V ON V.ITEMID = I.ITEMID
    </subselect>
    <id name="ItemId" column="itemId" type="string">
      <generator class="assigned" />
    </id>
    <property name="ListPrice" column="listPrice" />
    <property name="UnitCost" column="unitCost" />
    <property name="SupplierId" column="supplierId" type="int" />
    <property name="Status" column="status" type="string" />
    <property name="Attribute1" column="attribute1" type="string" />
    <property name="Attribute2" column="attribute2" type="string" />
    <property name="Attribute3" column="attribute3" type="string" />
    <property name="Attribute4" column="attribute4" type="string" />
    <property name="Attribute5" column="attribute5" type="string" />
    <property name="Quantity" column="quantity" />
    <many-to-one name="Product" class="org.mybatis.jpetstore.domain.Product" column="productId" />
  </class>

  <class name="org.mybatis.jpetstore.domain.LineItem" table="lineitem" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="OrderId" column="orderid" type="int" />
      <key-property name="LineNumber" column="linenum" type="int" />
    </composite-id>
    <property name="Quantity" column="quantity" type="int" />
    <property name="ItemId" column="itemid" type="string" />
    <property name="UnitPrice" column="unitprice" />
  </class>

  <class name="org.mybatis.jpetstore.domain.Order" mutable="false">
    <subselect>
      SELECT ORDERS.ORDERID AS orderId,
             ORDERS.USERID AS username,
             ORDERS.ORDERDATE AS orderDate,
             ORDERS.SHIPADDR1 AS shipAddress1,
             ORDERS.SHIPADDR2 AS shipAddress2,
             ORDERS.SHIPCITY AS shipCity,
             ORDERS.SHIPSTATE AS shipState,
             ORDERS.SHIPZIP AS shipZip,
             ORDERS.SHIPCOUNTRY AS shipCountry,
             ORDERS.BILLADDR1 AS billAddress1,
             ORDERS.BILLADDR2 AS billAddress2,
             ORDERS.BILLCITY AS billCity,
             ORDERS.BILLSTATE AS billState,
             ORDERS.BILLZIP AS billZip,
             ORDERS.BILLCOUNTRY AS billCountry,
             ORDERS.COURIER AS courier,
             ORDERS.TOTALPRICE AS totalPrice,
             ORDERS.BILLTOFIRSTNAME AS billToFirstName,
             ORDERS.BILLTOLASTNAME AS billToLastName,
             ORDERS.SHIPTOFIRSTNAME AS shipToFirstName,
             ORDERS.SHIPTOLASTNAME AS shipToLastName,
             ORDERS.CREDITCARD AS creditCard,
             ORDERS.EXPRDATE AS expiryDate,
             ORDERS.CARDTYPE AS cardType,
             ORDERS.LOCALE AS locale,
             ORDERSTATUS.STATUS AS status
      FROM {{schema}}.ORDERS
      INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
    </subselect>
    <id name="OrderId" column="orderId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Username" column="username" type="string" />
    <property name="OrderDate" column="orderDate" type="DateTime" />
    <property name="ShipAddress1" column="shipAddress1" type="string" />
    <property name="ShipAddress2" column="shipAddress2" type="string" />
    <property name="ShipCity" column="shipCity" type="string" />
    <property name="ShipState" column="shipState" type="string" />
    <property name="ShipZip" column="shipZip" type="string" />
    <property name="ShipCountry" column="shipCountry" type="string" />
    <property name="BillAddress1" column="billAddress1" type="string" />
    <property name="BillAddress2" column="billAddress2" type="string" />
    <property name="BillCity" column="billCity" type="string" />
    <property name="BillState" column="billState" type="string" />
    <property name="BillZip" column="billZip" type="string" />
    <property name="BillCountry" column="billCountry" type="string" />
    <property name="Courier" column="courier" type="string" />
    <property name="TotalPrice" column="totalPrice" />
    <property name="BillToFirstName" column="billToFirstName" type="string" />
    <property name="BillToLastName" column="billToLastName" type="string" />
    <property name="ShipToFirstName" column="shipToFirstName" type="string" />
    <property name="ShipToLastName" column="shipToLastName" type="string" />
    <property name="CreditCard" column="creditCard" type="string" />
    <property name="ExpiryDate" column="expiryDate" type="string" />
    <property name="CardType" column="cardType" type="string" />
    <property name="Locale" column="locale" type="string" />
    <property name="Status" column="status" type="string" />
  </class>

  <class name="org.mybatis.jpetstore.domain.Sequence" table="sequence" schema="{{schema}}">
    <id name="Name" column="name" type="string">
      <generator class="assigned" />
    </id>
    <property name="NextId" column="nextid" type="int" />
  </class>

</hibernate-mapping>
```

FILE: GetAccountByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameQuery
{
    public static IQuery GetAccountByUsername(ISession session, string username)
    {
        const string hql = "from Account a where a.Username = :username";
        return session.CreateQuery(hql).SetParameter("username", username);
    }
}
```

FILE: GetAccountByUsername.hql | HqlQuery
```hql
from Account a where a.Username = :username
```

FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static IQuery GetAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        const string hql = "from Account a where a.Username = :username and a.Password = :password";
        return session.CreateQuery(hql)
            .SetParameter("username", username)
            .SetParameter("password", password);
    }
}
```

FILE: GetAccountByUsernameAndPassword.hql | HqlQuery
```hql
from Account a where a.Username = :username and a.Password = :password
```

FILE: GetCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    public static IQuery GetCategory(ISession session, string categoryId)
    {
        const string hql = "from Category c where c.CategoryId = :categoryId";
        return session.CreateQuery(hql).SetParameter("categoryId", categoryId);
    }
}
```

FILE: GetCategory.hql | HqlQuery
```hql
from Category c where c.CategoryId = :categoryId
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
        const string hql = "from Item i where i.Product.ProductId = :productId";
        return session.CreateQuery(hql).SetParameter("productId", productId);
    }
}
```

FILE: GetItemListByProduct.hql | HqlQuery
```hql
from Item i where i.Product.ProductId = :productId
```

FILE: GetItem.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    public static IQuery GetItem(ISession session, string itemId)
    {
        const string hql = "from Item i where i.ItemId = :itemId and i.Quantity is not null";
        return session.CreateQuery(hql).SetParameter("itemId", itemId);
    }
}
```

FILE: GetItem.hql | HqlQuery
```hql
from Item i where i.ItemId = :itemId and i.Quantity is not null
```

FILE: GetInventoryQuantity.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    public static IQuery GetInventoryQuantity(ISession session, string itemId)
    {
        const string sql = "SELECT QTY AS value FROM {{schema}}.INVENTORY WHERE ITEMID = :itemId";
        return session.CreateSQLQuery(sql)
            .AddScalar("value", NHibernateUtil.Int32)
            .SetParameter("itemId", itemId);
    }
}
```

FILE: GetInventoryQuantity.sql | SqlQuery
```sql
SELECT QTY AS value FROM {{schema}}.INVENTORY WHERE ITEMID = :itemId
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
    public static IQuery GetLineItemsByOrderId(ISession session, int orderId)
    {
        const string hql = "from LineItem li where li.OrderId = :orderId";
        return session.CreateQuery(hql).SetParameter("orderId", orderId);
    }
}
```

FILE: GetLineItemsByOrderId.hql | HqlQuery
```hql
from LineItem li where li.OrderId = :orderId
```

FILE: GetOrder.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    public static IQuery GetOrder(ISession session, int orderId)
    {
        const string hql = "from Order o where o.OrderId = :orderId";
        return session.CreateQuery(hql).SetParameter("orderId", orderId);
    }
}
```

FILE: GetOrder.hql | HqlQuery
```hql
from Order o where o.OrderId = :orderId
```

FILE: GetOrdersByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    public static IQuery GetOrdersByUsername(ISession session, string username)
    {
        const string hql = "from Order o where o.Username = :username order by o.OrderDate";
        return session.CreateQuery(hql).SetParameter("username", username);
    }
}
```

FILE: GetOrdersByUsername.hql | HqlQuery
```hql
from Order o where o.Username = :username order by o.OrderDate
```

FILE: GetProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
    public static IQuery GetProduct(ISession session, string productId)
    {
        const string hql = "from Product p where p.ProductId = :productId";
        return session.CreateQuery(hql).SetParameter("productId", productId);
    }
}
```

FILE: GetProduct.hql | HqlQuery
```hql
from Product p where p.ProductId = :productId
```

FILE: GetProductListByCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
    public static IQuery GetProductListByCategory(ISession session, string categoryId)
    {
        const string hql = "from Product p where p.CategoryId = :categoryId";
        return session.CreateQuery(hql).SetParameter("categoryId", categoryId);
    }
}
```

FILE: GetProductListByCategory.hql | HqlQuery
```hql
from Product p where p.CategoryId = :categoryId
```

FILE: SearchProductList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
    public static IQuery SearchProductList(ISession session, string keywords)
    {
        const string hql = "from Product p where lower(p.Name) like :keywords";
        return session.CreateQuery(hql).SetParameter("keywords", keywords);
    }
}
```

FILE: SearchProductList.hql | HqlQuery
```hql
from Product p where lower(p.Name) like :keywords
```

FILE: GetSequence.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    public static IQuery GetSequence(ISession session, Sequence sequence)
    {
        const string hql = "from Sequence s where s.Name = :name";
        return session.CreateQuery(hql).SetParameter("name", sequence.Name);
    }
}
```

FILE: GetSequence.hql | HqlQuery
```hql
from Sequence s where s.Name = :name
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The C# namespace is the Java package org.mybatis.jpetstore.domain; the query files use the same namespace, as the rules require.",
    "Account, Item and Order are mapped read-only over subselects that repeat the joins of the source SQL, so inner-join semantics (and the row multiplicity of ORDERSTATUS for orders) are kept.",
    "Item joins INVENTORY with a left outer join; GetItem keeps the inner-join meaning by requiring Quantity is not null (QTY is NOT NULL), while GetItemListByProduct returns items without inventory, as the source does.",
    "Account.Password is mapped from SIGNON.PASSWORD so GetAccountByUsernameAndPassword can filter on it; it is populated on the entity although the source does not select it. It is not among the compared fields.",
    "The Java setters that trim CategoryId, ItemId and ProductId are reproduced with a trimming setter (field keyword), so the values match the source.",
    "The boolean columns MYLISTOPT and BANNEROPT are read as bit via CAST(CASE WHEN ... <> 0 ...), reproducing the int-to-boolean conversion of the source.",
    "LineItem uses a mapped composite identifier (composite-id mapped=true) with Equals and GetHashCode over OrderId and LineNumber.",
    "LineItem.Item, LineItem.Total and Order.LineItems are kept as unmapped properties, because no query of the list fills them.",
    "GetInventoryQuantity is written as native SQL with one int scalar column named value; a single-column result comes back as a scalar, not as an array. The check reported agreement for it.",
    "The insert and update methods of the mappers are not translated, because they are not queries and no query of the list calls them.",
    "GetSequence is translated although it is not in the list of queries; it is not exercised by the check.",
    "The query classes are named <MethodName>Query, because a class cannot share the name of a member method.",
    "The ordering of GetOrdersByUsername is by ORDERDATE only, as in the source; rows with equal dates have no defined order in either version.",
    "The date column ORDERDATE is read as DateTime, and the schema placeholder is written in every table reference, as the rules require.",
    "The model name is given as Claude (Anthropic); I do not know its exact version."
  ]
}
```