FILE: Account.cs | CSharpEntity
```csharp
namespace Shop;

public class Account
{
    public virtual string? username { get; set; }
    public virtual string? password { get; set; }
    public virtual string? email { get; set; }
    public virtual string? firstName { get; set; }
    public virtual string? lastName { get; set; }
    public virtual string? status { get; set; }
    public virtual string? address1 { get; set; }
    public virtual string? address2 { get; set; }
    public virtual string? city { get; set; }
    public virtual string? state { get; set; }
    public virtual string? zip { get; set; }
    public virtual string? country { get; set; }
    public virtual string? phone { get; set; }
    public virtual string? favouriteCategoryId { get; set; }
    public virtual string? languagePreference { get; set; }
    public virtual bool listOption { get; set; }
    public virtual bool bannerOption { get; set; }
    public virtual string? bannerName { get; set; }
}
```

FILE: Category.cs | CSharpEntity
```csharp
namespace Shop;

public class Category
{
    private string? _categoryId;

    public virtual string? categoryId
    {
        get => _categoryId;
        set => _categoryId = value?.Trim();
    }

    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
}
```

FILE: Item.cs | CSharpEntity
```csharp
namespace Shop;

public class Item
{
    private string? _itemId;

    public virtual string? itemId
    {
        get => _itemId;
        set => _itemId = value?.Trim();
    }

    public virtual decimal? listPrice { get; set; }
    public virtual decimal? unitCost { get; set; }
    public virtual int supplierId { get; set; }
    public virtual string? status { get; set; }
    public virtual string? attribute1 { get; set; }
    public virtual string? attribute2 { get; set; }
    public virtual string? attribute3 { get; set; }
    public virtual string? attribute4 { get; set; }
    public virtual string? attribute5 { get; set; }
    public virtual Product? product { get; set; }
    public virtual int quantity { get; set; }
    public virtual bool inventoryExists { get; set; }
    public virtual bool itemExists { get; set; }
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
namespace Shop;

public class LineItem
{
    public virtual int orderId { get; set; }
    public virtual int lineNumber { get; set; }
    public virtual int quantity { get; set; }
    public virtual string? itemId { get; set; }
    public virtual decimal? unitPrice { get; set; }
    public virtual Item? item { get; set; }
    public virtual decimal? total { get; set; }

    public override bool Equals(object? obj)
    {
        return obj is LineItem other
            && orderId == other.orderId
            && lineNumber == other.lineNumber;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(orderId, lineNumber);
    }
}
```

FILE: Order.cs | CSharpEntity
```csharp
namespace Shop;

public class Order
{
    public virtual int orderId { get; set; }
    public virtual int statusLineNumber { get; set; }
    public virtual string? username { get; set; }
    public virtual DateTime orderDate { get; set; }
    public virtual string? shipAddress1 { get; set; }
    public virtual string? shipAddress2 { get; set; }
    public virtual string? shipCity { get; set; }
    public virtual string? shipState { get; set; }
    public virtual string? shipZip { get; set; }
    public virtual string? shipCountry { get; set; }
    public virtual string? billAddress1 { get; set; }
    public virtual string? billAddress2 { get; set; }
    public virtual string? billCity { get; set; }
    public virtual string? billState { get; set; }
    public virtual string? billZip { get; set; }
    public virtual string? billCountry { get; set; }
    public virtual string? courier { get; set; }
    public virtual decimal totalPrice { get; set; }
    public virtual string? billToFirstName { get; set; }
    public virtual string? billToLastName { get; set; }
    public virtual string? shipToFirstName { get; set; }
    public virtual string? shipToLastName { get; set; }
    public virtual string? creditCard { get; set; }
    public virtual string? expiryDate { get; set; }
    public virtual string? cardType { get; set; }
    public virtual string? locale { get; set; }
    public virtual string? status { get; set; }
    public virtual List<LineItem> lineItems { get; set; } = new List<LineItem>();

    public override bool Equals(object? obj)
    {
        return obj is Order other
            && orderId == other.orderId
            && statusLineNumber == other.statusLineNumber;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(orderId, statusLineNumber);
    }
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace Shop;

public class Product
{
    private string? _productId;

    public virtual string? productId
    {
        get => _productId;
        set => _productId = value?.Trim();
    }

    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual string? categoryId { get; set; }
}
```

FILE: Sequence.cs | CSharpEntity
```csharp
namespace Shop;

public class Sequence
{
    public virtual string? name { get; set; }
    public virtual int nextId { get; set; }
}
```

FILE: Account.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.Account" mutable="false">
    <subselect><![CDATA[
      SELECT
        S.USERNAME AS username,
        S.PASSWORD AS password,
        A.EMAIL AS email,
        A.FIRSTNAME AS firstName,
        A.LASTNAME AS lastName,
        A.STATUS AS status,
        A.ADDR1 AS address1,
        A.ADDR2 AS address2,
        A.CITY AS city,
        A.STATE AS state,
        A.ZIP AS zip,
        A.COUNTRY AS country,
        A.PHONE AS phone,
        P.LANGPREF AS languagePreference,
        P.FAVCATEGORY AS favouriteCategoryId,
        ISNULL(CAST(P.MYLISTOPT AS bit), 0) AS listOption,
        ISNULL(CAST(P.BANNEROPT AS bit), 0) AS bannerOption,
        B.BANNERNAME AS bannerName
      FROM [{{schema}}].ACCOUNT A
      INNER JOIN [{{schema}}].SIGNON S ON S.USERNAME = A.USERID
      INNER JOIN [{{schema}}].PROFILE P ON P.USERID = A.USERID
      INNER JOIN [{{schema}}].BANNERDATA B ON P.FAVCATEGORY = B.FAVCATEGORY
    ]]></subselect>
    <id name="username" column="username" type="String">
      <generator class="assigned" />
    </id>
    <property name="password" column="password" type="String" />
    <property name="email" column="email" type="String" />
    <property name="firstName" column="firstName" type="String" />
    <property name="lastName" column="lastName" type="String" />
    <property name="status" column="status" type="String" />
    <property name="address1" column="address1" type="String" />
    <property name="address2" column="address2" type="String" />
    <property name="city" column="city" type="String" />
    <property name="state" column="state" type="String" />
    <property name="zip" column="zip" type="String" />
    <property name="country" column="country" type="String" />
    <property name="phone" column="phone" type="String" />
    <property name="languagePreference" column="languagePreference" type="String" />
    <property name="favouriteCategoryId" column="favouriteCategoryId" type="String" />
    <property name="listOption" column="listOption" type="Boolean" />
    <property name="bannerOption" column="bannerOption" type="Boolean" />
    <property name="bannerName" column="bannerName" type="String" />
  </class>
</hibernate-mapping>
```

FILE: Category.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.Category" schema="{{schema}}" table="category">
    <id name="categoryId" column="catid" type="String">
      <generator class="assigned" />
    </id>
    <property name="name" column="name" type="String" />
    <property name="description" column="descn" type="String" />
  </class>
</hibernate-mapping>
```

FILE: Item.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.Item" mutable="false">
    <subselect><![CDATA[
      SELECT
        ISNULL(I.ITEMID, V.ITEMID) AS itemId,
        I.LISTPRICE AS listPrice,
        I.UNITCOST AS unitCost,
        ISNULL(I.SUPPLIER, 0) AS supplierId,
        I.STATUS AS status,
        I.ATTR1 AS attribute1,
        I.ATTR2 AS attribute2,
        I.ATTR3 AS attribute3,
        I.ATTR4 AS attribute4,
        I.ATTR5 AS attribute5,
        I.PRODUCTID AS productId,
        ISNULL(V.QTY, 0) AS quantity,
        CAST(CASE WHEN V.ITEMID IS NULL THEN 0 ELSE 1 END AS bit) AS inventoryExists,
        CAST(CASE WHEN I.ITEMID IS NULL THEN 0 ELSE 1 END AS bit) AS itemExists
      FROM [{{schema}}].ITEM I
      FULL OUTER JOIN [{{schema}}].INVENTORY V ON V.ITEMID = I.ITEMID
    ]]></subselect>
    <id name="itemId" column="itemId" type="String">
      <generator class="assigned" />
    </id>
    <property name="listPrice" column="listPrice" type="Decimal" />
    <property name="unitCost" column="unitCost" type="Decimal" />
    <property name="supplierId" column="supplierId" type="Int32" />
    <property name="status" column="status" type="String" />
    <property name="attribute1" column="attribute1" type="String" />
    <property name="attribute2" column="attribute2" type="String" />
    <property name="attribute3" column="attribute3" type="String" />
    <property name="attribute4" column="attribute4" type="String" />
    <property name="attribute5" column="attribute5" type="String" />
    <many-to-one name="product" class="Shop.Product" column="productId" />
    <property name="quantity" column="quantity" type="Int32" />
    <property name="inventoryExists" column="inventoryExists" type="Boolean" />
    <property name="itemExists" column="itemExists" type="Boolean" />
  </class>
</hibernate-mapping>
```

FILE: LineItem.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.LineItem" schema="{{schema}}" table="lineitem">
    <composite-id>
      <key-property name="orderId" column="orderid" type="Int32" />
      <key-property name="lineNumber" column="linenum" type="Int32" />
    </composite-id>
    <property name="itemId" column="itemid" type="String" />
    <property name="quantity" column="quantity" type="Int32" />
    <property name="unitPrice" column="unitprice" type="Decimal" />
  </class>
</hibernate-mapping>
```

FILE: Order.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.Order" mutable="false">
    <subselect><![CDATA[
      SELECT
        O.BILLADDR1 AS billAddress1,
        O.BILLADDR2 AS billAddress2,
        O.BILLCITY AS billCity,
        O.BILLCOUNTRY AS billCountry,
        O.BILLSTATE AS billState,
        O.BILLTOFIRSTNAME AS billToFirstName,
        O.BILLTOLASTNAME AS billToLastName,
        O.BILLZIP AS billZip,
        O.SHIPADDR1 AS shipAddress1,
        O.SHIPADDR2 AS shipAddress2,
        O.SHIPCITY AS shipCity,
        O.SHIPCOUNTRY AS shipCountry,
        O.SHIPSTATE AS shipState,
        O.SHIPTOFIRSTNAME AS shipToFirstName,
        O.SHIPTOLASTNAME AS shipToLastName,
        O.SHIPZIP AS shipZip,
        O.CARDTYPE AS cardType,
        O.COURIER AS courier,
        O.CREDITCARD AS creditCard,
        O.EXPRDATE AS expiryDate,
        O.LOCALE AS locale,
        O.ORDERDATE AS orderDate,
        O.ORDERID AS orderId,
        O.TOTALPRICE AS totalPrice,
        O.USERID AS username,
        S.STATUS AS status,
        S.LINENUM AS statusLineNumber
      FROM [{{schema}}].ORDERS O
      INNER JOIN [{{schema}}].ORDERSTATUS S ON O.ORDERID = S.ORDERID
    ]]></subselect>
    <composite-id>
      <key-property name="orderId" column="orderId" type="Int32" />
      <key-property name="statusLineNumber" column="statusLineNumber" type="Int32" />
    </composite-id>
    <property name="billAddress1" column="billAddress1" type="String" />
    <property name="billAddress2" column="billAddress2" type="String" />
    <property name="billCity" column="billCity" type="String" />
    <property name="billCountry" column="billCountry" type="String" />
    <property name="billState" column="billState" type="String" />
    <property name="billToFirstName" column="billToFirstName" type="String" />
    <property name="billToLastName" column="billToLastName" type="String" />
    <property name="billZip" column="billZip" type="String" />
    <property name="shipAddress1" column="shipAddress1" type="String" />
    <property name="shipAddress2" column="shipAddress2" type="String" />
    <property name="shipCity" column="shipCity" type="String" />
    <property name="shipCountry" column="shipCountry" type="String" />
    <property name="shipState" column="shipState" type="String" />
    <property name="shipToFirstName" column="shipToFirstName" type="String" />
    <property name="shipToLastName" column="shipToLastName" type="String" />
    <property name="shipZip" column="shipZip" type="String" />
    <property name="cardType" column="cardType" type="String" />
    <property name="courier" column="courier" type="String" />
    <property name="creditCard" column="creditCard" type="String" />
    <property name="expiryDate" column="expiryDate" type="String" />
    <property name="locale" column="locale" type="String" />
    <property name="orderDate" column="orderDate" type="Date" />
    <property name="totalPrice" column="totalPrice" type="Decimal" />
    <property name="username" column="username" type="String" />
    <property name="status" column="status" type="String" />
  </class>
</hibernate-mapping>
```

FILE: Product.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.Product" schema="{{schema}}" table="product">
    <id name="productId" column="productid" type="String">
      <generator class="assigned" />
    </id>
    <property name="name" column="name" type="String" />
    <property name="description" column="descn" type="String" />
    <property name="categoryId" column="category" type="String" />
  </class>
</hibernate-mapping>
```

FILE: Sequence.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.Sequence" schema="{{schema}}" table="`sequence`">
    <id name="name" column="name" type="String">
      <generator class="assigned" />
    </id>
    <property name="nextId" column="nextid" type="Int32" />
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
        return session.CreateQuery("from Shop.Account a where a.username = :username")
            .SetParameter("username", username);
    }
}
```

FILE: GetAccountByUsername.hql | HqlQuery
```hql
from Shop.Account a where a.username = :username
```

FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static IQuery GetAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        return session.CreateQuery("from Shop.Account a where a.username = :username and a.password = :password")
            .SetParameter("username", username)
            .SetParameter("password", password);
    }
}
```

FILE: GetAccountByUsernameAndPassword.hql | HqlQuery
```hql
from Shop.Account a where a.username = :username and a.password = :password
```

FILE: GetCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetCategoryQuery
{
    public static IQuery GetCategory(ISession session, string categoryId)
    {
        return session.CreateQuery("from Shop.Category c where c.categoryId = :categoryId")
            .SetParameter("categoryId", categoryId);
    }
}
```

FILE: GetCategory.hql | HqlQuery
```hql
from Shop.Category c where c.categoryId = :categoryId
```

FILE: GetCategoryList.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetCategoryListQuery
{
    public static IQuery GetCategoryList(ISession session)
    {
        return session.CreateQuery("from Shop.Category");
    }
}
```

FILE: GetCategoryList.hql | HqlQuery
```hql
from Shop.Category
```

FILE: GetItemListByProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetItemListByProductQuery
{
    public static IQuery GetItemListByProduct(ISession session, string productId)
    {
        return session.CreateQuery("from Shop.Item i where i.itemExists = true and i.product.productId = :productId")
            .SetParameter("productId", productId);
    }
}
```

FILE: GetItemListByProduct.hql | HqlQuery
```hql
from Shop.Item i where i.itemExists = true and i.product.productId = :productId
```

FILE: GetItem.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetItemQuery
{
    public static IQuery GetItem(ISession session, string itemId)
    {
        return session.CreateQuery("from Shop.Item i where i.itemId = :itemId and i.itemExists = true and i.inventoryExists = true")
            .SetParameter("itemId", itemId);
    }
}
```

FILE: GetItem.hql | HqlQuery
```hql
from Shop.Item i where i.itemId = :itemId and i.itemExists = true and i.inventoryExists = true
```

FILE: GetInventoryQuantity.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetInventoryQuantityQuery
{
    public static IQuery GetInventoryQuantity(ISession session, string itemId)
    {
        return session.CreateQuery("select i.quantity from Shop.Item i where i.itemId = :itemId and i.inventoryExists = true")
            .SetParameter("itemId", itemId);
    }
}
```

FILE: GetInventoryQuantity.hql | HqlQuery
```hql
select i.quantity from Shop.Item i where i.itemId = :itemId and i.inventoryExists = true
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetLineItemsByOrderIdQuery
{
    public static IQuery GetLineItemsByOrderId(ISession session, int orderId)
    {
        return session.CreateQuery("from Shop.LineItem l where l.orderId = :orderId")
            .SetParameter("orderId", orderId);
    }
}
```

FILE: GetLineItemsByOrderId.hql | HqlQuery
```hql
from Shop.LineItem l where l.orderId = :orderId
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
        return session.Query<Order>().Where(o => o.orderId == orderId);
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
            .Where(o => o.username == username)
            .OrderBy(o => o.orderDate);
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
        return session.CreateQuery("from Shop.Product p where p.productId = :productId")
            .SetParameter("productId", productId);
    }
}
```

FILE: GetProduct.hql | HqlQuery
```hql
from Shop.Product p where p.productId = :productId
```

FILE: GetProductListByCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetProductListByCategoryQuery
{
    public static IQuery GetProductListByCategory(ISession session, string categoryId)
    {
        return session.CreateQuery("from Shop.Product p where p.categoryId = :categoryId")
            .SetParameter("categoryId", categoryId);
    }
}
```

FILE: GetProductListByCategory.hql | HqlQuery
```hql
from Shop.Product p where p.categoryId = :categoryId
```

FILE: SearchProductList.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class SearchProductListQuery
{
    public static IQuery SearchProductList(ISession session, string keywords)
    {
        return session.CreateQuery("from Shop.Product p where lower(p.name) like :keywords")
            .SetParameter("keywords", keywords);
    }
}
```

FILE: SearchProductList.hql | HqlQuery
```hql
from Shop.Product p where lower(p.name) like :keywords
```

REPORT:
```json
{
  "model": "GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the thirteen read queries listed under 'How the query is called' are emitted as query methods; the mutating mapper methods and the uncalled SequenceMapper.getSequence are not emitted. The Sequence entity and its mapping are included because Sequence is an input domain class.",
    "Account, Item, and Order are mapped as read-only entities over SQL subselects so that their join semantics and projected columns match the source mapper SQL.",
    "LineItem and Order use composite identifiers and override Equals and GetHashCode as NHibernate requires. Order's hidden statusLineNumber preserves multiple ORDERSTATUS rows for the same order.",
    "Item uses a full outer join between ITEM and INVENTORY with hidden itemExists and inventoryExists flags, so GetInventoryQuantity also returns an inventory row that has no matching ITEM row, while GetItem still requires both rows.",
    "SQL ISNULL and CAST expressions reproduce MyBatis conversions of nullable integer columns to primitive integer or Boolean values, including zero or false for NULL.",
    "The setters of Category.categoryId, Product.productId, and Item.itemId trim values as their input Java setters do.",
    "The source ORDER BY ORDERDATE has no secondary ordering; the translated GetOrdersByUsername query likewise orders only by orderDate, so equal order dates have the same unspecified tie behavior.",
    "GetOrder and GetOrdersByUsername use NHibernate's LINQ provider; the other queries use HQL.",
    "The reserved table name sequence is explicitly quoted with NHibernate backticks; every table reference uses {{schema}}."
  ]
}
```