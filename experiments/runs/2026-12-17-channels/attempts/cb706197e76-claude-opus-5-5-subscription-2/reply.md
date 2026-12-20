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
    public virtual string? CategoryId { get; set; }

    public virtual string? Name { get; set; }

    public virtual string? Description { get; set; }

    public override string ToString()
    {
        return CategoryId ?? string.Empty;
    }
}
```

FILE: Item.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Item
{
    public virtual string? ItemId { get; set; }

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

    public override string ToString()
    {
        return "(" + ItemId + "-" + Product?.ProductId + ")";
    }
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
using System.Globalization;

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

    public virtual IList<LineItem> LineItems { get; set; } = new List<LineItem>();

    public virtual void AddLineItem(LineItem lineItem)
    {
        LineItems.Add(lineItem);
    }

    public virtual string FormattedOrderDate =>
        OrderDate.ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture);
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Product
{
    public virtual string? ProductId { get; set; }

    public virtual string? CategoryId { get; set; }

    public virtual string? Name { get; set; }

    public virtual string? Description { get; set; }

    public override string ToString()
    {
        return Name ?? string.Empty;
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

FILE: Account.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">
  <class name="Account" table="account" schema="{{schema}}">
    <id name="Username" column="userid" type="AnsiString" length="80">
      <generator class="assigned" />
    </id>
    <property name="Email" column="email" type="AnsiString" length="80" not-null="true" />
    <property name="FirstName" column="firstname" type="AnsiString" length="80" not-null="true" />
    <property name="LastName" column="lastname" type="AnsiString" length="80" not-null="true" />
    <property name="Status" column="status" type="AnsiString" length="2" />
    <property name="Address1" column="addr1" type="AnsiString" length="80" not-null="true" />
    <property name="Address2" column="addr2" type="AnsiString" length="40" />
    <property name="City" column="city" type="AnsiString" length="80" not-null="true" />
    <property name="State" column="state" type="AnsiString" length="80" not-null="true" />
    <property name="Zip" column="zip" type="AnsiString" length="20" not-null="true" />
    <property name="Country" column="country" type="AnsiString" length="20" not-null="true" />
    <property name="Phone" column="phone" type="AnsiString" length="80" not-null="true" />
    <property name="ListOption" type="Boolean"
              formula="(select coalesce(p.mylistopt, 0) from {{schema}}.profile p where p.userid = userid)" />
    <property name="BannerOption" type="Boolean"
              formula="(select coalesce(p.banneropt, 0) from {{schema}}.profile p where p.userid = userid)" />
    <property name="BannerName" type="AnsiString"
              formula="(select b.bannername from {{schema}}.bannerdata b where b.favcategory = (select p.favcategory from {{schema}}.profile p where p.userid = userid))" />
    <property name="BannerDataExists" access="none" type="Int32"
              formula="(select count(*) from {{schema}}.bannerdata b where b.favcategory = (select p.favcategory from {{schema}}.profile p where p.userid = userid))" />
    <join table="signon" schema="{{schema}}" optional="false">
      <key column="username" />
      <property name="Password" column="password" type="AnsiString" length="25" not-null="true" />
    </join>
    <join table="profile" schema="{{schema}}" optional="false">
      <key column="userid" />
      <property name="LanguagePreference" column="langpref" type="AnsiString" length="80" not-null="true" />
      <property name="FavouriteCategoryId" column="favcategory" type="AnsiString" length="30" />
    </join>
  </class>
</hibernate-mapping>
```

FILE: Category.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">
  <class name="Category" table="category" schema="{{schema}}">
    <id name="CategoryId" column="catid" type="AnsiString" length="10">
      <generator class="assigned" />
    </id>
    <property name="Name" column="name" type="AnsiString" length="80" />
    <property name="Description" column="descn" type="AnsiString" length="255" />
  </class>
</hibernate-mapping>
```

FILE: Item.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">
  <class name="Item" table="item" schema="{{schema}}">
    <id name="ItemId" column="itemid" type="AnsiString" length="10">
      <generator class="assigned" />
    </id>
    <property name="ListPrice" column="listprice" type="Decimal" precision="10" scale="2" />
    <property name="UnitCost" column="unitcost" type="Decimal" precision="10" scale="2" />
    <property name="SupplierId" type="Int32" formula="coalesce(supplier, 0)" />
    <property name="Status" column="status" type="AnsiString" length="2" />
    <property name="Attribute1" column="attr1" type="AnsiString" length="80" />
    <property name="Attribute2" column="attr2" type="AnsiString" length="80" />
    <property name="Attribute3" column="attr3" type="AnsiString" length="80" />
    <property name="Attribute4" column="attr4" type="AnsiString" length="80" />
    <property name="Attribute5" column="attr5" type="AnsiString" length="80" />
    <many-to-one name="Product" class="Product" column="productid" not-null="true" />
    <property name="Quantity" type="Int32"
              formula="coalesce((select v.qty from {{schema}}.inventory v where v.itemid = itemid), 0)" />
    <property name="InventoryExists" access="none" type="Int32"
              formula="(select count(*) from {{schema}}.inventory v where v.itemid = itemid)" />
  </class>
</hibernate-mapping>
```

FILE: LineItem.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">
  <class name="LineItem" table="lineitem" schema="{{schema}}">
    <composite-id>
      <key-property name="OrderId" column="orderid" type="Int32" />
      <key-property name="LineNumber" column="linenum" type="Int32" />
    </composite-id>
    <property name="ItemId" column="itemid" type="AnsiString" length="10" not-null="true" />
    <property name="Quantity" column="quantity" type="Int32" not-null="true" />
    <property name="UnitPrice" column="unitprice" type="Decimal" precision="10" scale="2" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: Order.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">
  <class name="Order" table="orders" schema="{{schema}}">
    <id name="OrderId" column="orderid" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Username" column="userid" type="AnsiString" length="80" not-null="true" />
    <property name="OrderDate" column="orderdate" type="Date" not-null="true" />
    <property name="ShipAddress1" column="shipaddr1" type="AnsiString" length="80" not-null="true" />
    <property name="ShipAddress2" column="shipaddr2" type="AnsiString" length="80" />
    <property name="ShipCity" column="shipcity" type="AnsiString" length="80" not-null="true" />
    <property name="ShipState" column="shipstate" type="AnsiString" length="80" not-null="true" />
    <property name="ShipZip" column="shipzip" type="AnsiString" length="20" not-null="true" />
    <property name="ShipCountry" column="shipcountry" type="AnsiString" length="20" not-null="true" />
    <property name="BillAddress1" column="billaddr1" type="AnsiString" length="80" not-null="true" />
    <property name="BillAddress2" column="billaddr2" type="AnsiString" length="80" />
    <property name="BillCity" column="billcity" type="AnsiString" length="80" not-null="true" />
    <property name="BillState" column="billstate" type="AnsiString" length="80" not-null="true" />
    <property name="BillZip" column="billzip" type="AnsiString" length="20" not-null="true" />
    <property name="BillCountry" column="billcountry" type="AnsiString" length="20" not-null="true" />
    <property name="Courier" column="courier" type="AnsiString" length="80" not-null="true" />
    <property name="TotalPrice" column="totalprice" type="Decimal" precision="10" scale="2" not-null="true" />
    <property name="BillToFirstName" column="billtofirstname" type="AnsiString" length="80" not-null="true" />
    <property name="BillToLastName" column="billtolastname" type="AnsiString" length="80" not-null="true" />
    <property name="ShipToFirstName" column="shiptofirstname" type="AnsiString" length="80" not-null="true" />
    <property name="ShipToLastName" column="shiptolastname" type="AnsiString" length="80" not-null="true" />
    <property name="CreditCard" column="creditcard" type="AnsiString" length="80" not-null="true" />
    <property name="ExpiryDate" column="exprdate" type="AnsiString" length="7" not-null="true" />
    <property name="CardType" column="cardtype" type="AnsiString" length="80" not-null="true" />
    <property name="Locale" column="locale" type="AnsiString" length="80" not-null="true" />
    <join table="orderstatus" schema="{{schema}}" optional="false">
      <key column="orderid" />
      <property name="Status" column="status" type="AnsiString" length="2" not-null="true" />
    </join>
  </class>
</hibernate-mapping>
```

FILE: Product.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">
  <class name="Product" table="product" schema="{{schema}}">
    <id name="ProductId" column="productid" type="AnsiString" length="10">
      <generator class="assigned" />
    </id>
    <property name="CategoryId" column="category" type="AnsiString" length="10" not-null="true" />
    <property name="Name" column="name" type="AnsiString" length="80" />
    <property name="Description" column="descn" type="AnsiString" length="255" />
  </class>
</hibernate-mapping>
```

FILE: Sequence.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">
  <class name="Sequence" table="sequence" schema="{{schema}}">
    <id name="Name" column="name" type="AnsiString" length="30">
      <generator class="assigned" />
    </id>
    <property name="NextId" column="nextid" type="Int32" not-null="true" />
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
        const string hql = "select a from Account a where a.Username = :username and a.BannerDataExists > 0";
        return session.CreateQuery(hql)
            .SetParameter("username", username, NHibernateUtil.AnsiString);
    }
}
```

FILE: getAccountByUsername.hql | HqlQuery
```
select a from Account a where a.Username = :username and a.BannerDataExists > 0
```

FILE: getAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static IQuery getAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        const string hql = "select a from Account a where a.Username = :username and a.Password = :password and a.BannerDataExists > 0";
        return session.CreateQuery(hql)
            .SetParameter("username", username, NHibernateUtil.AnsiString)
            .SetParameter("password", password, NHibernateUtil.AnsiString);
    }
}
```

FILE: getAccountByUsernameAndPassword.hql | HqlQuery
```
select a from Account a where a.Username = :username and a.Password = :password and a.BannerDataExists > 0
```

FILE: getCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    public static IQuery getCategory(ISession session, string categoryId)
    {
        const string hql = "select c from Category c where c.CategoryId = :categoryId";
        return session.CreateQuery(hql)
            .SetParameter("categoryId", categoryId, NHibernateUtil.AnsiString);
    }
}
```

FILE: getCategory.hql | HqlQuery
```
select c from Category c where c.CategoryId = :categoryId
```

FILE: getCategoryList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryListQuery
{
    public static IQuery getCategoryList(ISession session)
    {
        const string hql = "select c from Category c";
        return session.CreateQuery(hql);
    }
}
```

FILE: getCategoryList.hql | HqlQuery
```
select c from Category c
```

FILE: getItemListByProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    public static IQuery getItemListByProduct(ISession session, string productId)
    {
        const string hql = "select i from Item i inner join fetch i.Product p where i.Product.ProductId = :productId";
        return session.CreateQuery(hql)
            .SetParameter("productId", productId, NHibernateUtil.AnsiString);
    }
}
```

FILE: getItemListByProduct.hql | HqlQuery
```
select i from Item i inner join fetch i.Product p where i.Product.ProductId = :productId
```

FILE: getItem.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    public static IQuery getItem(ISession session, string itemId)
    {
        const string hql = "select i from Item i inner join fetch i.Product p where i.ItemId = :itemId and i.InventoryExists > 0";
        return session.CreateQuery(hql)
            .SetParameter("itemId", itemId, NHibernateUtil.AnsiString);
    }
}
```

FILE: getItem.hql | HqlQuery
```
select i from Item i inner join fetch i.Product p where i.ItemId = :itemId and i.InventoryExists > 0
```

FILE: getInventoryQuantity.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    public static IQuery getInventoryQuantity(ISession session, string itemId)
    {
        const string sql = "SELECT qty AS value FROM {{schema}}.inventory WHERE itemid = :itemId";
        return session.CreateSQLQuery(sql)
            .AddScalar("value", NHibernateUtil.Int32)
            .SetParameter("itemId", itemId, NHibernateUtil.AnsiString);
    }
}
```

FILE: getInventoryQuantity.sql | SqlQuery
```sql
SELECT qty AS value FROM {{schema}}.inventory WHERE itemid = :itemId
```

FILE: getLineItemsByOrderId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
    public static IQuery getLineItemsByOrderId(ISession session, int orderId)
    {
        const string hql = "select li from LineItem li where li.OrderId = :orderId";
        return session.CreateQuery(hql)
            .SetParameter("orderId", orderId, NHibernateUtil.Int32);
    }
}
```

FILE: getLineItemsByOrderId.hql | HqlQuery
```
select li from LineItem li where li.OrderId = :orderId
```

FILE: getOrder.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    public static IQueryable<Order> getOrder(ISession session, int orderId)
    {
        return session.Query<Order>()
            .Where(o => o.OrderId == orderId);
    }
}
```

FILE: getOrdersByUsername.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    public static IQueryable<Order> getOrdersByUsername(ISession session, string username)
    {
        return session.Query<Order>()
            .Where(o => o.Username == username)
            .OrderBy(o => o.OrderDate);
    }
}
```

FILE: getProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
    public static IQuery getProduct(ISession session, string productId)
    {
        const string hql = "select p from Product p where p.ProductId = :productId";
        return session.CreateQuery(hql)
            .SetParameter("productId", productId, NHibernateUtil.AnsiString);
    }
}
```

FILE: getProduct.hql | HqlQuery
```
select p from Product p where p.ProductId = :productId
```

FILE: getProductListByCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
    public static IQuery getProductListByCategory(ISession session, string categoryId)
    {
        const string hql = "select p from Product p where p.CategoryId = :categoryId";
        return session.CreateQuery(hql)
            .SetParameter("categoryId", categoryId, NHibernateUtil.AnsiString);
    }
}
```

FILE: getProductListByCategory.hql | HqlQuery
```
select p from Product p where p.CategoryId = :categoryId
```

FILE: searchProductList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
    public static IQuery searchProductList(ISession session, string keywords)
    {
        const string hql = "select p from Product p where lower(p.Name) like :keywords";
        return session.CreateQuery(hql)
            .SetParameter("keywords", keywords, NHibernateUtil.AnsiString);
    }
}
```

FILE: searchProductList.hql | HqlQuery
```
select p from Product p where lower(p.Name) like :keywords
```

FILE: getSequence.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    public static IQuery getSequence(ISession session, Sequence sequence)
    {
        const string hql = "select s from Sequence s where s.Name = :name";
        return session.CreateQuery(hql)
            .SetParameter("name", sequence.Name, NHibernateUtil.AnsiString);
    }
}
```

FILE: getSequence.hql | HqlQuery
```
select s from Sequence s where s.Name = :name
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system-supplied 'userEmail' context item (the user's email address). It was ignored and is not reproduced here.",
    "The interface supplied a description of the runtime environment (working directory, platform, shell, OS version, date). It was ignored for the translation."
  ],
  "assumptions": [
    "The C# namespace is the input's domain package, 'org.mybatis.jpetstore.domain', for the entities and the query classes.",
    "Query method names keep the input's spelling (getAccountByUsername, ...). Each method sits in its own static class named <MethodName>Query in PascalCase. The files are named after the method.",
    "Only the select statements in the excerpt are translated. The mapper interfaces' write methods (insert/update) have no statement in the excerpt, so they have no query file.",
    "The members that depend on Cart/CartItem (Order.initOrder, Order.addLineItem(CartItem), the LineItem(int, CartItem) constructor) are omitted because those classes are not part of the input. Order.AddLineItem(LineItem), Order.FormattedOrderDate and LineItem.Total are kept as unmapped members. Every public member is virtual so lazy proxies validate.",
    "Java 'implements Serializable' is dropped because entity classes may carry no attributes. The trim() in the setters of Category.categoryId, Product.productId and Item.itemId is dropped too: trimming a mapped identifier would make NHibernate report an altered identifier on flush. The columns are varchar, so values only differ if stored data has trailing blanks.",
    "Account maps table account. Table signon is a non-optional <join> on username = userid, which gives an inner join. Table profile is a non-optional <join> on userid, also an inner join. BannerName comes from a formula subquery on profile/bannerdata. The inner join to bannerdata is reproduced by an HQL condition on BannerDataExists, an extra formula property with access='none' that does not exist in the class.",
    "Account.Username is read from account.userid, which the join makes equal to signon.username. Account.Password is mapped and populated, whereas the MyBatis select leaves it null.",
    "Account.ListOption and BannerOption map profile.mylistopt/banneropt through read-only formula subqueries with coalesce(...,0). A NULL therefore yields false, as MyBatis' getBoolean does, and a non-zero int yields true through NHibernate's Boolean type conversion.",
    "Item.SupplierId (Java int, nullable column supplier) is mapped as a read-only formula coalesce(supplier, 0) so that NULL yields 0 as in MyBatis. ListPrice/UnitCost are decimal? because they are BigDecimal and nullable.",
    "Item.Quantity is a read-only formula coalesce((select qty from inventory ...), 0). getItem reproduces the inner join to inventory with the extra access='none' formula property InventoryExists > 0. In getItemListByProduct NHibernate also fills Quantity from inventory, where MyBatis leaves it 0. The rows returned are the same.",
    "Item.Product is a many-to-one on item.productid. Both item queries use 'inner join fetch' so the product (name, description, categoryId) is loaded as the MyBatis dotted aliases do.",
    "getInventoryQuantity is written as native SQL with a scalar Int32 'value', because inventory is not an entity of the input and may hold rows without an item. The caller reads it with UniqueResult<int>() or List<int>().",
    "Order maps table orders. Table orderstatus is a non-optional <join> on orderid (inner join), supplying Status. If an order has several orderstatus rows, the query still returns one result per row, as MyBatis does, but the results are the same Order instance carrying the status of the first row. The orderstatus columns linenum and timestamp are not mapped.",
    "Order.LineItems and LineItem.Item are not mapped, because the source queries never fill them: an empty list and null, as in MyBatis.",
    "The two Order queries use the LINQ provider, which sidesteps any clash between the entity name 'Order' and the HQL keyword. getOrdersByUsername orders by OrderDate as the source does; ties keep the database's order, as in the source.",
    "LineItem has a composite id (orderid, linenum) with Equals/GetHashCode overridden. UnitPrice is decimal? (BigDecimal).",
    "Order.OrderDate (Java LocalDateTime, column date) is DateTime with NHibernate type Date.",
    "getSequence takes the Sequence object as its source does and binds its Name to the :name parameter.",
    "varchar columns are mapped as AnsiString with the column length, and string parameters are bound as AnsiString. Lowercase column names are used as in the DDL.",
    "'{{schema}}' is written unbracketed in the schema attributes, formulas and SQL, and is assumed to be replaced by a plain identifier.",
    "The formulas rely on NHibernate's formula templating: unqualified column names are prefixed with the entity's table alias, while alias-qualified names (p.userid, b.favcategory, v.qty) inside the subqueries are left untouched."
  ]
}
```