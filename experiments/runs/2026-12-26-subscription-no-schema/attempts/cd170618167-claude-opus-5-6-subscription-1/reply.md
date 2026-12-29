FILE: Account.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Account
{
    /// <summary>Key of the row in ACCOUNT (USERID); the other tables are joined to it.</summary>
    public virtual string UserId { get; set; } = null!;

    /// <summary>The user name as SIGNON stores it.</summary>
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

    /// <summary>The BANNERDATA row of the favourite category.</summary>
    public virtual BannerData? BannerData { get; set; }

    /// <summary>The banner name, read from the associated BANNERDATA row.</summary>
    public virtual string? BannerName => BannerData?.BannerName;
}
```

FILE: BannerData.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class BannerData
{
    public virtual string FavouriteCategoryId { get; set; } = null!;

    public virtual string? BannerName { get; set; }
}
```

FILE: Category.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Category
{
    private string categoryId = null!;

    public virtual string CategoryId
    {
        get => categoryId;
        set => categoryId = value.Trim();
    }

    public virtual string? Name { get; set; }

    public virtual string? Description { get; set; }

    public override string? ToString() => CategoryId;
}
```

FILE: Inventory.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Inventory
{
    public virtual string ItemId { get; set; } = null!;

    public virtual int Quantity { get; set; }
}
```

FILE: Item.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Item
{
    private string itemId = null!;

    public virtual string ItemId
    {
        get => itemId;
        set => itemId = value.Trim();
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

    public override string? ToString() => "(" + ItemId + "-" + Product?.ProductId + ")";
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

    /// <summary>Not mapped: the source query does not load it either.</summary>
    public virtual Item? Item { get; set; }

    /// <summary>Not mapped: list price of the item times the quantity, null without an item.</summary>
    public virtual decimal? Total => Item?.ListPrice * Quantity;

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj)
        || (obj is LineItem other && OrderId == other.OrderId && LineNumber == other.LineNumber);

    public override int GetHashCode() => HashCode.Combine(OrderId, LineNumber);
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System.Globalization;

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

    /// <summary>Not mapped: the source queries do not load the line items.</summary>
    public virtual IList<LineItem> LineItems { get; set; } = new List<LineItem>();

    /// <summary>Not mapped: the order date as text.</summary>
    public virtual string? FormattedOrderDate =>
        OrderDate?.ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture);

    public virtual void AddLineItem(LineItem lineItem)
    {
        LineItems.Add(lineItem);
    }

    public override bool Equals(object? obj) =>
        ReferenceEquals(this, obj)
        || (obj is Order other && OrderId == other.OrderId && Status == other.Status);

    public override int GetHashCode() => HashCode.Combine(OrderId, Status);
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Product
{
    private string productId = null!;

    public virtual string ProductId
    {
        get => productId;
        set => productId = value.Trim();
    }

    public virtual string? CategoryId { get; set; }

    public virtual string? Name { get; set; }

    public virtual string? Description { get; set; }

    public override string? ToString() => Name;
}
```

FILE: Sequence.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Sequence
{
    private string name = null!;
    private int nextId;

    public Sequence()
    {
    }

    public Sequence(string name, int nextId)
    {
        this.name = name;
        this.nextId = nextId;
    }

    public virtual string Name
    {
        get => name;
        set => name = value;
    }

    public virtual int NextId
    {
        get => nextId;
        set => nextId = value;
    }
}
```

FILE: JPetStore.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">

  <class name="Account" table="ACCOUNT" schema="{{schema}}">
    <id name="UserId" column="USERID">
      <generator class="assigned" />
    </id>
    <property name="Email" column="EMAIL" />
    <property name="FirstName" column="FIRSTNAME" />
    <property name="LastName" column="LASTNAME" />
    <property name="Status" column="STATUS" />
    <property name="Address1" column="ADDR1" />
    <property name="Address2" column="ADDR2" />
    <property name="City" column="CITY" />
    <property name="State" column="STATE" />
    <property name="Zip" column="ZIP" />
    <property name="Country" column="COUNTRY" />
    <property name="Phone" column="PHONE" />
    <join table="SIGNON" schema="{{schema}}">
      <key column="USERNAME" />
      <property name="Username" column="USERNAME" insert="false" update="false" />
      <property name="Password" column="PASSWORD" />
    </join>
    <join table="PROFILE" schema="{{schema}}">
      <key column="USERID" />
      <property name="LanguagePreference" column="LANGPREF" />
      <property name="FavouriteCategoryId" column="FAVCATEGORY" />
      <property name="ListOption" column="MYLISTOPT" />
      <property name="BannerOption" column="BANNEROPT" />
      <many-to-one name="BannerData" class="BannerData" column="FAVCATEGORY" insert="false" update="false" lazy="false" />
    </join>
  </class>

  <class name="BannerData" table="BANNERDATA" schema="{{schema}}">
    <id name="FavouriteCategoryId" column="FAVCATEGORY">
      <generator class="assigned" />
    </id>
    <property name="BannerName" column="BANNERNAME" />
  </class>

  <class name="Category" table="CATEGORY" schema="{{schema}}">
    <id name="CategoryId" column="CATID">
      <generator class="assigned" />
    </id>
    <property name="Name" column="NAME" />
    <property name="Description" column="DESCN" />
  </class>

  <class name="Product" table="PRODUCT" schema="{{schema}}">
    <id name="ProductId" column="PRODUCTID">
      <generator class="assigned" />
    </id>
    <property name="CategoryId" column="CATEGORY" />
    <property name="Name" column="NAME" />
    <property name="Description" column="DESCN" />
  </class>

  <class name="Item" table="ITEM" schema="{{schema}}">
    <id name="ItemId" column="ITEMID">
      <generator class="assigned" />
    </id>
    <property name="ListPrice" column="LISTPRICE" />
    <property name="UnitCost" column="UNITCOST" />
    <property name="SupplierId" column="SUPPLIER" />
    <property name="Status" column="STATUS" />
    <property name="Attribute1" column="ATTR1" />
    <property name="Attribute2" column="ATTR2" />
    <property name="Attribute3" column="ATTR3" />
    <property name="Attribute4" column="ATTR4" />
    <property name="Attribute5" column="ATTR5" />
    <many-to-one name="Product" class="Product" column="PRODUCTID" />
    <!-- optional: an item without an inventory row is still an item of its product -->
    <join table="INVENTORY" schema="{{schema}}" optional="true">
      <key column="ITEMID" />
      <property name="Quantity" column="QTY" />
    </join>
  </class>

  <class name="Inventory" table="INVENTORY" schema="{{schema}}">
    <id name="ItemId" column="ITEMID">
      <generator class="assigned" />
    </id>
    <property name="Quantity" column="QTY" />
  </class>

  <class name="LineItem" table="LINEITEM" schema="{{schema}}">
    <composite-id>
      <key-property name="OrderId" column="ORDERID" />
      <key-property name="LineNumber" column="LINENUM" />
    </composite-id>
    <property name="ItemId" column="ITEMID" />
    <property name="Quantity" column="QUANTITY" />
    <property name="UnitPrice" column="UNITPRICE" />
  </class>

  <!-- One instance per order and status: an order with several ORDERSTATUS rows
       yields one row for each of them, as the join of the source does. -->
  <class name="Order" mutable="false">
    <subselect>
      SELECT
        BILLADDR1,
        BILLADDR2,
        BILLCITY,
        BILLCOUNTRY,
        BILLSTATE,
        BILLTOFIRSTNAME,
        BILLTOLASTNAME,
        BILLZIP,
        SHIPADDR1,
        SHIPADDR2,
        SHIPCITY,
        SHIPCOUNTRY,
        SHIPSTATE,
        SHIPTOFIRSTNAME,
        SHIPTOLASTNAME,
        SHIPZIP,
        CARDTYPE,
        COURIER,
        CREDITCARD,
        EXPRDATE,
        LOCALE,
        ORDERDATE,
        ORDERS.ORDERID,
        TOTALPRICE,
        USERID,
        STATUS
      FROM {{schema}}.ORDERS
      INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
    </subselect>
    <synchronize table="{{schema}}.ORDERS" />
    <synchronize table="{{schema}}.ORDERSTATUS" />
    <composite-id>
      <key-property name="OrderId" column="ORDERID" />
      <key-property name="Status" column="STATUS" />
    </composite-id>
    <property name="Username" column="USERID" />
    <property name="OrderDate" column="ORDERDATE" />
    <property name="ShipAddress1" column="SHIPADDR1" />
    <property name="ShipAddress2" column="SHIPADDR2" />
    <property name="ShipCity" column="SHIPCITY" />
    <property name="ShipState" column="SHIPSTATE" />
    <property name="ShipZip" column="SHIPZIP" />
    <property name="ShipCountry" column="SHIPCOUNTRY" />
    <property name="BillAddress1" column="BILLADDR1" />
    <property name="BillAddress2" column="BILLADDR2" />
    <property name="BillCity" column="BILLCITY" />
    <property name="BillState" column="BILLSTATE" />
    <property name="BillZip" column="BILLZIP" />
    <property name="BillCountry" column="BILLCOUNTRY" />
    <property name="Courier" column="COURIER" />
    <property name="TotalPrice" column="TOTALPRICE" />
    <property name="BillToFirstName" column="BILLTOFIRSTNAME" />
    <property name="BillToLastName" column="BILLTOLASTNAME" />
    <property name="ShipToFirstName" column="SHIPTOFIRSTNAME" />
    <property name="ShipToLastName" column="SHIPTOLASTNAME" />
    <property name="CreditCard" column="CREDITCARD" />
    <property name="ExpiryDate" column="EXPRDATE" />
    <property name="CardType" column="CARDTYPE" />
    <property name="Locale" column="LOCALE" />
  </class>

  <class name="Sequence" table="SEQUENCE" schema="{{schema}}">
    <id name="Name" column="NAME">
      <generator class="assigned" />
    </id>
    <property name="NextId" column="NEXTID" />
  </class>

</hibernate-mapping>
```

FILE: GetAccountByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameQuery
{
    private const string Hql = """
        select a
        from Account a
        inner join fetch a.BannerData
        where a.UserId = :username
        """;

    public static IQuery GetAccountByUsername(ISession session, string username)
    {
        return session.CreateQuery(Hql)
            .SetString("username", username);
    }
}
```

FILE: GetAccountByUsername.hql | HqlQuery
```sql
select a
from Account a
inner join fetch a.BannerData
where a.UserId = :username
```

FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    private const string Hql = """
        select a
        from Account a
        inner join fetch a.BannerData
        where a.UserId = :username
          and a.Password = :password
        """;

    public static IQuery GetAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        return session.CreateQuery(Hql)
            .SetString("username", username)
            .SetString("password", password);
    }
}
```

FILE: GetAccountByUsernameAndPassword.hql | HqlQuery
```sql
select a
from Account a
inner join fetch a.BannerData
where a.UserId = :username
  and a.Password = :password
```

FILE: GetCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    private const string Hql = """
        select c
        from Category c
        where c.CategoryId = :categoryId
        """;

    public static IQuery GetCategory(ISession session, string categoryId)
    {
        return session.CreateQuery(Hql)
            .SetString("categoryId", categoryId);
    }
}
```

FILE: GetCategory.hql | HqlQuery
```sql
select c
from Category c
where c.CategoryId = :categoryId
```

FILE: GetCategoryList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryListQuery
{
    private const string Hql = """
        select c
        from Category c
        """;

    public static IQuery GetCategoryList(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: GetCategoryList.hql | HqlQuery
```sql
select c
from Category c
```

FILE: GetItemListByProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    private const string Hql = """
        select i
        from Item i
        inner join fetch i.Product
        where i.Product.ProductId = :productId
        """;

    public static IQuery GetItemListByProduct(ISession session, string productId)
    {
        return session.CreateQuery(Hql)
            .SetString("productId", productId);
    }
}
```

FILE: GetItemListByProduct.hql | HqlQuery
```sql
select i
from Item i
inner join fetch i.Product
where i.Product.ProductId = :productId
```

FILE: GetItem.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    private const string Hql = """
        select i
        from Item i
        inner join fetch i.Product
        where i.ItemId = :itemId
          and exists (select v.ItemId from Inventory v where v.ItemId = i.ItemId)
        """;

    public static IQuery GetItem(ISession session, string itemId)
    {
        return session.CreateQuery(Hql)
            .SetString("itemId", itemId);
    }
}
```

FILE: GetItem.hql | HqlQuery
```sql
select i
from Item i
inner join fetch i.Product
where i.ItemId = :itemId
  and exists (select v.ItemId from Inventory v where v.ItemId = i.ItemId)
```

FILE: GetInventoryQuantity.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    private const string Hql = """
        select v.Quantity as value
        from Inventory v
        where v.ItemId = :itemId
        """;

    public static IQuery GetInventoryQuantity(ISession session, string itemId)
    {
        return session.CreateQuery(Hql)
            .SetString("itemId", itemId);
    }
}
```

FILE: GetInventoryQuantity.hql | HqlQuery
```sql
select v.Quantity as value
from Inventory v
where v.ItemId = :itemId
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
    private const string Hql = """
        select l
        from LineItem l
        where l.OrderId = :orderId
        """;

    public static IQuery GetLineItemsByOrderId(ISession session, int orderId)
    {
        return session.CreateQuery(Hql)
            .SetInt32("orderId", orderId);
    }
}
```

FILE: GetLineItemsByOrderId.hql | HqlQuery
```sql
select l
from LineItem l
where l.OrderId = :orderId
```

FILE: GetOrder.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    private const string Hql = """
        select o
        from Order o
        where o.OrderId = :orderId
        """;

    public static IQuery GetOrder(ISession session, int orderId)
    {
        return session.CreateQuery(Hql)
            .SetInt32("orderId", orderId);
    }
}
```

FILE: GetOrder.hql | HqlQuery
```sql
select o
from Order o
where o.OrderId = :orderId
```

FILE: GetOrdersByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    private const string Hql = """
        select o
        from Order o
        where o.Username = :username
        order by o.OrderDate
        """;

    public static IQuery GetOrdersByUsername(ISession session, string username)
    {
        return session.CreateQuery(Hql)
            .SetString("username", username);
    }
}
```

FILE: GetOrdersByUsername.hql | HqlQuery
```sql
select o
from Order o
where o.Username = :username
order by o.OrderDate
```

FILE: GetProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
    private const string Hql = """
        select p
        from Product p
        where p.ProductId = :productId
        """;

    public static IQuery GetProduct(ISession session, string productId)
    {
        return session.CreateQuery(Hql)
            .SetString("productId", productId);
    }
}
```

FILE: GetProduct.hql | HqlQuery
```sql
select p
from Product p
where p.ProductId = :productId
```

FILE: GetProductListByCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
    private const string Hql = """
        select p
        from Product p
        where p.CategoryId = :categoryId
        """;

    public static IQuery GetProductListByCategory(ISession session, string categoryId)
    {
        return session.CreateQuery(Hql)
            .SetString("categoryId", categoryId);
    }
}
```

FILE: GetProductListByCategory.hql | HqlQuery
```sql
select p
from Product p
where p.CategoryId = :categoryId
```

FILE: SearchProductList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
    private const string Hql = """
        select p
        from Product p
        where lower(p.Name) like :keywords
        """;

    public static IQuery SearchProductList(ISession session, string keywords)
    {
        return session.CreateQuery(Hql)
            .SetString("keywords", keywords);
    }
}
```

FILE: SearchProductList.hql | HqlQuery
```sql
select p
from Product p
where lower(p.Name) like :keywords
```

FILE: GetSequence.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    private const string Hql = """
        select s
        from Sequence s
        where s.Name = :name
        """;

    public static IQuery GetSequence(ISession session, string name)
    {
        return session.CreateQuery(Hql)
            .SetString("name", name);
    }
}
```

FILE: GetSequence.hql | HqlQuery
```sql
select s
from Sequence s
where s.Name = :name
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system prompt with environment details (working directory, operating system, shell, date, model name) and the e-mail address of the user's account. Apart from the model name given in this report, none of it was used for the translation."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of NHibernate and of the MyBatis source alone.",
    "The namespace of the input's domain package, org.mybatis.jpetstore.domain, is kept unchanged as the C# namespace. Property and method names are the source names in Pascal case; parameter names are unchanged.",
    "Primary keys, which the input does not state, are assumed to be: ACCOUNT.USERID, SIGNON.USERNAME, PROFILE.USERID, BANNERDATA.FAVCATEGORY, CATEGORY.CATID, PRODUCT.PRODUCTID, ITEM.ITEMID, INVENTORY.ITEMID, LINEITEM (ORDERID, LINENUM), SEQUENCE.NAME.",
    "ORDERSTATUS may hold several rows per order, and the source then returns one row for each. Order is therefore mapped read-only over a subselect that joins ORDERS and ORDERSTATUS, with the composite identifier (OrderId, Status), so every row keeps its own status. ORDERSTATUS.STATUS is assumed to be NOT NULL. Rows equal in order and status come back as the same instance, repeated.",
    "Two entity classes were added because their tables have no class in the input: BannerData (BANNERDATA) and Inventory (INVENTORY).",
    "Account has an added identifier property UserId (ACCOUNT.USERID), because Username is read from SIGNON.USERNAME as in the source and the two values may differ in case. BannerName is a read-only property that reads the associated BannerData; its setter was dropped.",
    "Account.Password is populated by both account queries, whereas the source leaves it null. The caller does not read it.",
    "Item.Quantity comes from an optional join to INVENTORY, so GetItemListByProduct also returns items without an inventory row, as the source does. It fills Quantity there, whereas the source leaves it 0; the caller does not read it in that query. GetItem requires an inventory row through an exists condition, which equals the source's inner join as long as INVENTORY.ITEMID is unique.",
    "A NULL in a column mapped to int or bool (SUPPLIER, QTY, MYLISTOPT, BANNEROPT) gives 0 or false in the entity, as with the Java primitives. BigDecimal and LocalDateTime became decimal? and DateTime?, so NULL stays null.",
    "The trimming setters of Category.categoryId, Item.itemId and Product.productId are kept with string.Trim(), which differs from Java's trim() only for control characters and Unicode white space other than the ordinary space.",
    "GetSequence is not in the list of called queries but is part of the input, so it was translated too. Its parameter is the property the source statement uses, name, instead of a Sequence object.",
    "Mapper methods without a statement in the mapper XML (the insert and update methods) were not translated, because their SQL is not in the input. The MyBatis <cache /> elements were dropped, because the caller configures no second-level cache.",
    "Cart and CartItem are not in the input, so the LineItem constructor taking a CartItem, Order.initOrder and Order.addLineItem(CartItem) were omitted. LineItem.Item, LineItem.Total, Order.LineItems and Order.FormattedOrderDate are kept unmapped; Total is computed on reading.",
    "GetOrdersByUsername orders by OrderDate alone, as the source does; the order of rows with the same date is undefined in both.",
    "The .hql files are shown in code blocks labelled sql for highlighting only; their content is HQL."
  ]
}
```