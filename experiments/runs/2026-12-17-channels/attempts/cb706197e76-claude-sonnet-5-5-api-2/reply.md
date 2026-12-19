FILE: Account.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Account
{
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
namespace org.mybatis.jpetstore.domain;

public class Category
{
    private string? _categoryId;

    public virtual string? CategoryId
    {
        get => _categoryId;
        set => _categoryId = value?.Trim();
    }

    public virtual string? Name { get; set; }
    public virtual string? Description { get; set; }

    public override string? ToString()
    {
        return CategoryId;
    }
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Product
{
    private string? _productId;

    public virtual string? ProductId
    {
        get => _productId;
        set => _productId = value?.Trim();
    }

    public virtual string? CategoryId { get; set; }
    public virtual string? Name { get; set; }
    public virtual string? Description { get; set; }

    public override string? ToString()
    {
        return Name;
    }
}
```

FILE: Item.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Item
{
    private string? _itemId;

    public virtual string? ItemId
    {
        get => _itemId;
        set => _itemId = value?.Trim();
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
    public virtual Product? Product { get; set; }
    public virtual int Quantity { get; set; }

    public override string? ToString()
    {
        return "(" + ItemId + "-" + Product?.ProductId + ")";
    }
}
```

FILE: Inventory.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Inventory
{
    public virtual string? ItemId { get; set; }
    public virtual int Quantity { get; set; }
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class LineItem
{
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual int Quantity { get; set; }
    public virtual string? ItemId { get; set; }
    public virtual decimal UnitPrice { get; set; }

    // Not mapped: the source queries never fill it.
    public virtual Item? Item { get; set; }

    // Not mapped: derived from Item and Quantity, as in the source.
    public virtual decimal? Total
    {
        get
        {
            return Item?.ListPrice * Quantity;
        }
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
        return OrderId == other.OrderId && LineNumber == other.LineNumber;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(OrderId, LineNumber);
    }
}
```

FILE: Order.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Order
{
    public virtual int OrderId { get; set; }
    public virtual string? Username { get; set; }
    public virtual DateTime OrderDate { get; set; }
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

    // Not mapped: the source queries never fill it.
    public virtual IList<LineItem> LineItems { get; set; } = new List<LineItem>();

    public virtual void AddLineItem(LineItem lineItem)
    {
        LineItems.Add(lineItem);
    }

    public virtual string FormattedOrderDate
    {
        get
        {
            return OrderDate.ToString("yyyy/MM/dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
        }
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

    public Sequence(string? name, int nextId)
    {
        Name = name;
        NextId = nextId;
    }

    public virtual string? Name { get; set; }
    public virtual int NextId { get; set; }
}
```

FILE: Mappings.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain" schema="{{schema}}" default-lazy="true">

  <!-- Account: one entity over profile (root), account, signon; only accounts whose
       favourite category has a bannerdata row are visible (inner join of the source). -->
  <class name="Account" table="profile" schema="{{schema}}" mutable="false"
         where="exists (select b.favcategory from {{schema}}.bannerdata b where b.favcategory = favcategory)">
    <id name="Username" column="userid" type="String">
      <generator class="assigned" />
    </id>
    <property name="LanguagePreference" column="langpref" />
    <property name="FavouriteCategoryId" column="favcategory" />
    <property name="ListOption" formula="isnull(mylistopt, 0)" type="Boolean" />
    <property name="BannerOption" formula="isnull(banneropt, 0)" type="Boolean" />
    <property name="BannerName" formula="(select b.bannername from {{schema}}.bannerdata b where b.favcategory = favcategory)" type="String" />
    <join table="account" schema="{{schema}}">
      <key column="userid" />
      <property name="Email" column="email" />
      <property name="FirstName" column="firstname" />
      <property name="LastName" column="lastname" />
      <property name="Status" column="status" />
      <property name="Address1" column="addr1" />
      <property name="Address2" column="addr2" />
      <property name="City" column="city" />
      <property name="State" column="state" />
      <property name="Zip" column="zip" />
      <property name="Country" column="country" />
      <property name="Phone" column="phone" />
    </join>
    <join table="signon" schema="{{schema}}">
      <key column="username" />
      <property name="Password" column="password" />
    </join>
  </class>

  <class name="Category" table="category" schema="{{schema}}" mutable="false">
    <id name="CategoryId" column="catid" type="String">
      <generator class="assigned" />
    </id>
    <property name="Name" column="name" />
    <property name="Description" column="descn" />
  </class>

  <class name="Product" table="product" schema="{{schema}}" mutable="false">
    <id name="ProductId" column="productid" type="String">
      <generator class="assigned" />
    </id>
    <property name="CategoryId" column="category" />
    <property name="Name" column="name" />
    <property name="Description" column="descn" />
  </class>

  <class name="Item" table="item" schema="{{schema}}" mutable="false">
    <id name="ItemId" column="itemid" type="String">
      <generator class="assigned" />
    </id>
    <property name="ListPrice" column="listprice" />
    <property name="UnitCost" column="unitcost" />
    <property name="SupplierId" formula="isnull(supplier, 0)" type="Int32" />
    <property name="Status" column="status" />
    <property name="Attribute1" column="attr1" />
    <property name="Attribute2" column="attr2" />
    <property name="Attribute3" column="attr3" />
    <property name="Attribute4" column="attr4" />
    <property name="Attribute5" column="attr5" />
    <many-to-one name="Product" class="Product" column="productid" lazy="false" />
    <property name="Quantity" formula="isnull((select v.qty from {{schema}}.inventory v where v.itemid = itemid), 0)" type="Int32" />
  </class>

  <class name="Inventory" table="inventory" schema="{{schema}}" mutable="false">
    <id name="ItemId" column="itemid" type="String">
      <generator class="assigned" />
    </id>
    <property name="Quantity" column="qty" />
  </class>

  <class name="LineItem" table="lineitem" schema="{{schema}}" mutable="false">
    <composite-id>
      <key-property name="OrderId" column="orderid" />
      <key-property name="LineNumber" column="linenum" />
    </composite-id>
    <property name="ItemId" column="itemid" />
    <property name="Quantity" column="quantity" />
    <property name="UnitPrice" column="unitprice" />
  </class>

  <class name="Order" table="orders" schema="{{schema}}" mutable="false">
    <id name="OrderId" column="orderid" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Username" column="userid" />
    <property name="OrderDate" column="orderdate" type="Date" />
    <property name="ShipAddress1" column="shipaddr1" />
    <property name="ShipAddress2" column="shipaddr2" />
    <property name="ShipCity" column="shipcity" />
    <property name="ShipState" column="shipstate" />
    <property name="ShipZip" column="shipzip" />
    <property name="ShipCountry" column="shipcountry" />
    <property name="BillAddress1" column="billaddr1" />
    <property name="BillAddress2" column="billaddr2" />
    <property name="BillCity" column="billcity" />
    <property name="BillState" column="billstate" />
    <property name="BillZip" column="billzip" />
    <property name="BillCountry" column="billcountry" />
    <property name="Courier" column="courier" />
    <property name="TotalPrice" column="totalprice" />
    <property name="BillToFirstName" column="billtofirstname" />
    <property name="BillToLastName" column="billtolastname" />
    <property name="ShipToFirstName" column="shiptofirstname" />
    <property name="ShipToLastName" column="shiptolastname" />
    <property name="CreditCard" column="creditcard" />
    <property name="ExpiryDate" column="exprdate" />
    <property name="CardType" column="cardtype" />
    <property name="Locale" column="locale" />
    <join table="orderstatus" schema="{{schema}}">
      <key column="orderid" />
      <property name="Status" column="status" />
    </join>
  </class>

  <class name="Sequence" table="`sequence`" schema="{{schema}}" mutable="false">
    <id name="Name" column="name" type="String">
      <generator class="assigned" />
    </id>
    <property name="NextId" column="nextid" />
  </class>

</hibernate-mapping>
```

FILE: GetAccountByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameQuery
{
    public static IQuery GetAccountByUsername(ISession session, string username)
    {
        var hql = "from Account a where a.Username = :username";
        return session.CreateQuery(hql)
            .SetParameter("username", username);
    }
}
```

FILE: GetAccountByUsername.hql | HqlQuery
```
from Account a where a.Username = :username
```

FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static IQuery GetAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        var hql = "from Account a where a.Username = :username and a.Password = :password";
        return session.CreateQuery(hql)
            .SetParameter("username", username)
            .SetParameter("password", password);
    }
}
```

FILE: GetAccountByUsernameAndPassword.hql | HqlQuery
```
from Account a where a.Username = :username and a.Password = :password
```

FILE: GetCategoryList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryListQuery
{
    public static IQuery GetCategoryList(ISession session)
    {
        var hql = "from Category c";
        return session.CreateQuery(hql);
    }
}
```

FILE: GetCategoryList.hql | HqlQuery
```
from Category c
```

FILE: GetCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    public static IQuery GetCategory(ISession session, string categoryId)
    {
        var hql = "from Category c where c.CategoryId = :categoryId";
        return session.CreateQuery(hql)
            .SetParameter("categoryId", categoryId);
    }
}
```

FILE: GetCategory.hql | HqlQuery
```
from Category c where c.CategoryId = :categoryId
```

FILE: GetItemListByProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    public static IQuery GetItemListByProduct(ISession session, string productId)
    {
        var hql = "from Item i where i.Product.ProductId = :productId";
        return session.CreateQuery(hql)
            .SetParameter("productId", productId);
    }
}
```

FILE: GetItemListByProduct.hql | HqlQuery
```
from Item i where i.Product.ProductId = :productId
```

FILE: GetItem.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    public static IQuery GetItem(ISession session, string itemId)
    {
        var hql = "from Item i where i.ItemId = :itemId and exists (select v.ItemId from Inventory v where v.ItemId = i.ItemId)";
        return session.CreateQuery(hql)
            .SetParameter("itemId", itemId);
    }
}
```

FILE: GetItem.hql | HqlQuery
```
from Item i where i.ItemId = :itemId and exists (select v.ItemId from Inventory v where v.ItemId = i.ItemId)
```

FILE: GetInventoryQuantity.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    public static IQuery GetInventoryQuantity(ISession session, string itemId)
    {
        var hql = "select v.Quantity from Inventory v where v.ItemId = :itemId";
        return session.CreateQuery(hql)
            .SetParameter("itemId", itemId);
    }
}
```

FILE: GetInventoryQuantity.hql | HqlQuery
```
select v.Quantity from Inventory v where v.ItemId = :itemId
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
    public static IQuery GetLineItemsByOrderId(ISession session, int orderId)
    {
        var hql = "from LineItem li where li.OrderId = :orderId";
        return session.CreateQuery(hql)
            .SetParameter("orderId", orderId);
    }
}
```

FILE: GetLineItemsByOrderId.hql | HqlQuery
```
from LineItem li where li.OrderId = :orderId
```

FILE: GetOrder.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    public static IQuery GetOrder(ISession session, int orderId)
    {
        var hql = "from Order o where o.OrderId = :orderId";
        return session.CreateQuery(hql)
            .SetParameter("orderId", orderId);
    }
}
```

FILE: GetOrder.hql | HqlQuery
```
from Order o where o.OrderId = :orderId
```

FILE: GetOrdersByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    public static IQuery GetOrdersByUsername(ISession session, string username)
    {
        var hql = "from Order o where o.Username = :username order by o.OrderDate";
        return session.CreateQuery(hql)
            .SetParameter("username", username);
    }
}
```

FILE: GetOrdersByUsername.hql | HqlQuery
```
from Order o where o.Username = :username order by o.OrderDate
```

FILE: GetProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
    public static IQuery GetProduct(ISession session, string productId)
    {
        var hql = "from Product p where p.ProductId = :productId";
        return session.CreateQuery(hql)
            .SetParameter("productId", productId);
    }
}
```

FILE: GetProduct.hql | HqlQuery
```
from Product p where p.ProductId = :productId
```

FILE: GetProductListByCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
    public static IQuery GetProductListByCategory(ISession session, string categoryId)
    {
        var hql = "from Product p where p.CategoryId = :categoryId";
        return session.CreateQuery(hql)
            .SetParameter("categoryId", categoryId);
    }
}
```

FILE: GetProductListByCategory.hql | HqlQuery
```
from Product p where p.CategoryId = :categoryId
```

FILE: SearchProductList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
    public static IQuery SearchProductList(ISession session, string keywords)
    {
        var hql = "from Product p where lower(p.Name) like :keywords";
        return session.CreateQuery(hql)
            .SetParameter("keywords", keywords);
    }
}
```

FILE: SearchProductList.hql | HqlQuery
```
from Product p where lower(p.Name) like :keywords
```

FILE: GetSequence.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    public static IQuery GetSequence(ISession session, string name)
    {
        var hql = "from Sequence s where s.Name = :name";
        return session.CreateQuery(hql)
            .SetParameter("name", name);
    }
}
```

FILE: GetSequence.hql | HqlQuery
```
from Sequence s where s.Name = :name
```

REPORT:

```json
{
  "model": "Claude (Anthropic), Claude Opus 4 family",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace of the entity and query files is the namespace of the Java input, org.mybatis.jpetstore.domain, kept literally. The hbm.xml root carries this namespace and has no assembly attribute.",
    "Java property names are written in PascalCase in C# (username -> Username, address1 -> Address1, ...). Query methods are PascalCase too (getItem -> GetItem). Each query class is named <Method>Query because a class cannot contain a member with its own name. Parameter names keep the camelCase names of the source.",
    "getSequence takes a Sequence object in the Java interface, but its statement binds only #{name}. I made the parameter 'string name'.",
    "Account is one entity over four tables. The root table is profile; account and signon are inner <join>s on the user id. The bannerdata inner join, whose key is profile.favcategory, is written as a class-level 'where exists(...)' filter plus a formula for BannerName. Accounts without a bannerdata row for their favourite category are therefore not returned, as in the source. This relies on NHibernate qualifying unqualified column names in formulas and where fragments with the root alias.",
    "The source selects no password column, so MyBatis leaves Account.Password null. The mapping loads SIGNON.PASSWORD into Password; this is the one deliberate difference in returned values.",
    "Boolean properties from the nullable int columns mylistopt and banneropt use formula isnull(col,0) with type Boolean (non-zero = true, null = false, like MyBatis for a primitive boolean). I assume BooleanType reads an int value through Convert.ToBoolean. Item.SupplierId uses isnull(supplier,0) the same way.",
    "Item.Quantity is a read-only formula over inventory, defaulting to 0. getItemListByProduct therefore also fills Quantity, where MyBatis leaves 0. getItem keeps the inner join on inventory through an exists subquery over an additional entity, Inventory, which is also used by getInventoryQuantity (the source reads the inventory table directly).",
    "Item.Product is a many-to-one to Product (column productid, lazy=false). It replaces the dotted aliases product.productId, product.name, ... of the source.",
    "Order.Status comes from an inner <join> on orderstatus (key orderid). As in the source's inner join, an order with several orderstatus rows appears once per row in a result list. The timestamp column of orderstatus is not mapped because no property uses it.",
    "Order.OrderDate is a DateTime mapped with type Date (SQL Server date column). The Java LocalDateTime is represented as DateTime.",
    "Order.LineItems, LineItem.Item and LineItem.Total are unmapped, as the source queries never fill them. The behaviour that depends on classes not in the input (Cart, CartItem, Order.initOrder, the LineItem(int, CartItem) constructor) is left out.",
    "LineItem has a composite id (orderid, linenum) declared as composite-id on the entity itself, so it overrides Equals and GetHashCode.",
    "The setters of Category.CategoryId, Product.ProductId and Item.ItemId trim their value, as the Java setters do.",
    "All classes are mutable=false because only the read queries are translated. The write statements were already dropped from the input.",
    "The table sequence is mapped with a quoted table name (`sequence`) to be safe against keyword clashes. The HQL entity name 'Order' is used unrenamed, assuming the HQL parser accepts the keyword as an entity name after 'from'.",
    "Parameters are bound with SetParameter on named HQL parameters. Collation differences between HSQLDB and the SQL Server default are ignored.",
    "My interface supplied no tools, no memory, no custom instructions and no files; none were used."
  ]
}
```