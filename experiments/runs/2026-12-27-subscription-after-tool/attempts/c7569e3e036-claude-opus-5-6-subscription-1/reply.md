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
            <property name="listOption" column="mylistopt" not-null="false" type="Boolean" />
            <property name="bannerOption" column="banneropt" not-null="false" type="Boolean" />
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
        set => _categoryId = value.Trim();
    }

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
    private string _itemId = null!;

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
        <many-to-one name="product" class="Product" column="productid" />
        <join table="inventory" schema="{{schema}}" inverse="true" optional="true">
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

[Serializable]
public class LineItem
{
    public virtual int orderId { get; set; }

    public virtual int lineNumber { get; set; }

    public virtual int quantity { get; set; }

    public virtual string? itemId { get; set; }

    public virtual decimal? unitPrice { get; set; }

    public virtual Item? item { get; set; }

    public virtual decimal? total => item?.listPrice * quantity;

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

    public virtual IList<LineItem>? lineItems { get; set; } = new List<LineItem>();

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
        set => _productId = value.Trim();
    }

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
        .AddScalar("username", NHibernateUtil.AnsiString)
        .AddScalar("email", NHibernateUtil.AnsiString)
        .AddScalar("firstName", NHibernateUtil.AnsiString)
        .AddScalar("lastName", NHibernateUtil.AnsiString)
        .AddScalar("status", NHibernateUtil.AnsiString)
        .AddScalar("address1", NHibernateUtil.AnsiString)
        .AddScalar("address2", NHibernateUtil.AnsiString)
        .AddScalar("city", NHibernateUtil.AnsiString)
        .AddScalar("state", NHibernateUtil.AnsiString)
        .AddScalar("zip", NHibernateUtil.AnsiString)
        .AddScalar("country", NHibernateUtil.AnsiString)
        .AddScalar("phone", NHibernateUtil.AnsiString)
        .AddScalar("languagePreference", NHibernateUtil.AnsiString)
        .AddScalar("favouriteCategoryId", NHibernateUtil.AnsiString)
        .AddScalar("listOption", NHibernateUtil.Boolean)
        .AddScalar("bannerOption", NHibernateUtil.Boolean)
        .AddScalar("bannerName", NHibernateUtil.AnsiString)
        .SetString("username", username)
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
        .AddScalar("username", NHibernateUtil.AnsiString)
        .AddScalar("email", NHibernateUtil.AnsiString)
        .AddScalar("firstName", NHibernateUtil.AnsiString)
        .AddScalar("lastName", NHibernateUtil.AnsiString)
        .AddScalar("status", NHibernateUtil.AnsiString)
        .AddScalar("address1", NHibernateUtil.AnsiString)
        .AddScalar("address2", NHibernateUtil.AnsiString)
        .AddScalar("city", NHibernateUtil.AnsiString)
        .AddScalar("state", NHibernateUtil.AnsiString)
        .AddScalar("zip", NHibernateUtil.AnsiString)
        .AddScalar("country", NHibernateUtil.AnsiString)
        .AddScalar("phone", NHibernateUtil.AnsiString)
        .AddScalar("languagePreference", NHibernateUtil.AnsiString)
        .AddScalar("favouriteCategoryId", NHibernateUtil.AnsiString)
        .AddScalar("listOption", NHibernateUtil.Boolean)
        .AddScalar("bannerOption", NHibernateUtil.Boolean)
        .AddScalar("bannerName", NHibernateUtil.AnsiString)
        .SetString("username", username)
        .SetString("password", password)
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
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
public static IQuery GetCategory(ISession session, string categoryId)
{
    return session.CreateQuery(
        """
        select CATEGORY
        from Category CATEGORY
        where CATEGORY.categoryId = :categoryId
        """)
        .SetString("categoryId", categoryId);
}
}
```

FILE: GetCategory.hql | HqlQuery
```hql
select CATEGORY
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
        select CATEGORY
        from Category CATEGORY
        """);
}
}
```

FILE: GetCategoryList.hql | HqlQuery
```hql
select CATEGORY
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
    return session.CreateQuery(
        """
        select I
        from Item I
        inner join fetch I.product P
        where P.productId = :productId
        """)
        .SetString("productId", productId);
}
}
```

FILE: GetItemListByProduct.hql | HqlQuery
```hql
select I
from Item I
inner join fetch I.product P
where P.productId = :productId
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
    return session.CreateQuery(
        """
        select I
        from Item I
        inner join fetch I.product P
        where I.itemId = :itemId and I.quantity is not null
        """)
        .SetString("itemId", itemId);
}
}
```

FILE: GetItem.hql | HqlQuery
```hql
select I
from Item I
inner join fetch I.product P
where I.itemId = :itemId and I.quantity is not null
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
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
public static IQuery GetLineItemsByOrderId(ISession session, int orderId)
{
    return session.CreateQuery(
        """
        select LINEITEM
        from LineItem LINEITEM
        where LINEITEM.orderId = :orderId
        """)
        .SetParameter("orderId", orderId);
}
}
```

FILE: GetLineItemsByOrderId.hql | HqlQuery
```hql
select LINEITEM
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
        .AddScalar("billAddress1", NHibernateUtil.AnsiString)
        .AddScalar("billAddress2", NHibernateUtil.AnsiString)
        .AddScalar("billCity", NHibernateUtil.AnsiString)
        .AddScalar("billCountry", NHibernateUtil.AnsiString)
        .AddScalar("billState", NHibernateUtil.AnsiString)
        .AddScalar("billToFirstName", NHibernateUtil.AnsiString)
        .AddScalar("billToLastName", NHibernateUtil.AnsiString)
        .AddScalar("billZip", NHibernateUtil.AnsiString)
        .AddScalar("shipAddress1", NHibernateUtil.AnsiString)
        .AddScalar("shipAddress2", NHibernateUtil.AnsiString)
        .AddScalar("shipCity", NHibernateUtil.AnsiString)
        .AddScalar("shipCountry", NHibernateUtil.AnsiString)
        .AddScalar("shipState", NHibernateUtil.AnsiString)
        .AddScalar("shipToFirstName", NHibernateUtil.AnsiString)
        .AddScalar("shipToLastName", NHibernateUtil.AnsiString)
        .AddScalar("shipZip", NHibernateUtil.AnsiString)
        .AddScalar("cardType", NHibernateUtil.AnsiString)
        .AddScalar("courier", NHibernateUtil.AnsiString)
        .AddScalar("creditCard", NHibernateUtil.AnsiString)
        .AddScalar("expiryDate", NHibernateUtil.AnsiString)
        .AddScalar("locale", NHibernateUtil.AnsiString)
        .AddScalar("orderDate", NHibernateUtil.Date)
        .AddScalar("orderId", NHibernateUtil.Int32)
        .AddScalar("totalPrice", NHibernateUtil.Decimal)
        .AddScalar("username", NHibernateUtil.AnsiString)
        .AddScalar("status", NHibernateUtil.AnsiString)
        .SetParameter("orderId", orderId)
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
        .AddScalar("billAddress1", NHibernateUtil.AnsiString)
        .AddScalar("billAddress2", NHibernateUtil.AnsiString)
        .AddScalar("billCity", NHibernateUtil.AnsiString)
        .AddScalar("billCountry", NHibernateUtil.AnsiString)
        .AddScalar("billState", NHibernateUtil.AnsiString)
        .AddScalar("billToFirstName", NHibernateUtil.AnsiString)
        .AddScalar("billToLastName", NHibernateUtil.AnsiString)
        .AddScalar("billZip", NHibernateUtil.AnsiString)
        .AddScalar("shipAddress1", NHibernateUtil.AnsiString)
        .AddScalar("shipAddress2", NHibernateUtil.AnsiString)
        .AddScalar("shipCity", NHibernateUtil.AnsiString)
        .AddScalar("shipCountry", NHibernateUtil.AnsiString)
        .AddScalar("shipState", NHibernateUtil.AnsiString)
        .AddScalar("shipToFirstName", NHibernateUtil.AnsiString)
        .AddScalar("shipToLastName", NHibernateUtil.AnsiString)
        .AddScalar("shipZip", NHibernateUtil.AnsiString)
        .AddScalar("cardType", NHibernateUtil.AnsiString)
        .AddScalar("courier", NHibernateUtil.AnsiString)
        .AddScalar("creditCard", NHibernateUtil.AnsiString)
        .AddScalar("expiryDate", NHibernateUtil.AnsiString)
        .AddScalar("locale", NHibernateUtil.AnsiString)
        .AddScalar("orderDate", NHibernateUtil.Date)
        .AddScalar("orderId", NHibernateUtil.Int32)
        .AddScalar("totalPrice", NHibernateUtil.Decimal)
        .AddScalar("username", NHibernateUtil.AnsiString)
        .AddScalar("status", NHibernateUtil.AnsiString)
        .SetString("username", username)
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
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
public static IQuery GetProduct(ISession session, string productId)
{
    return session.CreateQuery(
        """
        select PRODUCT
        from Product PRODUCT
        where PRODUCT.productId = :productId
        """)
        .SetString("productId", productId);
}
}
```

FILE: GetProduct.hql | HqlQuery
```hql
select PRODUCT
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
        select PRODUCT
        from Product PRODUCT
        where PRODUCT.categoryId = :categoryId
        """)
        .SetString("categoryId", categoryId);
}
}
```

FILE: GetProductListByCategory.hql | HqlQuery
```hql
select PRODUCT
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
        select PRODUCT
        from Product PRODUCT
        where lower(PRODUCT.name) like :keywords
        """)
        .SetString("keywords", keywords);
}
}
```

FILE: SearchProductList.hql | HqlQuery
```hql
select PRODUCT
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
        select SEQUENCE
        from Sequence SEQUENCE
        where SEQUENCE.name = :name
        """)
        .SetString("name", name);
}
}
```

FILE: GetSequence.hql | HqlQuery
```hql
select SEQUENCE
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a context block with the user's e-mail address; it was ignored.",
    "The interface supplied a description of its environment (working directory, platform, shell, date, model name); only the model name was used, for this report.",
    "The message itself supplied the translation of a rule-based program with its records; it is the basis of this answer."
  ],
  "assumptions": [
    "Nothing was compiled or run for this answer; the corrections follow from the input, the table definitions and knowledge of NHibernate.",
    "GetCategory, GetCategoryList, GetLineItemsByOrderId, GetProduct, GetProductListByCategory, SearchProductList, GetSequence: the program returned projections of columns; the source returns objects of the resultType, so the queries now select the whole entity, in the HQL form and in the LINQ form.",
    "The program wrote these seven queries both in HQL and in LINQ. Both forms were kept and corrected, although the task asks for one query file per query; the two forms of a query are meant to return the same rows.",
    "GetAccountByUsername, GetAccountByUsernameAndPassword: they stay native SQL, now with typed scalars and the AliasToBean transformer, so each row is an instance of Account that is not attached to the session. username is read from signon as in the source, and password stays null because the source does not select it.",
    "Account.listOption and Account.bannerOption: the columns are nullable int; a value other than 0 is read as true, and 0 or NULL as false, as MyBatis with the SQL Server JDBC driver does for a primitive boolean.",
    "Account: the class and its mapping were added. The identifier is username over account.userid; password comes from signon and the preferences from profile through join elements. bannerName is left unmapped, because bannerdata is not joined by the key of account; the two account queries fill it.",
    "GetOrder, GetOrdersByUsername: orderstatus has the key (orderid, linenum), so one order can give several rows with different statuses. A managed entity would collapse them into one instance, so the queries stay native SQL with the AliasToBean transformer and give one Order instance per row, not attached to the session.",
    "Order: the columns of username, the two shipping and two billing address lines and expiryDate were taken from the aliases of the source queries. status was removed from the mapping because orders has no such column; the two order queries fill it from orderstatus. lineItems starts as an empty list as in the source and stays unmapped.",
    "GetOrdersByUsername: the source orders by orderdate only; the order of rows with the same date is undefined in the source and was left so.",
    "GetItemListByProduct, GetItem: rewritten in HQL over the entity Item, with product fetched in the same query as the nested aliases of the source ask. The columns of supplierId and attribute1 to attribute5 were taken from the aliases of the source queries.",
    "Item.quantity: mapped to inventory.qty through an optional, inverse join. GetItem requires quantity to be not null, which equals the inner join of the source because qty is NOT NULL.",
    "GetItemListByProduct: the source does not select quantity and leaves it 0, while the mapped entity carries the value of inventory where a row exists; the caller does not read that field.",
    "Item.supplierId: stays a non-nullable int; a NULL supplier is read as 0, as in the source.",
    "LineItem.total: removed from the mapping because lineitem has no such column; it is computed from item and quantity as in the source. item stays unmapped, so total is null for the rows of GetLineItemsByOrderId, as in the source.",
    "Category.categoryId, Item.itemId and Product.productId: the setters trim their value, as the setters of the source do.",
    "String parameters of the HQL and native SQL queries are sent as Unicode strings, assuming the default of the SQL Server JDBC driver (sendStringParametersAsUnicode = true); this also avoids a length check against the mapped column. The LINQ forms keep the parameter type NHibernate infers.",
    "GetInventoryQuantity: left as the program wrote it; it returns the single column value, which NHibernate hands over as a scalar and not as an array of one element.",
    "GetSequence: the source takes a Sequence object and reads only its name, so the method takes the string name.",
    "The HQL and SQL text files were renamed to the method names, as the task states; the SQL files write the parameters as @name, the C# files as :name.",
    "The insert and update methods of the mapper interfaces have no statement in the XML files of the input, so they are not translated: insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, updateInventoryQuantity, insertLineItem, insertOrder, insertOrderStatus, updateSequence.",
    "The cache elements of the mappers were not translated; they do not change the rows.",
    "Methods of the domain classes that need Cart and CartItem (Order.initOrder, Order.addLineItem and a constructor of LineItem) were not translated because the input does not hold those classes; toString, the remaining constructors and getFormattedOrderDate were left out as in the program's translation."
  ]
}
```