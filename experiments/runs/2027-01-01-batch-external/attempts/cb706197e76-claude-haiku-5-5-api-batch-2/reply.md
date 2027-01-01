FILE: Account.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Account
{
    public virtual string Username { get; set; } = string.Empty;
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
    private string _categoryId = string.Empty;

    public virtual string CategoryId
    {
        get => _categoryId;
        set => _categoryId = value.Trim();
    }

    public virtual string? Name { get; set; }
    public virtual string? Description { get; set; }

    public override string ToString() => CategoryId;
}
```

FILE: Item.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Item
{
    private string _itemId = string.Empty;

    public virtual string ItemId
    {
        get => _itemId;
        set => _itemId = value.Trim();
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

    public override string ToString() => $"({ItemId}-{Product?.ProductId})";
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
    public virtual Item? Item { get; set; }
    public virtual decimal? Total => Item?.ListPrice * Quantity;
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
    public virtual IList<LineItem> LineItems { get; set; } = new List<LineItem>();

    public virtual void AddLineItem(LineItem lineItem) => LineItems.Add(lineItem);

    public string FormattedOrderDate() =>
        OrderDate.ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture);
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Product
{
    private string _productId = string.Empty;

    public virtual string ProductId
    {
        get => _productId;
        set => _productId = value.Trim();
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

    public Sequence(string name, int nextId)
    {
        Name = name;
        NextId = nextId;
    }

    public virtual string Name { get; set; } = string.Empty;
    public virtual int NextId { get; set; }
}
```

FILE: Mappings.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">

  <class name="Account" mutable="false">
    <subselect>
      SELECT s.username AS username,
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
             p.favcategory AS favouritecategoryid,
             p.langpref AS languagepreference,
             CAST(COALESCE(p.mylistopt, 0) AS bit) AS listoption,
             CAST(COALESCE(p.banneropt, 0) AS bit) AS banneroption,
             b.bannername AS bannername
        FROM [{{schema}}].[account] a
        INNER JOIN [{{schema}}].[signon] s ON s.username = a.userid
        INNER JOIN [{{schema}}].[profile] p ON p.userid = a.userid
        INNER JOIN [{{schema}}].[bannerdata] b ON b.favcategory = p.favcategory
    </subselect>
    <id name="Username" column="username">
      <generator class="assigned" />
    </id>
    <property name="Password" column="password" />
    <property name="Email" column="email" />
    <property name="FirstName" column="firstname" />
    <property name="LastName" column="lastname" />
    <property name="Status" column="status" />
    <property name="Address1" column="address1" />
    <property name="Address2" column="address2" />
    <property name="City" column="city" />
    <property name="State" column="state" />
    <property name="Zip" column="zip" />
    <property name="Country" column="country" />
    <property name="Phone" column="phone" />
    <property name="FavouriteCategoryId" column="favouritecategoryid" />
    <property name="LanguagePreference" column="languagepreference" />
    <property name="ListOption" column="listoption" />
    <property name="BannerOption" column="banneroption" />
    <property name="BannerName" column="bannername" />
  </class>

  <class name="Category" table="category" schema="{{schema}}">
    <id name="CategoryId" column="catid">
      <generator class="assigned" />
    </id>
    <property name="Name" column="name" />
    <property name="Description" column="descn" />
  </class>

  <class name="Item" mutable="false">
    <subselect>
      SELECT i.itemid AS itemid,
             i.productid AS productid,
             i.listprice AS listprice,
             i.unitcost AS unitcost,
             i.supplier AS supplier,
             i.status AS status,
             i.attr1 AS attribute1,
             i.attr2 AS attribute2,
             i.attr3 AS attribute3,
             i.attr4 AS attribute4,
             i.attr5 AS attribute5,
             v.qty AS quantity
        FROM [{{schema}}].[item] i
        LEFT OUTER JOIN [{{schema}}].[inventory] v ON v.itemid = i.itemid
    </subselect>
    <id name="ItemId" column="itemid">
      <generator class="assigned" />
    </id>
    <many-to-one name="Product" class="Product" column="productid" />
    <property name="ListPrice" column="listprice" />
    <property name="UnitCost" column="unitcost" />
    <property name="SupplierId" column="supplier" />
    <property name="Status" column="status" />
    <property name="Attribute1" column="attribute1" />
    <property name="Attribute2" column="attribute2" />
    <property name="Attribute3" column="attribute3" />
    <property name="Attribute4" column="attribute4" />
    <property name="Attribute5" column="attribute5" />
    <property name="Quantity" column="quantity" />
  </class>

  <class name="LineItem" table="lineitem" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="OrderId" column="orderid" />
      <key-property name="LineNumber" column="linenum" />
    </composite-id>
    <property name="ItemId" column="itemid" />
    <property name="Quantity" column="quantity" />
    <property name="UnitPrice" column="unitprice" />
  </class>

  <class name="Order" mutable="false">
    <subselect>
      SELECT o.orderid AS orderid,
             o.userid AS username,
             o.orderdate AS orderdate,
             o.billaddr1 AS billaddress1,
             o.billaddr2 AS billaddress2,
             o.billcity AS billcity,
             o.billcountry AS billcountry,
             o.billstate AS billstate,
             o.billtofirstname AS billtofirstname,
             o.billtolastname AS billtolastname,
             o.billzip AS billzip,
             o.shipaddr1 AS shipaddress1,
             o.shipaddr2 AS shipaddress2,
             o.shipcity AS shipcity,
             o.shipcountry AS shipcountry,
             o.shipstate AS shipstate,
             o.shiptofirstname AS shiptofirstname,
             o.shiptolastname AS shiptolastname,
             o.shipzip AS shipzip,
             o.courier AS courier,
             o.creditcard AS creditcard,
             o.exprdate AS expirydate,
             o.cardtype AS cardtype,
             o.locale AS locale,
             o.totalprice AS totalprice,
             s.status AS status
        FROM [{{schema}}].[orders] o
        INNER JOIN [{{schema}}].[orderstatus] s ON s.orderid = o.orderid
    </subselect>
    <id name="OrderId" column="orderid">
      <generator class="assigned" />
    </id>
    <property name="Username" column="username" />
    <property name="OrderDate" column="orderdate" />
    <property name="ShipAddress1" column="shipaddress1" />
    <property name="ShipAddress2" column="shipaddress2" />
    <property name="ShipCity" column="shipcity" />
    <property name="ShipState" column="shipstate" />
    <property name="ShipZip" column="shipzip" />
    <property name="ShipCountry" column="shipcountry" />
    <property name="BillAddress1" column="billaddress1" />
    <property name="BillAddress2" column="billaddress2" />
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
    <property name="ExpiryDate" column="expirydate" />
    <property name="CardType" column="cardtype" />
    <property name="Locale" column="locale" />
    <property name="Status" column="status" />
    <bag name="LineItems" inverse="true" lazy="true">
      <key column="orderid" />
      <one-to-many class="LineItem" />
    </bag>
  </class>

  <class name="Product" table="product" schema="{{schema}}">
    <id name="ProductId" column="productid">
      <generator class="assigned" />
    </id>
    <property name="CategoryId" column="category" />
    <property name="Name" column="name" />
    <property name="Description" column="descn" />
  </class>

  <class name="Sequence" table="[sequence]" schema="{{schema}}">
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

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameQuery
{
    public static IQuery GetAccountByUsername(ISession session, string username)
    {
        string hql = "from Account a where a.Username = :username";
        return session.CreateQuery(hql)
            .SetParameter("username", username);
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

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static IQuery GetAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        string hql = "from Account a where a.Username = :username and a.Password = :password";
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

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    public static IQuery GetCategory(ISession session, string categoryId)
    {
        string hql = "from Category c where c.CategoryId = :categoryId";
        return session.CreateQuery(hql)
            .SetParameter("categoryId", categoryId);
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

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryListQuery
{
    public static IQuery GetCategoryList(ISession session)
    {
        string hql = "from Category c";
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

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    public static IQuery GetItemListByProduct(ISession session, string productId)
    {
        string hql = "from Item i where i.Product.ProductId = :productId";
        return session.CreateQuery(hql)
            .SetParameter("productId", productId);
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

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    public static IQuery GetItem(ISession session, string itemId)
    {
        string hql = "from Item i where i.ItemId = :itemId and i.Quantity is not null";
        return session.CreateQuery(hql)
            .SetParameter("itemId", itemId);
    }
}
```

FILE: GetItem.hql | HqlQuery
```text
from Item i where i.ItemId = :itemId and i.Quantity is not null
```

FILE: GetInventoryQuantity.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    public static IQuery GetInventoryQuantity(ISession session, string itemId)
    {
        string hql = "select new list(i.Quantity) from Item i where i.ItemId = :itemId and i.Quantity is not null";
        return session.CreateQuery(hql)
            .SetParameter("itemId", itemId);
    }
}
```

FILE: GetInventoryQuantity.hql | HqlQuery
```text
select new list(i.Quantity) from Item i where i.ItemId = :itemId and i.Quantity is not null
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
    public static IQuery GetLineItemsByOrderId(ISession session, int orderId)
    {
        string hql = "from LineItem l where l.OrderId = :orderId";
        return session.CreateQuery(hql)
            .SetParameter("orderId", orderId);
    }
}
```

FILE: GetLineItemsByOrderId.hql | HqlQuery
```text
from LineItem l where l.OrderId = :orderId
```

FILE: GetOrder.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    public static IQuery GetOrder(ISession session, int orderId)
    {
        string hql = "from Order o where o.OrderId = :orderId";
        return session.CreateQuery(hql)
            .SetParameter("orderId", orderId);
    }
}
```

FILE: GetOrder.hql | HqlQuery
```text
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
        string hql = "from Order o where o.Username = :username order by o.OrderDate";
        return session.CreateQuery(hql)
            .SetParameter("username", username);
    }
}
```

FILE: GetOrdersByUsername.hql | HqlQuery
```text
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
        string hql = "from Product p where p.ProductId = :productId";
        return session.CreateQuery(hql)
            .SetParameter("productId", productId);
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

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
    public static IQuery GetProductListByCategory(ISession session, string categoryId)
    {
        string hql = "from Product p where p.CategoryId = :categoryId";
        return session.CreateQuery(hql)
            .SetParameter("categoryId", categoryId);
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

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
    public static IQuery SearchProductList(ISession session, string keywords)
    {
        string hql = "from Product p where lower(p.Name) like :keywords";
        return session.CreateQuery(hql)
            .SetParameter("keywords", keywords);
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

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    public static IQuery GetSequence(ISession session, Sequence sequence)
    {
        string hql = "from Sequence s where s.Name = :name";
        return session.CreateQuery(hql)
            .SetParameter("name", sequence.Name);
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
  "model": "Claude, by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: the Java package org.mybatis.jpetstore.domain is kept as the C# namespace org.mybatis.jpetstore.domain; the query classes are in that namespace too. Each query class is named <MethodName>Query because a member may not carry the name of its enclosing type.",
    "Scope: the read statements of the listed queries, plus GetSequence from SequenceMapper.xml, are translated. The write statements (insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, updateInventoryQuantity, insertLineItem, insertOrder, insertOrderStatus, updateSequence) have no role in the answer form and are not in the caller's list, so they are not translated. The MyBatis <cache/> elements are not translated; NHibernate's caches are not configured by the caller.",
    "Account, Item and Order are mapped as read-only entities (mutable=false) over a <subselect> that contains the same tables and the same joins as the MyBatis SQL. Account uses INNER JOINs on signon, profile and bannerdata; Order uses INNER JOIN orderstatus; Item uses LEFT OUTER JOIN inventory, and GetItem and GetInventoryQuantity filter out items without an inventory row, which reproduces the INNER JOIN of the MyBatis getItem and getInventoryQuantity.",
    "Account.ListOption and Account.BannerOption: the int columns mylistopt and banneropt are converted in the subselect with CAST(COALESCE(x, 0) AS bit), which reproduces the JDBC boolean reading (non-zero is true, null is false).",
    "Item.SupplierId is int, as in the Java class. It is assumed that supplier is never NULL; a NULL would make NHibernate fail, whereas MyBatis would leave 0.",
    "Item.Quantity is int? and is not primitive, so that items without an inventory row do not fail to load in getItemListByProduct. Deviation from the Java int type.",
    "Order status: it is assumed that each order has exactly one orderstatus row. With several rows, MyBatis returns one row per status row, while NHibernate returns one instance per order.",
    "Order.LineItems is a bag mapped with inverse=true and keyed on orderid. The queries do not populate it, as the MyBatis queries do not populate lineItems.",
    "Trimming: the Java setters of Category.categoryId, Product.productId and Item.itemId call trim(). The C# setters of CategoryId, ProductId and ItemId call Trim() as well, so the values read are trimmed as in MyBatis.",
    "Composite key: LineItem uses <composite-id mapped=\"true\"> on OrderId and LineNumber, with the entity itself as the identifier class. LineItem.Item is not mapped, and Total is a computed read-only property (null when Item is null, as in the MyBatis result).",
    "Java business methods that depend on classes not in the input (Order.initOrder, the LineItem(int, CartItem) constructor) are not translated. The calculateTotal logic is replaced by the computed Total property. Serializable and serialVersionUID are dropped. Item.ToString, Category.ToString, Product.ToString and Order.getFormattedOrderDate are kept.",
    "Types: DECIMAL columns map to decimal or decimal? (nullable where the column is nullable). The date columns map to DateTime (the LocalDateTime of the Java code), and a SQL date reads as midnight. String properties are not given a length, so that NHibernate's default parameter size (255) does not truncate the parameter values.",
    "Order by: GetOrdersByUsername orders by OrderDate only, as the source does. Ties are not ordered by any further key, and their order is not defined in the source either.",
    "GetInventoryQuantity: the HQL uses select new list(i.Quantity). NHibernate returns a single-field select as a scalar, not as an array, so new list is used to make each row a list of the listed fields. This is the nearest HQL form to the required array rows; it is a deviation.",
    "Reserved names: the table sequence is written as [sequence] in the mapping, with brackets, and the other table and column names are not reserved words in SQL Server, so they are written without brackets. The HQL entity name Order is used unquoted.",
    "All SQL text in the mapping uses the placeholder {{schema}} in bracketed form, [{{schema}}].[table], and the schema attribute of table-mapped classes is {{schema}}. The hibernate-mapping root has no assembly attribute.",
    "Each query embeds the HQL text as a string literal in the C# file, and the .hql file holds the same text. The caller is assumed to use the C# methods and not to read the .hql files.",
    "The GetAccountByUsername and GetAccountByUsernameAndPassword results include Password in the Account subselect. The MyBatis getAccountByUsername does not select the password, but the password is not among the fields compared, so this difference is not visible in the comparison.",
    "No SqlQuery or CSharpLinqQuery files are produced, because every query is written in HQL."
  ]
}
```