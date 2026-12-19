FILE: org.mybatis.jpetstore.domain.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">

  <class name="Account" mutable="false">
    <subselect>
      SELECT
        SIGNON.USERNAME AS username,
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
      FROM {{schema}}.ACCOUNT
      INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
      INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
      INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
    </subselect>
    <synchronize table="{{schema}}.ACCOUNT" />
    <synchronize table="{{schema}}.SIGNON" />
    <synchronize table="{{schema}}.PROFILE" />
    <synchronize table="{{schema}}.BANNERDATA" />
    <id name="username" column="username">
      <generator class="assigned" />
    </id>
    <property name="email" column="email" />
    <property name="firstName" column="firstName" />
    <property name="lastName" column="lastName" />
    <property name="status" column="status" />
    <property name="address1" column="address1" />
    <property name="address2" column="address2" />
    <property name="city" column="city" />
    <property name="state" column="state" />
    <property name="zip" column="zip" />
    <property name="country" column="country" />
    <property name="phone" column="phone" />
    <property name="favouriteCategoryId" column="favouriteCategoryId" />
    <property name="languagePreference" column="languagePreference" />
    <property name="listOption" column="listOption" />
    <property name="bannerOption" column="bannerOption" />
    <property name="bannerName" column="bannerName" />
  </class>

  <class name="Category" schema="{{schema}}" table="CATEGORY">
    <id name="categoryId" column="CATID">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" />
    <property name="description" column="DESCN" />
  </class>

  <class name="Item" mutable="false">
    <subselect>
      SELECT
        I.ITEMID AS itemId,
        I.LISTPRICE AS listPrice,
        I.UNITCOST AS unitCost,
        I.SUPPLIER AS supplierId,
        I.STATUS AS status,
        I.ATTR1 AS attribute1,
        I.ATTR2 AS attribute2,
        I.ATTR3 AS attribute3,
        I.ATTR4 AS attribute4,
        I.ATTR5 AS attribute5,
        I.PRODUCTID AS productId,
        V.QTY AS quantity
      FROM {{schema}}.ITEM I
      INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID
      INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
    </subselect>
    <synchronize table="{{schema}}.ITEM" />
    <synchronize table="{{schema}}.INVENTORY" />
    <synchronize table="{{schema}}.PRODUCT" />
    <id name="itemId" column="itemId">
      <generator class="assigned" />
    </id>
    <property name="listPrice" column="listPrice" />
    <property name="unitCost" column="unitCost" />
    <property name="supplierId" column="supplierId" />
    <property name="status" column="status" />
    <property name="attribute1" column="attribute1" />
    <property name="attribute2" column="attribute2" />
    <property name="attribute3" column="attribute3" />
    <property name="attribute4" column="attribute4" />
    <property name="attribute5" column="attribute5" />
    <many-to-one name="product" class="Product" column="productId" lazy="false" />
    <property name="quantity" column="quantity" />
  </class>

  <class name="LineItem" schema="{{schema}}" table="LINEITEM">
    <composite-id mapped="true">
      <key-property name="orderId" column="ORDERID" />
      <key-property name="lineNumber" column="LINENUM" />
    </composite-id>
    <property name="itemId" column="ITEMID" />
    <property name="quantity" column="QUANTITY" />
    <property name="unitPrice" column="UNITPRICE" />
  </class>

  <class name="Order" mutable="false">
    <subselect>
      SELECT
        ORDERS.BILLADDR1 AS billAddress1,
        ORDERS.BILLADDR2 AS billAddress2,
        ORDERS.BILLCITY AS billCity,
        ORDERS.BILLCOUNTRY AS billCountry,
        ORDERS.BILLSTATE AS billState,
        ORDERS.BILLTOFIRSTNAME AS billToFirstName,
        ORDERS.BILLTOLASTNAME AS billToLastName,
        ORDERS.BILLZIP AS billZip,
        ORDERS.SHIPADDR1 AS shipAddress1,
        ORDERS.SHIPADDR2 AS shipAddress2,
        ORDERS.SHIPCITY AS shipCity,
        ORDERS.SHIPCOUNTRY AS shipCountry,
        ORDERS.SHIPSTATE AS shipState,
        ORDERS.SHIPTOFIRSTNAME AS shipToFirstName,
        ORDERS.SHIPTOLASTNAME AS shipToLastName,
        ORDERS.SHIPZIP AS shipZip,
        ORDERS.CARDTYPE AS cardType,
        ORDERS.COURIER AS courier,
        ORDERS.CREDITCARD AS creditCard,
        ORDERS.EXPRDATE AS expiryDate,
        ORDERS.LOCALE AS locale,
        ORDERS.ORDERDATE AS orderDate,
        ORDERS.ORDERID AS orderId,
        ORDERS.TOTALPRICE AS totalPrice,
        ORDERS.USERID AS username,
        ORDERSTATUS.STATUS AS status
      FROM {{schema}}.ORDERS
      INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
    </subselect>
    <synchronize table="{{schema}}.ORDERS" />
    <synchronize table="{{schema}}.ORDERSTATUS" />
    <id name="orderId" column="orderId">
      <generator class="assigned" />
    </id>
    <property name="username" column="username" />
    <property name="orderDate" column="orderDate" />
    <property name="shipAddress1" column="shipAddress1" />
    <property name="shipAddress2" column="shipAddress2" />
    <property name="shipCity" column="shipCity" />
    <property name="shipState" column="shipState" />
    <property name="shipZip" column="shipZip" />
    <property name="shipCountry" column="shipCountry" />
    <property name="billAddress1" column="billAddress1" />
    <property name="billAddress2" column="billAddress2" />
    <property name="billCity" column="billCity" />
    <property name="billState" column="billState" />
    <property name="billZip" column="billZip" />
    <property name="billCountry" column="billCountry" />
    <property name="courier" column="courier" />
    <property name="totalPrice" column="totalPrice" />
    <property name="billToFirstName" column="billToFirstName" />
    <property name="billToLastName" column="billToLastName" />
    <property name="shipToFirstName" column="shipToFirstName" />
    <property name="shipToLastName" column="shipToLastName" />
    <property name="creditCard" column="creditCard" />
    <property name="expiryDate" column="expiryDate" />
    <property name="cardType" column="cardType" />
    <property name="locale" column="locale" />
    <property name="status" column="status" />
  </class>

  <class name="Product" schema="{{schema}}" table="PRODUCT">
    <id name="productId" column="PRODUCTID">
      <generator class="assigned" />
    </id>
    <property name="categoryId" column="CATEGORY" />
    <property name="name" column="NAME" />
    <property name="description" column="DESCN" />
  </class>

  <class name="Sequence" schema="{{schema}}" table="SEQUENCE">
    <id name="name" column="NAME">
      <generator class="assigned" />
    </id>
    <property name="nextId" column="NEXTID" />
  </class>

</hibernate-mapping>
```

FILE: Account.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Account
{
    public virtual string username { get; set; } = string.Empty;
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
namespace org.mybatis.jpetstore.domain;

public class Category
{
    private string _categoryId = string.Empty;

    public virtual string categoryId
    {
        get => _categoryId;
        set => _categoryId = value.Trim();
    }

    public virtual string? name { get; set; }

    public virtual string? description { get; set; }

    public override string ToString() => categoryId;
}
```

FILE: Item.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Item
{
    private string _itemId = string.Empty;

    public virtual string itemId
    {
        get => _itemId;
        set => _itemId = value.Trim();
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

    public override string ToString() => "(" + itemId + "-" + product?.productId + ")";
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class LineItem
{
    private Item? _item;
    private int _quantity;

    public virtual int orderId { get; set; }
    public virtual int lineNumber { get; set; }
    public virtual string? itemId { get; set; }
    public virtual decimal? unitPrice { get; set; }
    public virtual decimal? total { get; private set; }

    public virtual Item? item
    {
        get => _item;
        set
        {
            _item = value;
            calculateTotal();
        }
    }

    public virtual int quantity
    {
        get => _quantity;
        set
        {
            _quantity = value;
            calculateTotal();
        }
    }

    private void calculateTotal()
    {
        total = item?.listPrice * quantity;
    }
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System.Globalization;

namespace org.mybatis.jpetstore.domain;

public class Order
{
    public virtual int orderId { get; set; }
    public virtual string? username { get; set; }
    public virtual DateTime? orderDate { get; set; }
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
    public virtual decimal? totalPrice { get; set; }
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

    public void addLineItem(LineItem lineItem)
    {
        lineItems.Add(lineItem);
    }

    public string? getFormattedOrderDate()
    {
        return orderDate?.ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture);
    }
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Product
{
    private string _productId = string.Empty;

    public virtual string productId
    {
        get => _productId;
        set => _productId = value.Trim();
    }

    public virtual string? categoryId { get; set; }
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }

    public override string ToString() => name ?? string.Empty;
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
        this.name = name;
        this.nextId = nextId;
    }

    public virtual string name { get; set; } = string.Empty;
    public virtual int nextId { get; set; }
}
```

FILE: getAccountByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class getAccountByUsernameQuery
{
    public static IQuery getAccountByUsername(ISession session, string username)
    {
        const string hql = "from Account a where a.username = :username";
        return session.CreateQuery(hql)
            .SetParameter("username", username);
    }
}
```

FILE: getAccountByUsername.hql | HqlQuery
```text
from Account a where a.username = :username
```

FILE: getAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class getAccountByUsernameAndPasswordQuery
{
    public static IQuery getAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        const string sql = """
            SELECT
              SIGNON.USERNAME AS username,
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
            FROM {{schema}}.ACCOUNT
            INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
            INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
            INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
            WHERE ACCOUNT.USERID = :username
              AND SIGNON.PASSWORD = :password
            """;
        return session.CreateSQLQuery(sql)
            .AddEntity(typeof(Account))
            .SetParameter("username", username)
            .SetParameter("password", password);
    }
}
```

FILE: getAccountByUsernameAndPassword.sql | SqlQuery
```sql
SELECT
  SIGNON.USERNAME AS username,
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

public static class getCategoryQuery
{
    public static IQuery getCategory(ISession session, string categoryId)
    {
        const string hql = "from Category c where c.categoryId = :categoryId";
        return session.CreateQuery(hql)
            .SetParameter("categoryId", categoryId);
    }
}
```

FILE: getCategory.hql | HqlQuery
```text
from Category c where c.categoryId = :categoryId
```

FILE: getCategoryList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class getCategoryListQuery
{
    public static IQuery getCategoryList(ISession session)
    {
        const string hql = "from Category";
        return session.CreateQuery(hql);
    }
}
```

FILE: getCategoryList.hql | HqlQuery
```text
from Category
```

FILE: getItem.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class getItemQuery
{
    public static IQuery getItem(ISession session, string itemId)
    {
        const string hql = "from Item i where i.itemId = :itemId";
        return session.CreateQuery(hql)
            .SetParameter("itemId", itemId);
    }
}
```

FILE: getItem.hql | HqlQuery
```text
from Item i where i.itemId = :itemId
```

FILE: getItemListByProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class getItemListByProductQuery
{
    public static IQuery getItemListByProduct(ISession session, string productId)
    {
        const string sql = """
            SELECT
              I.ITEMID AS itemId,
              I.LISTPRICE AS listPrice,
              I.UNITCOST AS unitCost,
              I.SUPPLIER AS supplierId,
              I.STATUS AS status,
              I.ATTR1 AS attribute1,
              I.ATTR2 AS attribute2,
              I.ATTR3 AS attribute3,
              I.ATTR4 AS attribute4,
              I.ATTR5 AS attribute5,
              I.PRODUCTID AS productId,
              0 AS quantity
            FROM {{schema}}.ITEM I
            INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
            WHERE I.PRODUCTID = :productId
            """;
        return session.CreateSQLQuery(sql)
            .AddEntity(typeof(Item))
            .SetParameter("productId", productId);
    }
}
```

FILE: getItemListByProduct.sql | SqlQuery
```sql
SELECT
  I.ITEMID AS itemId,
  I.LISTPRICE AS listPrice,
  I.UNITCOST AS unitCost,
  I.SUPPLIER AS supplierId,
  I.STATUS AS status,
  I.ATTR1 AS attribute1,
  I.ATTR2 AS attribute2,
  I.ATTR3 AS attribute3,
  I.ATTR4 AS attribute4,
  I.ATTR5 AS attribute5,
  I.PRODUCTID AS productId,
  0 AS quantity
FROM {{schema}}.ITEM I
INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
WHERE I.PRODUCTID = :productId
```

FILE: getInventoryQuantity.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class getInventoryQuantityQuery
{
    public static IQuery getInventoryQuantity(ISession session, string itemId)
    {
        const string sql = """
            SELECT QTY AS value
            FROM {{schema}}.INVENTORY
            WHERE ITEMID = :itemId
            """;
        return session.CreateSQLQuery(sql)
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

public static class getLineItemsByOrderIdQuery
{
    public static IQuery getLineItemsByOrderId(ISession session, int orderId)
    {
        const string hql = "from LineItem l where l.orderId = :orderId";
        return session.CreateQuery(hql)
            .SetParameter("orderId", orderId);
    }
}
```

FILE: getLineItemsByOrderId.hql | HqlQuery
```text
from LineItem l where l.orderId = :orderId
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
        return session.Query<Order>()
            .Where(o => o.username == username)
            .OrderBy(o => o.orderDate);
    }
}
```

FILE: getProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class getProductQuery
{
    public static IQuery getProduct(ISession session, string productId)
    {
        const string hql = "from Product p where p.productId = :productId";
        return session.CreateQuery(hql)
            .SetParameter("productId", productId);
    }
}
```

FILE: getProduct.hql | HqlQuery
```text
from Product p where p.productId = :productId
```

FILE: getProductListByCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class getProductListByCategoryQuery
{
    public static IQuery getProductListByCategory(ISession session, string categoryId)
    {
        const string hql = "from Product p where p.categoryId = :categoryId";
        return session.CreateQuery(hql)
            .SetParameter("categoryId", categoryId);
    }
}
```

FILE: getProductListByCategory.hql | HqlQuery
```text
from Product p where p.categoryId = :categoryId
```

FILE: searchProductList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class searchProductListQuery
{
    public static IQuery searchProductList(ISession session, string keywords)
    {
        const string hql = "from Product p where lower(p.name) like :keywords";
        return session.CreateQuery(hql)
            .SetParameter("keywords", keywords);
    }
}
```

FILE: searchProductList.hql | HqlQuery
```text
from Product p where lower(p.name) like :keywords
```

FILE: getSequence.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class getSequenceQuery
{
    public static IQuery getSequence(ISession session, string name)
    {
        const string hql = "from Sequence s where s.name = :name";
        return session.CreateQuery(hql)
            .SetParameter("name", name);
    }
}
```

FILE: getSequence.hql | HqlQuery
```text
from Sequence s where s.name = :name
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The C# namespace is org.mybatis.jpetstore.domain, the Java package of the domain classes; entity and query files all use it.",
    "Names are kept as in the input: class names, camelCase property names (username, favouriteCategoryId, ...), and query and parameter names. Query classes are named <query>Query because a class cannot share the name of its method.",
    "Mapper write statements (insertAccount, updateAccount, insertOrder, updateInventoryQuantity, etc.) have no SQL in the input, so no query is translated for them. The Java mapper interfaces are represented by the query files only.",
    "Members that depend on Cart and CartItem (Order.initOrder, Order.addLineItem(CartItem), LineItem(int, CartItem)) are omitted because those classes are not in the input.",
    "Serializable and serialVersionUID are dropped; the entity classes need no marker interface in NHibernate.",
    "Account.password is not mapped, because the MyBatis select for getAccountByUsername does not load it. It is used only through the SQL of getAccountByUsernameAndPassword.",
    "Account, Item and Order are mapped with read-only subselect classes that reproduce the original inner joins with the same conditions. Account and Order rows therefore match the joins exactly; an Order with several ORDERSTATUS rows yields several rows, as the join does in MyBatis.",
    "Order queries are written with the LINQ provider because Order is a reserved word in HQL. Their methods return IQueryable<Order>.",
    "getItem is HQL over the Item subselect, which keeps the inner join with INVENTORY, so it matches the original rows.",
    "getItemListByProduct is native SQL with AddEntity. It has no INVENTORY join, and it selects 0 AS quantity, which equals the value MyBatis leaves in quantity, since the query selects no quantity.",
    "getAccountByUsernameAndPassword is native SQL with AddEntity, because the password column is outside the mapped Account properties.",
    "getInventoryQuantity is native SQL returning a scalar, typed as Int32; the caller reads it with UniqueResult<int>() or an equivalent.",
    "LineItem has the composite key (ORDERID, LINENUM) mapped with composite-id mapped=\"true\"; the entity is its own identifier. No Equals/GetHashCode overrides are provided.",
    "The total of LineItem is computed as in the input, from item and quantity. Loaded rows keep total null, because MyBatis sets quantity before item, as the input's setters do.",
    "The Java setters that trim ids (Category.categoryId, Item.itemId, Product.productId) are kept as trimming setters; NHibernate hydrates through them, as MyBatis did.",
    "Item.product is a many-to-one to Product with lazy=\"false\", which loads the product eagerly as the MyBatis result map does.",
    "Order.orderDate is DateTime? mapped from ORDERDATE; getFormattedOrderDate keeps the yyyy/MM/dd HH:mm:ss pattern with invariant culture.",
    "The boolean columns PROFILE.MYLISTOPT and PROFILE.BANNEROPT are assumed to be BIT or an equivalent type that NHibernate maps to bool.",
    "The getSequence parameter is named name, the property that the MyBatis SQL reads from the Sequence argument (#{name}).",
    "Every table reference in mapping attributes and SQL text is written as {{schema}}.TABLE. The synchronize elements of the subselect classes also name their tables with {{schema}}.",
    "The MyBatis <cache/> elements are not translated, because the input does not include a cache configuration for NHibernate.",
    "The mapping file has no assembly attribute; the namespace is given in hibernate-mapping."
  ]
}
```