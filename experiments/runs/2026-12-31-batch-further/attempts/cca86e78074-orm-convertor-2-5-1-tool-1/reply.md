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
        <property name="supplierId" not-null="true" />
        <property name="status" not-null="false" type="AnsiString" length="2" />
        <property name="attribute1" />
        <property name="attribute2" />
        <property name="attribute3" />
        <property name="attribute4" />
        <property name="attribute5" />
        <property name="quantity" not-null="true" />
        <many-to-one name="product" class="Product" column="productid" />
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
        <property name="total" />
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
        <property name="username" />
        <property name="orderDate" column="orderdate" not-null="true" type="Date" />
        <property name="shipAddress1" />
        <property name="shipAddress2" />
        <property name="shipCity" column="shipcity" not-null="true" type="AnsiString" length="80" />
        <property name="shipState" column="shipstate" not-null="true" type="AnsiString" length="80" />
        <property name="shipZip" column="shipzip" not-null="true" type="AnsiString" length="20" />
        <property name="shipCountry" column="shipcountry" not-null="true" type="AnsiString" length="20" />
        <property name="billAddress1" />
        <property name="billAddress2" />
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
        <property name="expiryDate" />
        <property name="cardType" column="cardtype" not-null="true" type="AnsiString" length="80" />
        <property name="locale" not-null="true" type="AnsiString" length="80" />
        <property name="status" />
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
        SELECT SIGNON.USERNAME, ACCOUNT.EMAIL, ACCOUNT.FIRSTNAME, ACCOUNT.LASTNAME, ACCOUNT.STATUS, ACCOUNT.ADDR1 AS address1, ACCOUNT.ADDR2 AS address2, ACCOUNT.CITY, ACCOUNT.STATE, ACCOUNT.ZIP, ACCOUNT.COUNTRY, ACCOUNT.PHONE, PROFILE.LANGPREF AS languagePreference, PROFILE.FAVCATEGORY AS favouriteCategoryId, PROFILE.MYLISTOPT AS listOption, PROFILE.BANNEROPT AS bannerOption, BANNERDATA.BANNERNAME
        FROM {{schema}}.ACCOUNT AS ACCOUNT
        INNER JOIN {{schema}}.SIGNON SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
        INNER JOIN {{schema}}.PROFILE PROFILE ON PROFILE.USERID = ACCOUNT.USERID
        INNER JOIN {{schema}}.BANNERDATA BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
        WHERE ACCOUNT.USERID = :username
        """)
        .SetParameter("username", username);
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT SIGNON.USERNAME, ACCOUNT.EMAIL, ACCOUNT.FIRSTNAME, ACCOUNT.LASTNAME, ACCOUNT.STATUS, ACCOUNT.ADDR1 AS address1, ACCOUNT.ADDR2 AS address2, ACCOUNT.CITY, ACCOUNT.STATE, ACCOUNT.ZIP, ACCOUNT.COUNTRY, ACCOUNT.PHONE, PROFILE.LANGPREF AS languagePreference, PROFILE.FAVCATEGORY AS favouriteCategoryId, PROFILE.MYLISTOPT AS listOption, PROFILE.BANNEROPT AS bannerOption, BANNERDATA.BANNERNAME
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
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
public static IQuery GetAccountByUsernameAndPassword(ISession session, string username, string password)
{
    return session.CreateSQLQuery(
        """
        SELECT SIGNON.USERNAME, ACCOUNT.EMAIL, ACCOUNT.FIRSTNAME, ACCOUNT.LASTNAME, ACCOUNT.STATUS, ACCOUNT.ADDR1 AS address1, ACCOUNT.ADDR2 AS address2, ACCOUNT.CITY, ACCOUNT.STATE, ACCOUNT.ZIP, ACCOUNT.COUNTRY, ACCOUNT.PHONE, PROFILE.LANGPREF AS languagePreference, PROFILE.FAVCATEGORY AS favouriteCategoryId, PROFILE.MYLISTOPT AS listOption, PROFILE.BANNEROPT AS bannerOption, BANNERDATA.BANNERNAME
        FROM {{schema}}.ACCOUNT AS ACCOUNT
        INNER JOIN {{schema}}.SIGNON SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
        INNER JOIN {{schema}}.PROFILE PROFILE ON PROFILE.USERID = ACCOUNT.USERID
        INNER JOIN {{schema}}.BANNERDATA BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
        WHERE ACCOUNT.USERID = :username AND SIGNON.PASSWORD = :password
        """)
        .SetParameter("username", username)
        .SetParameter("password", password);
}
}
```

FILE: SqlQuery2.sql | SqlQuery
```sql
SELECT SIGNON.USERNAME, ACCOUNT.EMAIL, ACCOUNT.FIRSTNAME, ACCOUNT.LASTNAME, ACCOUNT.STATUS, ACCOUNT.ADDR1 AS address1, ACCOUNT.ADDR2 AS address2, ACCOUNT.CITY, ACCOUNT.STATE, ACCOUNT.ZIP, ACCOUNT.COUNTRY, ACCOUNT.PHONE, PROFILE.LANGPREF AS languagePreference, PROFILE.FAVCATEGORY AS favouriteCategoryId, PROFILE.MYLISTOPT AS listOption, PROFILE.BANNEROPT AS bannerOption, BANNERDATA.BANNERNAME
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
        select CATEGORY.categoryId as categoryId, CATEGORY.name, CATEGORY.description as description
        from Category CATEGORY
        where CATEGORY.categoryId = :categoryId
        """)
        .SetParameter("categoryId", categoryId);
}
}
```

FILE: HqlQuery.hql | HqlQuery
```hql
select CATEGORY.categoryId as categoryId, CATEGORY.name, CATEGORY.description as description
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
public static IQueryable GetCategory(ISession session, string categoryId)
{
    return session.Query<Category>()
        .Where(CATEGORY => CATEGORY.categoryId == categoryId)
        .Select(CATEGORY => new { categoryId = CATEGORY.categoryId, name = CATEGORY.name, description = CATEGORY.description });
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
        select CATEGORY.categoryId as categoryId, CATEGORY.name, CATEGORY.description as description
        from Category CATEGORY
        """);
}
}
```

FILE: HqlQuery2.hql | HqlQuery
```hql
select CATEGORY.categoryId as categoryId, CATEGORY.name, CATEGORY.description as description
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
public static IQueryable GetCategoryList(ISession session)
{
    return session.Query<Category>()
        .Select(CATEGORY => new { categoryId = CATEGORY.categoryId, name = CATEGORY.name, description = CATEGORY.description });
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
        SELECT I.ITEMID, I.LISTPRICE, I.UNITCOST, SUPPLIER AS supplierId, I.PRODUCTID AS [product.productId], P.NAME AS [product.name], P.DESCN AS [product.description], P.CATEGORY AS [product.categoryId], I.STATUS, ATTR1 AS attribute1, ATTR2 AS attribute2, ATTR3 AS attribute3, ATTR4 AS attribute4, ATTR5 AS attribute5
        FROM {{schema}}.ITEM AS I
        INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
        WHERE I.PRODUCTID = :productId
        """)
        .SetParameter("productId", productId);
}
}
```

FILE: SqlQuery3.sql | SqlQuery
```sql
SELECT I.ITEMID, I.LISTPRICE, I.UNITCOST, SUPPLIER AS supplierId, I.PRODUCTID AS [product.productId], P.NAME AS [product.name], P.DESCN AS [product.description], P.CATEGORY AS [product.categoryId], I.STATUS, ATTR1 AS attribute1, ATTR2 AS attribute2, ATTR3 AS attribute3, ATTR4 AS attribute4, ATTR5 AS attribute5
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
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
public static IQuery GetItem(ISession session, string itemId)
{
    return session.CreateSQLQuery(
        """
        SELECT I.ITEMID, I.LISTPRICE, I.UNITCOST, SUPPLIER AS supplierId, I.PRODUCTID AS [product.productId], P.NAME AS [product.name], P.DESCN AS [product.description], P.CATEGORY AS [product.categoryId], I.STATUS, ATTR1 AS attribute1, ATTR2 AS attribute2, ATTR3 AS attribute3, ATTR4 AS attribute4, ATTR5 AS attribute5, QTY AS quantity
        FROM {{schema}}.ITEM AS I
        INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID
        INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
        WHERE I.ITEMID = :itemId
        """)
        .SetParameter("itemId", itemId);
}
}
```

FILE: SqlQuery4.sql | SqlQuery
```sql
SELECT I.ITEMID, I.LISTPRICE, I.UNITCOST, SUPPLIER AS supplierId, I.PRODUCTID AS [product.productId], P.NAME AS [product.name], P.DESCN AS [product.description], P.CATEGORY AS [product.categoryId], I.STATUS, ATTR1 AS attribute1, ATTR2 AS attribute2, ATTR3 AS attribute3, ATTR4 AS attribute4, ATTR5 AS attribute5, QTY AS quantity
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
        select LINEITEM.orderId, LINEITEM.lineNumber as lineNumber, LINEITEM.itemId, LINEITEM.quantity, LINEITEM.unitPrice
        from LineItem LINEITEM
        where LINEITEM.orderId = :orderId
        """)
        .SetParameter("orderId", orderId);
}
}
```

FILE: HqlQuery3.hql | HqlQuery
```hql
select LINEITEM.orderId, LINEITEM.lineNumber as lineNumber, LINEITEM.itemId, LINEITEM.quantity, LINEITEM.unitPrice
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
public static IQueryable GetLineItemsByOrderId(ISession session, int orderId)
{
    return session.Query<LineItem>()
        .Where(LINEITEM => LINEITEM.orderId == orderId)
        .Select(LINEITEM => new { orderId = LINEITEM.orderId, lineNumber = LINEITEM.lineNumber, itemId = LINEITEM.itemId, quantity = LINEITEM.quantity, unitPrice = LINEITEM.unitPrice });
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
        SELECT BILLADDR1 AS billAddress1, BILLADDR2 AS billAddress2, ORDERS.BILLCITY, ORDERS.BILLCOUNTRY, ORDERS.BILLSTATE, ORDERS.BILLTOFIRSTNAME, ORDERS.BILLTOLASTNAME, ORDERS.BILLZIP, SHIPADDR1 AS shipAddress1, SHIPADDR2 AS shipAddress2, ORDERS.SHIPCITY, ORDERS.SHIPCOUNTRY, ORDERS.SHIPSTATE, ORDERS.SHIPTOFIRSTNAME, ORDERS.SHIPTOLASTNAME, ORDERS.SHIPZIP, ORDERS.CARDTYPE, ORDERS.COURIER, ORDERS.CREDITCARD, EXPRDATE AS expiryDate, ORDERS.LOCALE, ORDERS.ORDERDATE, ORDERS.ORDERID, ORDERS.TOTALPRICE, USERID AS username, STATUS
        FROM {{schema}}.ORDERS AS ORDERS
        INNER JOIN {{schema}}.ORDERSTATUS ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
        WHERE ORDERS.ORDERID = :orderId
        """)
        .SetParameter("orderId", orderId);
}
}
```

FILE: SqlQuery6.sql | SqlQuery
```sql
SELECT BILLADDR1 AS billAddress1, BILLADDR2 AS billAddress2, ORDERS.BILLCITY, ORDERS.BILLCOUNTRY, ORDERS.BILLSTATE, ORDERS.BILLTOFIRSTNAME, ORDERS.BILLTOLASTNAME, ORDERS.BILLZIP, SHIPADDR1 AS shipAddress1, SHIPADDR2 AS shipAddress2, ORDERS.SHIPCITY, ORDERS.SHIPCOUNTRY, ORDERS.SHIPSTATE, ORDERS.SHIPTOFIRSTNAME, ORDERS.SHIPTOLASTNAME, ORDERS.SHIPZIP, ORDERS.CARDTYPE, ORDERS.COURIER, ORDERS.CREDITCARD, EXPRDATE AS expiryDate, ORDERS.LOCALE, ORDERS.ORDERDATE, ORDERS.ORDERID, ORDERS.TOTALPRICE, USERID AS username, STATUS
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
using NHibernate.Linq;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
public static IQuery GetOrdersByUsername(ISession session, string username)
{
    return session.CreateSQLQuery(
        """
        SELECT BILLADDR1 AS billAddress1, BILLADDR2 AS billAddress2, ORDERS.BILLCITY, ORDERS.BILLCOUNTRY, ORDERS.BILLSTATE, ORDERS.BILLTOFIRSTNAME, ORDERS.BILLTOLASTNAME, ORDERS.BILLZIP, SHIPADDR1 AS shipAddress1, SHIPADDR2 AS shipAddress2, ORDERS.SHIPCITY, ORDERS.SHIPCOUNTRY, ORDERS.SHIPSTATE, ORDERS.SHIPTOFIRSTNAME, ORDERS.SHIPTOLASTNAME, ORDERS.SHIPZIP, ORDERS.CARDTYPE, ORDERS.COURIER, ORDERS.CREDITCARD, EXPRDATE AS expiryDate, ORDERS.LOCALE, ORDERS.ORDERDATE, ORDERS.ORDERID, ORDERS.TOTALPRICE, USERID AS username, STATUS
        FROM {{schema}}.ORDERS AS ORDERS
        INNER JOIN {{schema}}.ORDERSTATUS ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
        WHERE ORDERS.USERID = :username
        ORDER BY ORDERS.ORDERDATE ASC
        """)
        .SetParameter("username", username);
}
}
```

FILE: SqlQuery7.sql | SqlQuery
```sql
SELECT BILLADDR1 AS billAddress1, BILLADDR2 AS billAddress2, ORDERS.BILLCITY, ORDERS.BILLCOUNTRY, ORDERS.BILLSTATE, ORDERS.BILLTOFIRSTNAME, ORDERS.BILLTOLASTNAME, ORDERS.BILLZIP, SHIPADDR1 AS shipAddress1, SHIPADDR2 AS shipAddress2, ORDERS.SHIPCITY, ORDERS.SHIPCOUNTRY, ORDERS.SHIPSTATE, ORDERS.SHIPTOFIRSTNAME, ORDERS.SHIPTOLASTNAME, ORDERS.SHIPZIP, ORDERS.CARDTYPE, ORDERS.COURIER, ORDERS.CREDITCARD, EXPRDATE AS expiryDate, ORDERS.LOCALE, ORDERS.ORDERDATE, ORDERS.ORDERID, ORDERS.TOTALPRICE, USERID AS username, STATUS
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
        select PRODUCT.productId, PRODUCT.name, PRODUCT.description as description, PRODUCT.categoryId as categoryId
        from Product PRODUCT
        where PRODUCT.productId = :productId
        """)
        .SetParameter("productId", productId);
}
}
```

FILE: HqlQuery4.hql | HqlQuery
```hql
select PRODUCT.productId, PRODUCT.name, PRODUCT.description as description, PRODUCT.categoryId as categoryId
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
public static IQueryable GetProduct(ISession session, string productId)
{
    return session.Query<Product>()
        .Where(PRODUCT => PRODUCT.productId == productId)
        .Select(PRODUCT => new { productId = PRODUCT.productId, name = PRODUCT.name, description = PRODUCT.description, categoryId = PRODUCT.categoryId });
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
        select PRODUCT.productId, PRODUCT.name, PRODUCT.description as description, PRODUCT.categoryId as categoryId
        from Product PRODUCT
        where PRODUCT.categoryId = :categoryId
        """)
        .SetParameter("categoryId", categoryId);
}
}
```

FILE: HqlQuery5.hql | HqlQuery
```hql
select PRODUCT.productId, PRODUCT.name, PRODUCT.description as description, PRODUCT.categoryId as categoryId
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
public static IQueryable GetProductListByCategory(ISession session, string categoryId)
{
    return session.Query<Product>()
        .Where(PRODUCT => PRODUCT.categoryId == categoryId)
        .Select(PRODUCT => new { productId = PRODUCT.productId, name = PRODUCT.name, description = PRODUCT.description, categoryId = PRODUCT.categoryId });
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
        select PRODUCT.productId, PRODUCT.name, PRODUCT.description as description, PRODUCT.categoryId as categoryId
        from Product PRODUCT
        where lower(PRODUCT.name) like :keywords
        """)
        .SetParameter("keywords", keywords);
}
}
```

FILE: HqlQuery6.hql | HqlQuery
```hql
select PRODUCT.productId, PRODUCT.name, PRODUCT.description as description, PRODUCT.categoryId as categoryId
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
public static IQueryable SearchProductList(ISession session, string keywords)
{
    return session.Query<Product>()
        .Where(PRODUCT => PRODUCT.name.ToLower().Like(keywords))
        .Select(PRODUCT => new { productId = PRODUCT.productId, name = PRODUCT.name, description = PRODUCT.description, categoryId = PRODUCT.categoryId });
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
        select SEQUENCE.name, SEQUENCE.nextId
        from Sequence SEQUENCE
        where SEQUENCE.name = :name
        """)
        .SetParameter("name", name);
}
}
```

FILE: HqlQuery7.hql | HqlQuery
```hql
select SEQUENCE.name, SEQUENCE.nextId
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
public static IQueryable GetSequence(ISession session, string name)
{
    return session.Query<Sequence>()
        .Where(SEQUENCE => SEQUENCE.name == name)
        .Select(SEQUENCE => new { name = SEQUENCE.name, nextId = SEQUENCE.nextId });
}
}
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Loss (Order.lineItems, unit Order.java, artifact JavaEntity): The initializer 'new ArrayList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (unit AccountMapper.xml, artifact XML): <cache> switches on the second-level cache of the mapper's namespace, which is how results are kept rather than what they are; the intermediate representation does not carry it and it was dropped.",
    "Loss (unit CategoryMapper.xml, artifact XML): <cache> switches on the second-level cache of the mapper's namespace, which is how results are kept rather than what they are; the intermediate representation does not carry it and it was dropped.",
    "Loss (unit ItemMapper.xml, artifact XML): <cache> switches on the second-level cache of the mapper's namespace, which is how results are kept rather than what they are; the intermediate representation does not carry it and it was dropped.",
    "Loss (unit LineItemMapper.xml, artifact XML): <cache> switches on the second-level cache of the mapper's namespace, which is how results are kept rather than what they are; the intermediate representation does not carry it and it was dropped.",
    "Loss (unit OrderMapper.xml, artifact XML): <cache> switches on the second-level cache of the mapper's namespace, which is how results are kept rather than what they are; the intermediate representation does not carry it and it was dropped.",
    "Loss (unit ProductMapper.xml, artifact XML): <cache> switches on the second-level cache of the mapper's namespace, which is how results are kept rather than what they are; the intermediate representation does not carry it and it was dropped.",
    "Loss (unit SequenceMapper.xml, artifact XML): <cache> switches on the second-level cache of the mapper's namespace, which is how results are kept rather than what they are; the intermediate representation does not carry it and it was dropped.",
    "Supplied (Account): Table name 'account' supplied by the database catalog.",
    "Supplied (Account): Schema '{{schema}}' supplied by the database catalog.",
    "Incompleteness (Account.username): No column of '{{schema}}.account' matches the property; the catalog cannot complete its mapping facts.",
    "Incompleteness (Account.password): No column of '{{schema}}.account' matches the property; the catalog cannot complete its mapping facts.",
    "Supplied (Account.email): Database type VarChar supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.email): Length 80 supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.email): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.firstName): Column name 'firstname' supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.firstName): Database type VarChar supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.firstName): Length 80 supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.firstName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.lastName): Column name 'lastname' supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.lastName): Database type VarChar supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.lastName): Length 80 supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.lastName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.status): Database type VarChar supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.status): Length 2 supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.status): Nullability (NULL) supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.address1): Database type VarChar supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.address1): Length 80 supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.address1): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.address2): Database type VarChar supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.address2): Length 40 supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.address2): Nullability (NULL) supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.city): Database type VarChar supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.city): Length 80 supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.city): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.state): Database type VarChar supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.state): Length 80 supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.state): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.zip): Database type VarChar supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.zip): Length 20 supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.zip): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.country): Database type VarChar supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.country): Length 20 supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.country): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.phone): Database type VarChar supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.phone): Length 80 supplied by the database catalog from '{{schema}}.account'.",
    "Supplied (Account.phone): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.account'.",
    "Incompleteness (Account.favouriteCategoryId): No column of '{{schema}}.account' matches the property; the catalog cannot complete its mapping facts.",
    "Incompleteness (Account.languagePreference): No column of '{{schema}}.account' matches the property; the catalog cannot complete its mapping facts.",
    "Incompleteness (Account.listOption): No column of '{{schema}}.account' matches the property; the catalog cannot complete its mapping facts.",
    "Incompleteness (Account.bannerOption): No column of '{{schema}}.account' matches the property; the catalog cannot complete its mapping facts.",
    "Incompleteness (Account.bannerName): No column of '{{schema}}.account' matches the property; the catalog cannot complete its mapping facts.",
    "Incompleteness (Account): The catalog states the primary key (userid) of '{{schema}}.account', but no property matches the key column 'userid'; the key is not supplied.",
    "Supplied (Category): Table name 'category' supplied by the database catalog.",
    "Supplied (Category): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Category.categoryId): Database type VarChar supplied by the database catalog from '{{schema}}.category'.",
    "Supplied (Category.categoryId): Length 10 supplied by the database catalog from '{{schema}}.category'.",
    "Supplied (Category.categoryId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.category'.",
    "Supplied (Category.name): Database type VarChar supplied by the database catalog from '{{schema}}.category'.",
    "Supplied (Category.name): Length 80 supplied by the database catalog from '{{schema}}.category'.",
    "Supplied (Category.name): Nullability (NULL) supplied by the database catalog from '{{schema}}.category'.",
    "Supplied (Category.description): Database type VarChar supplied by the database catalog from '{{schema}}.category'.",
    "Supplied (Category.description): Length 255 supplied by the database catalog from '{{schema}}.category'.",
    "Supplied (Category.description): Nullability (NULL) supplied by the database catalog from '{{schema}}.category'.",
    "Supplied (Category): Primary key (catid) supplied by the database catalog from '{{schema}}.category'.",
    "Supplied (Item): Table name 'item' supplied by the database catalog.",
    "Supplied (Item): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Item.itemId): Column name 'itemid' supplied by the database catalog from '{{schema}}.item'.",
    "Supplied (Item.itemId): Database type VarChar supplied by the database catalog from '{{schema}}.item'.",
    "Supplied (Item.itemId): Length 10 supplied by the database catalog from '{{schema}}.item'.",
    "Supplied (Item.itemId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.item'.",
    "Supplied (Item.listPrice): Column name 'listprice' supplied by the database catalog from '{{schema}}.item'.",
    "Supplied (Item.listPrice): Database type Decimal supplied by the database catalog from '{{schema}}.item'.",
    "Supplied (Item.listPrice): Precision and scale (10, 2) supplied by the database catalog from '{{schema}}.item'.",
    "Supplied (Item.listPrice): Nullability (NULL) supplied by the database catalog from '{{schema}}.item'.",
    "Supplied (Item.unitCost): Column name 'unitcost' supplied by the database catalog from '{{schema}}.item'.",
    "Supplied (Item.unitCost): Database type Decimal supplied by the database catalog from '{{schema}}.item'.",
    "Supplied (Item.unitCost): Precision and scale (10, 2) supplied by the database catalog from '{{schema}}.item'.",
    "Supplied (Item.unitCost): Nullability (NULL) supplied by the database catalog from '{{schema}}.item'.",
    "Incompleteness (Item.supplierId): No column of '{{schema}}.item' matches the property; the catalog cannot complete its mapping facts.",
    "Supplied (Item.status): Database type VarChar supplied by the database catalog from '{{schema}}.item'.",
    "Supplied (Item.status): Length 2 supplied by the database catalog from '{{schema}}.item'.",
    "Supplied (Item.status): Nullability (NULL) supplied by the database catalog from '{{schema}}.item'.",
    "Incompleteness (Item.attribute1): No column of '{{schema}}.item' matches the property; the catalog cannot complete its mapping facts.",
    "Incompleteness (Item.attribute2): No column of '{{schema}}.item' matches the property; the catalog cannot complete its mapping facts.",
    "Incompleteness (Item.attribute3): No column of '{{schema}}.item' matches the property; the catalog cannot complete its mapping facts.",
    "Incompleteness (Item.attribute4): No column of '{{schema}}.item' matches the property; the catalog cannot complete its mapping facts.",
    "Incompleteness (Item.attribute5): No column of '{{schema}}.item' matches the property; the catalog cannot complete its mapping facts.",
    "Incompleteness (Item.quantity): No column of '{{schema}}.item' matches the property; the catalog cannot complete its mapping facts.",
    "Supplied (Item): Primary key (itemid) supplied by the database catalog from '{{schema}}.item'.",
    "Supplied (LineItem): Table name 'lineitem' supplied by the database catalog.",
    "Supplied (LineItem): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (LineItem.orderId): Column name 'orderid' supplied by the database catalog from '{{schema}}.lineitem'.",
    "Supplied (LineItem.orderId): Database type Integer supplied by the database catalog from '{{schema}}.lineitem'.",
    "Supplied (LineItem.orderId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.lineitem'.",
    "Supplied (LineItem.lineNumber): Database type Integer supplied by the database catalog from '{{schema}}.lineitem'.",
    "Supplied (LineItem.lineNumber): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.lineitem'.",
    "Supplied (LineItem.quantity): Database type Integer supplied by the database catalog from '{{schema}}.lineitem'.",
    "Supplied (LineItem.quantity): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.lineitem'.",
    "Supplied (LineItem.itemId): Column name 'itemid' supplied by the database catalog from '{{schema}}.lineitem'.",
    "Supplied (LineItem.itemId): Database type VarChar supplied by the database catalog from '{{schema}}.lineitem'.",
    "Supplied (LineItem.itemId): Length 10 supplied by the database catalog from '{{schema}}.lineitem'.",
    "Supplied (LineItem.itemId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.lineitem'.",
    "Supplied (LineItem.unitPrice): Column name 'unitprice' supplied by the database catalog from '{{schema}}.lineitem'.",
    "Supplied (LineItem.unitPrice): Database type Decimal supplied by the database catalog from '{{schema}}.lineitem'.",
    "Supplied (LineItem.unitPrice): Precision and scale (10, 2) supplied by the database catalog from '{{schema}}.lineitem'.",
    "Supplied (LineItem.unitPrice): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.lineitem'.",
    "Incompleteness (LineItem.total): No column of '{{schema}}.lineitem' matches the property; the catalog cannot complete its mapping facts.",
    "Supplied (LineItem): Primary key (orderid, linenum) supplied by the database catalog from '{{schema}}.lineitem'.",
    "Supplied (Order): Table name 'orders' supplied by the database catalog.",
    "Supplied (Order): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Order.orderId): Column name 'orderid' supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.orderId): Database type Integer supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.orderId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Incompleteness (Order.username): No column of '{{schema}}.orders' matches the property; the catalog cannot complete its mapping facts.",
    "Supplied (Order.orderDate): Column name 'orderdate' supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.orderDate): Database type Date supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.orderDate): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Incompleteness (Order.shipAddress1): No column of '{{schema}}.orders' matches the property; the catalog cannot complete its mapping facts.",
    "Incompleteness (Order.shipAddress2): No column of '{{schema}}.orders' matches the property; the catalog cannot complete its mapping facts.",
    "Supplied (Order.shipCity): Column name 'shipcity' supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipCity): Database type VarChar supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipCity): Length 80 supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipCity): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipState): Column name 'shipstate' supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipState): Database type VarChar supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipState): Length 80 supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipState): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipZip): Column name 'shipzip' supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipZip): Database type VarChar supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipZip): Length 20 supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipZip): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipCountry): Column name 'shipcountry' supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipCountry): Database type VarChar supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipCountry): Length 20 supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipCountry): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Incompleteness (Order.billAddress1): No column of '{{schema}}.orders' matches the property; the catalog cannot complete its mapping facts.",
    "Incompleteness (Order.billAddress2): No column of '{{schema}}.orders' matches the property; the catalog cannot complete its mapping facts.",
    "Supplied (Order.billCity): Column name 'billcity' supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billCity): Database type VarChar supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billCity): Length 80 supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billCity): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billState): Column name 'billstate' supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billState): Database type VarChar supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billState): Length 80 supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billState): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billZip): Column name 'billzip' supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billZip): Database type VarChar supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billZip): Length 20 supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billZip): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billCountry): Column name 'billcountry' supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billCountry): Database type VarChar supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billCountry): Length 20 supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billCountry): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.courier): Database type VarChar supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.courier): Length 80 supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.courier): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.totalPrice): Column name 'totalprice' supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.totalPrice): Database type Decimal supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.totalPrice): Precision and scale (10, 2) supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.totalPrice): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billToFirstName): Column name 'billtofirstname' supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billToFirstName): Database type VarChar supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billToFirstName): Length 80 supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billToFirstName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billToLastName): Column name 'billtolastname' supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billToLastName): Database type VarChar supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billToLastName): Length 80 supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.billToLastName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipToFirstName): Column name 'shiptofirstname' supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipToFirstName): Database type VarChar supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipToFirstName): Length 80 supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipToFirstName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipToLastName): Column name 'shiptolastname' supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipToLastName): Database type VarChar supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipToLastName): Length 80 supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.shipToLastName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.creditCard): Column name 'creditcard' supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.creditCard): Database type VarChar supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.creditCard): Length 80 supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.creditCard): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Incompleteness (Order.expiryDate): No column of '{{schema}}.orders' matches the property; the catalog cannot complete its mapping facts.",
    "Supplied (Order.cardType): Column name 'cardtype' supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.cardType): Database type VarChar supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.cardType): Length 80 supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.cardType): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.locale): Database type VarChar supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.locale): Length 80 supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Order.locale): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.orders'.",
    "Incompleteness (Order.status): No column of '{{schema}}.orders' matches the property; the catalog cannot complete its mapping facts.",
    "Supplied (Order): Primary key (orderid) supplied by the database catalog from '{{schema}}.orders'.",
    "Supplied (Product): Table name 'product' supplied by the database catalog.",
    "Supplied (Product): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Product.productId): Column name 'productid' supplied by the database catalog from '{{schema}}.product'.",
    "Supplied (Product.productId): Database type VarChar supplied by the database catalog from '{{schema}}.product'.",
    "Supplied (Product.productId): Length 10 supplied by the database catalog from '{{schema}}.product'.",
    "Supplied (Product.productId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.product'.",
    "Supplied (Product.categoryId): Database type VarChar supplied by the database catalog from '{{schema}}.product'.",
    "Supplied (Product.categoryId): Length 10 supplied by the database catalog from '{{schema}}.product'.",
    "Supplied (Product.categoryId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.product'.",
    "Supplied (Product.name): Database type VarChar supplied by the database catalog from '{{schema}}.product'.",
    "Supplied (Product.name): Length 80 supplied by the database catalog from '{{schema}}.product'.",
    "Supplied (Product.name): Nullability (NULL) supplied by the database catalog from '{{schema}}.product'.",
    "Supplied (Product.description): Database type VarChar supplied by the database catalog from '{{schema}}.product'.",
    "Supplied (Product.description): Length 255 supplied by the database catalog from '{{schema}}.product'.",
    "Supplied (Product.description): Nullability (NULL) supplied by the database catalog from '{{schema}}.product'.",
    "Supplied (Product): Primary key (productid) supplied by the database catalog from '{{schema}}.product'.",
    "Supplied (Sequence): Table name 'sequence' supplied by the database catalog.",
    "Supplied (Sequence): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (Sequence.name): Database type VarChar supplied by the database catalog from '{{schema}}.sequence'.",
    "Supplied (Sequence.name): Length 30 supplied by the database catalog from '{{schema}}.sequence'.",
    "Supplied (Sequence.name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.sequence'.",
    "Supplied (Sequence.nextId): Column name 'nextid' supplied by the database catalog from '{{schema}}.sequence'.",
    "Supplied (Sequence.nextId): Database type Integer supplied by the database catalog from '{{schema}}.sequence'.",
    "Supplied (Sequence.nextId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.sequence'.",
    "Supplied (Sequence): Primary key (name) supplied by the database catalog from '{{schema}}.sequence'.",
    "Supplied (Item.product): Foreign key (productid) towards 'Product' supplied by the database catalog (fk_item_1).",
    "Incompleteness (Product): The catalog states the foreign key fk_product_1 towards 'Category', but the entity has no navigation property of that type; the relation is not generated.",
    "Failure (Account): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Loss (Category.categoryId, artifact CSharpEntity): The source declares the key part as nullable; an identifier cannot be nullable in the target, so the property is emitted without the language nullability.",
    "Loss (Item.itemId, artifact CSharpEntity): The source declares the key part as nullable; an identifier cannot be nullable in the target, so the property is emitted without the language nullability.",
    "Incompleteness (LineItem.item, artifact XML): The reference to 'Item' has no relation behind it, so there is nothing to build its mapping from; the property stays on the class and the mapping leaves it unmapped.",
    "Incompleteness (Order.lineItems, artifact XML): The collection has no relation behind it, so there is nothing to build its mapping from; the property stays on the class and the mapping leaves it unmapped.",
    "Loss (Product.productId, artifact CSharpEntity): The source declares the key part as nullable; an identifier cannot be nullable in the target, so the property is emitted without the language nullability.",
    "Loss (Sequence.name, artifact CSharpEntity): The source declares the key part as nullable; an identifier cannot be nullable in the target, so the property is emitted without the language nullability.",
    "Loss (query getAccountByUsername, unit AccountMapper.xml, artifact XML): The statement states resultType=\"Account\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Fallback (query getAccountByUsername, unit AccountMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.ACCOUNT', for which the output declares none: the target did not generate the entity 'Account' the table '{{schema}}.ACCOUNT' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query getAccountByUsername, unit AccountMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.SIGNON', for which the output declares none: no entity of the conversion maps the table '{{schema}}.SIGNON', so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query getAccountByUsername, unit AccountMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.PROFILE', for which the output declares none: no entity of the conversion maps the table '{{schema}}.PROFILE', so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query getAccountByUsername, unit AccountMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.BANNERDATA', for which the output declares none: no entity of the conversion maps the table '{{schema}}.BANNERDATA', so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Incompleteness (query getAccountByUsername, unit AccountMapper.xml, artifact CSharpQuery): The column 'USERNAME' of the result is typed by nothing the mapping states, so no AddScalar declares the row; NHibernate reads its columns in the types the driver reports.",
    "Loss (query getAccountByUsernameAndPassword, unit AccountMapper.xml, artifact XML): The statement states resultType=\"Account\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Incompleteness (query getAccountByUsernameAndPassword, unit AccountMapper.xml): No entity of the conversion is named so that the naming rule would put it in the table '{{schema}}.SIGNON', so the catalog was not asked about it; the source states no mapping for the table, and a parameter compared with one of its columns cannot be typed (decisions 050 and 105).",
    "Fallback (query getAccountByUsernameAndPassword, unit AccountMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.ACCOUNT', for which the output declares none: the target did not generate the entity 'Account' the table '{{schema}}.ACCOUNT' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query getAccountByUsernameAndPassword, unit AccountMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.SIGNON', for which the output declares none: no entity of the conversion maps the table '{{schema}}.SIGNON', so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query getAccountByUsernameAndPassword, unit AccountMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.PROFILE', for which the output declares none: no entity of the conversion maps the table '{{schema}}.PROFILE', so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query getAccountByUsernameAndPassword, unit AccountMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.BANNERDATA', for which the output declares none: no entity of the conversion maps the table '{{schema}}.BANNERDATA', so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Incompleteness (query getAccountByUsernameAndPassword, unit AccountMapper.xml, artifact CSharpQuery): The column 'USERNAME' of the result is typed by nothing the mapping states, so no AddScalar declares the row; NHibernate reads its columns in the types the driver reports.",
    "Loss (query getCategory, unit CategoryMapper.xml, artifact XML): The statement states resultType=\"Category\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Loss (query getCategoryList, unit CategoryMapper.xml, artifact XML): The statement states resultType=\"Category\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Loss (query getItemListByProduct, unit ItemMapper.xml, artifact XML): The statement states resultType=\"Item\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Loss (query getItemListByProduct, unit ItemMapper.xml, artifact XML): The alias \"product.productId\" tells MyBatis to map the column into the nested property 'product.productId' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Loss (query getItemListByProduct, unit ItemMapper.xml, artifact XML): The alias \"product.name\" tells MyBatis to map the column into the nested property 'product.name' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Loss (query getItemListByProduct, unit ItemMapper.xml, artifact XML): The alias \"product.description\" tells MyBatis to map the column into the nested property 'product.description' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Loss (query getItemListByProduct, unit ItemMapper.xml, artifact XML): The alias \"product.categoryId\" tells MyBatis to map the column into the nested property 'product.categoryId' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Fallback (query getItemListByProduct, unit ItemMapper.xml, artifact CSharpQuery): The column 'SUPPLIER' is written without its table in a query over 2 tables, and no mapping of the conversion says which of them holds it, so HQL cannot name it as a member of its row; a catalog of the database supplies the mapping, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Incompleteness (query getItemListByProduct, unit ItemMapper.xml, artifact CSharpQuery): The column 'supplierId' of the result is typed by nothing the mapping states, so no AddScalar declares the row; NHibernate reads its columns in the types the driver reports.",
    "Loss (query getItem, unit ItemMapper.xml, artifact XML): The statement states resultType=\"Item\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Loss (query getItem, unit ItemMapper.xml, artifact XML): The alias \"product.productId\" tells MyBatis to map the column into the nested property 'product.productId' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Loss (query getItem, unit ItemMapper.xml, artifact XML): The alias \"product.name\" tells MyBatis to map the column into the nested property 'product.name' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Loss (query getItem, unit ItemMapper.xml, artifact XML): The alias \"product.description\" tells MyBatis to map the column into the nested property 'product.description' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Loss (query getItem, unit ItemMapper.xml, artifact XML): The alias \"product.categoryId\" tells MyBatis to map the column into the nested property 'product.categoryId' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Fallback (query getItem, unit ItemMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.INVENTORY', for which the output declares none: no entity of the conversion maps the table '{{schema}}.INVENTORY', so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Incompleteness (query getItem, unit ItemMapper.xml, artifact CSharpQuery): The column 'supplierId' of the result is typed by nothing the mapping states, so no AddScalar declares the row; NHibernate reads its columns in the types the driver reports.",
    "Loss (query getInventoryQuantity, unit ItemMapper.xml, artifact XML): The statement states resultType=\"int\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Fallback (query getInventoryQuantity, unit ItemMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.INVENTORY', for which the output declares none: no entity of the conversion maps the table '{{schema}}.INVENTORY', so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Incompleteness (query getInventoryQuantity, unit ItemMapper.xml, artifact CSharpQuery): The column 'value' of the result is typed by nothing the mapping states, so no AddScalar declares the row; NHibernate reads its columns in the types the driver reports.",
    "Loss (query getLineItemsByOrderId, unit LineItemMapper.xml, artifact XML): The statement states resultType=\"LineItem\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Loss (query getOrder, unit OrderMapper.xml, artifact XML): The statement states resultType=\"Order\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Fallback (query getOrder, unit OrderMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.ORDERSTATUS', for which the output declares none: no entity of the conversion maps the table '{{schema}}.ORDERSTATUS', so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Incompleteness (query getOrder, unit OrderMapper.xml, artifact CSharpQuery): The column 'billAddress1' of the result is typed by nothing the mapping states, so no AddScalar declares the row; NHibernate reads its columns in the types the driver reports.",
    "Loss (query getOrdersByUsername, unit OrderMapper.xml, artifact XML): The statement states resultType=\"Order\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Fallback (query getOrdersByUsername, unit OrderMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.ORDERSTATUS', for which the output declares none: no entity of the conversion maps the table '{{schema}}.ORDERSTATUS', so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Incompleteness (query getOrdersByUsername, unit OrderMapper.xml, artifact CSharpQuery): The column 'billAddress1' of the result is typed by nothing the mapping states, so no AddScalar declares the row; NHibernate reads its columns in the types the driver reports.",
    "Loss (query getProduct, unit ProductMapper.xml, artifact XML): The statement states resultType=\"Product\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Loss (query getProductListByCategory, unit ProductMapper.xml, artifact XML): The statement states resultType=\"Product\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Loss (query searchProductList, unit ProductMapper.xml, artifact XML): The statement states resultType=\"Product\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Loss (query getSequence, unit SequenceMapper.xml, artifact XML): The statement states resultType=\"Sequence\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table."
  ]
}
```
