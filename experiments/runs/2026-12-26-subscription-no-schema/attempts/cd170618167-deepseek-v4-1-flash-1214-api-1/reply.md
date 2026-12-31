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

    public override string? ToString() => categoryId;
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

    public override string? ToString() => $"({itemId}-{product?.productId})";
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

    public override int GetHashCode() => HashCode.Combine(orderId, lineNumber);
}
```

FILE: Order.cs | CSharpEntity
```csharp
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
    public virtual List<LineItem> lineItems { get; set; } = new();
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

    public override string? ToString() => name;
}
```

FILE: Sequence.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Sequence
{
    public virtual string? name { get; set; }
    public virtual int nextId { get; set; }
}
```

FILE: Domain.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">
  <class name="Account" table="[{{schema}}].[ACCOUNT]">
    <id name="username" column="USERID" type="String">
      <generator class="assigned" />
    </id>
    <property name="email" column="EMAIL" type="String" />
    <property name="firstName" column="FIRSTNAME" type="String" />
    <property name="lastName" column="LASTNAME" type="String" />
    <property name="status" column="STATUS" type="String" />
    <property name="address1" column="ADDR1" type="String" />
    <property name="address2" column="ADDR2" type="String" />
    <property name="city" column="CITY" type="String" />
    <property name="state" column="STATE" type="String" />
    <property name="zip" column="ZIP" type="String" />
    <property name="country" column="COUNTRY" type="String" />
    <property name="phone" column="PHONE" type="String" />
  </class>

  <class name="Category" table="[{{schema}}].[CATEGORY]">
    <id name="categoryId" column="CATID" type="String">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="String" />
    <property name="description" column="DESCN" type="String" />
  </class>

  <class name="Product" table="[{{schema}}].[PRODUCT]">
    <id name="productId" column="PRODUCTID" type="String">
      <generator class="assigned" />
    </id>
    <property name="categoryId" column="CATEGORY" type="String" />
    <property name="name" column="NAME" type="String" />
    <property name="description" column="DESCN" type="String" />
  </class>

  <class name="Item" table="[{{schema}}].[ITEM]">
    <id name="itemId" column="ITEMID" type="String">
      <generator class="assigned" />
    </id>
    <property name="listPrice" column="LISTPRICE" type="Decimal" />
    <property name="unitCost" column="UNITCOST" type="Decimal" />
    <property name="supplierId" column="SUPPLIER" type="Int32" />
    <property name="status" column="STATUS" type="String" />
    <property name="attribute1" column="ATTR1" type="String" />
    <property name="attribute2" column="ATTR2" type="String" />
    <property name="attribute3" column="ATTR3" type="String" />
    <property name="attribute4" column="ATTR4" type="String" />
    <property name="attribute5" column="ATTR5" type="String" />
    <many-to-one name="product" class="Product" column="PRODUCTID" />
    <join table="[{{schema}}].[INVENTORY]" optional="false">
      <key column="ITEMID" />
      <property name="quantity" column="QTY" type="Int32" not-null="true" />
    </join>
  </class>

  <class name="LineItem" table="[{{schema}}].[LINEITEM]">
    <composite-id>
      <key-property name="orderId" column="ORDERID" type="Int32" />
      <key-property name="lineNumber" column="LINENUM" type="Int32" />
    </composite-id>
    <property name="itemId" column="ITEMID" type="String" />
    <property name="quantity" column="QUANTITY" type="Int32" />
    <property name="unitPrice" column="UNITPRICE" type="Decimal" />
  </class>

  <class name="Order" table="[{{schema}}].[ORDERS]">
    <id name="orderId" column="ORDERID" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="username" column="USERID" type="String" />
    <property name="orderDate" column="ORDERDATE" type="DateTime" />
    <property name="shipAddress1" column="SHIPADDR1" type="String" />
    <property name="shipAddress2" column="SHIPADDR2" type="String" />
    <property name="shipCity" column="SHIPCITY" type="String" />
    <property name="shipState" column="SHIPSTATE" type="String" />
    <property name="shipZip" column="SHIPZIP" type="String" />
    <property name="shipCountry" column="SHIPCOUNTRY" type="String" />
    <property name="billAddress1" column="BILLADDR1" type="String" />
    <property name="billAddress2" column="BILLADDR2" type="String" />
    <property name="billCity" column="BILLCITY" type="String" />
    <property name="billState" column="BILLSTATE" type="String" />
    <property name="billZip" column="BILLZIP" type="String" />
    <property name="billCountry" column="BILLCOUNTRY" type="String" />
    <property name="courier" column="COURIER" type="String" />
    <property name="totalPrice" column="TOTALPRICE" type="Decimal" />
    <property name="billToFirstName" column="BILLTOFIRSTNAME" type="String" />
    <property name="billToLastName" column="BILLTOLASTNAME" type="String" />
    <property name="shipToFirstName" column="SHIPTOFIRSTNAME" type="String" />
    <property name="shipToLastName" column="SHIPTOLASTNAME" type="String" />
    <property name="creditCard" column="CREDITCARD" type="String" />
    <property name="expiryDate" column="EXPRDATE" type="String" />
    <property name="cardType" column="CARDTYPE" type="String" />
    <property name="locale" column="LOCALE" type="String" />
  </class>

  <class name="Sequence" table="[{{schema}}].[SEQUENCE]">
    <id name="name" column="NAME" type="String">
      <generator class="assigned" />
    </id>
    <property name="nextId" column="NEXTID" type="Int32" />
  </class>
</hibernate-mapping>
```

FILE: GetAccountByUsername.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;
using org.mybatis.jpetstore.domain;

namespace org.mybatis.jpetstore.domain;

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
              CAST(CASE WHEN CAST(PROFILE.MYLISTOPT AS varchar(10)) IN ('Y','T','1') THEN 1 ELSE 0 END AS bit) AS listOption,
              CAST(CASE WHEN CAST(PROFILE.BANNEROPT AS varchar(10)) IN ('Y','T','1') THEN 1 ELSE 0 END AS bit) AS bannerOption,
              BANNERDATA.BANNERNAME AS bannerName
            FROM {{schema}}.ACCOUNT
            INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
            INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
            INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
            WHERE ACCOUNT.USERID = :username
            """)
            .AddScalar("username", NHibernateUtil.String)
            .AddScalar("email", NHibernateUtil.String)
            .AddScalar("firstName", NHibernateUtil.String)
            .AddScalar("lastName", NHibernateUtil.String)
            .AddScalar("status", NHibernateUtil.String)
            .AddScalar("address1", NHibernateUtil.String)
            .AddScalar("address2", NHibernateUtil.String)
            .AddScalar("city", NHibernateUtil.String)
            .AddScalar("state", NHibernateUtil.String)
            .AddScalar("zip", NHibernateUtil.String)
            .AddScalar("country", NHibernateUtil.String)
            .AddScalar("phone", NHibernateUtil.String)
            .AddScalar("languagePreference", NHibernateUtil.String)
            .AddScalar("favouriteCategoryId", NHibernateUtil.String)
            .AddScalar("listOption", NHibernateUtil.Boolean)
            .AddScalar("bannerOption", NHibernateUtil.Boolean)
            .AddScalar("bannerName", NHibernateUtil.String)
            .SetParameter("username", username, NHibernateUtil.String)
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
  CAST(CASE WHEN CAST(PROFILE.MYLISTOPT AS varchar(10)) IN ('Y','T','1') THEN 1 ELSE 0 END AS bit) AS listOption,
  CAST(CASE WHEN CAST(PROFILE.BANNEROPT AS varchar(10)) IN ('Y','T','1') THEN 1 ELSE 0 END AS bit) AS bannerOption,
  BANNERDATA.BANNERNAME AS bannerName
FROM {{schema}}.ACCOUNT
INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = :username
```

FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;
using org.mybatis.jpetstore.domain;

namespace org.mybatis.jpetstore.domain;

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
              CAST(CASE WHEN CAST(PROFILE.MYLISTOPT AS varchar(10)) IN ('Y','T','1') THEN 1 ELSE 0 END AS bit) AS listOption,
              CAST(CASE WHEN CAST(PROFILE.BANNEROPT AS varchar(10)) IN ('Y','T','1') THEN 1 ELSE 0 END AS bit) AS bannerOption,
              BANNERDATA.BANNERNAME AS bannerName
            FROM {{schema}}.ACCOUNT
            INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
            INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
            INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
            WHERE ACCOUNT.USERID = :username
              AND SIGNON.PASSWORD = :password
            """)
            .AddScalar("username", NHibernateUtil.String)
            .AddScalar("email", NHibernateUtil.String)
            .AddScalar("firstName", NHibernateUtil.String)
            .AddScalar("lastName", NHibernateUtil.String)
            .AddScalar("status", NHibernateUtil.String)
            .AddScalar("address1", NHibernateUtil.String)
            .AddScalar("address2", NHibernateUtil.String)
            .AddScalar("city", NHibernateUtil.String)
            .AddScalar("state", NHibernateUtil.String)
            .AddScalar("zip", NHibernateUtil.String)
            .AddScalar("country", NHibernateUtil.String)
            .AddScalar("phone", NHibernateUtil.String)
            .AddScalar("languagePreference", NHibernateUtil.String)
            .AddScalar("favouriteCategoryId", NHibernateUtil.String)
            .AddScalar("listOption", NHibernateUtil.Boolean)
            .AddScalar("bannerOption", NHibernateUtil.Boolean)
            .AddScalar("bannerName", NHibernateUtil.String)
            .SetParameter("username", username, NHibernateUtil.String)
            .SetParameter("password", password, NHibernateUtil.String)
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
  CAST(CASE WHEN CAST(PROFILE.MYLISTOPT AS varchar(10)) IN ('Y','T','1') THEN 1 ELSE 0 END AS bit) AS listOption,
  CAST(CASE WHEN CAST(PROFILE.BANNEROPT AS varchar(10)) IN ('Y','T','1') THEN 1 ELSE 0 END AS bit) AS bannerOption,
  BANNERDATA.BANNERNAME AS bannerName
FROM {{schema}}.ACCOUNT
INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = :username
  AND SIGNON.PASSWORD = :password
```

FILE: GetCategory.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;
using org.mybatis.jpetstore.domain;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    public static IQuery GetCategory(ISession session, string categoryId)
    {
        return session.CreateSQLQuery("""
            SELECT
              CATID AS categoryId,
              NAME AS name,
              DESCN AS description
            FROM {{schema}}.CATEGORY
            WHERE CATID = :categoryId
            """)
            .AddScalar("categoryId", NHibernateUtil.String)
            .AddScalar("name", NHibernateUtil.String)
            .AddScalar("description", NHibernateUtil.String)
            .SetParameter("categoryId", categoryId, NHibernateUtil.String)
            .SetResultTransformer(Transformers.AliasToBean(typeof(Category)));
    }
}
```

FILE: GetCategory.sql | SqlQuery
```sql
SELECT
  CATID AS categoryId,
  NAME AS name,
  DESCN AS description
FROM {{schema}}.CATEGORY
WHERE CATID = :categoryId
```

FILE: GetCategoryList.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;
using org.mybatis.jpetstore.domain;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryListQuery
{
    public static IQuery GetCategoryList(ISession session)
    {
        return session.CreateSQLQuery("""
            SELECT
              CATID AS categoryId,
              NAME AS name,
              DESCN AS description
            FROM {{schema}}.CATEGORY
            """)
            .AddScalar("categoryId", NHibernateUtil.String)
            .AddScalar("name", NHibernateUtil.String)
            .AddScalar("description", NHibernateUtil.String)
            .SetResultTransformer(Transformers.AliasToBean(typeof(Category)));
    }
}
```

FILE: GetCategoryList.sql | SqlQuery
```sql
SELECT
  CATID AS categoryId,
  NAME AS name,
  DESCN AS description
FROM {{schema}}.CATEGORY
```

FILE: GetItemListByProduct.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;
using org.mybatis.jpetstore.domain;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    public static IQuery GetItemListByProduct(ISession session, string productId)
    {
        return session.CreateSQLQuery("""
            SELECT
              I.ITEMID AS itemId,
              LISTPRICE AS listPrice,
              UNITCOST AS unitCost,
              SUPPLIER AS supplierId,
              STATUS AS status,
              ATTR1 AS attribute1,
              ATTR2 AS attribute2,
              ATTR3 AS attribute3,
              ATTR4 AS attribute4,
              ATTR5 AS attribute5
            FROM {{schema}}.ITEM I
            INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
            WHERE I.PRODUCTID = :productId
            """)
            .AddScalar("itemId", NHibernateUtil.String)
            .AddScalar("listPrice", NHibernateUtil.Decimal)
            .AddScalar("unitCost", NHibernateUtil.Decimal)
            .AddScalar("supplierId", NHibernateUtil.Int32)
            .AddScalar("status", NHibernateUtil.String)
            .AddScalar("attribute1", NHibernateUtil.String)
            .AddScalar("attribute2", NHibernateUtil.String)
            .AddScalar("attribute3", NHibernateUtil.String)
            .AddScalar("attribute4", NHibernateUtil.String)
            .AddScalar("attribute5", NHibernateUtil.String)
            .SetParameter("productId", productId, NHibernateUtil.String)
            .SetResultTransformer(Transformers.AliasToBean(typeof(Item)));
    }
}
```

FILE: GetItemListByProduct.sql | SqlQuery
```sql
SELECT
  I.ITEMID AS itemId,
  LISTPRICE AS listPrice,
  UNITCOST AS unitCost,
  SUPPLIER AS supplierId,
  STATUS AS status,
  ATTR1 AS attribute1,
  ATTR2 AS attribute2,
  ATTR3 AS attribute3,
  ATTR4 AS attribute4,
  ATTR5 AS attribute5
FROM {{schema}}.ITEM I
INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
WHERE I.PRODUCTID = :productId
```

FILE: GetItem.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;
using org.mybatis.jpetstore.domain;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    public static IQuery GetItem(ISession session, string itemId)
    {
        return session.CreateSQLQuery("""
            SELECT
              I.ITEMID AS itemId,
              LISTPRICE AS listPrice,
              UNITCOST AS unitCost,
              SUPPLIER AS supplierId,
              STATUS AS status,
              ATTR1 AS attribute1,
              ATTR2 AS attribute2,
              ATTR3 AS attribute3,
              ATTR4 AS attribute4,
              ATTR5 AS attribute5,
              QTY AS quantity
            FROM {{schema}}.ITEM I
            INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID
            INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
            WHERE I.ITEMID = :itemId
            """)
            .AddScalar("itemId", NHibernateUtil.String)
            .AddScalar("listPrice", NHibernateUtil.Decimal)
            .AddScalar("unitCost", NHibernateUtil.Decimal)
            .AddScalar("supplierId", NHibernateUtil.Int32)
            .AddScalar("status", NHibernateUtil.String)
            .AddScalar("attribute1", NHibernateUtil.String)
            .AddScalar("attribute2", NHibernateUtil.String)
            .AddScalar("attribute3", NHibernateUtil.String)
            .AddScalar("attribute4", NHibernateUtil.String)
            .AddScalar("attribute5", NHibernateUtil.String)
            .AddScalar("quantity", NHibernateUtil.Int32)
            .SetParameter("itemId", itemId, NHibernateUtil.String)
            .SetResultTransformer(Transformers.AliasToBean(typeof(Item)));
    }
}
```

FILE: GetItem.sql | SqlQuery
```sql
SELECT
  I.ITEMID AS itemId,
  LISTPRICE AS listPrice,
  UNITCOST AS unitCost,
  SUPPLIER AS supplierId,
  STATUS AS status,
  ATTR1 AS attribute1,
  ATTR2 AS attribute2,
  ATTR3 AS attribute3,
  ATTR4 AS attribute4,
  ATTR5 AS attribute5,
  QTY AS quantity
FROM {{schema}}.ITEM I
INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID
INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
WHERE I.ITEMID = :itemId
```

FILE: GetInventoryQuantity.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;
using org.mybatis.jpetstore.domain;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    public static IQueryable<object> GetInventoryQuantity(ISession session, string itemId)
    {
        return session.Query<Item>()
            .Where(i => i.itemId == itemId)
            .Select(i => new { value = i.quantity });
    }
}
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;
using org.mybatis.jpetstore.domain;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
    public static IQuery GetLineItemsByOrderId(ISession session, int orderId)
    {
        return session.CreateSQLQuery("""
            SELECT
              ORDERID AS orderId,
              LINENUM AS lineNumber,
              ITEMID AS itemId,
              QUANTITY AS quantity,
              UNITPRICE AS unitPrice
            FROM {{schema}}.LINEITEM
            WHERE ORDERID = :orderId
            """)
            .AddScalar("orderId", NHibernateUtil.Int32)
            .AddScalar("lineNumber", NHibernateUtil.Int32)
            .AddScalar("itemId", NHibernateUtil.String)
            .AddScalar("quantity", NHibernateUtil.Int32)
            .AddScalar("unitPrice", NHibernateUtil.Decimal)
            .SetParameter("orderId", orderId, NHibernateUtil.Int32)
            .SetResultTransformer(Transformers.AliasToBean(typeof(LineItem)));
    }
}
```

FILE: GetLineItemsByOrderId.sql | SqlQuery
```sql
SELECT
  ORDERID AS orderId,
  LINENUM AS lineNumber,
  ITEMID AS itemId,
  QUANTITY AS quantity,
  UNITPRICE AS unitPrice
FROM {{schema}}.LINEITEM
WHERE ORDERID = :orderId
```

FILE: GetOrder.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;
using org.mybatis.jpetstore.domain;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    public static IQuery GetOrder(ISession session, int orderId)
    {
        return session.CreateSQLQuery("""
            SELECT
              BILLADDR1 AS billAddress1,
              BILLADDR2 AS billAddress2,
              BILLCITY AS billCity,
              BILLCOUNTRY AS billCountry,
              BILLSTATE AS billState,
              BILLTOFIRSTNAME AS billToFirstName,
              BILLTOLASTNAME AS billToLastName,
              BILLZIP AS billZip,
              SHIPADDR1 AS shipAddress1,
              SHIPADDR2 AS shipAddress2,
              SHIPCITY AS shipCity,
              SHIPCOUNTRY AS shipCountry,
              SHIPSTATE AS shipState,
              SHIPTOFIRSTNAME AS shipToFirstName,
              SHIPTOLASTNAME AS shipToLastName,
              SHIPZIP AS shipZip,
              CARDTYPE AS cardType,
              COURIER AS courier,
              CREDITCARD AS creditCard,
              EXPRDATE AS expiryDate,
              LOCALE AS locale,
              ORDERDATE AS orderDate,
              ORDERS.ORDERID AS orderId,
              TOTALPRICE AS totalPrice,
              USERID AS username,
              STATUS AS status
            FROM {{schema}}.ORDERS
            INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
            WHERE ORDERS.ORDERID = :orderId
            """)
            .AddScalar("billAddress1", NHibernateUtil.String)
            .AddScalar("billAddress2", NHibernateUtil.String)
            .AddScalar("billCity", NHibernateUtil.String)
            .AddScalar("billCountry", NHibernateUtil.String)
            .AddScalar("billState", NHibernateUtil.String)
            .AddScalar("billToFirstName", NHibernateUtil.String)
            .AddScalar("billToLastName", NHibernateUtil.String)
            .AddScalar("billZip", NHibernateUtil.String)
            .AddScalar("shipAddress1", NHibernateUtil.String)
            .AddScalar("shipAddress2", NHibernateUtil.String)
            .AddScalar("shipCity", NHibernateUtil.String)
            .AddScalar("shipCountry", NHibernateUtil.String)
            .AddScalar("shipState", NHibernateUtil.String)
            .AddScalar("shipToFirstName", NHibernateUtil.String)
            .AddScalar("shipToLastName", NHibernateUtil.String)
            .AddScalar("shipZip", NHibernateUtil.String)
            .AddScalar("cardType", NHibernateUtil.String)
            .AddScalar("courier", NHibernateUtil.String)
            .AddScalar("creditCard", NHibernateUtil.String)
            .AddScalar("expiryDate", NHibernateUtil.String)
            .AddScalar("locale", NHibernateUtil.String)
            .AddScalar("orderDate", NHibernateUtil.DateTime)
            .AddScalar("orderId", NHibernateUtil.Int32)
            .AddScalar("totalPrice", NHibernateUtil.Decimal)
            .AddScalar("username", NHibernateUtil.String)
            .AddScalar("status", NHibernateUtil.String)
            .SetParameter("orderId", orderId, NHibernateUtil.Int32)
            .SetResultTransformer(Transformers.AliasToBean(typeof(Order)));
    }
}
```

FILE: GetOrder.sql | SqlQuery
```sql
SELECT
  BILLADDR1 AS billAddress1,
  BILLADDR2 AS billAddress2,
  BILLCITY AS billCity,
  BILLCOUNTRY AS billCountry,
  BILLSTATE AS billState,
  BILLTOFIRSTNAME AS billToFirstName,
  BILLTOLASTNAME AS billToLastName,
  BILLZIP AS billZip,
  SHIPADDR1 AS shipAddress1,
  SHIPADDR2 AS shipAddress2,
  SHIPCITY AS shipCity,
  SHIPCOUNTRY AS shipCountry,
  SHIPSTATE AS shipState,
  SHIPTOFIRSTNAME AS shipToFirstName,
  SHIPTOLASTNAME AS shipToLastName,
  SHIPZIP AS shipZip,
  CARDTYPE AS cardType,
  COURIER AS courier,
  CREDITCARD AS creditCard,
  EXPRDATE AS expiryDate,
  LOCALE AS locale,
  ORDERDATE AS orderDate,
  ORDERS.ORDERID AS orderId,
  TOTALPRICE AS totalPrice,
  USERID AS username,
  STATUS AS status
FROM {{schema}}.ORDERS
INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
WHERE ORDERS.ORDERID = :orderId
```

FILE: GetOrdersByUsername.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;
using org.mybatis.jpetstore.domain;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    public static IQuery GetOrdersByUsername(ISession session, string username)
    {
        return session.CreateSQLQuery("""
            SELECT
              BILLADDR1 AS billAddress1,
              BILLADDR2 AS billAddress2,
              BILLCITY AS billCity,
              BILLCOUNTRY AS billCountry,
              BILLSTATE AS billState,
              BILLTOFIRSTNAME AS billToFirstName,
              BILLTOLASTNAME AS billToLastName,
              BILLZIP AS billZip,
              SHIPADDR1 AS shipAddress1,
              SHIPADDR2 AS shipAddress2,
              SHIPCITY AS shipCity,
              SHIPCOUNTRY AS shipCountry,
              SHIPSTATE AS shipState,
              SHIPTOFIRSTNAME AS shipToFirstName,
              SHIPTOLASTNAME AS shipToLastName,
              SHIPZIP AS shipZip,
              CARDTYPE AS cardType,
              COURIER AS courier,
              CREDITCARD AS creditCard,
              EXPRDATE AS expiryDate,
              LOCALE AS locale,
              ORDERDATE AS orderDate,
              ORDERS.ORDERID AS orderId,
              TOTALPRICE AS totalPrice,
              USERID AS username,
              STATUS AS status
            FROM {{schema}}.ORDERS
            INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
            WHERE ORDERS.USERID = :username
            ORDER BY ORDERDATE
            """)
            .AddScalar("billAddress1", NHibernateUtil.String)
            .AddScalar("billAddress2", NHibernateUtil.String)
            .AddScalar("billCity", NHibernateUtil.String)
            .AddScalar("billCountry", NHibernateUtil.String)
            .AddScalar("billState", NHibernateUtil.String)
            .AddScalar("billToFirstName", NHibernateUtil.String)
            .AddScalar("billToLastName", NHibernateUtil.String)
            .AddScalar("billZip", NHibernateUtil.String)
            .AddScalar("shipAddress1", NHibernateUtil.String)
            .AddScalar("shipAddress2", NHibernateUtil.String)
            .AddScalar("shipCity", NHibernateUtil.String)
            .AddScalar("shipCountry", NHibernateUtil.String)
            .AddScalar("shipState", NHibernateUtil.String)
            .AddScalar("shipToFirstName", NHibernateUtil.String)
            .AddScalar("shipToLastName", NHibernateUtil.String)
            .AddScalar("shipZip", NHibernateUtil.String)
            .AddScalar("cardType", NHibernateUtil.String)
            .AddScalar("courier", NHibernateUtil.String)
            .AddScalar("creditCard", NHibernateUtil.String)
            .AddScalar("expiryDate", NHibernateUtil.String)
            .AddScalar("locale", NHibernateUtil.String)
            .AddScalar("orderDate", NHibernateUtil.DateTime)
            .AddScalar("orderId", NHibernateUtil.Int32)
            .AddScalar("totalPrice", NHibernateUtil.Decimal)
            .AddScalar("username", NHibernateUtil.String)
            .AddScalar("status", NHibernateUtil.String)
            .SetParameter("username", username, NHibernateUtil.String)
            .SetResultTransformer(Transformers.AliasToBean(typeof(Order)));
    }
}
```

FILE: GetOrdersByUsername.sql | SqlQuery
```sql
SELECT
  BILLADDR1 AS billAddress1,
  BILLADDR2 AS billAddress2,
  BILLCITY AS billCity,
  BILLCOUNTRY AS billCountry,
  BILLSTATE AS billState,
  BILLTOFIRSTNAME AS billToFirstName,
  BILLTOLASTNAME AS billToLastName,
  BILLZIP AS billZip,
  SHIPADDR1 AS shipAddress1,
  SHIPADDR2 AS shipAddress2,
  SHIPCITY AS shipCity,
  SHIPCOUNTRY AS shipCountry,
  SHIPSTATE AS shipState,
  SHIPTOFIRSTNAME AS shipToFirstName,
  SHIPTOLASTNAME AS shipToLastName,
  SHIPZIP AS shipZip,
  CARDTYPE AS cardType,
  COURIER AS courier,
  CREDITCARD AS creditCard,
  EXPRDATE AS expiryDate,
  LOCALE AS locale,
  ORDERDATE AS orderDate,
  ORDERS.ORDERID AS orderId,
  TOTALPRICE AS totalPrice,
  USERID AS username,
  STATUS AS status
FROM {{schema}}.ORDERS
INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
WHERE ORDERS.USERID = :username
ORDER BY ORDERDATE
```

FILE: GetProduct.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;
using org.mybatis.jpetstore.domain;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
    public static IQuery GetProduct(ISession session, string productId)
    {
        return session.CreateSQLQuery("""
            SELECT
              PRODUCTID AS productId,
              NAME AS name,
              DESCN AS description,
              CATEGORY AS categoryId
            FROM {{schema}}.PRODUCT
            WHERE PRODUCTID = :productId
            """)
            .AddScalar("productId", NHibernateUtil.String)
            .AddScalar("name", NHibernateUtil.String)
            .AddScalar("description", NHibernateUtil.String)
            .AddScalar("categoryId", NHibernateUtil.String)
            .SetParameter("productId", productId, NHibernateUtil.String)
            .SetResultTransformer(Transformers.AliasToBean(typeof(Product)));
    }
}
```

FILE: GetProduct.sql | SqlQuery
```sql
SELECT
  PRODUCTID AS productId,
  NAME AS name,
  DESCN AS description,
  CATEGORY AS categoryId
FROM {{schema}}.PRODUCT
WHERE PRODUCTID = :productId
```

FILE: GetProductListByCategory.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;
using org.mybatis.jpetstore.domain;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
    public static IQuery GetProductListByCategory(ISession session, string categoryId)
    {
        return session.CreateSQLQuery("""
            SELECT
              PRODUCTID AS productId,
              NAME AS name,
              DESCN AS description,
              CATEGORY AS categoryId
            FROM {{schema}}.PRODUCT
            WHERE CATEGORY = :categoryId
            """)
            .AddScalar("productId", NHibernateUtil.String)
            .AddScalar("name", NHibernateUtil.String)
            .AddScalar("description", NHibernateUtil.String)
            .AddScalar("categoryId", NHibernateUtil.String)
            .SetParameter("categoryId", categoryId, NHibernateUtil.String)
            .SetResultTransformer(Transformers.AliasToBean(typeof(Product)));
    }
}
```

FILE: GetProductListByCategory.sql | SqlQuery
```sql
SELECT
  PRODUCTID AS productId,
  NAME AS name,
  DESCN AS description,
  CATEGORY AS categoryId
FROM {{schema}}.PRODUCT
WHERE CATEGORY = :categoryId
```

FILE: SearchProductList.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;
using org.mybatis.jpetstore.domain;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
    public static IQuery SearchProductList(ISession session, string keywords)
    {
        return session.CreateSQLQuery("""
            SELECT
              PRODUCTID AS productId,
              NAME AS name,
              DESCN AS description,
              CATEGORY AS categoryId
            FROM {{schema}}.PRODUCT
            WHERE lower(NAME) like :keywords
            """)
            .AddScalar("productId", NHibernateUtil.String)
            .AddScalar("name", NHibernateUtil.String)
            .AddScalar("description", NHibernateUtil.String)
            .AddScalar("categoryId", NHibernateUtil.String)
            .SetParameter("keywords", keywords, NHibernateUtil.String)
            .SetResultTransformer(Transformers.AliasToBean(typeof(Product)));
    }
}
```

FILE: SearchProductList.sql | SqlQuery
```sql
SELECT
  PRODUCTID AS productId,
  NAME AS name,
  DESCN AS description,
  CATEGORY AS categoryId
FROM {{schema}}.PRODUCT
WHERE lower(NAME) like :keywords
```

FILE: GetSequence.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;
using org.mybatis.jpetstore.domain;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    public static IQuery GetSequence(ISession session, Sequence sequence)
    {
        return session.CreateSQLQuery("""
            SELECT
              NAME AS name,
              NEXTID AS nextId
            FROM [{{schema}}].[SEQUENCE]
            WHERE NAME = :name
            """)
            .AddScalar("name", NHibernateUtil.String)
            .AddScalar("nextId", NHibernateUtil.Int32)
            .SetParameter("name", sequence.name, NHibernateUtil.String)
            .SetResultTransformer(Transformers.AliasToBean(typeof(Sequence)));
    }
}
```

FILE: GetSequence.sql | SqlQuery
```sql
SELECT
  NAME AS name,
  NEXTID AS nextId
FROM [{{schema}}].[SEQUENCE]
WHERE NAME = :name
```

REPORT:

```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The schema placeholder was emitted literally as {{schema}}, with square brackets where needed for table identifiers.",
    "Properties of Java domain classes were translated to public virtual C# properties using the input lower-camel-case property names, while query method names follow the PascalCase names specified by the caller.",
    "Whole-entity queries use NHibernate native SQL with AddScalar and AliasToBean so that the original joins, duplicate-row behavior, filtering, and ordering are preserved; GetInventoryQuantity uses the LINQ provider and returns an anonymous projection with a member named value.",
    "PROFILE.MYLISTOPT and PROFILE.BANNEROPT were converted to Boolean using a T-SQL CASE expression accepting Y, T, and 1 as true, which covers both character and bit representations of the existing column.",
    "The standard NHibernate 5.7 mapping namespace urn:nhibernate-mapping-2.2 was used in the hbm document.",
    "Only read queries were translated as query methods; insert and update mapper operations have no corresponding select-query role. The SequenceMapper select was included as GetSequence even though the caller's execution list does not mention it.",
    "LineItem equality and hash code are based on the composite key columns ORDERID and LINENUM, as required by NHibernate composite-id mappings.",
    "The Item entity maps its INVENTORY quantity through an inner join so the LINQ inventory-quantity projection matches the source query's row set."
  ]
}
```