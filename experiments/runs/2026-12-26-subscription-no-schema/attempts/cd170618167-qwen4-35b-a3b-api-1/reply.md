FILE: Account.cs | CSharpEntity
```csharp
namespace Shop;

/// <summary>
/// An account: the row of ACCOUNT plus the signon, profile and banner data of the same user.
/// Only the columns of ACCOUNT are mapped; the other columns are supplied by the HQL
/// constructor expressions of the account queries.
/// </summary>
public class Account
{
    public Account()
    {
    }

    public Account(string? username, string? email, string? firstName, string? lastName, string? status,
        string? address1, string? address2, string? city, string? state, string? zip, string? country, string? phone,
        string? favouriteCategoryId, string? languagePreference, bool listOption, bool bannerOption, string? bannerName)
    {
        Username = username;
        Email = email;
        FirstName = firstName;
        LastName = lastName;
        Status = status;
        Address1 = address1;
        Address2 = address2;
        City = city;
        State = state;
        Zip = zip;
        Country = country;
        Phone = phone;
        FavouriteCategoryId = favouriteCategoryId;
        LanguagePreference = languagePreference;
        ListOption = listOption;
        BannerOption = bannerOption;
        BannerName = bannerName;
    }

    public virtual string? Username { get; set; }
    public virtual string? Password { get; set; }
    public virtual string? Email { get; set; }
    public virtual string? FirstName { get; set; }
    public virtual string? LastName { get; set; }
    public virtual string? Status { get; set; }
    public virtual string? Address1 { get; set; }
    public virtual string? Address2 { get; set; }
    public virtual string? City { get; set; }
    public virtual string? State { get; set; }
    public virtual string? Zip { get; set; }
    public virtual string? Country { get; set; }
    public virtual string? Phone { get; set; }
    public virtual string? FavouriteCategoryId { get; set; }
    public virtual string? LanguagePreference { get; set; }
    public virtual bool ListOption { get; set; }
    public virtual bool BannerOption { get; set; }
    public virtual string? BannerName { get; set; }
}
```

FILE: Category.cs | CSharpEntity
```csharp
namespace Shop;

/// <summary>A product category: one row of CATEGORY.</summary>
public class Category
{
    public virtual string? CategoryId { get; set; }
    public virtual string? Name { get; set; }
    public virtual string? Description { get; set; }

    public override string ToString() => CategoryId ?? string.Empty;
}
```

FILE: Item.cs | CSharpEntity
```csharp
namespace Shop;

/// <summary>
/// A stock keeping unit: the row of ITEM. Its product is the referenced row of PRODUCT and
/// its quantity the QTY column of INVENTORY; both are supplied by the item queries.
/// </summary>
public class Item
{
    public Item()
    {
    }

    public Item(string? itemId, decimal listPrice, decimal unitCost, int supplierId, Product? product, string? status,
        string? attribute1, string? attribute2, string? attribute3, string? attribute4, string? attribute5)
    {
        ItemId = itemId;
        ListPrice = listPrice;
        UnitCost = unitCost;
        SupplierId = supplierId;
        Product = product;
        Status = status;
        Attribute1 = attribute1;
        Attribute2 = attribute2;
        Attribute3 = attribute3;
        Attribute4 = attribute4;
        Attribute5 = attribute5;
    }

    public Item(string? itemId, decimal listPrice, decimal unitCost, int supplierId, Product? product, string? status,
        string? attribute1, string? attribute2, string? attribute3, string? attribute4, string? attribute5, int quantity)
        : this(itemId, listPrice, unitCost, supplierId, product, status, attribute1, attribute2, attribute3, attribute4, attribute5)
    {
        Quantity = quantity;
    }

    public virtual string? ItemId { get; set; }
    public virtual decimal ListPrice { get; set; }
    public virtual decimal UnitCost { get; set; }
    public virtual int SupplierId { get; set; }
    public virtual string? Status { get; set; }
    public virtual string? Attribute1 { get; set; }
    public virtual string? Attribute2 { get; set; }
    public virtual string? Attribute3 { get; set; }
    public virtual string? Attribute4 { get; set; }
    public virtual string? Attribute5 { get; set; }
    public virtual Product? Product { get; set; }
    public virtual int Quantity { get; set; }

    public override string ToString() => "(" + ItemId + "-" + Product?.ProductId + ")";
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
namespace Shop;

/// <summary>
/// One line of an order: the row of LINEITEM. Its item and its computed total are not columns
/// of LINEITEM and are therefore not mapped.
/// </summary>
public class LineItem
{
    public LineItem()
    {
    }

    public LineItem(int orderId, int lineNumber, string? itemId, int quantity, decimal unitPrice)
    {
        OrderId = orderId;
        LineNumber = lineNumber;
        ItemId = itemId;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual int Quantity { get; set; }
    public virtual string? ItemId { get; set; }
    public virtual decimal UnitPrice { get; set; }
    public virtual Item? Item { get; set; }
    public virtual decimal? Total { get; set; }
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System.Collections.Generic;

namespace Shop;

/// <summary>
/// An order: the row of ORDERS. Its status lives in ORDERSTATUS and is supplied by the order
/// queries; its line items are not part of the source queries.
/// </summary>
public class Order
{
    public Order()
    {
        LineItems = new List<LineItem>();
    }

    public Order(int orderId, string? username, System.DateTime orderDate, string? shipAddress1, string? shipAddress2,
        string? shipCity, string? shipState, string? shipZip, string? shipCountry, string? billAddress1,
        string? billAddress2, string? billCity, string? billState, string? billZip, string? billCountry,
        string? courier, decimal totalPrice, string? billToFirstName, string? billToLastName, string? shipToFirstName,
        string? shipToLastName, string? creditCard, string? expiryDate, string? cardType, string? locale, string? status)
    {
        OrderId = orderId;
        Username = username;
        OrderDate = orderDate;
        ShipAddress1 = shipAddress1;
        ShipAddress2 = shipAddress2;
        ShipCity = shipCity;
        ShipState = shipState;
        ShipZip = shipZip;
        ShipCountry = shipCountry;
        BillAddress1 = billAddress1;
        BillAddress2 = billAddress2;
        BillCity = billCity;
        BillState = billState;
        BillZip = billZip;
        BillCountry = billCountry;
        Courier = courier;
        TotalPrice = totalPrice;
        BillToFirstName = billToFirstName;
        BillToLastName = billToLastName;
        ShipToFirstName = shipToFirstName;
        ShipToLastName = shipToLastName;
        CreditCard = creditCard;
        ExpiryDate = expiryDate;
        CardType = cardType;
        Locale = locale;
        Status = status;
        LineItems = new List<LineItem>();
    }

    public virtual int OrderId { get; set; }
    public virtual string? Username { get; set; }
    public virtual System.DateTime OrderDate { get; set; }
    public virtual string? ShipAddress1 { get; set; }
    public virtual string? ShipAddress2 { get; set; }
    public virtual string? ShipCity { get; set; }
    public virtual string? ShipState { get; set; }
    public virtual string? ShipZip { get; set; }
    public virtual string? ShipCountry { get; set; }
    public virtual string? BillAddress1 { get; set; }
    public virtual string? BillAddress2 { get; set; }
    public virtual string? BillCity { get; set; }
    public virtual string? BillState { get; set; }
    public virtual string? BillZip { get; set; }
    public virtual string? BillCountry { get; set; }
    public virtual string? Courier { get; set; }
    public virtual decimal TotalPrice { get; set; }
    public virtual string? BillToFirstName { get; set; }
    public virtual string? BillToLastName { get; set; }
    public virtual string? ShipToFirstName { get; set; }
    public virtual string? ShipToLastName { get; set; }
    public virtual string? CreditCard { get; set; }
    public virtual string? ExpiryDate { get; set; }
    public virtual string? CardType { get; set; }
    public virtual string? Locale { get; set; }
    public virtual string? Status { get; set; }
    public virtual IList<LineItem> LineItems { get; set; }
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace Shop;

/// <summary>A product: one row of PRODUCT.</summary>
public class Product
{
    public virtual string? ProductId { get; set; }
    public virtual string? Name { get; set; }
    public virtual string? Description { get; set; }
    public virtual string? CategoryId { get; set; }

    public override string ToString() => Name ?? string.Empty;
}
```

FILE: Sequence.cs | CSharpEntity
```csharp
namespace Shop;

/// <summary>A name/number pair of the SEQUENCE table.</summary>
public class Sequence
{
    public virtual string? Name { get; set; }
    public virtual int NextId { get; set; }
}
```

FILE: Signon.cs | CSharpEntity
```csharp
namespace Shop;

/// <summary>The SIGNON table, joined by the account queries.</summary>
public class Signon
{
    public virtual string? Username { get; set; }
    public virtual string? Password { get; set; }
}
```

FILE: Profile.cs | CSharpEntity
```csharp
namespace Shop;

/// <summary>
/// The PROFILE table, joined by the account queries. MYLISTOPT and BANNEROPT hold a single
/// character and are read as strings so that the HQL queries can turn them into booleans.
/// </summary>
public class Profile
{
    public virtual string? UserId { get; set; }
    public virtual string? LanguagePreference { get; set; }
    public virtual string? FavouriteCategoryId { get; set; }
    public virtual string? ListOption { get; set; }
    public virtual string? BannerOption { get; set; }
}
```

FILE: BannerData.cs | CSharpEntity
```csharp
namespace Shop;

/// <summary>The BANNERDATA table, joined by the account queries.</summary>
public class BannerData
{
    public virtual string? FavouriteCategoryId { get; set; }
    public virtual string? BannerName { get; set; }
}
```

FILE: Inventory.cs | CSharpEntity
```csharp
namespace Shop;

/// <summary>The INVENTORY table, joined by the item queries.</summary>
public class Inventory
{
    public virtual string? ItemId { get; set; }
    public virtual int Quantity { get; set; }
}
```

FILE: OrderStatus.cs | CSharpEntity
```csharp
namespace Shop;

/// <summary>The ORDERSTATUS table, joined by the order queries.</summary>
public class OrderStatus
{
    public virtual int OrderId { get; set; }
    public virtual string? Status { get; set; }
}
```

FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" default-access="property">

  <class name="Account" table="ACCOUNT" schema="{{schema}}">
    <id name="Username" column="userid"/>
    <property name="Email" column="email"/>
    <property name="FirstName" column="firstname"/>
    <property name="LastName" column="lastname"/>
    <property name="Status" column="status"/>
    <property name="Address1" column="addr1"/>
    <property name="Address2" column="addr2"/>
    <property name="City" column="city"/>
    <property name="State" column="state"/>
    <property name="Zip" column="zip"/>
    <property name="Country" column="country"/>
    <property name="Phone" column="phone"/>
  </class>

  <class name="Signon" table="SIGNON" schema="{{schema}}">
    <id name="Username" column="username"/>
    <property name="Password" column="password"/>
  </class>

  <class name="Profile" table="PROFILE" schema="{{schema}}">
    <id name="UserId" column="userid"/>
    <property name="LanguagePreference" column="langpref"/>
    <property name="FavouriteCategoryId" column="favcategory"/>
    <property name="ListOption" column="mylistopt"/>
    <property name="BannerOption" column="banneropt"/>
  </class>

  <class name="BannerData" table="BANNERDATA" schema="{{schema}}">
    <id name="FavouriteCategoryId" column="favcategory"/>
    <property name="BannerName" column="bannername"/>
  </class>

  <class name="Category" table="CATEGORY" schema="{{schema}}">
    <id name="CategoryId" column="catid"/>
    <property name="Name" column="name"/>
    <property name="Description" column="descn"/>
  </class>

  <class name="Product" table="PRODUCT" schema="{{schema}}">
    <id name="ProductId" column="productid"/>
    <property name="Name" column="name"/>
    <property name="Description" column="descn"/>
    <property name="CategoryId" column="category"/>
  </class>

  <class name="Item" table="ITEM" schema="{{schema}}">
    <id name="ItemId" column="itemid"/>
    <many-to-one name="Product" class="Product" column="productid" lazy="false"/>
    <property name="ListPrice" column="listprice"/>
    <property name="UnitCost" column="unitcost"/>
    <property name="SupplierId" column="supplier"/>
    <property name="Status" column="status"/>
    <property name="Attribute1" column="attr1"/>
    <property name="Attribute2" column="attr2"/>
    <property name="Attribute3" column="attr3"/>
    <property name="Attribute4" column="attr4"/>
    <property name="Attribute5" column="attr5"/>
  </class>

  <class name="Inventory" table="INVENTORY" schema="{{schema}}">
    <id name="ItemId" column="itemid"/>
    <property name="Quantity" column="qty"/>
  </class>

  <class name="LineItem" table="LINEITEM" schema="{{schema}}">
    <id name="OrderId" column="orderid"/>
    <property name="LineNumber" column="linenum"/>
    <property name="ItemId" column="itemid"/>
    <property name="Quantity" column="quantity"/>
    <property name="UnitPrice" column="unitprice"/>
  </class>

  <class name="Order" table="ORDERS" schema="{{schema}}">
    <id name="OrderId" column="orderid"/>
    <property name="Username" column="userid"/>
    <property name="OrderDate" column="orderdate"/>
    <property name="ShipAddress1" column="shipaddr1"/>
    <property name="ShipAddress2" column="shipaddr2"/>
    <property name="ShipCity" column="shipcity"/>
    <property name="ShipState" column="shipstate"/>
    <property name="ShipZip" column="shipzip"/>
    <property name="ShipCountry" column="shipcountry"/>
    <property name="BillAddress1" column="billaddr1"/>
    <property name="BillAddress2" column="billaddr2"/>
    <property name="BillCity" column="billcity"/>
    <property name="BillState" column="billstate"/>
    <property name="BillZip" column="billzip"/>
    <property name="BillCountry" column="billcountry"/>
    <property name="Courier" column="courier"/>
    <property name="TotalPrice" column="totalprice"/>
    <property name="BillToFirstName" column="billtofirstname"/>
    <property name="BillToLastName" column="billtolastname"/>
    <property name="ShipToFirstName" column="shiptofirstname"/>
    <property name="ShipToLastName" column="shiptolastname"/>
    <property name="CreditCard" column="creditcard"/>
    <property name="ExpiryDate" column="exprdate"/>
    <property name="CardType" column="cardtype"/>
    <property name="Locale" column="locale"/>
  </class>

  <class name="OrderStatus" table="ORDERSTATUS" schema="{{schema}}">
    <id name="OrderId" column="orderid"/>
    <property name="Status" column="status"/>
  </class>

  <class name="Sequence" table="SEQUENCE" schema="{{schema}}">
    <id name="Name" column="name"/>
    <property name="NextId" column="nextid"/>
  </class>

</hibernate-mapping>
```

FILE: GetAccountByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetAccountByUsername
{
    public static IQuery GetAccountByUsername(ISession session, string username)
    {
        IQuery query = session.CreateQuery(
            "select new Shop.Account(s.Username, a.Email, a.FirstName, a.LastName, a.Status, a.Address1, a.Address2, a.City, a.State, a.Zip, a.Country, a.Phone, p.FavouriteCategoryId, p.LanguagePreference, case when p.ListOption = 'Y' then true else false end, case when p.BannerOption = 'Y' then true else false end, b.BannerName) from Account a, Signon s, Profile p, BannerData b where a.Username = s.Username and s.Username = p.UserId and p.FavouriteCategoryId = b.FavouriteCategoryId and a.Username = :username");
        query.SetString("username", username);
        return query;
    }
}
```

FILE: GetAccountByUsername.hql | HqlQuery
```
select new Shop.Account(s.Username, a.Email, a.FirstName, a.LastName, a.Status, a.Address1, a.Address2, a.City, a.State, a.Zip, a.Country, a.Phone, p.FavouriteCategoryId, p.LanguagePreference, case when p.ListOption = 'Y' then true else false end, case when p.BannerOption = 'Y' then true else false end, b.BannerName) from Account a, Signon s, Profile p, BannerData b where a.Username = s.Username and s.Username = p.UserId and p.FavouriteCategoryId = b.FavouriteCategoryId and a.Username = :username
```

FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetAccountByUsernameAndPassword
{
    public static IQuery GetAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        IQuery query = session.CreateQuery(
            "select new Shop.Account(s.Username, a.Email, a.FirstName, a.LastName, a.Status, a.Address1, a.Address2, a.City, a.State, a.Zip, a.Country, a.Phone, p.FavouriteCategoryId, p.LanguagePreference, case when p.ListOption = 'Y' then true else false end, case when p.BannerOption = 'Y' then true else false end, b.BannerName) from Account a, Signon s, Profile p, BannerData b where a.Username = s.Username and s.Username = p.UserId and p.FavouriteCategoryId = b.FavouriteCategoryId and a.Username = :username and s.Password = :password");
        query.SetString("username", username);
        query.SetString("password", password);
        return query;
    }
}
```

FILE: GetAccountByUsernameAndPassword.hql | HqlQuery
```
select new Shop.Account(s.Username, a.Email, a.FirstName, a.LastName, a.Status, a.Address1, a.Address2, a.City, a.State, a.Zip, a.Country, a.Phone, p.FavouriteCategoryId, p.LanguagePreference, case when p.ListOption = 'Y' then true else false end, case when p.BannerOption = 'Y' then true else false end, b.BannerName) from Account a, Signon s, Profile p, BannerData b where a.Username = s.Username and s.Username = p.UserId and p.FavouriteCategoryId = b.FavouriteCategoryId and a.Username = :username and s.Password = :password
```

FILE: GetCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetCategory
{
    public static IQuery GetCategory(ISession session, string categoryId)
    {
        IQuery query = session.CreateQuery("select c from Category c where c.CategoryId = :categoryId");
        query.SetString("categoryId", categoryId);
        return query;
    }
}
```

FILE: GetCategory.hql | HqlQuery
```
select c from Category c where c.CategoryId = :categoryId
```

FILE: GetCategoryList.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetCategoryList
{
    public static IQuery GetCategoryList(ISession session)
    {
        return session.CreateQuery("select c from Category c");
    }
}
```

FILE: GetCategoryList.hql | HqlQuery
```
select c from Category c
```

FILE: GetItemListByProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetItemListByProduct
{
    public static IQuery GetItemListByProduct(ISession session, string productId)
    {
        IQuery query = session.CreateQuery(
            "select new Shop.Item(i.ItemId, i.ListPrice, i.UnitCost, i.SupplierId, i.Product, i.Status, i.Attribute1, i.Attribute2, i.Attribute3, i.Attribute4, i.Attribute5) from Item i where i.Product.ProductId = :productId");
        query.SetString("productId", productId);
        return query;
    }
}
```

FILE: GetItemListByProduct.hql | HqlQuery
```
select new Shop.Item(i.ItemId, i.ListPrice, i.UnitCost, i.SupplierId, i.Product, i.Status, i.Attribute1, i.Attribute2, i.Attribute3, i.Attribute4, i.Attribute5) from Item i where i.Product.ProductId = :productId
```

FILE: GetItem.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetItem
{
    public static IQuery GetItem(ISession session, string itemId)
    {
        IQuery query = session.CreateQuery(
            "select new Shop.Item(i.ItemId, i.ListPrice, i.UnitCost, i.SupplierId, i.Product, i.Status, i.Attribute1, i.Attribute2, i.Attribute3, i.Attribute4, i.Attribute5, v.Quantity) from Item i, Inventory v where i.ItemId = :itemId and v.ItemId = i.ItemId");
        query.SetString("itemId", itemId);
        return query;
    }
}
```

FILE: GetItem.hql | HqlQuery
```
select new Shop.Item(i.ItemId, i.ListPrice, i.UnitCost, i.SupplierId, i.Product, i.Status, i.Attribute1, i.Attribute2, i.Attribute3, i.Attribute4, i.Attribute5, v.Quantity) from Item i, Inventory v where i.ItemId = :itemId and v.ItemId = i.ItemId
```

FILE: GetInventoryQuantity.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetInventoryQuantity
{
    public static IQuery GetInventoryQuantity(ISession session, string itemId)
    {
        IQuery query = session.CreateQuery("select v.Quantity as value from Inventory v where v.ItemId = :itemId");
        query.SetString("itemId", itemId);
        return query;
    }
}
```

FILE: GetInventoryQuantity.hql | HqlQuery
```
select v.Quantity as value from Inventory v where v.ItemId = :itemId
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetLineItemsByOrderId
{
    public static IQuery GetLineItemsByOrderId(ISession session, int orderId)
    {
        IQuery query = session.CreateQuery(
            "select new Shop.LineItem(l.OrderId, l.LineNumber, l.ItemId, l.Quantity, l.UnitPrice) from LineItem l where l.OrderId = :orderId");
        query.SetInt32("orderId", orderId);
        return query;
    }
}
```

FILE: GetLineItemsByOrderId.hql | HqlQuery
```
select new Shop.LineItem(l.OrderId, l.LineNumber, l.ItemId, l.Quantity, l.UnitPrice) from LineItem l where l.OrderId = :orderId
```

FILE: GetOrder.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetOrder
{
    public static IQuery GetOrder(ISession session, int orderId)
    {
        IQuery query = session.CreateQuery(
            "select new Shop.Order(o.OrderId, o.Username, o.OrderDate, o.ShipAddress1, o.ShipAddress2, o.ShipCity, o.ShipState, o.ShipZip, o.ShipCountry, o.BillAddress1, o.BillAddress2, o.BillCity, o.BillState, o.BillZip, o.BillCountry, o.Courier, o.TotalPrice, o.BillToFirstName, o.BillToLastName, o.ShipToFirstName, o.ShipToLastName, o.CreditCard, o.ExpiryDate, o.CardType, o.Locale, os.Status) from Order o, OrderStatus os where o.OrderId = os.OrderId and o.OrderId = :orderId");
        query.SetInt32("orderId", orderId);
        return query;
    }
}
```

FILE: GetOrder.hql | HqlQuery
```
select new Shop.Order(o.OrderId, o.Username, o.OrderDate, o.ShipAddress1, o.ShipAddress2, o.ShipCity, o.ShipState, o.ShipZip, o.ShipCountry, o.BillAddress1, o.BillAddress2, o.BillCity, o.BillState, o.BillZip, o.BillCountry, o.Courier, o.TotalPrice, o.BillToFirstName, o.BillToLastName, o.ShipToFirstName, o.ShipToLastName, o.CreditCard, o.ExpiryDate, o.CardType, o.Locale, os.Status) from Order o, OrderStatus os where o.OrderId = os.OrderId and o.OrderId = :orderId
```

FILE: GetOrdersByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetOrdersByUsername
{
    public static IQuery GetOrdersByUsername(ISession session, string username)
    {
        IQuery query = session.CreateQuery(
            "select new Shop.Order(o.OrderId, o.Username, o.OrderDate, o.ShipAddress1, o.ShipAddress2, o.ShipCity, o.ShipState, o.ShipZip, o.ShipCountry, o.BillAddress1, o.BillAddress2, o.BillCity, o.BillState, o.BillZip, o.BillCountry, o.Courier, o.TotalPrice, o.BillToFirstName, o.BillToLastName, o.ShipToFirstName, o.ShipToLastName, o.CreditCard, o.ExpiryDate, o.CardType, o.Locale, os.Status) from Order o, OrderStatus os where o.OrderId = os.OrderId and o.Username = :username order by o.OrderDate");
        query.SetString("username", username);
        return query;
    }
}
```

FILE: GetOrdersByUsername.hql | HqlQuery
```
select new Shop.Order(o.OrderId, o.Username, o.OrderDate, o.ShipAddress1, o.ShipAddress2, o.ShipCity, o.ShipState, o.ShipZip, o.ShipCountry, o.BillAddress1, o.BillAddress2, o.BillCity, o.BillState, o.BillZip, o.BillCountry, o.Courier, o.TotalPrice, o.BillToFirstName, o.BillToLastName, o.ShipToFirstName, o.ShipToLastName, o.CreditCard, o.ExpiryDate, o.CardType, o.Locale, os.Status) from Order o, OrderStatus os where o.OrderId = os.OrderId and o.Username = :username order by o.OrderDate
```

FILE: GetProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetProduct
{
    public static IQuery GetProduct(ISession session, string productId)
    {
        IQuery query = session.CreateQuery("select p from Product p where p.ProductId = :productId");
        query.SetString("productId", productId);
        return query;
    }
}
```

FILE: GetProduct.hql | HqlQuery
```
select p from Product p where p.ProductId = :productId
```

FILE: GetProductListByCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetProductListByCategory
{
    public static IQuery GetProductListByCategory(ISession session, string categoryId)
    {
        IQuery query = session.CreateQuery("select p from Product p where p.CategoryId = :categoryId");
        query.SetString("categoryId", categoryId);
        return query;
    }
}
```

FILE: GetProductListByCategory.hql | HqlQuery
```
select p from Product p where p.CategoryId = :categoryId
```

FILE: SearchProductList.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class SearchProductList
{
    public static IQuery SearchProductList(ISession session, string keywords)
    {
        IQuery query = session.CreateQuery("select p from Product p where lower(p.Name) like :keywords");
        query.SetString("keywords", keywords);
        return query;
    }
}
```

FILE: SearchProductList.hql | HqlQuery
```
select p from Product p where lower(p.Name) like :keywords
```

FILE: GetSequence.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetSequence
{
    public static IQuery GetSequence(ISession session, string name)
    {
        IQuery query = session.CreateQuery("select s from Sequence s where s.Name = :name");
        query.SetString("name", name);
        return query;
    }
}
```

FILE: GetSequence.hql | HqlQuery
```
select s from Sequence s where s.Name = :name
```

REPORT:

```json
{
  "model": "Claude Opus 4 (as served through this interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: every file uses the file-scoped namespace `Shop`, the namespace shown twice in the instructions, because entity files and query files must share one namespace. The input's Java packages (org.mybatis.jpetstore.domain / .mapper) were therefore collapsed into it; HQL constructor expressions refer to the classes as Shop.Account, Shop.Item, Shop.LineItem, Shop.Order.",
    "Query file/method/class naming: one file per query named <QueryName>.cs (plus <QueryName>.hql), each holding a public static class of the same name with the single public static method required by the shape. The class names were not fixed by the input, so the query name was reused.",
    "Because every source query assembles its result from several tables (ACCOUNT+SIGNON+PROFILE+BANNERDATA, ITEM+PRODUCT+INVENTORY, ORDERS+ORDERSTATUS), the queries are HQL `select new Shop.<Class>(...)` constructor expressions. The domain classes are mapped to their primary table only (Account->ACCOUNT, Item->ITEM, LineItem->LINEITEM, Order->ORDERS, Category->CATEGORY, Product->PRODUCT, Sequence->SEQUENCE) and the columns living in the other tables are left unmapped and filled by the constructor; the auxiliary tables are mapped by the helper classes Signon, Profile, BannerData, Inventory, OrderStatus so that the same tables are mapped as in the input.",
    "Every <class> carries schema=\"{{schema}}\" so that all generated SQL is schema qualified; the placeholder is written in the mapping attribute as allowed by rule 4.",
    "HQL cross joins (`from A a, B b where ...`) reproduce the source's INNER JOINs (SQL Server turns them into inner joins). GetItem joins INVENTORY this way; GetItemListByProduct reaches PRODUCT through the mapped many-to-one Item.Product (lazy=\"false\", so the constructor receives a loaded Product, as the source selects the product columns).",
    "Profile.MYLISTOPT / BANNEROPT are assumed to be the jpetstore single-character 'Y'/'N' columns (the Java type is boolean). They are mapped as strings and turned into booleans in HQL with `case when ... = 'Y' then true else false end`. If the columns were numeric/bit the CASE literal would have to change; no NHibernate user type is registered, so none is used.",
    "Account.Password is not selected by either source query, so it is not a constructor parameter and stays null; the caller does not read it.",
    "LineItem is mapped with OrderId as its identifier although the real key of LINEITEM is (ORDERID, LINENUM); NHibernate hbm needs a class for a composite identifier and adding one is out of scope. This is harmless here because the query builds every row through `select new Shop.LineItem(...)`, so no identity-map collapsing of the two line items of one order can occur.",
    "Order.Status (from ORDERSTATUS) and Order.LineItems are unmapped, so the ORDERS-mapped class never selects a column that ORDERS does not have; Status is supplied by the constructor from OrderStatus.",
    "Order.OrderDate is mapped as a non-nullable System.DateTime (the ORDERDATE column is not null); the other numeric columns are also mapped as non-nullable value types. decimal is used for the BigDecimal columns.",
    "GetInventoryQuantity is a single-column projection: NHibernate returns the scalar value per row rather than a one-element array, so the caller reads field `value` from that scalar. The `as value` alias was kept for fidelity with the source SQL.",
    "GetSequence was translated although it is not in the list of queries the caller runs, because SequenceMapper.xml declares it; its only parameter is the `name` used by #{name}. The write statements of the input mappers (insert/update of account, profile, signon, line item, order, sequence) have no SQL in the input and were therefore not translated.",
    "No native SQL was needed, so no SqlQuery files are present; no schema generation, session factory or configuration is included, as required.",
    "Nothing beyond this message was used: no tool was run by me or by my interface, no source or repository was consulted, and no external context (memory, saved facts, project files) was supplied."
  ]
}
```