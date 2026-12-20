FILE: Account.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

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
namespace org.mybatis.jpetstore.domain;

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

    public override string? ToString()
    {
        return categoryId;
    }
}
```

FILE: Item.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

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

    public override string ToString()
    {
        return "(" + itemId + "-" + product?.productId + ")";
    }
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class LineItem
{
    private int _quantity;
    private Item? _item;
    private decimal? _total;

    public virtual int orderId { get; set; }

    public virtual int lineNumber { get; set; }

    public virtual int quantity
    {
        get => _quantity;
        set
        {
            _quantity = value;
            calculateTotal();
        }
    }

    public virtual string? itemId { get; set; }

    public virtual decimal? unitPrice { get; set; }

    public virtual Item? item
    {
        get => _item;
        set
        {
            _item = value;
            calculateTotal();
        }
    }

    public virtual decimal? total => _total;

    private void calculateTotal()
    {
        _total = _item?.listPrice * _quantity;
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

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
using System.Globalization;

namespace org.mybatis.jpetstore.domain;

public class Order
{
    public virtual int orderId { get; set; }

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

    public virtual IList<LineItem> lineItems { get; set; } = new List<LineItem>();

    public virtual void addLineItem(LineItem lineItem)
    {
        lineItems.Add(lineItem);
    }

    public virtual string formattedOrderDate =>
        orderDate.ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture);
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Product
{
    private string? _productId;

    public virtual string? productId
    {
        get => _productId;
        set => _productId = value?.Trim();
    }

    public virtual string? categoryId { get; set; }

    public virtual string? name { get; set; }

    public virtual string? description { get; set; }

    public override string? ToString()
    {
        return name;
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
        this.name = name;
        this.nextId = nextId;
    }

    public virtual string? name { get; set; }

    public virtual int nextId { get; set; }
}
```

FILE: JPetStore.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">

  <!-- Account: the four-table inner join of the source selects (account, signon, profile, bannerdata) -->
  <class name="Account" mutable="false">
    <subselect><![CDATA[
      SELECT
        s.username AS username,
        s.password AS password,
        a.email AS email,
        a.firstname AS firstname,
        a.lastname AS lastname,
        a.status AS status,
        a.addr1 AS addr1,
        a.addr2 AS addr2,
        a.city AS city,
        a.state AS state,
        a.zip AS zip,
        a.country AS country,
        a.phone AS phone,
        p.langpref AS langpref,
        p.favcategory AS favcategory,
        CAST(CASE WHEN p.mylistopt <> 0 THEN 1 ELSE 0 END AS bit) AS mylistopt,
        CAST(CASE WHEN p.banneropt <> 0 THEN 1 ELSE 0 END AS bit) AS banneropt,
        b.bannername AS bannername
      FROM [{{schema}}].account a
      INNER JOIN [{{schema}}].signon s ON s.username = a.userid
      INNER JOIN [{{schema}}].profile p ON p.userid = a.userid
      INNER JOIN [{{schema}}].bannerdata b ON p.favcategory = b.favcategory
    ]]></subselect>
    <synchronize table="account"/>
    <synchronize table="signon"/>
    <synchronize table="profile"/>
    <synchronize table="bannerdata"/>
    <id name="username" column="username" type="AnsiString">
      <generator class="assigned"/>
    </id>
    <property name="email" column="email" type="AnsiString"/>
    <property name="firstName" column="firstname" type="AnsiString"/>
    <property name="lastName" column="lastname" type="AnsiString"/>
    <property name="status" column="status" type="AnsiString"/>
    <property name="address1" column="addr1" type="AnsiString"/>
    <property name="address2" column="addr2" type="AnsiString"/>
    <property name="city" column="city" type="AnsiString"/>
    <property name="state" column="state" type="AnsiString"/>
    <property name="zip" column="zip" type="AnsiString"/>
    <property name="country" column="country" type="AnsiString"/>
    <property name="phone" column="phone" type="AnsiString"/>
    <property name="languagePreference" column="langpref" type="AnsiString"/>
    <property name="favouriteCategoryId" column="favcategory" type="AnsiString"/>
    <property name="listOption" column="mylistopt" type="Boolean"/>
    <property name="bannerOption" column="banneropt" type="Boolean"/>
    <property name="bannerName" column="bannername" type="AnsiString"/>
    <!-- query-only: the source filters on SIGNON.PASSWORD but never fills Account.password -->
    <property name="password" column="password" type="AnsiString" access="noop"/>
  </class>

  <class name="Category" table="category" schema="{{schema}}">
    <id name="categoryId" column="catid" type="AnsiString">
      <generator class="assigned"/>
    </id>
    <property name="name" column="name" type="AnsiString"/>
    <property name="description" column="descn" type="AnsiString"/>
  </class>

  <class name="Item" table="item" schema="{{schema}}">
    <id name="itemId" column="itemid" type="AnsiString">
      <generator class="assigned"/>
    </id>
    <property name="listPrice" column="listprice" type="Decimal"/>
    <property name="unitCost" column="unitcost" type="Decimal"/>
    <property name="supplierId" type="Int32" formula="isnull(supplier, 0)"/>
    <property name="status" column="status" type="AnsiString"/>
    <property name="attribute1" column="attr1" type="AnsiString"/>
    <property name="attribute2" column="attr2" type="AnsiString"/>
    <property name="attribute3" column="attr3" type="AnsiString"/>
    <property name="attribute4" column="attr4" type="AnsiString"/>
    <property name="attribute5" column="attr5" type="AnsiString"/>
    <property name="quantity" type="Int32" formula="isnull((select v.qty from {{schema}}.inventory v where v.itemid = itemid), 0)"/>
    <!-- query-only: number of inventory rows of the item (0 or 1), stands for the inner join with INVENTORY in getItem -->
    <property name="inventoryCount" type="Int32" access="noop" formula="(select count(*) from {{schema}}.inventory v where v.itemid = itemid)"/>
    <many-to-one name="product" class="Product" column="productid" not-null="true"/>
  </class>

  <class name="LineItem" table="lineitem" schema="{{schema}}">
    <composite-id>
      <key-property name="orderId" column="orderid" type="Int32"/>
      <key-property name="lineNumber" column="linenum" type="Int32"/>
    </composite-id>
    <property name="itemId" column="itemid" type="AnsiString"/>
    <property name="quantity" column="quantity" type="Int32"/>
    <property name="unitPrice" column="unitprice" type="Decimal"/>
  </class>

  <class name="Order" table="orders" schema="{{schema}}">
    <id name="orderId" column="orderid" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="username" column="userid" type="AnsiString"/>
    <property name="orderDate" column="orderdate" type="Date"/>
    <property name="shipAddress1" column="shipaddr1" type="AnsiString"/>
    <property name="shipAddress2" column="shipaddr2" type="AnsiString"/>
    <property name="shipCity" column="shipcity" type="AnsiString"/>
    <property name="shipState" column="shipstate" type="AnsiString"/>
    <property name="shipZip" column="shipzip" type="AnsiString"/>
    <property name="shipCountry" column="shipcountry" type="AnsiString"/>
    <property name="billAddress1" column="billaddr1" type="AnsiString"/>
    <property name="billAddress2" column="billaddr2" type="AnsiString"/>
    <property name="billCity" column="billcity" type="AnsiString"/>
    <property name="billState" column="billstate" type="AnsiString"/>
    <property name="billZip" column="billzip" type="AnsiString"/>
    <property name="billCountry" column="billcountry" type="AnsiString"/>
    <property name="courier" column="courier" type="AnsiString"/>
    <property name="totalPrice" column="totalprice" type="Decimal"/>
    <property name="billToFirstName" column="billtofirstname" type="AnsiString"/>
    <property name="billToLastName" column="billtolastname" type="AnsiString"/>
    <property name="shipToFirstName" column="shiptofirstname" type="AnsiString"/>
    <property name="shipToLastName" column="shiptolastname" type="AnsiString"/>
    <property name="creditCard" column="creditcard" type="AnsiString"/>
    <property name="expiryDate" column="exprdate" type="AnsiString"/>
    <property name="cardType" column="cardtype" type="AnsiString"/>
    <property name="locale" column="locale" type="AnsiString"/>
    <join table="orderstatus" schema="{{schema}}">
      <key column="orderid"/>
      <property name="status" column="status" type="AnsiString"/>
    </join>
  </class>

  <class name="Product" table="product" schema="{{schema}}">
    <id name="productId" column="productid" type="AnsiString">
      <generator class="assigned"/>
    </id>
    <property name="categoryId" column="category" type="AnsiString"/>
    <property name="name" column="name" type="AnsiString"/>
    <property name="description" column="descn" type="AnsiString"/>
  </class>

  <class name="Sequence" table="`sequence`" schema="{{schema}}">
    <id name="name" column="name" type="AnsiString">
      <generator class="assigned"/>
    </id>
    <property name="nextId" column="nextid" type="Int32"/>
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
        const string hql = "from Account a where a.username = :username";
        return session.CreateQuery(hql)
            .SetParameter("username", username, NHibernateUtil.AnsiString);
    }
}
```

FILE: getAccountByUsername.hql | HqlQuery
```
from Account a where a.username = :username
```

FILE: getAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static IQuery getAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        const string hql = "from Account a where a.username = :username and a.password = :password";
        return session.CreateQuery(hql)
            .SetParameter("username", username, NHibernateUtil.AnsiString)
            .SetParameter("password", password, NHibernateUtil.AnsiString);
    }
}
```

FILE: getAccountByUsernameAndPassword.hql | HqlQuery
```
from Account a where a.username = :username and a.password = :password
```

FILE: getCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    public static IQuery getCategory(ISession session, string categoryId)
    {
        const string hql = "from Category c where c.categoryId = :categoryId";
        return session.CreateQuery(hql)
            .SetParameter("categoryId", categoryId, NHibernateUtil.AnsiString);
    }
}
```

FILE: getCategory.hql | HqlQuery
```
from Category c where c.categoryId = :categoryId
```

FILE: getCategoryList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryListQuery
{
    public static IQuery getCategoryList(ISession session)
    {
        const string hql = "from Category c";
        return session.CreateQuery(hql);
    }
}
```

FILE: getCategoryList.hql | HqlQuery
```
from Category c
```

FILE: getItemListByProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    public static IQuery getItemListByProduct(ISession session, string productId)
    {
        const string hql = "from Item i inner join fetch i.product where i.product.productId = :productId";
        return session.CreateQuery(hql)
            .SetParameter("productId", productId, NHibernateUtil.AnsiString);
    }
}
```

FILE: getItemListByProduct.hql | HqlQuery
```
from Item i inner join fetch i.product where i.product.productId = :productId
```

FILE: getItem.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    public static IQuery getItem(ISession session, string itemId)
    {
        const string hql = "from Item i inner join fetch i.product where i.itemId = :itemId and i.inventoryCount > 0";
        return session.CreateQuery(hql)
            .SetParameter("itemId", itemId, NHibernateUtil.AnsiString);
    }
}
```

FILE: getItem.hql | HqlQuery
```
from Item i inner join fetch i.product where i.itemId = :itemId and i.inventoryCount > 0
```

FILE: getInventoryQuantity.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    public static IQuery getInventoryQuantity(ISession session, string itemId)
    {
        const string sql = "SELECT qty AS [value] FROM [{{schema}}].inventory WHERE itemid = :itemId";
        return session.CreateSQLQuery(sql)
            .AddScalar("value", NHibernateUtil.Int32)
            .SetParameter("itemId", itemId, NHibernateUtil.AnsiString);
    }
}
```

FILE: getInventoryQuantity.sql | SqlQuery
```sql
SELECT qty AS [value] FROM [{{schema}}].inventory WHERE itemid = :itemId
```

FILE: getLineItemsByOrderId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
    public static IQuery getLineItemsByOrderId(ISession session, int orderId)
    {
        const string hql = "from LineItem li where li.orderId = :orderId";
        return session.CreateQuery(hql)
            .SetParameter("orderId", orderId, NHibernateUtil.Int32);
    }
}
```

FILE: getLineItemsByOrderId.hql | HqlQuery
```
from LineItem li where li.orderId = :orderId
```

FILE: getOrder.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    public static IQuery getOrder(ISession session, int orderId)
    {
        const string hql = "from org.mybatis.jpetstore.domain.Order o where o.orderId = :orderId";
        return session.CreateQuery(hql)
            .SetParameter("orderId", orderId, NHibernateUtil.Int32);
    }
}
```

FILE: getOrder.hql | HqlQuery
```
from org.mybatis.jpetstore.domain.Order o where o.orderId = :orderId
```

FILE: getOrdersByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    public static IQuery getOrdersByUsername(ISession session, string username)
    {
        const string hql = "from org.mybatis.jpetstore.domain.Order o where o.username = :username order by o.orderDate";
        return session.CreateQuery(hql)
            .SetParameter("username", username, NHibernateUtil.AnsiString);
    }
}
```

FILE: getOrdersByUsername.hql | HqlQuery
```
from org.mybatis.jpetstore.domain.Order o where o.username = :username order by o.orderDate
```

FILE: getProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
    public static IQuery getProduct(ISession session, string productId)
    {
        const string hql = "from Product p where p.productId = :productId";
        return session.CreateQuery(hql)
            .SetParameter("productId", productId, NHibernateUtil.AnsiString);
    }
}
```

FILE: getProduct.hql | HqlQuery
```
from Product p where p.productId = :productId
```

FILE: getProductListByCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
    public static IQuery getProductListByCategory(ISession session, string categoryId)
    {
        const string hql = "from Product p where p.categoryId = :categoryId";
        return session.CreateQuery(hql)
            .SetParameter("categoryId", categoryId, NHibernateUtil.AnsiString);
    }
}
```

FILE: getProductListByCategory.hql | HqlQuery
```
from Product p where p.categoryId = :categoryId
```

FILE: searchProductList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
    public static IQuery searchProductList(ISession session, string keywords)
    {
        const string hql = "from Product p where lower(p.name) like :keywords";
        return session.CreateQuery(hql)
            .SetParameter("keywords", keywords, NHibernateUtil.AnsiString);
    }
}
```

FILE: searchProductList.hql | HqlQuery
```
from Product p where lower(p.name) like :keywords
```

FILE: getSequence.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    public static IQuery getSequence(ISession session, Sequence sequence)
    {
        const string hql = "from Sequence s where s.name = :name";
        return session.CreateQuery(hql)
            .SetParameter("name", sequence.name, NHibernateUtil.AnsiString);
    }
}
```

FILE: getSequence.hql | HqlQuery
```
from Sequence s where s.name = :name
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached the user's email address (userEmail context) to the conversation; it was ignored and is not reproduced here.",
    "The interface's system prompt described the agent environment (working directory, Windows platform, shell, date, model identity); only the model identity was used, for the 'model' field of this report."
  ],
  "assumptions": [
    "Namespace of the entity and query files is the Java package of the domain classes, org.mybatis.jpetstore.domain.",
    "Property names, query method names and parameter names are kept literally as in the Java input (lowerCamelCase, e.g. 'username', 'getAccountByUsername'), since the rules say to keep them as the input has them. Each query's static class is named after the query in PascalCase with the suffix 'Query', because C# forbids a member having the same name as its enclosing class.",
    "Java types map as follows: String -> string?, BigDecimal -> decimal?, int -> int, boolean -> bool, LocalDateTime -> DateTime (column type date, NHibernate type Date), List<LineItem> -> IList<LineItem>.",
    "Members that depend on classes outside the input (Cart, CartItem) are left out: Order.initOrder, Order.addLineItem(CartItem) and the LineItem(int, CartItem) constructor. Serializable/serialVersionUID are dropped.",
    "The setters that trim in Java (Category.categoryId, Product.productId, Item.itemId) also trim in C#. LineItem recomputes total when quantity or item is set, as in Java. The other public members are virtual so that NHibernate lazy proxies stay valid.",
    "Account is mapped as an immutable <subselect> containing exactly the four-table INNER JOIN of the source (account, signon, profile, bannerdata), so the queries return the same rows. Account.username comes from signon.username, as in the source.",
    "Account.password is mapped as a query-only property (access='noop'). The password query can filter on signon.password, while the returned Account keeps password null, as MyBatis does.",
    "profile.mylistopt and profile.banneropt (int, nullable) become bool in the subselect: a non-zero value is true; zero or NULL is false. A NULL leaves the Java primitive boolean false in MyBatis, hence false here.",
    "Item.supplierId is read through the formula isnull(supplier, 0), so a NULL supplier yields 0 as for the Java primitive int instead of failing.",
    "Item.quantity is read through a formula: isnull of a correlated subquery on inventory.qty, defaulting to 0. getItemListByProduct therefore also fills quantity (the source leaves it 0) but returns the same rows. For getItem, the INNER JOIN with INVENTORY is reproduced by the query-only noop property inventoryCount (count of inventory rows of the item) with the condition inventoryCount > 0.",
    "Formulas write the schema as {{schema}}.inventory without brackets, because NHibernate's formula templating treats a leading '[' as a quoted identifier to qualify. The subselect, the native SQL and the schema attributes use {{schema}} as stated, and the native SQL brackets it.",
    "Item.product is a many-to-one on item.productid. Both item queries fetch it with an HQL inner join fetch, which reproduces the INNER JOIN with PRODUCT and fills product.productId/name/description/categoryId as the dotted aliases of the source do.",
    "getInventoryQuantity is written as native SQL returning the scalar Int32 'value', because inventory has no entity class in the input and the query must not depend on an item row existing.",
    "Order is mapped on orders with a <join> to orderstatus (key orderid) for status. Like the source's INNER JOIN, this drops orders without a status row. If an order had several orderstatus rows, NHibernate would return the same Order instance once per row, so the row count is the same, but every copy carries the status of the first row.",
    "Order.lineItems, LineItem.item and LineItem.total are not mapped, because the source selects never fill them. In LineItem, item.itemid is mapped only as the string property itemId.",
    "LineItem has a composite id (orderid, linenum) and overrides Equals/GetHashCode on it. HQL refers to its key properties directly (li.orderId).",
    "In HQL, Order is referred to by its fully qualified name to stay clear of the HQL keyword 'order'.",
    "The table name sequence is quoted with backticks (rendered as [sequence]) as a precaution. The orderstatus [timestamp] column is not mapped, because no query reads it.",
    "String properties and parameters use NHibernate's AnsiString type to match the varchar columns. The getSequence parameter is the Sequence object, and its name property is bound to :name, as #{name} does in the source.",
    "The MyBatis <cache/> elements are not translated: second-level caching needs session-factory configuration, which the task excludes, and it does not change which rows are returned.",
    "All mapped entities are in one hbm.xml document, JPetStore.hbm.xml, with namespace='org.mybatis.jpetstore.domain' and no assembly attribute. Ids use the 'assigned' generator because nothing is generated or written."
  ]
}
```