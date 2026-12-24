FILE: Account.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Account
{
    public Account()
    {
    }

    public Account(
        string username,
        string email,
        string firstName,
        string lastName,
        string? status,
        string address1,
        string? address2,
        string city,
        string state,
        string zip,
        string country,
        string phone,
        string languagePreference,
        string? favouriteCategoryId,
        int? listOption,
        int? bannerOption,
        string? bannerName)
    {
        this.username = username;
        this.email = email;
        this.firstName = firstName;
        this.lastName = lastName;
        this.status = status;
        this.address1 = address1;
        this.address2 = address2;
        this.city = city;
        this.state = state;
        this.zip = zip;
        this.country = country;
        this.phone = phone;
        this.languagePreference = languagePreference;
        this.favouriteCategoryId = favouriteCategoryId;
        this.listOption = listOption.HasValue && listOption.Value != 0;
        this.bannerOption = bannerOption.HasValue && bannerOption.Value != 0;
        this.bannerName = bannerName;
    }

    public virtual string username { get; set; } = null!;
    public virtual string? password { get; set; }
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
    public virtual string userId { get; set; } = null!;
    public virtual string languagePreference { get; set; } = null!;
    public virtual string? favouriteCategoryId { get; set; }
    public virtual int? listOption { get; set; }
    public virtual int? bannerOption { get; set; }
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
namespace org.mybatis.jpetstore.domain;

public class Category
{
    private string _categoryId = null!;

    public virtual string categoryId
    {
        get => _categoryId;
        set => _categoryId = value is null ? null! : TrimLikeJava(value);
    }

    public virtual string? name { get; set; }
    public virtual string? description { get; set; }

    public override string? ToString()
    {
        return categoryId;
    }

    private static string TrimLikeJava(string value)
    {
        var start = 0;
        var end = value.Length;
        while (start < end && value[start] <= ' ')
        {
            start++;
        }

        while (start < end && value[end - 1] <= ' ')
        {
            end--;
        }

        return value.Substring(start, end - start);
    }
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Product
{
    private string _productId = null!;

    public virtual string productId
    {
        get => _productId;
        set => _productId = value is null ? null! : TrimLikeJava(value);
    }

    public virtual string categoryId { get; set; } = null!;
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }

    public override string? ToString()
    {
        return name;
    }

    private static string TrimLikeJava(string value)
    {
        var start = 0;
        var end = value.Length;
        while (start < end && value[start] <= ' ')
        {
            start++;
        }

        while (start < end && value[end - 1] <= ' ')
        {
            end--;
        }

        return value.Substring(start, end - start);
    }
}
```

FILE: Item.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Item
{
    private string _itemId = null!;
    private int? _supplierId;

    public Item()
    {
    }

    public Item(
        string itemId,
        decimal? listPrice,
        decimal? unitCost,
        int? supplierId,
        string productId,
        string? productName,
        string? productDescription,
        string productCategoryId,
        string? status,
        string? attribute1,
        string? attribute2,
        string? attribute3,
        string? attribute4,
        string? attribute5)
    {
        this.itemId = itemId;
        this.listPrice = listPrice;
        this.unitCost = unitCost;
        _supplierId = supplierId;
        product = new Product
        {
            productId = productId,
            name = productName,
            description = productDescription,
            categoryId = productCategoryId
        };
        this.status = status;
        this.attribute1 = attribute1;
        this.attribute2 = attribute2;
        this.attribute3 = attribute3;
        this.attribute4 = attribute4;
        this.attribute5 = attribute5;
    }

    public Item(
        string itemId,
        decimal? listPrice,
        decimal? unitCost,
        int? supplierId,
        string productId,
        string? productName,
        string? productDescription,
        string productCategoryId,
        string? status,
        string? attribute1,
        string? attribute2,
        string? attribute3,
        string? attribute4,
        string? attribute5,
        int quantity)
        : this(
            itemId,
            listPrice,
            unitCost,
            supplierId,
            productId,
            productName,
            productDescription,
            productCategoryId,
            status,
            attribute1,
            attribute2,
            attribute3,
            attribute4,
            attribute5)
    {
        this.quantity = quantity;
    }

    public virtual string itemId
    {
        get => _itemId;
        set => _itemId = value is null ? null! : TrimLikeJava(value);
    }

    public virtual decimal? listPrice { get; set; }
    public virtual decimal? unitCost { get; set; }

    public virtual int supplierId
    {
        get => _supplierId ?? 0;
        set => _supplierId = value;
    }

    public virtual string? status { get; set; }
    public virtual string? attribute1 { get; set; }
    public virtual string? attribute2 { get; set; }
    public virtual string? attribute3 { get; set; }
    public virtual string? attribute4 { get; set; }
    public virtual string? attribute5 { get; set; }
    public virtual Product? product { get; set; }
    public virtual int quantity { get; set; }

    public override string ToString()
    {
        return "(" + itemId + "-" + product!.productId + ")";
    }

    private static string TrimLikeJava(string value)
    {
        var start = 0;
        var end = value.Length;
        while (start < end && value[start] <= ' ')
        {
            start++;
        }

        while (start < end && value[end - 1] <= ' ')
        {
            end--;
        }

        return value.Substring(start, end - start);
    }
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

FILE: LineItem.cs | CSharpEntity
```csharp
using System;

namespace org.mybatis.jpetstore.domain;

[Serializable]
public class LineItem
{
    private int _quantity;
    private Item? _item;
    private decimal? _total;

    public LineItem()
    {
    }

    public virtual int orderId { get; set; }
    public virtual int lineNumber { get; set; }

    public virtual int quantity
    {
        get => _quantity;
        set
        {
            _quantity = value;
            calculateTotal();
        }
    }

    public virtual string itemId { get; set; } = null!;
    public virtual decimal unitPrice { get; set; }

    public virtual Item? item
    {
        get => _item;
        set
        {
            _item = value;
            calculateTotal();
        }
    }

    public virtual decimal? total => _total;

    protected virtual void calculateTotal()
    {
        decimal? listPrice = _item?.listPrice;
        _total = listPrice.HasValue ? listPrice.Value * _quantity : (decimal?)null;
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
```

FILE: Order.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;
using System.Globalization;

namespace org.mybatis.jpetstore.domain;

public class Order
{
    public Order()
    {
    }

    public Order(
        string billAddress1,
        string? billAddress2,
        string billCity,
        string billCountry,
        string billState,
        string billToFirstName,
        string billToLastName,
        string billZip,
        string shipAddress1,
        string? shipAddress2,
        string shipCity,
        string shipCountry,
        string shipState,
        string shipToFirstName,
        string shipToLastName,
        string shipZip,
        string cardType,
        string courier,
        string creditCard,
        string expiryDate,
        string locale,
        DateTime orderDate,
        int orderId,
        decimal totalPrice,
        string username,
        string? status)
    {
        this.billAddress1 = billAddress1;
        this.billAddress2 = billAddress2;
        this.billCity = billCity;
        this.billCountry = billCountry;
        this.billState = billState;
        this.billToFirstName = billToFirstName;
        this.billToLastName = billToLastName;
        this.billZip = billZip;
        this.shipAddress1 = shipAddress1;
        this.shipAddress2 = shipAddress2;
        this.shipCity = shipCity;
        this.shipCountry = shipCountry;
        this.shipState = shipState;
        this.shipToFirstName = shipToFirstName;
        this.shipToLastName = shipToLastName;
        this.shipZip = shipZip;
        this.cardType = cardType;
        this.courier = courier;
        this.creditCard = creditCard;
        this.expiryDate = expiryDate;
        this.locale = locale;
        this.orderDate = orderDate;
        this.orderId = orderId;
        this.totalPrice = totalPrice;
        this.username = username;
        this.status = status;
    }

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
    public virtual string? status { get; set; }
    public virtual IList<LineItem> lineItems { get; set; } = new List<LineItem>();

    public virtual void addLineItem(LineItem lineItem)
    {
        lineItems.Add(lineItem);
    }

    public virtual string getFormattedOrderDate()
    {
        return orderDate.ToString("yyyy'/'MM'/'dd HH':'mm':'ss", CultureInfo.InvariantCulture);
    }
}
```

FILE: OrderStatus.cs | CSharpEntity
```csharp
using System;

namespace org.mybatis.jpetstore.domain;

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
```

FILE: Sequence.cs | CSharpEntity
```csharp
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">
  <class name="Account" table="account" schema="{{schema}}">
    <id name="username" column="userid" type="AnsiString">
      <generator class="assigned" />
    </id>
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
  </class>
  <class name="Signon" table="signon" schema="{{schema}}">
    <id name="username" column="username" type="AnsiString">
      <generator class="assigned" />
    </id>
    <property name="password" column="password" type="AnsiString" not-null="true" />
  </class>
  <class name="Profile" table="profile" schema="{{schema}}">
    <id name="userId" column="userid" type="AnsiString">
      <generator class="assigned" />
    </id>
    <property name="languagePreference" column="langpref" type="AnsiString" not-null="true" />
    <property name="favouriteCategoryId" column="favcategory" type="AnsiString" />
    <property name="listOption" column="mylistopt" type="Int32" />
    <property name="bannerOption" column="banneropt" type="Int32" />
  </class>
  <class name="BannerData" table="bannerdata" schema="{{schema}}">
    <id name="favouriteCategoryId" column="favcategory" type="AnsiString">
      <generator class="assigned" />
    </id>
    <property name="bannerName" column="bannername" type="AnsiString" />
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
  <class name="LineItem" table="lineitem" schema="{{schema}}">
    <composite-id>
      <key-property name="orderId" column="orderid" type="Int32" />
      <key-property name="lineNumber" column="linenum" type="Int32" />
    </composite-id>
    <property name="itemId" column="itemid" type="AnsiString" not-null="true" />
    <property name="quantity" column="quantity" type="Int32" not-null="true" />
    <property name="unitPrice" column="unitprice" type="Decimal" not-null="true" />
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
    <many-to-one name="product" class="Product" column="productid" not-null="true" />
    <property name="listPrice" column="listprice" type="Decimal" />
    <property name="unitCost" column="unitcost" type="Decimal" />
    <property name="supplierId" column="supplier" type="Int32" access="field.camelcase-underscore" />
    <property name="status" column="status" type="AnsiString" />
    <property name="attribute1" column="attr1" type="AnsiString" />
    <property name="attribute2" column="attr2" type="AnsiString" />
    <property name="attribute3" column="attr3" type="AnsiString" />
    <property name="attribute4" column="attr4" type="AnsiString" />
    <property name="attribute5" column="attr5" type="AnsiString" />
  </class>
  <class name="Inventory" table="inventory" schema="{{schema}}">
    <id name="itemId" column="itemid" type="AnsiString">
      <generator class="assigned" />
    </id>
    <property name="quantity" column="qty" type="Int32" not-null="true" />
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
                "select new Account(s.username, a.email, a.firstName, a.lastName, a.status, a.address1, a.address2, "
                + "a.city, a.state, a.zip, a.country, a.phone, p.languagePreference, p.favouriteCategoryId, "
                + "p.listOption, p.bannerOption, b.bannerName) "
                + "from Account a "
                + "inner join Signon s with s.username = a.username "
                + "inner join Profile p with p.userId = a.username "
                + "inner join BannerData b with p.favouriteCategoryId = b.favouriteCategoryId "
                + "where a.username = :username")
            .SetString("username", username);
    }
}
```

FILE: GetAccountByUsername.hql | HqlQuery
```hql
select new Account(s.username, a.email, a.firstName, a.lastName, a.status, a.address1, a.address2, a.city, a.state, a.zip, a.country, a.phone, p.languagePreference, p.favouriteCategoryId, p.listOption, p.bannerOption, b.bannerName)
from Account a
inner join Signon s with s.username = a.username
inner join Profile p with p.userId = a.username
inner join BannerData b with p.favouriteCategoryId = b.favouriteCategoryId
where a.username = :username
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
                "select new Account(s.username, a.email, a.firstName, a.lastName, a.status, a.address1, a.address2, "
                + "a.city, a.state, a.zip, a.country, a.phone, p.languagePreference, p.favouriteCategoryId, "
                + "p.listOption, p.bannerOption, b.bannerName) "
                + "from Account a "
                + "inner join Signon s with s.username = a.username "
                + "inner join Profile p with p.userId = a.username "
                + "inner join BannerData b with p.favouriteCategoryId = b.favouriteCategoryId "
                + "where a.username = :username and s.password = :password")
            .SetString("username", username)
            .SetString("password", password);
    }
}
```

FILE: GetAccountByUsernameAndPassword.hql | HqlQuery
```hql
select new Account(s.username, a.email, a.firstName, a.lastName, a.status, a.address1, a.address2, a.city, a.state, a.zip, a.country, a.phone, p.languagePreference, p.favouriteCategoryId, p.listOption, p.bannerOption, b.bannerName)
from Account a
inner join Signon s with s.username = a.username
inner join Profile p with p.userId = a.username
inner join BannerData b with p.favouriteCategoryId = b.favouriteCategoryId
where a.username = :username and s.password = :password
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
            .SetString("categoryId", categoryId);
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
        return session.CreateQuery(
            "from Category c");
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
                "select new Item(i.itemId, i.listPrice, i.unitCost, i.supplierId, i.product.productId, p.name, "
                + "p.description, p.categoryId, i.status, i.attribute1, i.attribute2, i.attribute3, i.attribute4, "
                + "i.attribute5) "
                + "from Item i "
                + "inner join i.product p "
                + "where i.product.productId = :productId")
            .SetString("productId", productId);
    }
}
```

FILE: GetItemListByProduct.hql | HqlQuery
```hql
select new Item(i.itemId, i.listPrice, i.unitCost, i.supplierId, i.product.productId, p.name, p.description, p.categoryId, i.status, i.attribute1, i.attribute2, i.attribute3, i.attribute4, i.attribute5)
from Item i
inner join i.product p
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
                "select new Item(i.itemId, i.listPrice, i.unitCost, i.supplierId, i.product.productId, p.name, "
                + "p.description, p.categoryId, i.status, i.attribute1, i.attribute2, i.attribute3, i.attribute4, "
                + "i.attribute5, v.quantity) "
                + "from Item i "
                + "inner join Inventory v with i.itemId = v.itemId "
                + "inner join i.product p "
                + "where i.itemId = :itemId")
            .SetString("itemId", itemId);
    }
}
```

FILE: GetItem.hql | HqlQuery
```hql
select new Item(i.itemId, i.listPrice, i.unitCost, i.supplierId, i.product.productId, p.name, p.description, p.categoryId, i.status, i.attribute1, i.attribute2, i.attribute3, i.attribute4, i.attribute5, v.quantity)
from Item i
inner join Inventory v with i.itemId = v.itemId
inner join i.product p
where i.itemId = :itemId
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
            .SetString("itemId", itemId);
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
            .SetInt32("orderId", orderId);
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

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    public static IQuery GetOrder(ISession session, int orderId)
    {
        return session.CreateQuery(
                "select new org.mybatis.jpetstore.domain.Order(o.billAddress1, o.billAddress2, o.billCity, "
                + "o.billCountry, o.billState, o.billToFirstName, o.billToLastName, o.billZip, o.shipAddress1, "
                + "o.shipAddress2, o.shipCity, o.shipCountry, o.shipState, o.shipToFirstName, o.shipToLastName, "
                + "o.shipZip, o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale, o.orderDate, o.orderId, "
                + "o.totalPrice, o.username, s.status) "
                + "from Order o "
                + "inner join OrderStatus s with o.orderId = s.orderId "
                + "where o.orderId = :orderId")
            .SetInt32("orderId", orderId);
    }
}
```

FILE: GetOrder.hql | HqlQuery
```hql
select new org.mybatis.jpetstore.domain.Order(o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState, o.billToFirstName, o.billToLastName, o.billZip, o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState, o.shipToFirstName, o.shipToLastName, o.shipZip, o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale, o.orderDate, o.orderId, o.totalPrice, o.username, s.status)
from Order o
inner join OrderStatus s with o.orderId = s.orderId
where o.orderId = :orderId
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
                "select new org.mybatis.jpetstore.domain.Order(o.billAddress1, o.billAddress2, o.billCity, "
                + "o.billCountry, o.billState, o.billToFirstName, o.billToLastName, o.billZip, o.shipAddress1, "
                + "o.shipAddress2, o.shipCity, o.shipCountry, o.shipState, o.shipToFirstName, o.shipToLastName, "
                + "o.shipZip, o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale, o.orderDate, o.orderId, "
                + "o.totalPrice, o.username, s.status) "
                + "from Order o "
                + "inner join OrderStatus s with o.orderId = s.orderId "
                + "where o.username = :username "
                + "order by o.orderDate")
            .SetString("username", username);
    }
}
```

FILE: GetOrdersByUsername.hql | HqlQuery
```hql
select new org.mybatis.jpetstore.domain.Order(o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState, o.billToFirstName, o.billToLastName, o.billZip, o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState, o.shipToFirstName, o.shipToLastName, o.shipZip, o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale, o.orderDate, o.orderId, o.totalPrice, o.username, s.status)
from Order o
inner join OrderStatus s with o.orderId = s.orderId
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
            .SetString("productId", productId);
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
            .SetString("categoryId", categoryId);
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
            .SetString("keywords", keywords);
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
            .SetString("name", name);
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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system-reminder block added by the interface, carrying account context (the user's e-mail address); ignored, and the address is not used or repeated anywhere in the answer.",
    "An environment description added by the interface (working directory, platform, shell, OS version, current date, model name); ignored except for the model name stated in this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of NHibernate 5.7 and is untested.",
    "The namespace of all entity and query classes is the Java package of the domain classes, org.mybatis.jpetstore.domain; the mapper package is not reproduced. Property names keep the camelCase spelling of the Java bean properties, which is also the spelling of the fields the caller reads.",
    "The multi-table queries (GetAccountByUsername, GetAccountByUsernameAndPassword, GetItemListByProduct, GetItem, GetOrder, GetOrdersByUsername) use HQL 'select new' with a constructor of the entity class. Each row is a new, non-session-managed instance of the entity class filled with exactly the columns the source selects, one instance per SQL row, as MyBatis does. This keeps one row per orderstatus row when an order has several, and it leaves unselected properties (password, quantity in GetItemListByProduct) at their defaults. It is assumed the caller accepts such instances as 'whole entities' read by their properties.",
    "The single-table queries (GetCategory, GetCategoryList, GetLineItemsByOrderId, GetProduct, GetProductListByCategory, SearchProductList, GetSequence) return session-managed entities.",
    "The tables signon, profile, bannerdata, orderstatus and inventory have no Java class in the input; the entity classes Signon, Profile, BannerData, OrderStatus and Inventory were added so that HQL can join them. The table supplier is used by no source query and by no Java class and is not mapped.",
    "Account maps only the table account. The properties password, languagePreference, favouriteCategoryId, listOption, bannerOption and bannerName are not mapped; the queries fill them through the constructor. In the same way Order.status, Order.lineItems, Item.quantity, LineItem.item and LineItem.total are not mapped.",
    "username in the account queries is taken from signon.username, as in the source, not from account.userid.",
    "A NULL in a column read into a Java primitive leaves the Java default: item.supplier NULL gives supplierId 0, and profile.mylistopt or banneropt NULL gives false. A non-zero integer gives true, as the JDBC driver's getBoolean does.",
    "The trimming setters Category.setCategoryId, Product.setProductId and Item.setItemId are reproduced with Java's String.trim() semantics (leading and trailing characters up to U+0020 removed); a null value is stored as null instead of throwing.",
    "String parameters are bound with SetString, that is as Unicode nvarchar parameters, which is what the Microsoft JDBC driver sends by default; the varchar columns themselves are mapped as AnsiString.",
    "orders.orderdate (date) is mapped with the NHibernate type Date to a DateTime at midnight, the counterpart of the LocalDateTime at midnight that the source reads.",
    "Item.product is mapped as a many-to-one to Product over item.productid; the 'select new' queries build the nested Product from the selected columns product.productId, name, description and categoryId.",
    "Item.supplierId is mapped with field access on a nullable backing field, so that a NULL supplier can be loaded into the int property.",
    "The composite-key classes LineItem and OrderStatus carry [Serializable] and override Equals and GetHashCode, as the worked example does.",
    "The Order constructor is named in HQL by its full class name (org.mybatis.jpetstore.domain.Order) because 'order' is an HQL keyword; 'from Order o' relies on NHibernate treating the keyword as an identifier in that position.",
    "getSequence is not in the list of called queries but is a select of the input, so it is translated as GetSequence(ISession session, string name); its source parameter is a Sequence object from which only #{name} is read.",
    "The mapper interface methods without a statement in the mapper XML files (the inserts and updates) are not translated.",
    "The members that depend on the classes Cart and CartItem, which are not in the input (Order.initOrder, Order.addLineItem(CartItem), the constructor LineItem(int, CartItem)), are omitted. The serialVersionUID constants are not reproduced."
  ]
}
```