FILE: Account.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Account
{
    public virtual string Username { get; set; } = null!;
    public virtual string Password { get; set; } = null!;
    public virtual string Email { get; set; } = null!;
    public virtual string FirstName { get; set; } = null!;
    public virtual string LastName { get; set; } = null!;
    public virtual string? Status { get; set; }
    public virtual string Address1 { get; set; } = null!;
    public virtual string? Address2 { get; set; }
    public virtual string City { get; set; } = null!;
    public virtual string State { get; set; } = null!;
    public virtual string Zip { get; set; } = null!;
    public virtual string Country { get; set; } = null!;
    public virtual string Phone { get; set; } = null!;
    public virtual string? FavouriteCategoryId { get; set; }
    public virtual string LanguagePreference { get; set; } = null!;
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
    private string _categoryId = string.Empty;

    public virtual string CategoryId
    {
        get => _categoryId;
        set => _categoryId = value.Trim();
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
    private string _itemId = string.Empty;

    public virtual string ItemId
    {
        get => _itemId;
        set => _itemId = value.Trim();
    }

    public virtual Product Product { get; set; } = null!;
    public virtual decimal? ListPrice { get; set; }
    public virtual decimal? UnitCost { get; set; }
    public virtual int SupplierId { get; set; }
    public virtual string? Status { get; set; }
    public virtual string? Attribute1 { get; set; }
    public virtual string? Attribute2 { get; set; }
    public virtual string? Attribute3 { get; set; }
    public virtual string? Attribute4 { get; set; }
    public virtual string? Attribute5 { get; set; }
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
    public virtual string ItemId { get; set; } = null!;
    public virtual decimal UnitPrice { get; set; }

    public override bool Equals(object? obj)
    {
        return obj is LineItem other && OrderId == other.OrderId && LineNumber == other.LineNumber;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(OrderId, LineNumber);
    }
}
```

FILE: Order.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Order
{
    public virtual int OrderId { get; set; }
    public virtual string Username { get; set; } = null!;
    public virtual DateTime OrderDate { get; set; }
    public virtual string ShipAddress1 { get; set; } = null!;
    public virtual string? ShipAddress2 { get; set; }
    public virtual string ShipCity { get; set; } = null!;
    public virtual string ShipState { get; set; } = null!;
    public virtual string ShipZip { get; set; } = null!;
    public virtual string ShipCountry { get; set; } = null!;
    public virtual string BillAddress1 { get; set; } = null!;
    public virtual string? BillAddress2 { get; set; }
    public virtual string BillCity { get; set; } = null!;
    public virtual string BillState { get; set; } = null!;
    public virtual string BillZip { get; set; } = null!;
    public virtual string BillCountry { get; set; } = null!;
    public virtual string Courier { get; set; } = null!;
    public virtual decimal TotalPrice { get; set; }
    public virtual string BillToFirstName { get; set; } = null!;
    public virtual string BillToLastName { get; set; } = null!;
    public virtual string ShipToFirstName { get; set; } = null!;
    public virtual string ShipToLastName { get; set; } = null!;
    public virtual string CreditCard { get; set; } = null!;
    public virtual string ExpiryDate { get; set; } = null!;
    public virtual string CardType { get; set; } = null!;
    public virtual string Locale { get; set; } = null!;
    public virtual string? Status { get; set; }
    public virtual IList<LineItem> LineItems { get; set; } = new List<LineItem>();
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Product
{
    private string _productId = string.Empty;

    public virtual string ProductId
    {
        get => _productId;
        set => _productId = value.Trim();
    }

    public virtual string CategoryId { get; set; } = null!;
    public virtual string? Name { get; set; }
    public virtual string? Description { get; set; }
}
```

FILE: Sequence.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Sequence
{
    public virtual string Name { get; set; } = null!;
    public virtual int NextId { get; set; }
}
```

FILE: Domain.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">

  <class name="Account" mutable="false">
    <subselect>
      SELECT SIGNON.USERNAME AS username,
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
        SIGNON.PASSWORD AS password,
        PROFILE.LANGPREF AS languagePreference,
        PROFILE.FAVCATEGORY AS favouriteCategoryId,
        CAST(CASE WHEN ISNULL(PROFILE.MYLISTOPT, 0) != 0 THEN 1 ELSE 0 END AS bit) AS listOption,
        CAST(CASE WHEN ISNULL(PROFILE.BANNEROPT, 0) != 0 THEN 1 ELSE 0 END AS bit) AS bannerOption,
        BANNERDATA.BANNERNAME AS bannerName
      FROM {{schema}}.ACCOUNT
      INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
      INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
      INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
    </subselect>
    <id name="Username" column="username" type="string" />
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
    <property name="FavouriteCategoryId" column="favouriteCategoryId" type="string" />
    <property name="LanguagePreference" column="languagePreference" type="string" />
    <property name="ListOption" column="listOption" type="boolean" />
    <property name="BannerOption" column="bannerOption" type="boolean" />
    <property name="BannerName" column="bannerName" type="string" />
  </class>

  <class name="Category" table="category" schema="{{schema}}">
    <id name="CategoryId" column="catid" type="string" />
    <property name="Name" column="name" type="string" />
    <property name="Description" column="descn" type="string" />
  </class>

  <class name="Product" table="product" schema="{{schema}}">
    <id name="ProductId" column="productid" type="string" />
    <property name="CategoryId" column="category" type="string" not-null="true" />
    <property name="Name" column="name" type="string" />
    <property name="Description" column="descn" type="string" />
  </class>

  <class name="Item" mutable="false">
    <subselect>
      SELECT I.ITEMID AS itemId,
        I.PRODUCTID AS productId,
        I.LISTPRICE AS listPrice,
        I.UNITCOST AS unitCost,
        ISNULL(I.SUPPLIER, 0) AS supplierId,
        I.STATUS AS status,
        I.ATTR1 AS attr1,
        I.ATTR2 AS attr2,
        I.ATTR3 AS attr3,
        I.ATTR4 AS attr4,
        I.ATTR5 AS attr5,
        V.QTY AS quantity
      FROM {{schema}}.ITEM I
      LEFT OUTER JOIN {{schema}}.INVENTORY V ON V.ITEMID = I.ITEMID
    </subselect>
    <id name="ItemId" column="itemId" type="string" />
    <many-to-one name="Product" column="productId" class="Product" not-null="true" />
    <property name="ListPrice" column="listPrice" type="decimal" precision="10" scale="2" />
    <property name="UnitCost" column="unitCost" type="decimal" precision="10" scale="2" />
    <property name="SupplierId" column="supplierId" type="int" />
    <property name="Status" column="status" type="string" />
    <property name="Attribute1" column="attr1" type="string" />
    <property name="Attribute2" column="attr2" type="string" />
    <property name="Attribute3" column="attr3" type="string" />
    <property name="Attribute4" column="attr4" type="string" />
    <property name="Attribute5" column="attr5" type="string" />
    <property name="Quantity" column="quantity" type="int" />
  </class>

  <class name="LineItem" table="lineitem" schema="{{schema}}">
    <composite-id>
      <key-property name="OrderId" column="orderid" type="int" />
      <key-property name="LineNumber" column="linenum" type="int" />
    </composite-id>
    <property name="ItemId" column="itemid" type="string" />
    <property name="Quantity" column="quantity" type="int" />
    <property name="UnitPrice" column="unitprice" type="decimal" precision="10" scale="2" />
  </class>

  <class name="Order" mutable="false">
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
    <id name="OrderId" column="orderId" type="int" />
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
    <property name="TotalPrice" column="totalPrice" type="decimal" precision="10" scale="2" />
    <property name="BillToFirstName" column="billToFirstName" type="string" />
    <property name="BillToLastName" column="billToLastName" type="string" />
    <property name="ShipToFirstName" column="shipToFirstName" type="string" />
    <property name="ShipToLastName" column="shipToLastName" type="string" />
    <property name="CreditCard" column="creditCard" type="string" />
    <property name="ExpiryDate" column="expiryDate" type="string" />
    <property name="CardType" column="cardType" type="string" />
    <property name="Locale" column="locale" type="string" />
    <property name="Status" column="status" type="string" />
    <bag name="LineItems" inverse="true" cascade="none" lazy="true">
      <key column="orderid" />
      <one-to-many class="LineItem" />
    </bag>
  </class>

  <class name="Sequence" table="sequence" schema="{{schema}}">
    <id name="Name" column="name" type="string" />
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
    private const string Hql = "from Account a where a.Username = :username";

    public static IQuery GetAccountByUsername(ISession session, string username)
    {
        return session.CreateQuery(Hql).SetParameter("username", username);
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
    private const string Hql = "from Account a where a.Username = :username and a.Password = :password";

    public static IQuery GetAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        return session.CreateQuery(Hql)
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
    private const string Hql = "from Category c where c.CategoryId = :categoryId";

    public static IQuery GetCategory(ISession session, string categoryId)
    {
        return session.CreateQuery(Hql).SetParameter("categoryId", categoryId);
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
    private const string Hql = "from Category c";

    public static IQuery GetCategoryList(ISession session)
    {
        return session.CreateQuery(Hql);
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
    private const string Hql = "from Item i where i.Product.ProductId = :productId";

    public static IQuery GetItemListByProduct(ISession session, string productId)
    {
        return session.CreateQuery(Hql).SetParameter("productId", productId);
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
    private const string Hql = "from Item i where i.ItemId = :itemId and i.Quantity is not null";

    public static IQuery GetItem(ISession session, string itemId)
    {
        return session.CreateQuery(Hql).SetParameter("itemId", itemId);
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
    private const string Hql = "select i.Quantity from Item i where i.ItemId = :itemId and i.Quantity is not null";

    public static IQuery GetInventoryQuantity(ISession session, string itemId)
    {
        return session.CreateQuery(Hql).SetParameter("itemId", itemId);
    }
}
```

FILE: GetInventoryQuantity.hql | HqlQuery
```hql
select i.Quantity from Item i where i.ItemId = :itemId and i.Quantity is not null
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
    private const string Hql = "from LineItem l where l.OrderId = :orderId";

    public static IQuery GetLineItemsByOrderId(ISession session, int orderId)
    {
        return session.CreateQuery(Hql).SetParameter("orderId", orderId);
    }
}
```

FILE: GetLineItemsByOrderId.hql | HqlQuery
```hql
from LineItem l where l.OrderId = :orderId
```

FILE: GetOrder.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    private const string Hql = "from org.mybatis.jpetstore.domain.Order o where o.OrderId = :orderId";

    public static IQuery GetOrder(ISession session, int orderId)
    {
        return session.CreateQuery(Hql).SetParameter("orderId", orderId);
    }
}
```

FILE: GetOrder.hql | HqlQuery
```hql
from org.mybatis.jpetstore.domain.Order o where o.OrderId = :orderId
```

FILE: GetOrdersByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    private const string Hql = "from org.mybatis.jpetstore.domain.Order o where o.Username = :username order by o.OrderDate";

    public static IQuery GetOrdersByUsername(ISession session, string username)
    {
        return session.CreateQuery(Hql).SetParameter("username", username);
    }
}
```

FILE: GetOrdersByUsername.hql | HqlQuery
```hql
from org.mybatis.jpetstore.domain.Order o where o.Username = :username order by o.OrderDate
```

FILE: GetProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
    private const string Hql = "from Product p where p.ProductId = :productId";

    public static IQuery GetProduct(ISession session, string productId)
    {
        return session.CreateQuery(Hql).SetParameter("productId", productId);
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
    private const string Hql = "from Product p where p.CategoryId = :categoryId";

    public static IQuery GetProductListByCategory(ISession session, string categoryId)
    {
        return session.CreateQuery(Hql).SetParameter("categoryId", categoryId);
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
    private const string Hql = "from Product p where lower(p.Name) like :keywords";

    public static IQuery SearchProductList(ISession session, string keywords)
    {
        return session.CreateQuery(Hql).SetParameter("keywords", keywords);
    }
}
```

FILE: SearchProductList.hql | HqlQuery
```hql
from Product p where lower(p.Name) like :keywords
```

REPORT:
```json
{
  "model": "Claude (Anthropic model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes, the query static classes and the query methods use the Java package org.mybatis.jpetstore.domain as their C# namespace; each query static class is named <Method>Query.",
    "Account, Item and Order are mapped as read-only subselect classes (mutable=\"false\"): Account joins ACCOUNT, SIGNON, PROFILE and BANNERDATA as the MyBatis query did; Item is a LEFT OUTER JOIN of ITEM with INVENTORY; Order joins ORDERS with ORDERSTATUS. Their rows are the rows of the source queries.",
    "Item.Quantity is int? because a LEFT JOIN yields NULL when no inventory row exists; GetItem and GetInventoryQuantity filter on a non-null quantity to keep the inner-join semantics of the source. The Java primitive default (0) for Quantity in GetItemListByProduct is not reproduced, since that query does not read quantity.",
    "Item.SupplierId uses ISNULL(supplier, 0) to mirror the Java primitive int default for a NULL supplier.",
    "Account.ListOption and Account.BannerOption are computed as CAST(CASE WHEN ISNULL(col,0) != 0 THEN 1 ELSE 0 END AS bit), mirroring MyBatis's boolean conversion of an int column (NULL is false).",
    "The setters of Category.CategoryId, Product.ProductId and Item.ItemId trim the value, as the Java setters do.",
    "Item.Product is mapped as a many-to-one to Product (not read by any listed query field); the Java LineItem.item and LineItem.total are not mapped, since no listed query reads them.",
    "Order.LineItems is mapped as an inverse one-to-many bag over LINEITEM keyed by orderid; LineItem has a composite id (orderid, linenum) with Equals and GetHashCode overridden as NHibernate requires.",
    "Order.Status comes from the ORDERSTATUS join; an order with several status rows yields several rows, as in the source query.",
    "The HQL for Order uses the full entity name org.mybatis.jpetstore.domain.Order because Order is an HQL keyword.",
    "GetOrdersByUsername orders only by OrderDate, as the source does, without a tie-breaker.",
    "GetInventoryQuantity is an HQL select of the single field Quantity; NHibernate returns each row as a scalar, not as an array, for a single selected expression.",
    "Insert and update methods of the Java mapper interfaces (insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, updateInventoryQuantity, insertLineItem, insertOrder, insertOrderStatus, updateSequence) have no statements in the XML mappers and are not translated; getSequence is not in the list of queries but the Sequence entity is mapped to the SEQUENCE table.",
    "Java Order.lineItems, Account.password and the other non-query helpers (toString, initOrder, addLineItem, getFormattedOrderDate, LineItem constructors) are not translated, as they are behaviour and not mapped data.",
    "Table and column names are written in the SQL of the subselects and in the mapping attributes; the placeholder {{schema}} is written in every table reference, as required."
  ]
}
```