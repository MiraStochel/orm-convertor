FILE: Account.cs | CSharpEntity
```csharp
namespace Shop;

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
namespace Shop;

public class Category
{
    private string? _categoryId;

    public virtual string? CategoryId
    {
        get => _categoryId;
        set => _categoryId = value?.Trim();
    }

    public virtual string? Name { get; set; }
    public virtual string? Description { get; set; }

    public override string? ToString()
    {
        return CategoryId;
    }
}
```

FILE: Item.cs | CSharpEntity
```csharp
namespace Shop;

public class Item
{
    private string? _itemId;

    public virtual string? ItemId
    {
        get => _itemId;
        set => _itemId = value?.Trim();
    }

    public virtual decimal? ListPrice { get; set; }
    public virtual decimal? UnitCost { get; set; }
    public virtual int? SupplierId { get; set; }
    public virtual string? Status { get; set; }
    public virtual string? Attribute1 { get; set; }
    public virtual string? Attribute2 { get; set; }
    public virtual string? Attribute3 { get; set; }
    public virtual string? Attribute4 { get; set; }
    public virtual string? Attribute5 { get; set; }
    public virtual Product? Product { get; set; }
    public virtual int? Quantity { get; set; }

    public override string? ToString()
    {
        return "(" + ItemId + "-" + Product?.ProductId + ")";
    }
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
namespace Shop;

public class LineItem
{
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual int Quantity { get; set; }
    public virtual string? ItemId { get; set; }
    public virtual decimal? UnitPrice { get; set; }

    // Not mapped: the source queries leave it empty.
    public virtual Item? Item { get; set; }

    // Not mapped: computed from Item and Quantity, as the source does.
    public virtual decimal? Total
    {
        get
        {
            var price = Item?.ListPrice;
            return price.HasValue ? price.Value * Quantity : null;
        }
    }

    public override bool Equals(object? obj)
    {
        return obj is LineItem other && OrderId == other.OrderId && LineNumber == other.LineNumber;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(OrderId, LineNumber);
    }
}
```

FILE: Order.cs | CSharpEntity
```csharp
namespace Shop;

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
    public virtual decimal? TotalPrice { get; set; }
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

    public virtual void AddLineItem(LineItem lineItem)
    {
        LineItems.Add(lineItem);
    }

    // Not mapped.
    public virtual string FormattedOrderDate
    {
        get { return OrderDate.ToString("yyyy/MM/dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture); }
    }
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace Shop;

public class Product
{
    private string? _productId;

    public virtual string? ProductId
    {
        get => _productId;
        set => _productId = value?.Trim();
    }

    public virtual string? CategoryId { get; set; }
    public virtual string? Name { get; set; }
    public virtual string? Description { get; set; }

    public override string? ToString()
    {
        return Name;
    }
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

    public virtual string? Name { get; set; }
    public virtual int NextId { get; set; }
}
```

FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="Account" table="account" schema="{{schema}}">
    <id name="Username" column="userid" type="AnsiString" length="80">
      <generator class="assigned" />
    </id>
    <property name="Email" column="email" type="AnsiString" />
    <property name="FirstName" column="firstname" type="AnsiString" />
    <property name="LastName" column="lastname" type="AnsiString" />
    <property name="Status" column="status" type="AnsiString" />
    <property name="Address1" column="addr1" type="AnsiString" />
    <property name="Address2" column="addr2" type="AnsiString" />
    <property name="City" column="city" type="AnsiString" />
    <property name="State" column="state" type="AnsiString" />
    <property name="Zip" column="zip" type="AnsiString" />
    <property name="Country" column="country" type="AnsiString" />
    <property name="Phone" column="phone" type="AnsiString" />
    <join table="signon" schema="{{schema}}">
      <key column="username" />
      <property name="Password" column="password" type="AnsiString" />
    </join>
    <join table="profile" schema="{{schema}}">
      <key column="userid" />
      <property name="LanguagePreference" column="langpref" type="AnsiString" />
      <property name="FavouriteCategoryId" column="favcategory" type="AnsiString" />
      <property name="ListOption" column="mylistopt" />
      <property name="BannerOption" column="banneropt" />
    </join>
  </class>

  <class name="Category" table="category" schema="{{schema}}">
    <id name="CategoryId" column="catid" type="AnsiString" length="10">
      <generator class="assigned" />
    </id>
    <property name="Name" column="name" type="AnsiString" />
    <property name="Description" column="descn" type="AnsiString" />
  </class>

  <class name="Product" table="product" schema="{{schema}}">
    <id name="ProductId" column="productid" type="AnsiString" length="10">
      <generator class="assigned" />
    </id>
    <property name="CategoryId" column="category" type="AnsiString" />
    <property name="Name" column="name" type="AnsiString" />
    <property name="Description" column="descn" type="AnsiString" />
  </class>

  <class name="Item" table="item" schema="{{schema}}">
    <id name="ItemId" column="itemid" type="AnsiString" length="10">
      <generator class="assigned" />
    </id>
    <property name="ListPrice" column="listprice" />
    <property name="UnitCost" column="unitcost" />
    <property name="SupplierId" column="supplier" />
    <property name="Status" column="status" type="AnsiString" />
    <property name="Attribute1" column="attr1" type="AnsiString" />
    <property name="Attribute2" column="attr2" type="AnsiString" />
    <property name="Attribute3" column="attr3" type="AnsiString" />
    <property name="Attribute4" column="attr4" type="AnsiString" />
    <property name="Attribute5" column="attr5" type="AnsiString" />
    <many-to-one name="Product" class="Product" column="productid" not-null="true" />
    <join table="inventory" schema="{{schema}}" optional="true">
      <key column="itemid" />
      <property name="Quantity" column="qty" />
    </join>
  </class>

  <class name="LineItem" table="lineitem" schema="{{schema}}">
    <composite-id>
      <key-property name="OrderId" column="orderid" />
      <key-property name="LineNumber" column="linenum" />
    </composite-id>
    <property name="ItemId" column="itemid" type="AnsiString" />
    <property name="Quantity" column="quantity" />
    <property name="UnitPrice" column="unitprice" />
  </class>

  <class name="Order" table="orders" schema="{{schema}}">
    <id name="OrderId" column="orderid">
      <generator class="assigned" />
    </id>
    <property name="Username" column="userid" type="AnsiString" />
    <property name="OrderDate" column="orderdate" type="Date" />
    <property name="ShipAddress1" column="shipaddr1" type="AnsiString" />
    <property name="ShipAddress2" column="shipaddr2" type="AnsiString" />
    <property name="ShipCity" column="shipcity" type="AnsiString" />
    <property name="ShipState" column="shipstate" type="AnsiString" />
    <property name="ShipZip" column="shipzip" type="AnsiString" />
    <property name="ShipCountry" column="shipcountry" type="AnsiString" />
    <property name="BillAddress1" column="billaddr1" type="AnsiString" />
    <property name="BillAddress2" column="billaddr2" type="AnsiString" />
    <property name="BillCity" column="billcity" type="AnsiString" />
    <property name="BillState" column="billstate" type="AnsiString" />
    <property name="BillZip" column="billzip" type="AnsiString" />
    <property name="BillCountry" column="billcountry" type="AnsiString" />
    <property name="Courier" column="courier" type="AnsiString" />
    <property name="TotalPrice" column="totalprice" />
    <property name="BillToFirstName" column="billtofirstname" type="AnsiString" />
    <property name="BillToLastName" column="billtolastname" type="AnsiString" />
    <property name="ShipToFirstName" column="shiptofirstname" type="AnsiString" />
    <property name="ShipToLastName" column="shiptolastname" type="AnsiString" />
    <property name="CreditCard" column="creditcard" type="AnsiString" />
    <property name="ExpiryDate" column="exprdate" type="AnsiString" />
    <property name="CardType" column="cardtype" type="AnsiString" />
    <property name="Locale" column="locale" type="AnsiString" />
    <bag name="LineItems" inverse="true" lazy="true">
      <key column="orderid" />
      <one-to-many class="LineItem" />
    </bag>
    <join table="orderstatus" schema="{{schema}}">
      <key column="orderid" />
      <property name="Status" column="status" type="AnsiString" />
    </join>
  </class>

  <class name="Sequence" table="`sequence`" schema="{{schema}}">
    <id name="Name" column="name" type="AnsiString" length="30">
      <generator class="assigned" />
    </id>
    <property name="NextId" column="nextid" />
  </class>

</hibernate-mapping>
```

FILE: GetAccountByUsernameQuery.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class GetAccountByUsernameQuery
{
    private const string Sql = @"SELECT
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
  CAST(CASE WHEN PROFILE.MYLISTOPT <> 0 THEN 1 ELSE 0 END AS bit) AS ListOption,
  CAST(CASE WHEN PROFILE.BANNEROPT <> 0 THEN 1 ELSE 0 END AS bit) AS BannerOption,
  BANNERDATA.BANNERNAME AS BannerName
FROM [{{schema}}].account AS ACCOUNT
INNER JOIN [{{schema}}].signon AS SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN [{{schema}}].profile AS PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN [{{schema}}].bannerdata AS BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = :username";

    public static IQuery GetAccountByUsername(ISession session, string username)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("Username", NHibernateUtil.AnsiString)
            .AddScalar("Email", NHibernateUtil.AnsiString)
            .AddScalar("FirstName", NHibernateUtil.AnsiString)
            .AddScalar("LastName", NHibernateUtil.AnsiString)
            .AddScalar("Status", NHibernateUtil.AnsiString)
            .AddScalar("Address1", NHibernateUtil.AnsiString)
            .AddScalar("Address2", NHibernateUtil.AnsiString)
            .AddScalar("City", NHibernateUtil.AnsiString)
            .AddScalar("State", NHibernateUtil.AnsiString)
            .AddScalar("Zip", NHibernateUtil.AnsiString)
            .AddScalar("Country", NHibernateUtil.AnsiString)
            .AddScalar("Phone", NHibernateUtil.AnsiString)
            .AddScalar("LanguagePreference", NHibernateUtil.AnsiString)
            .AddScalar("FavouriteCategoryId", NHibernateUtil.AnsiString)
            .AddScalar("ListOption", NHibernateUtil.Boolean)
            .AddScalar("BannerOption", NHibernateUtil.Boolean)
            .AddScalar("BannerName", NHibernateUtil.AnsiString)
            .SetResultTransformer(Transformers.AliasToBean<Account>())
            .SetParameter("username", username, NHibernateUtil.AnsiString);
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
  CAST(CASE WHEN PROFILE.MYLISTOPT <> 0 THEN 1 ELSE 0 END AS bit) AS ListOption,
  CAST(CASE WHEN PROFILE.BANNEROPT <> 0 THEN 1 ELSE 0 END AS bit) AS BannerOption,
  BANNERDATA.BANNERNAME AS BannerName
FROM [{{schema}}].account AS ACCOUNT
INNER JOIN [{{schema}}].signon AS SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN [{{schema}}].profile AS PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN [{{schema}}].bannerdata AS BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = :username
```

FILE: GetAccountByUsernameAndPasswordQuery.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class GetAccountByUsernameAndPasswordQuery
{
    private const string Sql = @"SELECT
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
  CAST(CASE WHEN PROFILE.MYLISTOPT <> 0 THEN 1 ELSE 0 END AS bit) AS ListOption,
  CAST(CASE WHEN PROFILE.BANNEROPT <> 0 THEN 1 ELSE 0 END AS bit) AS BannerOption,
  BANNERDATA.BANNERNAME AS BannerName
FROM [{{schema}}].account AS ACCOUNT
INNER JOIN [{{schema}}].signon AS SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN [{{schema}}].profile AS PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN [{{schema}}].bannerdata AS BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = :username
  AND SIGNON.PASSWORD = :password";

    public static IQuery GetAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("Username", NHibernateUtil.AnsiString)
            .AddScalar("Email", NHibernateUtil.AnsiString)
            .AddScalar("FirstName", NHibernateUtil.AnsiString)
            .AddScalar("LastName", NHibernateUtil.AnsiString)
            .AddScalar("Status", NHibernateUtil.AnsiString)
            .AddScalar("Address1", NHibernateUtil.AnsiString)
            .AddScalar("Address2", NHibernateUtil.AnsiString)
            .AddScalar("City", NHibernateUtil.AnsiString)
            .AddScalar("State", NHibernateUtil.AnsiString)
            .AddScalar("Zip", NHibernateUtil.AnsiString)
            .AddScalar("Country", NHibernateUtil.AnsiString)
            .AddScalar("Phone", NHibernateUtil.AnsiString)
            .AddScalar("LanguagePreference", NHibernateUtil.AnsiString)
            .AddScalar("FavouriteCategoryId", NHibernateUtil.AnsiString)
            .AddScalar("ListOption", NHibernateUtil.Boolean)
            .AddScalar("BannerOption", NHibernateUtil.Boolean)
            .AddScalar("BannerName", NHibernateUtil.AnsiString)
            .SetResultTransformer(Transformers.AliasToBean<Account>())
            .SetParameter("username", username, NHibernateUtil.AnsiString)
            .SetParameter("password", password, NHibernateUtil.AnsiString);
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
  CAST(CASE WHEN PROFILE.MYLISTOPT <> 0 THEN 1 ELSE 0 END AS bit) AS ListOption,
  CAST(CASE WHEN PROFILE.BANNEROPT <> 0 THEN 1 ELSE 0 END AS bit) AS BannerOption,
  BANNERDATA.BANNERNAME AS BannerName
FROM [{{schema}}].account AS ACCOUNT
INNER JOIN [{{schema}}].signon AS SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN [{{schema}}].profile AS PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN [{{schema}}].bannerdata AS BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = :username
  AND SIGNON.PASSWORD = :password
```

FILE: GetCategoryListQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetCategoryListQuery
{
    private const string Hql = "from Category c";

    public static IQuery GetCategoryList(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: GetCategoryList.hql | HqlQuery
```
from Category c
```

FILE: GetCategoryQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetCategoryQuery
{
    private const string Hql = "from Category c where c.CategoryId = :categoryId";

    public static IQuery GetCategory(ISession session, string categoryId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("categoryId", categoryId);
    }
}
```

FILE: GetCategory.hql | HqlQuery
```
from Category c where c.CategoryId = :categoryId
```

FILE: GetItemListByProductQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetItemListByProductQuery
{
    private const string Hql = "from Item i join fetch i.Product p where p.ProductId = :productId";

    public static IQuery GetItemListByProduct(ISession session, string productId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("productId", productId);
    }
}
```

FILE: GetItemListByProduct.hql | HqlQuery
```
from Item i join fetch i.Product p where p.ProductId = :productId
```

FILE: GetItemQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetItemQuery
{
    private const string Hql = "from Item i join fetch i.Product p where i.ItemId = :itemId and i.Quantity is not null";

    public static IQuery GetItem(ISession session, string itemId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("itemId", itemId);
    }
}
```

FILE: GetItem.hql | HqlQuery
```
from Item i join fetch i.Product p where i.ItemId = :itemId and i.Quantity is not null
```

FILE: GetInventoryQuantityQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetInventoryQuantityQuery
{
    private const string Sql = @"SELECT QTY AS Quantity
FROM [{{schema}}].inventory
WHERE ITEMID = :itemId";

    public static IQuery GetInventoryQuantity(ISession session, string itemId)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("Quantity", NHibernateUtil.Int32)
            .SetParameter("itemId", itemId, NHibernateUtil.AnsiString);
    }
}
```

FILE: GetInventoryQuantity.sql | SqlQuery
```sql
SELECT QTY AS Quantity
FROM [{{schema}}].inventory
WHERE ITEMID = :itemId
```

FILE: GetLineItemsByOrderIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetLineItemsByOrderIdQuery
{
    private const string Hql = "from LineItem l where l.OrderId = :orderId";

    public static IQuery GetLineItemsByOrderId(ISession session, int orderId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("orderId", orderId);
    }
}
```

FILE: GetLineItemsByOrderId.hql | HqlQuery
```
from LineItem l where l.OrderId = :orderId
```

FILE: GetOrderQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetOrderQuery
{
    private const string Hql = "from Shop.Order o where o.OrderId = :orderId";

    public static IQuery GetOrder(ISession session, int orderId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("orderId", orderId);
    }
}
```

FILE: GetOrder.hql | HqlQuery
```
from Shop.Order o where o.OrderId = :orderId
```

FILE: GetOrdersByUsernameQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetOrdersByUsernameQuery
{
    private const string Hql = "from Shop.Order o where o.Username = :username order by o.OrderDate";

    public static IQuery GetOrdersByUsername(ISession session, string username)
    {
        return session.CreateQuery(Hql)
            .SetParameter("username", username);
    }
}
```

FILE: GetOrdersByUsername.hql | HqlQuery
```
from Shop.Order o where o.Username = :username order by o.OrderDate
```

FILE: GetProductListByCategoryQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetProductListByCategoryQuery
{
    private const string Hql = "from Product p where p.CategoryId = :categoryId";

    public static IQuery GetProductListByCategory(ISession session, string categoryId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("categoryId", categoryId);
    }
}
```

FILE: GetProductListByCategory.hql | HqlQuery
```
from Product p where p.CategoryId = :categoryId
```

FILE: GetProductQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetProductQuery
{
    private const string Hql = "from Product p where p.ProductId = :productId";

    public static IQuery GetProduct(ISession session, string productId)
    {
        return session.CreateQuery(Hql)
            .SetParameter("productId", productId);
    }
}
```

FILE: GetProduct.hql | HqlQuery
```
from Product p where p.ProductId = :productId
```

FILE: SearchProductListQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class SearchProductListQuery
{
    private const string Hql = "from Product p where lower(p.Name) like :keywords";

    public static IQuery SearchProductList(ISession session, string keywords)
    {
        return session.CreateQuery(Hql)
            .SetParameter("keywords", keywords);
    }
}
```

FILE: SearchProductList.hql | HqlQuery
```
from Product p where lower(p.Name) like :keywords
```

FILE: GetSequenceQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetSequenceQuery
{
    private const string Hql = "from Sequence s where s.Name = :name";

    public static IQuery GetSequence(ISession session, Sequence sequence)
    {
        return session.CreateQuery(Hql)
            .SetParameter("name", sequence.Name);
    }
}
```

FILE: GetSequence.hql | HqlQuery
```
from Sequence s where s.Name = :name
```

REPORT:

```json
{
  "model": "Claude (Anthropic); I do not know my exact version number",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All entities are mapped in one document, Shop.hbm.xml, with namespace=\"Shop\" and no assembly attribute. Every table carries schema=\"{{schema}}\". The table sequence is quoted with backticks.",
    "Account and Order each combine several tables in one class through <join> mappings. Account uses account, signon and profile; Order uses orders and orderstatus. The joins are inner, as the MyBatis INNER JOINs are, so an account without signon or profile, or an order without a status row, is not returned. If an order has several orderstatus rows, the HQL returns one list element per row, as MyBatis does, but all of them are the same entity instance carrying the first Status.",
    "The two Account queries join bannerdata on a non-key column, which a mapping cannot express. They are therefore native SQL with scalar aliases named after the Account properties and Transformers.AliasToBean<Account>(). MYLISTOPT and BANNEROPT are converted to bit (NULL becomes false, as MyBatis leaves the boolean unset). BannerName and Password are not mapped as entity properties of Account's bannerdata join. Password is mapped through the signon join, but the queries do not select it.",
    "GetInventoryQuantity is native SQL on inventory alone, because inventory has no foreign key to item and an inventory row without an item row must still be returned.",
    "Item.Quantity comes from an optional <join> on inventory. GetItem adds 'i.Quantity is not null' to reproduce the inner join on inventory. GetItemListByProduct leaves Quantity null where MyBatis would leave 0. Quantity and SupplierId are int? because the columns can be null (supplier is nullable; inventory is joined optionally).",
    "Item.Product is a many-to-one on productid, loaded with 'join fetch' in both Item queries, so the product data is populated as in the MyBatis queries.",
    "Order is written Shop.Order in HQL to avoid any clash with the ORDER keyword.",
    "Booleans ListOption and BannerOption are bool and map the int columns mylistopt and banneropt. A NULL in those columns would fail if an Account entity were loaded through the session; none of the translated queries does that.",
    "Order.OrderDate is DateTime (Java LocalDateTime) mapped with type Date to the date column.",
    "LineItem uses a composite id (orderid, linenum) on the class itself and overrides Equals and GetHashCode. Its Item and Total members are not mapped. Item stays null, as in the MyBatis query, and Total is computed from Item and Quantity, so it is null for loaded rows.",
    "The CartItem/Cart-dependent code of the source (LineItem(int, CartItem) constructor and Order.InitOrder, the Order.AddLineItem(CartItem) overload) is omitted because Cart and CartItem are not part of the input and no query uses them. Java's Serializable and serialVersionUID are dropped.",
    "The id setters of Category, Product and Item trim their value as the Java setters do (null stays null instead of throwing). All other reference properties are string? to avoid nullable warnings.",
    "String columns are mapped with type AnsiString because the database columns are varchar. Native SQL parameters on varchar columns are also bound as AnsiString.",
    "The query class is named <Method>Query (for example GetCategoryQuery) because a class cannot contain a member of its own name. The .hql and .sql files are named after the method. Method names are the PascalCase of the mapper statement names, and parameters keep the mapper names.",
    "GetSequence takes the Sequence object as its parameter (named sequence), as the Java mapper method does, and binds its Name property to :name.",
    "Statements that write (insert/update) were already removed from the input and are not translated. The <cache/> elements of the mapper documents are not translated; no second-level cache is configured.",
    "The SQL strings embedded in the C# files are the same as the .sql files. The {{schema}} placeholder is left in them for the caller to replace before compilation."
  ]
}
```