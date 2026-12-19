FILE: Account.cs | CSharpEntity
```csharp
namespace Org.Mybatis.Jpetstore.Domain;

public class Account
{
    public virtual string Username { get; set; } = null!;
    public virtual string? Password { get; set; }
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
    public virtual string? LanguagePreference { get; set; }
    public virtual bool ListOption { get; set; }
    public virtual bool BannerOption { get; set; }
    public virtual string? BannerName { get; set; }
}
```

FILE: Category.cs | CSharpEntity
```csharp
namespace Org.Mybatis.Jpetstore.Domain;

public class Category
{
    public virtual string CategoryId { get; set; } = null!;
    public virtual string? Name { get; set; }
    public virtual string? Description { get; set; }

    public override string ToString() => CategoryId;
}
```

FILE: Item.cs | CSharpEntity
```csharp
namespace Org.Mybatis.Jpetstore.Domain;

public class Item
{
    public virtual string ItemId { get; set; } = null!;
    public virtual Product Product { get; set; } = null!;
    public virtual decimal? ListPrice { get; set; }
    public virtual decimal? UnitCost { get; set; }
    public virtual int? SupplierId { get; set; }
    public virtual string? Status { get; set; }
    public virtual string? Attribute1 { get; set; }
    public virtual string? Attribute2 { get; set; }
    public virtual string? Attribute3 { get; set; }
    public virtual string? Attribute4 { get; set; }
    public virtual string? Attribute5 { get; set; }
    public virtual int? Quantity { get; set; }

    public override string ToString() => $"({ItemId}-{Product?.ProductId})";
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
namespace Org.Mybatis.Jpetstore.Domain;

public class LineItem
{
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual int Quantity { get; set; }
    public virtual string ItemId { get; set; } = null!;
    public virtual decimal UnitPrice { get; set; }
    public virtual Item? Item { get; set; }

    public decimal? Total => Item?.ListPrice * Quantity;
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Org.Mybatis.Jpetstore.Domain;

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

    public virtual void AddLineItem(LineItem lineItem) => LineItems.Add(lineItem);

    public string FormattedOrderDate => OrderDate.ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture);
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace Org.Mybatis.Jpetstore.Domain;

public class Product
{
    public virtual string ProductId { get; set; } = null!;
    public virtual string CategoryId { get; set; } = null!;
    public virtual string? Name { get; set; }
    public virtual string? Description { get; set; }

    public override string ToString() => Name ?? string.Empty;
}
```

FILE: Sequence.cs | CSharpEntity
```csharp
namespace Org.Mybatis.Jpetstore.Domain;

public class Sequence
{
    public Sequence()
    {
    }

    public Sequence(string name, int nextId)
    {
        Name = name;
        NextId = nextId;
    }

    public virtual string Name { get; set; } = null!;
    public virtual int NextId { get; set; }
}
```

FILE: Domain.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Org.Mybatis.Jpetstore.Domain">

  <class name="Account" table="account" schema="{{schema}}">
    <id name="Username" column="userid">
      <generator class="assigned" />
    </id>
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
    <join table="signon" schema="{{schema}}" optional="true">
      <key column="username" />
      <property name="Password" column="password" />
    </join>
    <join table="profile" schema="{{schema}}" optional="true">
      <key column="userid" />
      <property name="LanguagePreference" column="langpref" />
      <property name="FavouriteCategoryId" column="favcategory" />
    </join>
  </class>

  <class name="Category" table="category" schema="{{schema}}">
    <id name="CategoryId" column="catid">
      <generator class="assigned" />
    </id>
    <property name="Name" column="name" />
    <property name="Description" column="descn" />
  </class>

  <class name="Product" table="product" schema="{{schema}}">
    <id name="ProductId" column="productid">
      <generator class="assigned" />
    </id>
    <property name="CategoryId" column="category" />
    <property name="Name" column="name" />
    <property name="Description" column="descn" />
  </class>

  <class name="Item" table="item" schema="{{schema}}">
    <id name="ItemId" column="itemid">
      <generator class="assigned" />
    </id>
    <many-to-one name="Product" column="productid" class="Product" not-null="true" />
    <property name="ListPrice" column="listprice" />
    <property name="UnitCost" column="unitcost" />
    <property name="SupplierId" column="supplier" />
    <property name="Status" column="status" />
    <property name="Attribute1" column="attr1" />
    <property name="Attribute2" column="attr2" />
    <property name="Attribute3" column="attr3" />
    <property name="Attribute4" column="attr4" />
    <property name="Attribute5" column="attr5" />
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
    <property name="ItemId" column="itemid" />
    <property name="UnitPrice" column="unitprice" />
    <many-to-one name="Item" column="itemid" class="Item" insert="false" update="false" />
  </class>

  <class name="Order" table="orders" schema="{{schema}}">
    <id name="OrderId" column="orderid">
      <generator class="assigned" />
    </id>
    <property name="Username" column="userid" />
    <property name="OrderDate" column="orderdate" />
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
    <bag name="LineItems" inverse="true" lazy="true">
      <key column="orderid" />
      <one-to-many class="LineItem" />
    </bag>
    <join table="orderstatus" schema="{{schema}}" optional="false">
      <key column="orderid" />
      <property name="Status" column="status" />
    </join>
  </class>

  <class name="Sequence" table="sequence" schema="{{schema}}">
    <id name="Name" column="name">
      <generator class="assigned" />
    </id>
    <property name="NextId" column="nextid" />
  </class>

</hibernate-mapping>
```

FILE: GetAccountByUsername.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetAccountByUsernameQuery
{
    private const string Sql = """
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
            CAST(ISNULL(PROFILE.MYLISTOPT, 0) AS BIT) AS ListOption,
            CAST(ISNULL(PROFILE.BANNEROPT, 0) AS BIT) AS BannerOption,
            BANNERDATA.BANNERNAME AS BannerName
        FROM [{{schema}}].ACCOUNT
        INNER JOIN [{{schema}}].SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
        INNER JOIN [{{schema}}].PROFILE ON PROFILE.USERID = ACCOUNT.USERID
        INNER JOIN [{{schema}}].BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
        WHERE ACCOUNT.USERID = :username
        """;

    public static IQuery GetAccountByUsername(ISession session, string username)
    {
        return session.CreateSQLQuery(Sql)
            .SetParameter("username", username)
            .SetResultTransformer(Transformers.AliasToBean<Account>());
    }
}
```

FILE: GetAccountByUsername.sql | SqlQuery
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
    CAST(ISNULL(PROFILE.MYLISTOPT, 0) AS BIT) AS ListOption,
    CAST(ISNULL(PROFILE.BANNEROPT, 0) AS BIT) AS BannerOption,
    BANNERDATA.BANNERNAME AS BannerName
FROM [{{schema}}].ACCOUNT
INNER JOIN [{{schema}}].SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN [{{schema}}].PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN [{{schema}}].BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = :username
```

FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    private const string Sql = """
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
            CAST(ISNULL(PROFILE.MYLISTOPT, 0) AS BIT) AS ListOption,
            CAST(ISNULL(PROFILE.BANNEROPT, 0) AS BIT) AS BannerOption,
            BANNERDATA.BANNERNAME AS BannerName
        FROM [{{schema}}].ACCOUNT
        INNER JOIN [{{schema}}].SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
        INNER JOIN [{{schema}}].PROFILE ON PROFILE.USERID = ACCOUNT.USERID
        INNER JOIN [{{schema}}].BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
        WHERE ACCOUNT.USERID = :username
          AND SIGNON.PASSWORD = :password
        """;

    public static IQuery GetAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        return session.CreateSQLQuery(Sql)
            .SetParameter("username", username)
            .SetParameter("password", password)
            .SetResultTransformer(Transformers.AliasToBean<Account>());
    }
}
```

FILE: GetAccountByUsernameAndPassword.sql | SqlQuery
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
    CAST(ISNULL(PROFILE.MYLISTOPT, 0) AS BIT) AS ListOption,
    CAST(ISNULL(PROFILE.BANNEROPT, 0) AS BIT) AS BannerOption,
    BANNERDATA.BANNERNAME AS BannerName
FROM [{{schema}}].ACCOUNT
INNER JOIN [{{schema}}].SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN [{{schema}}].PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN [{{schema}}].BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = :username
  AND SIGNON.PASSWORD = :password
```

FILE: GetCategory.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetCategoryQuery
{
    public static IQueryable<Category> GetCategory(ISession session, string categoryId)
    {
        return session.Query<Category>().Where(c => c.CategoryId == categoryId);
    }
}
```

FILE: GetCategoryList.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetCategoryListQuery
{
    public static IQueryable<Category> GetCategoryList(ISession session)
    {
        return session.Query<Category>();
    }
}
```

FILE: GetInventoryQuantity.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetInventoryQuantityQuery
{
    private const string Sql = """
        SELECT QTY
        FROM [{{schema}}].INVENTORY
        WHERE ITEMID = :itemId
        """;

    public static IQuery GetInventoryQuantity(ISession session, string itemId)
    {
        return session.CreateSQLQuery(Sql)
            .SetParameter("itemId", itemId);
    }
}
```

FILE: GetInventoryQuantity.sql | SqlQuery
```sql
SELECT QTY
FROM [{{schema}}].INVENTORY
WHERE ITEMID = :itemId
```

FILE: GetItemListByProduct.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetItemListByProductQuery
{
    public static IQueryable<Item> GetItemListByProduct(ISession session, string productId)
    {
        return session.Query<Item>().Where(i => i.Product.ProductId == productId);
    }
}
```

FILE: GetItem.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetItemQuery
{
    public static IQueryable<Item> GetItem(ISession session, string itemId)
    {
        return session.Query<Item>().Where(i => i.ItemId == itemId && i.Quantity != null);
    }
}
```

FILE: GetLineItemsByOrderId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetLineItemsByOrderIdQuery
{
    public static IQueryable<LineItem> GetLineItemsByOrderId(ISession session, int orderId)
    {
        return session.Query<LineItem>().Where(l => l.OrderId == orderId);
    }
}
```

FILE: GetOrdersByUsername.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetOrdersByUsernameQuery
{
    public static IQueryable<Order> GetOrdersByUsername(ISession session, string username)
    {
        return session.Query<Order>()
            .Where(o => o.Username == username)
            .OrderBy(o => o.OrderDate);
    }
}
```

FILE: GetOrder.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetOrderQuery
{
    public static IQueryable<Order> GetOrder(ISession session, int orderId)
    {
        return session.Query<Order>().Where(o => o.OrderId == orderId);
    }
}
```

FILE: GetProductListByCategory.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetProductListByCategoryQuery
{
    public static IQueryable<Product> GetProductListByCategory(ISession session, string categoryId)
    {
        return session.Query<Product>().Where(p => p.CategoryId == categoryId);
    }
}
```

FILE: GetProduct.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetProductQuery
{
    public static IQueryable<Product> GetProduct(ISession session, string productId)
    {
        return session.Query<Product>().Where(p => p.ProductId == productId);
    }
}
```

FILE: SearchProductList.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Mybatis.Jpetstore.Domain;

public static class SearchProductListQuery
{
    private const string Hql = "select p from Product p where lower(p.Name) like :keywords";

    public static IQuery SearchProductList(ISession session, string keywords)
    {
        return session.CreateQuery(Hql)
            .SetParameter("keywords", keywords);
    }
}
```

FILE: SearchProductList.hql | HqlQuery
```hql
select p from Product p where lower(p.Name) like :keywords
```

FILE: GetSequence.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetSequenceQuery
{
    public static IQueryable<Sequence> GetSequence(ISession session, Sequence sequence)
    {
        return session.Query<Sequence>().Where(s => s.Name == sequence.Name);
    }
}
```

REPORT:
```json
{
  "model": "Claude, a large language model made by Anthropic; the exact version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The Java package org.mybatis.jpetstore.domain is taken as the C# namespace Org.Mybatis.Jpetstore.Domain; the query files use the same namespace, as the shape requires.",
    "Entity files carry their own using directives (System, System.Collections.Generic, System.Globalization) only where needed; query files rely on the implicit usings System, System.Collections.Generic and System.Linq.",
    "Each query class is named MethodName suffixed with Query, because a C# class cannot share its name with a member of the same name.",
    "The Java mapper methods that write (insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, updateInventoryQuantity, insertLineItem, insertOrder, insertOrderStatus) have no statement in the given XML and are not translated; the XML already leaves them out.",
    "The Java mapper interfaces and their XML files are covered by the query files and the mapping document; no Java interface is translated as such.",
    "The Java Serializable markers and serialVersionUID values are dropped; trimming setters (Category.categoryId, Item.itemId, Product.productId) are not reproduced, since the rows are read unchanged.",
    "Order.initOrder, LineItem(int, CartItem) and Order.addLineItem(CartItem) are not translated, because Cart and CartItem are not part of the input.",
    "The Java Account, Item, LineItem and Order computed values (LineItem.total, Order.getFormattedOrderDate, Item.toString, Category.toString, Product.toString) are kept as non-mapped members; LineItem.total is computed from the Item association rather than from the setter sequence.",
    "Account queries are native SQL, the original AccountMapper selects with its comma joins written as INNER JOIN with the same conditions, mapped to the Account entity by AliasToBean, as MyBatis resultType does. A mapping cannot express the BANNERDATA join reached through PROFILE, so the queries carry it.",
    "Account.ListOption and Account.BannerOption are not mapped; the Java int columns mylistopt and banneropt are read as bit with ISNULL(..., 0), so a NULL value reads as false instead of failing.",
    "Account.Password, LanguagePreference and FavouriteCategoryId are mapped through optional joins to SIGNON and PROFILE; Password is not selected by the original queries and is therefore null when the entity comes from them.",
    "Item.Quantity is mapped through an optional join to INVENTORY and is nullable, because the join is an outer join in general. getItem keeps the original inner join semantics by filtering Quantity is not null. getItemListByProduct does not filter, so it returns the same items as the original; its Quantity is populated when an inventory row exists, which the original did not select.",
    "Item.SupplierId and LineItem's values are typed as the nullable form where the column is nullable; Item.SupplierId is int? because supplier is nullable.",
    "Item.Product is a many-to-one to Product on productid, not-null, lazy by proxy; the original inner join to PRODUCT is equivalent given the foreign key.",
    "LineItem uses a composite identifier mapped with mapped=true, so the entity is its own identifier class; no Equals override is added. LineItem.Item is a read-only many-to-one on itemid.",
    "Order is mapped to ORDERS with the ORDERSTATUS table as a non-optional join (inner join), which keeps the original inner-join semantics, including one returned row per status line. The bag LineItems is an addition of the translation; the original queries do not load it.",
    "getOrdersByUsername orders by OrderDate, as the original ORDER BY ORDERDATE does.",
    "The bracketed column timestamp of orderstatus is not mapped, because no query reads it.",
    "The supplier table has no Java class in the input and no query reads it, so it has no entity; the inventory table is reached only through Item's join.",
    "The sequence entity keeps the Java parameter named sequence of type Sequence; its Name is passed as the parameter name.",
    "getInventoryQuantity is native SQL returning IQuery; the caller reads the single int with UniqueResult<int>(), as MyBatis returned an int.",
    "searchProductList is HQL with lower(p.Name) like :keywords; the caller passes the pattern in lowercase with % wildcards, as the original did.",
    "Native and HQL query texts are kept inline in the C# files as constants and, identically, in their own .sql or .hql files.",
    "Mapping: one hbm.xml document for all entities; the namespace attribute is set on hibernate-mapping, the assembly attribute is left out; schema is set on each class and join element to {{schema}}.",
    "The mapper cache element (<cache />) is not translated; no second-level cache is configured.",
    "Java LocalDateTime maps to DateTime for the SQL date column; Java BigDecimal maps to decimal, and Java int to int or int? where the column is nullable."
  ]
}
```