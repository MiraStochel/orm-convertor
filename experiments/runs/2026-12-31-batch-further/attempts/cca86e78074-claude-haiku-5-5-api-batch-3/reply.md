FILE: Domain.cs | CSharpEntity
```csharp
using System;
using System.Collections.Generic;

namespace org.mybatis.jpetstore.domain;

public class Account
{
    public virtual string username { get; set; } = null!;
    public virtual string password { get; set; } = null!;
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
    public virtual string languagePreference { get; set; } = null!;
    public virtual string favouriteCategoryId { get; set; } = null!;
    public virtual bool listOption { get; set; }
    public virtual bool bannerOption { get; set; }
    public virtual string? bannerName { get; set; }
}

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
    public virtual Product product { get; set; } = null!;
    public virtual int quantity { get; set; }
    public virtual bool hasInventory { get; set; }
}

public class LineItem
{
    public virtual int orderId { get; set; }
    public virtual int lineNumber { get; set; }
    public virtual int quantity { get; set; }
    public virtual string itemId { get; set; } = null!;
    public virtual decimal unitPrice { get; set; }
    public virtual Item? item { get; set; }
    public virtual decimal? total { get; set; }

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

        return orderId == other.orderId
            && lineNumber == other.lineNumber;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(orderId, lineNumber);
    }
}

public class Order
{
    public virtual int orderId { get; set; }
    public virtual int statusLineNumber { get; set; }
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
    public virtual string status { get; set; } = null!;
    public virtual IList<LineItem> lineItems { get; set; } = new List<LineItem>();

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not Order other)
        {
            return false;
        }

        return orderId == other.orderId
            && statusLineNumber == other.statusLineNumber;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(orderId, statusLineNumber);
    }
}

public class Product
{
    private string _productId = null!;

    public virtual string productId
    {
        get => _productId;
        set => _productId = value.Trim();
    }

    public virtual string categoryId { get; set; } = null!;
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
}

public class Sequence
{
    public virtual string name { get; set; } = null!;
    public virtual int nextId { get; set; }
}
```

FILE: Domain.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.mybatis.jpetstore.domain">

  <class name="Account" mutable="false">
    <subselect>
      SELECT
        SIGNON.USERNAME AS username,
        SIGNON.PASSWORD AS password,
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
        CAST(CASE WHEN PROFILE.MYLISTOPT != 0 THEN 1 ELSE 0 END AS BIT) AS listOption,
        CAST(CASE WHEN PROFILE.BANNEROPT != 0 THEN 1 ELSE 0 END AS BIT) AS bannerOption,
        BANNERDATA.BANNERNAME AS bannerName
      FROM [{{schema}}].[ACCOUNT]
      INNER JOIN [{{schema}}].[SIGNON] ON SIGNON.USERNAME = ACCOUNT.USERID
      INNER JOIN [{{schema}}].[PROFILE] ON PROFILE.USERID = ACCOUNT.USERID
      INNER JOIN [{{schema}}].[BANNERDATA] ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
    </subselect>
    <id name="username" column="username" type="String">
      <generator class="assigned" />
    </id>
    <property name="password" column="password" type="String" />
    <property name="email" column="email" type="String" />
    <property name="firstName" column="firstName" type="String" />
    <property name="lastName" column="lastName" type="String" />
    <property name="status" column="status" type="String" />
    <property name="address1" column="address1" type="String" />
    <property name="address2" column="address2" type="String" />
    <property name="city" column="city" type="String" />
    <property name="state" column="state" type="String" />
    <property name="zip" column="zip" type="String" />
    <property name="country" column="country" type="String" />
    <property name="phone" column="phone" type="String" />
    <property name="languagePreference" column="languagePreference" type="String" />
    <property name="favouriteCategoryId" column="favouriteCategoryId" type="String" />
    <property name="listOption" column="listOption" type="Boolean" />
    <property name="bannerOption" column="bannerOption" type="Boolean" />
    <property name="bannerName" column="bannerName" type="String" />
  </class>

  <class name="Category" table="category" schema="{{schema}}">
    <id name="categoryId" column="catid" type="String">
      <generator class="assigned" />
    </id>
    <property name="name" column="name" type="String" />
    <property name="description" column="descn" type="String" />
  </class>

  <class name="Product" table="product" schema="{{schema}}">
    <id name="productId" column="productid" type="String">
      <generator class="assigned" />
    </id>
    <property name="categoryId" column="category" type="String" not-null="true" />
    <property name="name" column="name" type="String" />
    <property name="description" column="descn" type="String" />
  </class>

  <class name="Item" mutable="false">
    <subselect>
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
        I.PRODUCTID AS productId,
        ISNULL(V.QTY, 0) AS quantity,
        CAST(CASE WHEN V.ITEMID IS NULL THEN 0 ELSE 1 END AS BIT) AS hasInventory
      FROM [{{schema}}].[ITEM] AS I
      INNER JOIN [{{schema}}].[PRODUCT] AS P ON P.PRODUCTID = I.PRODUCTID
      LEFT OUTER JOIN [{{schema}}].[INVENTORY] AS V ON V.ITEMID = I.ITEMID
    </subselect>
    <id name="itemId" column="itemId" type="String">
      <generator class="assigned" />
    </id>
    <property name="listPrice" column="listPrice" type="Decimal" />
    <property name="unitCost" column="unitCost" type="Decimal" />
    <property name="supplierId" column="supplierId" type="Int32" />
    <property name="status" column="status" type="String" />
    <property name="attribute1" column="attribute1" type="String" />
    <property name="attribute2" column="attribute2" type="String" />
    <property name="attribute3" column="attribute3" type="String" />
    <property name="attribute4" column="attribute4" type="String" />
    <property name="attribute5" column="attribute5" type="String" />
    <many-to-one name="product" class="Product" column="productId" not-null="true" />
    <property name="quantity" column="quantity" type="Int32" />
    <property name="hasInventory" column="hasInventory" type="Boolean" />
  </class>

  <class name="LineItem" table="lineitem" schema="{{schema}}">
    <composite-id>
      <key-property name="orderId" column="orderid" type="Int32" />
      <key-property name="lineNumber" column="linenum" type="Int32" />
    </composite-id>
    <property name="quantity" column="quantity" type="Int32" not-null="true" />
    <property name="itemId" column="itemid" type="String" not-null="true" />
    <property name="unitPrice" column="unitprice" type="Decimal" not-null="true" />
  </class>

  <class name="Order" mutable="false">
    <subselect>
      SELECT
        ORDERS.ORDERID AS orderId,
        ORDERSTATUS.LINENUM AS statusLineNumber,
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
        ORDERS.TOTALPRICE AS totalPrice,
        ORDERS.USERID AS username,
        ORDERSTATUS.STATUS AS status
      FROM [{{schema}}].[ORDERS]
      INNER JOIN [{{schema}}].[ORDERSTATUS] ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
    </subselect>
    <composite-id>
      <key-property name="orderId" column="orderId" type="Int32" />
      <key-property name="statusLineNumber" column="statusLineNumber" type="Int32" />
    </composite-id>
    <property name="billAddress1" column="billAddress1" type="String" />
    <property name="billAddress2" column="billAddress2" type="String" />
    <property name="billCity" column="billCity" type="String" />
    <property name="billCountry" column="billCountry" type="String" />
    <property name="billState" column="billState" type="String" />
    <property name="billToFirstName" column="billToFirstName" type="String" />
    <property name="billToLastName" column="billToLastName" type="String" />
    <property name="billZip" column="billZip" type="String" />
    <property name="shipAddress1" column="shipAddress1" type="String" />
    <property name="shipAddress2" column="shipAddress2" type="String" />
    <property name="shipCity" column="shipCity" type="String" />
    <property name="shipCountry" column="shipCountry" type="String" />
    <property name="shipState" column="shipState" type="String" />
    <property name="shipToFirstName" column="shipToFirstName" type="String" />
    <property name="shipToLastName" column="shipToLastName" type="String" />
    <property name="shipZip" column="shipZip" type="String" />
    <property name="cardType" column="cardType" type="String" />
    <property name="courier" column="courier" type="String" />
    <property name="creditCard" column="creditCard" type="String" />
    <property name="expiryDate" column="expiryDate" type="String" />
    <property name="locale" column="locale" type="String" />
    <property name="orderDate" column="orderDate" type="DateTime" />
    <property name="totalPrice" column="totalPrice" type="Decimal" />
    <property name="username" column="username" type="String" />
    <property name="status" column="status" type="String" />
  </class>

  <class name="Sequence" table="sequence" schema="{{schema}}">
    <id name="name" column="name" type="String">
      <generator class="assigned" />
    </id>
    <property name="nextId" column="nextid" type="Int32" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: GetAccountByUsernameQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameQuery
{
    public static IQuery GetAccountByUsername(ISession session, string username)
    {
        return session.CreateQuery("from Account a where a.username = :username")
            .SetParameter("username", username);
    }
}
```

FILE: GetAccountByUsername.hql | HqlQuery
```hql
from Account a where a.username = :username
```

FILE: GetAccountByUsernameAndPasswordQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static IQuery GetAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        return session.CreateQuery("from Account a where a.username = :username and a.password = :password")
            .SetParameter("username", username)
            .SetParameter("password", password);
    }
}
```

FILE: GetAccountByUsernameAndPassword.hql | HqlQuery
```hql
from Account a where a.username = :username and a.password = :password
```

FILE: GetCategoryQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
    public static IQuery GetCategory(ISession session, string categoryId)
    {
        return session.CreateQuery("from Category c where c.categoryId = :categoryId")
            .SetParameter("categoryId", categoryId);
    }
}
```

FILE: GetCategory.hql | HqlQuery
```hql
from Category c where c.categoryId = :categoryId
```

FILE: GetCategoryListQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryListQuery
{
    public static IQuery GetCategoryList(ISession session)
    {
        return session.CreateQuery("from Category c");
    }
}
```

FILE: GetCategoryList.hql | HqlQuery
```hql
from Category c
```

FILE: GetItemListByProductQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    public static IQuery GetItemListByProduct(ISession session, string productId)
    {
        return session.CreateQuery("from Item i where i.product.productId = :productId")
            .SetParameter("productId", productId);
    }
}
```

FILE: GetItemListByProduct.hql | HqlQuery
```hql
from Item i where i.product.productId = :productId
```

FILE: GetItemQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    public static IQuery GetItem(ISession session, string itemId)
    {
        return session.CreateQuery("from Item i where i.itemId = :itemId and i.hasInventory = true")
            .SetParameter("itemId", itemId);
    }
}
```

FILE: GetItem.hql | HqlQuery
```hql
from Item i where i.itemId = :itemId and i.hasInventory = true
```

FILE: GetInventoryQuantityQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    public static IQuery GetInventoryQuantity(ISession session, string itemId)
    {
        return session.CreateSQLQuery("SELECT QTY AS value FROM [{{schema}}].[INVENTORY] WHERE ITEMID = :itemId")
            .SetParameter("itemId", itemId);
    }
}
```

FILE: GetInventoryQuantity.sql | SqlQuery
```sql
SELECT QTY AS value FROM [{{schema}}].[INVENTORY] WHERE ITEMID = :itemId
```

FILE: GetLineItemsByOrderIdQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
    public static IQuery GetLineItemsByOrderId(ISession session, int orderId)
    {
        return session.CreateQuery("from LineItem l where l.orderId = :orderId")
            .SetParameter("orderId", orderId);
    }
}
```

FILE: GetLineItemsByOrderId.hql | HqlQuery
```hql
from LineItem l where l.orderId = :orderId
```

FILE: GetOrderQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    public static IQuery GetOrder(ISession session, int orderId)
    {
        return session.CreateQuery("from Order o where o.orderId = :orderId")
            .SetParameter("orderId", orderId);
    }
}
```

FILE: GetOrder.hql | HqlQuery
```hql
from Order o where o.orderId = :orderId
```

FILE: GetOrdersByUsernameQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    public static IQuery GetOrdersByUsername(ISession session, string username)
    {
        return session.CreateQuery("from Order o where o.username = :username order by o.orderDate")
            .SetParameter("username", username);
    }
}
```

FILE: GetOrdersByUsername.hql | HqlQuery
```hql
from Order o where o.username = :username order by o.orderDate
```

FILE: GetProductQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
    public static IQuery GetProduct(ISession session, string productId)
    {
        return session.CreateQuery("from Product p where p.productId = :productId")
            .SetParameter("productId", productId);
    }
}
```

FILE: GetProduct.hql | HqlQuery
```hql
from Product p where p.productId = :productId
```

FILE: GetProductListByCategoryQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
    public static IQuery GetProductListByCategory(ISession session, string categoryId)
    {
        return session.CreateQuery("from Product p where p.categoryId = :categoryId")
            .SetParameter("categoryId", categoryId);
    }
}
```

FILE: GetProductListByCategory.hql | HqlQuery
```hql
from Product p where p.categoryId = :categoryId
```

FILE: SearchProductListQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
    public static IQuery SearchProductList(ISession session, string keywords)
    {
        return session.CreateQuery("from Product p where lower(p.name) like :keywords")
            .SetParameter("keywords", keywords);
    }
}
```

FILE: SearchProductList.hql | HqlQuery
```hql
from Product p where lower(p.name) like :keywords
```

FILE: GetSequenceQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
    public static IQuery GetSequence(ISession session, Sequence sequence)
    {
        return session.CreateQuery("from Sequence s where s.name = :name")
            .SetParameter("name", sequence.name);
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
  "model": "Claude, an Anthropic model; the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity namespace org.mybatis.jpetstore.domain is taken from the Java package of the domain classes; all query files use that namespace.",
    "Property names keep the Java property names in camelCase (username, firstName, favouriteCategoryId, ...); query method names keep the PascalCase names given by the caller.",
    "Account, Item and Order are read-only classes mapped with <subselect> (mutable=false), because the MyBatis queries join several tables, and one join condition (PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY) joins on a non-key column that a <join> cannot express. Each subselect carries the same inner joins as the MyBatis SQL.",
    "The Account id (username) is unique per row of the account join: ACCOUNT, SIGNON, PROFILE and BANNERDATA are each keyed so that one account yields at most one row.",
    "Account.password is mapped so that the password filter can be expressed in HQL. MyBatis leaves password null in these queries; the caller does not read it.",
    "listOption and bannerOption are int columns read as booleans through CAST(CASE WHEN col != 0 THEN 1 ELSE 0 END AS BIT); NULL gives false, the MyBatis default for a primitive boolean.",
    "Item.supplierId and Item.quantity are wrapped in ISNULL(..., 0), matching the MyBatis default 0 for a NULL or unselected primitive int. getItemListByProduct does not select quantity.",
    "Item.hasInventory is an extra property not present in the input. It carries the inner join to INVENTORY required by getItem, while getItemListByProduct does not require an inventory row, as in MyBatis.",
    "Item.product is a lazy many-to-one to Product through productId, as MyBatis nests product data. The product columns are not in the caller's field lists.",
    "Order uses the composite id (orderId, statusLineNumber). statusLineNumber is an extra property not present in the input. Each row of the ORDERS to ORDERSTATUS join is one entity, as MyBatis returns one Order per row, so an order with several status rows yields several entities.",
    "getOrdersByUsername orders by orderDate only, as the input does. Orders with equal orderDate may come back in any order, so their relative order may differ from MyBatis.",
    "GetInventoryQuantity is native SQL against INVENTORY alone, since the MyBatis statement does not join ITEM. NHibernate returns the single selected column as a scalar per row, not as a one-element array; I did not add a result transformer.",
    "Setters of Category.categoryId, Item.itemId and Product.productId trim the value, as the Java setters do. This applies when NHibernate hydrates the id.",
    "LineItem.item and LineItem.total, and Order.lineItems, are not mapped, because the MyBatis queries do not populate them. LineItem and Order override Equals and GetHashCode because their keys are composite.",
    "Java date and timestamp columns: the orders date column is mapped as DateTime. The orderstatus timestamp column is not used and is not mapped.",
    "decimal(10,2) columns map to decimal; nullable columns map to nullable C# types (decimal?, string?). Non-null reference properties carry the null-forgiving initializer and no attributes.",
    "GetSequence is the translation of SequenceMapper.getSequence and is not in the caller's list. It takes the Sequence parameter, as the input does, and binds :name from sequence.name.",
    "Java interface methods without an XML statement (insert and update methods of Account, Item, LineItem, Order and Sequence, and ItemMapper.updateInventoryQuantity) have no SQL in the input and are not translated.",
    "The HQL entity name Order is assumed to parse as an entity name in NHibernate HQL.",
    "No identifier needs quoting: the table names category, product, sequence and lineitem and the column names used are not T-SQL reserved words; the mapping uses no backtick quoting and no bracketed names.",
    "The LIKE pattern in SearchProductList is passed by the caller in the same form as the MyBatis #{keywords} value, with lower(name) on the database side.",
    "Comparisons with varchar columns use the nvarchar parameters NHibernate infers from the CLR type, under the same CI_AS collation as the MyBatis parameters."
  ]
}
```