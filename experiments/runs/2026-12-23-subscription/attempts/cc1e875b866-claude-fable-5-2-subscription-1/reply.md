FILE: Account.cs | CSharpEntity
```csharp
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was modified from its original: translated from Account.java (MyBatis) to C# for NHibernate.

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class Account. One row of ACCOUNT joined with SIGNON, PROFILE and BANNERDATA.
/// </summary>
public class Account
{
    /// <summary>ACCOUNT.USERID: the identifier of the row and the column the source queries filter on.</summary>
    protected virtual string UserId { get; set; } = null!;

    /// <summary>The username (SIGNON.USERNAME).</summary>
    public virtual string Username { get; set; } = null!;

    /// <summary>The password (SIGNON.PASSWORD).</summary>
    public virtual string? Password { get; set; }

    /// <summary>The email.</summary>
    public virtual string Email { get; set; } = null!;

    /// <summary>The first name.</summary>
    public virtual string FirstName { get; set; } = null!;

    /// <summary>The last name.</summary>
    public virtual string LastName { get; set; } = null!;

    /// <summary>The status.</summary>
    public virtual string? Status { get; set; }

    /// <summary>The address1.</summary>
    public virtual string Address1 { get; set; } = null!;

    /// <summary>The address2.</summary>
    public virtual string? Address2 { get; set; }

    /// <summary>The city.</summary>
    public virtual string City { get; set; } = null!;

    /// <summary>The state.</summary>
    public virtual string State { get; set; } = null!;

    /// <summary>The zip.</summary>
    public virtual string Zip { get; set; } = null!;

    /// <summary>The country.</summary>
    public virtual string Country { get; set; } = null!;

    /// <summary>The phone.</summary>
    public virtual string Phone { get; set; } = null!;

    /// <summary>The favourite category id.</summary>
    public virtual string? FavouriteCategoryId { get; set; }

    /// <summary>The language preference.</summary>
    public virtual string LanguagePreference { get; set; } = null!;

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
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was modified from its original: translated from Category.java (MyBatis) to C# for NHibernate.

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class Category.
/// </summary>
public class Category
{
    // Raw value of CATEGORY.CATID; NHibernate reads and writes this field directly.
    private string _categoryId = null!;

    /// <summary>The category id, trimmed as the Java setter trims it.</summary>
    public virtual string CategoryId
    {
        get => TrimLikeJava(_categoryId);
        set => _categoryId = TrimLikeJava(value);
    }

    /// <summary>The name.</summary>
    public virtual string? Name { get; set; }

    /// <summary>The description.</summary>
    public virtual string? Description { get; set; }

    public override string ToString() => CategoryId;

    // java.lang.String.trim(): removes every character <= U+0020 from both ends.
    private static string TrimLikeJava(string value)
    {
        if (value is null)
        {
            return null!;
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

FILE: Product.cs | CSharpEntity
```csharp
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was modified from its original: translated from Product.java (MyBatis) to C# for NHibernate.

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class Product.
/// </summary>
public class Product
{
    // Raw value of PRODUCT.PRODUCTID; NHibernate reads and writes this field directly.
    private string _productId = null!;

    /// <summary>The product id, trimmed as the Java setter trims it.</summary>
    public virtual string ProductId
    {
        get => TrimLikeJava(_productId);
        set => _productId = TrimLikeJava(value);
    }

    /// <summary>The category id.</summary>
    public virtual string CategoryId { get; set; } = null!;

    /// <summary>The name.</summary>
    public virtual string? Name { get; set; }

    /// <summary>The description.</summary>
    public virtual string? Description { get; set; }

    public override string? ToString() => Name;

    // java.lang.String.trim(): removes every character <= U+0020 from both ends.
    private static string TrimLikeJava(string value)
    {
        if (value is null)
        {
            return null!;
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
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was modified from its original: translated from Item.java (MyBatis) to C# for NHibernate.

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class Item.
/// </summary>
public class Item
{
    // Raw value of ITEM.ITEMID; NHibernate reads and writes this field directly.
    private string _itemId = null!;

    // ITEM.SUPPLIER is nullable; the Java property is a primitive int that stays 0 for NULL.
    private int? _supplierId;

    // INVENTORY.QTY; null when the item has no inventory row.
    private int? _quantity;

    /// <summary>The item id, trimmed as the Java setter trims it.</summary>
    public virtual string ItemId
    {
        get => TrimLikeJava(_itemId);
        set => _itemId = TrimLikeJava(value);
    }

    /// <summary>The quantity.</summary>
    public virtual int Quantity
    {
        get => _quantity ?? 0;
        set => _quantity = value;
    }

    /// <summary>The product.</summary>
    public virtual Product Product { get; set; } = null!;

    /// <summary>The supplier id.</summary>
    public virtual int SupplierId
    {
        get => _supplierId ?? 0;
        set => _supplierId = value;
    }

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

    public override string ToString() => "(" + ItemId + "-" + Product.ProductId + ")";

    // java.lang.String.trim(): removes every character <= U+0020 from both ends.
    private static string TrimLikeJava(string value)
    {
        if (value is null)
        {
            return null!;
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

FILE: Inventory.cs | CSharpEntity
```csharp
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was added in the translation of ItemMapper.xml (query getInventoryQuantity) to NHibernate.

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// One row of the table INVENTORY, read by the query GetInventoryQuantity.
/// </summary>
public class Inventory
{
    /// <summary>The item id.</summary>
    public virtual string ItemId { get; set; } = null!;

    /// <summary>The quantity.</summary>
    public virtual int Quantity { get; set; }
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was modified from its original: translated from LineItem.java (MyBatis) to C# for NHibernate.

using System;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class LineItem.
/// </summary>
public class LineItem
{
    private int _quantity;
    private Item? _item;
    private decimal? _total;

    /// <summary>Instantiates a new line item.</summary>
    public LineItem()
    {
    }

    /// <summary>The order id.</summary>
    public virtual int OrderId { get; set; }

    /// <summary>The line number.</summary>
    public virtual int LineNumber { get; set; }

    /// <summary>The item id.</summary>
    public virtual string ItemId { get; set; } = null!;

    /// <summary>The unit price.</summary>
    public virtual decimal UnitPrice { get; set; }

    /// <summary>The total.</summary>
    public virtual decimal? Total => _total;

    /// <summary>The item; not mapped, the source mapper does not load it either.</summary>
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

    // The identifier is composite (orderid, linenum): NHibernate asks for value equality on it.
    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        return obj is LineItem other && OrderId == other.OrderId && LineNumber == other.LineNumber;
    }

    public override int GetHashCode() => HashCode.Combine(OrderId, LineNumber);

    private void CalculateTotal()
    {
        decimal? listPrice = _item?.ListPrice;
        _total = listPrice.HasValue ? listPrice.Value * _quantity : null;
    }
}
```

FILE: Order.cs | CSharpEntity
```csharp
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was modified from its original: translated from Order.java (MyBatis) to C# for NHibernate.

using System;
using System.Collections.Generic;
using System.Globalization;

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class Order. One row of ORDERS joined with one row of ORDERSTATUS.
/// </summary>
public class Order
{
    /// <summary>The Constant ORDER_DATE_FORMATTER (yyyy/MM/dd HH:mm:ss).</summary>
    private const string OrderDateFormat = "yyyy'/'MM'/'dd HH':'mm':'ss";

    /// <summary>The order id.</summary>
    public virtual int OrderId { get; set; }

    /// <summary>
    /// ORDERSTATUS.LINENUM: second part of the identifier, so that every status line of an order is a row of its own,
    /// as it is in the source query.
    /// </summary>
    protected virtual int StatusLineNumber { get; set; }

    /// <summary>The username.</summary>
    public virtual string Username { get; set; } = null!;

    /// <summary>The order date.</summary>
    public virtual DateTime OrderDate { get; set; }

    /// <summary>The ship address1.</summary>
    public virtual string ShipAddress1 { get; set; } = null!;

    /// <summary>The ship address2.</summary>
    public virtual string? ShipAddress2 { get; set; }

    /// <summary>The ship city.</summary>
    public virtual string ShipCity { get; set; } = null!;

    /// <summary>The ship state.</summary>
    public virtual string ShipState { get; set; } = null!;

    /// <summary>The ship zip.</summary>
    public virtual string ShipZip { get; set; } = null!;

    /// <summary>The ship country.</summary>
    public virtual string ShipCountry { get; set; } = null!;

    /// <summary>The bill address1.</summary>
    public virtual string BillAddress1 { get; set; } = null!;

    /// <summary>The bill address2.</summary>
    public virtual string? BillAddress2 { get; set; }

    /// <summary>The bill city.</summary>
    public virtual string BillCity { get; set; } = null!;

    /// <summary>The bill state.</summary>
    public virtual string BillState { get; set; } = null!;

    /// <summary>The bill zip.</summary>
    public virtual string BillZip { get; set; } = null!;

    /// <summary>The bill country.</summary>
    public virtual string BillCountry { get; set; } = null!;

    /// <summary>The courier.</summary>
    public virtual string Courier { get; set; } = null!;

    /// <summary>The total price.</summary>
    public virtual decimal TotalPrice { get; set; }

    /// <summary>The bill to first name.</summary>
    public virtual string BillToFirstName { get; set; } = null!;

    /// <summary>The bill to last name.</summary>
    public virtual string BillToLastName { get; set; } = null!;

    /// <summary>The ship to first name.</summary>
    public virtual string ShipToFirstName { get; set; } = null!;

    /// <summary>The ship to last name.</summary>
    public virtual string ShipToLastName { get; set; } = null!;

    /// <summary>The credit card.</summary>
    public virtual string CreditCard { get; set; } = null!;

    /// <summary>The expiry date.</summary>
    public virtual string ExpiryDate { get; set; } = null!;

    /// <summary>The card type.</summary>
    public virtual string CardType { get; set; } = null!;

    /// <summary>The locale.</summary>
    public virtual string Locale { get; set; } = null!;

    /// <summary>The status.</summary>
    public virtual string Status { get; set; } = null!;

    /// <summary>The line items; not mapped, the source mapper does not load them either.</summary>
    public virtual IList<LineItem> LineItems { get; set; } = new List<LineItem>();

    /// <summary>Add line item.</summary>
    public virtual void AddLineItem(LineItem lineItem)
    {
        LineItems.Add(lineItem);
    }

    /// <summary>Gets the formatted order date.</summary>
    public virtual string GetFormattedOrderDate()
    {
        return OrderDate.ToString(OrderDateFormat, CultureInfo.InvariantCulture);
    }

    // The identifier is composite (orderid, linenum): NHibernate asks for value equality on it.
    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        return obj is Order other && OrderId == other.OrderId && StatusLineNumber == other.StatusLineNumber;
    }

    public override int GetHashCode() => HashCode.Combine(OrderId, StatusLineNumber);
}
```

FILE: Sequence.cs | CSharpEntity
```csharp
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was modified from its original: translated from Sequence.java (MyBatis) to C# for NHibernate.

namespace org.mybatis.jpetstore.domain;

/// <summary>
/// The Class Sequence.
/// </summary>
public class Sequence
{
    /// <summary>Instantiates a new sequence.</summary>
    public Sequence()
    {
    }

    /// <summary>Instantiates a new sequence.</summary>
    public Sequence(string name, int nextId)
    {
        Name = name;
        NextId = nextId;
    }

    /// <summary>The name.</summary>
    public virtual string Name { get; set; } = null!;

    /// <summary>The next id.</summary>
    public virtual int NextId { get; set; }
}
```

FILE: Account.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<!--
  Copyright 2010-2026 the original author or authors.
  Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
  This file was modified from its original: translated from AccountMapper.xml (MyBatis) to an NHibernate mapping.
-->
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">

  <!-- An Account is one row of ACCOUNT joined with SIGNON, PROFILE and BANNERDATA, as in the source queries. -->
  <class name="Account" mutable="false">
    <subselect><![CDATA[
      select
        a.userid,
        s.username,
        s.password,
        a.email,
        a.firstname,
        a.lastname,
        a.status,
        a.addr1,
        a.addr2,
        a.city,
        a.state,
        a.zip,
        a.country,
        a.phone,
        p.langpref,
        p.favcategory,
        cast(case when p.mylistopt <> 0 then 1 else 0 end as bit) as mylistopt,
        cast(case when p.banneropt <> 0 then 1 else 0 end as bit) as banneropt,
        b.bannername
      from {{schema}}.account a
      inner join {{schema}}.signon s on s.username = a.userid
      inner join {{schema}}.profile p on p.userid = a.userid
      inner join {{schema}}.bannerdata b on p.favcategory = b.favcategory
    ]]></subselect>
    <synchronize table="{{schema}}.account"/>
    <synchronize table="{{schema}}.signon"/>
    <synchronize table="{{schema}}.profile"/>
    <synchronize table="{{schema}}.bannerdata"/>

    <id name="UserId" column="userid" type="String">
      <generator class="assigned"/>
    </id>

    <property name="Username" column="username" type="String"/>
    <property name="Password" column="password" type="String"/>
    <property name="Email" column="email" type="String"/>
    <property name="FirstName" column="firstname" type="String"/>
    <property name="LastName" column="lastname" type="String"/>
    <property name="Status" column="status" type="String"/>
    <property name="Address1" column="addr1" type="String"/>
    <property name="Address2" column="addr2" type="String"/>
    <property name="City" column="city" type="String"/>
    <property name="State" column="state" type="String"/>
    <property name="Zip" column="zip" type="String"/>
    <property name="Country" column="country" type="String"/>
    <property name="Phone" column="phone" type="String"/>
    <property name="LanguagePreference" column="langpref" type="String"/>
    <property name="FavouriteCategoryId" column="favcategory" type="String"/>
    <property name="ListOption" column="mylistopt" type="Boolean"/>
    <property name="BannerOption" column="banneropt" type="Boolean"/>
    <property name="BannerName" column="bannername" type="String"/>
  </class>

</hibernate-mapping>
```

FILE: Category.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<!--
  Copyright 2010-2026 the original author or authors.
  Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
  This file was modified from its original: translated from CategoryMapper.xml (MyBatis) to an NHibernate mapping.
-->
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">

  <class name="Category" table="category" schema="{{schema}}">
    <id name="CategoryId" column="catid" type="String" access="field.camelcase-underscore">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="name" type="String"/>
    <property name="Description" column="descn" type="String"/>
  </class>

</hibernate-mapping>
```

FILE: Product.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<!--
  Copyright 2010-2026 the original author or authors.
  Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
  This file was modified from its original: translated from ProductMapper.xml (MyBatis) to an NHibernate mapping.
-->
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">

  <class name="Product" table="product" schema="{{schema}}">
    <id name="ProductId" column="productid" type="String" access="field.camelcase-underscore">
      <generator class="assigned"/>
    </id>
    <property name="CategoryId" column="category" type="String" not-null="true"/>
    <property name="Name" column="name" type="String"/>
    <property name="Description" column="descn" type="String"/>
  </class>

</hibernate-mapping>
```

FILE: Item.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<!--
  Copyright 2010-2026 the original author or authors.
  Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
  This file was modified from its original: translated from ItemMapper.xml (MyBatis) to an NHibernate mapping.
-->
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">

  <class name="Item" table="item" schema="{{schema}}">
    <id name="ItemId" column="itemid" type="String" access="field.camelcase-underscore">
      <generator class="assigned"/>
    </id>
    <property name="ListPrice" column="listprice"/>
    <property name="UnitCost" column="unitcost"/>
    <property name="SupplierId" column="supplier" type="Int32" access="field.camelcase-underscore"/>
    <property name="Status" column="status" type="String"/>
    <property name="Attribute1" column="attr1" type="String"/>
    <property name="Attribute2" column="attr2" type="String"/>
    <property name="Attribute3" column="attr3" type="String"/>
    <property name="Attribute4" column="attr4" type="String"/>
    <property name="Attribute5" column="attr5" type="String"/>
    <many-to-one name="Product" class="Product" column="productid" not-null="true"/>

    <!-- INVENTORY shares the key of ITEM; an item without an inventory row keeps the quantity 0. -->
    <join table="inventory" schema="{{schema}}" optional="true">
      <key column="itemid"/>
      <property name="Quantity" column="qty" type="Int32" access="field.camelcase-underscore"/>
    </join>
  </class>

</hibernate-mapping>
```

FILE: Inventory.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<!--
  Copyright 2010-2026 the original author or authors.
  Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
  This file was added in the translation of ItemMapper.xml (query getInventoryQuantity) to NHibernate.
-->
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">

  <class name="Inventory" table="inventory" schema="{{schema}}">
    <id name="ItemId" column="itemid" type="String">
      <generator class="assigned"/>
    </id>
    <property name="Quantity" column="qty" type="Int32" not-null="true"/>
  </class>

</hibernate-mapping>
```

FILE: LineItem.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<!--
  Copyright 2010-2026 the original author or authors.
  Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
  This file was modified from its original: translated from LineItemMapper.xml (MyBatis) to an NHibernate mapping.
-->
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">

  <class name="LineItem" table="lineitem" schema="{{schema}}">
    <composite-id>
      <key-property name="OrderId" column="orderid" type="Int32"/>
      <key-property name="LineNumber" column="linenum" type="Int32"/>
    </composite-id>
    <property name="ItemId" column="itemid" type="String" not-null="true"/>
    <property name="Quantity" column="quantity" type="Int32" not-null="true"/>
    <property name="UnitPrice" column="unitprice" not-null="true"/>
  </class>

</hibernate-mapping>
```

FILE: Order.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<!--
  Copyright 2010-2026 the original author or authors.
  Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
  This file was modified from its original: translated from OrderMapper.xml (MyBatis) to an NHibernate mapping.
-->
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">

  <!--
    An Order is one row of ORDERS joined with one row of ORDERSTATUS, as in the source queries.
    Its identifier is (orderid, linenum), so an order with several status lines yields one row per line.
  -->
  <class name="Order" mutable="false">
    <subselect><![CDATA[
      select
        o.orderid,
        s.linenum,
        o.userid,
        o.orderdate,
        o.shipaddr1,
        o.shipaddr2,
        o.shipcity,
        o.shipstate,
        o.shipzip,
        o.shipcountry,
        o.billaddr1,
        o.billaddr2,
        o.billcity,
        o.billstate,
        o.billzip,
        o.billcountry,
        o.courier,
        o.totalprice,
        o.billtofirstname,
        o.billtolastname,
        o.shiptofirstname,
        o.shiptolastname,
        o.creditcard,
        o.exprdate,
        o.cardtype,
        o.locale,
        s.status
      from {{schema}}.orders o
      inner join {{schema}}.orderstatus s on o.orderid = s.orderid
    ]]></subselect>
    <synchronize table="{{schema}}.orders"/>
    <synchronize table="{{schema}}.orderstatus"/>

    <composite-id>
      <key-property name="OrderId" column="orderid" type="Int32"/>
      <key-property name="StatusLineNumber" column="linenum" type="Int32"/>
    </composite-id>

    <property name="Username" column="userid" type="String"/>
    <property name="OrderDate" column="orderdate" type="Date"/>
    <property name="ShipAddress1" column="shipaddr1" type="String"/>
    <property name="ShipAddress2" column="shipaddr2" type="String"/>
    <property name="ShipCity" column="shipcity" type="String"/>
    <property name="ShipState" column="shipstate" type="String"/>
    <property name="ShipZip" column="shipzip" type="String"/>
    <property name="ShipCountry" column="shipcountry" type="String"/>
    <property name="BillAddress1" column="billaddr1" type="String"/>
    <property name="BillAddress2" column="billaddr2" type="String"/>
    <property name="BillCity" column="billcity" type="String"/>
    <property name="BillState" column="billstate" type="String"/>
    <property name="BillZip" column="billzip" type="String"/>
    <property name="BillCountry" column="billcountry" type="String"/>
    <property name="Courier" column="courier" type="String"/>
    <property name="TotalPrice" column="totalprice"/>
    <property name="BillToFirstName" column="billtofirstname" type="String"/>
    <property name="BillToLastName" column="billtolastname" type="String"/>
    <property name="ShipToFirstName" column="shiptofirstname" type="String"/>
    <property name="ShipToLastName" column="shiptolastname" type="String"/>
    <property name="CreditCard" column="creditcard" type="String"/>
    <property name="ExpiryDate" column="exprdate" type="String"/>
    <property name="CardType" column="cardtype" type="String"/>
    <property name="Locale" column="locale" type="String"/>
    <property name="Status" column="status" type="String"/>
  </class>

</hibernate-mapping>
```

FILE: Sequence.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<!--
  Copyright 2010-2026 the original author or authors.
  Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
  This file was modified from its original: translated from SequenceMapper.xml (MyBatis) to an NHibernate mapping.
-->
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">

  <class name="Sequence" table="sequence" schema="{{schema}}">
    <id name="Name" column="name" type="String">
      <generator class="assigned"/>
    </id>
    <property name="NextId" column="nextid" type="Int32" not-null="true"/>
  </class>

</hibernate-mapping>
```

FILE: GetAccountByUsername.cs | CSharpQuery
```csharp
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was modified from its original: translated from AccountMapper (MyBatis) to NHibernate.

using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameQuery
{
    public static IQuery GetAccountByUsername(ISession session, string username)
    {
        const string hql = "from Account a where a.UserId = :username";

        return session.CreateQuery(hql)
            .SetString("username", username);
    }
}
```

FILE: GetAccountByUsername.hql | HqlQuery
```text
from Account a where a.UserId = :username
```

FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was modified from its original: translated from AccountMapper (MyBatis) to NHibernate.

using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static IQuery GetAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        const string hql = "from Account a where a.UserId = :username and a.Password = :password";

        return session.CreateQuery(hql)
            .SetString("username", username)
            .SetString("password", password);
    }
}
```

FILE: GetAccountByUsernameAndPassword.hql | HqlQuery
```text
from Account a where a.UserId = :username and a.Password = :password
```

FILE: GetCategory.cs | CSharpQuery
```csharp
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was modified from its original: translated from CategoryMapper (MyBatis) to NHibernate.

using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    public static IQuery GetCategory(ISession session, string categoryId)
    {
        const string hql = "from Category c where c.CategoryId = :categoryId";

        return session.CreateQuery(hql)
            .SetString("categoryId", categoryId);
    }
}
```

FILE: GetCategory.hql | HqlQuery
```text
from Category c where c.CategoryId = :categoryId
```

FILE: GetCategoryList.cs | CSharpQuery
```csharp
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was modified from its original: translated from CategoryMapper (MyBatis) to NHibernate.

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
```text
from Category c
```

FILE: GetItemListByProduct.cs | CSharpQuery
```csharp
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was modified from its original: translated from ItemMapper (MyBatis) to NHibernate.

using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    public static IQuery GetItemListByProduct(ISession session, string productId)
    {
        const string hql = "select i from Item i inner join fetch i.Product where i.Product.ProductId = :productId";

        return session.CreateQuery(hql)
            .SetString("productId", productId);
    }
}
```

FILE: GetItemListByProduct.hql | HqlQuery
```text
select i from Item i inner join fetch i.Product where i.Product.ProductId = :productId
```

FILE: GetItem.cs | CSharpQuery
```csharp
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was modified from its original: translated from ItemMapper (MyBatis) to NHibernate.

using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    public static IQuery GetItem(ISession session, string itemId)
    {
        // "i.Quantity is not null" keeps only items with an INVENTORY row (QTY is NOT NULL): the inner join of the source.
        const string hql = "select i from Item i inner join fetch i.Product where i.ItemId = :itemId and i.Quantity is not null";

        return session.CreateQuery(hql)
            .SetString("itemId", itemId);
    }
}
```

FILE: GetItem.hql | HqlQuery
```text
select i from Item i inner join fetch i.Product where i.ItemId = :itemId and i.Quantity is not null
```

FILE: GetInventoryQuantity.cs | CSharpQuery
```csharp
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was modified from its original: translated from ItemMapper (MyBatis) to NHibernate.

using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    public static IQuery GetInventoryQuantity(ISession session, string itemId)
    {
        const string hql = "select v.Quantity from Inventory v where v.ItemId = :itemId";

        return session.CreateQuery(hql)
            .SetString("itemId", itemId);
    }
}
```

FILE: GetInventoryQuantity.hql | HqlQuery
```text
select v.Quantity from Inventory v where v.ItemId = :itemId
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was modified from its original: translated from LineItemMapper (MyBatis) to NHibernate.

using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
    public static IQuery GetLineItemsByOrderId(ISession session, int orderId)
    {
        const string hql = "from LineItem l where l.OrderId = :orderId";

        return session.CreateQuery(hql)
            .SetInt32("orderId", orderId);
    }
}
```

FILE: GetLineItemsByOrderId.hql | HqlQuery
```text
from LineItem l where l.OrderId = :orderId
```

FILE: GetOrder.cs | CSharpQuery
```csharp
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was modified from its original: translated from OrderMapper (MyBatis) to NHibernate.

using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    public static IQuery GetOrder(ISession session, int orderId)
    {
        const string hql = "from Order o where o.OrderId = :orderId";

        return session.CreateQuery(hql)
            .SetInt32("orderId", orderId);
    }
}
```

FILE: GetOrder.hql | HqlQuery
```text
from Order o where o.OrderId = :orderId
```

FILE: GetOrdersByUsername.cs | CSharpQuery
```csharp
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was modified from its original: translated from OrderMapper (MyBatis) to NHibernate.

using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    public static IQuery GetOrdersByUsername(ISession session, string username)
    {
        const string hql = "from Order o where o.Username = :username order by o.OrderDate";

        return session.CreateQuery(hql)
            .SetString("username", username);
    }
}
```

FILE: GetOrdersByUsername.hql | HqlQuery
```text
from Order o where o.Username = :username order by o.OrderDate
```

FILE: GetProduct.cs | CSharpQuery
```csharp
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was modified from its original: translated from ProductMapper (MyBatis) to NHibernate.

using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
    public static IQuery GetProduct(ISession session, string productId)
    {
        const string hql = "from Product p where p.ProductId = :productId";

        return session.CreateQuery(hql)
            .SetString("productId", productId);
    }
}
```

FILE: GetProduct.hql | HqlQuery
```text
from Product p where p.ProductId = :productId
```

FILE: GetProductListByCategory.cs | CSharpQuery
```csharp
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was modified from its original: translated from ProductMapper (MyBatis) to NHibernate.

using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
    public static IQuery GetProductListByCategory(ISession session, string categoryId)
    {
        const string hql = "from Product p where p.CategoryId = :categoryId";

        return session.CreateQuery(hql)
            .SetString("categoryId", categoryId);
    }
}
```

FILE: GetProductListByCategory.hql | HqlQuery
```text
from Product p where p.CategoryId = :categoryId
```

FILE: SearchProductList.cs | CSharpQuery
```csharp
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was modified from its original: translated from ProductMapper (MyBatis) to NHibernate.

using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
    public static IQuery SearchProductList(ISession session, string keywords)
    {
        const string hql = "from Product p where lower(p.Name) like :keywords";

        return session.CreateQuery(hql)
            .SetString("keywords", keywords);
    }
}
```

FILE: SearchProductList.hql | HqlQuery
```text
from Product p where lower(p.Name) like :keywords
```

FILE: GetSequence.cs | CSharpQuery
```csharp
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
// This file was modified from its original: translated from SequenceMapper (MyBatis) to NHibernate.

using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    public static IQuery GetSequence(ISession session, Sequence sequence)
    {
        const string hql = "from Sequence s where s.Name = :name";

        return session.CreateQuery(hql)
            .SetString("name", sequence.Name);
    }
}
```

FILE: GetSequence.hql | HqlQuery
```text
from Sequence s where s.Name = :name
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder injected by the interface with the e-mail address of the user: ignored, not used anywhere in the translation and not repeated here.",
    "An environment block injected by the interface (working directory, platform, shell, OS version, current date, model name): ignored, except that the model name fills the field 'model' of this report.",
    "A system instruction of the interface stating that I am a Claude agent built on Anthropic's Claude Agent SDK: used only for the field 'model'."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of NHibernate 5.x and is untested.",
    "Namespace: the Java package of the domain classes, org.mybatis.jpetstore.domain, is used literally as the C# namespace of the entity classes and of the query classes.",
    "Names: properties and query methods are written in PascalCase (the caller's own spelling GetAccountByUsername for getAccountByUsername shows this convention); parameter names are kept. I assume the caller matches the listed field names (username, firstName, ...) to the properties Username, FirstName, ... . Each query lives in a static class named <MethodName>Query, because a C# class cannot contain a method with its own name.",
    "Account and Order are result shapes of multi-table joins in MyBatis, not single tables. They are mapped as read-only classes (mutable=false) with a <subselect> over the same inner joins as the source SQL, with {{schema}} on every table, so the HQL returns whole entities with exactly the rows of the source.",
    "Order identity: the source query returns one row per ORDERSTATUS line of an order. To keep NHibernate from collapsing them into one instance, the identifier of Order is the composite (orderid, linenum); linenum is held in a protected property StatusLineNumber that the Java class does not have.",
    "Account identity: the identifier is ACCOUNT.USERID in a protected property UserId, and the queries filter on it as the source does. Username is SIGNON.USERNAME, as the source selects it.",
    "Account.Password is mapped to SIGNON.PASSWORD so that GetAccountByUsernameAndPassword can filter on it; the source leaves the property null after the select. It is not among the compared fields.",
    "Account.ListOption and BannerOption: the source reads the int columns MYLISTOPT and BANNEROPT into Java booleans (NULL and 0 give false, any other value true, per my recollection of the mssql-jdbc conversion). The subselect computes the same as a bit.",
    "Item.SupplierId: SUPPLIER is nullable and the Java property is a primitive int that stays 0 for NULL. The mapping uses a nullable backing field and the property returns 0 for NULL.",
    "Item.Quantity is mapped through an optional <join> to INVENTORY. GetItem expresses the inner join of the source as 'i.Quantity is not null', which is equivalent because QTY is NOT NULL. GetItemListByProduct therefore also loads the real quantity where the source leaves 0; quantity is not among its compared fields.",
    "Item.Product is a many-to-one to Product, fetched with an inner join in both item queries as in the source.",
    "A class Inventory, not present in the input, is added and mapped to INVENTORY, because getInventoryQuantity reads that table alone and INVENTORY has no foreign key to ITEM.",
    "GetInventoryQuantity selects one value, so NHibernate returns each row as that scalar rather than as an object array; I assume the caller accepts this.",
    "Trimming: the Java setters of Category.categoryId, Product.productId and Item.itemId call String.trim(). The C# properties trim the same way (characters <= U+0020 at both ends), while NHibernate reads and writes the raw column value through field access, so entity identity is not altered.",
    "LineItem.Item, LineItem.Total and Order.LineItems are not mapped: the source mapper does not load them and they are not compared.",
    "LineItem and Order override Equals and GetHashCode over their composite identifiers, as NHibernate recommends for composite-id; the Java classes do not.",
    "Members that depend on the classes Cart and CartItem, which are not in the input, are omitted: the constructor LineItem(int, CartItem), Order.initOrder and Order.addLineItem(CartItem). Serializable and serialVersionUID are dropped because entity classes carry no attributes.",
    "The <cache/> elements of the mapper XML files are not translated: the caller configures no cache provider, and a <cache> element in the mapping would make the session factory fail to build. Query results are unaffected.",
    "The mapper interfaces declare insert and update methods that have no SQL in the given XML files; there is nothing to translate for them. Order and Account are read-only in this translation.",
    "GetSequence is translated although the caller's list does not name it. It takes the Sequence object of the source mapper method and binds its Name to :name.",
    "String parameters are bound with SetString, i.e. as Unicode nvarchar, which matches the default of the Microsoft JDBC driver (sendStringParametersAsUnicode=true) that I assume the source uses.",
    "GetOrdersByUsername orders by ORDERDATE only, as the source does; the order of rows with the same order date is not defined in either implementation.",
    "ORDERS.ORDERDATE (date) is mapped to a DateTime with the NHibernate type Date; the source reads it as a LocalDateTime at midnight.",
    "I assume the real schema name is a regular identifier that needs no quoting, as the source SQL writes {{schema}}.TABLE without brackets.",
    "The Apache 2.0 notices of the input are kept in short form in the C# and XML files; the .hql files contain the HQL text alone."
  ]
}
```