FILE: Account.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Account
{
    public virtual string username { get; set; } = null!;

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

FILE: Account.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">
    <class name="Account" table="account" schema="{{schema}}">
        <id name="username" type="AnsiString">
            <column name="userid" length="80" />
            <generator class="assigned" />
        </id>
        <property name="email" not-null="true" type="AnsiString" length="80" />
        <property name="firstName" column="firstname" not-null="true" type="AnsiString" length="80" />
        <property name="lastName" column="lastname" not-null="true" type="AnsiString" length="80" />
        <property name="status" not-null="false" type="AnsiString" length="2" />
        <property name="address1" column="addr1" not-null="true" type="AnsiString" length="80" />
        <property name="address2" column="addr2" not-null="false" type="AnsiString" length="40" />
        <property name="city" not-null="true" type="AnsiString" length="80" />
        <property name="state" not-null="true" type="AnsiString" length="80" />
        <property name="zip" not-null="true" type="AnsiString" length="20" />
        <property name="country" not-null="true" type="AnsiString" length="20" />
        <property name="phone" not-null="true" type="AnsiString" length="80" />
        <join table="signon" schema="{{schema}}">
            <key column="username" />
            <property name="password" column="password" not-null="true" type="AnsiString" length="25" />
        </join>
        <join table="profile" schema="{{schema}}">
            <key column="userid" />
            <property name="languagePreference" column="langpref" not-null="true" type="AnsiString" length="80" />
            <property name="favouriteCategoryId" column="favcategory" not-null="false" type="AnsiString" length="30" />
            <property name="listOption" column="mylistopt" type="Boolean" />
            <property name="bannerOption" column="banneropt" type="Boolean" />
        </join>
    </class>
</hibernate-mapping>
```

FILE: Category.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Category
{
    private string _categoryId = null!;

    public virtual string categoryId
    {
        get => _categoryId;
        set => _categoryId = TrimLikeJava(value);
    }

    public virtual string? name { get; set; }

    public virtual string? description { get; set; }

    private static string TrimLikeJava(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return value;
        }

        int start = 0;
        int end = value.Length;
        while (start < end && value[start] <= ' ')
        {
            start++;
        }

        while (end > start && value[end - 1] <= ' ')
        {
            end--;
        }

        return value.Substring(start, end - start);
    }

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
    private string _itemId = null!;

    public virtual string itemId
    {
        get => _itemId;
        set => _itemId = TrimLikeJava(value);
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

    public virtual int quantity { get; set; }

    public virtual Product? product { get; set; }

    private static string TrimLikeJava(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return value;
        }

        int start = 0;
        int end = value.Length;
        while (start < end && value[start] <= ' ')
        {
            start++;
        }

        while (end > start && value[end - 1] <= ' ')
        {
            end--;
        }

        return value.Substring(start, end - start);
    }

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
        <many-to-one name="product" class="Product" column="productid" />
        <join table="inventory" schema="{{schema}}" optional="true">
            <key column="itemid" />
            <property name="quantity" column="qty" type="Int32" />
        </join>
    </class>
</hibernate-mapping>
```

FILE: LineItem.cs | CSharpEntity
```csharp
using System;

namespace org.mybatis.jpetstore.domain;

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
    </class>
</hibernate-mapping>
```

FILE: Product.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Product
{
    private string _productId = null!;

    public virtual string productId
    {
        get => _productId;
        set => _productId = TrimLikeJava(value);
    }

    public virtual string? categoryId { get; set; }

    public virtual string? name { get; set; }

    public virtual string? description { get; set; }

    private static string TrimLikeJava(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return value;
        }

        int start = 0;
        int end = value.Length;
        while (start < end && value[start] <= ' ')
        {
            start++;
        }

        while (end > start && value[end - 1] <= ' ')
        {
            end--;
        }

        return value.Substring(start, end - start);
    }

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

FILE: GetAccountByUsernameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameQuery
{
    public static IQuery GetAccountByUsername(ISession session, string username)
    {
        return session.CreateSQLQuery(
            """
            SELECT SIGNON.USERNAME AS username, ACCOUNT.EMAIL AS email, ACCOUNT.FIRSTNAME AS firstName, ACCOUNT.LASTNAME AS lastName, ACCOUNT.STATUS AS status, ACCOUNT.ADDR1 AS address1, ACCOUNT.ADDR2 AS address2, ACCOUNT.CITY AS city, ACCOUNT.STATE AS state, ACCOUNT.ZIP AS zip, ACCOUNT.COUNTRY AS country, ACCOUNT.PHONE AS phone, PROFILE.LANGPREF AS languagePreference, PROFILE.FAVCATEGORY AS favouriteCategoryId, CAST(CASE WHEN PROFILE.MYLISTOPT <> 0 THEN 1 ELSE 0 END AS bit) AS listOption, CAST(CASE WHEN PROFILE.BANNEROPT <> 0 THEN 1 ELSE 0 END AS bit) AS bannerOption, BANNERDATA.BANNERNAME AS bannerName
            FROM {{schema}}.ACCOUNT AS ACCOUNT
            INNER JOIN {{schema}}.SIGNON SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
            INNER JOIN {{schema}}.PROFILE PROFILE ON PROFILE.USERID = ACCOUNT.USERID
            INNER JOIN {{schema}}.BANNERDATA BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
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
            .SetResultTransformer(Transformers.AliasToBean<Account>());
    }
}
```

FILE: GetAccountByUsername.sql | SqlQuery
```sql
SELECT SIGNON.USERNAME AS username, ACCOUNT.EMAIL AS email, ACCOUNT.FIRSTNAME AS firstName, ACCOUNT.LASTNAME AS lastName, ACCOUNT.STATUS AS status, ACCOUNT.ADDR1 AS address1, ACCOUNT.ADDR2 AS address2, ACCOUNT.CITY AS city, ACCOUNT.STATE AS state, ACCOUNT.ZIP AS zip, ACCOUNT.COUNTRY AS country, ACCOUNT.PHONE AS phone, PROFILE.LANGPREF AS languagePreference, PROFILE.FAVCATEGORY AS favouriteCategoryId, CAST(CASE WHEN PROFILE.MYLISTOPT <> 0 THEN 1 ELSE 0 END AS bit) AS listOption, CAST(CASE WHEN PROFILE.BANNEROPT <> 0 THEN 1 ELSE 0 END AS bit) AS bannerOption, BANNERDATA.BANNERNAME AS bannerName
FROM {{schema}}.ACCOUNT AS ACCOUNT
INNER JOIN {{schema}}.SIGNON SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = @username
```

FILE: GetAccountByUsernameAndPasswordQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static IQuery GetAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        return session.CreateSQLQuery(
            """
            SELECT SIGNON.USERNAME AS username, ACCOUNT.EMAIL AS email, ACCOUNT.FIRSTNAME AS firstName, ACCOUNT.LASTNAME AS lastName, ACCOUNT.STATUS AS status, ACCOUNT.ADDR1 AS address1, ACCOUNT.ADDR2 AS address2, ACCOUNT.CITY AS city, ACCOUNT.STATE AS state, ACCOUNT.ZIP AS zip, ACCOUNT.COUNTRY AS country, ACCOUNT.PHONE AS phone, PROFILE.LANGPREF AS languagePreference, PROFILE.FAVCATEGORY AS favouriteCategoryId, CAST(CASE WHEN PROFILE.MYLISTOPT <> 0 THEN 1 ELSE 0 END AS bit) AS listOption, CAST(CASE WHEN PROFILE.BANNEROPT <> 0 THEN 1 ELSE 0 END AS bit) AS bannerOption, BANNERDATA.BANNERNAME AS bannerName
            FROM {{schema}}.ACCOUNT AS ACCOUNT
            INNER JOIN {{schema}}.SIGNON SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
            INNER JOIN {{schema}}.PROFILE PROFILE ON PROFILE.USERID = ACCOUNT.USERID
            INNER JOIN {{schema}}.BANNERDATA BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
            WHERE ACCOUNT.USERID = :username AND SIGNON.PASSWORD = :password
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
            .SetResultTransformer(Transformers.AliasToBean<Account>());
    }
}
```

FILE: GetAccountByUsernameAndPassword.sql | SqlQuery
```sql
SELECT SIGNON.USERNAME AS username, ACCOUNT.EMAIL AS email, ACCOUNT.FIRSTNAME AS firstName, ACCOUNT.LASTNAME AS lastName, ACCOUNT.STATUS AS status, ACCOUNT.ADDR1 AS address1, ACCOUNT.ADDR2 AS address2, ACCOUNT.CITY AS city, ACCOUNT.STATE AS state, ACCOUNT.ZIP AS zip, ACCOUNT.COUNTRY AS country, ACCOUNT.PHONE AS phone, PROFILE.LANGPREF AS languagePreference, PROFILE.FAVCATEGORY AS favouriteCategoryId, CAST(CASE WHEN PROFILE.MYLISTOPT <> 0 THEN 1 ELSE 0 END AS bit) AS listOption, CAST(CASE WHEN PROFILE.BANNEROPT <> 0 THEN 1 ELSE 0 END AS bit) AS bannerOption, BANNERDATA.BANNERNAME AS bannerName
FROM {{schema}}.ACCOUNT AS ACCOUNT
INNER JOIN {{schema}}.SIGNON SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = @username AND SIGNON.PASSWORD = @password
```

FILE: GetCategoryQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;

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
            .SetParameter("categoryId", categoryId, NHibernateUtil.String);
    }
}
```

FILE: GetCategory.hql | HqlQuery
```hql
from Category CATEGORY
where CATEGORY.categoryId = :categoryId
```

FILE: GetCategoryListQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;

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

FILE: GetCategoryList.hql | HqlQuery
```hql
from Category CATEGORY
```

FILE: GetItemListByProductQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    public static IQuery GetItemListByProduct(ISession session, string productId)
    {
        return session.CreateSQLQuery(
            """
            SELECT I.ITEMID AS itemId, I.LISTPRICE AS listPrice, I.UNITCOST AS unitCost, COALESCE(I.SUPPLIER, 0) AS supplierId, I.STATUS AS status, I.ATTR1 AS attribute1, I.ATTR2 AS attribute2, I.ATTR3 AS attribute3, I.ATTR4 AS attribute4, I.ATTR5 AS attribute5
            FROM {{schema}}.ITEM AS I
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
            .SetResultTransformer(Transformers.AliasToBean<Item>());
    }
}
```

FILE: GetItemListByProduct.sql | SqlQuery
```sql
SELECT I.ITEMID AS itemId, I.LISTPRICE AS listPrice, I.UNITCOST AS unitCost, COALESCE(I.SUPPLIER, 0) AS supplierId, I.STATUS AS status, I.ATTR1 AS attribute1, I.ATTR2 AS attribute2, I.ATTR3 AS attribute3, I.ATTR4 AS attribute4, I.ATTR5 AS attribute5
FROM {{schema}}.ITEM AS I
INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
WHERE I.PRODUCTID = @productId
```

FILE: GetItemQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    public static IQuery GetItem(ISession session, string itemId)
    {
        return session.CreateSQLQuery(
            """
            SELECT I.ITEMID AS itemId, I.LISTPRICE AS listPrice, I.UNITCOST AS unitCost, COALESCE(I.SUPPLIER, 0) AS supplierId, I.STATUS AS status, I.ATTR1 AS attribute1, I.ATTR2 AS attribute2, I.ATTR3 AS attribute3, I.ATTR4 AS attribute4, I.ATTR5 AS attribute5, V.QTY AS quantity
            FROM {{schema}}.ITEM AS I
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
            .SetResultTransformer(Transformers.AliasToBean<Item>());
    }
}
```

FILE: GetItem.sql | SqlQuery
```sql
SELECT I.ITEMID AS itemId, I.LISTPRICE AS listPrice, I.UNITCOST AS unitCost, COALESCE(I.SUPPLIER, 0) AS supplierId, I.STATUS AS status, I.ATTR1 AS attribute1, I.ATTR2 AS attribute2, I.ATTR3 AS attribute3, I.ATTR4 AS attribute4, I.ATTR5 AS attribute5, V.QTY AS quantity
FROM {{schema}}.ITEM AS I
INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID
INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
WHERE I.ITEMID = @itemId
```

FILE: GetInventoryQuantityQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;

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
            .AddScalar("value", NHibernateUtil.Int32)
            .SetParameter("itemId", itemId, NHibernateUtil.String);
    }
}
```

FILE: GetInventoryQuantity.sql | SqlQuery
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
            .SetParameter("orderId", orderId, NHibernateUtil.Int32);
    }
}
```

FILE: GetLineItemsByOrderId.hql | HqlQuery
```hql
from LineItem LINEITEM
where LINEITEM.orderId = :orderId
```

FILE: GetOrderQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    public static IQuery GetOrder(ISession session, int orderId)
    {
        return session.CreateSQLQuery(
            """
            SELECT ORDERS.BILLADDR1 AS billAddress1, ORDERS.BILLADDR2 AS billAddress2, ORDERS.BILLCITY AS billCity, ORDERS.BILLCOUNTRY AS billCountry, ORDERS.BILLSTATE AS billState, ORDERS.BILLTOFIRSTNAME AS billToFirstName, ORDERS.BILLTOLASTNAME AS billToLastName, ORDERS.BILLZIP AS billZip, ORDERS.SHIPADDR1 AS shipAddress1, ORDERS.SHIPADDR2 AS shipAddress2, ORDERS.SHIPCITY AS shipCity, ORDERS.SHIPCOUNTRY AS shipCountry, ORDERS.SHIPSTATE AS shipState, ORDERS.SHIPTOFIRSTNAME AS shipToFirstName, ORDERS.SHIPTOLASTNAME AS shipToLastName, ORDERS.SHIPZIP AS shipZip, ORDERS.CARDTYPE AS cardType, ORDERS.COURIER AS courier, ORDERS.CREDITCARD AS creditCard, ORDERS.EXPRDATE AS expiryDate, ORDERS.LOCALE AS locale, ORDERS.ORDERDATE AS orderDate, ORDERS.ORDERID AS orderId, ORDERS.TOTALPRICE AS totalPrice, ORDERS.USERID AS username, ORDERSTATUS.STATUS AS status
            FROM {{schema}}.ORDERS AS ORDERS
            INNER JOIN {{schema}}.ORDERSTATUS ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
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
            .AddScalar("orderDate", NHibernateUtil.Date)
            .AddScalar("orderId", NHibernateUtil.Int32)
            .AddScalar("totalPrice", NHibernateUtil.Decimal)
            .AddScalar("username", NHibernateUtil.String)
            .AddScalar("status", NHibernateUtil.String)
            .SetParameter("orderId", orderId, NHibernateUtil.Int32)
            .SetResultTransformer(Transformers.AliasToBean<Order>());
    }
}
```

FILE: GetOrder.sql | SqlQuery
```sql
SELECT ORDERS.BILLADDR1 AS billAddress1, ORDERS.BILLADDR2 AS billAddress2, ORDERS.BILLCITY AS billCity, ORDERS.BILLCOUNTRY AS billCountry, ORDERS.BILLSTATE AS billState, ORDERS.BILLTOFIRSTNAME AS billToFirstName, ORDERS.BILLTOLASTNAME AS billToLastName, ORDERS.BILLZIP AS billZip, ORDERS.SHIPADDR1 AS shipAddress1, ORDERS.SHIPADDR2 AS shipAddress2, ORDERS.SHIPCITY AS shipCity, ORDERS.SHIPCOUNTRY AS shipCountry, ORDERS.SHIPSTATE AS shipState, ORDERS.SHIPTOFIRSTNAME AS shipToFirstName, ORDERS.SHIPTOLASTNAME AS shipToLastName, ORDERS.SHIPZIP AS shipZip, ORDERS.CARDTYPE AS cardType, ORDERS.COURIER AS courier, ORDERS.CREDITCARD AS creditCard, ORDERS.EXPRDATE AS expiryDate, ORDERS.LOCALE AS locale, ORDERS.ORDERDATE AS orderDate, ORDERS.ORDERID AS orderId, ORDERS.TOTALPRICE AS totalPrice, ORDERS.USERID AS username, ORDERSTATUS.STATUS AS status
FROM {{schema}}.ORDERS AS ORDERS
INNER JOIN {{schema}}.ORDERSTATUS ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
WHERE ORDERS.ORDERID = @orderId
```

FILE: GetOrdersByUsernameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Transform;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    public static IQuery GetOrdersByUsername(ISession session, string username)
    {
        return session.CreateSQLQuery(
            """
            SELECT ORDERS.BILLADDR1 AS billAddress1, ORDERS.BILLADDR2 AS billAddress2, ORDERS.BILLCITY AS billCity, ORDERS.BILLCOUNTRY AS billCountry, ORDERS.BILLSTATE AS billState, ORDERS.BILLTOFIRSTNAME AS billToFirstName, ORDERS.BILLTOLASTNAME AS billToLastName, ORDERS.BILLZIP AS billZip, ORDERS.SHIPADDR1 AS shipAddress1, ORDERS.SHIPADDR2 AS shipAddress2, ORDERS.SHIPCITY AS shipCity, ORDERS.SHIPCOUNTRY AS shipCountry, ORDERS.SHIPSTATE AS shipState, ORDERS.SHIPTOFIRSTNAME AS shipToFirstName, ORDERS.SHIPTOLASTNAME AS shipToLastName, ORDERS.SHIPZIP AS shipZip, ORDERS.CARDTYPE AS cardType, ORDERS.COURIER AS courier, ORDERS.CREDITCARD AS creditCard, ORDERS.EXPRDATE AS expiryDate, ORDERS.LOCALE AS locale, ORDERS.ORDERDATE AS orderDate, ORDERS.ORDERID AS orderId, ORDERS.TOTALPRICE AS totalPrice, ORDERS.USERID AS username, ORDERSTATUS.STATUS AS status
            FROM {{schema}}.ORDERS AS ORDERS
            INNER JOIN {{schema}}.ORDERSTATUS ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
            WHERE ORDERS.USERID = :username
            ORDER BY ORDERS.ORDERDATE ASC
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
            .AddScalar("orderDate", NHibernateUtil.Date)
            .AddScalar("orderId", NHibernateUtil.Int32)
            .AddScalar("totalPrice", NHibernateUtil.Decimal)
            .AddScalar("username", NHibernateUtil.String)
            .AddScalar("status", NHibernateUtil.String)
            .SetParameter("username", username, NHibernateUtil.String)
            .SetResultTransformer(Transformers.AliasToBean<Order>());
    }
}
```

FILE: GetOrdersByUsername.sql | SqlQuery
```sql
SELECT ORDERS.BILLADDR1 AS billAddress1, ORDERS.BILLADDR2 AS billAddress2, ORDERS.BILLCITY AS billCity, ORDERS.BILLCOUNTRY AS billCountry, ORDERS.BILLSTATE AS billState, ORDERS.BILLTOFIRSTNAME AS billToFirstName, ORDERS.BILLTOLASTNAME AS billToLastName, ORDERS.BILLZIP AS billZip, ORDERS.SHIPADDR1 AS shipAddress1, ORDERS.SHIPADDR2 AS shipAddress2, ORDERS.SHIPCITY AS shipCity, ORDERS.SHIPCOUNTRY AS shipCountry, ORDERS.SHIPSTATE AS shipState, ORDERS.SHIPTOFIRSTNAME AS shipToFirstName, ORDERS.SHIPTOLASTNAME AS shipToLastName, ORDERS.SHIPZIP AS shipZip, ORDERS.CARDTYPE AS cardType, ORDERS.COURIER AS courier, ORDERS.CREDITCARD AS creditCard, ORDERS.EXPRDATE AS expiryDate, ORDERS.LOCALE AS locale, ORDERS.ORDERDATE AS orderDate, ORDERS.ORDERID AS orderId, ORDERS.TOTALPRICE AS totalPrice, ORDERS.USERID AS username, ORDERSTATUS.STATUS AS status
FROM {{schema}}.ORDERS AS ORDERS
INNER JOIN {{schema}}.ORDERSTATUS ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
WHERE ORDERS.USERID = @username
ORDER BY ORDERS.ORDERDATE ASC
```

FILE: GetProductQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;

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
            .SetParameter("productId", productId, NHibernateUtil.String);
    }
}
```

FILE: GetProduct.hql | HqlQuery
```hql
from Product PRODUCT
where PRODUCT.productId = :productId
```

FILE: GetProductListByCategoryQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;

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
            .SetParameter("categoryId", categoryId, NHibernateUtil.String);
    }
}
```

FILE: GetProductListByCategory.hql | HqlQuery
```hql
from Product PRODUCT
where PRODUCT.categoryId = :categoryId
```

FILE: SearchProductListQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;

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
            .SetParameter("keywords", keywords, NHibernateUtil.String);
    }
}
```

FILE: SearchProductList.hql | HqlQuery
```hql
from Product PRODUCT
where lower(PRODUCT.name) like :keywords
```

FILE: GetSequenceQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;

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
            .SetParameter("name", name, NHibernateUtil.String);
    }
}
```

FILE: GetSequence.hql | HqlQuery
```hql
from Sequence SEQUENCE
where SEQUENCE.name = :name
```

REPORT:
```json
{
  "model": "Claude Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder with the e-mail address of the user's account; it was ignored and not used.",
    "The interface supplied a description of its environment (working directory, operating system, shell, current date, model name); only the model name was used, for this report.",
    "The translation of the rule-based program and its records, as given in the message itself (the program reported 'database catalog: Reached')."
  ],
  "assumptions": [
    "Nothing in this answer was compiled or run; no tool was used, and no rows were compared.",
    "The program's HQL selected columns, so each row came back as an object array. The task says these queries return whole entities, so GetCategory, GetCategoryList, GetLineItemsByOrderId, GetProduct, GetProductListByCategory, SearchProductList and GetSequence were rewritten as 'from Entity alias where ...' and now return instances of the mapped class.",
    "The program wrote two files for one query (an HQL method and a LINQ method of the same name, the LINQ one returning a non-generic IQueryable of an anonymous projection). The LINQ files were removed, so that there is one query file per query.",
    "The HQL files are named MethodName.hql as the task states, and the SQL files MethodName.sql; the program had named them HqlQuery*.hql and SqlQuery*.sql. The .sql files write parameters as @name, as the program did; the C# text handed to CreateSQLQuery writes them as :name.",
    "GetAccountByUsername, GetAccountByUsernameAndPassword, GetItemListByProduct, GetItem, GetOrder and GetOrdersByUsername stay native SQL, as the program wrote them. Every selected column is now aliased to its property name and typed with AddScalar, and Transformers.AliasToBean turns each row into a new instance of Account, Item or Order. These instances are not attached to the session.",
    "GetOrder and GetOrdersByUsername: an order joined with several ORDERSTATUS rows gives several rows that differ in status, as in the source; one new Order instance per row keeps them apart, which an entity loaded by its key could not do.",
    "GetAccountByUsername and GetAccountByUsernameAndPassword: username is read from SIGNON.USERNAME, as in the source, and not from ACCOUNT.USERID; the two can differ in case or trailing blanks under the case-insensitive collation.",
    "Account.listOption and Account.bannerOption are boolean in the source and int columns in PROFILE. MyBatis reads them with getBoolean (non-zero is true, NULL leaves false); the SQL computes CAST(CASE WHEN col <> 0 THEN 1 ELSE 0 END AS bit) to give the same values.",
    "Item.supplierId is a primitive int in the source and ITEM.SUPPLIER is nullable; MyBatis leaves 0 for NULL, so the SQL selects COALESCE(I.SUPPLIER, 0).",
    "GetItemListByProduct and GetItem: the source maps the aliases \"product.productId\", \"product.name\", \"product.description\" and \"product.categoryId\" into the nested Item.product. AliasToBean cannot fill a nested object, so those four columns are not selected and Item.product stays null in these results. The fields the caller reads do not include product. The join with PRODUCT is kept, so the rows are the same.",
    "GetItemListByProduct does not select the quantity, as in the source; Item.quantity stays 0 there.",
    "GetInventoryQuantity returns one scalar column 'value' typed Int32; NHibernate returns each row of a single-column query as the value itself, not as an array of one element.",
    "String parameters are bound with NHibernateUtil.String (nvarchar(4000)), because the Microsoft JDBC driver sends String parameters as Unicode by default (sendStringParametersAsUnicode=true). This keeps the comparison rules of the source, including the significance of trailing blanks in the LIKE pattern of SearchProductList. It assumes the Java caller uses the driver defaults.",
    "GetOrdersByUsername keeps ORDER BY ORDERDATE only, as the source does; the order of rows with the same order date is undefined in the source and in the translation.",
    "Order.orderDate is LocalDateTime in the source over a date column; it is DateTime? read with the Date type, a date at midnight.",
    "The setters of Category.categoryId, Item.itemId and Product.productId trim their value as the Java setters do (String.trim, characters up to U+0020 at both ends). NHibernate does not flush in the caller's sessions (no transaction), so the trimmed identifier is not checked against the key.",
    "Account: the program generated nothing for it (Failure: no primary key). Account.cs and Account.hbm.xml were written by hand: table account with id username on userid, password in a join to signon, and languagePreference, favouriteCategoryId, listOption and bannerOption in a join to profile. bannerName has no mapping, because BANNERDATA is reached through PROFILE.FAVCATEGORY and not through the key. The account queries do not depend on this mapping.",
    "LineItem.hbm.xml: the property 'total' was removed from the mapping; LINEITEM has no such column, and selecting the whole entity would fail on it. total stays on the class as an unmapped property and is null, as in the source when item is null. LineItem.item stays unmapped.",
    "LineItem.cs: the [Serializable] attribute of the program was removed, because the task asks for entity classes with no attributes; NHibernate does not require it for a composite id.",
    "Item.hbm.xml was corrected to the columns of the DDL (supplier, attr1 to attr5) and quantity was moved to an optional join to inventory. Order.hbm.xml was corrected to userid, shipaddr1, shipaddr2, billaddr1, billaddr2 and exprdate, and 'status' was removed from the mapping (it is a column of ORDERSTATUS, not of ORDERS). The program had mapped these properties to columns that do not exist. Order.lineItems stays unmapped.",
    "Category, Product and Sequence mappings stand as the program wrote them; table names, columns, types, lengths, nullability and keys come from the DDL in the task (the program's 'Supplied' records).",
    "getSequence is not in the list of queries the caller runs; it is kept with the parameter 'name' (string), the property of the Sequence argument that the source statement reads as #{name}.",
    "Not translated, because the mapper XML of the input holds no statement for them although the mapper interfaces declare them: insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, updateInventoryQuantity, insertLineItem, insertOrder, insertOrderStatus, updateSequence.",
    "Not translated, because they are not data access or depend on classes the input does not hold (Cart, CartItem): the constructor LineItem(int, CartItem), Order.initOrder, Order.addLineItem, Order.getFormattedOrderDate, the toString methods, and the initializer of Order.lineItems.",
    "The <cache/> elements of the mappers (second-level cache) were dropped, as the program recorded; they do not change which rows a query returns.",
    "The tables SUPPLIER, SIGNON, PROFILE, BANNERDATA, ORDERSTATUS and INVENTORY have no entity class in the input; they are reached through native SQL or through the joins of the Account and Item mappings.",
    "The namespace of the classes is org.mybatis.jpetstore.domain, the package of the input; property names keep the camelCase spelling of the Java fields, which is also the spelling of the fields the caller reads."
  ]
}
```