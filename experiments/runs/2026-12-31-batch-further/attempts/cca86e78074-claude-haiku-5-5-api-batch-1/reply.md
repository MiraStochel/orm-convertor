FILE: Domain.cs | CSharpEntity
```csharp
using System;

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

public class Category
{
    private string _categoryId = null!;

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
    private string _productId = null!;

    public virtual string ProductId
    {
        get => _productId;
        set => _productId = value.Trim();
    }

    public virtual string CategoryId { get; set; } = null!;
    public virtual string? Name { get; set; }
    public virtual string? Description { get; set; }
}

public class Item
{
    private string _itemId = null!;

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
    public virtual int Quantity { get; set; }
    public virtual Product Product { get; set; } = null!;
}

public class LineItem
{
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual string ItemId { get; set; } = null!;
    public virtual int Quantity { get; set; }
    public virtual decimal UnitPrice { get; set; }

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

        return OrderId == other.OrderId
            && LineNumber == other.LineNumber;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(OrderId, LineNumber);
    }
}

public class Order
{
    public virtual int OrderId { get; set; }
    public virtual int StatusLineNumber { get; set; }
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
    public virtual string Status { get; set; } = null!;

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not Order other)
        {
            return false;
        }

        return OrderId == other.OrderId
            && StatusLineNumber == other.StatusLineNumber;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(OrderId, StatusLineNumber);
    }
}

public class Inventory
{
    public virtual string ItemId { get; set; } = null!;
    public virtual int Quantity { get; set; }
}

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
      SELECT SIGNON.USERNAME AS Username,
             SIGNON.PASSWORD AS Password,
             ACCOUNT.EMAIL AS Email,
             ACCOUNT.FIRSTNAME AS FirstName,
             ACCOUNT.LASTNAME AS LastName,
             ACCOUNT.STATUS AS Status,
             ACCOUNT.ADDR1 AS Address1,
             ACCOUNT.ADDR2 AS Address2,
             ACCOUNT.CITY AS City,
             ACCOUNT.STATE AS State,
             ACCOUNT.ZIP AS Zip,
             ACCOUNT.COUNTRY AS Country,
             ACCOUNT.PHONE AS Phone,
             PROFILE.FAVCATEGORY AS FavouriteCategoryId,
             PROFILE.LANGPREF AS LanguagePreference,
             CAST(CASE WHEN PROFILE.MYLISTOPT != 0 THEN 1 ELSE 0 END AS bit) AS ListOption,
             CAST(CASE WHEN PROFILE.BANNEROPT != 0 THEN 1 ELSE 0 END AS bit) AS BannerOption,
             BANNERDATA.BANNERNAME AS BannerName
      FROM {{schema}}.ACCOUNT
      INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
      INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
      INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
    </subselect>
    <id name="Username" column="Username" type="String">
      <generator class="assigned" />
    </id>
    <property name="Password" column="Password" type="String" />
    <property name="Email" column="Email" type="String" />
    <property name="FirstName" column="FirstName" type="String" />
    <property name="LastName" column="LastName" type="String" />
    <property name="Status" column="Status" type="String" />
    <property name="Address1" column="Address1" type="String" />
    <property name="Address2" column="Address2" type="String" />
    <property name="City" column="City" type="String" />
    <property name="State" column="State" type="String" />
    <property name="Zip" column="Zip" type="String" />
    <property name="Country" column="Country" type="String" />
    <property name="Phone" column="Phone" type="String" />
    <property name="FavouriteCategoryId" column="FavouriteCategoryId" type="String" />
    <property name="LanguagePreference" column="LanguagePreference" type="String" />
    <property name="ListOption" column="ListOption" type="Boolean" />
    <property name="BannerOption" column="BannerOption" type="Boolean" />
    <property name="BannerName" column="BannerName" type="String" />
  </class>

  <class name="Category" table="category" schema="{{schema}}">
    <id name="CategoryId" column="catid" type="String">
      <generator class="assigned" />
    </id>
    <property name="Name" column="name" type="String" />
    <property name="Description" column="descn" type="String" />
  </class>

  <class name="Product" table="product" schema="{{schema}}">
    <id name="ProductId" column="productid" type="String">
      <generator class="assigned" />
    </id>
    <property name="CategoryId" column="category" type="String" not-null="true" />
    <property name="Name" column="name" type="String" />
    <property name="Description" column="descn" type="String" />
  </class>

  <class name="Item" mutable="false">
    <subselect>
      SELECT I.ITEMID AS ItemId,
             I.LISTPRICE AS ListPrice,
             I.UNITCOST AS UnitCost,
             ISNULL(I.SUPPLIER, 0) AS SupplierId,
             I.STATUS AS Status,
             I.ATTR1 AS Attribute1,
             I.ATTR2 AS Attribute2,
             I.ATTR3 AS Attribute3,
             I.ATTR4 AS Attribute4,
             I.ATTR5 AS Attribute5,
             I.PRODUCTID AS ProductId,
             ISNULL((SELECT V.QTY FROM {{schema}}.INVENTORY AS V WHERE V.ITEMID = I.ITEMID), 0) AS Quantity
      FROM {{schema}}.ITEM AS I
      INNER JOIN {{schema}}.PRODUCT AS P ON P.PRODUCTID = I.PRODUCTID
    </subselect>
    <id name="ItemId" column="ItemId" type="String">
      <generator class="assigned" />
    </id>
    <property name="ListPrice" column="ListPrice" type="Decimal" />
    <property name="UnitCost" column="UnitCost" type="Decimal" />
    <property name="SupplierId" column="SupplierId" type="Int32" />
    <property name="Status" column="Status" type="String" />
    <property name="Attribute1" column="Attribute1" type="String" />
    <property name="Attribute2" column="Attribute2" type="String" />
    <property name="Attribute3" column="Attribute3" type="String" />
    <property name="Attribute4" column="Attribute4" type="String" />
    <property name="Attribute5" column="Attribute5" type="String" />
    <property name="Quantity" column="Quantity" type="Int32" />
    <many-to-one name="Product" class="Product" column="ProductId" />
  </class>

  <class name="LineItem" table="lineitem" schema="{{schema}}">
    <composite-id>
      <key-property name="OrderId" column="orderid" type="Int32" />
      <key-property name="LineNumber" column="linenum" type="Int32" />
    </composite-id>
    <property name="ItemId" column="itemid" type="String" not-null="true" />
    <property name="Quantity" column="quantity" type="Int32" not-null="true" />
    <property name="UnitPrice" column="unitprice" type="Decimal" not-null="true" />
  </class>

  <class name="Order" mutable="false">
    <subselect>
      SELECT ORDERS.BILLADDR1 AS BillAddress1,
             ORDERS.BILLADDR2 AS BillAddress2,
             ORDERS.BILLCITY AS BillCity,
             ORDERS.BILLCOUNTRY AS BillCountry,
             ORDERS.BILLSTATE AS BillState,
             ORDERS.BILLTOFIRSTNAME AS BillToFirstName,
             ORDERS.BILLTOLASTNAME AS BillToLastName,
             ORDERS.BILLZIP AS BillZip,
             ORDERS.SHIPADDR1 AS ShipAddress1,
             ORDERS.SHIPADDR2 AS ShipAddress2,
             ORDERS.SHIPCITY AS ShipCity,
             ORDERS.SHIPCOUNTRY AS ShipCountry,
             ORDERS.SHIPSTATE AS ShipState,
             ORDERS.SHIPTOFIRSTNAME AS ShipToFirstName,
             ORDERS.SHIPTOLASTNAME AS ShipToLastName,
             ORDERS.SHIPZIP AS ShipZip,
             ORDERS.CARDTYPE AS CardType,
             ORDERS.COURIER AS Courier,
             ORDERS.CREDITCARD AS CreditCard,
             ORDERS.EXPRDATE AS ExpiryDate,
             ORDERS.LOCALE AS Locale,
             ORDERS.ORDERDATE AS OrderDate,
             ORDERS.ORDERID AS OrderId,
             ORDERS.TOTALPRICE AS TotalPrice,
             ORDERS.USERID AS Username,
             ORDERSTATUS.STATUS AS Status,
             ORDERSTATUS.LINENUM AS StatusLineNumber
      FROM {{schema}}.ORDERS
      INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
    </subselect>
    <composite-id>
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="StatusLineNumber" column="StatusLineNumber" type="Int32" />
    </composite-id>
    <property name="BillAddress1" column="BillAddress1" type="String" />
    <property name="BillAddress2" column="BillAddress2" type="String" />
    <property name="BillCity" column="BillCity" type="String" />
    <property name="BillCountry" column="BillCountry" type="String" />
    <property name="BillState" column="BillState" type="String" />
    <property name="BillToFirstName" column="BillToFirstName" type="String" />
    <property name="BillToLastName" column="BillToLastName" type="String" />
    <property name="BillZip" column="BillZip" type="String" />
    <property name="ShipAddress1" column="ShipAddress1" type="String" />
    <property name="ShipAddress2" column="ShipAddress2" type="String" />
    <property name="ShipCity" column="ShipCity" type="String" />
    <property name="ShipCountry" column="ShipCountry" type="String" />
    <property name="ShipState" column="ShipState" type="String" />
    <property name="ShipToFirstName" column="ShipToFirstName" type="String" />
    <property name="ShipToLastName" column="ShipToLastName" type="String" />
    <property name="ShipZip" column="ShipZip" type="String" />
    <property name="CardType" column="CardType" type="String" />
    <property name="Courier" column="Courier" type="String" />
    <property name="CreditCard" column="CreditCard" type="String" />
    <property name="ExpiryDate" column="ExpiryDate" type="String" />
    <property name="Locale" column="Locale" type="String" />
    <property name="OrderDate" column="OrderDate" type="DateTime" />
    <property name="TotalPrice" column="TotalPrice" type="Decimal" />
    <property name="Username" column="Username" type="String" />
    <property name="Status" column="Status" type="String" />
  </class>

  <class name="Inventory" table="inventory" schema="{{schema}}">
    <id name="ItemId" column="itemid" type="String">
      <generator class="assigned" />
    </id>
    <property name="Quantity" column="qty" type="Int32" not-null="true" />
  </class>

  <class name="Sequence" table="sequence" schema="{{schema}}">
    <id name="Name" column="name" type="String">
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
                "from Item i where i.ItemId = :itemId and exists (select v.ItemId from Inventory v where v.ItemId = i.ItemId)")
            .SetParameter("itemId", itemId);
    }
}
```

FILE: GetItem.hql | HqlQuery
```hql
from Item i where i.ItemId = :itemId and exists (select v.ItemId from Inventory v where v.ItemId = i.ItemId)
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
                "select new list(v.Quantity) from Inventory v where v.ItemId = :itemId")
            .SetParameter("itemId", itemId);
    }
}
```

FILE: GetInventoryQuantity.hql | HqlQuery
```hql
select new list(v.Quantity) from Inventory v where v.ItemId = :itemId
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
                "from LineItem li where li.OrderId = :orderId")
            .SetParameter("orderId", orderId);
    }
}
```

FILE: GetLineItemsByOrderId.hql | HqlQuery
```hql
from LineItem li where li.OrderId = :orderId
```

FILE: GetOrderQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    public static IQueryable<Order> GetOrder(ISession session, int orderId)
    {
        return session.Query<Order>()
            .Where(o => o.OrderId == orderId);
    }
}
```

FILE: GetOrdersByUsernameQuery.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    public static IQueryable<Order> GetOrdersByUsername(ISession session, string username)
    {
        return session.Query<Order>()
            .Where(o => o.Username == username)
            .OrderBy(o => o.OrderDate)
            .ThenBy(o => o.OrderId)
            .ThenBy(o => o.StatusLineNumber);
    }
}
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
  "model": "Claude, by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace of the input (org.mybatis.jpetstore.domain) is kept for all C# files; the mapping document uses the same namespace attribute and carries no assembly attribute.",
    "Java camelCase getter names become PascalCase C# properties (orderId -> OrderId); query method names are PascalCase; parameter names keep the source spelling (username, password, categoryId, productId, itemId, orderId, keywords, name).",
    "Account, Item and Order are mapped as read-only classes (mutable=false) over SQL subselects that reproduce the source joins with the same inner-join semantics, so the entity rows equal the source rows. Only the subselect rows are loaded; no writes are translated.",
    "Account.Password is mapped because the Java entity has it and the password filter must be expressible in HQL; it is loaded by GetAccountByUsername although MyBatis leaves it null. It is not among the compared fields.",
    "Account.ListOption and BannerOption are converted in the subselect with CASE ... != 0 (NULL gives false) cast to bit, matching the JDBC getBoolean behaviour of the source on int columns.",
    "ORDERSTATUS has one row per line and the source joins it on ORDERID only, so the source returns one Order per status row, each with its own status. To reproduce this, Order has the composite key (OrderId, StatusLineNumber); the extra property StatusLineNumber has no counterpart in the Java Order class and is not among the listed fields.",
    "GetOrdersByUsername adds ThenBy OrderId and StatusLineNumber after ORDER BY ORDERDATE to make the order deterministic; rows with equal order dates have no defined order in the source, so the tie order may still differ.",
    "GetOrder and GetOrdersByUsername are written with the LINQ provider because the entity name Order collides with the HQL keyword ORDER.",
    "Category.CategoryId, Item.ItemId and Product.ProductId trim their value in the setter, as the Java setters do; MyBatis calls the setters, so the rows match.",
    "Item.SupplierId and Item.Quantity use ISNULL(..., 0) and Item.SupplierId is int, matching the primitive default of the source for NULL columns; ITEM.SUPPLIER is nullable in the schema.",
    "Item.Product is mapped as a many-to-one to Product through the ProductId column of the subselect; it is not among the listed fields.",
    "GetItem requires an INVENTORY row through an exists subquery, as the source's inner join does; GetItemListByProduct does not require one, as in the source.",
    "The Inventory entity class is added (no Java counterpart) to map the inventory table for GetInventoryQuantity and the exists clause.",
    "GetInventoryQuantity returns one IList per row (HQL select new list(...)) instead of an object array, because a single-expression HQL select would return bare values; the alias 'value' is omitted from the HQL text, since the row is read positionally. I could not verify these HQL details against NHibernate 5.7 here.",
    "GetSequence is not in the caller's list of queries; it is translated anyway, with the parameter name as a string instead of the Sequence object the source passes.",
    "Dates: the orders.orderdate and orderstatus date columns are mapped as DateTime, matching LocalDateTime of the source for date values at midnight.",
    "Money columns are decimal (BigDecimal in the source) mapped with type Decimal; nullable money columns are decimal?.",
    "The insert and update methods (AccountMapper, ItemMapper.updateInventoryQuantity, LineItemMapper.insertLineItem, OrderMapper.insertOrder and insertOrderStatus, SequenceMapper.updateSequence) have no SQL in the input and are not translated. Non-persistence domain behaviour (toString, LineItem total, Order.initOrder, addLineItem, getFormattedOrderDate) is not translated; LineItem.total is null in the MyBatis path, so it is not mapped.",
    "The SUPPLIER table and the PROFILE, SIGNON and BANNERDATA tables have no entity classes; they appear only inside subselects.",
    "The subselect classes have no synchronize elements: the translation performs no writes, so auto-flush has nothing to flush for them.",
    "No identifier used is a T-SQL reserved word, so no quoting is added; table names use the schema attribute or the {{schema}} placeholder in the SQL text.",
    "Entity classes carry no attributes, as required; the composite-key classes override Equals and GetHashCode, which NHibernate requires for composite identifiers.",
    "Non-nullable reference properties are initialised with null! to satisfy nullable reference types; the values are set by NHibernate on load.",
    "SearchProductList passes the keywords value unchanged, as the source does; lower(name) LIKE is evaluated under the database's case-insensitive collation exactly as in the source."
  ]
}
```