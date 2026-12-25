FILE: JPetStore.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;
using System.Globalization;

namespace org.mybatis.jpetstore.domain;

public class Account
{
    // profile.mylistopt and profile.banneropt are nullable integers; the class exposes them as booleans.
    private int? _listOption;
    private int? _bannerOption;

    public virtual string username { get; set; } = null!;
    public virtual string password { get; set; } = null!;
    public virtual string email { get; set; } = null!;
    public virtual string firstName { get; set; } = null!;
    public virtual string lastName { get; set; } = null!;
    public virtual string? status { get; set; }
    public virtual string address1 { get; set; } = null!;
    public virtual string? address2 { get; set; }
    public virtual string city { get; set; } = null!;
    public virtual string state { get; set; } = null!;
    public virtual string zip { get; set; } = null!;
    public virtual string country { get; set; } = null!;
    public virtual string phone { get; set; } = null!;
    public virtual string? favouriteCategoryId { get; set; }
    public virtual string languagePreference { get; set; } = null!;

    public virtual bool listOption
    {
        get { return (_listOption ?? 0) != 0; }
        set { _listOption = value ? 1 : 0; }
    }

    public virtual bool bannerOption
    {
        get { return (_bannerOption ?? 0) != 0; }
        set { _bannerOption = value ? 1 : 0; }
    }

    public virtual string? bannerName { get; set; }
}

public class BannerData
{
    public virtual string favouriteCategoryId { get; set; } = null!;
    public virtual string? bannerName { get; set; }
}

public class Category
{
    private string _categoryId = null!;

    public virtual string categoryId
    {
        get { return _categoryId; }
        set { _categoryId = value?.Trim(' ', '\t', '\r', '\n')!; }
    }

    public virtual string? name { get; set; }
    public virtual string? description { get; set; }

    public override string ToString()
    {
        return categoryId;
    }
}

public class Product
{
    private string _productId = null!;

    public virtual string productId
    {
        get { return _productId; }
        set { _productId = value?.Trim(' ', '\t', '\r', '\n')!; }
    }

    public virtual string categoryId { get; set; } = null!;
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }

    public override string ToString()
    {
        return name ?? string.Empty;
    }
}

public class Item
{
    private string _itemId = null!;

    // item.supplier is nullable, and an item may have no inventory row; the class exposes 0 in both cases.
    private int? _supplierId;
    private int? _quantity;

    public virtual string itemId
    {
        get { return _itemId; }
        set { _itemId = value?.Trim(' ', '\t', '\r', '\n')!; }
    }

    public virtual decimal? listPrice { get; set; }
    public virtual decimal? unitCost { get; set; }

    public virtual int supplierId
    {
        get { return _supplierId ?? 0; }
        set { _supplierId = value; }
    }

    public virtual string? status { get; set; }
    public virtual string? attribute1 { get; set; }
    public virtual string? attribute2 { get; set; }
    public virtual string? attribute3 { get; set; }
    public virtual string? attribute4 { get; set; }
    public virtual string? attribute5 { get; set; }
    public virtual Product product { get; set; } = null!;

    public virtual int quantity
    {
        get { return _quantity ?? 0; }
        set { _quantity = value; }
    }

    public override string ToString()
    {
        return "(" + itemId + "-" + product.productId + ")";
    }
}

public class Inventory
{
    public virtual string itemId { get; set; } = null!;
    public virtual int quantity { get; set; }
}

[Serializable]
public class LineItem
{
    public virtual int orderId { get; set; }
    public virtual int lineNumber { get; set; }
    public virtual int quantity { get; set; }
    public virtual string itemId { get; set; } = null!;
    public virtual decimal unitPrice { get; set; }

    // Not mapped: the source queries do not fill it.
    public virtual Item? item { get; set; }

    // Not mapped: calculated from the item and the quantity.
    public virtual decimal? total
    {
        get { return item?.listPrice * quantity; }
    }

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

        return orderId == other.orderId
            && lineNumber == other.lineNumber;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(orderId, lineNumber);
    }
}

public class Order
{
    public virtual int orderId { get; set; }
    public virtual string username { get; set; } = null!;
    public virtual DateTime orderDate { get; set; }
    public virtual string shipAddress1 { get; set; } = null!;
    public virtual string? shipAddress2 { get; set; }
    public virtual string shipCity { get; set; } = null!;
    public virtual string shipState { get; set; } = null!;
    public virtual string shipZip { get; set; } = null!;
    public virtual string shipCountry { get; set; } = null!;
    public virtual string billAddress1 { get; set; } = null!;
    public virtual string? billAddress2 { get; set; }
    public virtual string billCity { get; set; } = null!;
    public virtual string billState { get; set; } = null!;
    public virtual string billZip { get; set; } = null!;
    public virtual string billCountry { get; set; } = null!;
    public virtual string courier { get; set; } = null!;
    public virtual decimal totalPrice { get; set; }
    public virtual string billToFirstName { get; set; } = null!;
    public virtual string billToLastName { get; set; } = null!;
    public virtual string shipToFirstName { get; set; } = null!;
    public virtual string shipToLastName { get; set; } = null!;
    public virtual string creditCard { get; set; } = null!;
    public virtual string expiryDate { get; set; } = null!;
    public virtual string cardType { get; set; } = null!;
    public virtual string locale { get; set; } = null!;

    // Not mapped: it comes from the table orderstatus, which can hold several rows for one order.
    // The queries GetOrder and GetOrdersByUsername fill it, one Order per status row.
    public virtual string? status { get; set; }

    // Not mapped: the source queries do not fill it.
    public virtual IList<LineItem> lineItems { get; set; } = new List<LineItem>();

    public virtual string formattedOrderDate
    {
        get { return orderDate.ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture); }
    }

    public virtual void addLineItem(LineItem lineItem)
    {
        lineItems.Add(lineItem);
    }
}

[Serializable]
public class OrderStatus
{
    public virtual int orderId { get; set; }
    public virtual int lineNumber { get; set; }
    public virtual DateTime timestamp { get; set; }
    public virtual string status { get; set; } = null!;

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not OrderStatus other)
        {
            return false;
        }

        return orderId == other.orderId
            && lineNumber == other.lineNumber;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(orderId, lineNumber);
    }
}

public class Sequence
{
    public Sequence()
    {
    }

    public Sequence(string name, int nextId)
    {
        _name = name;
        _nextId = nextId;
    }

    private string _name = null!;
    private int _nextId;

    public virtual string name
    {
        get { return _name; }
        set { _name = value; }
    }

    public virtual int nextId
    {
        get { return _nextId; }
        set { _nextId = value; }
    }
}
```

FILE: JPetStore.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">
  <class name="Account" table="signon" schema="{{schema}}">
    <id name="username" column="username" type="AnsiString">
      <generator class="assigned" />
    </id>
    <property name="password" column="password" type="AnsiString" not-null="true" />
    <join table="account" schema="{{schema}}">
      <key column="userid" />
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
    </join>
    <join table="profile" schema="{{schema}}">
      <key column="userid" />
      <property name="languagePreference" column="langpref" type="AnsiString" not-null="true" />
      <property name="favouriteCategoryId" column="favcategory" type="AnsiString" />
      <property name="listOption" column="mylistopt" type="Int32" access="field.camelcase-underscore" />
      <property name="bannerOption" column="banneropt" type="Int32" access="field.camelcase-underscore" />
      <property name="bannerName" type="AnsiString" formula="(select b.bannername from {{schema}}.bannerdata b where b.favcategory = favcategory)" />
    </join>
  </class>
  <class name="BannerData" table="bannerdata" schema="{{schema}}">
    <id name="favouriteCategoryId" column="favcategory" type="AnsiString">
      <generator class="assigned" />
    </id>
    <property name="bannerName" column="bannername" type="AnsiString" />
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
    <property name="supplierId" column="supplier" type="Int32" access="field.camelcase-underscore" />
    <property name="status" column="status" type="AnsiString" />
    <property name="attribute1" column="attr1" type="AnsiString" />
    <property name="attribute2" column="attr2" type="AnsiString" />
    <property name="attribute3" column="attr3" type="AnsiString" />
    <property name="attribute4" column="attr4" type="AnsiString" />
    <property name="attribute5" column="attr5" type="AnsiString" />
    <many-to-one name="product" class="Product" column="productid" not-null="true" />
    <join table="inventory" schema="{{schema}}" optional="true">
      <key column="itemid" />
      <property name="quantity" column="qty" type="Int32" access="field.camelcase-underscore" />
    </join>
  </class>
  <class name="Inventory" table="inventory" schema="{{schema}}">
    <id name="itemId" column="itemid" type="AnsiString">
      <generator class="assigned" />
    </id>
    <property name="quantity" column="qty" type="Int32" not-null="true" />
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
  <class name="OrderStatus" table="orderstatus" schema="{{schema}}">
    <composite-id>
      <key-property name="orderId" column="orderid" type="Int32" />
      <key-property name="lineNumber" column="linenum" type="Int32" />
    </composite-id>
    <property name="timestamp" column="`timestamp`" type="Date" not-null="true" />
    <property name="status" column="status" type="AnsiString" not-null="true" />
  </class>
  <class name="Sequence" table="sequence" schema="{{schema}}">
    <id name="name" column="name" type="AnsiString">
      <generator class="assigned" />
    </id>
    <property name="nextId" column="nextid" type="Int32" not-null="true" />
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
            "from Account a "
            + "where a.username = :username "
            + "and exists (select b.favouriteCategoryId from BannerData b where b.favouriteCategoryId = a.favouriteCategoryId)")
            .SetParameter("username", username, NHibernateUtil.String);
    }
}
```

FILE: GetAccountByUsername.hql | HqlQuery
```hql
from Account a
where a.username = :username
and exists (select b.favouriteCategoryId from BannerData b where b.favouriteCategoryId = a.favouriteCategoryId)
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
            "from Account a "
            + "where a.username = :username "
            + "and a.password = :password "
            + "and exists (select b.favouriteCategoryId from BannerData b where b.favouriteCategoryId = a.favouriteCategoryId)")
            .SetParameter("username", username, NHibernateUtil.String)
            .SetParameter("password", password, NHibernateUtil.String);
    }
}
```

FILE: GetAccountByUsernameAndPassword.hql | HqlQuery
```hql
from Account a
where a.username = :username
and a.password = :password
and exists (select b.favouriteCategoryId from BannerData b where b.favouriteCategoryId = a.favouriteCategoryId)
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
            "from Category c where c.categoryId = :categoryId")
            .SetParameter("categoryId", categoryId, NHibernateUtil.String);
    }
}
```

FILE: GetCategory.hql | HqlQuery
```hql
from Category c where c.categoryId = :categoryId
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
            "select i from Item i "
            + "inner join fetch i.product "
            + "where i.product.productId = :productId")
            .SetParameter("productId", productId, NHibernateUtil.String);
    }
}
```

FILE: GetItemListByProduct.hql | HqlQuery
```hql
select i from Item i
inner join fetch i.product
where i.product.productId = :productId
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
            "select i from Item i "
            + "inner join fetch i.product "
            + "where i.itemId = :itemId "
            + "and i.quantity is not null")
            .SetParameter("itemId", itemId, NHibernateUtil.String);
    }
}
```

FILE: GetItem.hql | HqlQuery
```hql
select i from Item i
inner join fetch i.product
where i.itemId = :itemId
and i.quantity is not null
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
            "select v.quantity as value from Inventory v where v.itemId = :itemId")
            .SetParameter("itemId", itemId, NHibernateUtil.String);
    }
}
```

FILE: GetInventoryQuantity.hql | HqlQuery
```hql
select v.quantity as value from Inventory v where v.itemId = :itemId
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
            "from LineItem l where l.orderId = :orderId")
            .SetParameter("orderId", orderId, NHibernateUtil.Int32);
    }
}
```

FILE: GetLineItemsByOrderId.hql | HqlQuery
```hql
from LineItem l where l.orderId = :orderId
```

FILE: GetOrderQuery.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    public static IQuery GetOrder(ISession session, int orderId)
    {
        // One Order per row of orderstatus: the transformer builds a separate instance for every row.
        return session.CreateQuery(
            "select o.billAddress1 as billAddress1, o.billAddress2 as billAddress2, "
            + "o.billCity as billCity, o.billCountry as billCountry, o.billState as billState, "
            + "o.billToFirstName as billToFirstName, o.billToLastName as billToLastName, o.billZip as billZip, "
            + "o.shipAddress1 as shipAddress1, o.shipAddress2 as shipAddress2, "
            + "o.shipCity as shipCity, o.shipCountry as shipCountry, o.shipState as shipState, "
            + "o.shipToFirstName as shipToFirstName, o.shipToLastName as shipToLastName, o.shipZip as shipZip, "
            + "o.cardType as cardType, o.courier as courier, o.creditCard as creditCard, "
            + "o.expiryDate as expiryDate, o.locale as locale, o.orderDate as orderDate, "
            + "o.orderId as orderId, o.totalPrice as totalPrice, o.username as username, s.status as status "
            + "from Order o "
            + "inner join OrderStatus s with s.orderId = o.orderId "
            + "where o.orderId = :orderId")
            .SetParameter("orderId", orderId, NHibernateUtil.Int32)
            .SetResultTransformer(Transformers.AliasToBean<Order>());
    }
}
```

FILE: GetOrder.hql | HqlQuery
```hql
select o.billAddress1 as billAddress1, o.billAddress2 as billAddress2,
o.billCity as billCity, o.billCountry as billCountry, o.billState as billState,
o.billToFirstName as billToFirstName, o.billToLastName as billToLastName, o.billZip as billZip,
o.shipAddress1 as shipAddress1, o.shipAddress2 as shipAddress2,
o.shipCity as shipCity, o.shipCountry as shipCountry, o.shipState as shipState,
o.shipToFirstName as shipToFirstName, o.shipToLastName as shipToLastName, o.shipZip as shipZip,
o.cardType as cardType, o.courier as courier, o.creditCard as creditCard,
o.expiryDate as expiryDate, o.locale as locale, o.orderDate as orderDate,
o.orderId as orderId, o.totalPrice as totalPrice, o.username as username, s.status as status
from Order o
inner join OrderStatus s with s.orderId = o.orderId
where o.orderId = :orderId
```

FILE: GetOrdersByUsernameQuery.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    public static IQuery GetOrdersByUsername(ISession session, string username)
    {
        // One Order per row of orderstatus: the transformer builds a separate instance for every row.
        return session.CreateQuery(
            "select o.billAddress1 as billAddress1, o.billAddress2 as billAddress2, "
            + "o.billCity as billCity, o.billCountry as billCountry, o.billState as billState, "
            + "o.billToFirstName as billToFirstName, o.billToLastName as billToLastName, o.billZip as billZip, "
            + "o.shipAddress1 as shipAddress1, o.shipAddress2 as shipAddress2, "
            + "o.shipCity as shipCity, o.shipCountry as shipCountry, o.shipState as shipState, "
            + "o.shipToFirstName as shipToFirstName, o.shipToLastName as shipToLastName, o.shipZip as shipZip, "
            + "o.cardType as cardType, o.courier as courier, o.creditCard as creditCard, "
            + "o.expiryDate as expiryDate, o.locale as locale, o.orderDate as orderDate, "
            + "o.orderId as orderId, o.totalPrice as totalPrice, o.username as username, s.status as status "
            + "from Order o "
            + "inner join OrderStatus s with s.orderId = o.orderId "
            + "where o.username = :username "
            + "order by o.orderDate")
            .SetParameter("username", username, NHibernateUtil.String)
            .SetResultTransformer(Transformers.AliasToBean<Order>());
    }
}
```

FILE: GetOrdersByUsername.hql | HqlQuery
```hql
select o.billAddress1 as billAddress1, o.billAddress2 as billAddress2,
o.billCity as billCity, o.billCountry as billCountry, o.billState as billState,
o.billToFirstName as billToFirstName, o.billToLastName as billToLastName, o.billZip as billZip,
o.shipAddress1 as shipAddress1, o.shipAddress2 as shipAddress2,
o.shipCity as shipCity, o.shipCountry as shipCountry, o.shipState as shipState,
o.shipToFirstName as shipToFirstName, o.shipToLastName as shipToLastName, o.shipZip as shipZip,
o.cardType as cardType, o.courier as courier, o.creditCard as creditCard,
o.expiryDate as expiryDate, o.locale as locale, o.orderDate as orderDate,
o.orderId as orderId, o.totalPrice as totalPrice, o.username as username, s.status as status
from Order o
inner join OrderStatus s with s.orderId = o.orderId
where o.username = :username
order by o.orderDate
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
            "from Product p where p.productId = :productId")
            .SetParameter("productId", productId, NHibernateUtil.String);
    }
}
```

FILE: GetProduct.hql | HqlQuery
```hql
from Product p where p.productId = :productId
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
            "from Product p where p.categoryId = :categoryId")
            .SetParameter("categoryId", categoryId, NHibernateUtil.String);
    }
}
```

FILE: GetProductListByCategory.hql | HqlQuery
```hql
from Product p where p.categoryId = :categoryId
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
            "from Product p where lower(p.name) like :keywords")
            .SetParameter("keywords", keywords, NHibernateUtil.String);
    }
}
```

FILE: SearchProductList.hql | HqlQuery
```hql
from Product p where lower(p.name) like :keywords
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
            "from Sequence s where s.name = :name")
            .SetParameter("name", name, NHibernateUtil.String);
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface (Claude Agent SDK / Claude Code) supplied a system prompt with environment details: working directory, platform, shell, operating system version, current date, model name, and notes on output speed and on handling downloaded files. None of it was used for the translation.",
    "The interface supplied the user's e-mail address as automatic context. It was not used."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of NHibernate alone.",
    "The namespace is the Java package of the domain classes, org.mybatis.jpetstore.domain, and the property names keep the camelCase spelling of the Java bean properties.",
    "Account is mapped with signon as its root table and with inner joins to account and profile, because the source returns SIGNON.USERNAME as username. The filter on ACCOUNT.USERID becomes a filter on SIGNON.USERNAME, which the source joins to it by equality.",
    "Account.bannerName is a read-only formula over bannerdata. The inner join to bannerdata, which drops accounts without a banner row, is written as an exists condition over the added entity BannerData.",
    "Account.password is mapped because a query filters on it, so it is loaded with the entity, while the source queries leave it null. It is not among the fields read.",
    "profile.mylistopt and profile.banneropt are nullable integers read into boolean properties: null and 0 give false, any other number gives true, as I understand MyBatis with the Microsoft JDBC driver to behave. They are mapped through private nullable integer fields.",
    "Item.supplierId is 0 where the column is null, because MyBatis leaves a primitive int at its default. It is mapped through a private nullable field.",
    "Item.quantity comes from an optional join to inventory. GetItem requires it to be not null, which equals the inner join of the source because inventory.qty is not nullable. GetItemListByProduct also loads the quantity, which the source leaves at 0; it is not among the fields read there.",
    "The entities BannerData, Inventory and OrderStatus were added because the source queries read those tables and the input has no class for them. The table supplier is read by no query and has no class in the input, so it is not mapped.",
    "orderstatus can hold several rows for one order, and the source returns one Order per status row. GetOrder and GetOrdersByUsername therefore select the fields by alias and build one Order instance per row with the AliasToBean result transformer; these instances are not attached to the session. Order.status is not mapped. The HQL files of these two queries do not show the transformer, which is set in the C# method.",
    "GetOrdersByUsername orders by orderDate alone, like the source; the order of rows with the same date is undefined in both.",
    "String parameters are bound as NHibernateUtil.String (nvarchar), assuming the source used the default of the Microsoft JDBC driver, which sends strings as Unicode; this keeps the comparison and LIKE rules of the source. The varchar columns themselves are mapped as AnsiString.",
    "The setters that call trim() in Java (Category.categoryId, Product.productId, Item.itemId) trim spaces, tabs, carriage returns and line feeds here; the other control characters that Java also trims are not handled.",
    "The constructor LineItem(int, CartItem) and the methods Order.initOrder(Account, Cart) and Order.addLineItem(CartItem) are left out because the classes Cart and CartItem are not part of the input. LineItem.item and Order.lineItems are kept as unmapped properties because no source query fills them, and LineItem.total is calculated when it is read.",
    "getSequence is not in the list of called queries but is part of the input, so it is translated too; its parameter is the name used in the statement (#{name}) instead of a whole Sequence object.",
    "The insert and update methods declared in the mapper interfaces have no statement in the XML files, so there was nothing to translate for them. The MyBatis cache elements are left out because the caller configures no second-level cache."
  ]
}
```