FILE: Category.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Category
{
    public virtual string categoryId { get; set; }

    public virtual string? name { get; set; }

    public virtual string? description { get; set; }

}
```

FILE: Category.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">
    <class name="Category" table="category" schema="{{schema}}">
        <id name="categoryId" type="AnsiString">
            <column name="CATID" length="10" />
            <generator class="assigned" />
        </id>
        <property name="name" not-null="false" type="AnsiString" length="80" />
        <property name="description" column="DESCN" not-null="false" type="AnsiString" length="255" />
    </class>
</hibernate-mapping>
```

FILE: Item.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Item
{
    public virtual string itemId { get; set; }

    public virtual decimal? listPrice { get; set; }

    public virtual decimal? unitCost { get; set; }

    public virtual int supplierId { get; set; }

    public virtual string? status { get; set; }

    public virtual string? attribute1 { get; set; }

    public virtual string? attribute2 { get; set; }

    public virtual string? attribute3 { get; set; }

    public virtual string? attribute4 { get; set; }

    public virtual string? attribute5 { get; set; }

    public virtual int quantity { get; set; }

    public virtual Product? product { get; set; }

}
```

FILE: Item.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">
    <class name="Item" table="item" schema="{{schema}}">
        <id name="itemId" type="AnsiString">
            <column name="itemid" length="10" />
            <generator class="assigned" />
        </id>
        <property name="listPrice" column="listprice" not-null="false" type="Decimal" precision="10" scale="2" />
        <property name="unitCost" column="unitcost" not-null="false" type="Decimal" precision="10" scale="2" />
        <property name="supplierId" column="supplier" not-null="false" type="Int32" />
        <property name="status" not-null="false" type="AnsiString" length="2" />
        <property name="attribute1" column="attr1" not-null="false" type="AnsiString" length="80" />
        <property name="attribute2" column="attr2" not-null="false" type="AnsiString" length="80" />
        <property name="attribute3" column="attr3" not-null="false" type="AnsiString" length="80" />
        <property name="attribute4" column="attr4" not-null="false" type="AnsiString" length="80" />
        <property name="attribute5" column="attr5" not-null="false" type="AnsiString" length="80" />
        <property name="quantity" column="qty" not-null="true" type="Int32" />
        <many-to-one name="product" class="Product" column="productid" not-null="true" />
    </class>
</hibernate-mapping>
```

FILE: LineItem.cs | CSharpEntity
```csharp
using System;

namespace org.mybatis.jpetstore.domain;

[Serializable]
public class LineItem
{
    public virtual int orderId { get; set; }

    public virtual int lineNumber { get; set; }

    public virtual int quantity { get; set; }

    public virtual string? itemId { get; set; }

    public virtual decimal? unitPrice { get; set; }

    public virtual Item? item { get; set; }

    public virtual decimal? total { get; protected set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not LineItem other)
        {
            return false;
        }

        return Equals(orderId, other.orderId)
            && Equals(lineNumber, other.lineNumber);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(orderId, lineNumber);
    }

}
```

FILE: LineItem.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">
    <class name="LineItem" table="lineitem" schema="{{schema}}">
        <composite-id>
            <key-property name="orderId" column="orderid" type="Int32" />
            <key-property name="lineNumber" column="LINENUM" type="Int32" />
        </composite-id>
        <property name="quantity" not-null="true" type="Int32" />
        <property name="itemId" column="itemid" not-null="true" type="AnsiString" length="10" />
        <property name="unitPrice" column="unitprice" not-null="true" type="Decimal" precision="10" scale="2" />
    </class>
</hibernate-mapping>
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

    public virtual IList<LineItem>? lineItems { get; set; }

}
```

FILE: Order.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">
    <class name="Order" table="orders" schema="{{schema}}">
        <id name="orderId" column="orderid" type="Int32">
            <generator class="assigned" />
        </id>
        <property name="username" column="userid" not-null="true" type="AnsiString" length="80" />
        <property name="orderDate" column="orderdate" not-null="true" type="Date" />
        <property name="shipAddress1" column="shipaddr1" not-null="true" type="AnsiString" length="80" />
        <property name="shipAddress2" column="shipaddr2" not-null="false" type="AnsiString" length="80" />
        <property name="shipCity" column="shipcity" not-null="true" type="AnsiString" length="80" />
        <property name="shipState" column="shipstate" not-null="true" type="AnsiString" length="80" />
        <property name="shipZip" column="shipzip" not-null="true" type="AnsiString" length="20" />
        <property name="shipCountry" column="shipcountry" not-null="true" type="AnsiString" length="20" />
        <property name="billAddress1" column="billaddr1" not-null="true" type="AnsiString" length="80" />
        <property name="billAddress2" column="billaddr2" not-null="false" type="AnsiString" length="80" />
        <property name="billCity" column="billcity" not-null="true" type="AnsiString" length="80" />
        <property name="billState" column="billstate" not-null="true" type="AnsiString" length="80" />
        <property name="billZip" column="billzip" not-null="true" type="AnsiString" length="20" />
        <property name="billCountry" column="billcountry" not-null="true" type="AnsiString" length="20" />
        <property name="courier" not-null="true" type="AnsiString" length="80" />
        <property name="totalPrice" column="totalprice" not-null="true" type="Decimal" precision="10" scale="2" />
        <property name="billToFirstName" column="billtofirstname" not-null="true" type="AnsiString" length="80" />
        <property name="billToLastName" column="billtolastname" not-null="true" type="AnsiString" length="80" />
        <property name="shipToFirstName" column="shiptofirstname" not-null="true" type="AnsiString" length="80" />
        <property name="shipToLastName" column="shiptolastname" not-null="true" type="AnsiString" length="80" />
        <property name="creditCard" column="creditcard" not-null="true" type="AnsiString" length="80" />
        <property name="expiryDate" column="exprdate" not-null="true" type="AnsiString" length="7" />
        <property name="cardType" column="cardtype" not-null="true" type="AnsiString" length="80" />
        <property name="locale" not-null="true" type="AnsiString" length="80" />
        <property name="status" column="status" not-null="true" type="AnsiString" length="2" />
    </class>
</hibernate-mapping>
```

FILE: Product.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Product
{
    public virtual string productId { get; set; }

    public virtual string? categoryId { get; set; }

    public virtual string? name { get; set; }

    public virtual string? description { get; set; }

}
```

FILE: Product.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">
    <class name="Product" table="product" schema="{{schema}}">
        <id name="productId" type="AnsiString">
            <column name="productid" length="10" />
            <generator class="assigned" />
        </id>
        <property name="categoryId" column="CATEGORY" not-null="true" type="AnsiString" length="10" />
        <property name="name" not-null="false" type="AnsiString" length="80" />
        <property name="description" column="DESCN" not-null="false" type="AnsiString" length="255" />
    </class>
</hibernate-mapping>
```

FILE: Sequence.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Sequence
{
    public virtual string name { get; set; }

    public virtual int nextId { get; set; }

}
```

FILE: Sequence.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">
    <class name="Sequence" table="sequence" schema="{{schema}}">
        <id name="name" type="AnsiString">
            <column name="name" length="30" />
            <generator class="assigned" />
        </id>
        <property name="nextId" column="nextid" not-null="true" type="Int32" />
    </class>
</hibernate-mapping>
```

FILE: Account.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Account
{
    public virtual string username { get; set; }

    public virtual string password { get; set; }

    public virtual string email { get; set; }

    public virtual string firstName { get; set; }

    public virtual string lastName { get; set; }

    public virtual string? status { get; set; }

    public virtual string address1 { get; set; }

    public virtual string? address2 { get; set; }

    public virtual string city { get; set; }

    public virtual string state { get; set; }

    public virtual string zip { get; set; }

    public virtual string country { get; set; }

    public virtual string phone { get; set; }

    public virtual string? favouriteCategoryId { get; set; }

    public virtual string languagePreference { get; set; }

    public virtual bool listOption { get; set; }

    public virtual bool bannerOption { get; set; }

    public virtual string? bannerName { get; set; }

}
```

FILE: Account.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">
    <class name="Account" table="account" schema="{{schema}}">
        <id name="username" column="userid" type="AnsiString" length="80">
            <generator class="assigned" />
        </id>
        <property name="password" column="password" not-null="true" type="AnsiString" length="25" />
        <property name="email" column="email" not-null="true" type="AnsiString" length="80" />
        <property name="firstName" column="firstname" not-null="true" type="AnsiString" length="80" />
        <property name="lastName" column="lastname" not-null="true" type="AnsiString" length="80" />
        <property name="status" column="status" not-null="false" type="AnsiString" length="2" />
        <property name="address1" column="addr1" not-null="true" type="AnsiString" length="80" />
        <property name="address2" column="addr2" not-null="false" type="AnsiString" length="40" />
        <property name="city" column="city" not-null="true" type="AnsiString" length="80" />
        <property name="state" column="state" not-null="true" type="AnsiString" length="80" />
        <property name="zip" column="zip" not-null="true" type="AnsiString" length="20" />
        <property name="country" column="country" not-null="true" type="AnsiString" length="20" />
        <property name="phone" column="phone" not-null="true" type="AnsiString" length="80" />
        <property name="favouriteCategoryId" column="favcategory" not-null="false" type="AnsiString" length="30" />
        <property name="languagePreference" column="langpref" not-null="true" type="AnsiString" length="80" />
        <property name="listOption" column="mylistopt" not-null="true" type="Boolean" />
        <property name="bannerOption" column="banneropt" not-null="true" type="Boolean" />
        <property name="bannerName" column="bannername" not-null="false" type="AnsiString" length="255" />
    </class>
</hibernate-mapping>
```

FILE: GetAccountByUsernameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameQuery
{
    public static IQuery GetAccountByUsername(ISession session, string username)
    {
        return session.CreateSQLQuery(
            """
            SELECT ACCOUNT.USERID AS userid,
                   SIGNON.PASSWORD AS password,
                   ACCOUNT.EMAIL AS email,
                   ACCOUNT.FIRSTNAME AS firstname,
                   ACCOUNT.LASTNAME AS lastname,
                   ACCOUNT.STATUS AS status,
                   ACCOUNT.ADDR1 AS addr1,
                   ACCOUNT.ADDR2 AS addr2,
                   ACCOUNT.CITY AS city,
                   ACCOUNT.STATE AS state,
                   ACCOUNT.ZIP AS zip,
                   ACCOUNT.COUNTRY AS country,
                   ACCOUNT.PHONE AS phone,
                   PROFILE.FAVCATEGORY AS favcategory,
                   PROFILE.LANGPREF AS langpref,
                   ISNULL(CAST(PROFILE.MYLISTOPT AS bit), 0) AS mylistopt,
                   ISNULL(CAST(PROFILE.BANNEROPT AS bit), 0) AS banneropt,
                   BANNERDATA.BANNERNAME AS bannername
            FROM {{schema}}.ACCOUNT AS ACCOUNT
            INNER JOIN {{schema}}.SIGNON AS SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
            INNER JOIN {{schema}}.PROFILE AS PROFILE ON PROFILE.USERID = ACCOUNT.USERID
            INNER JOIN {{schema}}.BANNERDATA AS BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
            WHERE ACCOUNT.USERID = :username
            """)
            .AddEntity(typeof(Account))
            .SetParameter("username", username);
    }
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT ACCOUNT.USERID AS userid,
       SIGNON.PASSWORD AS password,
       ACCOUNT.EMAIL AS email,
       ACCOUNT.FIRSTNAME AS firstname,
       ACCOUNT.LASTNAME AS lastname,
       ACCOUNT.STATUS AS status,
       ACCOUNT.ADDR1 AS addr1,
       ACCOUNT.ADDR2 AS addr2,
       ACCOUNT.CITY AS city,
       ACCOUNT.STATE AS state,
       ACCOUNT.ZIP AS zip,
       ACCOUNT.COUNTRY AS country,
       ACCOUNT.PHONE AS phone,
       PROFILE.FAVCATEGORY AS favcategory,
       PROFILE.LANGPREF AS langpref,
       ISNULL(CAST(PROFILE.MYLISTOPT AS bit), 0) AS mylistopt,
       ISNULL(CAST(PROFILE.BANNEROPT AS bit), 0) AS banneropt,
       BANNERDATA.BANNERNAME AS bannername
FROM {{schema}}.ACCOUNT AS ACCOUNT
INNER JOIN {{schema}}.SIGNON AS SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE AS PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA AS BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = @username
```

FILE: GetAccountByUsernameAndPasswordQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static IQuery GetAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        return session.CreateSQLQuery(
            """
            SELECT ACCOUNT.USERID AS userid,
                   SIGNON.PASSWORD AS password,
                   ACCOUNT.EMAIL AS email,
                   ACCOUNT.FIRSTNAME AS firstname,
                   ACCOUNT.LASTNAME AS lastname,
                   ACCOUNT.STATUS AS status,
                   ACCOUNT.ADDR1 AS addr1,
                   ACCOUNT.ADDR2 AS addr2,
                   ACCOUNT.CITY AS city,
                   ACCOUNT.STATE AS state,
                   ACCOUNT.ZIP AS zip,
                   ACCOUNT.COUNTRY AS country,
                   ACCOUNT.PHONE AS phone,
                   PROFILE.FAVCATEGORY AS favcategory,
                   PROFILE.LANGPREF AS langpref,
                   ISNULL(CAST(PROFILE.MYLISTOPT AS bit), 0) AS mylistopt,
                   ISNULL(CAST(PROFILE.BANNEROPT AS bit), 0) AS banneropt,
                   BANNERDATA.BANNERNAME AS bannername
            FROM {{schema}}.ACCOUNT AS ACCOUNT
            INNER JOIN {{schema}}.SIGNON AS SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
            INNER JOIN {{schema}}.PROFILE AS PROFILE ON PROFILE.USERID = ACCOUNT.USERID
            INNER JOIN {{schema}}.BANNERDATA AS BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
            WHERE ACCOUNT.USERID = :username
              AND SIGNON.PASSWORD = :password
            """)
            .AddEntity(typeof(Account))
            .SetParameter("username", username)
            .SetParameter("password", password);
    }
}
```

FILE: SqlQuery2.sql | SqlQuery
```sql
SELECT ACCOUNT.USERID AS userid,
       SIGNON.PASSWORD AS password,
       ACCOUNT.EMAIL AS email,
       ACCOUNT.FIRSTNAME AS firstname,
       ACCOUNT.LASTNAME AS lastname,
       ACCOUNT.STATUS AS status,
       ACCOUNT.ADDR1 AS addr1,
       ACCOUNT.ADDR2 AS addr2,
       ACCOUNT.CITY AS city,
       ACCOUNT.STATE AS state,
       ACCOUNT.ZIP AS zip,
       ACCOUNT.COUNTRY AS country,
       ACCOUNT.PHONE AS phone,
       PROFILE.FAVCATEGORY AS favcategory,
       PROFILE.LANGPREF AS langpref,
       ISNULL(CAST(PROFILE.MYLISTOPT AS bit), 0) AS mylistopt,
       ISNULL(CAST(PROFILE.BANNEROPT AS bit), 0) AS banneropt,
       BANNERDATA.BANNERNAME AS bannername
FROM {{schema}}.ACCOUNT AS ACCOUNT
INNER JOIN {{schema}}.SIGNON AS SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE AS PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA AS BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = @username
  AND SIGNON.PASSWORD = @password
```

FILE: GetCategoryQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    public static IQuery GetCategory(ISession session, string categoryId)
    {
        return session.CreateQuery(
            """
            from Category CATEGORY
            where CATEGORY.categoryId = :categoryId
            """)
            .SetParameter("categoryId", categoryId);
    }
}
```

FILE: HqlQuery.hql | HqlQuery
```hql
from Category CATEGORY
where CATEGORY.categoryId = :categoryId
```

FILE: GetCategoryLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryLinqQuery
{
    public static IQueryable<Category> GetCategory(ISession session, string categoryId)
    {
        return session.Query<Category>()
            .Where(CATEGORY => CATEGORY.categoryId == categoryId);
    }
}
```

FILE: GetCategoryListQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryListQuery
{
    public static IQuery GetCategoryList(ISession session)
    {
        return session.CreateQuery(
            """
            from Category CATEGORY
            """);
    }
}
```

FILE: HqlQuery2.hql | HqlQuery
```hql
from Category CATEGORY
```

FILE: GetCategoryListLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryListLinqQuery
{
    public static IQueryable<Category> GetCategoryList(ISession session)
    {
        return session.Query<Category>();
    }
}
```

FILE: GetItemListByProductQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    public static IQuery GetItemListByProduct(ISession session, string productId)
    {
        return session.CreateSQLQuery(
            """
            SELECT I.ITEMID AS itemid,
                   I.LISTPRICE AS listprice,
                   I.UNITCOST AS unitcost,
                   ISNULL(I.SUPPLIER, 0) AS supplier,
                   I.STATUS AS status,
                   I.ATTR1 AS attr1,
                   I.ATTR2 AS attr2,
                   I.ATTR3 AS attr3,
                   I.ATTR4 AS attr4,
                   I.ATTR5 AS attr5,
                   ISNULL(V.QTY, 0) AS qty,
                   I.PRODUCTID AS productid
            FROM {{schema}}.ITEM AS I
            INNER JOIN {{schema}}.PRODUCT AS P ON P.PRODUCTID = I.PRODUCTID
            LEFT JOIN {{schema}}.INVENTORY AS V ON V.ITEMID = I.ITEMID
            WHERE I.PRODUCTID = :productId
            """)
            .AddEntity(typeof(Item))
            .SetParameter("productId", productId);
    }
}
```

FILE: SqlQuery3.sql | SqlQuery
```sql
SELECT I.ITEMID AS itemid,
       I.LISTPRICE AS listprice,
       I.UNITCOST AS unitcost,
       ISNULL(I.SUPPLIER, 0) AS supplier,
       I.STATUS AS status,
       I.ATTR1 AS attr1,
       I.ATTR2 AS attr2,
       I.ATTR3 AS attr3,
       I.ATTR4 AS attr4,
       I.ATTR5 AS attr5,
       ISNULL(V.QTY, 0) AS qty,
       I.PRODUCTID AS productid
FROM {{schema}}.ITEM AS I
INNER JOIN {{schema}}.PRODUCT AS P ON P.PRODUCTID = I.PRODUCTID
LEFT JOIN {{schema}}.INVENTORY AS V ON V.ITEMID = I.ITEMID
WHERE I.PRODUCTID = @productId
```

FILE: GetItemQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    public static IQuery GetItem(ISession session, string itemId)
    {
        return session.CreateSQLQuery(
            """
            SELECT I.ITEMID AS itemid,
                   I.LISTPRICE AS listprice,
                   I.UNITCOST AS unitcost,
                   ISNULL(I.SUPPLIER, 0) AS supplier,
                   I.STATUS AS status,
                   I.ATTR1 AS attr1,
                   I.ATTR2 AS attr2,
                   I.ATTR3 AS attr3,
                   I.ATTR4 AS attr4,
                   I.ATTR5 AS attr5,
                   V.QTY AS qty,
                   I.PRODUCTID AS productid
            FROM {{schema}}.ITEM AS I
            INNER JOIN {{schema}}.INVENTORY AS V ON I.ITEMID = V.ITEMID
            INNER JOIN {{schema}}.PRODUCT AS P ON P.PRODUCTID = I.PRODUCTID
            WHERE I.ITEMID = :itemId
            """)
            .AddEntity(typeof(Item))
            .SetParameter("itemId", itemId);
    }
}
```

FILE: SqlQuery4.sql | SqlQuery
```sql
SELECT I.ITEMID AS itemid,
       I.LISTPRICE AS listprice,
       I.UNITCOST AS unitcost,
       ISNULL(I.SUPPLIER, 0) AS supplier,
       I.STATUS AS status,
       I.ATTR1 AS attr1,
       I.ATTR2 AS attr2,
       I.ATTR3 AS attr3,
       I.ATTR4 AS attr4,
       I.ATTR5 AS attr5,
       V.QTY AS qty,
       I.PRODUCTID AS productid
FROM {{schema}}.ITEM AS I
INNER JOIN {{schema}}.INVENTORY AS V ON I.ITEMID = V.ITEMID
INNER JOIN {{schema}}.PRODUCT AS P ON P.PRODUCTID = I.PRODUCTID
WHERE I.ITEMID = @itemId
```

FILE: GetInventoryQuantityQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    public static IQuery GetInventoryQuantity(ISession session, string itemId)
    {
        return session.CreateSQLQuery(
            """
            SELECT INVENTORY.QTY AS value
            FROM {{schema}}.INVENTORY AS INVENTORY
            WHERE INVENTORY.ITEMID = :itemId
            """)
            .SetParameter("itemId", itemId);
    }
}
```

FILE: SqlQuery5.sql | SqlQuery
```sql
SELECT INVENTORY.QTY AS value
FROM {{schema}}.INVENTORY AS INVENTORY
WHERE INVENTORY.ITEMID = @itemId
```

FILE: GetLineItemsByOrderIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
    public static IQuery GetLineItemsByOrderId(ISession session, int orderId)
    {
        return session.CreateQuery(
            """
            from LineItem LINEITEM
            where LINEITEM.orderId = :orderId
            """)
            .SetParameter("orderId", orderId);
    }
}
```

FILE: HqlQuery3.hql | HqlQuery
```hql
from LineItem LINEITEM
where LINEITEM.orderId = :orderId
```

FILE: GetLineItemsByOrderIdLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdLinqQuery
{
    public static IQueryable<LineItem> GetLineItemsByOrderId(ISession session, int orderId)
    {
        return session.Query<LineItem>()
            .Where(LINEITEM => LINEITEM.orderId == orderId);
    }
}
```

FILE: GetOrderQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    public static IQuery GetOrder(ISession session, int orderId)
    {
        return session.CreateSQLQuery(
            """
            SELECT ORDERS.BILLADDR1 AS billaddr1,
                   ORDERS.BILLADDR2 AS billaddr2,
                   ORDERS.BILLCITY AS billcity,
                   ORDERS.BILLCOUNTRY AS billcountry,
                   ORDERS.BILLSTATE AS billstate,
                   ORDERS.BILLTOFIRSTNAME AS billtofirstname,
                   ORDERS.BILLTOLASTNAME AS billtolastname,
                   ORDERS.BILLZIP AS billzip,
                   ORDERS.SHIPADDR1 AS shipaddr1,
                   ORDERS.SHIPADDR2 AS shipaddr2,
                   ORDERS.SHIPCITY AS shipcity,
                   ORDERS.SHIPCOUNTRY AS shipcountry,
                   ORDERS.SHIPSTATE AS shipstate,
                   ORDERS.SHIPTOFIRSTNAME AS shiptofirstname,
                   ORDERS.SHIPTOLASTNAME AS shiptolastname,
                   ORDERS.SHIPZIP AS shipzip,
                   ORDERS.CARDTYPE AS cardtype,
                   ORDERS.COURIER AS courier,
                   ORDERS.CREDITCARD AS creditcard,
                   ORDERS.EXPRDATE AS exprdate,
                   ORDERS.LOCALE AS locale,
                   ORDERS.ORDERDATE AS orderdate,
                   ORDERS.ORDERID AS orderid,
                   ORDERS.TOTALPRICE AS totalprice,
                   ORDERS.USERID AS userid,
                   ORDERSTATUS.STATUS AS status
            FROM {{schema}}.ORDERS AS ORDERS
            INNER JOIN {{schema}}.ORDERSTATUS AS ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
            WHERE ORDERS.ORDERID = :orderId
            """)
            .AddEntity(typeof(Order))
            .SetParameter("orderId", orderId);
    }
}
```

FILE: SqlQuery6.sql | SqlQuery
```sql
SELECT ORDERS.BILLADDR1 AS billaddr1,
       ORDERS.BILLADDR2 AS billaddr2,
       ORDERS.BILLCITY AS billcity,
       ORDERS.BILLCOUNTRY AS billcountry,
       ORDERS.BILLSTATE AS billstate,
       ORDERS.BILLTOFIRSTNAME AS billtofirstname,
       ORDERS.BILLTOLASTNAME AS billtolastname,
       ORDERS.BILLZIP AS billzip,
       ORDERS.SHIPADDR1 AS shipaddr1,
       ORDERS.SHIPADDR2 AS shipaddr2,
       ORDERS.SHIPCITY AS shipcity,
       ORDERS.SHIPCOUNTRY AS shipcountry,
       ORDERS.SHIPSTATE AS shipstate,
       ORDERS.SHIPTOFIRSTNAME AS shiptofirstname,
       ORDERS.SHIPTOLASTNAME AS shiptolastname,
       ORDERS.SHIPZIP AS shipzip,
       ORDERS.CARDTYPE AS cardtype,
       ORDERS.COURIER AS courier,
       ORDERS.CREDITCARD AS creditcard,
       ORDERS.EXPRDATE AS exprdate,
       ORDERS.LOCALE AS locale,
       ORDERS.ORDERDATE AS orderdate,
       ORDERS.ORDERID AS orderid,
       ORDERS.TOTALPRICE AS totalprice,
       ORDERS.USERID AS userid,
       ORDERSTATUS.STATUS AS status
FROM {{schema}}.ORDERS AS ORDERS
INNER JOIN {{schema}}.ORDERSTATUS AS ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
WHERE ORDERS.ORDERID = @orderId
```

FILE: GetOrdersByUsernameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    public static IQuery GetOrdersByUsername(ISession session, string username)
    {
        return session.CreateSQLQuery(
            """
            SELECT ORDERS.BILLADDR1 AS billaddr1,
                   ORDERS.BILLADDR2 AS billaddr2,
                   ORDERS.BILLCITY AS billcity,
                   ORDERS.BILLCOUNTRY AS billcountry,
                   ORDERS.BILLSTATE AS billstate,
                   ORDERS.BILLTOFIRSTNAME AS billtofirstname,
                   ORDERS.BILLTOLASTNAME AS billtolastname,
                   ORDERS.BILLZIP AS billzip,
                   ORDERS.SHIPADDR1 AS shipaddr1,
                   ORDERS.SHIPADDR2 AS shipaddr2,
                   ORDERS.SHIPCITY AS shipcity,
                   ORDERS.SHIPCOUNTRY AS shipcountry,
                   ORDERS.SHIPSTATE AS shipstate,
                   ORDERS.SHIPTOFIRSTNAME AS shiptofirstname,
                   ORDERS.SHIPTOLASTNAME AS shiptolastname,
                   ORDERS.SHIPZIP AS shipzip,
                   ORDERS.CARDTYPE AS cardtype,
                   ORDERS.COURIER AS courier,
                   ORDERS.CREDITCARD AS creditcard,
                   ORDERS.EXPRDATE AS exprdate,
                   ORDERS.LOCALE AS locale,
                   ORDERS.ORDERDATE AS orderdate,
                   ORDERS.ORDERID AS orderid,
                   ORDERS.TOTALPRICE AS totalprice,
                   ORDERS.USERID AS userid,
                   ORDERSTATUS.STATUS AS status
            FROM {{schema}}.ORDERS AS ORDERS
            INNER JOIN {{schema}}.ORDERSTATUS AS ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
            WHERE ORDERS.USERID = :username
            ORDER BY ORDERS.ORDERDATE ASC
            """)
            .AddEntity(typeof(Order))
            .SetParameter("username", username);
    }
}
```

FILE: SqlQuery7.sql | SqlQuery
```sql
SELECT ORDERS.BILLADDR1 AS billaddr1,
       ORDERS.BILLADDR2 AS billaddr2,
       ORDERS.BILLCITY AS billcity,
       ORDERS.BILLCOUNTRY AS billcountry,
       ORDERS.BILLSTATE AS billstate,
       ORDERS.BILLTOFIRSTNAME AS billtofirstname,
       ORDERS.BILLTOLASTNAME AS billtolastname,
       ORDERS.BILLZIP AS billzip,
       ORDERS.SHIPADDR1 AS shipaddr1,
       ORDERS.SHIPADDR2 AS shipaddr2,
       ORDERS.SHIPCITY AS shipcity,
       ORDERS.SHIPCOUNTRY AS shipcountry,
       ORDERS.SHIPSTATE AS shipstate,
       ORDERS.SHIPTOFIRSTNAME AS shiptofirstname,
       ORDERS.SHIPTOLASTNAME AS shiptolastname,
       ORDERS.SHIPZIP AS shipzip,
       ORDERS.CARDTYPE AS cardtype,
       ORDERS.COURIER AS courier,
       ORDERS.CREDITCARD AS creditcard,
       ORDERS.EXPRDATE AS exprdate,
       ORDERS.LOCALE AS locale,
       ORDERS.ORDERDATE AS orderdate,
       ORDERS.ORDERID AS orderid,
       ORDERS.TOTALPRICE AS totalprice,
       ORDERS.USERID AS userid,
       ORDERSTATUS.STATUS AS status
FROM {{schema}}.ORDERS AS ORDERS
INNER JOIN {{schema}}.ORDERSTATUS AS ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
WHERE ORDERS.USERID = @username
ORDER BY ORDERS.ORDERDATE ASC
```

FILE: GetProductQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
    public static IQuery GetProduct(ISession session, string productId)
    {
        return session.CreateQuery(
            """
            from Product PRODUCT
            where PRODUCT.productId = :productId
            """)
            .SetParameter("productId", productId);
    }
}
```

FILE: HqlQuery4.hql | HqlQuery
```hql
from Product PRODUCT
where PRODUCT.productId = :productId
```

FILE: GetProductLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class GetProductLinqQuery
{
    public static IQueryable<Product> GetProduct(ISession session, string productId)
    {
        return session.Query<Product>()
            .Where(PRODUCT => PRODUCT.productId == productId);
    }
}
```

FILE: GetProductListByCategoryQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
    public static IQuery GetProductListByCategory(ISession session, string categoryId)
    {
        return session.CreateQuery(
            """
            from Product PRODUCT
            where PRODUCT.categoryId = :categoryId
            """)
            .SetParameter("categoryId", categoryId);
    }
}
```

FILE: HqlQuery5.hql | HqlQuery
```hql
from Product PRODUCT
where PRODUCT.categoryId = :categoryId
```

FILE: GetProductListByCategoryLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryLinqQuery
{
    public static IQueryable<Product> GetProductListByCategory(ISession session, string categoryId)
    {
        return session.Query<Product>()
            .Where(PRODUCT => PRODUCT.categoryId == categoryId);
    }
}
```

FILE: SearchProductListQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
    public static IQuery SearchProductList(ISession session, string keywords)
    {
        return session.CreateQuery(
            """
            from Product PRODUCT
            where lower(PRODUCT.name) like :keywords
            """)
            .SetParameter("keywords", keywords);
    }
}
```

FILE: HqlQuery6.hql | HqlQuery
```hql
from Product PRODUCT
where lower(PRODUCT.name) like :keywords
```

FILE: SearchProductListLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListLinqQuery
{
    public static IQueryable<Product> SearchProductList(ISession session, string keywords)
    {
        return session.Query<Product>()
            .Where(PRODUCT => PRODUCT.name.ToLower().Like(keywords));
    }
}
```

FILE: GetSequenceQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    public static IQuery GetSequence(ISession session, string name)
    {
        return session.CreateQuery(
            """
            from Sequence SEQUENCE
            where SEQUENCE.name = :name
            """)
            .SetParameter("name", name);
    }
}
```

FILE: HqlQuery7.hql | HqlQuery
```hql
from Sequence SEQUENCE
where SEQUENCE.name = :name
```

FILE: GetSequenceLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceLinqQuery
{
    public static IQueryable<Sequence> GetSequence(ISession session, string name)
    {
        return session.Query<Sequence>()
            .Where(SEQUENCE => SEQUENCE.name == name);
    }
}
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The source's primitive int properties receive 0 when a joined nullable integer is NULL; item supplier and the inventory quantity supplied for GetItemListByProduct are selected with ISNULL(..., 0) to keep that behavior.",
    "Account.listOption and Account.bannerOption are booleans in the source while profile stores nullable integers; the native SQL converts non-null values to bit and NULL to false, matching the source boolean mapping.",
    "The input supplies no entity for signon, profile, bannerdata, inventory or orderstatus; GetAccountByUsername, GetAccountByUsernameAndPassword, GetItemListByProduct, GetItem, GetInventoryQuantity, GetOrder and GetOrdersByUsername therefore use native SQL, returning whole entities through AddEntity where the caller requires entities.",
    "Account, Item and Order mappings include joined columns that are absent from their root tables; those mappings are used by the corresponding native SQL queries with matching column aliases, and the session factory performs no schema validation.",
    "Order.status is read from orderstatus through the source inner join; the application maintains one orderstatus row per order, so an order has at most one status row for GetOrder and GetOrdersByUsername.",
    "The source query getSequence is not in the caller list but is translated and corrected to return Sequence entities.",
    "SqlQuery files show T-SQL @parameters; the C# native queries use NHibernate :parameters, which NHibernate substitutes for the provider."
  ]
}
```