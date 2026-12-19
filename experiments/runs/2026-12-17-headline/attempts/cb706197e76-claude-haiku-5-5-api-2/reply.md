FILE: Account.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Account
{
    public virtual string username { get; set; } = default!;
    public virtual string password { get; set; } = default!;
    public virtual string email { get; set; } = default!;
    public virtual string firstName { get; set; } = default!;
    public virtual string lastName { get; set; } = default!;
    public virtual string? status { get; set; }
    public virtual string address1 { get; set; } = default!;
    public virtual string? address2 { get; set; }
    public virtual string city { get; set; } = default!;
    public virtual string state { get; set; } = default!;
    public virtual string zip { get; set; } = default!;
    public virtual string country { get; set; } = default!;
    public virtual string phone { get; set; } = default!;
    public virtual string? favouriteCategoryId { get; set; }
    public virtual string languagePreference { get; set; } = default!;
    public virtual bool listOption { get; set; }
    public virtual bool bannerOption { get; set; }
    public virtual string? bannerName { get; set; }
}
```

FILE: Category.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Category
{
    public virtual string categoryId { get; set; } = default!;
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
}
```

FILE: Item.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Item
{
    public virtual string itemId { get; set; } = default!;
    public virtual decimal? listPrice { get; set; }
    public virtual decimal? unitCost { get; set; }
    public virtual int? supplierId { get; set; }
    public virtual string? status { get; set; }
    public virtual string? attribute1 { get; set; }
    public virtual string? attribute2 { get; set; }
    public virtual string? attribute3 { get; set; }
    public virtual string? attribute4 { get; set; }
    public virtual string? attribute5 { get; set; }
    public virtual Product product { get; set; } = default!;
    public virtual int? quantity { get; set; }
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class LineItem
{
    public virtual int orderId { get; set; }
    public virtual int lineNumber { get; set; }
    public virtual int quantity { get; set; }
    public virtual string itemId { get; set; } = default!;
    public virtual decimal unitPrice { get; set; }

    public Item? item { get; set; }

    public decimal? total => item?.listPrice * quantity;

    public override bool Equals(object? obj)
    {
        return obj is LineItem other && orderId == other.orderId && lineNumber == other.lineNumber;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(orderId, lineNumber);
    }
}
```

FILE: Order.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Order
{
    public virtual int orderId { get; set; }
    public virtual string username { get; set; } = default!;
    public virtual DateTime orderDate { get; set; }
    public virtual string shipAddress1 { get; set; } = default!;
    public virtual string? shipAddress2 { get; set; }
    public virtual string shipCity { get; set; } = default!;
    public virtual string shipState { get; set; } = default!;
    public virtual string shipZip { get; set; } = default!;
    public virtual string shipCountry { get; set; } = default!;
    public virtual string billAddress1 { get; set; } = default!;
    public virtual string? billAddress2 { get; set; }
    public virtual string billCity { get; set; } = default!;
    public virtual string billState { get; set; } = default!;
    public virtual string billZip { get; set; } = default!;
    public virtual string billCountry { get; set; } = default!;
    public virtual string courier { get; set; } = default!;
    public virtual decimal totalPrice { get; set; }
    public virtual string billToFirstName { get; set; } = default!;
    public virtual string billToLastName { get; set; } = default!;
    public virtual string shipToFirstName { get; set; } = default!;
    public virtual string shipToLastName { get; set; } = default!;
    public virtual string creditCard { get; set; } = default!;
    public virtual string expiryDate { get; set; } = default!;
    public virtual string cardType { get; set; } = default!;
    public virtual string locale { get; set; } = default!;
    public virtual string status { get; set; } = default!;

    public List<LineItem> lineItems { get; set; } = new();
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Product
{
    public virtual string productId { get; set; } = default!;
    public virtual string categoryId { get; set; } = default!;
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
}
```

FILE: Sequence.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Sequence
{
    public virtual string name { get; set; } = default!;
    public virtual int nextId { get; set; }
}
```

FILE: Domain.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">

  <class name="Account" mutable="false">
    <subselect>
      SELECT
        SIGNON.USERNAME AS username,
        SIGNON.PASSWORD AS password,
        ACCOUNT.EMAIL AS email,
        ACCOUNT.FIRSTNAME AS firstName,
        ACCOUNT.LASTNAME AS lastName,
        ACCOUNT.STATUS AS status,
        ACCOUNT.ADDR1 AS address1,
        ACCOUNT.ADDR2 AS address2,
        ACCOUNT.CITY AS city,
        ACCOUNT.STATE AS state,
        ACCOUNT.ZIP AS zip,
        ACCOUNT.COUNTRY AS country,
        ACCOUNT.PHONE AS phone,
        PROFILE.LANGPREF AS languagePreference,
        PROFILE.FAVCATEGORY AS favouriteCategoryId,
        PROFILE.MYLISTOPT AS listOption,
        PROFILE.BANNEROPT AS bannerOption,
        BANNERDATA.BANNERNAME AS bannerName
      FROM [{{schema}}].ACCOUNT
      INNER JOIN [{{schema}}].SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
      INNER JOIN [{{schema}}].PROFILE ON PROFILE.USERID = ACCOUNT.USERID
      INNER JOIN [{{schema}}].BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
    </subselect>
    <id name="username" column="username" type="string" />
    <property name="password" column="password" type="string" />
    <property name="email" column="email" type="string" />
    <property name="firstName" column="firstName" type="string" />
    <property name="lastName" column="lastName" type="string" />
    <property name="status" column="status" type="string" />
    <property name="address1" column="address1" type="string" />
    <property name="address2" column="address2" type="string" />
    <property name="city" column="city" type="string" />
    <property name="state" column="state" type="string" />
    <property name="zip" column="zip" type="string" />
    <property name="country" column="country" type="string" />
    <property name="phone" column="phone" type="string" />
    <property name="languagePreference" column="languagePreference" type="string" />
    <property name="favouriteCategoryId" column="favouriteCategoryId" type="string" />
    <property name="listOption" column="listOption" type="NHibernate.Type.NumericBooleanType, NHibernate" />
    <property name="bannerOption" column="bannerOption" type="NHibernate.Type.NumericBooleanType, NHibernate" />
    <property name="bannerName" column="bannerName" type="string" />
  </class>

  <class name="Category" table="category" schema="{{schema}}">
    <id name="categoryId" column="catid" type="string" />
    <property name="name" column="name" type="string" />
    <property name="description" column="descn" type="string" />
  </class>

  <class name="Item" mutable="false">
    <subselect>
      SELECT
        I.ITEMID AS itemId,
        I.LISTPRICE AS listPrice,
        I.UNITCOST AS unitCost,
        I.SUPPLIER AS supplierId,
        I.PRODUCTID AS productId,
        I.STATUS AS status,
        I.ATTR1 AS attribute1,
        I.ATTR2 AS attribute2,
        I.ATTR3 AS attribute3,
        I.ATTR4 AS attribute4,
        I.ATTR5 AS attribute5,
        V.QTY AS quantity
      FROM [{{schema}}].ITEM I
      INNER JOIN [{{schema}}].PRODUCT P ON P.PRODUCTID = I.PRODUCTID
      LEFT OUTER JOIN [{{schema}}].INVENTORY V ON V.ITEMID = I.ITEMID
    </subselect>
    <id name="itemId" column="itemId" type="string" />
    <property name="listPrice" column="listPrice" type="decimal" />
    <property name="unitCost" column="unitCost" type="decimal" />
    <property name="supplierId" column="supplierId" type="int" />
    <property name="status" column="status" type="string" />
    <property name="attribute1" column="attribute1" type="string" />
    <property name="attribute2" column="attribute2" type="string" />
    <property name="attribute3" column="attribute3" type="string" />
    <property name="attribute4" column="attribute4" type="string" />
    <property name="attribute5" column="attribute5" type="string" />
    <many-to-one name="product" column="productId" class="Product" lazy="false" />
    <property name="quantity" column="quantity" type="int" />
  </class>

  <class name="LineItem" table="lineitem" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="orderId" column="orderid" type="int" />
      <key-property name="lineNumber" column="linenum" type="int" />
    </composite-id>
    <property name="quantity" column="quantity" type="int" />
    <property name="itemId" column="itemid" type="string" />
    <property name="unitPrice" column="unitprice" type="decimal" />
  </class>

  <class name="Order" mutable="false">
    <subselect>
      SELECT
        ORDERS.ORDERID AS orderId,
        ORDERS.USERID AS username,
        ORDERS.ORDERDATE AS orderDate,
        ORDERS.SHIPADDR1 AS shipAddress1,
        ORDERS.SHIPADDR2 AS shipAddress2,
        ORDERS.SHIPCITY AS shipCity,
        ORDERS.SHIPSTATE AS shipState,
        ORDERS.SHIPZIP AS shipZip,
        ORDERS.SHIPCOUNTRY AS shipCountry,
        ORDERS.BILLADDR1 AS billAddress1,
        ORDERS.BILLADDR2 AS billAddress2,
        ORDERS.BILLCITY AS billCity,
        ORDERS.BILLSTATE AS billState,
        ORDERS.BILLZIP AS billZip,
        ORDERS.BILLCOUNTRY AS billCountry,
        ORDERS.COURIER AS courier,
        ORDERS.TOTALPRICE AS totalPrice,
        ORDERS.BILLTOFIRSTNAME AS billToFirstName,
        ORDERS.BILLTOLASTNAME AS billToLastName,
        ORDERS.SHIPTOFIRSTNAME AS shipToFirstName,
        ORDERS.SHIPTOLASTNAME AS shipToLastName,
        ORDERS.CREDITCARD AS creditCard,
        ORDERS.EXPRDATE AS expiryDate,
        ORDERS.CARDTYPE AS cardType,
        ORDERS.LOCALE AS locale,
        ORDERSTATUS.STATUS AS status
      FROM [{{schema}}].ORDERS
      INNER JOIN [{{schema}}].ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
    </subselect>
    <id name="orderId" column="orderId" type="int" />
    <property name="username" column="username" type="string" />
    <property name="orderDate" column="orderDate" type="DateTime" />
    <property name="shipAddress1" column="shipAddress1" type="string" />
    <property name="shipAddress2" column="shipAddress2" type="string" />
    <property name="shipCity" column="shipCity" type="string" />
    <property name="shipState" column="shipState" type="string" />
    <property name="shipZip" column="shipZip" type="string" />
    <property name="shipCountry" column="shipCountry" type="string" />
    <property name="billAddress1" column="billAddress1" type="string" />
    <property name="billAddress2" column="billAddress2" type="string" />
    <property name="billCity" column="billCity" type="string" />
    <property name="billState" column="billState" type="string" />
    <property name="billZip" column="billZip" type="string" />
    <property name="billCountry" column="billCountry" type="string" />
    <property name="courier" column="courier" type="string" />
    <property name="totalPrice" column="totalPrice" type="decimal" />
    <property name="billToFirstName" column="billToFirstName" type="string" />
    <property name="billToLastName" column="billToLastName" type="string" />
    <property name="shipToFirstName" column="shipToFirstName" type="string" />
    <property name="shipToLastName" column="shipToLastName" type="string" />
    <property name="creditCard" column="creditCard" type="string" />
    <property name="expiryDate" column="expiryDate" type="string" />
    <property name="cardType" column="cardType" type="string" />
    <property name="locale" column="locale" type="string" />
    <property name="status" column="status" type="string" />
  </class>

  <class name="Product" table="product" schema="{{schema}}">
    <id name="productId" column="productid" type="string" />
    <property name="categoryId" column="category" type="string" />
    <property name="name" column="name" type="string" />
    <property name="description" column="descn" type="string" />
  </class>

  <class name="Sequence" table="sequence" schema="{{schema}}">
    <id name="name" column="name" type="string" />
    <property name="nextId" column="nextid" type="int" />
  </class>

</hibernate-mapping>
```

FILE: getAccountByUsername.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class getAccountByUsernameQuery
{
    public static IQueryable<Account> getAccountByUsername(ISession session, string username)
    {
        return session.Query<Account>().Where(a => a.username == username);
    }
}
```

FILE: getAccountByUsernameAndPassword.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class getAccountByUsernameAndPasswordQuery
{
    public static IQueryable<Account> getAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        return session.Query<Account>().Where(a => a.username == username && a.password == password);
    }
}
```

FILE: getCategory.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class getCategoryQuery
{
    public static IQueryable<Category> getCategory(ISession session, string categoryId)
    {
        return session.Query<Category>().Where(c => c.categoryId == categoryId);
    }
}
```

FILE: getCategoryList.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class getCategoryListQuery
{
    public static IQueryable<Category> getCategoryList(ISession session)
    {
        return session.Query<Category>();
    }
}
```

FILE: getItemListByProduct.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class getItemListByProductQuery
{
    public static IQueryable<Item> getItemListByProduct(ISession session, string productId)
    {
        return session.Query<Item>().Where(i => i.product.productId == productId);
    }
}
```

FILE: getItem.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class getItemQuery
{
    public static IQueryable<Item> getItem(ISession session, string itemId)
    {
        return session.Query<Item>().Where(i => i.itemId == itemId && i.quantity != null);
    }
}
```

FILE: getInventoryQuantity.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class getInventoryQuantityQuery
{
    private const string sql = "SELECT QTY AS value FROM [{{schema}}].INVENTORY WHERE ITEMID = :itemId";

    public static IQuery getInventoryQuantity(ISession session, string itemId)
    {
        return session.CreateSQLQuery(sql).SetParameter("itemId", itemId);
    }
}
```

FILE: getInventoryQuantity.sql | SqlQuery
```sql
SELECT QTY AS value FROM [{{schema}}].INVENTORY WHERE ITEMID = :itemId
```

FILE: getLineItemsByOrderId.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class getLineItemsByOrderIdQuery
{
    public static IQueryable<LineItem> getLineItemsByOrderId(ISession session, int orderId)
    {
        return session.Query<LineItem>().Where(l => l.orderId == orderId);
    }
}
```

FILE: getOrder.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class getOrderQuery
{
    public static IQueryable<Order> getOrder(ISession session, int orderId)
    {
        return session.Query<Order>().Where(o => o.orderId == orderId);
    }
}
```

FILE: getOrdersByUsername.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class getOrdersByUsernameQuery
{
    public static IQueryable<Order> getOrdersByUsername(ISession session, string username)
    {
        return session.Query<Order>().Where(o => o.username == username).OrderBy(o => o.orderDate);
    }
}
```

FILE: getProduct.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class getProductQuery
{
    public static IQueryable<Product> getProduct(ISession session, string productId)
    {
        return session.Query<Product>().Where(p => p.productId == productId);
    }
}
```

FILE: getProductListByCategory.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class getProductListByCategoryQuery
{
    public static IQueryable<Product> getProductListByCategory(ISession session, string categoryId)
    {
        return session.Query<Product>().Where(p => p.categoryId == categoryId);
    }
}
```

FILE: searchProductList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class searchProductListQuery
{
    private const string hql = "from Product p where lower(p.name) like :keywords";

    public static IQuery searchProductList(ISession session, string keywords)
    {
        return session.CreateQuery(hql).SetParameter("keywords", keywords);
    }
}
```

FILE: searchProductList.hql | HqlQuery
```hql
from Product p where lower(p.name) like :keywords
```

FILE: getSequence.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class getSequenceQuery
{
    public static IQueryable<Sequence> getSequence(ISession session, Sequence sequence)
    {
        return session.Query<Sequence>().Where(s => s.name == sequence.name);
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The Java package org.mybatis.jpetstore.domain is kept as the file-scoped C# namespace org.mybatis.jpetstore.domain in the entity and query files.",
    "Property and query/parameter names are kept in the input's camelCase spelling (username, firstName, getAccountByUsername) because NHibernate does not require another spelling; classes keep their names.",
    "Java behaviour (Serializable, serialVersionUID, constructors, initOrder, addLineItem, calculateTotal, getFormattedOrderDate, toString, trimming setters) is not translated; no query uses it. Order.lineItems and LineItem.item are plain unmapped properties because MyBatis never populates them.",
    "LineItem.total is a computed property that yields null when item is null, which is what MyBatis produces for these queries.",
    "Account, Item and Order are read-only (mutable=false) entities mapped through <subselect> to the exact SELECT of the MyBatis statements, so the same rows and joins are used. Account, Item and Order keep the joins as written: ACCOUNT/SIGNON/PROFILE/BANNERDATA as INNER JOINs, ITEM/PRODUCT as INNER JOIN, ORDERS/ORDERSTATUS as INNER JOIN. The subselects carry no ORDER BY, which T-SQL forbids in a subquery; ordering is done by the LINQ query.",
    "Item uses LEFT OUTER JOIN to INVENTORY so that getItemListByProduct keeps items without inventory, as the original does; getItem filters quantity != null, which is the same as the original INNER JOIN to INVENTORY because QTY is NOT NULL. Item.quantity is therefore populated also by getItemListByProduct (MyBatis leaves it 0), and it is int? because the value is absent for such items.",
    "Account.password is selected by the subselect so that getAccountByUsernameAndPassword can filter on SIGNON.PASSWORD; as a consequence Account.password is also populated by getAccountByUsername, where MyBatis leaves it unset.",
    "Order keeps the INNER JOIN to ORDERSTATUS, so an order with several status lines appears several times in the result, as in MyBatis; NHibernate returns the same instance for each of these rows.",
    "The int columns MYLISTOPT and BANNEROPT are mapped to bool with NHibernate.Type.NumericBooleanType, NHibernate. I assume this type exists in NHibernate 5.7.0 and stores 0/1 in an int column; I did not verify it.",
    "Nullable columns are declared as nullable C# types (string?, decimal?, int?) and NOT NULL columns as non-nullable types initialised with default!.",
    "Item.supplierId is int? because ITEM.SUPPLIER is nullable; the Java primitive int would fail on NULL.",
    "The composite key of LineItem is mapped with composite-id mapped=\"true\" on the entity itself; LineItem overrides Equals and GetHashCode on (orderId, lineNumber).",
    "Table dates: the SQL Server date columns ORDERS.ORDERDATE and LocalDateTime are mapped to DateTime. The Java type LocalDateTime has no direct C# counterpart in this mapping.",
    "The table SUPPLIER is not mapped as an entity, because no input statement reads it; the tables SIGNON, PROFILE, BANNERDATA, INVENTORY and ORDERSTATUS are reached only through the subselects and the native SQL query, not as entities of their own.",
    "The insert and update methods of the mapper interfaces (insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, insertLineItem, insertOrder, insertOrderStatus, updateInventoryQuantity, updateSequence) are not translated: the input excerpt leaves their statements out, so there is nothing to translate and the task creates and changes nothing.",
    "The MyBatis <cache /> elements are not translated; a second-level cache needs session factory configuration, which is out of scope.",
    "getSequence keeps the source parameter sequence of type Sequence and reads sequence.name, matching the MyBatis #{name}.",
    "getInventoryQuantity is a native SQL query returning a scalar int; the alias value is kept. Its parameter itemId is passed by name.",
    "Single-row queries (getAccountByUsername, getAccountByUsernameAndPassword, getCategory, getItem, getOrder, getProduct, getSequence) return IQueryable and leave the choice between single and list results to the caller.",
    "searchProductList is an HQL query with lower(p.name) like :keywords; the caller supplies the pattern with its wildcards, as with MyBatis.",
    "The namespace-relative type name for the many-to-one and class references is resolved through the namespace attribute of hibernate-mapping; the mapping file has no assembly attribute.",
    "The table sequence and the column names name, value and timestamp-free names are used unquoted; SQL Server does not reserve them.",
    "The whole translation is not compiled or run; correctness is by reading only."
  ]
}
```