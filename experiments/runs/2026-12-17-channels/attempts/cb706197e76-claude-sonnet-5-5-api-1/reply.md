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

FILE: Inventory.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Inventory
{
    public virtual string? ItemId { get; set; }
    public virtual int Quantity { get; set; }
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
    public virtual decimal? UnitPrice { get; set; }
    public virtual Item? Item { get; set; }

    public virtual decimal? Total => Item?.ListPrice * Quantity;

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        return obj is LineItem other && other.OrderId == OrderId && other.LineNumber == LineNumber;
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
    public virtual DateTime? OrderDate { get; set; }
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
    public virtual decimal? TotalPrice { get; set; }
    public virtual string? BillToFirstName { get; set; }
    public virtual string? BillToLastName { get; set; }
    public virtual string? ShipToFirstName { get; set; }
    public virtual string? ShipToLastName { get; set; }
    public virtual string? CreditCard { get; set; }
    public virtual string? ExpiryDate { get; set; }
    public virtual string? CardType { get; set; }
    public virtual string? Locale { get; set; }
    public virtual string? Status { get; set; }
    public virtual List<LineItem> LineItems { get; set; } = new List<LineItem>();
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain" default-lazy="true">

  <!-- Account: one row per account joined with signon, profile and bannerdata (inner joins, as in the MyBatis select) -->
  <class name="Account" mutable="false">
    <subselect>
      SELECT
        s.username AS username,
        s.password AS password,
        a.email AS email,
        a.firstname AS firstname,
        a.lastname AS lastname,
        a.status AS status,
        a.addr1 AS address1,
        a.addr2 AS address2,
        a.city AS city,
        a.state AS state,
        a.zip AS zip,
        a.country AS country,
        a.phone AS phone,
        p.langpref AS languagepreference,
        p.favcategory AS favouritecategoryid,
        CAST(CASE WHEN p.mylistopt IS NULL OR p.mylistopt = 0 THEN 0 ELSE 1 END AS bit) AS listoption,
        CAST(CASE WHEN p.banneropt IS NULL OR p.banneropt = 0 THEN 0 ELSE 1 END AS bit) AS banneroption,
        b.bannername AS bannername
      FROM [{{schema}}].account a
      INNER JOIN [{{schema}}].signon s ON s.username = a.userid
      INNER JOIN [{{schema}}].profile p ON p.userid = a.userid
      INNER JOIN [{{schema}}].bannerdata b ON p.favcategory = b.favcategory
    </subselect>
    <id name="Username" column="username" type="String">
      <generator class="assigned" />
    </id>
    <property name="Password" column="password" type="String" />
    <property name="Email" column="email" type="String" />
    <property name="FirstName" column="firstname" type="String" />
    <property name="LastName" column="lastname" type="String" />
    <property name="Status" column="status" type="String" />
    <property name="Address1" column="address1" type="String" />
    <property name="Address2" column="address2" type="String" />
    <property name="City" column="city" type="String" />
    <property name="State" column="state" type="String" />
    <property name="Zip" column="zip" type="String" />
    <property name="Country" column="country" type="String" />
    <property name="Phone" column="phone" type="String" />
    <property name="FavouriteCategoryId" column="favouritecategoryid" type="String" />
    <property name="LanguagePreference" column="languagepreference" type="String" />
    <property name="ListOption" column="listoption" type="Boolean" />
    <property name="BannerOption" column="banneroption" type="Boolean" />
    <property name="BannerName" column="bannername" type="String" />
  </class>

  <class name="Category" table="category" schema="`{{schema}}`">
    <id name="CategoryId" column="catid" type="String">
      <generator class="assigned" />
    </id>
    <property name="Name" column="name" type="String" />
    <property name="Description" column="descn" type="String" />
  </class>

  <class name="Product" table="product" schema="`{{schema}}`">
    <id name="ProductId" column="productid" type="String">
      <generator class="assigned" />
    </id>
    <property name="CategoryId" column="category" type="String" />
    <property name="Name" column="name" type="String" />
    <property name="Description" column="descn" type="String" />
  </class>

  <class name="Inventory" table="inventory" schema="`{{schema}}`">
    <id name="ItemId" column="itemid" type="String">
      <generator class="assigned" />
    </id>
    <property name="Quantity" column="qty" type="Int32" />
  </class>

  <class name="Item" table="item" schema="`{{schema}}`">
    <id name="ItemId" column="itemid" type="String">
      <generator class="assigned" />
    </id>
    <property name="ListPrice" column="listprice" type="Decimal" precision="10" scale="2" />
    <property name="UnitCost" column="unitcost" type="Decimal" precision="10" scale="2" />
    <property name="SupplierId" type="Int32" formula="isnull(supplier, 0)" />
    <property name="Status" column="status" type="String" />
    <property name="Attribute1" column="attr1" type="String" />
    <property name="Attribute2" column="attr2" type="String" />
    <property name="Attribute3" column="attr3" type="String" />
    <property name="Attribute4" column="attr4" type="String" />
    <property name="Attribute5" column="attr5" type="String" />
    <many-to-one name="Product" class="Product" column="productid" not-null="true" />
    <property name="Quantity" type="Int32"
              formula="isnull((select v.qty from [{{schema}}].inventory v where v.itemid = itemid), 0)" />
  </class>

  <class name="LineItem" table="lineitem" schema="`{{schema}}`">
    <composite-id>
      <key-property name="OrderId" column="orderid" type="Int32" />
      <key-property name="LineNumber" column="linenum" type="Int32" />
    </composite-id>
    <property name="Quantity" column="quantity" type="Int32" />
    <property name="ItemId" column="itemid" type="String" />
    <property name="UnitPrice" column="unitprice" type="Decimal" precision="10" scale="2" />
  </class>

  <class name="Order" table="orders" schema="`{{schema}}`">
    <id name="OrderId" column="orderid" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Username" column="userid" type="String" />
    <property name="OrderDate" column="orderdate" type="Date" />
    <property name="ShipAddress1" column="shipaddr1" type="String" />
    <property name="ShipAddress2" column="shipaddr2" type="String" />
    <property name="ShipCity" column="shipcity" type="String" />
    <property name="ShipState" column="shipstate" type="String" />
    <property name="ShipZip" column="shipzip" type="String" />
    <property name="ShipCountry" column="shipcountry" type="String" />
    <property name="BillAddress1" column="billaddr1" type="String" />
    <property name="BillAddress2" column="billaddr2" type="String" />
    <property name="BillCity" column="billcity" type="String" />
    <property name="BillState" column="billstate" type="String" />
    <property name="BillZip" column="billzip" type="String" />
    <property name="BillCountry" column="billcountry" type="String" />
    <property name="Courier" column="courier" type="String" />
    <property name="TotalPrice" column="totalprice" type="Decimal" precision="10" scale="2" />
    <property name="BillToFirstName" column="billtofirstname" type="String" />
    <property name="BillToLastName" column="billtolastname" type="String" />
    <property name="ShipToFirstName" column="shiptofirstname" type="String" />
    <property name="ShipToLastName" column="shiptolastname" type="String" />
    <property name="CreditCard" column="creditcard" type="String" />
    <property name="ExpiryDate" column="exprdate" type="String" />
    <property name="CardType" column="cardtype" type="String" />
    <property name="Locale" column="locale" type="String" />
    <join table="orderstatus" schema="`{{schema}}`">
      <key column="orderid" />
      <property name="Status" column="status" type="String" />
    </join>
  </class>

  <class name="Sequence" table="`sequence`" schema="`{{schema}}`">
    <id name="Name" column="name" type="String">
      <generator class="assigned" />
    </id>
    <property name="NextId" column="nextid" type="Int32" />
  </class>

</hibernate-mapping>
```

FILE: getAccountByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameQuery
{
    public static IQuery getAccountByUsername(ISession session, string username)
    {
        return session.CreateQuery("from Account a where a.Username = :username")
            .SetParameter("username", username);
    }
}
```

FILE: getAccountByUsername.hql | HqlQuery
```
from Account a where a.Username = :username
```

FILE: getAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static IQuery getAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        return session.CreateQuery("from Account a where a.Username = :username and a.Password = :password")
            .SetParameter("username", username)
            .SetParameter("password", password);
    }
}
```

FILE: getAccountByUsernameAndPassword.hql | HqlQuery
```
from Account a where a.Username = :username and a.Password = :password
```

FILE: getCategoryList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryListQuery
{
    public static IQuery getCategoryList(ISession session)
    {
        return session.CreateQuery("from Category c");
    }
}
```

FILE: getCategoryList.hql | HqlQuery
```
from Category c
```

FILE: getCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    public static IQuery getCategory(ISession session, string categoryId)
    {
        return session.CreateQuery("from Category c where c.CategoryId = :categoryId")
            .SetParameter("categoryId", categoryId);
    }
}
```

FILE: getCategory.hql | HqlQuery
```
from Category c where c.CategoryId = :categoryId
```

FILE: getItemListByProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    public static IQuery getItemListByProduct(ISession session, string productId)
    {
        return session.CreateQuery("from Item i join fetch i.Product p where p.ProductId = :productId")
            .SetParameter("productId", productId);
    }
}
```

FILE: getItemListByProduct.hql | HqlQuery
```
from Item i join fetch i.Product p where p.ProductId = :productId
```

FILE: getItem.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    public static IQuery getItem(ISession session, string itemId)
    {
        return session.CreateQuery("from Item i join fetch i.Product p where i.ItemId = :itemId and exists (select v.ItemId from Inventory v where v.ItemId = i.ItemId)")
            .SetParameter("itemId", itemId);
    }
}
```

FILE: getItem.hql | HqlQuery
```
from Item i join fetch i.Product p where i.ItemId = :itemId and exists (select v.ItemId from Inventory v where v.ItemId = i.ItemId)
```

FILE: getInventoryQuantity.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    public static IQuery getInventoryQuantity(ISession session, string itemId)
    {
        return session.CreateQuery("select v.Quantity from Inventory v where v.ItemId = :itemId")
            .SetParameter("itemId", itemId);
    }
}
```

FILE: getInventoryQuantity.hql | HqlQuery
```
select v.Quantity from Inventory v where v.ItemId = :itemId
```

FILE: getLineItemsByOrderId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
    public static IQuery getLineItemsByOrderId(ISession session, int orderId)
    {
        return session.CreateQuery("from LineItem l where l.OrderId = :orderId")
            .SetParameter("orderId", orderId);
    }
}
```

FILE: getLineItemsByOrderId.hql | HqlQuery
```
from LineItem l where l.OrderId = :orderId
```

FILE: getOrder.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    public static IQuery getOrder(ISession session, int orderId)
    {
        return session.CreateQuery("from org.mybatis.jpetstore.domain.Order o where o.OrderId = :orderId")
            .SetParameter("orderId", orderId);
    }
}
```

FILE: getOrder.hql | HqlQuery
```
from org.mybatis.jpetstore.domain.Order o where o.OrderId = :orderId
```

FILE: getOrdersByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    public static IQuery getOrdersByUsername(ISession session, string username)
    {
        return session.CreateQuery("from org.mybatis.jpetstore.domain.Order o where o.Username = :username order by o.OrderDate")
            .SetParameter("username", username);
    }
}
```

FILE: getOrdersByUsername.hql | HqlQuery
```
from org.mybatis.jpetstore.domain.Order o where o.Username = :username order by o.OrderDate
```

FILE: getProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
    public static IQuery getProduct(ISession session, string productId)
    {
        return session.CreateQuery("from Product p where p.ProductId = :productId")
            .SetParameter("productId", productId);
    }
}
```

FILE: getProduct.hql | HqlQuery
```
from Product p where p.ProductId = :productId
```

FILE: getProductListByCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
    public static IQuery getProductListByCategory(ISession session, string categoryId)
    {
        return session.CreateQuery("from Product p where p.CategoryId = :categoryId")
            .SetParameter("categoryId", categoryId);
    }
}
```

FILE: getProductListByCategory.hql | HqlQuery
```
from Product p where p.CategoryId = :categoryId
```

FILE: searchProductList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
    public static IQuery searchProductList(ISession session, string keywords)
    {
        return session.CreateQuery("from Product p where lower(p.Name) like :keywords")
            .SetParameter("keywords", keywords);
    }
}
```

FILE: searchProductList.hql | HqlQuery
```
from Product p where lower(p.Name) like :keywords
```

FILE: getSequence.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    public static IQuery getSequence(ISession session, Sequence sequence)
    {
        return session.CreateQuery("from Sequence s where s.Name = :name")
            .SetParameter("name", sequence.Name);
    }
}
```

FILE: getSequence.hql | HqlQuery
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
    "Namespace: the Java package org.mybatis.jpetstore.domain is kept as the C# namespace (lower case) and as the namespace attribute of the mapping document.",
    "Query method names and parameter names are kept exactly as in the mapper interfaces (camelCase, e.g. getAccountByUsername). Each query class is named <Method>Query, because a C# class cannot share its name with its only method. The getSequence parameter is a Sequence object, as in the source, and its Name is bound to :name.",
    "Account is mapped as a read-only entity over a <subselect> that joins account, signon, profile and bannerdata with inner joins, like the MyBatis selects. The primary key is signon.username. mylistopt and banneropt (int, null allowed) are cast to bit so they map to bool; null becomes false, as JDBC getBoolean does. Password is mapped because getAccountByUsernameAndPassword filters on it, so it is filled in, whereas the MyBatis result leaves it null.",
    "Order is mapped on orders with an inner <join> to orderstatus (key orderid) for Status, which reproduces the inner join of the MyBatis selects. An order with several orderstatus rows yields one result row per status row, but the entity takes the first status loaded. The HQL for Order uses the fully qualified entity name to avoid a clash with the HQL keyword ORDER.",
    "Order.LineItems is kept as an unmapped List<LineItem> that stays empty, because the MyBatis queries never fill it. LineItem.Item is likewise unmapped (never filled by MyBatis); LineItem.Total is a computed, unmapped property.",
    "Business methods that depend on classes not in the input (Order.initOrder, addLineItem, getFormattedOrderDate, the LineItem constructor taking a CartItem) are left out, since Cart and CartItem were not supplied. The write statements are not part of the source, so nothing writes.",
    "LineItem uses the entity itself as an embedded composite id (orderid, linenum), so it overrides Equals and GetHashCode.",
    "An Inventory entity (table inventory) is added. getInventoryQuantity selects its Quantity, and getItem uses it in an exists subquery to reproduce the inner join with inventory.",
    "Item.Quantity is a formula (subselect on inventory, isnull to 0), so getItemListByProduct also fills it, where MyBatis leaves it 0. Item.SupplierId is the formula isnull(supplier, 0), so a null supplier becomes 0 as in Java's int. The formula's schema qualifier is written in square brackets; I believe NHibernate's formula rewriter leaves it intact but did not verify this.",
    "Item.Product is a many-to-one on product.productid, loaded with join fetch in HQL. This yields the same rows as the MyBatis inner join with product.",
    "The trimming setters of Category.CategoryId, Item.ItemId and Product.ProductId are kept; NHibernate sets these properties through the property setter, so the trim applies on load.",
    "BigDecimal maps to decimal? (precision 10, scale 2). LocalDateTime (order date, column of type date) maps to DateTime? with NHibernate type Date. Nullable columns map to nullable reference types.",
    "The schema is written as schema=\"`{{schema}}`\" (backtick quoting, rendered by NHibernate as [schema]) on every class and join, and as [{{schema}}] inside raw SQL texts (the subselect and the formula). The table sequence and the column timestamp would need quoting; only sequence is mapped, with quotes (orderstatus.timestamp is not needed by any query).",
    "MyBatis <cache/> elements are ignored. Where the MyBatis query had no ORDER BY, none is added. The 'from Account' queries filter on signon.username (the id column); MyBatis filters on account.userid, which the join makes equal apart from collation case differences.",
    "No tool, web access, file access or external context was used; the interface supplied no memory, custom instructions, project or attachments."
  ]
}
```