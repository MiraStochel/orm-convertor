FILE: Account.cs | CSharpEntity
```csharp
namespace Org.Mybatis.Jpetstore.Domain;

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
namespace Org.Mybatis.Jpetstore.Domain;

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
namespace Org.Mybatis.Jpetstore.Domain;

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
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
namespace Org.Mybatis.Jpetstore.Domain;

public class LineItem
{
    public virtual int orderId { get; set; }
    public virtual int lineNumber { get; set; }
    public virtual int quantity { get; set; }
    public virtual string? itemId { get; set; }
    public virtual decimal unitPrice { get; set; }
    public virtual Item? item { get; set; }
    public virtual decimal? total => item?.listPrice * quantity;

    public override bool Equals(object? obj) =>
        obj is LineItem other && orderId == other.orderId && lineNumber == other.lineNumber;

    public override int GetHashCode() => HashCode.Combine(orderId, lineNumber);
}
```

FILE: Order.cs | CSharpEntity
```csharp
using System.Globalization;

namespace Org.Mybatis.Jpetstore.Domain;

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

    public virtual string formattedOrderDate =>
        orderDate.ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture);
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace Org.Mybatis.Jpetstore.Domain;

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
}
```

FILE: Sequence.cs | CSharpEntity
```csharp
namespace Org.Mybatis.Jpetstore.Domain;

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

FILE: Domain.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Org.Mybatis.Jpetstore.Domain.Account" table="ACCOUNT" schema="{{schema}}">
    <id name="username" column="userid" type="string">
      <generator class="assigned" />
    </id>
    <property name="email" column="email" type="string" />
    <property name="firstName" column="firstname" type="string" />
    <property name="lastName" column="lastname" type="string" />
    <property name="status" column="status" type="string" />
    <property name="address1" column="addr1" type="string" />
    <property name="address2" column="addr2" type="string" />
    <property name="city" column="city" type="string" />
    <property name="state" column="state" type="string" />
    <property name="zip" column="zip" type="string" />
    <property name="country" column="country" type="string" />
    <property name="phone" column="phone" type="string" />
  </class>

  <class name="Org.Mybatis.Jpetstore.Domain.Category" table="CATEGORY" schema="{{schema}}">
    <id name="categoryId" column="catid" type="string">
      <generator class="assigned" />
    </id>
    <property name="name" column="name" type="string" />
    <property name="description" column="descn" type="string" />
  </class>

  <class name="Org.Mybatis.Jpetstore.Domain.Product" table="PRODUCT" schema="{{schema}}">
    <id name="productId" column="productid" type="string">
      <generator class="assigned" />
    </id>
    <property name="categoryId" column="category" type="string" />
    <property name="name" column="name" type="string" />
    <property name="description" column="descn" type="string" />
  </class>

  <class name="Org.Mybatis.Jpetstore.Domain.Item" table="ITEM" schema="{{schema}}">
    <id name="itemId" column="itemid" type="string">
      <generator class="assigned" />
    </id>
    <property name="listPrice" column="listprice" type="decimal" precision="10" scale="2" />
    <property name="unitCost" column="unitcost" type="decimal" precision="10" scale="2" />
    <property name="supplierId" type="int" formula="ISNULL(supplier, 0)" />
    <property name="status" column="status" type="string" />
    <property name="attribute1" column="attr1" type="string" />
    <property name="attribute2" column="attr2" type="string" />
    <property name="attribute3" column="attr3" type="string" />
    <property name="attribute4" column="attr4" type="string" />
    <property name="attribute5" column="attr5" type="string" />
    <many-to-one name="product" class="Org.Mybatis.Jpetstore.Domain.Product" column="productid" />
  </class>

  <class name="Org.Mybatis.Jpetstore.Domain.LineItem" table="LINEITEM" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="orderId" column="orderid" type="int" />
      <key-property name="lineNumber" column="linenum" type="int" />
    </composite-id>
    <property name="quantity" column="quantity" type="int" />
    <property name="itemId" column="itemid" type="string" />
    <property name="unitPrice" column="unitprice" type="decimal" precision="10" scale="2" />
  </class>

  <class name="Org.Mybatis.Jpetstore.Domain.Order" table="ORDERS" schema="{{schema}}">
    <id name="orderId" column="orderid" type="int">
      <generator class="assigned" />
    </id>
    <property name="username" column="userid" type="string" />
    <property name="orderDate" column="orderdate" type="DateTime" />
    <property name="shipAddress1" column="shipaddr1" type="string" />
    <property name="shipAddress2" column="shipaddr2" type="string" />
    <property name="shipCity" column="shipcity" type="string" />
    <property name="shipState" column="shipstate" type="string" />
    <property name="shipZip" column="shipzip" type="string" />
    <property name="shipCountry" column="shipcountry" type="string" />
    <property name="billAddress1" column="billaddr1" type="string" />
    <property name="billAddress2" column="billaddr2" type="string" />
    <property name="billCity" column="billcity" type="string" />
    <property name="billState" column="billstate" type="string" />
    <property name="billZip" column="billzip" type="string" />
    <property name="billCountry" column="billcountry" type="string" />
    <property name="courier" column="courier" type="string" />
    <property name="totalPrice" column="totalprice" type="decimal" precision="10" scale="2" />
    <property name="billToFirstName" column="billtofirstname" type="string" />
    <property name="billToLastName" column="billtolastname" type="string" />
    <property name="shipToFirstName" column="shiptofirstname" type="string" />
    <property name="shipToLastName" column="shiptolastname" type="string" />
    <property name="creditCard" column="creditcard" type="string" />
    <property name="expiryDate" column="exprdate" type="string" />
    <property name="cardType" column="cardtype" type="string" />
    <property name="locale" column="locale" type="string" />
  </class>

  <class name="Org.Mybatis.Jpetstore.Domain.Sequence" table="SEQUENCE" schema="{{schema}}">
    <id name="name" column="name" type="string">
      <generator class="assigned" />
    </id>
    <property name="nextId" column="nextid" type="int" />
  </class>

</hibernate-mapping>
```

FILE: GetAccountByUsername.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetAccountByUsernameQuery
{
    public static IQuery GetAccountByUsername(ISession session, string username)
    {
        return session.CreateSQLQuery("""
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
                CAST(ISNULL(PROFILE.MYLISTOPT, 0) AS bit) AS listOption,
                CAST(ISNULL(PROFILE.BANNEROPT, 0) AS bit) AS bannerOption,
                BANNERDATA.BANNERNAME AS bannerName
            FROM [{{schema}}].[ACCOUNT]
            INNER JOIN [{{schema}}].[SIGNON] ON SIGNON.USERNAME = ACCOUNT.USERID
            INNER JOIN [{{schema}}].[PROFILE] ON PROFILE.USERID = ACCOUNT.USERID
            INNER JOIN [{{schema}}].[BANNERDATA] ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
            WHERE ACCOUNT.USERID = :username
            """)
            .SetString("username", username)
            .SetResultTransformer(Transformers.AliasToBean(typeof(Account)));
    }
}
```

FILE: GetAccountByUsername.sql | SqlQuery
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
    CAST(ISNULL(PROFILE.MYLISTOPT, 0) AS bit) AS listOption,
    CAST(ISNULL(PROFILE.BANNEROPT, 0) AS bit) AS bannerOption,
    BANNERDATA.BANNERNAME AS bannerName
FROM [{{schema}}].[ACCOUNT]
INNER JOIN [{{schema}}].[SIGNON] ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN [{{schema}}].[PROFILE] ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN [{{schema}}].[BANNERDATA] ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = :username
```

FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static IQuery GetAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        return session.CreateSQLQuery("""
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
                CAST(ISNULL(PROFILE.MYLISTOPT, 0) AS bit) AS listOption,
                CAST(ISNULL(PROFILE.BANNEROPT, 0) AS bit) AS bannerOption,
                BANNERDATA.BANNERNAME AS bannerName
            FROM [{{schema}}].[ACCOUNT]
            INNER JOIN [{{schema}}].[SIGNON] ON SIGNON.USERNAME = ACCOUNT.USERID
            INNER JOIN [{{schema}}].[PROFILE] ON PROFILE.USERID = ACCOUNT.USERID
            INNER JOIN [{{schema}}].[BANNERDATA] ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
            WHERE ACCOUNT.USERID = :username
              AND SIGNON.PASSWORD = :password
            """)
            .SetString("username", username)
            .SetString("password", password)
            .SetResultTransformer(Transformers.AliasToBean(typeof(Account)));
    }
}
```

FILE: GetAccountByUsernameAndPassword.sql | SqlQuery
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
    CAST(ISNULL(PROFILE.MYLISTOPT, 0) AS bit) AS listOption,
    CAST(ISNULL(PROFILE.BANNEROPT, 0) AS bit) AS bannerOption,
    BANNERDATA.BANNERNAME AS bannerName
FROM [{{schema}}].[ACCOUNT]
INNER JOIN [{{schema}}].[SIGNON] ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN [{{schema}}].[PROFILE] ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN [{{schema}}].[BANNERDATA] ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = :username
  AND SIGNON.PASSWORD = :password
```

FILE: GetCategory.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetCategoryQuery
{
    public static IQuery GetCategory(ISession session, string categoryId)
    {
        return session.CreateSQLQuery("""
            SELECT
                CATEGORY.CATID AS categoryId,
                CATEGORY.NAME AS name,
                CATEGORY.DESCN AS description
            FROM [{{schema}}].[CATEGORY]
            WHERE CATEGORY.CATID = :categoryId
            """)
            .SetString("categoryId", categoryId)
            .SetResultTransformer(Transformers.AliasToBean(typeof(Category)));
    }
}
```

FILE: GetCategory.sql | SqlQuery
```sql
SELECT
    CATEGORY.CATID AS categoryId,
    CATEGORY.NAME AS name,
    CATEGORY.DESCN AS description
FROM [{{schema}}].[CATEGORY]
WHERE CATEGORY.CATID = :categoryId
```

FILE: GetCategoryList.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetCategoryListQuery
{
    public static IQuery GetCategoryList(ISession session)
    {
        return session.CreateSQLQuery("""
            SELECT
                CATEGORY.CATID AS categoryId,
                CATEGORY.NAME AS name,
                CATEGORY.DESCN AS description
            FROM [{{schema}}].[CATEGORY]
            """)
            .SetResultTransformer(Transformers.AliasToBean(typeof(Category)));
    }
}
```

FILE: GetCategoryList.sql | SqlQuery
```sql
SELECT
    CATEGORY.CATID AS categoryId,
    CATEGORY.NAME AS name,
    CATEGORY.DESCN AS description
FROM [{{schema}}].[CATEGORY]
```

FILE: GetItemListByProduct.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetItemListByProductQuery
{
    public static IQuery GetItemListByProduct(ISession session, string productId)
    {
        return session.CreateSQLQuery("""
            SELECT
                I.ITEMID AS itemId,
                I.LISTPRICE AS listPrice,
                I.UNITCOST AS unitCost,
                ISNULL(I.SUPPLIER, 0) AS supplierId,
                I.STATUS AS status,
                I.ATTR1 AS attribute1,
                I.ATTR2 AS attribute2,
                I.ATTR3 AS attribute3,
                I.ATTR4 AS attribute4,
                I.ATTR5 AS attribute5
            FROM [{{schema}}].[ITEM] AS I
            INNER JOIN [{{schema}}].[PRODUCT] AS P ON P.PRODUCTID = I.PRODUCTID
            WHERE I.PRODUCTID = :productId
            """)
            .SetString("productId", productId)
            .SetResultTransformer(Transformers.AliasToBean(typeof(Item)));
    }
}
```

FILE: GetItemListByProduct.sql | SqlQuery
```sql
SELECT
    I.ITEMID AS itemId,
    I.LISTPRICE AS listPrice,
    I.UNITCOST AS unitCost,
    ISNULL(I.SUPPLIER, 0) AS supplierId,
    I.STATUS AS status,
    I.ATTR1 AS attribute1,
    I.ATTR2 AS attribute2,
    I.ATTR3 AS attribute3,
    I.ATTR4 AS attribute4,
    I.ATTR5 AS attribute5
FROM [{{schema}}].[ITEM] AS I
INNER JOIN [{{schema}}].[PRODUCT] AS P ON P.PRODUCTID = I.PRODUCTID
WHERE I.PRODUCTID = :productId
```

FILE: GetItem.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetItemQuery
{
    public static IQuery GetItem(ISession session, string itemId)
    {
        return session.CreateSQLQuery("""
            SELECT
                I.ITEMID AS itemId,
                I.LISTPRICE AS listPrice,
                I.UNITCOST AS unitCost,
                ISNULL(I.SUPPLIER, 0) AS supplierId,
                I.STATUS AS status,
                I.ATTR1 AS attribute1,
                I.ATTR2 AS attribute2,
                I.ATTR3 AS attribute3,
                I.ATTR4 AS attribute4,
                I.ATTR5 AS attribute5,
                V.QTY AS quantity
            FROM [{{schema}}].[ITEM] AS I
            INNER JOIN [{{schema}}].[INVENTORY] AS V ON I.ITEMID = V.ITEMID
            INNER JOIN [{{schema}}].[PRODUCT] AS P ON P.PRODUCTID = I.PRODUCTID
            WHERE I.ITEMID = :itemId
            """)
            .SetString("itemId", itemId)
            .SetResultTransformer(Transformers.AliasToBean(typeof(Item)));
    }
}
```

FILE: GetItem.sql | SqlQuery
```sql
SELECT
    I.ITEMID AS itemId,
    I.LISTPRICE AS listPrice,
    I.UNITCOST AS unitCost,
    ISNULL(I.SUPPLIER, 0) AS supplierId,
    I.STATUS AS status,
    I.ATTR1 AS attribute1,
    I.ATTR2 AS attribute2,
    I.ATTR3 AS attribute3,
    I.ATTR4 AS attribute4,
    I.ATTR5 AS attribute5,
    V.QTY AS quantity
FROM [{{schema}}].[ITEM] AS I
INNER JOIN [{{schema}}].[INVENTORY] AS V ON I.ITEMID = V.ITEMID
INNER JOIN [{{schema}}].[PRODUCT] AS P ON P.PRODUCTID = I.PRODUCTID
WHERE I.ITEMID = :itemId
```

FILE: GetInventoryQuantity.cs | CSharpQuery
```csharp
using NHibernate;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetInventoryQuantityQuery
{
    public static IQuery GetInventoryQuantity(ISession session, string itemId)
    {
        return session.CreateSQLQuery("""
            SELECT INVENTORY.QTY AS value
            FROM [{{schema}}].[INVENTORY]
            WHERE INVENTORY.ITEMID = :itemId
            """)
            .SetString("itemId", itemId);
    }
}
```

FILE: GetInventoryQuantity.sql | SqlQuery
```sql
SELECT INVENTORY.QTY AS value
FROM [{{schema}}].[INVENTORY]
WHERE INVENTORY.ITEMID = :itemId
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetLineItemsByOrderIdQuery
{
    public static IQuery GetLineItemsByOrderId(ISession session, int orderId)
    {
        return session.CreateSQLQuery("""
            SELECT
                LINEITEM.ORDERID AS orderId,
                LINEITEM.LINENUM AS lineNumber,
                LINEITEM.ITEMID AS itemId,
                LINEITEM.QUANTITY AS quantity,
                LINEITEM.UNITPRICE AS unitPrice
            FROM [{{schema}}].[LINEITEM]
            WHERE LINEITEM.ORDERID = :orderId
            """)
            .SetInt32("orderId", orderId)
            .SetResultTransformer(Transformers.AliasToBean(typeof(LineItem)));
    }
}
```

FILE: GetLineItemsByOrderId.sql | SqlQuery
```sql
SELECT
    LINEITEM.ORDERID AS orderId,
    LINEITEM.LINENUM AS lineNumber,
    LINEITEM.ITEMID AS itemId,
    LINEITEM.QUANTITY AS quantity,
    LINEITEM.UNITPRICE AS unitPrice
FROM [{{schema}}].[LINEITEM]
WHERE LINEITEM.ORDERID = :orderId
```

FILE: GetOrder.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetOrderQuery
{
    public static IQuery GetOrder(ISession session, int orderId)
    {
        return session.CreateSQLQuery("""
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
            FROM [{{schema}}].[ORDERS]
            INNER JOIN [{{schema}}].[ORDERSTATUS] ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
            WHERE ORDERS.ORDERID = :orderId
            """)
            .SetInt32("orderId", orderId)
            .SetResultTransformer(Transformers.AliasToBean(typeof(Order)));
    }
}
```

FILE: GetOrder.sql | SqlQuery
```sql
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
FROM [{{schema}}].[ORDERS]
INNER JOIN [{{schema}}].[ORDERSTATUS] ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
WHERE ORDERS.ORDERID = :orderId
```

FILE: GetOrdersByUsername.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetOrdersByUsernameQuery
{
    public static IQuery GetOrdersByUsername(ISession session, string username)
    {
        return session.CreateSQLQuery("""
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
            FROM [{{schema}}].[ORDERS]
            INNER JOIN [{{schema}}].[ORDERSTATUS] ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
            WHERE ORDERS.USERID = :username
            ORDER BY ORDERS.ORDERDATE
            """)
            .SetString("username", username)
            .SetResultTransformer(Transformers.AliasToBean(typeof(Order)));
    }
}
```

FILE: GetOrdersByUsername.sql | SqlQuery
```sql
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
FROM [{{schema}}].[ORDERS]
INNER JOIN [{{schema}}].[ORDERSTATUS] ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
WHERE ORDERS.USERID = :username
ORDER BY ORDERS.ORDERDATE
```

FILE: GetProduct.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetProductQuery
{
    public static IQuery GetProduct(ISession session, string productId)
    {
        return session.CreateSQLQuery("""
            SELECT
                PRODUCT.PRODUCTID AS productId,
                PRODUCT.NAME AS name,
                PRODUCT.DESCN AS description,
                PRODUCT.CATEGORY AS categoryId
            FROM [{{schema}}].[PRODUCT]
            WHERE PRODUCT.PRODUCTID = :productId
            """)
            .SetString("productId", productId)
            .SetResultTransformer(Transformers.AliasToBean(typeof(Product)));
    }
}
```

FILE: GetProduct.sql | SqlQuery
```sql
SELECT
    PRODUCT.PRODUCTID AS productId,
    PRODUCT.NAME AS name,
    PRODUCT.DESCN AS description,
    PRODUCT.CATEGORY AS categoryId
FROM [{{schema}}].[PRODUCT]
WHERE PRODUCT.PRODUCTID = :productId
```

FILE: GetProductListByCategory.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetProductListByCategoryQuery
{
    public static IQuery GetProductListByCategory(ISession session, string categoryId)
    {
        return session.CreateSQLQuery("""
            SELECT
                PRODUCT.PRODUCTID AS productId,
                PRODUCT.NAME AS name,
                PRODUCT.DESCN AS description,
                PRODUCT.CATEGORY AS categoryId
            FROM [{{schema}}].[PRODUCT]
            WHERE PRODUCT.CATEGORY = :categoryId
            """)
            .SetString("categoryId", categoryId)
            .SetResultTransformer(Transformers.AliasToBean(typeof(Product)));
    }
}
```

FILE: GetProductListByCategory.sql | SqlQuery
```sql
SELECT
    PRODUCT.PRODUCTID AS productId,
    PRODUCT.NAME AS name,
    PRODUCT.DESCN AS description,
    PRODUCT.CATEGORY AS categoryId
FROM [{{schema}}].[PRODUCT]
WHERE PRODUCT.CATEGORY = :categoryId
```

FILE: SearchProductList.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Org.Mybatis.Jpetstore.Domain;

public static class SearchProductListQuery
{
    public static IQuery SearchProductList(ISession session, string keywords)
    {
        return session.CreateSQLQuery("""
            SELECT
                PRODUCT.PRODUCTID AS productId,
                PRODUCT.NAME AS name,
                PRODUCT.DESCN AS description,
                PRODUCT.CATEGORY AS categoryId
            FROM [{{schema}}].[PRODUCT]
            WHERE LOWER(PRODUCT.NAME) LIKE :keywords
            """)
            .SetString("keywords", keywords)
            .SetResultTransformer(Transformers.AliasToBean(typeof(Product)));
    }
}
```

FILE: SearchProductList.sql | SqlQuery
```sql
SELECT
    PRODUCT.PRODUCTID AS productId,
    PRODUCT.NAME AS name,
    PRODUCT.DESCN AS description,
    PRODUCT.CATEGORY AS categoryId
FROM [{{schema}}].[PRODUCT]
WHERE LOWER(PRODUCT.NAME) LIKE :keywords
```

FILE: GetSequence.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Org.Mybatis.Jpetstore.Domain;

public static class GetSequenceQuery
{
    public static IQuery GetSequence(ISession session, Sequence sequence)
    {
        return session.CreateSQLQuery("""
            SELECT
                SEQUENCE.NAME AS name,
                SEQUENCE.NEXTID AS nextId
            FROM [{{schema}}].[SEQUENCE]
            WHERE SEQUENCE.NAME = :name
            """)
            .SetString("name", sequence.name)
            .SetResultTransformer(Transformers.AliasToBean(typeof(Sequence)));
    }
}
```

FILE: GetSequence.sql | SqlQuery
```sql
SELECT
    SEQUENCE.NAME AS name,
    SEQUENCE.NEXTID AS nextId
FROM [{{schema}}].[SEQUENCE]
WHERE SEQUENCE.NAME = :name
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact model version is not stated in my own context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: the Java package org.mybatis.jpetstore.domain is written in C# form as Org.Mybatis.Jpetstore.Domain; the same namespace is used by entities, mapping class names, and query files.",
    "Class names and property/parameter names are kept as in the input (camelCase properties such as username, firstName, listOption); query method names use the spelling given in the task.",
    "All 13 queries named in the task are translated as native SQL (session.CreateSQLQuery), because they join several tables (ACCOUNT, SIGNON, PROFILE, BANNERDATA, ITEM, INVENTORY, PRODUCT, ORDERS, ORDERSTATUS) that cannot all be reached by one entity mapping in HQL. GetSequence from SequenceMapper.xml is translated too, although the task does not list it.",
    "Entity rows are materialized with Transformers.AliasToBean(typeof(...)); every SQL column carries an AS alias spelled exactly as the entity property, so each row is an instance of the entity read by its properties.",
    "Java primitive semantics are reproduced in SQL: nullable int columns read into int properties use ISNULL(column, 0) (MyBatis leaves primitives untouched on null, giving 0); the Java boolean properties listOption and bannerOption are CAST(ISNULL(column, 0) AS bit), as MyBatis reads a non-zero int as true.",
    "Java setters that trim values (Category.setCategoryId, Item.setItemId, Product.setProductId) are reproduced by trimming in the C# setters, so that AliasToBean, which calls the setters, yields the same values.",
    "GetInventoryQuantity returns no transformer: each row is an object array holding the single value column, as the task describes the projection.",
    "GetOrder and GetOrdersByUsername return one row per ORDERSTATUS row, as the original join does; GetOrdersByUsername keeps ORDER BY ORDERDATE, so row order is defined by the SQL.",
    "The SQL text is written twice for each query: once as a raw string literal inside the C# method and once in the matching .sql file. The .sql file is the same statement, with {{schema}} in every table reference.",
    "Table names are written in square brackets after the schema placeholder, and each table is referenced with its own name or an alias, so no reserved-word clash is expected in SQL Server.",
    "Mapping: one hbm.xml file for all seven entities, with class names fully qualified and no assembly attribute; the caller's build supplies the assembly. Each class maps its primary table: ACCOUNT, CATEGORY, PRODUCT, ITEM, LINEITEM, ORDERS, SEQUENCE.",
    "Item.supplierId is mapped with formula ISNULL(supplier, 0) because the column is nullable and the Java property is a primitive int. Item.product is a many-to-one to PRODUCT through productid.",
    "LineItem uses a composite identifier with mapped=true on orderId and lineNumber; LineItem overrides Equals and GetHashCode on these two keys, as NHibernate requires for such identifiers.",
    "Properties whose columns lie in other tables (Account.password, favouriteCategoryId, languagePreference, listOption, bannerOption, bannerName; Item.quantity; Order.status; LineItem.item) are declared as unmapped virtual properties. The queries fill them. They are not persisted or loaded by the mapping, because joined tables with a non-key link (PROFILE to BANNERDATA) cannot be expressed as secondary tables.",
    "Item.product and its nested fields (product.productId, product.name, product.description, product.categoryId) are not filled by any query in this translation; the task's field lists for the item queries do not include them.",
    "LineItem.total is a read-only computed property equal to item.listPrice times quantity, with null when the item or its price is null, matching the Java calculation.",
    "Order.formattedOrderDate is a read-only computed property with the pattern yyyy/MM/dd HH:mm:ss in the invariant culture; Order.initOrder, addLineItem, LineItem constructors taking a cart item, and the toString methods are business or display code and are not translated.",
    "Order.lineItems is an unmapped list initialized to an empty list, as in the Java class.",
    "Mapper-interface methods with no XML statement (insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, insertLineItem, insertOrder, insertOrderStatus, updateInventoryQuantity, updateSequence) are not translated, because no statement for them exists in the input and the task asks only for the listed queries.",
    "The MyBatis <cache/> elements are not translated, because the caller configures no second-level cache and no cache is part of the required behaviour.",
    "The Java parameter of getSequence is a Sequence object, and the query reads its name property; the C# method keeps that signature.",
    "Parameters of the native SQL are bound with SetString or SetInt32 in the order and name given by the task, and are referenced as :name in the SQL text.",
    "Date column orderdate (SQL date) is mapped to DateTime, and the values are read as DateTime; decimal columns are mapped as decimal with precision 10 and scale 2.",
    "The C# nullable reference types are used to mirror nullable columns; non-null columns are declared as value types, or as Sequence.name with an empty-string default."
  ]
}
```