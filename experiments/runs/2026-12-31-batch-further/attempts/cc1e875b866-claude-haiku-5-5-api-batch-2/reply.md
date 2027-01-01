FILE: Account.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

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
namespace org.mybatis.jpetstore.domain;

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
namespace org.mybatis.jpetstore.domain;

public class Item
{
    private string _itemId = null!;

    public virtual string ItemId
    {
        get => _itemId;
        set => _itemId = value.Trim();
    }

    public virtual Product Product { get; set; } = null!;

    public virtual int SupplierId { get; set; }

    public virtual decimal? ListPrice { get; set; }

    public virtual decimal? UnitCost { get; set; }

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
namespace org.mybatis.jpetstore.domain;

public class LineItem
{
    public virtual int OrderId { get; set; }

    public virtual int LineNumber { get; set; }

    public virtual int Quantity { get; set; }

    public virtual string ItemId { get; set; } = null!;

    public virtual decimal UnitPrice { get; set; }

    public virtual Item? Item { get; set; }

    public virtual decimal? Total => Item?.ListPrice * Quantity;

    public override bool Equals(object? obj)
    {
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

    public virtual int StatusLineNumber { get; set; }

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

    public virtual List<LineItem> LineItems { get; set; } = new();

    public virtual string FormattedOrderDate => OrderDate.ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture);

    public override bool Equals(object? obj)
    {
        return obj is Order other
            && OrderId == other.OrderId
            && StatusLineNumber == other.StatusLineNumber;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(OrderId, StatusLineNumber);
    }
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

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

    public virtual string Name { get; set; } = null!;

    public virtual int NextId { get; set; }
}
```

FILE: Inventory.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Inventory
{
    public virtual string ItemId { get; set; } = null!;

    public virtual int Qty { get; set; }
}
```

FILE: Mappings.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" auto-import="true">

  <class name="org.mybatis.jpetstore.domain.Account" mutable="false">
    <subselect>
      SELECT
        SIGNON.USERNAME AS username,
        SIGNON.PASSWORD AS password,
        ACCOUNT.EMAIL AS email,
        ACCOUNT.FIRSTNAME AS firstname,
        ACCOUNT.LASTNAME AS lastname,
        ACCOUNT.STATUS AS status,
        ACCOUNT.ADDR1 AS address1,
        ACCOUNT.ADDR2 AS address2,
        ACCOUNT.CITY AS city,
        ACCOUNT.STATE AS state,
        ACCOUNT.ZIP AS zip,
        ACCOUNT.COUNTRY AS country,
        ACCOUNT.PHONE AS phone,
        PROFILE.LANGPREF AS langpref,
        PROFILE.FAVCATEGORY AS favcategory,
        CAST(CASE WHEN PROFILE.MYLISTOPT <> 0 THEN 1 ELSE 0 END AS bit) AS listoption,
        CAST(CASE WHEN PROFILE.BANNEROPT <> 0 THEN 1 ELSE 0 END AS bit) AS banneroption,
        BANNERDATA.BANNERNAME AS bannername
      FROM {{schema}}.ACCOUNT
      INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
      INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
      INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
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
    <property name="FavouriteCategoryId" column="favcategory" type="String" />
    <property name="LanguagePreference" column="langpref" type="String" />
    <property name="ListOption" column="listoption" type="Boolean" />
    <property name="BannerOption" column="banneroption" type="Boolean" />
    <property name="BannerName" column="bannername" type="String" />
  </class>

  <class name="org.mybatis.jpetstore.domain.Category" table="category" schema="{{schema}}">
    <id name="CategoryId" column="catid" type="String">
      <generator class="assigned" />
    </id>
    <property name="Name" column="name" type="String" />
    <property name="Description" column="descn" type="String" />
  </class>

  <class name="org.mybatis.jpetstore.domain.Product" table="product" schema="{{schema}}">
    <id name="ProductId" column="productid" type="String">
      <generator class="assigned" />
    </id>
    <property name="CategoryId" column="category" type="String" />
    <property name="Name" column="name" type="String" />
    <property name="Description" column="descn" type="String" />
  </class>

  <class name="org.mybatis.jpetstore.domain.Item" mutable="false">
    <subselect>
      SELECT
        I.ITEMID AS itemid,
        I.LISTPRICE AS listprice,
        I.UNITCOST AS unitcost,
        COALESCE(I.SUPPLIER, 0) AS supplierid,
        I.STATUS AS status,
        I.ATTR1 AS attribute1,
        I.ATTR2 AS attribute2,
        I.ATTR3 AS attribute3,
        I.ATTR4 AS attribute4,
        I.ATTR5 AS attribute5,
        I.PRODUCTID AS productid,
        V.QTY AS quantity
      FROM {{schema}}.ITEM I
      INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
      LEFT OUTER JOIN {{schema}}.INVENTORY V ON V.ITEMID = I.ITEMID
    </subselect>
    <id name="ItemId" column="itemid" type="String">
      <generator class="assigned" />
    </id>
    <property name="SupplierId" column="supplierid" type="Int32" />
    <property name="ListPrice" column="listprice" type="Decimal" />
    <property name="UnitCost" column="unitcost" type="Decimal" />
    <property name="Status" column="status" type="String" />
    <property name="Attribute1" column="attribute1" type="String" />
    <property name="Attribute2" column="attribute2" type="String" />
    <property name="Attribute3" column="attribute3" type="String" />
    <property name="Attribute4" column="attribute4" type="String" />
    <property name="Attribute5" column="attribute5" type="String" />
    <property name="Quantity" column="quantity" type="Int32" />
    <many-to-one name="Product" column="productid" class="org.mybatis.jpetstore.domain.Product" not-null="true" />
  </class>

  <class name="org.mybatis.jpetstore.domain.LineItem" table="lineitem" schema="{{schema}}" mutable="false">
    <composite-id mapped="true">
      <key-property name="OrderId" column="orderid" type="Int32" />
      <key-property name="LineNumber" column="linenum" type="Int32" />
    </composite-id>
    <property name="ItemId" column="itemid" type="String" />
    <property name="Quantity" column="quantity" type="Int32" />
    <property name="UnitPrice" column="unitprice" type="Decimal" />
  </class>

  <class name="org.mybatis.jpetstore.domain.Order" mutable="false">
    <subselect>
      SELECT
        ORDERS.ORDERID AS orderid,
        ORDERSTATUS.LINENUM AS statuslinenumber,
        ORDERS.USERID AS username,
        ORDERS.ORDERDATE AS orderdate,
        ORDERS.SHIPADDR1 AS shipaddr1,
        ORDERS.SHIPADDR2 AS shipaddr2,
        ORDERS.SHIPCITY AS shipcity,
        ORDERS.SHIPSTATE AS shipstate,
        ORDERS.SHIPZIP AS shipzip,
        ORDERS.SHIPCOUNTRY AS shipcountry,
        ORDERS.BILLADDR1 AS billaddr1,
        ORDERS.BILLADDR2 AS billaddr2,
        ORDERS.BILLCITY AS billcity,
        ORDERS.BILLSTATE AS billstate,
        ORDERS.BILLZIP AS billzip,
        ORDERS.BILLCOUNTRY AS billcountry,
        ORDERS.COURIER AS courier,
        ORDERS.TOTALPRICE AS totalprice,
        ORDERS.BILLTOFIRSTNAME AS billtofirstname,
        ORDERS.BILLTOLASTNAME AS billtolastname,
        ORDERS.SHIPTOFIRSTNAME AS shiptofirstname,
        ORDERS.SHIPTOLASTNAME AS shiptolastname,
        ORDERS.CREDITCARD AS creditcard,
        ORDERS.EXPRDATE AS exprdate,
        ORDERS.CARDTYPE AS cardtype,
        ORDERS.LOCALE AS locale,
        ORDERSTATUS.STATUS AS status
      FROM {{schema}}.ORDERS
      INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
    </subselect>
    <composite-id mapped="true">
      <key-property name="OrderId" column="orderid" type="Int32" />
      <key-property name="StatusLineNumber" column="statuslinenumber" type="Int32" />
    </composite-id>
    <property name="Username" column="username" type="String" />
    <property name="OrderDate" column="orderdate" type="DateTime" />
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
    <property name="TotalPrice" column="totalprice" type="Decimal" />
    <property name="BillToFirstName" column="billtofirstname" type="String" />
    <property name="BillToLastName" column="billtolastname" type="String" />
    <property name="ShipToFirstName" column="shiptofirstname" type="String" />
    <property name="ShipToLastName" column="shiptolastname" type="String" />
    <property name="CreditCard" column="creditcard" type="String" />
    <property name="ExpiryDate" column="exprdate" type="String" />
    <property name="CardType" column="cardtype" type="String" />
    <property name="Locale" column="locale" type="String" />
    <property name="Status" column="status" type="String" />
  </class>

  <class name="org.mybatis.jpetstore.domain.Sequence" table="sequence" schema="{{schema}}">
    <id name="Name" column="name" type="String">
      <generator class="assigned" />
    </id>
    <property name="NextId" column="nextid" type="Int32" />
  </class>

  <class name="org.mybatis.jpetstore.domain.Inventory" table="inventory" schema="{{schema}}">
    <id name="ItemId" column="itemid" type="String">
      <generator class="assigned" />
    </id>
    <property name="Qty" column="qty" type="Int32" />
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
        const string hql = "from Account a where a.Username = :username";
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

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    public static IQuery GetCategory(ISession session, string categoryId)
    {
        const string hql = "from Category c where c.CategoryId = :categoryId";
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

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    public static IQuery GetItemListByProduct(ISession session, string productId)
    {
        const string hql = "from Item i where i.Product.ProductId = :productId";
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
        const string hql = "from Item i where i.ItemId = :itemId and i.Quantity is not null";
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
        const string hql = "select v.Qty from Inventory v where v.ItemId = :itemId";
        return session.CreateQuery(hql)
            .SetParameter("itemId", itemId);
    }
}
```

FILE: GetInventoryQuantity.hql | HqlQuery
```text
select v.Qty from Inventory v where v.ItemId = :itemId
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
    public static IQuery GetLineItemsByOrderId(ISession session, int orderId)
    {
        const string hql = "from LineItem l where l.OrderId = :orderId";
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
        const string hql = "from org.mybatis.jpetstore.domain.Order o where o.OrderId = :orderId";
        return session.CreateQuery(hql)
            .SetParameter("orderId", orderId);
    }
}
```

FILE: GetOrder.hql | HqlQuery
```text
from org.mybatis.jpetstore.domain.Order o where o.OrderId = :orderId
```

FILE: GetOrdersByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    public static IQuery GetOrdersByUsername(ISession session, string username)
    {
        const string hql = "from org.mybatis.jpetstore.domain.Order o where o.Username = :username order by o.OrderDate";
        return session.CreateQuery(hql)
            .SetParameter("username", username);
    }
}
```

FILE: GetOrdersByUsername.hql | HqlQuery
```text
from org.mybatis.jpetstore.domain.Order o where o.Username = :username order by o.OrderDate
```

FILE: GetProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
    public static IQuery GetProduct(ISession session, string productId)
    {
        const string hql = "from Product p where p.ProductId = :productId";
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
        const string hql = "from Product p where p.CategoryId = :categoryId";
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
        const string hql = "from Product p where lower(p.Name) like :keywords";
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
    public static IQuery GetSequence(ISession session, string name)
    {
        const string hql = "from Sequence s where s.Name = :name";
        return session.CreateQuery(hql)
            .SetParameter("name", name);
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
  "model": "Claude (Anthropic), exact version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace of the entity and query files is org.mybatis.jpetstore.domain, the Java package of the domain classes.",
    "Every public member of the mapped entity classes is public virtual, including the members that no mapping names (LineItem.Item, LineItem.Total, Order.LineItems, Order.FormattedOrderDate), so that NHibernate's proxies accept the classes.",
    "Account, Item and Order are mapped read-only (mutable=false) to SQL subselects that repeat the joins of the MyBatis queries; the subselect text uses the {{schema}} placeholder.",
    "Account maps SIGNON.PASSWORD as Password although the returned field list omits it; the field does not change the compared fields.",
    "Account.ListOption and BannerOption are read as CAST(CASE WHEN column <> 0 THEN 1 ELSE 0 END AS bit) of the int columns MYLISTOPT and BANNEROPT, so that a null column gives false, as MyBatis leaves a primitive boolean at its default for a null value.",
    "Item.Quantity is int? because the Item subselect uses LEFT OUTER JOIN to INVENTORY, so that GetItemListByProduct keeps items without an inventory row as the source does; GetItem adds 'i.Quantity is not null' to keep the source's inner join to INVENTORY.",
    "Item.SupplierId is int; the subselect reads COALESCE(ITEM.SUPPLIER, 0), so that a null column gives 0, as MyBatis leaves a primitive int at its default for a null value.",
    "Inventory entity class added (no Java counterpart) to map the INVENTORY table for GetInventoryQuantity.",
    "GetInventoryQuantity is HQL 'select v.Qty ...'. NHibernate returns a single selected column as a scalar per row, not as a one-element array; the caller is assumed to accept the scalar, whose value equals the source's int result.",
    "Order is mapped with a composite id (OrderId, StatusLineNumber), the second part being ORDERSTATUS.LINENUM, so that an order with several status rows gives one entity per row, as the source query returns one row per status row. StatusLineNumber has no Java counterpart and is not in the field lists; it is not compared.",
    "Order subselect joins ORDERSTATUS on the order id only, as the source query does.",
    "Order.OrderDate is DateTime read from the SQL date column; the source reads it as LocalDateTime at midnight, the same instant.",
    "Order queries use the full entity name org.mybatis.jpetstore.domain.Order in HQL, because the bare word Order is a keyword of the HQL grammar; the full name after a dot is read as an identifier.",
    "GetOrdersByUsername orders by OrderDate only, as the source does; the relative order of rows with the same date is left to SQL Server in both, so it is not guaranteed to match.",
    "Order.TotalPrice, Item prices and LineItem.UnitPrice are decimal (decimal(10,2) in the schema).",
    "Ids are trimmed in the setters of Category.CategoryId, Item.ItemId and Product.ProductId, as the Java setters do; the other properties are not trimmed, as in the source.",
    "LineItem uses a mapped composite id (OrderId, LineNumber) with Equals and GetHashCode overridden on those two properties; LineItem is mapped to the LINEITEM table directly.",
    "LineItem.Item is not loaded by the source query, so it is not mapped; LineItem.Total is computed from Item and Quantity and is null when Item is not set.",
    "Order.LineItems is not mapped (the source query does not load it); it is a plain list.",
    "Java members not translated: Serializable and serialVersionUID (no C# equivalent in the entities); toString methods; the LineItem(int, CartItem) constructor, Order.initOrder and Order.addLineItem, because the Cart and CartItem types are not in the input.",
    "The Order.getFormattedOrderDate method is kept as FormattedOrderDate, using the invariant culture and the Java pattern yyyy/MM/dd HH:mm:ss.",
    "Insert and update mapper methods are not translated, because the request covers the queries only and the translation creates and changes no data.",
    "GetSequence is translated as an extra query file, although the request does not list it; its parameter is name, the Sequence.name value the source reads.",
    "No native SQL is used, so no SqlQuery file exists. Every query is HQL with a matching HqlQuery file, and each method takes the parameters under the names of the source.",
    "Parameters of string type are bound as NHibernate String values; with the SQL_Latin1_General_CP1_CI_AS collation and ASCII data the results equal the varchar comparisons of the source.",
    "The mapping file is one document named Mappings.hbm.xml, with no assembly attribute; class names are fully qualified in the mapping and HQL uses the short names through auto-import, except for Order, which is written in full.",
    "Column aliases in the subselects use lowercase names chosen by the translation; they do not affect the returned rows."
  ]
}
```