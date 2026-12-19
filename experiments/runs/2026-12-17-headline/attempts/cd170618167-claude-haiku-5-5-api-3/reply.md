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

    public override string ToString() => CategoryId ?? string.Empty;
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
    public virtual int? Quantity { get; set; }

    public override string ToString() => "(" + ItemId + "-" + Product?.ProductId + ")";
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

    public override bool Equals(object? obj) =>
        obj is LineItem other && OrderId == other.OrderId && LineNumber == other.LineNumber;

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

    public virtual string FormattedOrderDate =>
        OrderDate.ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture);

    public virtual void AddLineItem(LineItem lineItem) => LineItems.Add(lineItem);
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

    public override string ToString() => Name ?? string.Empty;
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
  <class name="Account" table="ACCOUNT" schema="{{schema}}">
    <id name="Username" column="USERID" type="string">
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
      <property name="Password" column="PASSWORD" />
    </join>
    <join table="PROFILE" schema="{{schema}}">
      <key column="USERID" />
      <property name="LanguagePreference" column="LANGPREF" />
      <property name="FavouriteCategoryId" column="FAVCATEGORY" />
      <property name="ListOption" column="MYLISTOPT" type="boolean" />
      <property name="BannerOption" column="BANNEROPT" type="boolean" />
    </join>
  </class>
</hibernate-mapping>
```

FILE: Category.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">
  <class name="Category" table="CATEGORY" schema="{{schema}}">
    <id name="CategoryId" column="CATID" type="string">
      <generator class="assigned" />
    </id>
    <property name="Name" column="NAME" />
    <property name="Description" column="DESCN" />
  </class>
</hibernate-mapping>
```

FILE: Item.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">
  <class name="Item" table="ITEM" schema="{{schema}}">
    <id name="ItemId" column="ITEMID" type="string">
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
    <join table="INVENTORY" schema="{{schema}}" optional="true">
      <key column="ITEMID" />
      <property name="Quantity" column="QTY" />
    </join>
  </class>
</hibernate-mapping>
```

FILE: LineItem.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">
  <class name="LineItem" table="LINEITEM" schema="{{schema}}">
    <composite-id>
      <key-property name="OrderId" column="ORDERID" />
      <key-property name="LineNumber" column="LINENUM" />
    </composite-id>
    <property name="Quantity" column="QUANTITY" />
    <property name="ItemId" column="ITEMID" />
    <property name="UnitPrice" column="UNITPRICE" />
  </class>
</hibernate-mapping>
```

FILE: Order.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">
  <class name="Order" table="ORDERS" schema="{{schema}}">
    <id name="OrderId" column="ORDERID" type="int">
      <generator class="assigned" />
    </id>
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
    <join table="ORDERSTATUS" schema="{{schema}}">
      <key column="ORDERID" />
      <property name="Status" column="STATUS" />
    </join>
  </class>
</hibernate-mapping>
```

FILE: Product.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">
  <class name="Product" table="PRODUCT" schema="{{schema}}">
    <id name="ProductId" column="PRODUCTID" type="string">
      <generator class="assigned" />
    </id>
    <property name="CategoryId" column="CATEGORY" />
    <property name="Name" column="NAME" />
    <property name="Description" column="DESCN" />
  </class>
</hibernate-mapping>
```

FILE: Sequence.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">
  <class name="Sequence" table="SEQUENCE" schema="{{schema}}">
    <id name="Name" column="NAME" type="string">
      <generator class="assigned" />
    </id>
    <property name="NextId" column="NEXTID" />
  </class>
</hibernate-mapping>
```

FILE: getAccountByUsername.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class AccountMapper_getAccountByUsername
{
    public static IQuery getAccountByUsername(ISession session, string username)
    {
        return session.CreateSQLQuery(@"SELECT
  SIGNON.USERNAME AS Username,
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
  PROFILE.LANGPREF AS LanguagePreference,
  PROFILE.FAVCATEGORY AS FavouriteCategoryId,
  PROFILE.MYLISTOPT AS ListOption,
  PROFILE.BANNEROPT AS BannerOption,
  BANNERDATA.BANNERNAME AS BannerName
FROM {{schema}}.ACCOUNT
INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = :username")
            .SetResultTransformer(Transformers.AliasToBean(typeof(Account)))
            .SetParameter("username", username);
    }
}
```

FILE: getAccountByUsername.sql | SqlQuery
```sql
SELECT
  SIGNON.USERNAME AS Username,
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
  PROFILE.LANGPREF AS LanguagePreference,
  PROFILE.FAVCATEGORY AS FavouriteCategoryId,
  PROFILE.MYLISTOPT AS ListOption,
  PROFILE.BANNEROPT AS BannerOption,
  BANNERDATA.BANNERNAME AS BannerName
FROM {{schema}}.ACCOUNT
INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = :username
```

FILE: getAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class AccountMapper_getAccountByUsernameAndPassword
{
    public static IQuery getAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        return session.CreateSQLQuery(@"SELECT
  SIGNON.USERNAME AS Username,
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
  PROFILE.LANGPREF AS LanguagePreference,
  PROFILE.FAVCATEGORY AS FavouriteCategoryId,
  PROFILE.MYLISTOPT AS ListOption,
  PROFILE.BANNEROPT AS BannerOption,
  BANNERDATA.BANNERNAME AS BannerName
FROM {{schema}}.ACCOUNT
INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = :username
  AND SIGNON.PASSWORD = :password")
            .SetResultTransformer(Transformers.AliasToBean(typeof(Account)))
            .SetParameter("username", username)
            .SetParameter("password", password);
    }
}
```

FILE: getAccountByUsernameAndPassword.sql | SqlQuery
```sql
SELECT
  SIGNON.USERNAME AS Username,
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
  PROFILE.LANGPREF AS LanguagePreference,
  PROFILE.FAVCATEGORY AS FavouriteCategoryId,
  PROFILE.MYLISTOPT AS ListOption,
  PROFILE.BANNEROPT AS BannerOption,
  BANNERDATA.BANNERNAME AS BannerName
FROM {{schema}}.ACCOUNT
INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = :username
  AND SIGNON.PASSWORD = :password
```

FILE: getCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class CategoryMapper_getCategory
{
    public static IQuery getCategory(ISession session, string categoryId)
    {
        return session.CreateQuery("from Category c where c.CategoryId = :categoryId")
            .SetParameter("categoryId", categoryId);
    }
}
```

FILE: getCategory.hql | HqlQuery
```hql
from Category c where c.CategoryId = :categoryId
```

FILE: getCategoryList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class CategoryMapper_getCategoryList
{
    public static IQuery getCategoryList(ISession session)
    {
        return session.CreateQuery("from Category c");
    }
}
```

FILE: getCategoryList.hql | HqlQuery
```hql
from Category c
```

FILE: getItemListByProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class ItemMapper_getItemListByProduct
{
    public static IQuery getItemListByProduct(ISession session, string productId)
    {
        return session.CreateQuery("from Item i join fetch i.Product p where p.ProductId = :productId")
            .SetParameter("productId", productId);
    }
}
```

FILE: getItemListByProduct.hql | HqlQuery
```hql
from Item i join fetch i.Product p where p.ProductId = :productId
```

FILE: getItem.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class ItemMapper_getItem
{
    public static IQuery getItem(ISession session, string itemId)
    {
        return session.CreateQuery("from Item i join fetch i.Product p where i.ItemId = :itemId and i.Quantity is not null")
            .SetParameter("itemId", itemId);
    }
}
```

FILE: getItem.hql | HqlQuery
```hql
from Item i join fetch i.Product p where i.ItemId = :itemId and i.Quantity is not null
```

FILE: getInventoryQuantity.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class ItemMapper_getInventoryQuantity
{
    public static IQuery getInventoryQuantity(ISession session, string itemId)
    {
        return session.CreateSQLQuery(@"SELECT QTY AS value
FROM {{schema}}.INVENTORY
WHERE ITEMID = :itemId")
            .AddScalar("value", NHibernateUtil.Int32)
            .SetParameter("itemId", itemId);
    }
}
```

FILE: getInventoryQuantity.sql | SqlQuery
```sql
SELECT QTY AS value
FROM {{schema}}.INVENTORY
WHERE ITEMID = :itemId
```

FILE: getLineItemsByOrderId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class LineItemMapper_getLineItemsByOrderId
{
    public static IQuery getLineItemsByOrderId(ISession session, int orderId)
    {
        return session.CreateQuery("from LineItem l where l.OrderId = :orderId")
            .SetParameter("orderId", orderId);
    }
}
```

FILE: getLineItemsByOrderId.hql | HqlQuery
```hql
from LineItem l where l.OrderId = :orderId
```

FILE: getOrdersByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class OrderMapper_getOrdersByUsername
{
    public static IQuery getOrdersByUsername(ISession session, string username)
    {
        return session.CreateQuery("from Order o where o.Username = :username order by o.OrderDate")
            .SetParameter("username", username);
    }
}
```

FILE: getOrdersByUsername.hql | HqlQuery
```hql
from Order o where o.Username = :username order by o.OrderDate
```

FILE: getOrder.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class OrderMapper_getOrder
{
    public static IQuery getOrder(ISession session, int orderId)
    {
        return session.CreateQuery("from Order o where o.OrderId = :orderId")
            .SetParameter("orderId", orderId);
    }
}
```

FILE: getOrder.hql | HqlQuery
```hql
from Order o where o.OrderId = :orderId
```

FILE: getProductListByCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class ProductMapper_getProductListByCategory
{
    public static IQuery getProductListByCategory(ISession session, string categoryId)
    {
        return session.CreateQuery("from Product p where p.CategoryId = :categoryId")
            .SetParameter("categoryId", categoryId);
    }
}
```

FILE: getProductListByCategory.hql | HqlQuery
```hql
from Product p where p.CategoryId = :categoryId
```

FILE: getProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class ProductMapper_getProduct
{
    public static IQuery getProduct(ISession session, string productId)
    {
        return session.CreateQuery("from Product p where p.ProductId = :productId")
            .SetParameter("productId", productId);
    }
}
```

FILE: getProduct.hql | HqlQuery
```hql
from Product p where p.ProductId = :productId
```

FILE: searchProductList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class ProductMapper_searchProductList
{
    public static IQuery searchProductList(ISession session, string keywords)
    {
        return session.CreateQuery("from Product p where lower(p.Name) like :keywords")
            .SetParameter("keywords", keywords);
    }
}
```

FILE: searchProductList.hql | HqlQuery
```hql
from Product p where lower(p.Name) like :keywords
```

FILE: getSequence.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class SequenceMapper_getSequence
{
    public static IQuery getSequence(ISession session, Sequence sequence)
    {
        return session.CreateQuery("from Sequence s where s.Name = :name")
            .SetParameter("name", sequence.Name);
    }
}
```

FILE: getSequence.hql | HqlQuery
```hql
from Sequence s where s.Name = :name
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not verifiable from inside this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity namespace is org.mybatis.jpetstore.domain, the input's package, kept as is in all C# files and in the hbm namespace attribute. Hbm files carry no assembly attribute.",
    "Cart and CartItem are not part of the input. LineItem(int, CartItem), Order.initOrder and Order.addLineItem(CartItem) are omitted because they cannot be translated without those classes. Order.AddLineItem(LineItem) is kept.",
    "Java Serializable and serialVersionUID are dropped; they have no role in NHibernate mapping.",
    "Write statements are not translated, as in the input excerpts, which already leave them out.",
    "Java BigDecimal maps to decimal?, int to int, LocalDateTime to DateTime (NHibernate 5.7 has no LocalDateTime mapping), and String to string?. Columns are assumed to be BIT for MYLISTOPT and BANNEROPT, and INT for SUPPLIER, QTY, NEXTID, LINENUM and QUANTITY.",
    "Password is mapped through the SIGNON join, so Get-loads fill it. The two Account queries do not select PASSWORD, so their results leave Password null, as MyBatis does.",
    "Account is mapped to ACCOUNT with inner joins to SIGNON and PROFILE (the key join semantics match the original INNER JOINs). BANNERDATA is joined on PROFILE.FAVCATEGORY, which is not the key of PROFILE, and an NHibernate join cannot express that. The two Account queries are therefore native SQL with the same INNER JOINs and aliases equal to the property names, bound with Transformers.AliasToBean(typeof(Account)). BannerName is not mapped.",
    "Trimming of CategoryId, ItemId and ProductId, which the Java setters apply, is kept as a null-safe setter on a private backing field. The Java setters would throw on null.",
    "Item.Product is a many-to-one on PRODUCTID. Quantity is read from INVENTORY through an optional join, so items without an inventory row are returned as the original getItemListByProduct returns them. Quantity is therefore int? and null instead of 0 for such items. getItem adds 'i.Quantity is not null' to keep the original inner join on INVENTORY.",
    "getItemListByProduct and getItem use join fetch on Product, which yields the same inner join on PRODUCT and fills the nested product as the original's product.* aliases did.",
    "getInventoryQuantity is native SQL with AddScalar('value', Int32), because the input has no Inventory class and the task forbids adding entities that the input does not contain.",
    "Order is mapped to ORDERS with an inner join to ORDERSTATUS for Status, matching the original INNER JOIN. Order.LineItems is not mapped, because the original mapper never loads it; LineItems are loaded through getLineItemsByOrderId.",
    "LineItem has the composite id (ORDERID, LINENUM), with Equals and GetHashCode over those two. LineItem.Item is not mapped, because the original query selects ITEMID only. Total is computed from Item.ListPrice and Quantity, which equals the Java calculateTotal result for a loaded row.",
    "The HQL entity name Order is used unqualified, with auto-import. Its parser treats the keyword ORDER as an identifier in the from clause.",
    "getSequence takes the Sequence parameter named sequence, as the source does, and binds its Name property as the :name parameter.",
    "Query methods keep the source query names in camelCase, and each query file has its own static class named Mapper_query, because class names must be unique per file.",
    "The HQL and SQL text appear both inline in each C# method and as the separate .hql or .sql file, identical in both places.",
    "The translation has not been compiled or run against the database. The Transformers.AliasToBean and NHibernateUtil.Int32 APIs and the exact NHibernate 5.7 behavior of optional joins are assumed from knowledge of the library, not checked."
  ]
}
```