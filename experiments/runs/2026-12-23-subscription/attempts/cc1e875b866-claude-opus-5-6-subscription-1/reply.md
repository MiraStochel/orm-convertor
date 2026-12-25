FILE: Account.cs | CSharpEntity
```csharp
// Copyright 2010-2026 the original author or authors. Licensed under the Apache License, Version 2.0. Modified: translated to NHibernate.
namespace org.mybatis.jpetstore.domain;

public class Account
{
    // Mapped to the table account.
    public virtual string username { get; set; } = null!;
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

    // Not mapped here: they come from signon, profile and bannerdata and are filled by the queries.
    public virtual string? password { get; set; }
    public virtual string? favouriteCategoryId { get; set; }
    public virtual string? languagePreference { get; set; }
    public virtual bool listOption { get; set; }
    public virtual bool bannerOption { get; set; }
    public virtual string? bannerName { get; set; }
}
```

FILE: Signon.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Signon
{
    public virtual string username { get; set; } = null!;
    public virtual string password { get; set; } = null!;
}
```

FILE: Profile.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Profile
{
    public virtual string username { get; set; } = null!;
    public virtual string languagePreference { get; set; } = null!;
    public virtual string? favouriteCategoryId { get; set; }
    public virtual bool? listOption { get; set; }
    public virtual bool? bannerOption { get; set; }
}
```

FILE: BannerData.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class BannerData
{
    public virtual string favouriteCategoryId { get; set; } = null!;
    public virtual string? bannerName { get; set; }
}
```

FILE: Category.cs | CSharpEntity
```csharp
// Copyright 2010-2026 the original author or authors. Licensed under the Apache License, Version 2.0. Modified: translated to NHibernate.
namespace org.mybatis.jpetstore.domain;

public class Category
{
    // The characters java.lang.String.trim() removes: U+0000 to U+0020.
    private static readonly char[] TrimmedChars = Enumerable.Range(0, 33).Select(i => (char)i).ToArray();

    private string _categoryId = null!;

    public virtual string categoryId
    {
        get => _categoryId;
        set => _categoryId = value.Trim(TrimmedChars);
    }

    public virtual string? name { get; set; }
    public virtual string? description { get; set; }

    public override string ToString() => categoryId;
}
```

FILE: Product.cs | CSharpEntity
```csharp
// Copyright 2010-2026 the original author or authors. Licensed under the Apache License, Version 2.0. Modified: translated to NHibernate.
namespace org.mybatis.jpetstore.domain;

public class Product
{
    // The characters java.lang.String.trim() removes: U+0000 to U+0020.
    private static readonly char[] TrimmedChars = Enumerable.Range(0, 33).Select(i => (char)i).ToArray();

    private string _productId = null!;

    public virtual string productId
    {
        get => _productId;
        set => _productId = value.Trim(TrimmedChars);
    }

    public virtual string categoryId { get; set; } = null!;
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }

    public override string? ToString() => name;
}
```

FILE: Item.cs | CSharpEntity
```csharp
// Copyright 2010-2026 the original author or authors. Licensed under the Apache License, Version 2.0. Modified: translated to NHibernate.
namespace org.mybatis.jpetstore.domain;

public class Item
{
    // The characters java.lang.String.trim() removes: U+0000 to U+0020.
    private static readonly char[] TrimmedChars = Enumerable.Range(0, 33).Select(i => (char)i).ToArray();

    private string _itemId = null!;

    public virtual string itemId
    {
        get => _itemId;
        set => _itemId = value.Trim(TrimmedChars);
    }

    public virtual decimal? listPrice { get; set; }
    public virtual decimal? unitCost { get; set; }

    // The column is nullable; as in the source, NULL is read as 0.
    public virtual int supplierId { get; set; }

    public virtual string? status { get; set; }
    public virtual string? attribute1 { get; set; }
    public virtual string? attribute2 { get; set; }
    public virtual string? attribute3 { get; set; }
    public virtual string? attribute4 { get; set; }
    public virtual string? attribute5 { get; set; }
    public virtual Product product { get; set; } = null!;

    // Not mapped here: it comes from inventory and is filled by GetItem.
    public virtual int quantity { get; set; }

    public override string ToString() => "(" + itemId + "-" + product.productId + ")";
}
```

FILE: Inventory.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Inventory
{
    public virtual string itemId { get; set; } = null!;
    public virtual int quantity { get; set; }
}
```

FILE: Supplier.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Supplier
{
    public virtual int supplierId { get; set; }
    public virtual string? name { get; set; }
    public virtual string status { get; set; } = null!;
    public virtual string? address1 { get; set; }
    public virtual string? address2 { get; set; }
    public virtual string? city { get; set; }
    public virtual string? state { get; set; }
    public virtual string? zip { get; set; }
    public virtual string? phone { get; set; }
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
// Copyright 2010-2026 the original author or authors. Licensed under the Apache License, Version 2.0. Modified: translated to NHibernate.
namespace org.mybatis.jpetstore.domain;

public class LineItem
{
    public virtual int orderId { get; set; }
    public virtual int lineNumber { get; set; }
    public virtual int quantity { get; set; }
    public virtual string itemId { get; set; } = null!;
    public virtual decimal unitPrice { get; set; }

    // Not mapped: no query of the source fills it.
    public virtual Item? item { get; set; }

    // Not mapped: computed from the item and the quantity.
    public virtual decimal? total => item?.listPrice * quantity;

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        return obj is LineItem other && orderId == other.orderId && lineNumber == other.lineNumber;
    }

    public override int GetHashCode() => HashCode.Combine(orderId, lineNumber);
}
```

FILE: Order.cs | CSharpEntity
```csharp
// Copyright 2010-2026 the original author or authors. Licensed under the Apache License, Version 2.0. Modified: translated to NHibernate.
using System.Globalization;

namespace org.mybatis.jpetstore.domain;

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

    // Not mapped here: it comes from orderstatus and is filled by the queries.
    public virtual string? status { get; set; }

    // Not mapped: no query of the source fills it.
    public virtual IList<LineItem> lineItems { get; set; } = new List<LineItem>();

    // Not mapped: computed from the order date.
    public virtual string formattedOrderDate =>
        orderDate.ToString("yyyy'/'MM'/'dd HH':'mm':'ss", CultureInfo.InvariantCulture);

    public virtual void addLineItem(LineItem lineItem)
    {
        lineItems.Add(lineItem);
    }
}
```

FILE: OrderStatus.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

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

        return obj is OrderStatus other && orderId == other.orderId && lineNumber == other.lineNumber;
    }

    public override int GetHashCode() => HashCode.Combine(orderId, lineNumber);
}
```

FILE: Sequence.cs | CSharpEntity
```csharp
// Copyright 2010-2026 the original author or authors. Licensed under the Apache License, Version 2.0. Modified: translated to NHibernate.
namespace org.mybatis.jpetstore.domain;

public class Sequence
{
    public Sequence()
    {
    }

    public Sequence(string name, int nextId)
    {
        this.name = name;
        this.nextId = nextId;
    }

    public virtual string name { get; set; } = null!;
    public virtual int nextId { get; set; }
}
```

FILE: JPetStore.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<!-- Copyright 2010-2026 the original author or authors. Licensed under the Apache License, Version 2.0. Modified: translated to NHibernate. -->
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">

  <class name="Account" table="account" schema="{{schema}}">
    <id name="username" column="userid">
      <generator class="assigned" />
    </id>
    <property name="email" column="email" not-null="true" />
    <property name="firstName" column="firstname" not-null="true" />
    <property name="lastName" column="lastname" not-null="true" />
    <property name="status" column="status" />
    <property name="address1" column="addr1" not-null="true" />
    <property name="address2" column="addr2" />
    <property name="city" column="city" not-null="true" />
    <property name="state" column="state" not-null="true" />
    <property name="zip" column="zip" not-null="true" />
    <property name="country" column="country" not-null="true" />
    <property name="phone" column="phone" not-null="true" />
  </class>

  <class name="Signon" table="signon" schema="{{schema}}">
    <id name="username" column="username">
      <generator class="assigned" />
    </id>
    <property name="password" column="password" not-null="true" />
  </class>

  <class name="Profile" table="profile" schema="{{schema}}">
    <id name="username" column="userid">
      <generator class="assigned" />
    </id>
    <property name="languagePreference" column="langpref" not-null="true" />
    <property name="favouriteCategoryId" column="favcategory" />
    <property name="listOption" column="mylistopt" type="Boolean" />
    <property name="bannerOption" column="banneropt" type="Boolean" />
  </class>

  <class name="BannerData" table="bannerdata" schema="{{schema}}">
    <id name="favouriteCategoryId" column="favcategory">
      <generator class="assigned" />
    </id>
    <property name="bannerName" column="bannername" />
  </class>

  <class name="Category" table="category" schema="{{schema}}">
    <id name="categoryId" column="catid">
      <generator class="assigned" />
    </id>
    <property name="name" column="name" />
    <property name="description" column="descn" />
  </class>

  <class name="Product" table="product" schema="{{schema}}">
    <id name="productId" column="productid">
      <generator class="assigned" />
    </id>
    <property name="categoryId" column="category" not-null="true" />
    <property name="name" column="name" />
    <property name="description" column="descn" />
  </class>

  <class name="Item" table="item" schema="{{schema}}">
    <id name="itemId" column="itemid">
      <generator class="assigned" />
    </id>
    <property name="listPrice" column="listprice" />
    <property name="unitCost" column="unitcost" />
    <property name="supplierId" column="supplier" />
    <property name="status" column="status" />
    <property name="attribute1" column="attr1" />
    <property name="attribute2" column="attr2" />
    <property name="attribute3" column="attr3" />
    <property name="attribute4" column="attr4" />
    <property name="attribute5" column="attr5" />
    <many-to-one name="product" class="Product" column="productid" not-null="true" />
  </class>

  <class name="Inventory" table="inventory" schema="{{schema}}">
    <id name="itemId" column="itemid">
      <generator class="assigned" />
    </id>
    <property name="quantity" column="qty" not-null="true" />
  </class>

  <class name="Supplier" table="supplier" schema="{{schema}}">
    <id name="supplierId" column="suppid">
      <generator class="assigned" />
    </id>
    <property name="name" column="name" />
    <property name="status" column="status" not-null="true" />
    <property name="address1" column="addr1" />
    <property name="address2" column="addr2" />
    <property name="city" column="city" />
    <property name="state" column="state" />
    <property name="zip" column="zip" />
    <property name="phone" column="phone" />
  </class>

  <class name="LineItem" table="lineitem" schema="{{schema}}">
    <composite-id>
      <key-property name="orderId" column="orderid" />
      <key-property name="lineNumber" column="linenum" />
    </composite-id>
    <property name="itemId" column="itemid" not-null="true" />
    <property name="quantity" column="quantity" not-null="true" />
    <property name="unitPrice" column="unitprice" not-null="true" />
  </class>

  <class name="Order" table="orders" schema="{{schema}}">
    <id name="orderId" column="orderid">
      <generator class="assigned" />
    </id>
    <property name="username" column="userid" not-null="true" />
    <property name="orderDate" column="orderdate" type="Date" not-null="true" />
    <property name="shipAddress1" column="shipaddr1" not-null="true" />
    <property name="shipAddress2" column="shipaddr2" />
    <property name="shipCity" column="shipcity" not-null="true" />
    <property name="shipState" column="shipstate" not-null="true" />
    <property name="shipZip" column="shipzip" not-null="true" />
    <property name="shipCountry" column="shipcountry" not-null="true" />
    <property name="billAddress1" column="billaddr1" not-null="true" />
    <property name="billAddress2" column="billaddr2" />
    <property name="billCity" column="billcity" not-null="true" />
    <property name="billState" column="billstate" not-null="true" />
    <property name="billZip" column="billzip" not-null="true" />
    <property name="billCountry" column="billcountry" not-null="true" />
    <property name="courier" column="courier" not-null="true" />
    <property name="totalPrice" column="totalprice" not-null="true" />
    <property name="billToFirstName" column="billtofirstname" not-null="true" />
    <property name="billToLastName" column="billtolastname" not-null="true" />
    <property name="shipToFirstName" column="shiptofirstname" not-null="true" />
    <property name="shipToLastName" column="shiptolastname" not-null="true" />
    <property name="creditCard" column="creditcard" not-null="true" />
    <property name="expiryDate" column="exprdate" not-null="true" />
    <property name="cardType" column="cardtype" not-null="true" />
    <property name="locale" column="locale" not-null="true" />
  </class>

  <class name="OrderStatus" table="orderstatus" schema="{{schema}}">
    <composite-id>
      <key-property name="orderId" column="orderid" />
      <key-property name="lineNumber" column="linenum" />
    </composite-id>
    <property name="timestamp" column="`timestamp`" type="Date" not-null="true" />
    <property name="status" column="status" not-null="true" />
  </class>

  <class name="Sequence" table="`sequence`" schema="{{schema}}">
    <id name="name" column="name">
      <generator class="assigned" />
    </id>
    <property name="nextId" column="nextid" not-null="true" />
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
    private const string Hql = """
        select
          s.username as username,
          a.email as email,
          a.firstName as firstName,
          a.lastName as lastName,
          a.status as status,
          a.address1 as address1,
          a.address2 as address2,
          a.city as city,
          a.state as state,
          a.zip as zip,
          a.country as country,
          a.phone as phone,
          p.languagePreference as languagePreference,
          p.favouriteCategoryId as favouriteCategoryId,
          p.listOption as listOption,
          p.bannerOption as bannerOption,
          b.bannerName as bannerName
        from Account a, Signon s, Profile p, BannerData b
        where s.username = a.username
          and p.username = a.username
          and p.favouriteCategoryId = b.favouriteCategoryId
          and a.username = :username
        """;

    public static IQuery GetAccountByUsername(ISession session, string username)
    {
        return session.CreateQuery(Hql)
            .SetString("username", username)
            .SetResultTransformer(Transformers.AliasToBean<Account>());
    }
}
```

FILE: GetAccountByUsername.hql | HqlQuery
```sql
select
  s.username as username,
  a.email as email,
  a.firstName as firstName,
  a.lastName as lastName,
  a.status as status,
  a.address1 as address1,
  a.address2 as address2,
  a.city as city,
  a.state as state,
  a.zip as zip,
  a.country as country,
  a.phone as phone,
  p.languagePreference as languagePreference,
  p.favouriteCategoryId as favouriteCategoryId,
  p.listOption as listOption,
  p.bannerOption as bannerOption,
  b.bannerName as bannerName
from Account a, Signon s, Profile p, BannerData b
where s.username = a.username
  and p.username = a.username
  and p.favouriteCategoryId = b.favouriteCategoryId
  and a.username = :username
```

FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    private const string Hql = """
        select
          s.username as username,
          a.email as email,
          a.firstName as firstName,
          a.lastName as lastName,
          a.status as status,
          a.address1 as address1,
          a.address2 as address2,
          a.city as city,
          a.state as state,
          a.zip as zip,
          a.country as country,
          a.phone as phone,
          p.languagePreference as languagePreference,
          p.favouriteCategoryId as favouriteCategoryId,
          p.listOption as listOption,
          p.bannerOption as bannerOption,
          b.bannerName as bannerName
        from Account a, Signon s, Profile p, BannerData b
        where s.username = a.username
          and p.username = a.username
          and p.favouriteCategoryId = b.favouriteCategoryId
          and a.username = :username
          and s.password = :password
        """;

    public static IQuery GetAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        return session.CreateQuery(Hql)
            .SetString("username", username)
            .SetString("password", password)
            .SetResultTransformer(Transformers.AliasToBean<Account>());
    }
}
```

FILE: GetAccountByUsernameAndPassword.hql | HqlQuery
```sql
select
  s.username as username,
  a.email as email,
  a.firstName as firstName,
  a.lastName as lastName,
  a.status as status,
  a.address1 as address1,
  a.address2 as address2,
  a.city as city,
  a.state as state,
  a.zip as zip,
  a.country as country,
  a.phone as phone,
  p.languagePreference as languagePreference,
  p.favouriteCategoryId as favouriteCategoryId,
  p.listOption as listOption,
  p.bannerOption as bannerOption,
  b.bannerName as bannerName
from Account a, Signon s, Profile p, BannerData b
where s.username = a.username
  and p.username = a.username
  and p.favouriteCategoryId = b.favouriteCategoryId
  and a.username = :username
  and s.password = :password
```

FILE: GetCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    private const string Hql = """
        select c
        from Category c
        where c.categoryId = :categoryId
        """;

    public static IQuery GetCategory(ISession session, string categoryId)
    {
        return session.CreateQuery(Hql)
            .SetString("categoryId", categoryId);
    }
}
```

FILE: GetCategory.hql | HqlQuery
```sql
select c
from Category c
where c.categoryId = :categoryId
```

FILE: GetCategoryList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryListQuery
{
    private const string Hql = """
        select c
        from Category c
        """;

    public static IQuery GetCategoryList(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: GetCategoryList.hql | HqlQuery
```sql
select c
from Category c
```

FILE: GetItemListByProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    private const string Hql = """
        select i
        from Item i
        inner join fetch i.product p
        where i.product.productId = :productId
        """;

    public static IQuery GetItemListByProduct(ISession session, string productId)
    {
        return session.CreateQuery(Hql)
            .SetString("productId", productId);
    }
}
```

FILE: GetItemListByProduct.hql | HqlQuery
```sql
select i
from Item i
inner join fetch i.product p
where i.product.productId = :productId
```

FILE: GetItem.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    private const string Hql = """
        select
          i.itemId as itemId,
          i.listPrice as listPrice,
          i.unitCost as unitCost,
          i.supplierId as supplierId,
          p as product,
          i.status as status,
          i.attribute1 as attribute1,
          i.attribute2 as attribute2,
          i.attribute3 as attribute3,
          i.attribute4 as attribute4,
          i.attribute5 as attribute5,
          v.quantity as quantity
        from Item i
        inner join i.product p, Inventory v
        where v.itemId = i.itemId
          and i.itemId = :itemId
        """;

    public static IQuery GetItem(ISession session, string itemId)
    {
        return session.CreateQuery(Hql)
            .SetString("itemId", itemId)
            .SetResultTransformer(Transformers.AliasToBean<Item>());
    }
}
```

FILE: GetItem.hql | HqlQuery
```sql
select
  i.itemId as itemId,
  i.listPrice as listPrice,
  i.unitCost as unitCost,
  i.supplierId as supplierId,
  p as product,
  i.status as status,
  i.attribute1 as attribute1,
  i.attribute2 as attribute2,
  i.attribute3 as attribute3,
  i.attribute4 as attribute4,
  i.attribute5 as attribute5,
  v.quantity as quantity
from Item i
inner join i.product p, Inventory v
where v.itemId = i.itemId
  and i.itemId = :itemId
```

FILE: GetInventoryQuantity.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    private const string Hql = """
        select v.quantity as value
        from Inventory v
        where v.itemId = :itemId
        """;

    public static IQuery GetInventoryQuantity(ISession session, string itemId)
    {
        return session.CreateQuery(Hql)
            .SetString("itemId", itemId);
    }
}
```

FILE: GetInventoryQuantity.hql | HqlQuery
```sql
select v.quantity as value
from Inventory v
where v.itemId = :itemId
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
    private const string Hql = """
        select li
        from LineItem li
        where li.orderId = :orderId
        """;

    public static IQuery GetLineItemsByOrderId(ISession session, int orderId)
    {
        return session.CreateQuery(Hql)
            .SetInt32("orderId", orderId);
    }
}
```

FILE: GetLineItemsByOrderId.hql | HqlQuery
```sql
select li
from LineItem li
where li.orderId = :orderId
```

FILE: GetOrder.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    private const string Hql = """
        select
          o.billAddress1 as billAddress1,
          o.billAddress2 as billAddress2,
          o.billCity as billCity,
          o.billCountry as billCountry,
          o.billState as billState,
          o.billToFirstName as billToFirstName,
          o.billToLastName as billToLastName,
          o.billZip as billZip,
          o.shipAddress1 as shipAddress1,
          o.shipAddress2 as shipAddress2,
          o.shipCity as shipCity,
          o.shipCountry as shipCountry,
          o.shipState as shipState,
          o.shipToFirstName as shipToFirstName,
          o.shipToLastName as shipToLastName,
          o.shipZip as shipZip,
          o.cardType as cardType,
          o.courier as courier,
          o.creditCard as creditCard,
          o.expiryDate as expiryDate,
          o.locale as locale,
          o.orderDate as orderDate,
          o.orderId as orderId,
          o.totalPrice as totalPrice,
          o.username as username,
          s.status as status
        from Order o, OrderStatus s
        where s.orderId = o.orderId
          and o.orderId = :orderId
        """;

    public static IQuery GetOrder(ISession session, int orderId)
    {
        return session.CreateQuery(Hql)
            .SetInt32("orderId", orderId)
            .SetResultTransformer(Transformers.AliasToBean<Order>());
    }
}
```

FILE: GetOrder.hql | HqlQuery
```sql
select
  o.billAddress1 as billAddress1,
  o.billAddress2 as billAddress2,
  o.billCity as billCity,
  o.billCountry as billCountry,
  o.billState as billState,
  o.billToFirstName as billToFirstName,
  o.billToLastName as billToLastName,
  o.billZip as billZip,
  o.shipAddress1 as shipAddress1,
  o.shipAddress2 as shipAddress2,
  o.shipCity as shipCity,
  o.shipCountry as shipCountry,
  o.shipState as shipState,
  o.shipToFirstName as shipToFirstName,
  o.shipToLastName as shipToLastName,
  o.shipZip as shipZip,
  o.cardType as cardType,
  o.courier as courier,
  o.creditCard as creditCard,
  o.expiryDate as expiryDate,
  o.locale as locale,
  o.orderDate as orderDate,
  o.orderId as orderId,
  o.totalPrice as totalPrice,
  o.username as username,
  s.status as status
from Order o, OrderStatus s
where s.orderId = o.orderId
  and o.orderId = :orderId
```

FILE: GetOrdersByUsername.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    private const string Hql = """
        select
          o.billAddress1 as billAddress1,
          o.billAddress2 as billAddress2,
          o.billCity as billCity,
          o.billCountry as billCountry,
          o.billState as billState,
          o.billToFirstName as billToFirstName,
          o.billToLastName as billToLastName,
          o.billZip as billZip,
          o.shipAddress1 as shipAddress1,
          o.shipAddress2 as shipAddress2,
          o.shipCity as shipCity,
          o.shipCountry as shipCountry,
          o.shipState as shipState,
          o.shipToFirstName as shipToFirstName,
          o.shipToLastName as shipToLastName,
          o.shipZip as shipZip,
          o.cardType as cardType,
          o.courier as courier,
          o.creditCard as creditCard,
          o.expiryDate as expiryDate,
          o.locale as locale,
          o.orderDate as orderDate,
          o.orderId as orderId,
          o.totalPrice as totalPrice,
          o.username as username,
          s.status as status
        from Order o, OrderStatus s
        where s.orderId = o.orderId
          and o.username = :username
        order by o.orderDate
        """;

    public static IQuery GetOrdersByUsername(ISession session, string username)
    {
        return session.CreateQuery(Hql)
            .SetString("username", username)
            .SetResultTransformer(Transformers.AliasToBean<Order>());
    }
}
```

FILE: GetOrdersByUsername.hql | HqlQuery
```sql
select
  o.billAddress1 as billAddress1,
  o.billAddress2 as billAddress2,
  o.billCity as billCity,
  o.billCountry as billCountry,
  o.billState as billState,
  o.billToFirstName as billToFirstName,
  o.billToLastName as billToLastName,
  o.billZip as billZip,
  o.shipAddress1 as shipAddress1,
  o.shipAddress2 as shipAddress2,
  o.shipCity as shipCity,
  o.shipCountry as shipCountry,
  o.shipState as shipState,
  o.shipToFirstName as shipToFirstName,
  o.shipToLastName as shipToLastName,
  o.shipZip as shipZip,
  o.cardType as cardType,
  o.courier as courier,
  o.creditCard as creditCard,
  o.expiryDate as expiryDate,
  o.locale as locale,
  o.orderDate as orderDate,
  o.orderId as orderId,
  o.totalPrice as totalPrice,
  o.username as username,
  s.status as status
from Order o, OrderStatus s
where s.orderId = o.orderId
  and o.username = :username
order by o.orderDate
```

FILE: GetProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
    private const string Hql = """
        select p
        from Product p
        where p.productId = :productId
        """;

    public static IQuery GetProduct(ISession session, string productId)
    {
        return session.CreateQuery(Hql)
            .SetString("productId", productId);
    }
}
```

FILE: GetProduct.hql | HqlQuery
```sql
select p
from Product p
where p.productId = :productId
```

FILE: GetProductListByCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
    private const string Hql = """
        select p
        from Product p
        where p.categoryId = :categoryId
        """;

    public static IQuery GetProductListByCategory(ISession session, string categoryId)
    {
        return session.CreateQuery(Hql)
            .SetString("categoryId", categoryId);
    }
}
```

FILE: GetProductListByCategory.hql | HqlQuery
```sql
select p
from Product p
where p.categoryId = :categoryId
```

FILE: SearchProductList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
    private const string Hql = """
        select p
        from Product p
        where lower(p.name) like :keywords
        """;

    public static IQuery SearchProductList(ISession session, string keywords)
    {
        return session.CreateQuery(Hql)
            .SetString("keywords", keywords);
    }
}
```

FILE: SearchProductList.hql | HqlQuery
```sql
select p
from Product p
where lower(p.name) like :keywords
```

FILE: GetSequence.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    private const string Hql = """
        select s
        from Sequence s
        where s.name = :name
        """;

    public static IQuery GetSequence(ISession session, string name)
    {
        return session.CreateQuery(Hql)
            .SetString("name", name);
    }
}
```

FILE: GetSequence.hql | HqlQuery
```sql
select s
from Sequence s
where s.name = :name
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's email address as an automatic context note; it was ignored and not used in the translation.",
    "The interface supplied a system prompt with environment details (working directory, operating system, shell, current date, model name) and general instructions, including one about time estimates; only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of NHibernate and MyBatis alone.",
    "Property names keep the exact camelCase spelling of the Java properties (username, categoryId, ...), and the namespace is the input's org.mybatis.jpetstore.domain. Method names use the PascalCase spelling given in the task.",
    "GetAccountByUsername, GetAccountByUsernameAndPassword, GetItem, GetOrder and GetOrdersByUsername join several tables into one object. They are HQL projections turned into instances of Account, Item and Order by Transformers.AliasToBean, so each row is a separate, unmanaged object, as in MyBatis. In particular, an order with several orderstatus rows yields one Order per status; a managed entity would repeat the first status because of the session's identity map.",
    "For that reason Account.password, favouriteCategoryId, languagePreference, listOption, bannerOption, bannerName, Item.quantity and Order.status are properties of the classes but are not mapped on them; the columns are mapped on the helper entities Signon, Profile, BannerData, Inventory and OrderStatus, which the input does not have as classes.",
    "Account.username is mapped to account.userid as identifier, while the two account queries return signon.username, as the source does.",
    "Item.supplierId stays a non-nullable int and Account.listOption and Account.bannerOption stay bool: a NULL column is read as 0 or false, which is what MyBatis leaves in the primitive Java fields. The int columns mylistopt and banneropt are read as Boolean, nonzero being true.",
    "The Java setters of Category.categoryId, Product.productId and Item.itemId trim their value and MyBatis calls them; the C# setters remove the same characters (U+0000 to U+0020).",
    "String parameters are sent as nvarchar, assuming the source ran with the default of the Microsoft JDBC driver (sendStringParametersAsUnicode=true).",
    "SearchProductList passes the keywords unchanged as the LIKE pattern; the caller supplies the wildcards and the lower case, as in the source.",
    "GetOrdersByUsername orders by orderDate only, as the source does; the order of rows with the same date is undefined in both versions, and no tie-breaker was added.",
    "GetItem fills Item.product with the Product entity of the joined row; its productId is read from product.productid instead of item.productid, which the join makes equal under the collation.",
    "GetInventoryQuantity selects a single value, so NHibernate returns each row as that value itself and not as a one-element array.",
    "getSequence is not in the list of called queries but is part of the input, so it was translated too; its parameter object is replaced by the one value the SQL uses, name.",
    "The table supplier is used by no query of the input; the class Supplier was added because the task says the translation maps the listed tables.",
    "Order.lineItems and LineItem.item are not mapped because no query of the source fills them. LineItem.total is computed on access instead of being stored by the setters.",
    "The constructor LineItem(int, CartItem) and the methods Order.initOrder and Order.addLineItem(CartItem) were left out because Cart and CartItem are not part of the input. getFormattedOrderDate became the read-only property formattedOrderDate.",
    "The insert and update methods of the mapper interfaces have no SQL in the input XML and were not translated.",
    "The MyBatis <cache /> elements were not translated: they do not change the rows, and the caller configures no second-level cache."
  ]
}
```