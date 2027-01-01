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
    public virtual string? Status { get; set; }
    public virtual string Address1 { get; set; } = null!;
    public virtual string? Address2 { get; set; }
    public virtual string City { get; set; } = null!;
    public virtual string State { get; set; } = null!;
    public virtual string Zip { get; set; } = null!;
    public virtual string Country { get; set; } = null!;
    public virtual string Phone { get; set; } = null!;
    public virtual string LanguagePreference { get; set; } = null!;
    public virtual string? FavouriteCategoryId { get; set; }
    public virtual bool ListOption { get; set; }
    public virtual bool BannerOption { get; set; }
    public virtual BannerData? Banner { get; set; }

    public string? BannerName => Banner?.BannerName;
}
```

FILE: BannerData.cs | CSharpEntity
```csharp
namespace Shop;

public class BannerData
{
    public virtual string FavCategory { get; set; } = null!;
    public virtual string? BannerName { get; set; }
}
```

FILE: Category.cs | CSharpEntity
```csharp
namespace Shop;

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
```

FILE: Item.cs | CSharpEntity
```csharp
namespace Shop;

public class Item
{
    private string _itemId = null!;

    public virtual string ItemId
    {
        get => _itemId;
        set => _itemId = value.Trim();
    }

    public virtual Product Product { get; set; } = null!;
    public virtual decimal? ListPrice { get; set; }
    public virtual decimal? UnitCost { get; set; }
    public virtual int SupplierId { get; set; }
    public virtual string? Status { get; set; }
    public virtual string? Attribute1 { get; set; }
    public virtual string? Attribute2 { get; set; }
    public virtual string? Attribute3 { get; set; }
    public virtual string? Attribute4 { get; set; }
    public virtual string? Attribute5 { get; set; }
    public virtual int? Quantity { get; set; }
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
namespace Shop;

public class LineItem
{
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual int Quantity { get; set; }
    public virtual string ItemId { get; set; } = null!;
    public virtual decimal UnitPrice { get; set; }
    public virtual Item? Item { get; set; }

    public decimal? Total { get; set; }
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System.Globalization;

namespace Shop;

public class Order
{
    public virtual int OrderId { get; set; }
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
    public virtual IList<LineItem> LineItems { get; set; } = new List<LineItem>();

    public string FormattedOrderDate => OrderDate.ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture);
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace Shop;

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
```

FILE: Sequence.cs | CSharpEntity
```csharp
namespace Shop;

public class Sequence
{
    public virtual string Name { get; set; } = null!;
    public virtual int NextId { get; set; }
}
```

FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="Account" table="account" schema="{{schema}}">
    <id name="Username" column="userid" length="80">
      <generator class="assigned" />
    </id>
    <property name="Email" column="email" length="80" not-null="true" />
    <property name="FirstName" column="firstname" length="80" not-null="true" />
    <property name="LastName" column="lastname" length="80" not-null="true" />
    <property name="Status" column="status" length="2" />
    <property name="Address1" column="addr1" length="80" not-null="true" />
    <property name="Address2" column="addr2" length="40" />
    <property name="City" column="city" length="80" not-null="true" />
    <property name="State" column="state" length="80" not-null="true" />
    <property name="Zip" column="zip" length="20" not-null="true" />
    <property name="Country" column="country" length="20" not-null="true" />
    <property name="Phone" column="phone" length="80" not-null="true" />
    <join table="signon" schema="{{schema}}" optional="false">
      <key column="username" />
      <property name="Password" column="password" length="25" not-null="true" />
    </join>
    <join table="profile" schema="{{schema}}" optional="false">
      <key column="userid" />
      <property name="LanguagePreference" column="langpref" length="80" not-null="true" />
      <property name="FavouriteCategoryId" column="favcategory" length="30" />
      <property name="ListOption" column="mylistopt" type="numeric_boolean" />
      <property name="BannerOption" column="banneropt" type="numeric_boolean" />
      <many-to-one name="Banner" class="BannerData" column="favcategory" insert="false" update="false" />
    </join>
  </class>

  <class name="BannerData" table="bannerdata" schema="{{schema}}">
    <id name="FavCategory" column="favcategory" length="80">
      <generator class="assigned" />
    </id>
    <property name="BannerName" column="bannername" length="255" />
  </class>

  <class name="Category" table="category" schema="{{schema}}">
    <id name="CategoryId" column="catid" length="10">
      <generator class="assigned" />
    </id>
    <property name="Name" column="name" length="80" />
    <property name="Description" column="descn" length="255" />
  </class>

  <class name="Product" table="product" schema="{{schema}}">
    <id name="ProductId" column="productid" length="10">
      <generator class="assigned" />
    </id>
    <property name="CategoryId" column="category" length="10" not-null="true" />
    <property name="Name" column="name" length="80" />
    <property name="Description" column="descn" length="255" />
  </class>

  <class name="Item" table="item" schema="{{schema}}">
    <id name="ItemId" column="itemid" length="10">
      <generator class="assigned" />
    </id>
    <many-to-one name="Product" class="Product" column="productid" not-null="true" />
    <property name="ListPrice" column="listprice" precision="10" scale="2" />
    <property name="UnitCost" column="unitcost" precision="10" scale="2" />
    <property name="SupplierId" column="supplier" />
    <property name="Status" column="status" length="2" />
    <property name="Attribute1" column="attr1" length="80" />
    <property name="Attribute2" column="attr2" length="80" />
    <property name="Attribute3" column="attr3" length="80" />
    <property name="Attribute4" column="attr4" length="80" />
    <property name="Attribute5" column="attr5" length="80" />
    <join table="inventory" schema="{{schema}}" optional="true">
      <key column="itemid" />
      <property name="Quantity" column="qty" />
    </join>
  </class>

  <class name="LineItem" table="lineitem" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="OrderId" column="orderid" />
      <key-property name="LineNumber" column="linenum" />
    </composite-id>
    <property name="Quantity" column="quantity" />
    <property name="ItemId" column="itemid" length="10" />
    <property name="UnitPrice" column="unitprice" precision="10" scale="2" />
    <many-to-one name="Item" class="Item" column="itemid" insert="false" update="false" />
  </class>

  <class name="Order" table="orders" schema="{{schema}}">
    <id name="OrderId" column="orderid">
      <generator class="assigned" />
    </id>
    <property name="Username" column="userid" length="80" not-null="true" />
    <property name="OrderDate" column="orderdate" not-null="true" />
    <property name="ShipAddress1" column="shipaddr1" length="80" not-null="true" />
    <property name="ShipAddress2" column="shipaddr2" length="80" />
    <property name="ShipCity" column="shipcity" length="80" not-null="true" />
    <property name="ShipState" column="shipstate" length="80" not-null="true" />
    <property name="ShipZip" column="shipzip" length="20" not-null="true" />
    <property name="ShipCountry" column="shipcountry" length="20" not-null="true" />
    <property name="BillAddress1" column="billaddr1" length="80" not-null="true" />
    <property name="BillAddress2" column="billaddr2" length="80" />
    <property name="BillCity" column="billcity" length="80" not-null="true" />
    <property name="BillState" column="billstate" length="80" not-null="true" />
    <property name="BillZip" column="billzip" length="20" not-null="true" />
    <property name="BillCountry" column="billcountry" length="20" not-null="true" />
    <property name="Courier" column="courier" length="80" not-null="true" />
    <property name="TotalPrice" column="totalprice" precision="10" scale="2" not-null="true" />
    <property name="BillToFirstName" column="billtofirstname" length="80" not-null="true" />
    <property name="BillToLastName" column="billtolastname" length="80" not-null="true" />
    <property name="ShipToFirstName" column="shiptofirstname" length="80" not-null="true" />
    <property name="ShipToLastName" column="shiptolastname" length="80" not-null="true" />
    <property name="CreditCard" column="creditcard" length="80" not-null="true" />
    <property name="ExpiryDate" column="exprdate" length="7" not-null="true" />
    <property name="CardType" column="cardtype" length="80" not-null="true" />
    <property name="Locale" column="locale" length="80" not-null="true" />
    <bag name="LineItems" inverse="true">
      <key column="orderid" />
      <one-to-many class="LineItem" />
    </bag>
    <join table="orderstatus" schema="{{schema}}" optional="false">
      <key column="orderid" />
      <property name="Status" column="status" length="2" not-null="true" />
    </join>
  </class>

  <class name="Sequence" table="sequence" schema="{{schema}}">
    <id name="Name" column="name" length="30">
      <generator class="assigned" />
    </id>
    <property name="NextId" column="nextid" />
  </class>

</hibernate-mapping>
```

FILE: GetAccountByUsernameQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetAccountByUsernameQuery
{
    public static IQuery GetAccountByUsername(ISession session, string username)
    {
        const string hql = "select a from Account a inner join fetch a.Banner where a.Username = :username";
        return session.CreateQuery(hql).SetParameter("username", username);
    }
}
```

FILE: GetAccountByUsername.hql | HqlQuery
```hql
select a from Account a inner join fetch a.Banner where a.Username = :username
```

FILE: GetAccountByUsernameAndPasswordQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static IQuery GetAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        const string hql = "select a from Account a inner join fetch a.Banner where a.Username = :username and a.Password = :password";
        return session.CreateQuery(hql)
            .SetParameter("username", username)
            .SetParameter("password", password);
    }
}
```

FILE: GetAccountByUsernameAndPassword.hql | HqlQuery
```hql
select a from Account a inner join fetch a.Banner where a.Username = :username and a.Password = :password
```

FILE: GetCategoryQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetCategoryQuery
{
    public static IQuery GetCategory(ISession session, string categoryId)
    {
        const string hql = "select c from Category c where c.CategoryId = :categoryId";
        return session.CreateQuery(hql).SetParameter("categoryId", categoryId);
    }
}
```

FILE: GetCategory.hql | HqlQuery
```hql
select c from Category c where c.CategoryId = :categoryId
```

FILE: GetCategoryListQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetCategoryListQuery
{
    public static IQuery GetCategoryList(ISession session)
    {
        const string hql = "select c from Category c";
        return session.CreateQuery(hql);
    }
}
```

FILE: GetCategoryList.hql | HqlQuery
```hql
select c from Category c
```

FILE: GetItemListByProductQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetItemListByProductQuery
{
    public static IQuery GetItemListByProduct(ISession session, string productId)
    {
        const string hql = "select i from Item i where i.Product.ProductId = :productId";
        return session.CreateQuery(hql).SetParameter("productId", productId);
    }
}
```

FILE: GetItemListByProduct.hql | HqlQuery
```hql
select i from Item i where i.Product.ProductId = :productId
```

FILE: GetItemQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetItemQuery
{
    public static IQuery GetItem(ISession session, string itemId)
    {
        const string hql = "select i from Item i where i.ItemId = :itemId and i.Quantity is not null";
        return session.CreateQuery(hql).SetParameter("itemId", itemId);
    }
}
```

FILE: GetItem.hql | HqlQuery
```hql
select i from Item i where i.ItemId = :itemId and i.Quantity is not null
```

FILE: GetInventoryQuantityQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetInventoryQuantityQuery
{
    public static IQuery GetInventoryQuantity(ISession session, string itemId)
    {
        const string hql = "select i.Quantity from Item i where i.ItemId = :itemId and i.Quantity is not null";
        return session.CreateQuery(hql).SetParameter("itemId", itemId);
    }
}
```

FILE: GetInventoryQuantity.hql | HqlQuery
```hql
select i.Quantity from Item i where i.ItemId = :itemId and i.Quantity is not null
```

FILE: GetLineItemsByOrderIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetLineItemsByOrderIdQuery
{
    public static IQuery GetLineItemsByOrderId(ISession session, int orderId)
    {
        const string hql = "select l from LineItem l where l.OrderId = :orderId";
        return session.CreateQuery(hql).SetParameter("orderId", orderId);
    }
}
```

FILE: GetLineItemsByOrderId.hql | HqlQuery
```hql
select l from LineItem l where l.OrderId = :orderId
```

FILE: GetOrderQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetOrderQuery
{
    public static IQuery GetOrder(ISession session, int orderId)
    {
        const string hql = "select o from Shop.Order o where o.OrderId = :orderId";
        return session.CreateQuery(hql).SetParameter("orderId", orderId);
    }
}
```

FILE: GetOrder.hql | HqlQuery
```hql
select o from Shop.Order o where o.OrderId = :orderId
```

FILE: GetOrdersByUsernameQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetOrdersByUsernameQuery
{
    public static IQuery GetOrdersByUsername(ISession session, string username)
    {
        const string hql = "select o from Shop.Order o where o.Username = :username order by o.OrderDate";
        return session.CreateQuery(hql).SetParameter("username", username);
    }
}
```

FILE: GetOrdersByUsername.hql | HqlQuery
```hql
select o from Shop.Order o where o.Username = :username order by o.OrderDate
```

FILE: GetProductQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetProductQuery
{
    public static IQuery GetProduct(ISession session, string productId)
    {
        const string hql = "select p from Product p where p.ProductId = :productId";
        return session.CreateQuery(hql).SetParameter("productId", productId);
    }
}
```

FILE: GetProduct.hql | HqlQuery
```hql
select p from Product p where p.ProductId = :productId
```

FILE: GetProductListByCategoryQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetProductListByCategoryQuery
{
    public static IQuery GetProductListByCategory(ISession session, string categoryId)
    {
        const string hql = "select p from Product p where p.CategoryId = :categoryId";
        return session.CreateQuery(hql).SetParameter("categoryId", categoryId);
    }
}
```

FILE: GetProductListByCategory.hql | HqlQuery
```hql
select p from Product p where p.CategoryId = :categoryId
```

FILE: SearchProductListQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class SearchProductListQuery
{
    public static IQuery SearchProductList(ISession session, string keywords)
    {
        const string hql = "select p from Product p where lower(p.Name) like :keywords";
        return session.CreateQuery(hql).SetParameter("keywords", keywords);
    }
}
```

FILE: SearchProductList.hql | HqlQuery
```hql
select p from Product p where lower(p.Name) like :keywords
```

FILE: GetSequenceQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetSequenceQuery
{
    public static IQuery GetSequence(ISession session, string name)
    {
        const string hql = "select s from Sequence s where s.Name = :name";
        return session.CreateQuery(hql).SetParameter("name", name);
    }
}
```

FILE: GetSequence.hql | HqlQuery
```hql
select s from Sequence s where s.Name = :name
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "BannerData is an entity added by the translation (no Java class in the input) because the bannerdata table must be mapped; Account.Banner is a many-to-one on profile.favcategory, and Account.BannerName is computed from it.",
    "Account.Password is mapped from signon.password (it is not among the returned fields); the password query is filtered with a.Password = :password.",
    "Secondary tables are mapped with join elements with optional=false, which NHibernate uses as inner joins; optional=true on the inventory join gives outer-join semantics, so getItem and getInventoryQuantity filter with Quantity is not null to reproduce the inner join.",
    "The inner join to bannerdata is reproduced by inner join fetch a.Banner, which excludes accounts whose favcategory is null or has no bannerdata row.",
    "Boolean flags listOption and bannerOption are int columns; they are mapped with the numeric_boolean type (0 = false, non-zero = true). Null flag values would fail to load into a non-nullable bool; the data is assumed to have no nulls.",
    "Item.quantity is int? because the inventory join is optional; Item.supplierId is int and assumes supplier is not null, as the data is assumed to have.",
    "GetInventoryQuantity reads through Item and its inventory join; it assumes every inventory row has a matching item row, while the source reads inventory alone.",
    "For GetInventoryQuantity the HQL select has one expression, so NHibernate returns the scalar value per row rather than a one-element array; this deviates from the brief's wording that each row comes back as an array.",
    "Order status is a join on orderstatus keyed by orderid; an order with several orderstatus rows yields one duplicate Order instance per status row, matching the source row count. The Order.lineItems bag is mapped but not filled by the queries, as in the source.",
    "LineItem uses a composite id with mapped=\"true\" (the entity is its own identifier mapper); the entity has no Equals/GetHashCode override.",
    "LineItem.item is a many-to-one on itemid with insert and update disabled, since itemid is also mapped as the ItemId property.",
    "Product.categoryId and Order/Account string columns are kept as plain strings rather than many-to-one associations, as in the source.",
    "Item.itemId, Category.categoryId and Product.productId keep the Java trimming of their setters, implemented with a private backing field in the setter.",
    "Java LocalDateTime orderDate is mapped to DateTime; the date column yields midnight, as the Java mapping would.",
    "Decimal columns are mapped with precision 10 and scale 2; the Java BigDecimal fields are C# decimal or decimal?, nullable where the column is nullable.",
    "Query methods use the class names with the suffix Query (for example GetCategoryQuery) because C# forbids a member with the name of its enclosing type; the method names match the brief.",
    "Order is referenced as Shop.Order in HQL to avoid the clash between the entity name and the HQL keyword order.",
    "The getSequence query from SequenceMapper.xml is translated as GetSequence with parameter name, although the brief did not list it; the Java insert and update methods have no XML statements in the input and are not translated.",
    "Java members that are not data access are not translated: the initOrder, addLineItem and LineItem(int, CartItem) members, and the toString overrides. LineItem.Total is kept as a plain unmapped property, since the query does not fill it, as in the source.",
    "The Order.FormattedOrderDate and Account.BannerName members are computed, unmapped properties.",
    "The mapping root has namespace=\"Shop\" and no assembly attribute; the caller's build supplies the assembly. NHibernate is assumed to accept many-to-one elements inside join elements, and composite-id with mapped=\"true\".",
    "Ids use the assigned generator; no generator is needed for reads and none is configured by the caller.",
    "The schema placeholder {{schema}} is written on every table and join as the schema attribute, and no table name is quoted, since none of the table or column names mapped here is a reserved word in SQL Server 2022.",
    "Order by orderDate in GetOrdersByUsername keeps the source order; ties in orderDate may be ordered differently, as in the source.",
    "The BannerName property of Account and the LineItem Total property are not persisted; no caller query uses them for writes.",
    "No native SQL is used, so no SqlQuery file is needed; every query is HQL with a CSharpQuery file and an HqlQuery file."
  ]
}
```