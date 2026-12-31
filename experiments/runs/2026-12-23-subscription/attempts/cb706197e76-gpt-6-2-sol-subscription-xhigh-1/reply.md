FILE: Account.cs | CSharpEntity
```cs
namespace org.mybatis.jpetstore.domain;

public class Account
{
    public virtual string username { get; set; } = null!;
    public virtual string? password { get; set; }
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
FILE: Category.cs | CSharpEntity
```cs
namespace org.mybatis.jpetstore.domain;

public class Category
{
    public virtual string categoryId
    {
        get;
        set => field = JavaString.Trim(value);
    } = null!;

    public virtual string? name { get; set; }
    public virtual string? description { get; set; }

    public override string ToString() => categoryId;
}

internal static class JavaString
{
    internal static string Trim(string value)
    {
        int start = 0;
        int end = value.Length;

        while (start < end && value[start] <= '\u0020')
            start++;

        while (end > start && value[end - 1] <= '\u0020')
            end--;

        return value[start..end];
    }
}
```
FILE: Item.cs | CSharpEntity
```cs
namespace org.mybatis.jpetstore.domain;

public class Item
{
    public virtual string itemId
    {
        get;
        set => field = JavaString.Trim(value);
    } = null!;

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

    public override string ToString() => $"({itemId}-{product.productId})";
}
```
FILE: LineItem.cs | CSharpEntity
```cs
namespace org.mybatis.jpetstore.domain;

public class LineItem
{
    public LineItem() { }

    public LineItem(int lineNumber, CartItem cartItem)
    {
        this.lineNumber = lineNumber;
        quantity = cartItem.quantity;
        itemId = cartItem.item.itemId;
        unitPrice = cartItem.item.listPrice;
        item = cartItem.item;
    }

    public virtual int orderId { get; set; }
    public virtual int lineNumber { get; set; }
    public virtual string itemId { get; set; } = null!;
    public virtual decimal? unitPrice { get; set; }
    public virtual decimal? total { get; private set; }

    public virtual Item? item
    {
        get;
        set
        {
            field = value;
            calculateTotal();
        }
    }

    public virtual int quantity
    {
        get;
        set
        {
            field = value;
            calculateTotal();
        }
    }

    private void calculateTotal() => total = item?.listPrice * quantity;

    public override bool Equals(object? obj) =>
        obj is LineItem other &&
        orderId == other.orderId &&
        lineNumber == other.lineNumber;

    public override int GetHashCode() => HashCode.Combine(orderId, lineNumber);
}

public class CartItem
{
    public virtual Item item { get; set; } = null!;
    public virtual int quantity { get; set; }
}
```
FILE: Order.cs | CSharpEntity
```cs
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
    public virtual string? status { get; set; }
    public virtual IList<LineItem> lineItems { get; set; } = new List<LineItem>();

    public virtual void initOrder(Account account, Cart cart)
    {
        username = account.username;
        orderDate = DateTime.Now;
        shipToFirstName = billToFirstName = account.firstName;
        shipToLastName = billToLastName = account.lastName;
        shipAddress1 = billAddress1 = account.address1;
        shipAddress2 = billAddress2 = account.address2;
        shipCity = billCity = account.city;
        shipState = billState = account.state;
        shipZip = billZip = account.zip;
        shipCountry = billCountry = account.country;
        totalPrice = cart.subTotal;
        creditCard = "999 9999 9999 9999";
        expiryDate = "12/03";
        cardType = "Visa";
        courier = "UPS";
        locale = "CA";
        status = "P";

        foreach (var cartItem in cart.getAllCartItems())
            addLineItem(cartItem);
    }

    public virtual void addLineItem(CartItem cartItem) =>
        addLineItem(new LineItem(lineItems.Count + 1, cartItem));

    public virtual void addLineItem(LineItem lineItem) => lineItems.Add(lineItem);

    public virtual string formattedOrderDate =>
        orderDate.ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture);
}

public class Cart
{
    public virtual decimal subTotal { get; set; }
    public virtual IList<CartItem> cartItems { get; set; } = new List<CartItem>();
    public virtual IEnumerable<CartItem> getAllCartItems() => cartItems;
}
```
FILE: Product.cs | CSharpEntity
```cs
namespace org.mybatis.jpetstore.domain;

public class Product
{
    public virtual string productId
    {
        get;
        set => field = JavaString.Trim(value);
    } = null!;

    public virtual string categoryId { get; set; } = null!;
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }

    public override string? ToString() => name;
}
```
FILE: Sequence.cs | CSharpEntity
```cs
namespace org.mybatis.jpetstore.domain;

public class Sequence
{
    public Sequence() { }

    public Sequence(string name, int nextId)
    {
        this.name = name;
        this.nextId = nextId;
    }

    public virtual string name { get; set; } = null!;
    public virtual int nextId { get; set; }
}
```
FILE: SupportingEntities.cs | CSharpEntity
```cs
namespace org.mybatis.jpetstore.domain;

public class Supplier
{
    public virtual int supplierId { get; set; }
    public virtual string? name { get; set; }
    public virtual string status { get; set; } = null!;
    public virtual string? address1 { get; set; }
    public virtual string? address2 { get; set; }
    public virtual string? city { get; set; }
    public virtual string? state { get; set; }
    public virtual string? zip { get; set; }
    public virtual string? phone { get; set; }
}

public class Signon
{
    public virtual string username { get; set; } = null!;
    public virtual string password { get; set; } = null!;
}

public class Profile
{
    public virtual string username { get; set; } = null!;
    public virtual string languagePreference { get; set; } = null!;
    public virtual string? favouriteCategoryId { get; set; }
    public virtual int? listOption { get; set; }
    public virtual int? bannerOption { get; set; }
}

public class BannerData
{
    public virtual string favouriteCategoryId { get; set; } = null!;
    public virtual string? bannerName { get; set; }
}

public class Inventory
{
    public virtual string itemId { get; set; } = null!;
    public virtual int quantity { get; set; }
}

public class OrderStatus
{
    public virtual int orderId { get; set; }
    public virtual int lineNumber { get; set; }
    public virtual DateTime timestamp { get; set; }
    public virtual string status { get; set; } = null!;

    public override bool Equals(object? obj) =>
        obj is OrderStatus other &&
        orderId == other.orderId &&
        lineNumber == other.lineNumber;

    public override int GetHashCode() => HashCode.Combine(orderId, lineNumber);
}
```
FILE: JPetStore.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2"
                   namespace="org.mybatis.jpetstore.domain"
                   default-lazy="false">
  <class name="Account" schema="{{schema}}" table="`account`">
    <id name="username" column="userid" type="AnsiString" length="80">
      <generator class="assigned"/>
    </id>
    <property name="email" column="email" type="AnsiString" length="80" not-null="true"/>
    <property name="firstName" column="firstname" type="AnsiString" length="80" not-null="true"/>
    <property name="lastName" column="lastname" type="AnsiString" length="80" not-null="true"/>
    <property name="status" column="status" type="AnsiString" length="2"/>
    <property name="address1" column="addr1" type="AnsiString" length="80" not-null="true"/>
    <property name="address2" column="addr2" type="AnsiString" length="40"/>
    <property name="city" column="city" type="AnsiString" length="80" not-null="true"/>
    <property name="state" column="state" type="AnsiString" length="80" not-null="true"/>
    <property name="zip" column="zip" type="AnsiString" length="20" not-null="true"/>
    <property name="country" column="country" type="AnsiString" length="20" not-null="true"/>
    <property name="phone" column="phone" type="AnsiString" length="80" not-null="true"/>
  </class>

  <class name="Signon" schema="{{schema}}" table="`signon`">
    <id name="username" column="username" type="AnsiString" length="25">
      <generator class="assigned"/>
    </id>
    <property name="password" column="`password`" type="AnsiString" length="25" not-null="true"/>
  </class>

  <class name="Profile" schema="{{schema}}" table="`profile`">
    <id name="username" column="userid" type="AnsiString" length="80">
      <generator class="assigned"/>
    </id>
    <property name="languagePreference" column="langpref" type="AnsiString" length="80" not-null="true"/>
    <property name="favouriteCategoryId" column="favcategory" type="AnsiString" length="30"/>
    <property name="listOption" column="mylistopt" type="Int32"/>
    <property name="bannerOption" column="banneropt" type="Int32"/>
  </class>

  <class name="BannerData" schema="{{schema}}" table="`bannerdata`">
    <id name="favouriteCategoryId" column="favcategory" type="AnsiString" length="80">
      <generator class="assigned"/>
    </id>
    <property name="bannerName" column="bannername" type="AnsiString" length="255"/>
  </class>

  <class name="Category" schema="{{schema}}" table="`category`" mutable="false">
    <id name="categoryId" column="catid" type="AnsiString" length="10">
      <generator class="assigned"/>
    </id>
    <property name="name" column="name" type="AnsiString" length="80"/>
    <property name="description" column="descn" type="AnsiString" length="255"/>
  </class>

  <class name="Product" schema="{{schema}}" table="`product`" mutable="false">
    <id name="productId" column="productid" type="AnsiString" length="10">
      <generator class="assigned"/>
    </id>
    <property name="categoryId" column="category" type="AnsiString" length="10" not-null="true"/>
    <property name="name" column="name" type="AnsiString" length="80"/>
    <property name="description" column="descn" type="AnsiString" length="255"/>
  </class>

  <class name="Supplier" schema="{{schema}}" table="`supplier`">
    <id name="supplierId" column="suppid" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="name" column="name" type="AnsiString" length="80"/>
    <property name="status" column="status" type="AnsiString" length="2" not-null="true"/>
    <property name="address1" column="addr1" type="AnsiString" length="80"/>
    <property name="address2" column="addr2" type="AnsiString" length="80"/>
    <property name="city" column="city" type="AnsiString" length="80"/>
    <property name="state" column="state" type="AnsiString" length="80"/>
    <property name="zip" column="zip" type="AnsiString" length="5"/>
    <property name="phone" column="phone" type="AnsiString" length="80"/>
  </class>

  <class name="Item" schema="{{schema}}" table="`item`" mutable="false">
    <id name="itemId" column="itemid" type="AnsiString" length="10">
      <generator class="assigned"/>
    </id>
    <property name="listPrice" column="listprice" type="Decimal" precision="10" scale="2"/>
    <property name="unitCost" column="unitcost" type="Decimal" precision="10" scale="2"/>
    <property name="supplierId" formula="coalesce(supplier, 0)" type="Int32"/>
    <property name="status" column="status" type="AnsiString" length="2"/>
    <property name="attribute1" column="attr1" type="AnsiString" length="80"/>
    <property name="attribute2" column="attr2" type="AnsiString" length="80"/>
    <property name="attribute3" column="attr3" type="AnsiString" length="80"/>
    <property name="attribute4" column="attr4" type="AnsiString" length="80"/>
    <property name="attribute5" column="attr5" type="AnsiString" length="80"/>
    <many-to-one name="product" class="Product" column="productid" not-null="true"/>
  </class>

  <class name="Inventory" schema="{{schema}}" table="`inventory`">
    <id name="itemId" column="itemid" type="AnsiString" length="10">
      <generator class="assigned"/>
    </id>
    <property name="quantity" column="qty" type="Int32" not-null="true"/>
  </class>

  <class name="LineItem" schema="{{schema}}" table="`lineitem`">
    <composite-id>
      <key-property name="orderId" column="orderid" type="Int32"/>
      <key-property name="lineNumber" column="linenum" type="Int32"/>
    </composite-id>
    <property name="itemId" column="itemid" type="AnsiString" length="10" not-null="true"/>
    <property name="quantity" column="quantity" type="Int32" not-null="true"/>
    <property name="unitPrice" column="unitprice" type="Decimal" precision="10" scale="2" not-null="true"/>
  </class>

  <class name="Order" schema="{{schema}}" table="`orders`">
    <id name="orderId" column="orderid" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="username" column="userid" type="AnsiString" length="80" not-null="true"/>
    <property name="orderDate" column="orderdate" type="Date" not-null="true"/>
    <property name="shipAddress1" column="shipaddr1" type="AnsiString" length="80" not-null="true"/>
    <property name="shipAddress2" column="shipaddr2" type="AnsiString" length="80"/>
    <property name="shipCity" column="shipcity" type="AnsiString" length="80" not-null="true"/>
    <property name="shipState" column="shipstate" type="AnsiString" length="80" not-null="true"/>
    <property name="shipZip" column="shipzip" type="AnsiString" length="20" not-null="true"/>
    <property name="shipCountry" column="shipcountry" type="AnsiString" length="20" not-null="true"/>
    <property name="billAddress1" column="billaddr1" type="AnsiString" length="80" not-null="true"/>
    <property name="billAddress2" column="billaddr2" type="AnsiString" length="80"/>
    <property name="billCity" column="billcity" type="AnsiString" length="80" not-null="true"/>
    <property name="billState" column="billstate" type="AnsiString" length="80" not-null="true"/>
    <property name="billZip" column="billzip" type="AnsiString" length="20" not-null="true"/>
    <property name="billCountry" column="billcountry" type="AnsiString" length="20" not-null="true"/>
    <property name="courier" column="courier" type="AnsiString" length="80" not-null="true"/>
    <property name="totalPrice" column="totalprice" type="Decimal" precision="10" scale="2" not-null="true"/>
    <property name="billToFirstName" column="billtofirstname" type="AnsiString" length="80" not-null="true"/>
    <property name="billToLastName" column="billtolastname" type="AnsiString" length="80" not-null="true"/>
    <property name="shipToFirstName" column="shiptofirstname" type="AnsiString" length="80" not-null="true"/>
    <property name="shipToLastName" column="shiptolastname" type="AnsiString" length="80" not-null="true"/>
    <property name="creditCard" column="creditcard" type="AnsiString" length="80" not-null="true"/>
    <property name="expiryDate" column="exprdate" type="AnsiString" length="7" not-null="true"/>
    <property name="cardType" column="cardtype" type="AnsiString" length="80" not-null="true"/>
    <property name="locale" column="locale" type="AnsiString" length="80" not-null="true"/>
  </class>

  <class name="OrderStatus" schema="{{schema}}" table="`orderstatus`">
    <composite-id>
      <key-property name="orderId" column="orderid" type="Int32"/>
      <key-property name="lineNumber" column="linenum" type="Int32"/>
    </composite-id>
    <property name="timestamp" column="`timestamp`" type="Date" not-null="true"/>
    <property name="status" column="status" type="AnsiString" length="2" not-null="true"/>
  </class>

  <class name="Sequence" schema="{{schema}}" table="`sequence`">
    <id name="name" column="name" type="AnsiString" length="30">
      <generator class="assigned"/>
    </id>
    <property name="nextId" column="nextid" type="Int32" not-null="true"/>
  </class>
</hibernate-mapping>
```
FILE: GetAccountByUsername.cs | CSharpQuery
```cs
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static partial class AccountMapper
{
    public static IQuery GetAccountByUsername(ISession session, string username)
    {
        const string sql = """
            SELECT s.username AS [username],
                   a.email AS [email],
                   a.firstname AS [firstName],
                   a.lastname AS [lastName],
                   a.status AS [status],
                   a.addr1 AS [address1],
                   a.addr2 AS [address2],
                   a.city AS [city],
                   a.state AS [state],
                   a.zip AS [zip],
                   a.country AS [country],
                   a.phone AS [phone],
                   p.langpref AS [languagePreference],
                   p.favcategory AS [favouriteCategoryId],
                   CAST(COALESCE(p.mylistopt, 0) AS bit) AS [listOption],
                   CAST(COALESCE(p.banneropt, 0) AS bit) AS [bannerOption],
                   b.bannername AS [bannerName]
            FROM [{{schema}}].[account] a
            INNER JOIN [{{schema}}].[signon] s ON s.username = a.userid
            INNER JOIN [{{schema}}].[profile] p ON p.userid = a.userid
            INNER JOIN [{{schema}}].[bannerdata] b ON b.favcategory = p.favcategory
            WHERE a.userid = :username
            """;

        return session.CreateSQLQuery(sql)
            .SetParameter("username", username, NHibernateUtil.String)
            .SetResultTransformer(Transformers.AliasToBean<Account>());
    }
}
```
FILE: GetAccountByUsername.sql | SqlQuery
```sql
SELECT s.username AS [username],
       a.email AS [email],
       a.firstname AS [firstName],
       a.lastname AS [lastName],
       a.status AS [status],
       a.addr1 AS [address1],
       a.addr2 AS [address2],
       a.city AS [city],
       a.state AS [state],
       a.zip AS [zip],
       a.country AS [country],
       a.phone AS [phone],
       p.langpref AS [languagePreference],
       p.favcategory AS [favouriteCategoryId],
       CAST(COALESCE(p.mylistopt, 0) AS bit) AS [listOption],
       CAST(COALESCE(p.banneropt, 0) AS bit) AS [bannerOption],
       b.bannername AS [bannerName]
FROM [{{schema}}].[account] a
INNER JOIN [{{schema}}].[signon] s ON s.username = a.userid
INNER JOIN [{{schema}}].[profile] p ON p.userid = a.userid
INNER JOIN [{{schema}}].[bannerdata] b ON b.favcategory = p.favcategory
WHERE a.userid = :username
```
FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery
```cs
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static partial class AccountMapper
{
    public static IQuery GetAccountByUsernameAndPassword(
        ISession session, string username, string password)
    {
        const string sql = """
            SELECT s.username AS [username],
                   a.email AS [email],
                   a.firstname AS [firstName],
                   a.lastname AS [lastName],
                   a.status AS [status],
                   a.addr1 AS [address1],
                   a.addr2 AS [address2],
                   a.city AS [city],
                   a.state AS [state],
                   a.zip AS [zip],
                   a.country AS [country],
                   a.phone AS [phone],
                   p.langpref AS [languagePreference],
                   p.favcategory AS [favouriteCategoryId],
                   CAST(COALESCE(p.mylistopt, 0) AS bit) AS [listOption],
                   CAST(COALESCE(p.banneropt, 0) AS bit) AS [bannerOption],
                   b.bannername AS [bannerName]
            FROM [{{schema}}].[account] a
            INNER JOIN [{{schema}}].[signon] s ON s.username = a.userid
            INNER JOIN [{{schema}}].[profile] p ON p.userid = a.userid
            INNER JOIN [{{schema}}].[bannerdata] b ON b.favcategory = p.favcategory
            WHERE a.userid = :username
              AND s.[password] = :password
            """;

        return session.CreateSQLQuery(sql)
            .SetParameter("username", username, NHibernateUtil.String)
            .SetParameter("password", password, NHibernateUtil.String)
            .SetResultTransformer(Transformers.AliasToBean<Account>());
    }
}
```
FILE: GetAccountByUsernameAndPassword.sql | SqlQuery
```sql
SELECT s.username AS [username],
       a.email AS [email],
       a.firstname AS [firstName],
       a.lastname AS [lastName],
       a.status AS [status],
       a.addr1 AS [address1],
       a.addr2 AS [address2],
       a.city AS [city],
       a.state AS [state],
       a.zip AS [zip],
       a.country AS [country],
       a.phone AS [phone],
       p.langpref AS [languagePreference],
       p.favcategory AS [favouriteCategoryId],
       CAST(COALESCE(p.mylistopt, 0) AS bit) AS [listOption],
       CAST(COALESCE(p.banneropt, 0) AS bit) AS [bannerOption],
       b.bannername AS [bannerName]
FROM [{{schema}}].[account] a
INNER JOIN [{{schema}}].[signon] s ON s.username = a.userid
INNER JOIN [{{schema}}].[profile] p ON p.userid = a.userid
INNER JOIN [{{schema}}].[bannerdata] b ON b.favcategory = p.favcategory
WHERE a.userid = :username
  AND s.[password] = :password
```
FILE: GetCategory.cs | CSharpQuery
```cs
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static partial class CategoryMapper
{
    public static IQuery GetCategory(ISession session, string categoryId)
    {
        const string hql = "from Category c where c.categoryId = :categoryId";
        return session.CreateQuery(hql)
            .SetParameter("categoryId", categoryId, NHibernateUtil.String);
    }
}
```
FILE: GetCategory.hql | HqlQuery
```hql
from Category c where c.categoryId = :categoryId
```
FILE: GetCategoryList.cs | CSharpQuery
```cs
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static partial class CategoryMapper
{
    public static IQuery GetCategoryList(ISession session)
    {
        const string hql = "from Category c";
        return session.CreateQuery(hql);
    }
}
```
FILE: GetCategoryList.hql | HqlQuery
```hql
from Category c
```
FILE: GetItemListByProduct.cs | CSharpQuery
```cs
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static partial class ItemMapper
{
    public static IQuery GetItemListByProduct(ISession session, string productId)
    {
        const string hql = """
            select i
            from Item i
            inner join fetch i.product p
            where i.product.productId = :productId
            """;

        return session.CreateQuery(hql)
            .SetParameter("productId", productId, NHibernateUtil.String);
    }
}
```
FILE: GetItemListByProduct.hql | HqlQuery
```hql
select i
from Item i
inner join fetch i.product p
where i.product.productId = :productId
```
FILE: GetItem.cs | CSharpQuery
```cs
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static partial class ItemMapper
{
    public static IQuery GetItem(ISession session, string itemId)
    {
        const string sql = """
            SELECT i.itemid AS [itemId],
                   i.listprice AS [listPrice],
                   i.unitcost AS [unitCost],
                   COALESCE(i.supplier, 0) AS [supplierId],
                   i.status AS [status],
                   i.attr1 AS [attribute1],
                   i.attr2 AS [attribute2],
                   i.attr3 AS [attribute3],
                   i.attr4 AS [attribute4],
                   i.attr5 AS [attribute5],
                   v.qty AS [quantity],
                   i.productid AS [productId],
                   p.name AS [productName],
                   p.descn AS [productDescription],
                   p.category AS [productCategoryId]
            FROM [{{schema}}].[item] i
            INNER JOIN [{{schema}}].[inventory] v ON v.itemid = i.itemid
            INNER JOIN [{{schema}}].[product] p ON p.productid = i.productid
            WHERE i.itemid = :itemId
            """;

        return session.CreateSQLQuery(sql)
            .SetParameter("itemId", itemId, NHibernateUtil.String)
            .SetResultTransformer(new ItemTransformer());
    }

    private sealed class ItemTransformer : IResultTransformer
    {
        public object TransformTuple(object[] tuple, string[] aliases)
        {
            return new Item
            {
                itemId = (string)tuple[0],
                listPrice = (decimal?)tuple[1],
                unitCost = (decimal?)tuple[2],
                supplierId = (int)tuple[3],
                status = (string?)tuple[4],
                attribute1 = (string?)tuple[5],
                attribute2 = (string?)tuple[6],
                attribute3 = (string?)tuple[7],
                attribute4 = (string?)tuple[8],
                attribute5 = (string?)tuple[9],
                quantity = (int)tuple[10],
                product = new Product
                {
                    productId = (string)tuple[11],
                    name = (string?)tuple[12],
                    description = (string?)tuple[13],
                    categoryId = (string)tuple[14]
                }
            };
        }

        public System.Collections.IList TransformList(System.Collections.IList collection) =>
            collection;

        public override bool Equals(object? obj) => obj is ItemTransformer;
        public override int GetHashCode() => typeof(ItemTransformer).GetHashCode();
    }
}
```
FILE: GetItem.sql | SqlQuery
```sql
SELECT i.itemid AS [itemId],
       i.listprice AS [listPrice],
       i.unitcost AS [unitCost],
       COALESCE(i.supplier, 0) AS [supplierId],
       i.status AS [status],
       i.attr1 AS [attribute1],
       i.attr2 AS [attribute2],
       i.attr3 AS [attribute3],
       i.attr4 AS [attribute4],
       i.attr5 AS [attribute5],
       v.qty AS [quantity],
       i.productid AS [productId],
       p.name AS [productName],
       p.descn AS [productDescription],
       p.category AS [productCategoryId]
FROM [{{schema}}].[item] i
INNER JOIN [{{schema}}].[inventory] v ON v.itemid = i.itemid
INNER JOIN [{{schema}}].[product] p ON p.productid = i.productid
WHERE i.itemid = :itemId
```
FILE: GetInventoryQuantity.cs | CSharpLinqQuery
```cs
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static partial class ItemMapper
{
    public sealed class InventoryQuantity
    {
        public int value { get; set; }
    }

    public static IQueryable<InventoryQuantity> GetInventoryQuantity(
        ISession session, string itemId)
    {
        return session.Query<Inventory>()
            .Where(i => i.itemId == itemId)
            .Select(i => new InventoryQuantity { value = i.quantity });
    }
}
```
FILE: GetLineItemsByOrderId.cs | CSharpQuery
```cs
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class LineItemMapper
{
    public static IQuery GetLineItemsByOrderId(ISession session, int orderId)
    {
        const string hql = "from LineItem l where l.orderId = :orderId";
        return session.CreateQuery(hql)
            .SetParameter("orderId", orderId, NHibernateUtil.Int32);
    }
}
```
FILE: GetLineItemsByOrderId.hql | HqlQuery
```hql
from LineItem l where l.orderId = :orderId
```
FILE: GetOrder.cs | CSharpQuery
```cs
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static partial class OrderMapper
{
    public static IQuery GetOrder(ISession session, int orderId)
    {
        const string sql = """
            SELECT o.billaddr1 AS [billAddress1],
                   o.billaddr2 AS [billAddress2],
                   o.billcity AS [billCity],
                   o.billcountry AS [billCountry],
                   o.billstate AS [billState],
                   o.billtofirstname AS [billToFirstName],
                   o.billtolastname AS [billToLastName],
                   o.billzip AS [billZip],
                   o.shipaddr1 AS [shipAddress1],
                   o.shipaddr2 AS [shipAddress2],
                   o.shipcity AS [shipCity],
                   o.shipcountry AS [shipCountry],
                   o.shipstate AS [shipState],
                   o.shiptofirstname AS [shipToFirstName],
                   o.shiptolastname AS [shipToLastName],
                   o.shipzip AS [shipZip],
                   o.cardtype AS [cardType],
                   o.courier AS [courier],
                   o.creditcard AS [creditCard],
                   o.exprdate AS [expiryDate],
                   o.locale AS [locale],
                   o.orderdate AS [orderDate],
                   o.orderid AS [orderId],
                   o.totalprice AS [totalPrice],
                   o.userid AS [username],
                   s.status AS [status]
            FROM [{{schema}}].[orders] o
            INNER JOIN [{{schema}}].[orderstatus] s ON s.orderid = o.orderid
            WHERE o.orderid = :orderId
            """;

        return session.CreateSQLQuery(sql)
            .SetParameter("orderId", orderId, NHibernateUtil.Int32)
            .SetResultTransformer(Transformers.AliasToBean<Order>());
    }
}
```
FILE: GetOrder.sql | SqlQuery
```sql
SELECT o.billaddr1 AS [billAddress1],
       o.billaddr2 AS [billAddress2],
       o.billcity AS [billCity],
       o.billcountry AS [billCountry],
       o.billstate AS [billState],
       o.billtofirstname AS [billToFirstName],
       o.billtolastname AS [billToLastName],
       o.billzip AS [billZip],
       o.shipaddr1 AS [shipAddress1],
       o.shipaddr2 AS [shipAddress2],
       o.shipcity AS [shipCity],
       o.shipcountry AS [shipCountry],
       o.shipstate AS [shipState],
       o.shiptofirstname AS [shipToFirstName],
       o.shiptolastname AS [shipToLastName],
       o.shipzip AS [shipZip],
       o.cardtype AS [cardType],
       o.courier AS [courier],
       o.creditcard AS [creditCard],
       o.exprdate AS [expiryDate],
       o.locale AS [locale],
       o.orderdate AS [orderDate],
       o.orderid AS [orderId],
       o.totalprice AS [totalPrice],
       o.userid AS [username],
       s.status AS [status]
FROM [{{schema}}].[orders] o
INNER JOIN [{{schema}}].[orderstatus] s ON s.orderid = o.orderid
WHERE o.orderid = :orderId
```
FILE: GetOrdersByUsername.cs | CSharpQuery
```cs
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static partial class OrderMapper
{
    public static IQuery GetOrdersByUsername(ISession session, string username)
    {
        const string sql = """
            SELECT o.billaddr1 AS [billAddress1],
                   o.billaddr2 AS [billAddress2],
                   o.billcity AS [billCity],
                   o.billcountry AS [billCountry],
                   o.billstate AS [billState],
                   o.billtofirstname AS [billToFirstName],
                   o.billtolastname AS [billToLastName],
                   o.billzip AS [billZip],
                   o.shipaddr1 AS [shipAddress1],
                   o.shipaddr2 AS [shipAddress2],
                   o.shipcity AS [shipCity],
                   o.shipcountry AS [shipCountry],
                   o.shipstate AS [shipState],
                   o.shiptofirstname AS [shipToFirstName],
                   o.shiptolastname AS [shipToLastName],
                   o.shipzip AS [shipZip],
                   o.cardtype AS [cardType],
                   o.courier AS [courier],
                   o.creditcard AS [creditCard],
                   o.exprdate AS [expiryDate],
                   o.locale AS [locale],
                   o.orderdate AS [orderDate],
                   o.orderid AS [orderId],
                   o.totalprice AS [totalPrice],
                   o.userid AS [username],
                   s.status AS [status]
            FROM [{{schema}}].[orders] o
            INNER JOIN [{{schema}}].[orderstatus] s ON s.orderid = o.orderid
            WHERE o.userid = :username
            ORDER BY o.orderdate
            """;

        return session.CreateSQLQuery(sql)
            .SetParameter("username", username, NHibernateUtil.String)
            .SetResultTransformer(Transformers.AliasToBean<Order>());
    }
}
```
FILE: GetOrdersByUsername.sql | SqlQuery
```sql
SELECT o.billaddr1 AS [billAddress1],
       o.billaddr2 AS [billAddress2],
       o.billcity AS [billCity],
       o.billcountry AS [billCountry],
       o.billstate AS [billState],
       o.billtofirstname AS [billToFirstName],
       o.billtolastname AS [billToLastName],
       o.billzip AS [billZip],
       o.shipaddr1 AS [shipAddress1],
       o.shipaddr2 AS [shipAddress2],
       o.shipcity AS [shipCity],
       o.shipcountry AS [shipCountry],
       o.shipstate AS [shipState],
       o.shiptofirstname AS [shipToFirstName],
       o.shiptolastname AS [shipToLastName],
       o.shipzip AS [shipZip],
       o.cardtype AS [cardType],
       o.courier AS [courier],
       o.creditcard AS [creditCard],
       o.exprdate AS [expiryDate],
       o.locale AS [locale],
       o.orderdate AS [orderDate],
       o.orderid AS [orderId],
       o.totalprice AS [totalPrice],
       o.userid AS [username],
       s.status AS [status]
FROM [{{schema}}].[orders] o
INNER JOIN [{{schema}}].[orderstatus] s ON s.orderid = o.orderid
WHERE o.userid = :username
ORDER BY o.orderdate
```
FILE: GetProduct.cs | CSharpQuery
```cs
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static partial class ProductMapper
{
    public static IQuery GetProduct(ISession session, string productId)
    {
        const string hql = "from Product p where p.productId = :productId";
        return session.CreateQuery(hql)
            .SetParameter("productId", productId, NHibernateUtil.String);
    }
}
```
FILE: GetProduct.hql | HqlQuery
```hql
from Product p where p.productId = :productId
```
FILE: GetProductListByCategory.cs | CSharpQuery
```cs
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static partial class ProductMapper
{
    public static IQuery GetProductListByCategory(ISession session, string categoryId)
    {
        const string hql = "from Product p where p.categoryId = :categoryId";
        return session.CreateQuery(hql)
            .SetParameter("categoryId", categoryId, NHibernateUtil.String);
    }
}
```
FILE: GetProductListByCategory.hql | HqlQuery
```hql
from Product p where p.categoryId = :categoryId
```
FILE: SearchProductList.cs | CSharpQuery
```cs
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static partial class ProductMapper
{
    public static IQuery SearchProductList(ISession session, string keywords)
    {
        const string hql = "from Product p where lower(p.name) like :keywords";
        return session.CreateQuery(hql)
            .SetParameter("keywords", keywords, NHibernateUtil.String);
    }
}
```
FILE: SearchProductList.hql | HqlQuery
```hql
from Product p where lower(p.name) like :keywords
```
FILE: GetSequence.cs | CSharpQuery
```cs
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class SequenceMapper
{
    public static IQuery GetSequence(ISession session, Sequence sequence)
    {
        const string hql = "from Sequence s where s.name = :name";
        return session.CreateQuery(hql)
            .SetParameter("name", sequence.name, NHibernateUtil.String);
    }
}
```
FILE: GetSequence.hql | HqlQuery
```hql
from Sequence s where s.name = :name
```
REPORT:
```json
{
  "model": "GPT-6 (Codex, exact build unavailable)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied Codex developer instructions, a tool and skill catalog, sandbox permissions, approved command prefixes, and workspace metadata for [redacted]. I ignored these as sources for the translation."
  ],
  "assumptions": [
    "The supplied DDL and caller field names govern where the Java and XML names disagree. The literal MyBatis SQL references tables and columns absent from the DDL, so it cannot produce reference rows there as written. I inferred the corresponding physical names from the supplied schema.",
    "The caller's spellings govern renamed queries and properties, including LineItem, listPrice, unitCost, attribute1 through attribute5, and the billing and shipping fields. I retained the Java domain namespace and used partial mapper classes to provide one file per query.",
    "I included GetSequence because SequenceMapper.xml defines a select. I used the Java Sequence argument and bound its name property. The Java write declarations have no corresponding SQL statements or caller signatures, so I translated only the supplied selects.",
    "I assumed the caller resolves unqualified mapped class names in its own assembly using the mapping namespace as described.",
    "The account and order native queries materialize independent entity instances through result transformers. This preserves the spelling of signon.username and produces a separate Order for every matching orderstatus row, including multiple statuses for one order. These instances and the native GetItem result are detached.",
    "GetOrdersByUsername sorts solely by orderdate as in the source. SQL Server can return tied dates in any relative order.",
    "I treated null integer options as false, nonzero options as true, and a null supplier as zero to match Java primitive defaults. SQL date values map to DateTime at midnight. SearchProductList passes the supplied LIKE pattern through unchanged.",
    "The product-list item query fetches the associated Product and leaves quantity at zero. GetItem uses the item table's product identifier for the nested Product. The list query uses the joined product table's identifier, whose case or trailing spaces could differ under the supplied collation.",
    "Cart and CartItem were referenced without definitions. I supplied minimal in-memory classes for the constructors and order initialization code. Java serialization identifiers and MyBatis cache directives have no role in the requested reads.",
    "I did not compile or execute the translation, inspect files, open links, or use tools. Mapping loading and row equivalence remain unverified."
  ]
}
```