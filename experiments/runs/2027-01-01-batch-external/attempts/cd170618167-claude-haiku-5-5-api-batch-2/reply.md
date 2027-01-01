FILE: Account.cs | CSharpEntity
```csharp
namespace Org.Mybatis.Jpetstore.Domain;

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
    public virtual string? languagePreference { get; set; }
    public virtual string? favouriteCategoryId { get; set; }
    public virtual bool listOption { get; set; }
    public virtual bool bannerOption { get; set; }
    public virtual string? bannerName { get; set; }
}
```

FILE: Category.cs | CSharpEntity
```csharp
namespace Org.Mybatis.Jpetstore.Domain;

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
}
```

FILE: Item.cs | CSharpEntity
```csharp
namespace Org.Mybatis.Jpetstore.Domain;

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
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
namespace Org.Mybatis.Jpetstore.Domain;

public class LineItem
{
    public virtual int orderId { get; set; }
    public virtual int lineNumber { get; set; }
    public virtual int quantity { get; set; }
    public virtual string? itemId { get; set; }
    public virtual decimal? unitPrice { get; set; }
    public virtual Item? item { get; set; }

    public override bool Equals(object? obj) =>
        obj is LineItem other && orderId == other.orderId && lineNumber == other.lineNumber;

    public override int GetHashCode() => HashCode.Combine(orderId, lineNumber);
}
```

FILE: Order.cs | CSharpEntity
```csharp
namespace Org.Mybatis.Jpetstore.Domain;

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
    public virtual IList<LineItem> lineItems { get; set; } = new List<LineItem>();
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace Org.Mybatis.Jpetstore.Domain;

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
}
```

FILE: Sequence.cs | CSharpEntity
```csharp
namespace Org.Mybatis.Jpetstore.Domain;

public class Sequence
{
    public virtual string? name { get; set; }
    public virtual int nextId { get; set; }
}
```

FILE: Inventory.cs | CSharpEntity
```csharp
namespace Org.Mybatis.Jpetstore.Domain;

public class Inventory
{
    public virtual string? itemId { get; set; }
    public virtual int quantity { get; set; }
}
```

FILE: Domain.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Org.Mybatis.Jpetstore.Domain.Account" mutable="false">
    <subselect>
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
        SIGNON.PASSWORD AS password,
        PROFILE.LANGPREF AS languagePreference,
        PROFILE.FAVCATEGORY AS favouriteCategoryId,
        PROFILE.MYLISTOPT AS listOption,
        PROFILE.BANNEROPT AS bannerOption,
        BANNERDATA.BANNERNAME AS bannerName
      FROM {{schema}}.ACCOUNT
      INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
      INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
      INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
    </subselect>
    <id name="username" column="username">
      <generator class="assigned" />
    </id>
    <property name="email" column="email" />
    <property name="firstName" column="firstName" />
    <property name="lastName" column="lastName" />
    <property name="status" column="status" />
    <property name="address1" column="address1" />
    <property name="address2" column="address2" />
    <property name="city" column="city" />
    <property name="state" column="state" />
    <property name="zip" column="zip" />
    <property name="country" column="country" />
    <property name="phone" column="phone" />
    <property name="password" column="password" />
    <property name="languagePreference" column="languagePreference" />
    <property name="favouriteCategoryId" column="favouriteCategoryId" />
    <property name="listOption" column="listOption" />
    <property name="bannerOption" column="bannerOption" />
    <property name="bannerName" column="bannerName" />
  </class>

  <class name="Org.Mybatis.Jpetstore.Domain.Category" table="CATEGORY" schema="{{schema}}">
    <id name="categoryId" column="CATID">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" />
    <property name="description" column="DESCN" />
  </class>

  <class name="Org.Mybatis.Jpetstore.Domain.Item" mutable="false">
    <subselect>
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
        I.PRODUCTID AS productId,
        COALESCE(V.QTY, 0) AS quantity
      FROM {{schema}}.ITEM I
      LEFT OUTER JOIN {{schema}}.INVENTORY V ON V.ITEMID = I.ITEMID
    </subselect>
    <id name="itemId" column="itemId">
      <generator class="assigned" />
    </id>
    <property name="listPrice" column="listPrice" />
    <property name="unitCost" column="unitCost" />
    <property name="supplierId" column="supplierId" />
    <property name="status" column="status" />
    <property name="attribute1" column="attribute1" />
    <property name="attribute2" column="attribute2" />
    <property name="attribute3" column="attribute3" />
    <property name="attribute4" column="attribute4" />
    <property name="attribute5" column="attribute5" />
    <property name="quantity" column="quantity" />
    <many-to-one name="product" class="Org.Mybatis.Jpetstore.Domain.Product" column="productId" />
  </class>

  <class name="Org.Mybatis.Jpetstore.Domain.LineItem" table="LINEITEM" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="orderId" column="ORDERID" />
      <key-property name="lineNumber" column="LINENUM" />
    </composite-id>
    <property name="quantity" column="QUANTITY" />
    <property name="itemId" column="ITEMID" />
    <property name="unitPrice" column="UNITPRICE" />
    <many-to-one name="item" class="Org.Mybatis.Jpetstore.Domain.Item" column="ITEMID" insert="false" update="false" />
  </class>

  <class name="Org.Mybatis.Jpetstore.Domain.Order" mutable="false">
    <subselect>
      SELECT
        ORDERS.ORDERID AS orderId,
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
    <id name="orderId" column="orderId">
      <generator class="assigned" />
    </id>
    <property name="username" column="username" />
    <property name="orderDate" column="orderDate" />
    <property name="shipAddress1" column="shipAddress1" />
    <property name="shipAddress2" column="shipAddress2" />
    <property name="shipCity" column="shipCity" />
    <property name="shipState" column="shipState" />
    <property name="shipZip" column="shipZip" />
    <property name="shipCountry" column="shipCountry" />
    <property name="billAddress1" column="billAddress1" />
    <property name="billAddress2" column="billAddress2" />
    <property name="billCity" column="billCity" />
    <property name="billState" column="billState" />
    <property name="billZip" column="billZip" />
    <property name="billCountry" column="billCountry" />
    <property name="courier" column="courier" />
    <property name="totalPrice" column="totalPrice" />
    <property name="billToFirstName" column="billToFirstName" />
    <property name="billToLastName" column="billToLastName" />
    <property name="shipToFirstName" column="shipToFirstName" />
    <property name="shipToLastName" column="shipToLastName" />
    <property name="creditCard" column="creditCard" />
    <property name="expiryDate" column="expiryDate" />
    <property name="cardType" column="cardType" />
    <property name="locale" column="locale" />
    <property name="status" column="status" />
    <bag name="lineItems" inverse="true" lazy="true" cascade="none">
      <key column="ORDERID" />
      <one-to-many class="Org.Mybatis.Jpetstore.Domain.LineItem" />
    </bag>
  </class>

  <class name="Org.Mybatis.Jpetstore.Domain.Product" table="PRODUCT" schema="{{schema}}">
    <id name="productId" column="PRODUCTID">
      <generator class="assigned" />
    </id>
    <property name="categoryId" column="CATEGORY" />
    <property name="name" column="NAME" />
    <property name="description" column="DESCN" />
  </class>

  <class name="Org.Mybatis.Jpetstore.Domain.Inventory" table="INVENTORY" schema="{{schema}}">
    <id name="itemId" column="ITEMID">
      <generator class="assigned" />
    </id>
    <property name="quantity" column="QTY" />
  </class>

  <class name="Org.Mybatis.Jpetstore.Domain.Sequence" table="SEQUENCE" schema="{{schema}}">
    <id name="name" column="NAME">
      <generator class="assigned" />
    </id>
    <property name="nextId" column="NEXTID" />
  </class>

</hibernate-mapping>
```

FILE: GetAccountByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetAccountByUsernameQuery
{
    public static IQuery GetAccountByUsername(ISession session, string username)
    {
        const string hql = """
            from Account a
            where a.username = :username
            """;
        return session.CreateQuery(hql).SetParameter("username", username);
    }
}
```

FILE: GetAccountByUsername.hql | HqlQuery
```text
from Account a
where a.username = :username
```

FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static IQuery GetAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        const string hql = """
            from Account a
            where a.username = :username
              and a.password = :password
            """;
        return session.CreateQuery(hql)
            .SetParameter("username", username)
            .SetParameter("password", password);
    }
}
```

FILE: GetAccountByUsernameAndPassword.hql | HqlQuery
```text
from Account a
where a.username = :username
  and a.password = :password
```

FILE: GetCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetCategoryQuery
{
    public static IQuery GetCategory(ISession session, string categoryId)
    {
        const string hql = """
            from Category c
            where c.categoryId = :categoryId
            """;
        return session.CreateQuery(hql).SetParameter("categoryId", categoryId);
    }
}
```

FILE: GetCategory.hql | HqlQuery
```text
from Category c
where c.categoryId = :categoryId
```

FILE: GetCategoryList.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetCategoryListQuery
{
    public static IQuery GetCategoryList(ISession session)
    {
        const string hql = """
            from Category c
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: GetCategoryList.hql | HqlQuery
```text
from Category c
```

FILE: GetItemListByProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetItemListByProductQuery
{
    public static IQuery GetItemListByProduct(ISession session, string productId)
    {
        const string hql = """
            from Item i
            where i.product.productId = :productId
              and exists (select p.productId from Product p where p.productId = i.product.productId)
            """;
        return session.CreateQuery(hql).SetParameter("productId", productId);
    }
}
```

FILE: GetItemListByProduct.hql | HqlQuery
```text
from Item i
where i.product.productId = :productId
  and exists (select p.productId from Product p where p.productId = i.product.productId)
```

FILE: GetItem.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetItemQuery
{
    public static IQuery GetItem(ISession session, string itemId)
    {
        const string hql = """
            from Item i
            where i.itemId = :itemId
              and exists (select v.itemId from Inventory v where v.itemId = i.itemId)
              and exists (select p.productId from Product p where p.productId = i.product.productId)
            """;
        return session.CreateQuery(hql).SetParameter("itemId", itemId);
    }
}
```

FILE: GetItem.hql | HqlQuery
```text
from Item i
where i.itemId = :itemId
  and exists (select v.itemId from Inventory v where v.itemId = i.itemId)
  and exists (select p.productId from Product p where p.productId = i.product.productId)
```

FILE: GetInventoryQuantity.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetInventoryQuantityQuery
{
    public static IQuery GetInventoryQuantity(ISession session, string itemId)
    {
        const string hql = """
            select v.quantity as value
            from Inventory v
            where v.itemId = :itemId
            """;
        return session.CreateQuery(hql).SetParameter("itemId", itemId);
    }
}
```

FILE: GetInventoryQuantity.hql | HqlQuery
```text
select v.quantity as value
from Inventory v
where v.itemId = :itemId
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetLineItemsByOrderIdQuery
{
    public static IQuery GetLineItemsByOrderId(ISession session, int orderId)
    {
        const string hql = """
            from LineItem l
            where l.orderId = :orderId
            """;
        return session.CreateQuery(hql).SetParameter("orderId", orderId);
    }
}
```

FILE: GetLineItemsByOrderId.hql | HqlQuery
```text
from LineItem l
where l.orderId = :orderId
```

FILE: GetOrder.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetOrderQuery
{
    public static IQuery GetOrder(ISession session, int orderId)
    {
        const string hql = """
            from Org.Mybatis.Jpetstore.Domain.Order o
            where o.orderId = :orderId
            """;
        return session.CreateQuery(hql).SetParameter("orderId", orderId);
    }
}
```

FILE: GetOrder.hql | HqlQuery
```text
from Org.Mybatis.Jpetstore.Domain.Order o
where o.orderId = :orderId
```

FILE: GetOrdersByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetOrdersByUsernameQuery
{
    public static IQuery GetOrdersByUsername(ISession session, string username)
    {
        const string hql = """
            from Org.Mybatis.Jpetstore.Domain.Order o
            where o.username = :username
            order by o.orderDate
            """;
        return session.CreateQuery(hql).SetParameter("username", username);
    }
}
```

FILE: GetOrdersByUsername.hql | HqlQuery
```text
from Org.Mybatis.Jpetstore.Domain.Order o
where o.username = :username
order by o.orderDate
```

FILE: GetProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetProductQuery
{
    public static IQuery GetProduct(ISession session, string productId)
    {
        const string hql = """
            from Product p
            where p.productId = :productId
            """;
        return session.CreateQuery(hql).SetParameter("productId", productId);
    }
}
```

FILE: GetProduct.hql | HqlQuery
```text
from Product p
where p.productId = :productId
```

FILE: GetProductListByCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetProductListByCategoryQuery
{
    public static IQuery GetProductListByCategory(ISession session, string categoryId)
    {
        const string hql = """
            from Product p
            where p.categoryId = :categoryId
            """;
        return session.CreateQuery(hql).SetParameter("categoryId", categoryId);
    }
}
```

FILE: GetProductListByCategory.hql | HqlQuery
```text
from Product p
where p.categoryId = :categoryId
```

FILE: SearchProductList.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Mybatis.Jpetstore.Domain;

public static class SearchProductListQuery
{
    public static IQuery SearchProductList(ISession session, string keywords)
    {
        const string hql = """
            from Product p
            where lower(p.name) like :keywords
            """;
        return session.CreateQuery(hql).SetParameter("keywords", keywords);
    }
}
```

FILE: SearchProductList.hql | HqlQuery
```text
from Product p
where lower(p.name) like :keywords
```

FILE: GetSequence.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetSequenceQuery
{
    public static IQuery GetSequence(ISession session, Sequence sequence)
    {
        const string hql = """
            from Sequence s
            where s.name = :name
            """;
        return session.CreateQuery(hql).SetParameter("name", sequence.name);
    }
}
```

FILE: GetSequence.hql | HqlQuery
```text
from Sequence s
where s.name = :name
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact model version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Account, Item and Order are mapped to read-only subselect classes (mutable=false) whose SQL text reproduces the MyBatis joins exactly (inner joins for Account and Order; Item uses LEFT OUTER JOIN to INVENTORY with COALESCE(QTY,0)). Their filters are in HQL.",
    "GetItem and GetItemListByProduct keep the inner join to PRODUCT as an EXISTS filter; GetItem keeps the inner join to INVENTORY as an EXISTS filter on the Inventory entity. Items without an inventory row get quantity 0 in getItemListByProduct, equal to the Java default.",
    "Inventory is an added entity mapped to INVENTORY (ITEMID, QTY); the Java input has no such class, and GetInventoryQuantity needs a mapped table.",
    "The Java package org.mybatis.jpetstore.domain is translated to the C# namespace Org.Mybatis.Jpetstore.Domain for entities and query files. Query classes are named <Method>Query; the method names follow the spelling given in the task.",
    "Property names are kept in the Java camelCase spelling, as the task asks for the field names; class names are kept as in the input.",
    "Order is written with its fully qualified name in HQL, because the word ORDER is an HQL keyword.",
    "Column types are assumed: MYLISTOPT and BANNEROPT are BIT; ORDERSTATUS holds one row per order, otherwise the identity map would collapse rows with the same orderId; INVENTORY.ITEMID, PRODUCT.PRODUCTID and CATEGORY.CATID are unique; ORDERDATE is a datetime.",
    "Java setters that trim categoryId, productId and itemId are mirrored by trimming in the C# setters. Nullable database columns are mapped to nullable C# types (decimal?, DateTime?, string?); int and bool columns are non-nullable.",
    "LineItem uses a composite identifier of its own properties (orderId, lineNumber) with mapped=\"true\" and overrides Equals and GetHashCode for it.",
    "Order.lineItems is an inverse one-to-many bag on ORDERID and is not loaded by any listed query.",
    "GetInventoryQuantity selects one column in HQL; NHibernate returns a scalar int per row, not a one-element array. The column is aliased as value.",
    "GetSequence was translated although the caller does not call it; its parameter stays the Sequence object and its name is read from the object.",
    "Write operations (insert*, update*) and the Java behaviour (initOrder, addLineItem, calculateTotal, toString, getFormattedOrderDate, the constructors) are not translated: the write methods are not among the listed operations and the mapped entities are read-only, and the behaviour is not data access. LineItem.total is therefore not mapped; the Java total stays null when read by MyBatis because item is not set.",
    "The Java DTO field Item.product is mapped as a many-to-one to Product on PRODUCTID; the Product entity is a plain PRODUCT table mapping.",
    "Hql and the C# raw string literal carry the same text; the .hql file is the HQL text alone.",
    "The query text contains no {{schema}} placeholder in HQL; every table reference in SQL text and in mapping attributes carries {{schema}}.",
    "Subselect SQL is written with lowercase aliases that match the mapping column names; SQL Server's case-insensitive collation makes this equivalent to the Java names.",
    "No native SQL query is used, so no SqlQuery file is produced; no LINQ query is used, so no CSharpLinqQuery file is produced."
  ]
}
```