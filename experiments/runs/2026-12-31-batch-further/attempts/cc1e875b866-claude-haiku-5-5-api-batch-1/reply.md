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
    public virtual string? FavouriteCategoryId { get; set; }
    public virtual string LanguagePreference { get; set; } = null!;
    public virtual bool ListOption { get; set; }
    public virtual bool BannerOption { get; set; }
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

FILE: Inventory.cs | CSharpEntity
```csharp
namespace Shop;

public class Inventory
{
    public virtual string ItemId { get; set; } = null!;

    public virtual int Quantity { get; set; }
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

    public virtual Product? Product { get; set; }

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

    public virtual Item? Item { get; set; }

    public virtual decimal? Total => Item?.ListPrice * Quantity;

    public override bool Equals(object? obj) =>
        obj is LineItem other && OrderId == other.OrderId && LineNumber == other.LineNumber;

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

FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="Account" mutable="false">
    <subselect>
      SELECT
        SIGNON.USERNAME AS USERNAME,
        SIGNON.PASSWORD AS PASSWORD,
        ACCOUNT.EMAIL AS EMAIL,
        ACCOUNT.FIRSTNAME AS FIRSTNAME,
        ACCOUNT.LASTNAME AS LASTNAME,
        ACCOUNT.STATUS AS STATUS,
        ACCOUNT.ADDR1 AS ADDR1,
        ACCOUNT.ADDR2 AS ADDR2,
        ACCOUNT.CITY AS CITY,
        ACCOUNT.STATE AS STATE,
        ACCOUNT.ZIP AS ZIP,
        ACCOUNT.COUNTRY AS COUNTRY,
        ACCOUNT.PHONE AS PHONE,
        PROFILE.FAVCATEGORY AS FAVCATEGORY,
        PROFILE.LANGPREF AS LANGPREF,
        CAST(CASE WHEN PROFILE.MYLISTOPT != 0 THEN 1 ELSE 0 END AS bit) AS LISTOPTION,
        CAST(CASE WHEN PROFILE.BANNEROPT != 0 THEN 1 ELSE 0 END AS bit) AS BANNEROPTION,
        BANNERDATA.BANNERNAME AS BANNERNAME
      FROM {{schema}}.ACCOUNT
      INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
      INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
      INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
    </subselect>
    <id name="Username" column="USERNAME" type="string" length="25" />
    <property name="Password" column="PASSWORD" type="string" length="25" />
    <property name="Email" column="EMAIL" type="string" length="80" />
    <property name="FirstName" column="FIRSTNAME" type="string" length="80" />
    <property name="LastName" column="LASTNAME" type="string" length="80" />
    <property name="Status" column="STATUS" type="string" length="2" />
    <property name="Address1" column="ADDR1" type="string" length="80" />
    <property name="Address2" column="ADDR2" type="string" length="40" />
    <property name="City" column="CITY" type="string" length="80" />
    <property name="State" column="STATE" type="string" length="80" />
    <property name="Zip" column="ZIP" type="string" length="20" />
    <property name="Country" column="COUNTRY" type="string" length="20" />
    <property name="Phone" column="PHONE" type="string" length="80" />
    <property name="FavouriteCategoryId" column="FAVCATEGORY" type="string" length="30" />
    <property name="LanguagePreference" column="LANGPREF" type="string" length="80" />
    <property name="ListOption" column="LISTOPTION" type="boolean" />
    <property name="BannerOption" column="BANNEROPTION" type="boolean" />
    <property name="BannerName" column="BANNERNAME" type="string" length="255" />
  </class>

  <class name="Category" table="category" schema="{{schema}}">
    <id name="CategoryId" column="catid" type="string" length="10" />
    <property name="Name" column="name" type="string" length="80" />
    <property name="Description" column="descn" type="string" length="255" />
  </class>

  <class name="Inventory" table="inventory" schema="{{schema}}">
    <id name="ItemId" column="itemid" type="string" length="10" />
    <property name="Quantity" column="qty" type="int" not-null="true" />
  </class>

  <class name="Item" mutable="false">
    <subselect>
      SELECT
        I.ITEMID AS ITEMID,
        I.PRODUCTID AS PRODUCTID,
        I.LISTPRICE AS LISTPRICE,
        I.UNITCOST AS UNITCOST,
        ISNULL(I.SUPPLIER, 0) AS SUPPLIER,
        I.STATUS AS STATUS,
        I.ATTR1 AS ATTR1,
        I.ATTR2 AS ATTR2,
        I.ATTR3 AS ATTR3,
        I.ATTR4 AS ATTR4,
        I.ATTR5 AS ATTR5,
        ISNULL(V.QTY, 0) AS QTY
      FROM {{schema}}.ITEM I
      INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
      LEFT OUTER JOIN {{schema}}.INVENTORY V ON V.ITEMID = I.ITEMID
    </subselect>
    <id name="ItemId" column="ITEMID" type="string" length="10" />
    <many-to-one name="Product" column="PRODUCTID" class="Product" />
    <property name="ListPrice" column="LISTPRICE" type="decimal" />
    <property name="UnitCost" column="UNITCOST" type="decimal" />
    <property name="SupplierId" column="SUPPLIER" type="int" />
    <property name="Status" column="STATUS" type="string" length="2" />
    <property name="Attribute1" column="ATTR1" type="string" length="80" />
    <property name="Attribute2" column="ATTR2" type="string" length="80" />
    <property name="Attribute3" column="ATTR3" type="string" length="80" />
    <property name="Attribute4" column="ATTR4" type="string" length="80" />
    <property name="Attribute5" column="ATTR5" type="string" length="80" />
    <property name="Quantity" column="QTY" type="int" />
  </class>

  <class name="LineItem" table="lineitem" schema="{{schema}}">
    <composite-id>
      <key-property name="OrderId" column="orderid" type="int" />
      <key-property name="LineNumber" column="linenum" type="int" />
    </composite-id>
    <property name="Quantity" column="quantity" type="int" not-null="true" />
    <property name="ItemId" column="itemid" type="string" length="10" not-null="true" />
    <property name="UnitPrice" column="unitprice" type="decimal" not-null="true" />
  </class>

  <class name="Order" mutable="false">
    <subselect>
      SELECT
        O.ORDERID AS ORDERID,
        O.USERID AS USERID,
        O.ORDERDATE AS ORDERDATE,
        O.SHIPADDR1 AS SHIPADDR1,
        O.SHIPADDR2 AS SHIPADDR2,
        O.SHIPCITY AS SHIPCITY,
        O.SHIPSTATE AS SHIPSTATE,
        O.SHIPZIP AS SHIPZIP,
        O.SHIPCOUNTRY AS SHIPCOUNTRY,
        O.BILLADDR1 AS BILLADDR1,
        O.BILLADDR2 AS BILLADDR2,
        O.BILLCITY AS BILLCITY,
        O.BILLSTATE AS BILLSTATE,
        O.BILLZIP AS BILLZIP,
        O.BILLCOUNTRY AS BILLCOUNTRY,
        O.COURIER AS COURIER,
        O.TOTALPRICE AS TOTALPRICE,
        O.BILLTOFIRSTNAME AS BILLTOFIRSTNAME,
        O.BILLTOLASTNAME AS BILLTOLASTNAME,
        O.SHIPTOFIRSTNAME AS SHIPTOFIRSTNAME,
        O.SHIPTOLASTNAME AS SHIPTOLASTNAME,
        O.CREDITCARD AS CREDITCARD,
        O.EXPRDATE AS EXPRDATE,
        O.CARDTYPE AS CARDTYPE,
        O.LOCALE AS LOCALE,
        S.STATUS AS STATUS
      FROM {{schema}}.ORDERS O
      INNER JOIN {{schema}}.ORDERSTATUS S ON S.ORDERID = O.ORDERID
    </subselect>
    <id name="OrderId" column="ORDERID" type="int" />
    <property name="Username" column="USERID" type="string" length="80" />
    <property name="OrderDate" column="ORDERDATE" type="DateTime" />
    <property name="ShipAddress1" column="SHIPADDR1" type="string" length="80" />
    <property name="ShipAddress2" column="SHIPADDR2" type="string" length="80" />
    <property name="ShipCity" column="SHIPCITY" type="string" length="80" />
    <property name="ShipState" column="SHIPSTATE" type="string" length="80" />
    <property name="ShipZip" column="SHIPZIP" type="string" length="20" />
    <property name="ShipCountry" column="SHIPCOUNTRY" type="string" length="20" />
    <property name="BillAddress1" column="BILLADDR1" type="string" length="80" />
    <property name="BillAddress2" column="BILLADDR2" type="string" length="80" />
    <property name="BillCity" column="BILLCITY" type="string" length="80" />
    <property name="BillState" column="BILLSTATE" type="string" length="80" />
    <property name="BillZip" column="BILLZIP" type="string" length="20" />
    <property name="BillCountry" column="BILLCOUNTRY" type="string" length="20" />
    <property name="Courier" column="COURIER" type="string" length="80" />
    <property name="TotalPrice" column="TOTALPRICE" type="decimal" />
    <property name="BillToFirstName" column="BILLTOFIRSTNAME" type="string" length="80" />
    <property name="BillToLastName" column="BILLTOLASTNAME" type="string" length="80" />
    <property name="ShipToFirstName" column="SHIPTOFIRSTNAME" type="string" length="80" />
    <property name="ShipToLastName" column="SHIPTOLASTNAME" type="string" length="80" />
    <property name="CreditCard" column="CREDITCARD" type="string" length="80" />
    <property name="ExpiryDate" column="EXPRDATE" type="string" length="7" />
    <property name="CardType" column="CARDTYPE" type="string" length="80" />
    <property name="Locale" column="LOCALE" type="string" length="80" />
    <property name="Status" column="STATUS" type="string" length="2" />
  </class>

  <class name="Product" table="product" schema="{{schema}}">
    <id name="ProductId" column="productid" type="string" length="10" />
    <property name="CategoryId" column="category" type="string" length="10" not-null="true" />
    <property name="Name" column="name" type="string" length="80" />
    <property name="Description" column="descn" type="string" length="255" />
  </class>

  <class name="Sequence" table="sequence" schema="{{schema}}">
    <id name="Name" column="name" type="string" length="30" />
    <property name="NextId" column="nextid" type="int" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: GetAccountByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetAccountByUsernameQuery
{
    public static IQuery GetAccountByUsername(ISession session, string username)
    {
        const string hql = "from Account a where a.Username = :username";
        return session.CreateQuery(hql).SetParameter("username", username);
    }
}
```

FILE: GetAccountByUsername.hql | HqlQuery
```text
from Account a where a.Username = :username
```

FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static IQuery GetAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        const string hql = "from Account a where a.Username = :username and a.Password = :password";
        return session.CreateQuery(hql)
            .SetParameter("username", username)
            .SetParameter("password", password);
    }
}
```

FILE: GetAccountByUsernameAndPassword.hql | HqlQuery
```text
from Account a where a.Username = :username and a.Password = :password
```

FILE: GetCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetCategoryQuery
{
    public static IQuery GetCategory(ISession session, string categoryId)
    {
        const string hql = "from Category c where c.CategoryId = :categoryId";
        return session.CreateQuery(hql).SetParameter("categoryId", categoryId);
    }
}
```

FILE: GetCategory.hql | HqlQuery
```text
from Category c where c.CategoryId = :categoryId
```

FILE: GetCategoryList.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetCategoryListQuery
{
    public static IQuery GetCategoryList(ISession session)
    {
        const string hql = "from Category c";
        return session.CreateQuery(hql);
    }
}
```

FILE: GetCategoryList.hql | HqlQuery
```text
from Category c
```

FILE: GetItemListByProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetItemListByProductQuery
{
    public static IQuery GetItemListByProduct(ISession session, string productId)
    {
        const string hql = "from Item i where i.Product.ProductId = :productId";
        return session.CreateQuery(hql).SetParameter("productId", productId);
    }
}
```

FILE: GetItemListByProduct.hql | HqlQuery
```text
from Item i where i.Product.ProductId = :productId
```

FILE: GetItem.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetItemQuery
{
    public static IQuery GetItem(ISession session, string itemId)
    {
        const string hql = "select i from Item i, Inventory v where v.ItemId = i.ItemId and i.ItemId = :itemId";
        return session.CreateQuery(hql).SetParameter("itemId", itemId);
    }
}
```

FILE: GetItem.hql | HqlQuery
```text
select i from Item i, Inventory v where v.ItemId = i.ItemId and i.ItemId = :itemId
```

FILE: GetInventoryQuantity.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetInventoryQuantityQuery
{
    public static IQuery GetInventoryQuantity(ISession session, string itemId)
    {
        const string hql = "select v.Quantity from Inventory v where v.ItemId = :itemId";
        return session.CreateQuery(hql).SetParameter("itemId", itemId);
    }
}
```

FILE: GetInventoryQuantity.hql | HqlQuery
```text
select v.Quantity from Inventory v where v.ItemId = :itemId
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetLineItemsByOrderIdQuery
{
    public static IQuery GetLineItemsByOrderId(ISession session, int orderId)
    {
        const string hql = "from LineItem l where l.OrderId = :orderId";
        return session.CreateQuery(hql).SetParameter("orderId", orderId);
    }
}
```

FILE: GetLineItemsByOrderId.hql | HqlQuery
```text
from LineItem l where l.OrderId = :orderId
```

FILE: GetOrder.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class GetOrderQuery
{
    public static IQueryable<Order> GetOrder(ISession session, int orderId)
    {
        return session.Query<Order>().Where(o => o.OrderId == orderId);
    }
}
```

FILE: GetOrdersByUsername.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Shop;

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

FILE: GetProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetProductQuery
{
    public static IQuery GetProduct(ISession session, string productId)
    {
        const string hql = "from Product p where p.ProductId = :productId";
        return session.CreateQuery(hql).SetParameter("productId", productId);
    }
}
```

FILE: GetProduct.hql | HqlQuery
```text
from Product p where p.ProductId = :productId
```

FILE: GetProductListByCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetProductListByCategoryQuery
{
    public static IQuery GetProductListByCategory(ISession session, string categoryId)
    {
        const string hql = "from Product p where p.CategoryId = :categoryId";
        return session.CreateQuery(hql).SetParameter("categoryId", categoryId);
    }
}
```

FILE: GetProductListByCategory.hql | HqlQuery
```text
from Product p where p.CategoryId = :categoryId
```

FILE: SearchProductList.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class SearchProductListQuery
{
    public static IQuery SearchProductList(ISession session, string keywords)
    {
        const string hql = "from Product p where lower(p.Name) like :keywords";
        return session.CreateQuery(hql).SetParameter("keywords", keywords);
    }
}
```

FILE: SearchProductList.hql | HqlQuery
```text
from Product p where lower(p.Name) like :keywords
```

FILE: GetSequence.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetSequenceQuery
{
    public static IQuery GetSequence(ISession session, Sequence sequence)
    {
        const string hql = "from Sequence s where s.Name = :name";
        return session.CreateQuery(hql).SetParameter("name", sequence.Name);
    }
}
```

FILE: GetSequence.hql | HqlQuery
```text
from Sequence s where s.Name = :name
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "C# namespace Shop is used for all entity and query files, as the form's example shows; the Java package is not kept.",
    "All mappings are in one file Shop.hbm.xml. The root element has namespace Shop and no assembly attribute; tables carry schema {{schema}} (attribute or SQL text).",
    "Account, Item and Order are mapped with mutable=false subselect statements that reproduce the MyBatis joins (inner joins of account, signon, profile and bannerdata; item, product and a left join to inventory; orders and orderstatus). Those entities are read-only.",
    "Account.password is mapped from SIGNON.PASSWORD so that the second query can filter on it. The first query's listed fields do not include it.",
    "The Java int flags PROFILE.MYLISTOPT and PROFILE.BANNEROPT become booleans through CAST(CASE WHEN column != 0 THEN 1 ELSE 0 END AS bit), so NULL gives false as in MyBatis.",
    "Item.SupplierId and Item.Quantity are wrapped in ISNULL(..., 0), because MyBatis leaves a Java primitive at 0 when the column is NULL. Item.Quantity comes from a left join to inventory, and GetItem keeps the inner-join meaning by joining Inventory explicitly in HQL.",
    "Inventory is an entity class added by the translation (no Java counterpart) so that GetInventoryQuantity and the GetItem join can address the inventory table.",
    "Sequence (SequenceMapper.getSequence) is not in the list of called queries, but it was translated as GetSequence to keep every input file covered.",
    "LineItem uses a composite id on orderid and linenum with the entity itself as identifier; Equals and GetHashCode are overridden on the two key properties. LineItem.Item is unmapped, and Total is computed from Item.ListPrice times Quantity (MyBatis leaves it null in the query result).",
    "Order.LineItems is an unmapped property. If a order has several orderstatus rows, MyBatis returns one object per row, while this mapping returns the same instance more than once; the data is assumed to hold one status row per order.",
    "Order queries use the NHibernate LINQ provider because Order is an HQL keyword, which makes the HQL form unsafe.",
    "The HQL text is kept in the .hql file and also embedded as a constant in the .cs file, so that each .cs file compiles alone as the caller requires.",
    "GetInventoryQuantity selects one property in HQL. NHibernate returns a scalar per row, not a one-element array, and the name value is not an HQL alias.",
    "Java setters that trim the keys (Category.categoryId, Item.itemId, Product.productId) are reproduced in the C# setters. The trimming is applied on hydration because NHibernate uses property access.",
    "Types: BigDecimal maps to decimal or decimal? (nullable where the column is nullable), LocalDateTime maps to DateTime for the DATE column, and int, boolean and string map directly.",
    "Business logic that depends on types not in the input (Cart, CartItem), toString methods and Order.initOrder, addLineItem and getFormattedOrderDate is not translated, because it is not data access.",
    "Write statements (insert and update methods of the mapper interfaces, and updateInventoryQuantity) have no SQL in the input and are not translated.",
    "The MyBatis cache elements are not translated; the caller configures no second-level cache.",
    "Entity properties that map a column declared NOT NULL are non-nullable C# reference types initialised with null!; nullable columns are typed string?.",
    "Nothing was run or compiled and no tool or source was used; the translation is unverified against a live database."
  ]
}
```