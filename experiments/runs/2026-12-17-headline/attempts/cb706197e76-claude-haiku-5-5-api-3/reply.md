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
    private string? categoryId;

    public virtual string? CategoryId
    {
        get => categoryId;
        set => categoryId = value?.Trim();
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
    private string? itemId;

    public virtual string? ItemId
    {
        get => itemId;
        set => itemId = value?.Trim();
    }

    public virtual Product? Product { get; set; }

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

    public override bool Equals(object? obj) =>
        obj is LineItem other && OrderId == other.OrderId && LineNumber == other.LineNumber;

    public override int GetHashCode() => HashCode.Combine(OrderId, LineNumber);
}
```

FILE: Order.cs | CSharpEntity
```csharp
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
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Product
{
    private string? productId;

    public virtual string? ProductId
    {
        get => productId;
        set => productId = value?.Trim();
    }

    public virtual string? CategoryId { get; set; }

    public virtual string? Name { get; set; }

    public virtual string? Description { get; set; }
}
```

FILE: Sequence.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Sequence
{
    public virtual string? Name { get; set; }

    public virtual int NextId { get; set; }
}
```

FILE: jpetstore.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">

  <class name="Account" mutable="false">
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
        PROFILE.LANGPREF AS languagepreference,
        PROFILE.FAVCATEGORY AS favouritecategoryid,
        CAST(ISNULL(PROFILE.MYLISTOPT, 0) AS bit) AS listoption,
        CAST(ISNULL(PROFILE.BANNEROPT, 0) AS bit) AS banneroption,
        BANNERDATA.BANNERNAME AS bannername
      FROM [{{schema}}].account ACCOUNT
      INNER JOIN [{{schema}}].signon SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
      INNER JOIN [{{schema}}].profile PROFILE ON PROFILE.USERID = ACCOUNT.USERID
      INNER JOIN [{{schema}}].bannerdata BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
    </subselect>
    <id name="Username" column="username" length="25">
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
    <id name="CategoryId" column="catid" length="10">
      <generator class="assigned" />
    </id>
    <property name="Name" column="name" length="80" />
    <property name="Description" column="descn" length="255" />
  </class>

  <class name="Product" table="product" schema="{{schema}}">
    <id name="ProductId" column="productid" length="10">
      <generator class="assigned" />
    </id>
    <property name="CategoryId" column="category" length="10" />
    <property name="Name" column="name" length="80" />
    <property name="Description" column="descn" length="255" />
  </class>

  <class name="Item" table="item" schema="{{schema}}">
    <id name="ItemId" column="itemid" length="10">
      <generator class="assigned" />
    </id>
    <many-to-one name="Product" column="productid" class="Product" not-null="true" />
    <property name="ListPrice" column="listprice" precision="10" scale="2" />
    <property name="UnitCost" column="unitcost" precision="10" scale="2" />
    <property name="SupplierId" column="supplier" />
    <property name="Status" column="status" length="2" />
    <property name="Attribute1" column="attr1" length="80" />
    <property name="Attribute2" column="attr2" length="80" />
    <property name="Attribute3" column="attr3" length="80" />
    <property name="Attribute4" column="attr4" length="80" />
    <property name="Attribute5" column="attr5" length="80" />
    <join table="inventory" schema="{{schema}}" optional="true">
      <key column="itemid" />
      <property name="Quantity" column="qty" />
    </join>
  </class>

  <class name="LineItem" table="lineitem" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="OrderId" column="orderid" type="int" />
      <key-property name="LineNumber" column="linenum" type="int" />
    </composite-id>
    <property name="Quantity" column="quantity" type="int" />
    <property name="ItemId" column="itemid" length="10" />
    <property name="UnitPrice" column="unitprice" precision="10" scale="2" />
  </class>

  <class name="Order" table="orders" schema="{{schema}}">
    <id name="OrderId" column="orderid" type="int">
      <generator class="assigned" />
    </id>
    <property name="Username" column="userid" length="80" />
    <property name="OrderDate" column="orderdate" type="DateTime" />
    <property name="ShipAddress1" column="shipaddr1" length="80" />
    <property name="ShipAddress2" column="shipaddr2" length="80" />
    <property name="ShipCity" column="shipcity" length="80" />
    <property name="ShipState" column="shipstate" length="80" />
    <property name="ShipZip" column="shipzip" length="20" />
    <property name="ShipCountry" column="shipcountry" length="20" />
    <property name="BillAddress1" column="billaddr1" length="80" />
    <property name="BillAddress2" column="billaddr2" length="80" />
    <property name="BillCity" column="billcity" length="80" />
    <property name="BillState" column="billstate" length="80" />
    <property name="BillZip" column="billzip" length="20" />
    <property name="BillCountry" column="billcountry" length="20" />
    <property name="Courier" column="courier" length="80" />
    <property name="TotalPrice" column="totalprice" precision="10" scale="2" />
    <property name="BillToFirstName" column="billtofirstname" length="80" />
    <property name="BillToLastName" column="billtolastname" length="80" />
    <property name="ShipToFirstName" column="shiptofirstname" length="80" />
    <property name="ShipToLastName" column="shiptolastname" length="80" />
    <property name="CreditCard" column="creditcard" length="80" />
    <property name="ExpiryDate" column="exprdate" length="7" />
    <property name="CardType" column="cardtype" length="80" />
    <property name="Locale" column="locale" length="80" />
    <bag name="LineItems" inverse="true" lazy="true" cascade="none">
      <key column="orderid" />
      <one-to-many class="LineItem" />
    </bag>
    <join table="orderstatus" schema="{{schema}}" optional="false">
      <key column="orderid" />
      <property name="Status" column="status" length="2" />
    </join>
  </class>

  <class name="Sequence" table="sequence" schema="{{schema}}">
    <id name="Name" column="name" length="30">
      <generator class="assigned" />
    </id>
    <property name="NextId" column="nextid" />
  </class>

</hibernate-mapping>
```

FILE: getAccountByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class getAccountByUsernameQuery
{
    private const string hql = "from Account a where a.Username = :username";

    public static IQuery getAccountByUsername(ISession session, string username)
    {
        return session.CreateQuery(hql).SetParameter("username", username);
    }
}
```

FILE: getAccountByUsername.hql | HqlQuery
```text
from Account a where a.Username = :username
```

FILE: getAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class getAccountByUsernameAndPasswordQuery
{
    private const string hql = "from Account a where a.Username = :username and a.Password = :password";

    public static IQuery getAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        return session.CreateQuery(hql)
            .SetParameter("username", username)
            .SetParameter("password", password);
    }
}
```

FILE: getAccountByUsernameAndPassword.hql | HqlQuery
```text
from Account a where a.Username = :username and a.Password = :password
```

FILE: getItemListByProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class getItemListByProductQuery
{
    private const string hql = "select i from Item i inner join fetch i.Product p where p.ProductId = :productId";

    public static IQuery getItemListByProduct(ISession session, string productId)
    {
        return session.CreateQuery(hql).SetParameter("productId", productId);
    }
}
```

FILE: getItemListByProduct.hql | HqlQuery
```text
select i from Item i inner join fetch i.Product p where p.ProductId = :productId
```

FILE: getItem.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class getItemQuery
{
    private const string hql = "select i from Item i inner join fetch i.Product p where i.ItemId = :itemId and i.Quantity is not null";

    public static IQuery getItem(ISession session, string itemId)
    {
        return session.CreateQuery(hql).SetParameter("itemId", itemId);
    }
}
```

FILE: getItem.hql | HqlQuery
```text
select i from Item i inner join fetch i.Product p where i.ItemId = :itemId and i.Quantity is not null
```

FILE: getInventoryQuantity.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class getInventoryQuantityQuery
{
    private const string hql = "select i.Quantity from Item i where i.ItemId = :itemId";

    public static IQuery getInventoryQuantity(ISession session, string itemId)
    {
        return session.CreateQuery(hql).SetParameter("itemId", itemId);
    }
}
```

FILE: getInventoryQuantity.hql | HqlQuery
```text
select i.Quantity from Item i where i.ItemId = :itemId
```

FILE: getCategoryList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class getCategoryListQuery
{
    private const string hql = "from Category c";

    public static IQuery getCategoryList(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: getCategoryList.hql | HqlQuery
```text
from Category c
```

FILE: getCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class getCategoryQuery
{
    private const string hql = "from Category c where c.CategoryId = :categoryId";

    public static IQuery getCategory(ISession session, string categoryId)
    {
        return session.CreateQuery(hql).SetParameter("categoryId", categoryId);
    }
}
```

FILE: getCategory.hql | HqlQuery
```text
from Category c where c.CategoryId = :categoryId
```

FILE: getLineItemsByOrderId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class getLineItemsByOrderIdQuery
{
    private const string hql = "from LineItem l where l.OrderId = :orderId";

    public static IQuery getLineItemsByOrderId(ISession session, int orderId)
    {
        return session.CreateQuery(hql).SetParameter("orderId", orderId);
    }
}
```

FILE: getLineItemsByOrderId.hql | HqlQuery
```text
from LineItem l where l.OrderId = :orderId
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
        return session.Query<Order>().Where(o => o.OrderId == orderId);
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
            .Where(o => o.Username == username)
            .OrderBy(o => o.OrderDate);
    }
}
```

FILE: getProductListByCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class getProductListByCategoryQuery
{
    private const string hql = "from Product p where p.CategoryId = :categoryId";

    public static IQuery getProductListByCategory(ISession session, string categoryId)
    {
        return session.CreateQuery(hql).SetParameter("categoryId", categoryId);
    }
}
```

FILE: getProductListByCategory.hql | HqlQuery
```text
from Product p where p.CategoryId = :categoryId
```

FILE: getProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class getProductQuery
{
    private const string hql = "from Product p where p.ProductId = :productId";

    public static IQuery getProduct(ISession session, string productId)
    {
        return session.CreateQuery(hql).SetParameter("productId", productId);
    }
}
```

FILE: getProduct.hql | HqlQuery
```text
from Product p where p.ProductId = :productId
```

FILE: searchProductList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class searchProductListQuery
{
    private const string hql = "from Product p where lower(p.Name) like :keywords";

    public static IQuery searchProductList(ISession session, string keywords)
    {
        return session.CreateQuery(hql).SetParameter("keywords", keywords);
    }
}
```

FILE: searchProductList.hql | HqlQuery
```text
from Product p where lower(p.Name) like :keywords
```

FILE: getSequence.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class getSequenceQuery
{
    private const string hql = "from Sequence s where s.Name = :name";

    public static IQuery getSequence(ISession session, Sequence sequence)
    {
        return session.CreateQuery(hql).SetParameter("name", sequence.Name);
    }
}
```

FILE: getSequence.hql | HqlQuery
```text
from Sequence s where s.Name = :name
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact model version is not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity namespace org.mybatis.jpetstore.domain is kept for the entities, the queries and the mapping (namespace attribute of hibernate-mapping). The root element has no assembly attribute.",
    "The schema placeholder {{schema}} is written in the mapping (table, schema and join attributes and the Account subselect), never in HQL or C#.",
    "The write methods (insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, updateInventoryQuantity, updateSequence, insertLineItem, insertOrder, insertOrderStatus) have no SQL in the input, because the excerpt leaves those statements out. They are queries in no sense, so they are not translated and no query file exists for them.",
    "The second-level cache of each mapper (the cache element) is not translated.",
    "Account is mapped as a read-only class (mutable=false) over a subselect that joins account, signon, profile and bannerdata with the same inner joins as the MyBatis selects. This is needed because the banner name comes through profile.favcategory, which a plain join mapping cannot express. The password is populated, whereas the MyBatis selects leave it null.",
    "listOption and banneroption are bool. The subselect uses CAST(ISNULL(col, 0) AS bit), which matches MyBatis's int-to-boolean conversion, including null giving false.",
    "Item.Quantity comes from an optional join to inventory. getItem and getInventoryQuantity add the condition that a row exists (Quantity is not null), matching the inner join. getItemListByProduct does not filter on inventory, as in MyBatis, but it fills Quantity, which MyBatis leaves at 0.",
    "Item.SupplierId and Item.Quantity are int? because supplier is nullable and the inventory row may be missing. MyBatis would leave the primitive at 0.",
    "getInventoryQuantity returns the Quantity value through HQL select i.Quantity. The caller reads it as int? (UniqueResult<int?>), and a missing row gives null.",
    "Item.Product is a many-to-one to Product on productid and is fetched with inner join fetch. This matches the INNER JOIN PRODUCT of the MyBatis selects and fills the same product fields.",
    "Order is queried with NHibernate's LINQ provider, because the entity name Order is an HQL keyword and the LINQ form avoids the parsing question. The LINQ methods return IQueryable<Order>; the caller takes the single result (MyBatis selectOne).",
    "Order.status comes from an inner join to orderstatus, mapped as a join with optional=false. As in the MyBatis SQL, a status row per line number multiplies the order rows, and both the join and the MyBatis selects return those rows.",
    "Order.orderDate is a DateTime (Java LocalDateTime), read from the date column.",
    "Order.LineItems is mapped as an inverse, lazy bag on orderid. The MyBatis getOrder and getOrdersByUsername do not fill it, so the list is empty there, and here it loads on first access.",
    "LineItem has a composite id mapped with composite-id mapped=true, so the entity supplies Equals and GetHashCode over OrderId and LineNumber.",
    "LineItem.Item is not mapped, because the MyBatis LineItem select does not fill it. Total is a computed, unmapped property giving the same value as the Java calculateTotal when Item is set, and null otherwise.",
    "The Java constructors that take a Cart or a CartItem, initOrder, addLineItem, getFormattedOrderDate and the toString methods are not carried over, because they are domain behaviour outside the data access. Serializable is dropped.",
    "The setter trimming of categoryId, productId and itemId in the Java classes is kept, as explicit backing-field setters that trim the value (null-safe).",
    "Java method and query names are kept in their input spelling (for example getAccountByUsername). Each query class is named with the suffix Query, because a static class cannot share its name with its method.",
    "Query parameters are set with SetParameter under the parameter name of the source. getSequence takes the Sequence object, as in the MyBatis source, and sets name from sequence.Name.",
    "Every HQL text exists both as a C# constant in the query file and as the .hql file, with the same text.",
    "No native SQL is used, so there are no SqlQuery files. The only native SQL is the Account subselect inside the mapping document.",
    "The sequence table name is written unquoted (sequence), as the schema script writes it; the schema is applied by the schema attribute."
  ]
}
```