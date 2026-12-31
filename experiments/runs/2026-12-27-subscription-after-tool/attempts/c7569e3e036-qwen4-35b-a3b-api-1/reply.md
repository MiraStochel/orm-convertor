FILE: Account.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

public class Account
{
    public virtual string username { get; set; }

    public virtual string? password { get; set; }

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
        <join table="bannerdata" schema="{{schema}}">
            <key column="favcategory" property-ref="favouriteCategoryId" />
            <property name="bannerName" column="bannername" not-null="false" type="AnsiString" length="255" />
        </join>
    </class>
</hibernate-mapping>
```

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
        <property name="supplierId" column="supplier" not-null="true" type="Int32" />
        <property name="status" not-null="false" type="AnsiString" length="2" />
        <property name="attribute1" column="attr1" not-null="false" type="AnsiString" length="80" />
        <property name="attribute2" column="attr2" not-null="false" type="AnsiString" length="80" />
        <property name="attribute3" column="attr3" not-null="false" type="AnsiString" length="80" />
        <property name="attribute4" column="attr4" not-null="false" type="AnsiString" length="80" />
        <property name="attribute5" column="attr5" not-null="false" type="AnsiString" length="80" />
        <many-to-one name="product" class="Product" column="productid" />
        <join table="inventory" schema="{{schema}}">
            <key column="itemid" />
            <property name="quantity" column="qty" not-null="true" type="Int32" />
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
        <property name="username" column="userid" not-null="false" type="AnsiString" length="80" />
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
        <join table="orderstatus" schema="{{schema}}">
            <key column="orderid" />
            <property name="status" column="status" not-null="true" type="AnsiString" length="2" />
        </join>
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
    return session.CreateQuery(
        """
        select a from Account a where a.username = :username
        """)
        .SetParameter("username", username);
}
}
```

FILE: GetAccountByUsername.hql | HqlQuery
```hql
select a from Account a where a.username = :username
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
    return session.CreateQuery(
        """
        select a from Account a where a.username = :username and a.password = :password
        """)
        .SetParameter("username", username)
        .SetParameter("password", password);
}
}
```

FILE: GetAccountByUsernameAndPassword.hql | HqlQuery
```hql
select a from Account a where a.username = :username and a.password = :password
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

FILE: GetCategory.hql | HqlQuery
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

FILE: GetCategoryList.hql | HqlQuery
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
    return session.CreateQuery(
        """
        select ITEM from Item ITEM where ITEM.product.productId = :productId
        """)
        .SetParameter("productId", productId);
}
}
```

FILE: GetItemListByProduct.hql | HqlQuery
```hql
select ITEM from Item ITEM where ITEM.product.productId = :productId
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
        select ITEM from Item ITEM where ITEM.itemId = :itemId
        """)
        .SetParameter("itemId", itemId);
}
}
```

FILE: GetItem.hql | HqlQuery
```hql
select ITEM from Item ITEM where ITEM.itemId = :itemId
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
        select LINEITEM from LineItem LINEITEM where LINEITEM.orderId = :orderId
        """)
        .SetParameter("orderId", orderId);
}
}
```

FILE: GetLineItemsByOrderId.hql | HqlQuery
```hql
select LINEITEM from LineItem LINEITEM where LINEITEM.orderId = :orderId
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
    return session.CreateQuery(
        """
        select O from Order O where O.orderId = :orderId
        """)
        .SetParameter("orderId", orderId);
}
}
```

FILE: GetOrder.hql | HqlQuery
```hql
select O from Order O where O.orderId = :orderId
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
    return session.CreateQuery(
        """
        select O from Order O where O.username = :username order by O.orderDate
        """)
        .SetParameter("username", username);
}
}
```

FILE: GetOrdersByUsername.hql | HqlQuery
```hql
select O from Order O where O.username = :username order by O.orderDate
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

FILE: GetProduct.hql | HqlQuery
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

FILE: GetProductListByCategory.hql | HqlQuery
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

FILE: SearchProductList.hql | HqlQuery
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

FILE: GetSequence.hql | HqlQuery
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
  "model": "Claude Opus 4.5 (with high reasoning effort)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The Account entity was missing from the translation (Failure: no PrimaryKey could be derived, because the input class names the key property 'username' while the catalog names the key column of '{{schema}}.account' 'userid'). It is generated here: 'username' is the identifier of the class and is mapped to '{{schema}}.account.userid', so the account queries can be written in the query language of the target and return whole entities as the caller requires. The input states no mapping for '{{schema}}.signon', '{{schema}}.profile' and '{{schema}}.bannerdata'; their columns and nullabilities are taken from the database catalog: 'password' from '{{schema}}.signon' joined on 'signon.username = account.userid', 'languagePreference', 'favouriteCategoryId', 'listOption', 'bannerOption' from '{{schema}}.profile' joined on 'profile.userid = account.userid', 'bannerName' from '{{schema}}.bannerdata' joined on 'bannerdata.favcategory = account.favouriteCategoryId'. The last join needs the property reference on the key of the joined table; if the framework did not honour it the join would fall back to the identifier and 'bannerName' would come back empty, no other value would change.",
    "Assumption about the account data: the source queries use INNER JOIN on signon, profile and bannerdata, so an account without a row in one of those tables returns nothing there; the joined tables of an entity are read with outer joins, so such an account would come back with the values of that table empty. It is assumed every account has a row in each of those three tables, as the input data implies.",
    "'listOption' and 'bannerOption' are 'int' columns holding 0/1 and are 'boolean' in the source class; they are mapped as Boolean so that the rows carry the same values as the source rows.",
    "Item: the columns 'supplier' and 'attr1'..'attr5' are named explicitly, because the property names of the class differ from them; 'quantity' is not a column of '{{schema}}.item' - the source query 'getItem' takes it from '{{schema}}.inventory.qty' - so '{{schema}}.inventory' is mapped as a joined table of Item on 'inventory.itemid = item.itemid'. This is an outer join, where the source 'getItem' uses an inner join; it is assumed every item has an inventory row.",
    "Order: the columns 'userid' (username), 'shipaddr1', 'shipaddr2', 'billaddr1', 'billaddr2', 'exprdate' (expiryDate) are named explicitly; 'status' is not a column of '{{schema}}.orders' - both source order queries take it from '{{schema}}.orderstatus.status' - so '{{schema}}.orderstatus' is mapped as a joined table of Order on 'orderstatus.orderid = orders.orderid'. The source queries join orderstatus without limiting the line number, so an order with more than one orderstatus row would give more than one row there; it is assumed there is at most one orderstatus row per order, as the single-row result of 'getOrder' implies. 'lineItems' has no column and stays unmapped, as the caller does not read it.",
    "LineItem: 'total' is computed in the source class from the item's list price and has no column of '{{schema}}.lineitem', so it is left unmapped; the caller does not read it.",
    "Every query whose rows the caller reads as whole entities is written in the query language of the target over the entity and returns the entity: GetAccountByUsername, GetAccountByUsernameAndPassword, GetItemListByProduct, GetItem, GetLineItemsByOrderId, GetOrder, GetOrdersByUsername. The native SQL the translation used for the first four and for the two order queries returned scalar columns, not the entity instances the caller reads by properties, so they were replaced; their SqlQuery files were dropped. GetLineItemsByOrderId returned a projection of five columns for the same reason; its LINQ form now returns the entity as well.",
    "GetCategory, GetCategoryList, GetProduct, GetProductListByCategory, SearchProductList and GetSequence select scalar fields in the order the caller reads them and are left as they were; GetInventoryQuantity stays native SQL, because no entity of the conversion maps '{{schema}}.inventory' as its own row and the query reads that table alone. GetSequence is not among the queries the caller runs; it is kept because the input has the statement.",
    "The HQL and SQL files are named after the method they hold, as the task requires ('MethodName.hql', 'MethodName.sql'); the translation had numbered them.",
    "The input states no parameter name for 'getSequence' beyond the property of the argument object; the parameter is named 'name' after that property, as the translation had it.",
    "No table, view or sequence is created or altered; '{{schema}}.supplier' is mapped by no entity, because no class of the input and no query of the input uses it."
  ]
}
```