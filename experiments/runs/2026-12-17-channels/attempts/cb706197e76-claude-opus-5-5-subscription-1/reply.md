FILE: Account.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Account
{
    public virtual string username { get; set; } = null!;

    public virtual string password { get; set; } = null!;

    public virtual string email { get; set; } = null!;

    public virtual string firstName { get; set; } = null!;

    public virtual string lastName { get; set; } = null!;

    public virtual string? status { get; set; }

    public virtual string address1 { get; set; } = null!;

    public virtual string? address2 { get; set; }

    public virtual string city { get; set; } = null!;

    public virtual string state { get; set; } = null!;

    public virtual string zip { get; set; } = null!;

    public virtual string country { get; set; } = null!;

    public virtual string phone { get; set; } = null!;

    public virtual string? favouriteCategoryId { get; set; }

    public virtual string languagePreference { get; set; } = null!;

    public virtual bool listOption { get; set; }

    public virtual bool bannerOption { get; set; }

    public virtual string? bannerName { get; set; }
}
```

FILE: BannerData.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class BannerData
{
    public virtual string favouriteCategoryId { get; set; } = null!;

    public virtual string? bannerName { get; set; }
}
```

FILE: Category.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Category
{
    public virtual string categoryId { get; set; } = null!;

    public virtual string? name { get; set; }

    public virtual string? description { get; set; }

    public override string ToString()
    {
        return categoryId;
    }
}
```

FILE: Inventory.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Inventory
{
    public virtual string itemId { get; set; } = null!;

    public virtual int quantity { get; set; }
}
```

FILE: Item.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Item
{
    public virtual string itemId { get; set; } = null!;

    public virtual decimal? listPrice { get; set; }

    public virtual decimal? unitCost { get; set; }

    public virtual int supplierId { get; set; }

    public virtual string? status { get; set; }

    public virtual string? attribute1 { get; set; }

    public virtual string? attribute2 { get; set; }

    public virtual string? attribute3 { get; set; }

    public virtual string? attribute4 { get; set; }

    public virtual string? attribute5 { get; set; }

    public virtual Product product { get; set; } = null!;

    public virtual int quantity { get; set; }

    public override string ToString()
    {
        return "(" + itemId + "-" + product.productId + ")";
    }
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class LineItem
{
    public LineItem()
    {
    }

    public virtual int orderId { get; set; }

    public virtual int lineNumber { get; set; }

    public virtual int quantity
    {
        get;
        set
        {
            field = value;
            calculateTotal();
        }
    }

    public virtual string itemId { get; set; } = null!;

    public virtual decimal unitPrice { get; set; }

    public virtual Item? item
    {
        get;
        set
        {
            field = value;
            calculateTotal();
        }
    }

    public virtual decimal? total { get; protected set; }

    private void calculateTotal()
    {
        total = item?.listPrice * quantity;
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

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
using System.Globalization;

namespace org.mybatis.jpetstore.domain;

public class Order
{
    public virtual int orderId { get; set; }

    public virtual string username { get; set; } = null!;

    public virtual DateTime orderDate { get; set; }

    public virtual string shipAddress1 { get; set; } = null!;

    public virtual string? shipAddress2 { get; set; }

    public virtual string shipCity { get; set; } = null!;

    public virtual string shipState { get; set; } = null!;

    public virtual string shipZip { get; set; } = null!;

    public virtual string shipCountry { get; set; } = null!;

    public virtual string billAddress1 { get; set; } = null!;

    public virtual string? billAddress2 { get; set; }

    public virtual string billCity { get; set; } = null!;

    public virtual string billState { get; set; } = null!;

    public virtual string billZip { get; set; } = null!;

    public virtual string billCountry { get; set; } = null!;

    public virtual string courier { get; set; } = null!;

    public virtual decimal totalPrice { get; set; }

    public virtual string billToFirstName { get; set; } = null!;

    public virtual string billToLastName { get; set; } = null!;

    public virtual string shipToFirstName { get; set; } = null!;

    public virtual string shipToLastName { get; set; } = null!;

    public virtual string creditCard { get; set; } = null!;

    public virtual string expiryDate { get; set; } = null!;

    public virtual string cardType { get; set; } = null!;

    public virtual string locale { get; set; } = null!;

    public virtual string status { get; set; } = null!;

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
    public virtual string productId { get; set; } = null!;

    public virtual string categoryId { get; set; } = null!;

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

    public Sequence(string name, int nextId)
    {
        this.name = name;
        this.nextId = nextId;
    }

    public virtual string name { get; set; } = null!;

    public virtual int nextId { get; set; }
}
```

FILE: Account.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">
  <class name="Account" table="account" schema="{{schema}}">
    <id name="username" column="userid" type="AnsiString" length="80">
      <generator class="assigned" />
    </id>
    <property name="email" column="email" type="AnsiString" length="80" />
    <property name="firstName" column="firstname" type="AnsiString" length="80" />
    <property name="lastName" column="lastname" type="AnsiString" length="80" />
    <property name="status" column="status" type="AnsiString" length="2" />
    <property name="address1" column="addr1" type="AnsiString" length="80" />
    <property name="address2" column="addr2" type="AnsiString" length="40" />
    <property name="city" column="city" type="AnsiString" length="80" />
    <property name="state" column="state" type="AnsiString" length="80" />
    <property name="zip" column="zip" type="AnsiString" length="20" />
    <property name="country" column="country" type="AnsiString" length="20" />
    <property name="phone" column="phone" type="AnsiString" length="80" />
    <property name="listOption" type="Boolean"
              formula="(select coalesce(p.mylistopt, 0) from {{schema}}.profile p where p.userid = userid)" />
    <property name="bannerOption" type="Boolean"
              formula="(select coalesce(p.banneropt, 0) from {{schema}}.profile p where p.userid = userid)" />
    <property name="bannerName" type="AnsiString"
              formula="(select b.bannername from {{schema}}.profile p inner join {{schema}}.bannerdata b on b.favcategory = p.favcategory where p.userid = userid)" />
    <join table="signon" schema="{{schema}}">
      <key column="username" />
      <property name="password" column="password" type="AnsiString" length="25" />
    </join>
    <join table="profile" schema="{{schema}}">
      <key column="userid" />
      <property name="languagePreference" column="langpref" type="AnsiString" length="80" />
      <property name="favouriteCategoryId" column="favcategory" type="AnsiString" length="30" />
    </join>
  </class>
</hibernate-mapping>
```

FILE: BannerData.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">
  <class name="BannerData" table="bannerdata" schema="{{schema}}">
    <id name="favouriteCategoryId" column="favcategory" type="AnsiString" length="80">
      <generator class="assigned" />
    </id>
    <property name="bannerName" column="bannername" type="AnsiString" length="255" />
  </class>
</hibernate-mapping>
```

FILE: Category.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">
  <class name="Category" table="category" schema="{{schema}}">
    <id name="categoryId" column="catid" type="AnsiString" length="10">
      <generator class="assigned" />
    </id>
    <property name="name" column="name" type="AnsiString" length="80" />
    <property name="description" column="descn" type="AnsiString" length="255" />
  </class>
</hibernate-mapping>
```

FILE: Inventory.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">
  <class name="Inventory" table="inventory" schema="{{schema}}">
    <id name="itemId" column="itemid" type="AnsiString" length="10">
      <generator class="assigned" />
    </id>
    <property name="quantity" column="qty" type="Int32" />
  </class>
</hibernate-mapping>
```

FILE: Item.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">
  <class name="Item" table="item" schema="{{schema}}">
    <id name="itemId" column="itemid" type="AnsiString" length="10">
      <generator class="assigned" />
    </id>
    <property name="listPrice" column="listprice" type="Decimal" precision="10" scale="2" />
    <property name="unitCost" column="unitcost" type="Decimal" precision="10" scale="2" />
    <property name="supplierId" type="Int32" formula="coalesce(supplier, 0)" />
    <property name="status" column="status" type="AnsiString" length="2" />
    <property name="attribute1" column="attr1" type="AnsiString" length="80" />
    <property name="attribute2" column="attr2" type="AnsiString" length="80" />
    <property name="attribute3" column="attr3" type="AnsiString" length="80" />
    <property name="attribute4" column="attr4" type="AnsiString" length="80" />
    <property name="attribute5" column="attr5" type="AnsiString" length="80" />
    <property name="quantity" type="Int32"
              formula="coalesce((select v.qty from {{schema}}.inventory v where v.itemid = itemid), 0)" />
    <many-to-one name="product" class="Product" column="productid" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: LineItem.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">
  <class name="LineItem" table="lineitem" schema="{{schema}}">
    <composite-id>
      <key-property name="orderId" column="orderid" type="Int32" />
      <key-property name="lineNumber" column="linenum" type="Int32" />
    </composite-id>
    <property name="itemId" column="itemid" type="AnsiString" length="10" />
    <property name="quantity" column="quantity" type="Int32" />
    <property name="unitPrice" column="unitprice" type="Decimal" precision="10" scale="2" />
  </class>
</hibernate-mapping>
```

FILE: Order.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">
  <class name="Order" table="orders" schema="{{schema}}">
    <id name="orderId" column="orderid" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="username" column="userid" type="AnsiString" length="80" />
    <property name="orderDate" column="orderdate" type="Date" />
    <property name="shipAddress1" column="shipaddr1" type="AnsiString" length="80" />
    <property name="shipAddress2" column="shipaddr2" type="AnsiString" length="80" />
    <property name="shipCity" column="shipcity" type="AnsiString" length="80" />
    <property name="shipState" column="shipstate" type="AnsiString" length="80" />
    <property name="shipZip" column="shipzip" type="AnsiString" length="20" />
    <property name="shipCountry" column="shipcountry" type="AnsiString" length="20" />
    <property name="billAddress1" column="billaddr1" type="AnsiString" length="80" />
    <property name="billAddress2" column="billaddr2" type="AnsiString" length="80" />
    <property name="billCity" column="billcity" type="AnsiString" length="80" />
    <property name="billState" column="billstate" type="AnsiString" length="80" />
    <property name="billZip" column="billzip" type="AnsiString" length="20" />
    <property name="billCountry" column="billcountry" type="AnsiString" length="20" />
    <property name="courier" column="courier" type="AnsiString" length="80" />
    <property name="totalPrice" column="totalprice" type="Decimal" precision="10" scale="2" />
    <property name="billToFirstName" column="billtofirstname" type="AnsiString" length="80" />
    <property name="billToLastName" column="billtolastname" type="AnsiString" length="80" />
    <property name="shipToFirstName" column="shiptofirstname" type="AnsiString" length="80" />
    <property name="shipToLastName" column="shiptolastname" type="AnsiString" length="80" />
    <property name="creditCard" column="creditcard" type="AnsiString" length="80" />
    <property name="expiryDate" column="exprdate" type="AnsiString" length="7" />
    <property name="cardType" column="cardtype" type="AnsiString" length="80" />
    <property name="locale" column="locale" type="AnsiString" length="80" />
    <join table="orderstatus" schema="{{schema}}">
      <key column="orderid" />
      <property name="status" column="status" type="AnsiString" length="2" />
    </join>
  </class>
</hibernate-mapping>
```

FILE: Product.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">
  <class name="Product" table="product" schema="{{schema}}">
    <id name="productId" column="productid" type="AnsiString" length="10">
      <generator class="assigned" />
    </id>
    <property name="categoryId" column="category" type="AnsiString" length="10" />
    <property name="name" column="name" type="AnsiString" length="80" />
    <property name="description" column="descn" type="AnsiString" length="255" />
  </class>
</hibernate-mapping>
```

FILE: Sequence.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">
  <class name="Sequence" table="sequence" schema="{{schema}}">
    <id name="name" column="name" type="AnsiString" length="30">
      <generator class="assigned" />
    </id>
    <property name="nextId" column="nextid" type="Int32" />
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
        const string hql = "select a from Account a, BannerData b where b.favouriteCategoryId = a.favouriteCategoryId and a.username = :username";
        return session.CreateQuery(hql)
            .SetAnsiString("username", username);
    }
}
```

FILE: getAccountByUsername.hql | HqlQuery
```sql
select a from Account a, BannerData b where b.favouriteCategoryId = a.favouriteCategoryId and a.username = :username
```

FILE: getAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static IQuery getAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        const string hql = "select a from Account a, BannerData b where b.favouriteCategoryId = a.favouriteCategoryId and a.username = :username and a.password = :password";
        return session.CreateQuery(hql)
            .SetAnsiString("username", username)
            .SetAnsiString("password", password);
    }
}
```

FILE: getAccountByUsernameAndPassword.hql | HqlQuery
```sql
select a from Account a, BannerData b where b.favouriteCategoryId = a.favouriteCategoryId and a.username = :username and a.password = :password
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
            .SetAnsiString("categoryId", categoryId);
    }
}
```

FILE: getCategory.hql | HqlQuery
```sql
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
```sql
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
        const string hql = "select i from Item i inner join fetch i.product where i.product.productId = :productId";
        return session.CreateQuery(hql)
            .SetAnsiString("productId", productId);
    }
}
```

FILE: getItemListByProduct.hql | HqlQuery
```sql
select i from Item i inner join fetch i.product where i.product.productId = :productId
```

FILE: getItem.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    public static IQuery getItem(ISession session, string itemId)
    {
        const string hql = "select i from Item i inner join fetch i.product, Inventory v where v.itemId = i.itemId and i.itemId = :itemId";
        return session.CreateQuery(hql)
            .SetAnsiString("itemId", itemId);
    }
}
```

FILE: getItem.hql | HqlQuery
```sql
select i from Item i inner join fetch i.product, Inventory v where v.itemId = i.itemId and i.itemId = :itemId
```

FILE: getInventoryQuantity.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    public static IQuery getInventoryQuantity(ISession session, string itemId)
    {
        const string hql = "select v.quantity from Inventory v where v.itemId = :itemId";
        return session.CreateQuery(hql)
            .SetAnsiString("itemId", itemId);
    }
}
```

FILE: getInventoryQuantity.hql | HqlQuery
```sql
select v.quantity from Inventory v where v.itemId = :itemId
```

FILE: getLineItemsByOrderId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
    public static IQuery getLineItemsByOrderId(ISession session, int orderId)
    {
        const string hql = "from LineItem l where l.orderId = :orderId";
        return session.CreateQuery(hql)
            .SetInt32("orderId", orderId);
    }
}
```

FILE: getLineItemsByOrderId.hql | HqlQuery
```sql
from LineItem l where l.orderId = :orderId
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
            .Where(o => o.orderId == orderId);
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
            .Where(o => o.username == username)
            .OrderBy(o => o.orderDate);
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
        const string hql = "from Product p where p.productId = :productId";
        return session.CreateQuery(hql)
            .SetAnsiString("productId", productId);
    }
}
```

FILE: getProduct.hql | HqlQuery
```sql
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
            .SetAnsiString("categoryId", categoryId);
    }
}
```

FILE: getProductListByCategory.hql | HqlQuery
```sql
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
            .SetString("keywords", keywords);
    }
}
```

FILE: searchProductList.hql | HqlQuery
```sql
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
            .SetAnsiString("name", sequence.name);
    }
}
```

FILE: getSequence.hql | HqlQuery
```sql
from Sequence s where s.name = :name
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached the user's account email address as context. It was ignored and is not reproduced here.",
    "The interface attached environment information (working directory, platform/OS, shell, date, model identity). It was ignored except for the model name used in this report."
  ],
  "assumptions": [
    "C# namespace is the Java package of the domain classes: org.mybatis.jpetstore.domain. All entities and query classes are placed in it.",
    "Class and property names keep the Java spelling exactly (bean property names such as username, firstName, listOption, product). They are not converted to PascalCase.",
    "Every public member of every entity is virtual, including unmapped members (Order.lineItems, Order.addLineItem, Order.formattedOrderDate, LineItem.item, LineItem.total). This lets NHibernate's proxy validation accept the classes with the default lazy=true.",
    "Members that depend on classes absent from the input (Cart, CartItem) are left out: LineItem(int, CartItem), Order.initOrder(Account, Cart) and Order.addLineItem(CartItem). Java serialVersionUID/Serializable are dropped.",
    "Java getFormattedOrderDate() becomes the read-only property formattedOrderDate, formatted with the invariant culture.",
    "The Java setters that trim ids (Category.setCategoryId, Item.setItemId, Product.setProductId) are not reproduced. Trimming a loaded identifier would make NHibernate raise 'identifier was altered' on flush. The columns are varchar, so values are returned as stored.",
    "Two helper entities, not in the input, are added: BannerData (table bannerdata) and Inventory (table inventory). HQL needs them to reproduce the INNER JOINs with bannerdata (account queries) and inventory (getItem), and to read inventory.qty (getInventoryQuantity).",
    "Account is mapped on table account, with id username = account.userid. signon (password) and profile (langpref, favcategory) are inner <join>s on the account key. The account queries theta-join BannerData on favcategory, so an account is returned only when signon, profile and a matching bannerdata row exist, as in the original.",
    "Account.bannerName is a read-only formula subquery through profile to bannerdata. listOption and bannerOption are read-only formulas coalesce(mylistopt/banneropt, 0) mapped as Boolean. This mirrors MyBatis/JDBC getBoolean (null or 0 gives false, nonzero gives true) and avoids assigning null to a bool.",
    "Account.username is taken from account.userid rather than signon.username. The two are equal by the join condition.",
    "Item.supplierId stays int and is mapped as the formula coalesce(supplier, 0), so a NULL supplier gives 0 as with MyBatis on a primitive int.",
    "Item.quantity stays int and is mapped as the formula coalesce((select qty from inventory ...), 0). getItem additionally requires an inventory row through the theta-join with Inventory, as the original inner join does. getItemListByProduct therefore also fills quantity, where the original left it at 0.",
    "Item.product is a many-to-one on item.productid. The item queries use 'inner join fetch i.product', which keeps the original inner join with product and loads the product fields in the same statement. The filters compare item.productid / item.itemid as the original does.",
    "Order.status comes from an inner <join> to orderstatus on orderid only. The generated SQL is the original 'orders INNER JOIN orderstatus ON orders.orderid = orderstatus.orderid', so the row count is the same. If an order has several orderstatus rows, NHibernate returns the same Order instance repeatedly, carrying a single status.",
    "orderstatus.[timestamp] and the other unread columns are not mapped. Order.lineItems is not mapped; the original query does not fill it either.",
    "The two order queries are written with the LINQ provider. This avoids any parsing ambiguity of the entity name Order against the HQL keyword 'order'.",
    "LineItem uses a composite id (orderid, linenum). NHibernate requires Equals/GetHashCode on it, so these are overridden. LineItem.item is unmapped, as the original query does not fill it, and total is computed as in Java.",
    "Order.orderDate is DateTime mapped with NHibernate type Date (column type date). Decimal columns map to decimal, or decimal? where the column is nullable. Nullable varchar columns map to string?.",
    "String parameters compared with varchar columns are bound as AnsiString (varchar). The LIKE parameter of searchProductList is bound as String (nvarchar), mirroring the JDBC driver's default Unicode parameters. The caller supplies keywords already lower-cased and wrapped in %, as in the original.",
    "getSequence takes the Sequence object, as the source method does, and binds its name property to :name.",
    "Formulas reference other tables as {{schema}}.table without brackets, assuming the substituted schema name is a regular identifier.",
    "No session factory, configuration or write statements are produced, since the input's write statements were excerpted out."
  ]
}
```