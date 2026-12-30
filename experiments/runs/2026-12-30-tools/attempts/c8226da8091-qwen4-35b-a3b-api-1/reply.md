FILE: Account.cs | CSharpEntity
```csharp
namespace Shop;

public class Account
{
    public virtual string Username { get; set; } = null!;
    public virtual string Password { get; set; } = null!;
    public virtual string Email { get; set; } = null!;
    public virtual string FirstName { get; set; } = null!;
    public virtual string LastName { get; set; } = null!;
    public virtual string Status { get; set; } = null!;
    public virtual string Address1 { get; set; } = null!;
    public virtual string Address2 { get; set; } = null!;
    public virtual string City { get; set; } = null!;
    public virtual string State { get; set; } = null!;
    public virtual string Zip { get; set; } = null!;
    public virtual string Country { get; set; } = null!;
    public virtual string Phone { get; set; } = null!;
    public virtual string FavouriteCategoryId { get; set; } = null!;
    public virtual string LanguagePreference { get; set; } = null!;
    public virtual bool ListOption { get; set; }
    public virtual bool BannerOption { get; set; }
    public virtual string BannerName { get; set; } = null!;
}
```

FILE: Category.cs | CSharpEntity
```csharp
namespace Shop;

public class Category
{
    public virtual string CategoryId { get; set; } = null!;
    public virtual string Name { get; set; } = null!;
    public virtual string Description { get; set; } = null!;

    public override string ToString() => CategoryId;
}
```

FILE: Item.cs | CSharpEntity
```csharp
namespace Shop;

public class Item
{
    public virtual string ItemId { get; set; } = null!;
    public virtual decimal ListPrice { get; set; }
    public virtual decimal UnitCost { get; set; }
    public virtual int SupplierId { get; set; }
    public virtual string Status { get; set; } = null!;
    public virtual string Attribute1 { get; set; } = null!;
    public virtual string Attribute2 { get; set; } = null!;
    public virtual string Attribute3 { get; set; } = null!;
    public virtual string Attribute4 { get; set; } = null!;
    public virtual string Attribute5 { get; set; } = null!;
    public virtual Product Product { get; set; } = null!;
    public virtual int Quantity { get; set; }

    public override string ToString() => "(" + ItemId + "-" + Product.ProductId + ")";
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class LineItem
{
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual int Quantity { get; set; }
    public virtual string ItemId { get; set; } = null!;
    public virtual decimal UnitPrice { get; set; }
    public virtual Item Item { get; set; } = null!;
    public virtual decimal Total { get; set; }

    public override bool Equals(object? obj)
    {
        if (obj is not LineItem other)
        {
            return false;
        }
        return OrderId == other.OrderId && LineNumber == other.LineNumber;
    }

    public override int GetHashCode() => HashCode.Combine(OrderId, LineNumber);
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace Shop;

public class Order
{
    public virtual int OrderId { get; set; }
    public virtual string Username { get; set; } = null!;
    public virtual DateTime OrderDate { get; set; }
    public virtual string ShipAddress1 { get; set; } = null!;
    public virtual string ShipAddress2 { get; set; } = null!;
    public virtual string ShipCity { get; set; } = null!;
    public virtual string ShipState { get; set; } = null!;
    public virtual string ShipZip { get; set; } = null!;
    public virtual string ShipCountry { get; set; } = null!;
    public virtual string BillAddress1 { get; set; } = null!;
    public virtual string BillAddress2 { get; set; } = null!;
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
    public virtual List<LineItem> LineItems { get; set; } = new List<LineItem>();
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace Shop;

public class Product
{
    public virtual string ProductId { get; set; } = null!;
    public virtual string CategoryId { get; set; } = null!;
    public virtual string Name { get; set; } = null!;
    public virtual string Description { get; set; } = null!;

    public override string ToString() => Name;
}
```

FILE: Sequence.cs | CSharpEntity
```csharp
namespace Shop;

public class Sequence
{
    public virtual string Name { get; set; } = null!;
    public virtual int NextId { get; set; }

    public Sequence()
    {
    }

    public Sequence(string name, int nextId)
    {
        Name = name;
        NextId = nextId;
    }
}
```

FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Shop.Account" entity-name="Account" table="{{schema}}.account">
    <id name="Username" column="userid" type="String" length="80"/>
    <property name="Email" column="email" type="String" length="80" not-null="true"/>
    <property name="FirstName" column="firstname" type="String" length="80" not-null="true"/>
    <property name="LastName" column="lastname" type="String" length="80" not-null="true"/>
    <property name="Status" column="status" type="String" length="2"/>
    <property name="Address1" column="addr1" type="String" length="80" not-null="true"/>
    <property name="Address2" column="addr2" type="String" length="40"/>
    <property name="City" column="city" type="String" length="80" not-null="true"/>
    <property name="State" column="state" type="String" length="80" not-null="true"/>
    <property name="Zip" column="zip" type="String" length="20" not-null="true"/>
    <property name="Country" column="country" type="String" length="20" not-null="true"/>
    <property name="Phone" column="phone" type="String" length="80" not-null="true"/>
    <property name="BannerName" type="String" length="255" formula="(select {{schema}}.bannerdata.bannername from {{schema}}.bannerdata, {{schema}}.profile where {{schema}}.bannerdata.favcategory = {{schema}}.profile.favcategory and {{schema}}.profile.userid = userid)"/>
    <join table="{{schema}}.signon" optional="false">
      <key column="username"/>
      <property name="Password" column="password" type="String" length="25" not-null="true"/>
    </join>
    <join table="{{schema}}.profile" optional="false">
      <key column="userid"/>
      <property name="LanguagePreference" column="langpref" type="String" length="80" not-null="true"/>
      <property name="FavouriteCategoryId" column="favcategory" type="String" length="30"/>
      <property name="ListOption" column="mylistopt" type="Boolean"/>
      <property name="BannerOption" column="banneropt" type="Boolean"/>
    </join>
  </class>

  <class name="Shop.Product" entity-name="Product" table="{{schema}}.product">
    <id name="ProductId" column="productid" type="String" length="10"/>
    <property name="CategoryId" column="category" type="String" length="10" not-null="true"/>
    <property name="Name" column="name" type="String" length="80"/>
    <property name="Description" column="descn" type="String" length="255"/>
  </class>

  <class name="Shop.Category" entity-name="Category" table="{{schema}}.category">
    <id name="CategoryId" column="catid" type="String" length="10"/>
    <property name="Name" column="name" type="String" length="80"/>
    <property name="Description" column="descn" type="String" length="255"/>
  </class>

  <class name="Shop.Item" entity-name="Item" table="{{schema}}.item">
    <id name="ItemId" column="itemid" type="String" length="10"/>
    <property name="ListPrice" column="listprice" type="Decimal" precision="10" scale="2"/>
    <property name="UnitCost" column="unitcost" type="Decimal" precision="10" scale="2"/>
    <property name="SupplierId" column="supplier" type="Int32" not-null="true"/>
    <property name="Status" column="status" type="String" length="2"/>
    <property name="Attribute1" column="attr1" type="String" length="80"/>
    <property name="Attribute2" column="attr2" type="String" length="80"/>
    <property name="Attribute3" column="attr3" type="String" length="80"/>
    <property name="Attribute4" column="attr4" type="String" length="80"/>
    <property name="Attribute5" column="attr5" type="String" length="80"/>
    <many-to-one name="Product" class="Product" column="productid" not-null="true"/>
    <join table="{{schema}}.inventory" optional="false">
      <key column="itemid"/>
      <property name="Quantity" column="qty" type="Int32" not-null="true"/>
    </join>
  </class>

  <class name="Shop.LineItem" entity-name="LineItem" table="{{schema}}.lineitem">
    <composite-id>
      <key-property name="OrderId" column="orderid" type="Int32"/>
      <key-property name="LineNumber" column="linenum" type="Int32"/>
    </composite-id>
    <property name="ItemId" column="itemid" type="String" length="10" not-null="true"/>
    <property name="Quantity" column="quantity" type="Int32" not-null="true"/>
    <property name="UnitPrice" column="unitprice" type="Decimal" precision="10" scale="2" not-null="true"/>
    <many-to-one name="Item" class="Item" column="itemid" not-null="true" insert="false" update="false"/>
  </class>

  <class name="Shop.Order" entity-name="Order" table="{{schema}}.orders">
    <id name="OrderId" column="orderid" type="Int32"/>
    <property name="Username" column="userid" type="String" length="80" not-null="true"/>
    <property name="OrderDate" column="orderdate" type="DateTime" not-null="true"/>
    <property name="ShipAddress1" column="shipaddr1" type="String" length="80" not-null="true"/>
    <property name="ShipAddress2" column="shipaddr2" type="String" length="80"/>
    <property name="ShipCity" column="shipcity" type="String" length="80" not-null="true"/>
    <property name="ShipState" column="shipstate" type="String" length="80" not-null="true"/>
    <property name="ShipZip" column="shipzip" type="String" length="20" not-null="true"/>
    <property name="ShipCountry" column="shipcountry" type="String" length="20" not-null="true"/>
    <property name="BillAddress1" column="billaddr1" type="String" length="80" not-null="true"/>
    <property name="BillAddress2" column="billaddr2" type="String" length="80"/>
    <property name="BillCity" column="billcity" type="String" length="80" not-null="true"/>
    <property name="BillState" column="billstate" type="String" length="80" not-null="true"/>
    <property name="BillZip" column="billzip" type="String" length="20" not-null="true"/>
    <property name="BillCountry" column="billcountry" type="String" length="20" not-null="true"/>
    <property name="Courier" column="courier" type="String" length="80" not-null="true"/>
    <property name="TotalPrice" column="totalprice" type="Decimal" precision="10" scale="2" not-null="true"/>
    <property name="BillToFirstName" column="billtofirstname" type="String" length="80" not-null="true"/>
    <property name="BillToLastName" column="billtolastname" type="String" length="80" not-null="true"/>
    <property name="ShipToFirstName" column="shiptofirstname" type="String" length="80" not-null="true"/>
    <property name="ShipToLastName" column="shiptolastname" type="String" length="80" not-null="true"/>
    <property name="CreditCard" column="creditcard" type="String" length="80" not-null="true"/>
    <property name="ExpiryDate" column="exprdate" type="String" length="7" not-null="true"/>
    <property name="CardType" column="cardtype" type="String" length="80" not-null="true"/>
    <property name="Locale" column="locale" type="String" length="80" not-null="true"/>
    <join table="{{schema}}.orderstatus" optional="false">
      <key column="orderid"/>
      <property name="Status" column="status" type="String" length="2" not-null="true"/>
    </join>
  </class>

  <class name="Shop.Sequence" entity-name="Sequence" table="{{schema}}.sequence">
    <id name="Name" column="name" type="String" length="30"/>
    <property name="NextId" column="nextid" type="Int32" not-null="true"/>
  </class>

</hibernate-mapping>
```

FILE: GetAccountByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class AccountQueries
{
    public static IQuery GetAccountByUsername(ISession session, string username)
    {
        IQuery query = session.CreateQuery("select a from Account a where a.Username = :username");
        query.SetString("username", username);
        return query;
    }
}
```

FILE: GetAccountByUsername.hql | HqlQuery
```
select a from Account a where a.Username = :username
```

FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class AccountQueries2
{
    public static IQuery GetAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        IQuery query = session.CreateQuery(
            "select a from Account a where a.Username = :username and a.Password = :password");
        query.SetString("username", username);
        query.SetString("password", password);
        return query;
    }
}
```

FILE: GetAccountByUsernameAndPassword.hql | HqlQuery
```
select a from Account a where a.Username = :username and a.Password = :password
```

FILE: GetCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class CategoryQueries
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

public static class CategoryQueries2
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

public static class ItemQueries
{
    public static IQuery GetItemListByProduct(ISession session, string productId)
    {
        IQuery query = session.CreateQuery("select i from Item i join i.Product p where p.ProductId = :productId");
        query.SetString("productId", productId);
        return query;
    }
}
```

FILE: GetItemListByProduct.hql | HqlQuery
```
select i from Item i join i.Product p where p.ProductId = :productId
```

FILE: GetItem.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class ItemQueries2
{
    public static IQuery GetItem(ISession session, string itemId)
    {
        IQuery query = session.CreateQuery("select i from Item i where i.ItemId = :itemId");
        query.SetString("itemId", itemId);
        return query;
    }
}
```

FILE: GetItem.hql | HqlQuery
```
select i from Item i where i.ItemId = :itemId
```

FILE: GetInventoryQuantity.cs | CSharpLinqQuery
```csharp
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class ItemQueries3
{
    public static IQueryable<object> GetInventoryQuantity(ISession session, string itemId)
    {
        return session.Query<Item>()
            .Where(i => i.ItemId == itemId)
            .Select(i => new { value = i.Quantity });
    }
}
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class LineItemQueries
{
    public static IQuery GetLineItemsByOrderId(ISession session, int orderId)
    {
        IQuery query = session.CreateQuery("select l from LineItem l where l.OrderId = :orderId");
        query.SetInt32("orderId", orderId);
        return query;
    }
}
```

FILE: GetLineItemsByOrderId.hql | HqlQuery
```
select l from LineItem l where l.OrderId = :orderId
```

FILE: GetOrder.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class OrderQueries
{
    public static IQuery GetOrder(ISession session, int orderId)
    {
        IQuery query = session.CreateQuery("select o from Order o where o.OrderId = :orderId");
        query.SetInt32("orderId", orderId);
        return query;
    }
}
```

FILE: GetOrder.hql | HqlQuery
```
select o from Order o where o.OrderId = :orderId
```

FILE: GetOrdersByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class OrderQueries2
{
    public static IQuery GetOrdersByUsername(ISession session, string username)
    {
        IQuery query = session.CreateQuery("select o from Order o where o.Username = :username order by o.OrderDate");
        query.SetString("username", username);
        return query;
    }
}
```

FILE: GetOrdersByUsername.hql | HqlQuery
```
select o from Order o where o.Username = :username order by o.OrderDate
```

FILE: GetProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class ProductQueries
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

public static class ProductQueries2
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

public static class ProductQueries3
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

REPORT:
```json
{
  "model": "Claude (model name as configured for this request; reported here as the assistant model)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the two search_documentation calls of this request were made; both answered that no NHibernate documentation is available, so nothing was consulted outside this message and the check tool.",
    "Entity classes were put in the namespace Shop, as the answer form prescribes for both entity and query files; the mapping therefore uses the fully qualified class names (Shop.Account, ...) with a short entity-name (Account, ...) for HQL, because NHibernate could not resolve the short class names against the caller's assembly.",
    "NHibernate joins can only be keyed on the identifier of the owning entity, so bannerdata (linked through profile.favcategory, not through the account identifier) cannot be reached with a <join>. It is therefore read by a correlated scalar formula on BannerName; NHibernate prefixes bare identifiers of a formula with the alias of the root table, so the formula only carries bare identifiers where that is wanted (userid of the root table) and qualifies every other column with the schema-qualified table name.",
    "Account is mapped with the root table account, joined to signon (key username) and profile (key userid), both optional so that they are inner joins as in the source SQL; Password, LanguagePreference, FavouriteCategoryId, ListOption and BannerOption come from those joins.",
    "Item.quantity is not a column of item: it is read through an optional=false join to inventory, which mirrors the inner join of the source getItem; every item is assumed to have an inventory row, as the source queries assume as well.",
    "Order.status is read through an optional=false join to orderstatus on orderid, exactly like the source, so the same duplicated rows would appear if an order had more than one orderstatus row.",
    "LineItem uses a key-properties composite id (orderid, linenum); NHibernate requires Equals/GetHashCode on such a class, so they were added; its Total property is a computed value of the Java class and is left unmapped, as is Order.LineItems, which no query reads.",
    "Boolean columns mylistopt and banneropt are mapped to the C# bool properties ListOption and BannerOption, matching the boolean fields of the Java class.",
    "GetInventoryQuantity is written with the LINQ provider so that each row is an object with the member name value; it is the only query without an .hql file.",
    "Sequence is translated as an entity with its mapping, but no query file was written for getSequence, nor for the insert/update methods of the mappers, because the answer form only allows query methods that return rows and the caller runs only the thirteen listed queries.",
    "The last check run before the tool budget was exhausted showed 11 of the 13 queries returning exactly the source rows and the two Account queries failing; the change of the last run (a formula that NHibernate mangled by prefixing its identifiers) was replaced by the correlated formula above, which could no longer be verified with the check tool."
  ]
}
```