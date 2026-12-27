FILE: Account.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class Account. Mapped to the table ACCOUNT. The properties Password, LanguagePreference,
/// FavouriteCategoryId, ListOption, BannerOption and BannerName come from the tables SIGNON, PROFILE
/// and BANNERDATA; they are not mapped on this class and are filled by the queries, exactly as the
/// source selects fill them.
/// </summary>
public class Account
{
    /// <summary>The username.</summary>
    public virtual string? Username { get; set; }

    /// <summary>The password.</summary>
    public virtual string? Password { get; set; }

    /// <summary>The email.</summary>
    public virtual string? Email { get; set; }

    /// <summary>The first name.</summary>
    public virtual string? FirstName { get; set; }

    /// <summary>The last name.</summary>
    public virtual string? LastName { get; set; }

    /// <summary>The status.</summary>
    public virtual string? Status { get; set; }

    /// <summary>The address1.</summary>
    public virtual string? Address1 { get; set; }

    /// <summary>The address2.</summary>
    public virtual string? Address2 { get; set; }

    /// <summary>The city.</summary>
    public virtual string? City { get; set; }

    /// <summary>The state.</summary>
    public virtual string? State { get; set; }

    /// <summary>The zip.</summary>
    public virtual string? Zip { get; set; }

    /// <summary>The country.</summary>
    public virtual string? Country { get; set; }

    /// <summary>The phone.</summary>
    public virtual string? Phone { get; set; }

    /// <summary>The favourite category id.</summary>
    public virtual string? FavouriteCategoryId { get; set; }

    /// <summary>The language preference.</summary>
    public virtual string? LanguagePreference { get; set; }

    /// <summary>The list option.</summary>
    public virtual bool ListOption { get; set; }

    /// <summary>The banner option.</summary>
    public virtual bool BannerOption { get; set; }

    /// <summary>The banner name.</summary>
    public virtual string? BannerName { get; set; }
}
```

FILE: Category.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class Category. Mapped to the table CATEGORY.
/// </summary>
public class Category
{
    private string? _categoryId;

    /// <summary>The category id. The setter trims the value as the Java setter does.</summary>
    public virtual string? CategoryId
    {
        get => _categoryId;
        set => _categoryId = TrimLikeJava(value);
    }

    /// <summary>The name.</summary>
    public virtual string? Name { get; set; }

    /// <summary>The description.</summary>
    public virtual string? Description { get; set; }

    public override string? ToString()
    {
        return CategoryId;
    }

    private static string? TrimLikeJava(string? value)
    {
        if (value is null)
        {
            return null;
        }

        int start = 0;
        int end = value.Length;
        while (start < end && value[start] <= ' ')
        {
            start++;
        }

        while (end > start && value[end - 1] <= ' ')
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

/// <summary>
/// The Class Item. Mapped to the table ITEM. The property Quantity comes from the table INVENTORY;
/// it is not mapped on this class and is filled by the query GetItem only, as in the source.
/// </summary>
public class Item
{
    private string? _itemId;

    /// <summary>The item id. The setter trims the value as the Java setter does.</summary>
    public virtual string? ItemId
    {
        get => _itemId;
        set => _itemId = TrimLikeJava(value);
    }

    /// <summary>The quantity.</summary>
    public virtual int Quantity { get; set; }

    /// <summary>The product.</summary>
    public virtual Product? Product { get; set; }

    /// <summary>The supplier id.</summary>
    public virtual int SupplierId { get; set; }

    /// <summary>The list price.</summary>
    public virtual decimal? ListPrice { get; set; }

    /// <summary>The unit cost.</summary>
    public virtual decimal? UnitCost { get; set; }

    /// <summary>The status.</summary>
    public virtual string? Status { get; set; }

    /// <summary>The attribute1.</summary>
    public virtual string? Attribute1 { get; set; }

    /// <summary>The attribute2.</summary>
    public virtual string? Attribute2 { get; set; }

    /// <summary>The attribute3.</summary>
    public virtual string? Attribute3 { get; set; }

    /// <summary>The attribute4.</summary>
    public virtual string? Attribute4 { get; set; }

    /// <summary>The attribute5.</summary>
    public virtual string? Attribute5 { get; set; }

    public override string ToString()
    {
        return "(" + ItemId + "-" + Product?.ProductId + ")";
    }

    private static string? TrimLikeJava(string? value)
    {
        if (value is null)
        {
            return null;
        }

        int start = 0;
        int end = value.Length;
        while (start < end && value[start] <= ' ')
        {
            start++;
        }

        while (end > start && value[end - 1] <= ' ')
        {
            end--;
        }

        return value.Substring(start, end - start);
    }
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
using System;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class LineItem. Mapped to the table LINEITEM with the composite key (ORDERID, LINENUM).
/// The properties Item and Total are not mapped, as in the source.
/// </summary>
public class LineItem
{
    private int _quantity;
    private Item? _item;
    private decimal? _total;

    /// <summary>The order id.</summary>
    public virtual int OrderId { get; set; }

    /// <summary>The line number.</summary>
    public virtual int LineNumber { get; set; }

    /// <summary>The item id.</summary>
    public virtual string? ItemId { get; set; }

    /// <summary>The unit price.</summary>
    public virtual decimal? UnitPrice { get; set; }

    /// <summary>The total.</summary>
    public virtual decimal? Total => _total;

    /// <summary>The item.</summary>
    public virtual Item? Item
    {
        get => _item;
        set
        {
            _item = value;
            CalculateTotal();
        }
    }

    /// <summary>The quantity.</summary>
    public virtual int Quantity
    {
        get => _quantity;
        set
        {
            _quantity = value;
            CalculateTotal();
        }
    }

    private void CalculateTotal()
    {
        _total = _item?.ListPrice * _quantity;
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        return obj is LineItem other
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(OrderId, LineNumber);
    }
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;
using System.Globalization;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class Order. Mapped to the table ORDERS. The property Status comes from the table ORDERSTATUS;
/// it is not mapped on this class and is filled by the queries, as in the source. LineItems is not
/// mapped, as in the source.
/// </summary>
public class Order
{
    /// <summary>The order id.</summary>
    public virtual int OrderId { get; set; }

    /// <summary>The username.</summary>
    public virtual string? Username { get; set; }

    /// <summary>The order date.</summary>
    public virtual DateTime? OrderDate { get; set; }

    /// <summary>The ship address1.</summary>
    public virtual string? ShipAddress1 { get; set; }

    /// <summary>The ship address2.</summary>
    public virtual string? ShipAddress2 { get; set; }

    /// <summary>The ship city.</summary>
    public virtual string? ShipCity { get; set; }

    /// <summary>The ship state.</summary>
    public virtual string? ShipState { get; set; }

    /// <summary>The ship zip.</summary>
    public virtual string? ShipZip { get; set; }

    /// <summary>The ship country.</summary>
    public virtual string? ShipCountry { get; set; }

    /// <summary>The bill address1.</summary>
    public virtual string? BillAddress1 { get; set; }

    /// <summary>The bill address2.</summary>
    public virtual string? BillAddress2 { get; set; }

    /// <summary>The bill city.</summary>
    public virtual string? BillCity { get; set; }

    /// <summary>The bill state.</summary>
    public virtual string? BillState { get; set; }

    /// <summary>The bill zip.</summary>
    public virtual string? BillZip { get; set; }

    /// <summary>The bill country.</summary>
    public virtual string? BillCountry { get; set; }

    /// <summary>The courier.</summary>
    public virtual string? Courier { get; set; }

    /// <summary>The total price.</summary>
    public virtual decimal? TotalPrice { get; set; }

    /// <summary>The bill to first name.</summary>
    public virtual string? BillToFirstName { get; set; }

    /// <summary>The bill to last name.</summary>
    public virtual string? BillToLastName { get; set; }

    /// <summary>The ship to first name.</summary>
    public virtual string? ShipToFirstName { get; set; }

    /// <summary>The ship to last name.</summary>
    public virtual string? ShipToLastName { get; set; }

    /// <summary>The credit card.</summary>
    public virtual string? CreditCard { get; set; }

    /// <summary>The expiry date.</summary>
    public virtual string? ExpiryDate { get; set; }

    /// <summary>The card type.</summary>
    public virtual string? CardType { get; set; }

    /// <summary>The locale.</summary>
    public virtual string? Locale { get; set; }

    /// <summary>The status.</summary>
    public virtual string? Status { get; set; }

    /// <summary>The line items.</summary>
    public virtual IList<LineItem> LineItems { get; set; } = new List<LineItem>();

    /// <summary>Add line item.</summary>
    public virtual void AddLineItem(LineItem lineItem)
    {
        LineItems.Add(lineItem);
    }

    /// <summary>The formatted order date.</summary>
    public virtual string? FormattedOrderDate =>
        OrderDate?.ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture);
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class Product. Mapped to the table PRODUCT.
/// </summary>
public class Product
{
    private string? _productId;

    /// <summary>The product id. The setter trims the value as the Java setter does.</summary>
    public virtual string? ProductId
    {
        get => _productId;
        set => _productId = TrimLikeJava(value);
    }

    /// <summary>The category id.</summary>
    public virtual string? CategoryId { get; set; }

    /// <summary>The name.</summary>
    public virtual string? Name { get; set; }

    /// <summary>The description.</summary>
    public virtual string? Description { get; set; }

    public override string? ToString()
    {
        return Name;
    }

    private static string? TrimLikeJava(string? value)
    {
        if (value is null)
        {
            return null;
        }

        int start = 0;
        int end = value.Length;
        while (start < end && value[start] <= ' ')
        {
            start++;
        }

        while (end > start && value[end - 1] <= ' ')
        {
            end--;
        }

        return value.Substring(start, end - start);
    }
}
```

FILE: Sequence.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class Sequence. Mapped to the table SEQUENCE.
/// </summary>
public class Sequence
{
    /// <summary>Instantiates a new sequence.</summary>
    public Sequence()
    {
    }

    /// <summary>Instantiates a new sequence.</summary>
    public Sequence(string? name, int nextId)
    {
        Name = name;
        NextId = nextId;
    }

    /// <summary>The name.</summary>
    public virtual string? Name { get; set; }

    /// <summary>The next id.</summary>
    public virtual int NextId { get; set; }
}
```

FILE: Signon.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The table SIGNON, which the account queries of the source join to ACCOUNT.
/// </summary>
public class Signon
{
    /// <summary>The username (column USERNAME).</summary>
    public virtual string? Username { get; set; }

    /// <summary>The password (column PASSWORD).</summary>
    public virtual string? Password { get; set; }
}
```

FILE: Profile.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The table PROFILE, which the account queries of the source join to ACCOUNT.
/// </summary>
public class Profile
{
    /// <summary>The username (column USERID).</summary>
    public virtual string? Username { get; set; }

    /// <summary>The language preference (column LANGPREF).</summary>
    public virtual string? LanguagePreference { get; set; }

    /// <summary>The favourite category id (column FAVCATEGORY).</summary>
    public virtual string? FavouriteCategoryId { get; set; }

    /// <summary>The list option (column MYLISTOPT).</summary>
    public virtual bool? ListOption { get; set; }

    /// <summary>The banner option (column BANNEROPT).</summary>
    public virtual bool? BannerOption { get; set; }
}
```

FILE: BannerData.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The table BANNERDATA, which the account queries of the source join to PROFILE.
/// </summary>
public class BannerData
{
    /// <summary>The favourite category id (column FAVCATEGORY).</summary>
    public virtual string? FavouriteCategoryId { get; set; }

    /// <summary>The banner name (column BANNERNAME).</summary>
    public virtual string? BannerName { get; set; }
}
```

FILE: Inventory.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The table INVENTORY, read by GetInventoryQuantity and joined to ITEM by GetItem.
/// </summary>
public class Inventory
{
    /// <summary>The item id (column ITEMID).</summary>
    public virtual string? ItemId { get; set; }

    /// <summary>The quantity (column QTY).</summary>
    public virtual int Quantity { get; set; }
}
```

FILE: OrderStatus.cs | CSharpEntity
```csharp
using System;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The table ORDERSTATUS, which the order queries of the source join to ORDERS.
/// </summary>
public class OrderStatus
{
    /// <summary>The order id (column ORDERID).</summary>
    public virtual int OrderId { get; set; }

    /// <summary>The line number (column LINENUM).</summary>
    public virtual int LineNumber { get; set; }

    /// <summary>The status (column STATUS).</summary>
    public virtual string? Status { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        return obj is OrderStatus other
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(OrderId, LineNumber);
    }
}
```

FILE: JPetStore.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">

  <class name="Account" table="ACCOUNT" schema="{{schema}}">
    <id name="Username" column="USERID" type="String">
      <generator class="assigned" />
    </id>
    <property name="Email" column="EMAIL" type="String" />
    <property name="FirstName" column="FIRSTNAME" type="String" />
    <property name="LastName" column="LASTNAME" type="String" />
    <property name="Status" column="STATUS" type="String" />
    <property name="Address1" column="ADDR1" type="String" />
    <property name="Address2" column="ADDR2" type="String" />
    <property name="City" column="CITY" type="String" />
    <property name="State" column="STATE" type="String" />
    <property name="Zip" column="ZIP" type="String" />
    <property name="Country" column="COUNTRY" type="String" />
    <property name="Phone" column="PHONE" type="String" />
  </class>

  <class name="Signon" table="SIGNON" schema="{{schema}}">
    <id name="Username" column="USERNAME" type="String">
      <generator class="assigned" />
    </id>
    <property name="Password" column="PASSWORD" type="String" />
  </class>

  <class name="Profile" table="PROFILE" schema="{{schema}}">
    <id name="Username" column="USERID" type="String">
      <generator class="assigned" />
    </id>
    <property name="LanguagePreference" column="LANGPREF" type="String" />
    <property name="FavouriteCategoryId" column="FAVCATEGORY" type="String" />
    <property name="ListOption" column="MYLISTOPT" type="Boolean" />
    <property name="BannerOption" column="BANNEROPT" type="Boolean" />
  </class>

  <class name="BannerData" table="BANNERDATA" schema="{{schema}}">
    <id name="FavouriteCategoryId" column="FAVCATEGORY" type="String">
      <generator class="assigned" />
    </id>
    <property name="BannerName" column="BANNERNAME" type="String" />
  </class>

  <class name="Category" table="CATEGORY" schema="{{schema}}">
    <id name="CategoryId" column="CATID" type="String">
      <generator class="assigned" />
    </id>
    <property name="Name" column="NAME" type="String" />
    <property name="Description" column="DESCN" type="String" />
  </class>

  <class name="Product" table="PRODUCT" schema="{{schema}}">
    <id name="ProductId" column="PRODUCTID" type="String">
      <generator class="assigned" />
    </id>
    <property name="CategoryId" column="CATEGORY" type="String" />
    <property name="Name" column="NAME" type="String" />
    <property name="Description" column="DESCN" type="String" />
  </class>

  <class name="Item" table="ITEM" schema="{{schema}}">
    <id name="ItemId" column="ITEMID" type="String">
      <generator class="assigned" />
    </id>
    <many-to-one name="Product" class="Product" column="PRODUCTID" />
    <property name="ListPrice" column="LISTPRICE" type="Decimal" />
    <property name="UnitCost" column="UNITCOST" type="Decimal" />
    <property name="SupplierId" column="SUPPLIER" type="Int32" />
    <property name="Status" column="STATUS" type="String" />
    <property name="Attribute1" column="ATTR1" type="String" />
    <property name="Attribute2" column="ATTR2" type="String" />
    <property name="Attribute3" column="ATTR3" type="String" />
    <property name="Attribute4" column="ATTR4" type="String" />
    <property name="Attribute5" column="ATTR5" type="String" />
  </class>

  <class name="Inventory" table="INVENTORY" schema="{{schema}}">
    <id name="ItemId" column="ITEMID" type="String">
      <generator class="assigned" />
    </id>
    <property name="Quantity" column="QTY" type="Int32" />
  </class>

  <class name="LineItem" table="LINEITEM" schema="{{schema}}">
    <composite-id>
      <key-property name="OrderId" column="ORDERID" type="Int32" />
      <key-property name="LineNumber" column="LINENUM" type="Int32" />
    </composite-id>
    <property name="ItemId" column="ITEMID" type="String" />
    <property name="Quantity" column="QUANTITY" type="Int32" />
    <property name="UnitPrice" column="UNITPRICE" type="Decimal" />
  </class>

  <class name="Order" table="ORDERS" schema="{{schema}}">
    <id name="OrderId" column="ORDERID" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Username" column="USERID" type="String" />
    <property name="OrderDate" column="ORDERDATE" type="DateTime" />
    <property name="ShipAddress1" column="SHIPADDR1" type="String" />
    <property name="ShipAddress2" column="SHIPADDR2" type="String" />
    <property name="ShipCity" column="SHIPCITY" type="String" />
    <property name="ShipState" column="SHIPSTATE" type="String" />
    <property name="ShipZip" column="SHIPZIP" type="String" />
    <property name="ShipCountry" column="SHIPCOUNTRY" type="String" />
    <property name="BillAddress1" column="BILLADDR1" type="String" />
    <property name="BillAddress2" column="BILLADDR2" type="String" />
    <property name="BillCity" column="BILLCITY" type="String" />
    <property name="BillState" column="BILLSTATE" type="String" />
    <property name="BillZip" column="BILLZIP" type="String" />
    <property name="BillCountry" column="BILLCOUNTRY" type="String" />
    <property name="Courier" column="COURIER" type="String" />
    <property name="TotalPrice" column="TOTALPRICE" type="Decimal" />
    <property name="BillToFirstName" column="BILLTOFIRSTNAME" type="String" />
    <property name="BillToLastName" column="BILLTOLASTNAME" type="String" />
    <property name="ShipToFirstName" column="SHIPTOFIRSTNAME" type="String" />
    <property name="ShipToLastName" column="SHIPTOLASTNAME" type="String" />
    <property name="CreditCard" column="CREDITCARD" type="String" />
    <property name="ExpiryDate" column="EXPRDATE" type="String" />
    <property name="CardType" column="CARDTYPE" type="String" />
    <property name="Locale" column="LOCALE" type="String" />
  </class>

  <class name="OrderStatus" table="ORDERSTATUS" schema="{{schema}}">
    <composite-id>
      <key-property name="OrderId" column="ORDERID" type="Int32" />
      <key-property name="LineNumber" column="LINENUM" type="Int32" />
    </composite-id>
    <property name="Status" column="STATUS" type="String" />
  </class>

  <class name="Sequence" table="SEQUENCE" schema="{{schema}}">
    <id name="Name" column="NAME" type="String">
      <generator class="assigned" />
    </id>
    <property name="NextId" column="NEXTID" type="Int32" />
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
            s.Username as Username,
            a.Email as Email,
            a.FirstName as FirstName,
            a.LastName as LastName,
            a.Status as Status,
            a.Address1 as Address1,
            a.Address2 as Address2,
            a.City as City,
            a.State as State,
            a.Zip as Zip,
            a.Country as Country,
            a.Phone as Phone,
            p.LanguagePreference as LanguagePreference,
            p.FavouriteCategoryId as FavouriteCategoryId,
            p.ListOption as ListOption,
            p.BannerOption as BannerOption,
            b.BannerName as BannerName
        from Account a, Signon s, Profile p, BannerData b
        where s.Username = a.Username
          and p.Username = a.Username
          and p.FavouriteCategoryId = b.FavouriteCategoryId
          and a.Username = :username
        """;

    public static IQuery GetAccountByUsername(ISession session, string username)
    {
        return session.CreateQuery(Hql)
            .SetParameter("username", username, NHibernateUtil.String)
            .SetResultTransformer(Transformers.AliasToBean<Account>());
    }
}
```

FILE: GetAccountByUsername.hql | HqlQuery
```hql
select
    s.Username as Username,
    a.Email as Email,
    a.FirstName as FirstName,
    a.LastName as LastName,
    a.Status as Status,
    a.Address1 as Address1,
    a.Address2 as Address2,
    a.City as City,
    a.State as State,
    a.Zip as Zip,
    a.Country as Country,
    a.Phone as Phone,
    p.LanguagePreference as LanguagePreference,
    p.FavouriteCategoryId as FavouriteCategoryId,
    p.ListOption as ListOption,
    p.BannerOption as BannerOption,
    b.BannerName as BannerName
from Account a, Signon s, Profile p, BannerData b
where s.Username = a.Username
  and p.Username = a.Username
  and p.FavouriteCategoryId = b.FavouriteCategoryId
  and a.Username = :username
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
            s.Username as Username,
            a.Email as Email,
            a.FirstName as FirstName,
            a.LastName as LastName,
            a.Status as Status,
            a.Address1 as Address1,
            a.Address2 as Address2,
            a.City as City,
            a.State as State,
            a.Zip as Zip,
            a.Country as Country,
            a.Phone as Phone,
            p.LanguagePreference as LanguagePreference,
            p.FavouriteCategoryId as FavouriteCategoryId,
            p.ListOption as ListOption,
            p.BannerOption as BannerOption,
            b.BannerName as BannerName
        from Account a, Signon s, Profile p, BannerData b
        where s.Username = a.Username
          and p.Username = a.Username
          and p.FavouriteCategoryId = b.FavouriteCategoryId
          and a.Username = :username
          and s.Password = :password
        """;

    public static IQuery GetAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        return session.CreateQuery(Hql)
            .SetParameter("username", username, NHibernateUtil.String)
            .SetParameter("password", password, NHibernateUtil.String)
            .SetResultTransformer(Transformers.AliasToBean<Account>());
    }
}
```

FILE: GetAccountByUsernameAndPassword.hql | HqlQuery
```hql
select
    s.Username as Username,
    a.Email as Email,
    a.FirstName as FirstName,
    a.LastName as LastName,
    a.Status as Status,
    a.Address1 as Address1,
    a.Address2 as Address2,
    a.City as City,
    a.State as State,
    a.Zip as Zip,
    a.Country as Country,
    a.Phone as Phone,
    p.LanguagePreference as LanguagePreference,
    p.FavouriteCategoryId as FavouriteCategoryId,
    p.ListOption as ListOption,
    p.BannerOption as BannerOption,
    b.BannerName as BannerName
from Account a, Signon s, Profile p, BannerData b
where s.Username = a.Username
  and p.Username = a.Username
  and p.FavouriteCategoryId = b.FavouriteCategoryId
  and a.Username = :username
  and s.Password = :password
```

FILE: GetCategory.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    private const string Hql = """
        select
            c.CategoryId as CategoryId,
            c.Name as Name,
            c.Description as Description
        from Category c
        where c.CategoryId = :categoryId
        """;

    public static IQuery GetCategory(ISession session, string categoryId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("categoryId", categoryId, NHibernateUtil.String)
            .SetResultTransformer(Transformers.AliasToBean<Category>());
    }
}
```

FILE: GetCategory.hql | HqlQuery
```hql
select
    c.CategoryId as CategoryId,
    c.Name as Name,
    c.Description as Description
from Category c
where c.CategoryId = :categoryId
```

FILE: GetCategoryList.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryListQuery
{
    private const string Hql = """
        select
            c.CategoryId as CategoryId,
            c.Name as Name,
            c.Description as Description
        from Category c
        """;

    public static IQuery GetCategoryList(ISession session)
    {
        return session.CreateQuery(Hql)
            .SetResultTransformer(Transformers.AliasToBean<Category>());
    }
}
```

FILE: GetCategoryList.hql | HqlQuery
```hql
select
    c.CategoryId as CategoryId,
    c.Name as Name,
    c.Description as Description
from Category c
```

FILE: GetItemListByProduct.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    private const string Hql = """
        select
            i.ItemId as ItemId,
            i.ListPrice as ListPrice,
            i.UnitCost as UnitCost,
            i.SupplierId as SupplierId,
            p as Product,
            i.Status as Status,
            i.Attribute1 as Attribute1,
            i.Attribute2 as Attribute2,
            i.Attribute3 as Attribute3,
            i.Attribute4 as Attribute4,
            i.Attribute5 as Attribute5
        from Item i
            inner join i.Product p
        where i.Product.ProductId = :productId
        """;

    public static IQuery GetItemListByProduct(ISession session, string productId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("productId", productId, NHibernateUtil.String)
            .SetResultTransformer(Transformers.AliasToBean<Item>());
    }
}
```

FILE: GetItemListByProduct.hql | HqlQuery
```hql
select
    i.ItemId as ItemId,
    i.ListPrice as ListPrice,
    i.UnitCost as UnitCost,
    i.SupplierId as SupplierId,
    p as Product,
    i.Status as Status,
    i.Attribute1 as Attribute1,
    i.Attribute2 as Attribute2,
    i.Attribute3 as Attribute3,
    i.Attribute4 as Attribute4,
    i.Attribute5 as Attribute5
from Item i
    inner join i.Product p
where i.Product.ProductId = :productId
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
            i.ItemId as ItemId,
            i.ListPrice as ListPrice,
            i.UnitCost as UnitCost,
            i.SupplierId as SupplierId,
            p as Product,
            i.Status as Status,
            i.Attribute1 as Attribute1,
            i.Attribute2 as Attribute2,
            i.Attribute3 as Attribute3,
            i.Attribute4 as Attribute4,
            i.Attribute5 as Attribute5,
            v.Quantity as Quantity
        from Item i
            inner join i.Product p,
            Inventory v
        where i.ItemId = v.ItemId
          and i.ItemId = :itemId
        """;

    public static IQuery GetItem(ISession session, string itemId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("itemId", itemId, NHibernateUtil.String)
            .SetResultTransformer(Transformers.AliasToBean<Item>());
    }
}
```

FILE: GetItem.hql | HqlQuery
```hql
select
    i.ItemId as ItemId,
    i.ListPrice as ListPrice,
    i.UnitCost as UnitCost,
    i.SupplierId as SupplierId,
    p as Product,
    i.Status as Status,
    i.Attribute1 as Attribute1,
    i.Attribute2 as Attribute2,
    i.Attribute3 as Attribute3,
    i.Attribute4 as Attribute4,
    i.Attribute5 as Attribute5,
    v.Quantity as Quantity
from Item i
    inner join i.Product p,
    Inventory v
where i.ItemId = v.ItemId
  and i.ItemId = :itemId
```

FILE: GetInventoryQuantity.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    private const string Hql = """
        select v.Quantity
        from Inventory v
        where v.ItemId = :itemId
        """;

    public static IQuery GetInventoryQuantity(ISession session, string itemId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("itemId", itemId, NHibernateUtil.String);
    }
}
```

FILE: GetInventoryQuantity.hql | HqlQuery
```hql
select v.Quantity
from Inventory v
where v.ItemId = :itemId
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
    private const string Hql = """
        select
            l.OrderId as OrderId,
            l.LineNumber as LineNumber,
            l.ItemId as ItemId,
            l.Quantity as Quantity,
            l.UnitPrice as UnitPrice
        from LineItem l
        where l.OrderId = :orderId
        """;

    public static IQuery GetLineItemsByOrderId(ISession session, int orderId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("orderId", orderId, NHibernateUtil.Int32)
            .SetResultTransformer(Transformers.AliasToBean<LineItem>());
    }
}
```

FILE: GetLineItemsByOrderId.hql | HqlQuery
```hql
select
    l.OrderId as OrderId,
    l.LineNumber as LineNumber,
    l.ItemId as ItemId,
    l.Quantity as Quantity,
    l.UnitPrice as UnitPrice
from LineItem l
where l.OrderId = :orderId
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
            o.BillAddress1 as BillAddress1,
            o.BillAddress2 as BillAddress2,
            o.BillCity as BillCity,
            o.BillCountry as BillCountry,
            o.BillState as BillState,
            o.BillToFirstName as BillToFirstName,
            o.BillToLastName as BillToLastName,
            o.BillZip as BillZip,
            o.ShipAddress1 as ShipAddress1,
            o.ShipAddress2 as ShipAddress2,
            o.ShipCity as ShipCity,
            o.ShipCountry as ShipCountry,
            o.ShipState as ShipState,
            o.ShipToFirstName as ShipToFirstName,
            o.ShipToLastName as ShipToLastName,
            o.ShipZip as ShipZip,
            o.CardType as CardType,
            o.Courier as Courier,
            o.CreditCard as CreditCard,
            o.ExpiryDate as ExpiryDate,
            o.Locale as Locale,
            o.OrderDate as OrderDate,
            o.OrderId as OrderId,
            o.TotalPrice as TotalPrice,
            o.Username as Username,
            s.Status as Status
        from Order o, OrderStatus s
        where o.OrderId = s.OrderId
          and o.OrderId = :orderId
        """;

    public static IQuery GetOrder(ISession session, int orderId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("orderId", orderId, NHibernateUtil.Int32)
            .SetResultTransformer(Transformers.AliasToBean<Order>());
    }
}
```

FILE: GetOrder.hql | HqlQuery
```hql
select
    o.BillAddress1 as BillAddress1,
    o.BillAddress2 as BillAddress2,
    o.BillCity as BillCity,
    o.BillCountry as BillCountry,
    o.BillState as BillState,
    o.BillToFirstName as BillToFirstName,
    o.BillToLastName as BillToLastName,
    o.BillZip as BillZip,
    o.ShipAddress1 as ShipAddress1,
    o.ShipAddress2 as ShipAddress2,
    o.ShipCity as ShipCity,
    o.ShipCountry as ShipCountry,
    o.ShipState as ShipState,
    o.ShipToFirstName as ShipToFirstName,
    o.ShipToLastName as ShipToLastName,
    o.ShipZip as ShipZip,
    o.CardType as CardType,
    o.Courier as Courier,
    o.CreditCard as CreditCard,
    o.ExpiryDate as ExpiryDate,
    o.Locale as Locale,
    o.OrderDate as OrderDate,
    o.OrderId as OrderId,
    o.TotalPrice as TotalPrice,
    o.Username as Username,
    s.Status as Status
from Order o, OrderStatus s
where o.OrderId = s.OrderId
  and o.OrderId = :orderId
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
            o.BillAddress1 as BillAddress1,
            o.BillAddress2 as BillAddress2,
            o.BillCity as BillCity,
            o.BillCountry as BillCountry,
            o.BillState as BillState,
            o.BillToFirstName as BillToFirstName,
            o.BillToLastName as BillToLastName,
            o.BillZip as BillZip,
            o.ShipAddress1 as ShipAddress1,
            o.ShipAddress2 as ShipAddress2,
            o.ShipCity as ShipCity,
            o.ShipCountry as ShipCountry,
            o.ShipState as ShipState,
            o.ShipToFirstName as ShipToFirstName,
            o.ShipToLastName as ShipToLastName,
            o.ShipZip as ShipZip,
            o.CardType as CardType,
            o.Courier as Courier,
            o.CreditCard as CreditCard,
            o.ExpiryDate as ExpiryDate,
            o.Locale as Locale,
            o.OrderDate as OrderDate,
            o.OrderId as OrderId,
            o.TotalPrice as TotalPrice,
            o.Username as Username,
            s.Status as Status
        from Order o, OrderStatus s
        where o.OrderId = s.OrderId
          and o.Username = :username
        order by o.OrderDate
        """;

    public static IQuery GetOrdersByUsername(ISession session, string username)
    {
        return session.CreateQuery(Hql)
            .SetParameter("username", username, NHibernateUtil.String)
            .SetResultTransformer(Transformers.AliasToBean<Order>());
    }
}
```

FILE: GetOrdersByUsername.hql | HqlQuery
```hql
select
    o.BillAddress1 as BillAddress1,
    o.BillAddress2 as BillAddress2,
    o.BillCity as BillCity,
    o.BillCountry as BillCountry,
    o.BillState as BillState,
    o.BillToFirstName as BillToFirstName,
    o.BillToLastName as BillToLastName,
    o.BillZip as BillZip,
    o.ShipAddress1 as ShipAddress1,
    o.ShipAddress2 as ShipAddress2,
    o.ShipCity as ShipCity,
    o.ShipCountry as ShipCountry,
    o.ShipState as ShipState,
    o.ShipToFirstName as ShipToFirstName,
    o.ShipToLastName as ShipToLastName,
    o.ShipZip as ShipZip,
    o.CardType as CardType,
    o.Courier as Courier,
    o.CreditCard as CreditCard,
    o.ExpiryDate as ExpiryDate,
    o.Locale as Locale,
    o.OrderDate as OrderDate,
    o.OrderId as OrderId,
    o.TotalPrice as TotalPrice,
    o.Username as Username,
    s.Status as Status
from Order o, OrderStatus s
where o.OrderId = s.OrderId
  and o.Username = :username
order by o.OrderDate
```

FILE: GetProduct.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
    private const string Hql = """
        select
            p.ProductId as ProductId,
            p.Name as Name,
            p.Description as Description,
            p.CategoryId as CategoryId
        from Product p
        where p.ProductId = :productId
        """;

    public static IQuery GetProduct(ISession session, string productId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("productId", productId, NHibernateUtil.String)
            .SetResultTransformer(Transformers.AliasToBean<Product>());
    }
}
```

FILE: GetProduct.hql | HqlQuery
```hql
select
    p.ProductId as ProductId,
    p.Name as Name,
    p.Description as Description,
    p.CategoryId as CategoryId
from Product p
where p.ProductId = :productId
```

FILE: GetProductListByCategory.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
    private const string Hql = """
        select
            p.ProductId as ProductId,
            p.Name as Name,
            p.Description as Description,
            p.CategoryId as CategoryId
        from Product p
        where p.CategoryId = :categoryId
        """;

    public static IQuery GetProductListByCategory(ISession session, string categoryId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("categoryId", categoryId, NHibernateUtil.String)
            .SetResultTransformer(Transformers.AliasToBean<Product>());
    }
}
```

FILE: GetProductListByCategory.hql | HqlQuery
```hql
select
    p.ProductId as ProductId,
    p.Name as Name,
    p.Description as Description,
    p.CategoryId as CategoryId
from Product p
where p.CategoryId = :categoryId
```

FILE: SearchProductList.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
    private const string Hql = """
        select
            p.ProductId as ProductId,
            p.Name as Name,
            p.Description as Description,
            p.CategoryId as CategoryId
        from Product p
        where lower(p.Name) like :keywords
        """;

    public static IQuery SearchProductList(ISession session, string keywords)
    {
        return session.CreateQuery(Hql)
            .SetParameter("keywords", keywords, NHibernateUtil.String)
            .SetResultTransformer(Transformers.AliasToBean<Product>());
    }
}
```

FILE: SearchProductList.hql | HqlQuery
```hql
select
    p.ProductId as ProductId,
    p.Name as Name,
    p.Description as Description,
    p.CategoryId as CategoryId
from Product p
where lower(p.Name) like :keywords
```

FILE: GetSequence.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    private const string Hql = """
        select
            s.Name as Name,
            s.NextId as NextId
        from Sequence s
        where s.Name = :name
        """;

    public static IQuery GetSequence(ISession session, string name)
    {
        return session.CreateQuery(Hql)
            .SetParameter("name", name, NHibernateUtil.String)
            .SetResultTransformer(Transformers.AliasToBean<Sequence>());
    }
}
```

FILE: GetSequence.hql | HqlQuery
```hql
select
    s.Name as Name,
    s.NextId as NextId
from Sequence s
where s.Name = :name
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system prompt with the agent identity, the model name and a description of the local environment (working directory, platform, shell, date). Only the model name was used, for the model field of this report; the rest was ignored.",
    "The interface attached an account-context note with the user's e-mail address. It was ignored and is not reproduced here."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from this message and from prior knowledge of NHibernate and of the JPetStore sample schema.",
    "The input gives no DDL. The owning table of every unqualified column and the keys are taken from the standard JPetStore schema: ACCOUNT(USERID), SIGNON(USERNAME), PROFILE(USERID), BANNERDATA(FAVCATEGORY), CATEGORY(CATID), PRODUCT(PRODUCTID), ITEM(ITEMID), INVENTORY(ITEMID), LINEITEM(ORDERID, LINENUM), ORDERS(ORDERID), ORDERSTATUS(ORDERID, LINENUM), SEQUENCE(NAME). STATUS of the order queries belongs to ORDERSTATUS; NAME, DESCN and CATEGORY of the item queries belong to PRODUCT; QTY belongs to INVENTORY. The column ORDERSTATUS.LINENUM does not appear in the input; it is used only as part of the mapped key and occurs in no generated SQL of these queries.",
    "The namespace is the Java package of the domain classes written verbatim, org.mybatis.jpetstore.domain, for the entity classes and the query classes alike.",
    "Property names follow the C# convention (PascalCase of the Java property names, e.g. favouriteCategoryId becomes FavouriteCategoryId). It is assumed that the caller matches the listed field names to properties case-insensitively or after capitalising the first letter.",
    "Every table is mapped by one entity class. The tables that have no class of their own in the input got additional entity classes: Signon, Profile, BannerData, Inventory, OrderStatus. Properties of Account, Item and Order that come from other tables (Account.Password, LanguagePreference, FavouriteCategoryId, ListOption, BannerOption, BannerName; Item.Quantity; Order.Status) are not mapped on those classes; the queries fill them through the select list, exactly as the source selects do.",
    "Every query that returns whole entities is an HQL query with an explicit select list and Transformers.AliasToBean<T>. This reproduces MyBatis resultType auto-mapping: one new, unmanaged instance of the entity class per result row (rows are not collapsed by identifier, e.g. several ORDERSTATUS rows of one order), a database NULL in an int or boolean property leaves the default 0 or false, and columns the source does not select stay at their defaults (Account.Password is null, Item.Quantity is 0 in GetItemListByProduct). The returned objects are not tracked by the session.",
    "The inner joins of the source are written as HQL joins over the per-table entities with the same join and filter conditions (theta joins, plus an explicit inner join for Item.Product), so the same row combinations are returned. The username of an account row is read from SIGNON.USERNAME as in the source.",
    "Item.Product is mapped as a many-to-one on ITEM.PRODUCTID and is filled in GetItemListByProduct and GetItem with the joined PRODUCT row (the source fills product.productId from ITEM.PRODUCTID and the other product fields from PRODUCT). The caller does not read the nested product.",
    "GetInventoryQuantity selects the single column v.Quantity; NHibernate returns a single selected expression of a row as the bare value, not as an object[] of length one. It is assumed that the caller accepts this.",
    "PROFILE.MYLISTOPT and PROFILE.BANNEROPT are assumed to be integer or bit columns. They are mapped with the NHibernate Boolean type, assumed to read integer columns with Convert.ToBoolean, so non-zero is true as with the JDBC getBoolean.",
    "BigDecimal is translated to decimal?, LocalDateTime to DateTime? (ORDERS.ORDERDATE is assumed to be a date, datetime or datetime2 column), Java int to int and Java String to string?. String parameters are bound with the NHibernate String type (nvarchar), as the Microsoft JDBC driver sends strings by default, so the comparisons follow the same rules.",
    "The setters of Category.CategoryId, Item.ItemId and Product.ProductId trim like Java String.trim (characters up to U+0020 at both ends). Unlike the Java setters they accept null instead of throwing.",
    "GetOrdersByUsername orders by ORDERS.ORDERDATE only, as the source does; rows with equal ORDERDATE have no defined order in the source either.",
    "Members of the input that depend on classes not contained in the input (Cart, CartItem) are omitted: Order.initOrder, Order.addLineItem(CartItem) and the constructor LineItem(int, CartItem). serialVersionUID and Serializable have no counterpart because entity classes carry no attributes. Order.getFormattedOrderDate became the read-only property FormattedOrderDate; LineItem and OrderStatus override Equals and GetHashCode because they have composite identifiers.",
    "The mapper interfaces declare insert and update methods that have no statement in the mapper XML files; only the select statements present in the XML were translated. getSequence is translated as GetSequence(ISession session, string name) although the caller does not list it; its source parameter is a Sequence object from which only the property name is read, so the parameter is the string name.",
    "All mapping is in one document, JPetStore.hbm.xml, without an assembly attribute; every class carries the schema placeholder in its schema attribute. No native SQL is used, so there is no SqlQuery file.",
    "The HQL entity name Order is assumed to be accepted after the keyword from (NHibernate treats order as an identifier there when it is not followed by by)."
  ]
}
```