FILE: Domain.cs | CSharpEntity
```csharp
using System;

namespace org.mybatis.jpetstore.domain;

public class Account
{
    public virtual string Username { get; set; } = string.Empty;
    public virtual string Password { get; set; } = string.Empty;
    public virtual string Email { get; set; } = string.Empty;
    public virtual string FirstName { get; set; } = string.Empty;
    public virtual string LastName { get; set; } = string.Empty;
    public virtual string? Status { get; set; }
    public virtual string Address1 { get; set; } = string.Empty;
    public virtual string? Address2 { get; set; }
    public virtual string City { get; set; } = string.Empty;
    public virtual string State { get; set; } = string.Empty;
    public virtual string Zip { get; set; } = string.Empty;
    public virtual string Country { get; set; } = string.Empty;
    public virtual string Phone { get; set; } = string.Empty;
    public virtual string LanguagePreference { get; set; } = string.Empty;
    public virtual string? FavouriteCategoryId { get; set; }
    public virtual bool ListOption { get; set; }
    public virtual bool BannerOption { get; set; }
    public virtual string? BannerName { get; set; }
}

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

public class Product
{
    private string _productId = string.Empty;

    public virtual string ProductId
    {
        get => _productId;
        set => _productId = value.Trim();
    }

    public virtual string CategoryId { get; set; } = string.Empty;
    public virtual string? Name { get; set; }
    public virtual string? Description { get; set; }
}

public class Item
{
    private string _itemId = string.Empty;

    public virtual string ItemId
    {
        get => _itemId;
        set => _itemId = value.Trim();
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
    public virtual Product Product { get; set; } = null!;
    public virtual int? Quantity { get; set; }
}

public class Inventory
{
    public virtual string ItemId { get; set; } = string.Empty;
    public virtual int Quantity { get; set; }
}

public class LineItem
{
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual int Quantity { get; set; }
    public virtual string ItemId { get; set; } = string.Empty;
    public virtual decimal UnitPrice { get; set; }
}

public class Order
{
    public virtual int OrderId { get; set; }
    public virtual int StatusLineNumber { get; set; }
    public virtual string BillAddress1 { get; set; } = string.Empty;
    public virtual string? BillAddress2 { get; set; }
    public virtual string BillCity { get; set; } = string.Empty;
    public virtual string BillCountry { get; set; } = string.Empty;
    public virtual string BillState { get; set; } = string.Empty;
    public virtual string BillToFirstName { get; set; } = string.Empty;
    public virtual string BillToLastName { get; set; } = string.Empty;
    public virtual string BillZip { get; set; } = string.Empty;
    public virtual string ShipAddress1 { get; set; } = string.Empty;
    public virtual string? ShipAddress2 { get; set; }
    public virtual string ShipCity { get; set; } = string.Empty;
    public virtual string ShipCountry { get; set; } = string.Empty;
    public virtual string ShipState { get; set; } = string.Empty;
    public virtual string ShipToFirstName { get; set; } = string.Empty;
    public virtual string ShipToLastName { get; set; } = string.Empty;
    public virtual string ShipZip { get; set; } = string.Empty;
    public virtual string CardType { get; set; } = string.Empty;
    public virtual string Courier { get; set; } = string.Empty;
    public virtual string CreditCard { get; set; } = string.Empty;
    public virtual string ExpiryDate { get; set; } = string.Empty;
    public virtual string Locale { get; set; } = string.Empty;
    public virtual DateTime OrderDate { get; set; }
    public virtual decimal TotalPrice { get; set; }
    public virtual string Username { get; set; } = string.Empty;
    public virtual string Status { get; set; } = string.Empty;
}

public class Sequence
{
    public virtual string Name { get; set; } = string.Empty;
    public virtual int NextId { get; set; }
}
```

FILE: Domain.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">

  <class name="Account" mutable="false">
    <subselect>
      SELECT
        SIGNON.USERNAME AS username,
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
        CAST(CASE WHEN PROFILE.MYLISTOPT != 0 THEN 1 ELSE 0 END AS bit) AS listOption,
        CAST(CASE WHEN PROFILE.BANNEROPT != 0 THEN 1 ELSE 0 END AS bit) AS bannerOption,
        BANNERDATA.BANNERNAME AS bannerName
      FROM {{schema}}.ACCOUNT
      INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
      INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
      INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
    </subselect>
    <id name="Username" column="username" type="String" length="80">
      <generator class="assigned" />
    </id>
    <property name="Password" column="password" type="String" length="25" />
    <property name="Email" column="email" type="String" length="80" />
    <property name="FirstName" column="firstName" type="String" length="80" />
    <property name="LastName" column="lastName" type="String" length="80" />
    <property name="Status" column="status" type="String" length="2" />
    <property name="Address1" column="address1" type="String" length="80" />
    <property name="Address2" column="address2" type="String" length="40" />
    <property name="City" column="city" type="String" length="80" />
    <property name="State" column="state" type="String" length="80" />
    <property name="Zip" column="zip" type="String" length="20" />
    <property name="Country" column="country" type="String" length="20" />
    <property name="Phone" column="phone" type="String" length="80" />
    <property name="LanguagePreference" column="languagePreference" type="String" length="80" />
    <property name="FavouriteCategoryId" column="favouriteCategoryId" type="String" length="30" />
    <property name="ListOption" column="listOption" type="Boolean" />
    <property name="BannerOption" column="bannerOption" type="Boolean" />
    <property name="BannerName" column="bannerName" type="String" length="255" />
  </class>

  <class name="Category" table="category" schema="{{schema}}">
    <id name="CategoryId" column="catid" type="String" length="10">
      <generator class="assigned" />
    </id>
    <property name="Name" column="name" type="String" length="80" />
    <property name="Description" column="descn" type="String" length="255" />
  </class>

  <class name="Product" table="product" schema="{{schema}}">
    <id name="ProductId" column="productid" type="String" length="10">
      <generator class="assigned" />
    </id>
    <property name="CategoryId" column="category" type="String" length="10" not-null="true" />
    <property name="Name" column="name" type="String" length="80" />
    <property name="Description" column="descn" type="String" length="255" />
  </class>

  <class name="Item" table="item" schema="{{schema}}">
    <id name="ItemId" column="itemid" type="String" length="10">
      <generator class="assigned" />
    </id>
    <property name="ListPrice" column="listprice" type="Decimal" />
    <property name="UnitCost" column="unitcost" type="Decimal" />
    <property name="SupplierId" formula="coalesce(supplier, 0)" type="Int32" />
    <property name="Status" column="status" type="String" length="2" />
    <property name="Attribute1" column="attr1" type="String" length="80" />
    <property name="Attribute2" column="attr2" type="String" length="80" />
    <property name="Attribute3" column="attr3" type="String" length="80" />
    <property name="Attribute4" column="attr4" type="String" length="80" />
    <property name="Attribute5" column="attr5" type="String" length="80" />
    <many-to-one name="Product" column="productid" class="Product" not-null="true" />
    <join table="inventory" schema="{{schema}}" optional="true">
      <key column="itemid" />
      <property name="Quantity" column="qty" type="Int32" />
    </join>
  </class>

  <class name="Inventory" table="inventory" schema="{{schema}}">
    <id name="ItemId" column="itemid" type="String" length="10">
      <generator class="assigned" />
    </id>
    <property name="Quantity" column="qty" type="Int32" not-null="true" />
  </class>

  <class name="LineItem" table="lineitem" schema="{{schema}}">
    <composite-id>
      <key-property name="OrderId" column="orderid" type="Int32" />
      <key-property name="LineNumber" column="linenum" type="Int32" />
    </composite-id>
    <property name="Quantity" column="quantity" type="Int32" not-null="true" />
    <property name="ItemId" column="itemid" type="String" length="10" not-null="true" />
    <property name="UnitPrice" column="unitprice" type="Decimal" not-null="true" />
  </class>

  <class name="Order" mutable="false">
    <subselect>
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
        ORDERSTATUS.STATUS AS status,
        ORDERSTATUS.LINENUM AS statusLineNumber
      FROM {{schema}}.ORDERS
      INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
    </subselect>
    <composite-id>
      <key-property name="OrderId" column="orderId" type="Int32" />
      <key-property name="StatusLineNumber" column="statusLineNumber" type="Int32" />
    </composite-id>
    <property name="BillAddress1" column="billAddress1" type="String" length="80" />
    <property name="BillAddress2" column="billAddress2" type="String" length="80" />
    <property name="BillCity" column="billCity" type="String" length="80" />
    <property name="BillCountry" column="billCountry" type="String" length="20" />
    <property name="BillState" column="billState" type="String" length="80" />
    <property name="BillToFirstName" column="billToFirstName" type="String" length="80" />
    <property name="BillToLastName" column="billToLastName" type="String" length="80" />
    <property name="BillZip" column="billZip" type="String" length="20" />
    <property name="ShipAddress1" column="shipAddress1" type="String" length="80" />
    <property name="ShipAddress2" column="shipAddress2" type="String" length="80" />
    <property name="ShipCity" column="shipCity" type="String" length="80" />
    <property name="ShipCountry" column="shipCountry" type="String" length="20" />
    <property name="ShipState" column="shipState" type="String" length="80" />
    <property name="ShipToFirstName" column="shipToFirstName" type="String" length="80" />
    <property name="ShipToLastName" column="shipToLastName" type="String" length="80" />
    <property name="ShipZip" column="shipZip" type="String" length="20" />
    <property name="CardType" column="cardType" type="String" length="80" />
    <property name="Courier" column="courier" type="String" length="80" />
    <property name="CreditCard" column="creditCard" type="String" length="80" />
    <property name="ExpiryDate" column="expiryDate" type="String" length="7" />
    <property name="Locale" column="locale" type="String" length="80" />
    <property name="OrderDate" column="orderDate" type="DateTime" />
    <property name="TotalPrice" column="totalPrice" type="Decimal" />
    <property name="Username" column="username" type="String" length="80" />
    <property name="Status" column="status" type="String" length="2" />
  </class>

  <class name="Sequence" table="sequence" schema="{{schema}}">
    <id name="Name" column="name" type="String" length="30">
      <generator class="assigned" />
    </id>
    <property name="NextId" column="nextid" type="Int32" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: GetAccountByUsernameQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameQuery
{
    public static IQuery GetAccountByUsername(ISession session, string username)
    {
        return session.CreateQuery(
            "from Account a where a.Username = :username")
            .SetParameter("username", username);
    }
}
```

FILE: GetAccountByUsername.hql | HqlQuery
```hql
from Account a where a.Username = :username
```

FILE: GetAccountByUsernameAndPasswordQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static IQuery GetAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        return session.CreateQuery(
            "from Account a where a.Username = :username and a.Password = :password")
            .SetParameter("username", username)
            .SetParameter("password", password);
    }
}
```

FILE: GetAccountByUsernameAndPassword.hql | HqlQuery
```hql
from Account a where a.Username = :username and a.Password = :password
```

FILE: GetCategoryQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    public static IQuery GetCategory(ISession session, string categoryId)
    {
        return session.CreateQuery(
            "from Category c where c.CategoryId = :categoryId")
            .SetParameter("categoryId", categoryId);
    }
}
```

FILE: GetCategory.hql | HqlQuery
```hql
from Category c where c.CategoryId = :categoryId
```

FILE: GetCategoryListQuery.cs | CSharpQuery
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

FILE: GetItemListByProductQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    public static IQuery GetItemListByProduct(ISession session, string productId)
    {
        return session.CreateQuery(
            "from Item i where i.Product.ProductId = :productId")
            .SetParameter("productId", productId);
    }
}
```

FILE: GetItemListByProduct.hql | HqlQuery
```hql
from Item i where i.Product.ProductId = :productId
```

FILE: GetItemQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    public static IQuery GetItem(ISession session, string itemId)
    {
        return session.CreateQuery(
            "from Item i where i.ItemId = :itemId and i.Quantity is not null")
            .SetParameter("itemId", itemId);
    }
}
```

FILE: GetItem.hql | HqlQuery
```hql
from Item i where i.ItemId = :itemId and i.Quantity is not null
```

FILE: GetInventoryQuantityQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    public static IQuery GetInventoryQuantity(ISession session, string itemId)
    {
        return session.CreateQuery(
            "select v.Quantity from Inventory v where v.ItemId = :itemId")
            .SetParameter("itemId", itemId);
    }
}
```

FILE: GetInventoryQuantity.hql | HqlQuery
```hql
select v.Quantity from Inventory v where v.ItemId = :itemId
```

FILE: GetLineItemsByOrderIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
    public static IQuery GetLineItemsByOrderId(ISession session, int orderId)
    {
        return session.CreateQuery(
            "from LineItem l where l.OrderId = :orderId")
            .SetParameter("orderId", orderId);
    }
}
```

FILE: GetLineItemsByOrderId.hql | HqlQuery
```hql
from LineItem l where l.OrderId = :orderId
```

FILE: GetOrderQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    public static IQuery GetOrder(ISession session, int orderId)
    {
        return session.CreateQuery(
            "from Order o where o.OrderId = :orderId")
            .SetParameter("orderId", orderId);
    }
}
```

FILE: GetOrder.hql | HqlQuery
```hql
from Order o where o.OrderId = :orderId
```

FILE: GetOrdersByUsernameQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    public static IQuery GetOrdersByUsername(ISession session, string username)
    {
        return session.CreateQuery(
            "from Order o where o.Username = :username order by o.OrderDate")
            .SetParameter("username", username);
    }
}
```

FILE: GetOrdersByUsername.hql | HqlQuery
```hql
from Order o where o.Username = :username order by o.OrderDate
```

FILE: GetProductQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
    public static IQuery GetProduct(ISession session, string productId)
    {
        return session.CreateQuery(
            "from Product p where p.ProductId = :productId")
            .SetParameter("productId", productId);
    }
}
```

FILE: GetProduct.hql | HqlQuery
```hql
from Product p where p.ProductId = :productId
```

FILE: GetProductListByCategoryQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
    public static IQuery GetProductListByCategory(ISession session, string categoryId)
    {
        return session.CreateQuery(
            "from Product p where p.CategoryId = :categoryId")
            .SetParameter("categoryId", categoryId);
    }
}
```

FILE: GetProductListByCategory.hql | HqlQuery
```hql
from Product p where p.CategoryId = :categoryId
```

FILE: SearchProductListQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
    public static IQuery SearchProductList(ISession session, string keywords)
    {
        return session.CreateQuery(
            "from Product p where lower(p.Name) like :keywords")
            .SetParameter("keywords", keywords);
    }
}
```

FILE: SearchProductList.hql | HqlQuery
```hql
from Product p where lower(p.Name) like :keywords
```

FILE: GetSequenceQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    public static IQuery GetSequence(ISession session, string name)
    {
        return session.CreateQuery(
            "from Sequence s where s.Name = :name")
            .SetParameter("name", name);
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
  "model": "Claude, made by Anthropic; exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity namespace is org.mybatis.jpetstore.domain, the Java package of the entities; all query files use the same namespace.",
    "Account and Order are read-only entities (mutable false) mapped through a subselect that reproduces the original joins exactly. The BANNERDATA join is keyed on PROFILE.FAVCATEGORY, which a join mapping on the account key cannot express, so the subselect keeps the inner-join row filtering.",
    "Account.Password is mapped from SIGNON.PASSWORD although the field list omits it; the password query filters on it.",
    "Account.ListOption and BannerOption are int columns read as booleans: CAST(CASE WHEN column != 0 THEN 1 ELSE 0 END AS bit), so NULL gives false as MyBatis does.",
    "Order status rows: ORDERSTATUS has a key of orderid and linenum, so one order can yield several joined rows. Order uses a composite key (OrderId, StatusLineNumber), an extra property not in the source, so each joined row stays a separate entity, as in the MyBatis result.",
    "Order.OrderDate maps the SQL date column to DateTime; the time part is midnight, as in the source.",
    "GetOrdersByUsername orders only by OrderDate, as in the source; ties stay unordered.",
    "Item.ItemId, Product.ProductId and Category.CategoryId are trimmed in their setters, as the Java setters trim them.",
    "Item.SupplierId is a read-only formula coalesce(supplier, 0), because the column is nullable and the source reads NULL as 0 into a primitive int.",
    "Item.ListPrice and UnitCost are nullable decimals, following the nullable columns.",
    "Item.Quantity is mapped by an optional join to INVENTORY and is typed int? because items without an inventory row must still be returned by GetItemListByProduct. GetItem adds the filter Quantity is not null to keep the inner-join semantics.",
    "Item.Product is a many-to-one on PRODUCTID. The foreign key of ITEM guarantees the original inner join to PRODUCT removes no rows.",
    "Inventory is a new entity over the INVENTORY table, added so that GetInventoryQuantity reads the same rows as the source, including inventory rows without an item row.",
    "GetInventoryQuantity is HQL with one projected column. NHibernate returns the bare value per row, not an array of one element; the caller compares the values.",
    "The HQL entity name Order is used as written in the HQL text; I assume NHibernate's HQL parser accepts this keyword as an entity name. If it does not, the entity name would need to be changed.",
    "LineItem maps the LINEITEM table with composite key (OrderId, LineNumber). LineItem.Item and LineItem.Total, and Order.LineItems, are not mapped because the source queries do not populate them.",
    "Item.Product is mapped; Item.Product's trimming of ProductId is applied when the product is loaded.",
    "GetSequence is translated although it is not among the callable queries, because the input has it.",
    "Write statements in the mapper interfaces (insert, update) have no statements in the XML files and are not translated; the translation is read-only.",
    "The mapper second-level cache element is not translated; no cache is configured, as the caller sets no cache properties.",
    "No identifier in the mappings is a reserved T-SQL word, so no quoting is applied.",
    "Entities carry no Equals or GetHashCode overrides; composite keys use key-property without a component class.",
    "Non-null reference properties of the entities are initialised to string.Empty so the build has no nullable warnings; the entity files carry only using System for DateTime, the query files carry only using NHibernate."
  ]
}
```