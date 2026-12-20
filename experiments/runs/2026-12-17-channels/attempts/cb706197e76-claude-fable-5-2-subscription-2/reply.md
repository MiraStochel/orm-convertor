FILE: Account.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class Account. Mapped to the table account; the properties that the queries read from
/// signon, profile and bannerdata are not mapped here and are filled by the account queries.
/// </summary>
public class Account
{
    /// <summary>The username (account.userid).</summary>
    public virtual string? username { get; set; }

    /// <summary>The password (signon.password); no query selects it.</summary>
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

    /// <summary>The favourite category id (profile.favcategory).</summary>
    public virtual string? favouriteCategoryId { get; set; }

    /// <summary>The language preference (profile.langpref).</summary>
    public virtual string? languagePreference { get; set; }

    /// <summary>The list option (profile.mylistopt, non-zero is true).</summary>
    public virtual bool? listOption { get; set; }

    /// <summary>The banner option (profile.banneropt, non-zero is true).</summary>
    public virtual bool? bannerOption { get; set; }

    /// <summary>The banner name (bannerdata.bannername).</summary>
    public virtual string? bannerName { get; set; }
}
```

FILE: Category.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class Category. Mapped to the table category.
/// </summary>
public class Category
{
    public virtual string? categoryId { get; set; }

    public virtual string? name { get; set; }

    public virtual string? description { get; set; }

    public override string? ToString()
    {
        return categoryId;
    }
}
```

FILE: Item.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class Item. Mapped to the table item; quantity is not mapped (it is inventory.qty and
/// only the query getItem fills it).
/// </summary>
public class Item
{
    public virtual string? itemId { get; set; }

    public virtual decimal? listPrice { get; set; }

    public virtual decimal? unitCost { get; set; }

    /// <summary>The supplier id (item.supplier, a nullable column).</summary>
    public virtual int? supplierId { get; set; }

    public virtual string? status { get; set; }

    public virtual string? attribute1 { get; set; }

    public virtual string? attribute2 { get; set; }

    public virtual string? attribute3 { get; set; }

    public virtual string? attribute4 { get; set; }

    public virtual string? attribute5 { get; set; }

    /// <summary>The product (item.productid).</summary>
    public virtual Product? product { get; set; }

    /// <summary>The quantity (inventory.qty); not mapped.</summary>
    public virtual int quantity { get; set; }

    public override string ToString()
    {
        return "(" + itemId + "-" + product?.productId + ")";
    }
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class LineItem. Mapped to the table lineitem, whose key is (orderid, linenum).
/// </summary>
public class LineItem
{
    private int _quantity;
    private Item? _item;
    private decimal? _total;

    public virtual int orderId { get; set; }

    public virtual int lineNumber { get; set; }

    public virtual int quantity
    {
        get { return _quantity; }
        set
        {
            _quantity = value;
            calculateTotal();
        }
    }

    public virtual string? itemId { get; set; }

    public virtual decimal? unitPrice { get; set; }

    /// <summary>The item; not mapped, no query fills it.</summary>
    public virtual Item? item
    {
        get { return _item; }
        set
        {
            _item = value;
            calculateTotal();
        }
    }

    /// <summary>The total; not mapped, calculated from the item and the quantity.</summary>
    public virtual decimal? total
    {
        get { return _total; }
    }

    private void calculateTotal()
    {
        _total = _item?.listPrice * _quantity;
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

        return orderId == other.orderId && lineNumber == other.lineNumber;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(orderId, lineNumber);
    }
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System.Globalization;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class Order. Mapped to the table orders; status (orderstatus.status) and lineItems are
/// not mapped here, the order queries fill status.
/// </summary>
public class Order
{
    public virtual int orderId { get; set; }

    /// <summary>The username (orders.userid).</summary>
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

    /// <summary>The status (orderstatus.status); not mapped.</summary>
    public virtual string? status { get; set; }

    /// <summary>The line items; not mapped, no query fills them.</summary>
    public virtual IList<LineItem> lineItems { get; set; } = new List<LineItem>();

    public virtual void addLineItem(LineItem lineItem)
    {
        lineItems.Add(lineItem);
    }

    public virtual string getFormattedOrderDate()
    {
        return orderDate!.Value.ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture);
    }
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class Product. Mapped to the table product.
/// </summary>
public class Product
{
    public virtual string? productId { get; set; }

    /// <summary>The category id (product.category).</summary>
    public virtual string? categoryId { get; set; }

    public virtual string? name { get; set; }

    public virtual string? description { get; set; }

    public override string? ToString()
    {
        return name;
    }
}
```

FILE: Sequence.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class Sequence. Mapped to the table sequence.
/// </summary>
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

FILE: Signon.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

/// <summary>
/// Maps the table signon, which the account queries join. Not a class of the input.
/// </summary>
public class Signon
{
    public virtual string? username { get; set; }

    public virtual string? password { get; set; }
}
```

FILE: Profile.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

/// <summary>
/// Maps the table profile, which the account queries join. Not a class of the input.
/// </summary>
public class Profile
{
    /// <summary>The username (profile.userid).</summary>
    public virtual string? username { get; set; }

    /// <summary>The language preference (profile.langpref).</summary>
    public virtual string? languagePreference { get; set; }

    /// <summary>The favourite category id (profile.favcategory).</summary>
    public virtual string? favouriteCategoryId { get; set; }

    /// <summary>The list option as the column stores it (profile.mylistopt).</summary>
    public virtual int? listOption { get; set; }

    /// <summary>The banner option as the column stores it (profile.banneropt).</summary>
    public virtual int? bannerOption { get; set; }
}
```

FILE: BannerData.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

/// <summary>
/// Maps the table bannerdata, which the account queries join. Not a class of the input.
/// </summary>
public class BannerData
{
    /// <summary>The favourite category id (bannerdata.favcategory).</summary>
    public virtual string? favouriteCategoryId { get; set; }

    /// <summary>The banner name (bannerdata.bannername).</summary>
    public virtual string? bannerName { get; set; }
}
```

FILE: OrderStatus.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

/// <summary>
/// Maps the table orderstatus, whose key is (orderid, linenum) and which the order queries
/// join. Not a class of the input.
/// </summary>
public class OrderStatus
{
    public virtual int orderId { get; set; }

    public virtual int lineNumber { get; set; }

    public virtual DateTime? timestamp { get; set; }

    public virtual string? status { get; set; }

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

        return orderId == other.orderId && lineNumber == other.lineNumber;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(orderId, lineNumber);
    }
}
```

FILE: Inventory.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

/// <summary>
/// Maps the table inventory, which getItem joins and getInventoryQuantity reads. Not a class
/// of the input.
/// </summary>
public class Inventory
{
    public virtual string? itemId { get; set; }

    /// <summary>The quantity (inventory.qty).</summary>
    public virtual int quantity { get; set; }
}
```

FILE: Supplier.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

/// <summary>
/// Maps the table supplier. No query of the input reads it. Not a class of the input.
/// </summary>
public class Supplier
{
    /// <summary>The supplier id (supplier.suppid).</summary>
    public virtual int supplierId { get; set; }

    public virtual string? name { get; set; }

    public virtual string? status { get; set; }

    public virtual string? address1 { get; set; }

    public virtual string? address2 { get; set; }

    public virtual string? city { get; set; }

    public virtual string? state { get; set; }

    public virtual string? zip { get; set; }

    public virtual string? phone { get; set; }
}
```

FILE: JPetStore.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2"
                   namespace="org.mybatis.jpetstore.domain"
                   schema="{{schema}}">

  <class name="Supplier" table="supplier" schema="{{schema}}">
    <id name="supplierId" column="suppid" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="name" column="name" type="AnsiString" length="80"/>
    <property name="status" column="status" type="AnsiString" length="2" not-null="true"/>
    <property name="address1" column="addr1" type="AnsiString" length="80"/>
    <property name="address2" column="addr2" type="AnsiString" length="80"/>
    <property name="city" column="city" type="AnsiString" length="80"/>
    <property name="state" column="state" type="AnsiString" length="80"/>
    <property name="zip" column="zip" type="AnsiString" length="5"/>
    <property name="phone" column="phone" type="AnsiString" length="80"/>
  </class>

  <class name="Signon" table="signon" schema="{{schema}}">
    <id name="username" column="username" type="AnsiString" length="25">
      <generator class="assigned"/>
    </id>
    <property name="password" column="password" type="AnsiString" length="25" not-null="true"/>
  </class>

  <!-- Account: password, favouriteCategoryId, languagePreference, listOption, bannerOption and
       bannerName belong to signon, profile and bannerdata and are not mapped on this class. -->
  <class name="Account" table="account" schema="{{schema}}">
    <id name="username" column="userid" type="AnsiString" length="80">
      <generator class="assigned"/>
    </id>
    <property name="email" column="email" type="AnsiString" length="80" not-null="true"/>
    <property name="firstName" column="firstname" type="AnsiString" length="80" not-null="true"/>
    <property name="lastName" column="lastname" type="AnsiString" length="80" not-null="true"/>
    <property name="status" column="status" type="AnsiString" length="2"/>
    <property name="address1" column="addr1" type="AnsiString" length="80" not-null="true"/>
    <property name="address2" column="addr2" type="AnsiString" length="40"/>
    <property name="city" column="city" type="AnsiString" length="80" not-null="true"/>
    <property name="state" column="state" type="AnsiString" length="80" not-null="true"/>
    <property name="zip" column="zip" type="AnsiString" length="20" not-null="true"/>
    <property name="country" column="country" type="AnsiString" length="20" not-null="true"/>
    <property name="phone" column="phone" type="AnsiString" length="80" not-null="true"/>
  </class>

  <class name="Profile" table="profile" schema="{{schema}}">
    <id name="username" column="userid" type="AnsiString" length="80">
      <generator class="assigned"/>
    </id>
    <property name="languagePreference" column="langpref" type="AnsiString" length="80" not-null="true"/>
    <property name="favouriteCategoryId" column="favcategory" type="AnsiString" length="30"/>
    <property name="listOption" column="mylistopt" type="Int32"/>
    <property name="bannerOption" column="banneropt" type="Int32"/>
  </class>

  <class name="BannerData" table="bannerdata" schema="{{schema}}">
    <id name="favouriteCategoryId" column="favcategory" type="AnsiString" length="80">
      <generator class="assigned"/>
    </id>
    <property name="bannerName" column="bannername" type="AnsiString" length="255"/>
  </class>

  <!-- Order: status belongs to orderstatus and is not mapped on this class; lineItems is not mapped. -->
  <class name="Order" table="orders" schema="{{schema}}">
    <id name="orderId" column="orderid" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="username" column="userid" type="AnsiString" length="80" not-null="true"/>
    <property name="orderDate" column="orderdate" type="Date" not-null="true"/>
    <property name="shipAddress1" column="shipaddr1" type="AnsiString" length="80" not-null="true"/>
    <property name="shipAddress2" column="shipaddr2" type="AnsiString" length="80"/>
    <property name="shipCity" column="shipcity" type="AnsiString" length="80" not-null="true"/>
    <property name="shipState" column="shipstate" type="AnsiString" length="80" not-null="true"/>
    <property name="shipZip" column="shipzip" type="AnsiString" length="20" not-null="true"/>
    <property name="shipCountry" column="shipcountry" type="AnsiString" length="20" not-null="true"/>
    <property name="billAddress1" column="billaddr1" type="AnsiString" length="80" not-null="true"/>
    <property name="billAddress2" column="billaddr2" type="AnsiString" length="80"/>
    <property name="billCity" column="billcity" type="AnsiString" length="80" not-null="true"/>
    <property name="billState" column="billstate" type="AnsiString" length="80" not-null="true"/>
    <property name="billZip" column="billzip" type="AnsiString" length="20" not-null="true"/>
    <property name="billCountry" column="billcountry" type="AnsiString" length="20" not-null="true"/>
    <property name="courier" column="courier" type="AnsiString" length="80" not-null="true"/>
    <property name="totalPrice" column="totalprice" type="Decimal" precision="10" scale="2" not-null="true"/>
    <property name="billToFirstName" column="billtofirstname" type="AnsiString" length="80" not-null="true"/>
    <property name="billToLastName" column="billtolastname" type="AnsiString" length="80" not-null="true"/>
    <property name="shipToFirstName" column="shiptofirstname" type="AnsiString" length="80" not-null="true"/>
    <property name="shipToLastName" column="shiptolastname" type="AnsiString" length="80" not-null="true"/>
    <property name="creditCard" column="creditcard" type="AnsiString" length="80" not-null="true"/>
    <property name="expiryDate" column="exprdate" type="AnsiString" length="7" not-null="true"/>
    <property name="cardType" column="cardtype" type="AnsiString" length="80" not-null="true"/>
    <property name="locale" column="locale" type="AnsiString" length="80" not-null="true"/>
  </class>

  <class name="OrderStatus" table="orderstatus" schema="{{schema}}">
    <composite-id>
      <key-property name="orderId" column="orderid" type="Int32"/>
      <key-property name="lineNumber" column="linenum" type="Int32"/>
    </composite-id>
    <property name="timestamp" column="`timestamp`" type="Date" not-null="true"/>
    <property name="status" column="status" type="AnsiString" length="2" not-null="true"/>
  </class>

  <!-- LineItem: item and total are not mapped. -->
  <class name="LineItem" table="lineitem" schema="{{schema}}">
    <composite-id>
      <key-property name="orderId" column="orderid" type="Int32"/>
      <key-property name="lineNumber" column="linenum" type="Int32"/>
    </composite-id>
    <property name="itemId" column="itemid" type="AnsiString" length="10" not-null="true"/>
    <property name="quantity" column="quantity" type="Int32" not-null="true"/>
    <property name="unitPrice" column="unitprice" type="Decimal" precision="10" scale="2" not-null="true"/>
  </class>

  <class name="Category" table="category" schema="{{schema}}">
    <id name="categoryId" column="catid" type="AnsiString" length="10">
      <generator class="assigned"/>
    </id>
    <property name="name" column="name" type="AnsiString" length="80"/>
    <property name="description" column="descn" type="AnsiString" length="255"/>
  </class>

  <class name="Product" table="product" schema="{{schema}}">
    <id name="productId" column="productid" type="AnsiString" length="10">
      <generator class="assigned"/>
    </id>
    <property name="categoryId" column="category" type="AnsiString" length="10" not-null="true"/>
    <property name="name" column="name" type="AnsiString" length="80"/>
    <property name="description" column="descn" type="AnsiString" length="255"/>
  </class>

  <!-- Item: quantity belongs to inventory and is not mapped on this class. -->
  <class name="Item" table="item" schema="{{schema}}">
    <id name="itemId" column="itemid" type="AnsiString" length="10">
      <generator class="assigned"/>
    </id>
    <many-to-one name="product" class="Product" column="productid" not-null="true" foreign-key="fk_item_1"/>
    <property name="listPrice" column="listprice" type="Decimal" precision="10" scale="2"/>
    <property name="unitCost" column="unitcost" type="Decimal" precision="10" scale="2"/>
    <property name="supplierId" column="supplier" type="Int32"/>
    <property name="status" column="status" type="AnsiString" length="2"/>
    <property name="attribute1" column="attr1" type="AnsiString" length="80"/>
    <property name="attribute2" column="attr2" type="AnsiString" length="80"/>
    <property name="attribute3" column="attr3" type="AnsiString" length="80"/>
    <property name="attribute4" column="attr4" type="AnsiString" length="80"/>
    <property name="attribute5" column="attr5" type="AnsiString" length="80"/>
  </class>

  <class name="Inventory" table="inventory" schema="{{schema}}">
    <id name="itemId" column="itemid" type="AnsiString" length="10">
      <generator class="assigned"/>
    </id>
    <property name="quantity" column="qty" type="Int32" not-null="true"/>
  </class>

  <class name="Sequence" table="sequence" schema="{{schema}}">
    <id name="name" column="name" type="AnsiString" length="30">
      <generator class="assigned"/>
    </id>
    <property name="nextId" column="nextid" type="Int32" not-null="true"/>
  </class>

</hibernate-mapping>
```

FILE: getAccountByUsername.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameQuery
{
    public static IQuery getAccountByUsername(ISession session, string username)
    {
        const string hql = """
            select s.username as username,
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
                   cast(p.listOption as boolean) as listOption,
                   cast(p.bannerOption as boolean) as bannerOption,
                   b.bannerName as bannerName
            from Account a, Signon s, Profile p, BannerData b
            where s.username = a.username
              and p.username = a.username
              and p.favouriteCategoryId = b.favouriteCategoryId
              and a.username = :username
            """;

        return session.CreateQuery(hql)
            .SetString("username", username)
            .SetResultTransformer(Transformers.AliasToBean<Account>());
    }
}
```

FILE: getAccountByUsername.hql | HqlQuery
```
select s.username as username,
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
       cast(p.listOption as boolean) as listOption,
       cast(p.bannerOption as boolean) as bannerOption,
       b.bannerName as bannerName
from Account a, Signon s, Profile p, BannerData b
where s.username = a.username
  and p.username = a.username
  and p.favouriteCategoryId = b.favouriteCategoryId
  and a.username = :username
```

FILE: getAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static IQuery getAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        const string hql = """
            select s.username as username,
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
                   cast(p.listOption as boolean) as listOption,
                   cast(p.bannerOption as boolean) as bannerOption,
                   b.bannerName as bannerName
            from Account a, Signon s, Profile p, BannerData b
            where s.username = a.username
              and p.username = a.username
              and p.favouriteCategoryId = b.favouriteCategoryId
              and a.username = :username
              and s.password = :password
            """;

        return session.CreateQuery(hql)
            .SetString("username", username)
            .SetString("password", password)
            .SetResultTransformer(Transformers.AliasToBean<Account>());
    }
}
```

FILE: getAccountByUsernameAndPassword.hql | HqlQuery
```
select s.username as username,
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
       cast(p.listOption as boolean) as listOption,
       cast(p.bannerOption as boolean) as bannerOption,
       b.bannerName as bannerName
from Account a, Signon s, Profile p, BannerData b
where s.username = a.username
  and p.username = a.username
  and p.favouriteCategoryId = b.favouriteCategoryId
  and a.username = :username
  and s.password = :password
```

FILE: getCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    public static IQuery getCategory(ISession session, string categoryId)
    {
        const string hql = """
            select c
            from Category c
            where c.categoryId = :categoryId
            """;

        return session.CreateQuery(hql)
            .SetString("categoryId", categoryId);
    }
}
```

FILE: getCategory.hql | HqlQuery
```
select c
from Category c
where c.categoryId = :categoryId
```

FILE: getCategoryList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryListQuery
{
    public static IQuery getCategoryList(ISession session)
    {
        const string hql = """
            select c
            from Category c
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: getCategoryList.hql | HqlQuery
```
select c
from Category c
```

FILE: getItemListByProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    public static IQuery getItemListByProduct(ISession session, string productId)
    {
        const string hql = """
            select i
            from Item i
              inner join fetch i.product
            where i.product.productId = :productId
            """;

        return session.CreateQuery(hql)
            .SetString("productId", productId);
    }
}
```

FILE: getItemListByProduct.hql | HqlQuery
```
select i
from Item i
  inner join fetch i.product
where i.product.productId = :productId
```

FILE: getItem.cs | CSharpQuery
```csharp
using System.Collections;
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    public static IQuery getItem(ISession session, string itemId)
    {
        const string hql = """
            select i, v.quantity
            from Item i
              inner join fetch i.product,
              Inventory v
            where i.itemId = v.itemId
              and i.itemId = :itemId
            """;

        return session.CreateQuery(hql)
            .SetString("itemId", itemId)
            .SetResultTransformer(new QuantityIntoItem());
    }

    /// <summary>
    /// Turns each row (Item, inventory.qty) into the Item with its quantity set, as the source
    /// statement returns it.
    /// </summary>
    private sealed class QuantityIntoItem : IResultTransformer
    {
        public object TransformTuple(object[] tuple, string[] aliases)
        {
            var item = (Item)tuple[0];
            item.quantity = Convert.ToInt32(tuple[1]);
            return item;
        }

        public IList TransformList(IList collection)
        {
            return collection;
        }

        public override bool Equals(object? obj)
        {
            return obj is QuantityIntoItem;
        }

        public override int GetHashCode()
        {
            return typeof(QuantityIntoItem).GetHashCode();
        }
    }
}
```

FILE: getItem.hql | HqlQuery
```
select i, v.quantity
from Item i
  inner join fetch i.product,
  Inventory v
where i.itemId = v.itemId
  and i.itemId = :itemId
```

FILE: getInventoryQuantity.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    public static IQuery getInventoryQuantity(ISession session, string itemId)
    {
        const string hql = """
            select v.quantity as value
            from Inventory v
            where v.itemId = :itemId
            """;

        return session.CreateQuery(hql)
            .SetString("itemId", itemId);
    }
}
```

FILE: getInventoryQuantity.hql | HqlQuery
```
select v.quantity as value
from Inventory v
where v.itemId = :itemId
```

FILE: getLineItemsByOrderId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
    public static IQuery getLineItemsByOrderId(ISession session, int orderId)
    {
        const string hql = """
            select l
            from LineItem l
            where l.orderId = :orderId
            """;

        return session.CreateQuery(hql)
            .SetInt32("orderId", orderId);
    }
}
```

FILE: getLineItemsByOrderId.hql | HqlQuery
```
select l
from LineItem l
where l.orderId = :orderId
```

FILE: getOrder.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    public static IQuery getOrder(ISession session, int orderId)
    {
        const string hql = """
            select o.billAddress1 as billAddress1,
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
            where o.orderId = s.orderId
              and o.orderId = :orderId
            """;

        return session.CreateQuery(hql)
            .SetInt32("orderId", orderId)
            .SetResultTransformer(Transformers.AliasToBean<Order>());
    }
}
```

FILE: getOrder.hql | HqlQuery
```
select o.billAddress1 as billAddress1,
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
where o.orderId = s.orderId
  and o.orderId = :orderId
```

FILE: getOrdersByUsername.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    public static IQuery getOrdersByUsername(ISession session, string username)
    {
        const string hql = """
            select o.billAddress1 as billAddress1,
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
            where o.orderId = s.orderId
              and o.username = :username
            order by o.orderDate
            """;

        return session.CreateQuery(hql)
            .SetString("username", username)
            .SetResultTransformer(Transformers.AliasToBean<Order>());
    }
}
```

FILE: getOrdersByUsername.hql | HqlQuery
```
select o.billAddress1 as billAddress1,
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
where o.orderId = s.orderId
  and o.username = :username
order by o.orderDate
```

FILE: getProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
    public static IQuery getProduct(ISession session, string productId)
    {
        const string hql = """
            select p
            from Product p
            where p.productId = :productId
            """;

        return session.CreateQuery(hql)
            .SetString("productId", productId);
    }
}
```

FILE: getProduct.hql | HqlQuery
```
select p
from Product p
where p.productId = :productId
```

FILE: getProductListByCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
    public static IQuery getProductListByCategory(ISession session, string categoryId)
    {
        const string hql = """
            select p
            from Product p
            where p.categoryId = :categoryId
            """;

        return session.CreateQuery(hql)
            .SetString("categoryId", categoryId);
    }
}
```

FILE: getProductListByCategory.hql | HqlQuery
```
select p
from Product p
where p.categoryId = :categoryId
```

FILE: searchProductList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
    public static IQuery searchProductList(ISession session, string keywords)
    {
        const string hql = """
            select p
            from Product p
            where lower(p.name) like :keywords
            """;

        return session.CreateQuery(hql)
            .SetString("keywords", keywords);
    }
}
```

FILE: searchProductList.hql | HqlQuery
```
select p
from Product p
where lower(p.name) like :keywords
```

FILE: getSequence.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    public static IQuery getSequence(ISession session, string name)
    {
        const string hql = """
            select s
            from Sequence s
            where s.name = :name
            """;

        return session.CreateQuery(hql)
            .SetString("name", name);
    }
}
```

FILE: getSequence.hql | HqlQuery
```
select s
from Sequence s
where s.name = :name
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A 'userEmail' context entry that the interface attached automatically to the message; it was ignored and the address is not reproduced here.",
    "The interface's system prompt: an environment description (working directory, platform, shell, OS version, current date, file-handling notes) and the model identity; ignored except for naming the model in this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of NHibernate 5.x and is untested.",
    "The namespace of the entity classes is the Java package of the domain classes, written as it stands (org.mybatis.jpetstore.domain); the query classes are in the same namespace although the mapper interfaces come from org.mybatis.jpetstore.mapper.",
    "Property names, query names and parameter names keep the Java spelling (camelCase). Each query method has the id of its statement; its static class is named <Id>Query in PascalCase, because a C# class cannot share its name with its member.",
    "MyBatis maps result rows, not tables, so one mapped class per table was added for the tables that have no input class: Signon, Profile, BannerData, OrderStatus, Inventory and Supplier. Supplier is mapped although no query reads it. All thirteen tables are mapped with their column types, lengths, nullability and primary keys.",
    "Account, Order and Item keep all their input properties, but the properties that come from another table are not mapped on the class: Account.password, favouriteCategoryId, languagePreference, listOption, bannerOption, bannerName; Order.status and lineItems; Item.quantity; LineItem.item and total.",
    "The account and order queries are HQL projections over the joined entities, turned into Account / Order objects by Transformers.AliasToBean. As with MyBatis resultType, each joined row yields its own unmanaged object (an order with several orderstatus rows comes back once per status row), only the selected columns are set, Account.password stays null and Order.lineItems stays empty.",
    "The comma-separated entities with their conditions in the where clause are the HQL form of the INNER JOIN ... ON of the source and return the same rows.",
    "getItemListByProduct and getItem return managed Item entities with product fetched by an inner join. getItem also selects inventory.qty, and a small result transformer nested in the query class copies it into Item.quantity; getItemListByProduct leaves quantity at 0, as the source does.",
    "getInventoryQuantity returns the scalar int values (alias value), not entities.",
    "NULL stays null: Item.supplierId is int?, and Account.listOption / bannerOption are bool?, where Java has int and boolean and MyBatis would leave 0 / false for a NULL column. The int columns mylistopt and banneropt become booleans by cast(... as boolean), i.e. non-zero is true.",
    "String parameters are bound as Unicode strings (SetString, nvarchar), as the Microsoft JDBC driver sends them by default; the varchar columns are mapped as AnsiString with their lengths.",
    "java.time.LocalDateTime orderDate becomes DateTime? mapped with the NHibernate type Date (the column is date); BigDecimal becomes decimal? mapped as Decimal(10,2); String becomes string?.",
    "The trim() calls in the Java setters of Category.categoryId, Product.productId and Item.itemId are not reproduced, because altering a mapped identifier in its setter can make NHibernate reject the entity at flush; identifiers are returned as stored.",
    "Members that depend on classes not in the input (Cart, CartItem: the LineItem constructor, Order.initOrder, Order.addLineItem(CartItem)) and serialVersionUID are left out; toString, LineItem's total calculation, Order.addLineItem(LineItem), Order.getFormattedOrderDate and the Sequence constructors are kept.",
    "getSequence takes the string parameter name, the name of the placeholder #{name} of the source statement, not the Sequence object of the Java interface.",
    "Statements that return a single object in the mapper interface (getAccountByUsername, getCategory, getItem, getOrder, getProduct, getSequence) return an IQuery like the others; the caller decides between List and UniqueResult.",
    "{{schema}} is written unquoted as the schema attribute of the mapping root and of every class, so it is assumed to be replaced by a regular T-SQL identifier that needs no brackets.",
    "lineitem and orderstatus have composite keys; they are mapped as embedded composite ids, and LineItem and OrderStatus override Equals and GetHashCode over (orderId, lineNumber). The column timestamp is quoted with backticks so the dialect brackets it.",
    "product.category and item.supplier stay plain scalar properties (categoryId, supplierId) as in the input classes; only item.productid is an association (Item.product).",
    "The <cache/> elements of the mappers are not translated, since no configuration (and therefore no second-level cache) may be supplied.",
    "Row order is the database's wherever the source has no ORDER BY; getOrdersByUsername orders by orderdate as the source does."
  ]
}
```