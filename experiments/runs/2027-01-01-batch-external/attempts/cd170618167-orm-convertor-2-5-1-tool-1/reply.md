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
    return session.CreateSQLQuery(
        """
        SELECT CATEGORY.CATID AS categoryId, CATEGORY.NAME, CATEGORY.DESCN AS description
        FROM {{schema}}.CATEGORY AS CATEGORY
        WHERE CATEGORY.CATID = :categoryId
        """)
        .AddScalar("categoryId", NHibernateUtil.String)
        .AddScalar("NAME", NHibernateUtil.String)
        .AddScalar("description", NHibernateUtil.String)
        .SetParameter("categoryId", categoryId);
}
}
```

FILE: SqlQuery3.sql | SqlQuery
```sql
SELECT CATEGORY.CATID AS categoryId, CATEGORY.NAME, CATEGORY.DESCN AS description
FROM {{schema}}.CATEGORY AS CATEGORY
WHERE CATEGORY.CATID = @categoryId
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
    return session.CreateSQLQuery(
        """
        SELECT CATEGORY.CATID AS categoryId, CATEGORY.NAME, CATEGORY.DESCN AS description
        FROM {{schema}}.CATEGORY AS CATEGORY
        """)
        .AddScalar("categoryId", NHibernateUtil.String)
        .AddScalar("NAME", NHibernateUtil.String)
        .AddScalar("description", NHibernateUtil.String);
}
}
```

FILE: SqlQuery4.sql | SqlQuery
```sql
SELECT CATEGORY.CATID AS categoryId, CATEGORY.NAME, CATEGORY.DESCN AS description
FROM {{schema}}.CATEGORY AS CATEGORY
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

FILE: SqlQuery5.sql | SqlQuery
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
        SELECT I.ITEMID, LISTPRICE, UNITCOST, SUPPLIER AS supplierId, I.PRODUCTID AS [product.productId], NAME AS [product.name], P.DESCN AS [product.description], P.CATEGORY AS [product.categoryId], STATUS, ATTR1 AS attribute1, ATTR2 AS attribute2, ATTR3 AS attribute3, ATTR4 AS attribute4, ATTR5 AS attribute5, QTY AS quantity
        FROM {{schema}}.ITEM AS I
        INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID
        INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
        WHERE I.ITEMID = :itemId
        """)
        .SetParameter("itemId", itemId);
}
}
```

FILE: SqlQuery6.sql | SqlQuery
```sql
SELECT I.ITEMID, LISTPRICE, UNITCOST, SUPPLIER AS supplierId, I.PRODUCTID AS [product.productId], NAME AS [product.name], P.DESCN AS [product.description], P.CATEGORY AS [product.categoryId], STATUS, ATTR1 AS attribute1, ATTR2 AS attribute2, ATTR3 AS attribute3, ATTR4 AS attribute4, ATTR5 AS attribute5, QTY AS quantity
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

FILE: SqlQuery7.sql | SqlQuery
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
    return session.CreateSQLQuery(
        """
        SELECT LINEITEM.ORDERID, LINEITEM.LINENUM AS lineNumber, LINEITEM.ITEMID, LINEITEM.QUANTITY, LINEITEM.UNITPRICE
        FROM {{schema}}.LINEITEM AS LINEITEM
        WHERE LINEITEM.ORDERID = :orderId
        """)
        .AddScalar("ORDERID", NHibernateUtil.Int32)
        .AddScalar("lineNumber", NHibernateUtil.Int32)
        .AddScalar("ITEMID", NHibernateUtil.String)
        .AddScalar("QUANTITY", NHibernateUtil.Int32)
        .AddScalar("UNITPRICE", NHibernateUtil.Decimal)
        .SetParameter("orderId", orderId);
}
}
```

FILE: SqlQuery8.sql | SqlQuery
```sql
SELECT LINEITEM.ORDERID, LINEITEM.LINENUM AS lineNumber, LINEITEM.ITEMID, LINEITEM.QUANTITY, LINEITEM.UNITPRICE
FROM {{schema}}.LINEITEM AS LINEITEM
WHERE LINEITEM.ORDERID = @orderId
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
        SELECT BILLADDR1 AS billAddress1, BILLADDR2 AS billAddress2, BILLCITY, BILLCOUNTRY, BILLSTATE, BILLTOFIRSTNAME, BILLTOLASTNAME, BILLZIP, SHIPADDR1 AS shipAddress1, SHIPADDR2 AS shipAddress2, SHIPCITY, SHIPCOUNTRY, SHIPSTATE, SHIPTOFIRSTNAME, SHIPTOLASTNAME, SHIPZIP, CARDTYPE, COURIER, CREDITCARD, EXPRDATE AS expiryDate, LOCALE, ORDERDATE, ORDERS.ORDERID, TOTALPRICE, USERID AS username, STATUS
        FROM {{schema}}.ORDERS AS ORDERS
        INNER JOIN {{schema}}.ORDERSTATUS ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
        WHERE ORDERS.ORDERID = :orderId
        """)
        .SetParameter("orderId", orderId);
}
}
```

FILE: SqlQuery9.sql | SqlQuery
```sql
SELECT BILLADDR1 AS billAddress1, BILLADDR2 AS billAddress2, BILLCITY, BILLCOUNTRY, BILLSTATE, BILLTOFIRSTNAME, BILLTOLASTNAME, BILLZIP, SHIPADDR1 AS shipAddress1, SHIPADDR2 AS shipAddress2, SHIPCITY, SHIPCOUNTRY, SHIPSTATE, SHIPTOFIRSTNAME, SHIPTOLASTNAME, SHIPZIP, CARDTYPE, COURIER, CREDITCARD, EXPRDATE AS expiryDate, LOCALE, ORDERDATE, ORDERS.ORDERID, TOTALPRICE, USERID AS username, STATUS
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
        SELECT BILLADDR1 AS billAddress1, BILLADDR2 AS billAddress2, BILLCITY, BILLCOUNTRY, BILLSTATE, BILLTOFIRSTNAME, BILLTOLASTNAME, BILLZIP, SHIPADDR1 AS shipAddress1, SHIPADDR2 AS shipAddress2, SHIPCITY, SHIPCOUNTRY, SHIPSTATE, SHIPTOFIRSTNAME, SHIPTOLASTNAME, SHIPZIP, CARDTYPE, COURIER, CREDITCARD, EXPRDATE AS expiryDate, LOCALE, ORDERDATE, ORDERS.ORDERID, TOTALPRICE, USERID AS username, STATUS
        FROM {{schema}}.ORDERS AS ORDERS
        INNER JOIN {{schema}}.ORDERSTATUS ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
        WHERE ORDERS.USERID = :username
        ORDER BY ORDERDATE ASC
        """)
        .SetParameter("username", username);
}
}
```

FILE: SqlQuery10.sql | SqlQuery
```sql
SELECT BILLADDR1 AS billAddress1, BILLADDR2 AS billAddress2, BILLCITY, BILLCOUNTRY, BILLSTATE, BILLTOFIRSTNAME, BILLTOLASTNAME, BILLZIP, SHIPADDR1 AS shipAddress1, SHIPADDR2 AS shipAddress2, SHIPCITY, SHIPCOUNTRY, SHIPSTATE, SHIPTOFIRSTNAME, SHIPTOLASTNAME, SHIPZIP, CARDTYPE, COURIER, CREDITCARD, EXPRDATE AS expiryDate, LOCALE, ORDERDATE, ORDERS.ORDERID, TOTALPRICE, USERID AS username, STATUS
FROM {{schema}}.ORDERS AS ORDERS
INNER JOIN {{schema}}.ORDERSTATUS ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
WHERE ORDERS.USERID = @username
ORDER BY ORDERDATE ASC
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
    return session.CreateSQLQuery(
        """
        SELECT PRODUCT.PRODUCTID, PRODUCT.NAME, PRODUCT.DESCN AS description, PRODUCT.CATEGORY AS categoryId
        FROM {{schema}}.PRODUCT AS PRODUCT
        WHERE PRODUCT.PRODUCTID = :productId
        """)
        .AddScalar("PRODUCTID", NHibernateUtil.String)
        .AddScalar("NAME", NHibernateUtil.String)
        .AddScalar("description", NHibernateUtil.String)
        .AddScalar("categoryId", NHibernateUtil.String)
        .SetParameter("productId", productId);
}
}
```

FILE: SqlQuery11.sql | SqlQuery
```sql
SELECT PRODUCT.PRODUCTID, PRODUCT.NAME, PRODUCT.DESCN AS description, PRODUCT.CATEGORY AS categoryId
FROM {{schema}}.PRODUCT AS PRODUCT
WHERE PRODUCT.PRODUCTID = @productId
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
    return session.CreateSQLQuery(
        """
        SELECT PRODUCT.PRODUCTID, PRODUCT.NAME, PRODUCT.DESCN AS description, PRODUCT.CATEGORY AS categoryId
        FROM {{schema}}.PRODUCT AS PRODUCT
        WHERE PRODUCT.CATEGORY = :categoryId
        """)
        .AddScalar("PRODUCTID", NHibernateUtil.String)
        .AddScalar("NAME", NHibernateUtil.String)
        .AddScalar("description", NHibernateUtil.String)
        .AddScalar("categoryId", NHibernateUtil.String)
        .SetParameter("categoryId", categoryId);
}
}
```

FILE: SqlQuery12.sql | SqlQuery
```sql
SELECT PRODUCT.PRODUCTID, PRODUCT.NAME, PRODUCT.DESCN AS description, PRODUCT.CATEGORY AS categoryId
FROM {{schema}}.PRODUCT AS PRODUCT
WHERE PRODUCT.CATEGORY = @categoryId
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
    return session.CreateSQLQuery(
        """
        SELECT PRODUCT.PRODUCTID, PRODUCT.NAME, PRODUCT.DESCN AS description, PRODUCT.CATEGORY AS categoryId
        FROM {{schema}}.PRODUCT AS PRODUCT
        WHERE LOWER(PRODUCT.name) LIKE :keywords
        """)
        .AddScalar("PRODUCTID", NHibernateUtil.String)
        .AddScalar("NAME", NHibernateUtil.String)
        .AddScalar("description", NHibernateUtil.String)
        .AddScalar("categoryId", NHibernateUtil.String)
        .SetParameter("keywords", keywords);
}
}
```

FILE: SqlQuery13.sql | SqlQuery
```sql
SELECT PRODUCT.PRODUCTID, PRODUCT.NAME, PRODUCT.DESCN AS description, PRODUCT.CATEGORY AS categoryId
FROM {{schema}}.PRODUCT AS PRODUCT
WHERE LOWER(PRODUCT.name) LIKE @keywords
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
    return session.CreateSQLQuery(
        """
        SELECT SEQUENCE.name, SEQUENCE.nextid
        FROM {{schema}}.SEQUENCE AS SEQUENCE
        WHERE SEQUENCE.NAME = :name
        """)
        .AddScalar("name", NHibernateUtil.String)
        .AddScalar("nextid", NHibernateUtil.Int32)
        .SetParameter("name", name);
}
}
```

FILE: SqlQuery14.sql | SqlQuery
```sql
SELECT SEQUENCE.name, SEQUENCE.nextid
FROM {{schema}}.SEQUENCE AS SEQUENCE
WHERE SEQUENCE.NAME = @name
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Loss (Order.lineItems, unit Order.java, artifact JavaEntity): The initializer 'new ArrayList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (unit AccountMapper.xml, artifact XML): <cache> switches on the second-level cache of the mapper's namespace, which is how results are kept rather than what they are; the intermediate representation does not carry it and it was dropped.",
    "Loss (unit CategoryMapper.xml, artifact XML): <cache> switches on the second-level cache of the mapper's namespace, which is how results are kept rather than what they are; the intermediate representation does not carry it and it was dropped.",
    "Loss (unit ItemMapper.xml, artifact XML): <cache> switches on the second-level cache of the mapper's namespace, which is how results are kept rather than what they are; the intermediate representation does not carry it and it was dropped.",
    "Loss (unit LineItemMapper.xml, artifact XML): <cache> switches on the second-level cache of the mapper's namespace, which is how results are kept rather than what they are; the intermediate representation does not carry it and it was dropped.",
    "Loss (unit OrderMapper.xml, artifact XML): <cache> switches on the second-level cache of the mapper's namespace, which is how results are kept rather than what they are; the intermediate representation does not carry it and it was dropped.",
    "Loss (unit ProductMapper.xml, artifact XML): <cache> switches on the second-level cache of the mapper's namespace, which is how results are kept rather than what they are; the intermediate representation does not carry it and it was dropped.",
    "Loss (unit SequenceMapper.xml, artifact XML): <cache> switches on the second-level cache of the mapper's namespace, which is how results are kept rather than what they are; the intermediate representation does not carry it and it was dropped.",
    "Incompleteness: No database connection is configured, so the catalog cannot supply the facts the target could express; missing facts fall back to conventions (decision 015).",
    "Failure (Account): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (Category): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (Item): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (LineItem): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (Order): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (Product): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Failure (Sequence): The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated.",
    "Loss (query getAccountByUsername, unit AccountMapper.xml, artifact XML): The statement states resultType=\"Account\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Fallback (query getAccountByUsername, unit AccountMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.ACCOUNT', for which the output declares none: the target did not generate the entity 'Account' the table '{{schema}}.ACCOUNT' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query getAccountByUsername, unit AccountMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.SIGNON', for which the output declares none: no entity of the conversion maps the table '{{schema}}.SIGNON', so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query getAccountByUsername, unit AccountMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.PROFILE', for which the output declares none: no entity of the conversion maps the table '{{schema}}.PROFILE', so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query getAccountByUsername, unit AccountMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.BANNERDATA', for which the output declares none: no entity of the conversion maps the table '{{schema}}.BANNERDATA', so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Incompleteness (query getAccountByUsername, unit AccountMapper.xml, artifact CSharpQuery): The column 'USERNAME' of the result is typed by nothing the mapping states, so no AddScalar declares the row; NHibernate reads its columns in the types the driver reports.",
    "Loss (query getAccountByUsernameAndPassword, unit AccountMapper.xml, artifact XML): The statement states resultType=\"Account\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Incompleteness (query getAccountByUsernameAndPassword, unit AccountMapper.xml): No database connection is configured, so the catalog cannot say which entity of the conversion the table '{{schema}}.SIGNON' is; the source states no mapping for it, and a parameter compared with one of its columns cannot be typed (decision 105).",
    "Fallback (query getAccountByUsernameAndPassword, unit AccountMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.ACCOUNT', for which the output declares none: the target did not generate the entity 'Account' the table '{{schema}}.ACCOUNT' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query getAccountByUsernameAndPassword, unit AccountMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.SIGNON', for which the output declares none: no entity of the conversion maps the table '{{schema}}.SIGNON', so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query getAccountByUsernameAndPassword, unit AccountMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.PROFILE', for which the output declares none: no entity of the conversion maps the table '{{schema}}.PROFILE', so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query getAccountByUsernameAndPassword, unit AccountMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.BANNERDATA', for which the output declares none: no entity of the conversion maps the table '{{schema}}.BANNERDATA', so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Incompleteness (query getAccountByUsernameAndPassword, unit AccountMapper.xml, artifact CSharpQuery): The column 'USERNAME' of the result is typed by nothing the mapping states, so no AddScalar declares the row; NHibernate reads its columns in the types the driver reports.",
    "Loss (query getCategory, unit CategoryMapper.xml, artifact XML): The statement states resultType=\"Category\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Fallback (query getCategory, unit CategoryMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.CATEGORY', for which the output declares none: the target did not generate the entity 'Category' the table '{{schema}}.CATEGORY' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Loss (query getCategoryList, unit CategoryMapper.xml, artifact XML): The statement states resultType=\"Category\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Fallback (query getCategoryList, unit CategoryMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.CATEGORY', for which the output declares none: the target did not generate the entity 'Category' the table '{{schema}}.CATEGORY' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Loss (query getItemListByProduct, unit ItemMapper.xml, artifact XML): The statement states resultType=\"Item\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Loss (query getItemListByProduct, unit ItemMapper.xml, artifact XML): The alias \"product.productId\" tells MyBatis to map the column into the nested property 'product.productId' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Loss (query getItemListByProduct, unit ItemMapper.xml, artifact XML): The alias \"product.name\" tells MyBatis to map the column into the nested property 'product.name' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Loss (query getItemListByProduct, unit ItemMapper.xml, artifact XML): The alias \"product.description\" tells MyBatis to map the column into the nested property 'product.description' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Loss (query getItemListByProduct, unit ItemMapper.xml, artifact XML): The alias \"product.categoryId\" tells MyBatis to map the column into the nested property 'product.categoryId' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Fallback (query getItemListByProduct, unit ItemMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.ITEM', for which the output declares none: the target did not generate the entity 'Item' the table '{{schema}}.ITEM' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query getItemListByProduct, unit ItemMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.PRODUCT', for which the output declares none: the target did not generate the entity 'Product' the table '{{schema}}.PRODUCT' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Incompleteness (query getItemListByProduct, unit ItemMapper.xml, artifact CSharpQuery): The column 'supplierId' of the result is typed by nothing the mapping states, so no AddScalar declares the row; NHibernate reads its columns in the types the driver reports.",
    "Loss (query getItem, unit ItemMapper.xml, artifact XML): The statement states resultType=\"Item\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Loss (query getItem, unit ItemMapper.xml, artifact XML): The alias \"product.productId\" tells MyBatis to map the column into the nested property 'product.productId' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Loss (query getItem, unit ItemMapper.xml, artifact XML): The alias \"product.name\" tells MyBatis to map the column into the nested property 'product.name' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Loss (query getItem, unit ItemMapper.xml, artifact XML): The alias \"product.description\" tells MyBatis to map the column into the nested property 'product.description' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Loss (query getItem, unit ItemMapper.xml, artifact XML): The alias \"product.categoryId\" tells MyBatis to map the column into the nested property 'product.categoryId' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Fallback (query getItem, unit ItemMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.ITEM', for which the output declares none: the target did not generate the entity 'Item' the table '{{schema}}.ITEM' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query getItem, unit ItemMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.INVENTORY', for which the output declares none: no entity of the conversion maps the table '{{schema}}.INVENTORY', so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query getItem, unit ItemMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.PRODUCT', for which the output declares none: the target did not generate the entity 'Product' the table '{{schema}}.PRODUCT' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Incompleteness (query getItem, unit ItemMapper.xml, artifact CSharpQuery): The column 'supplierId' of the result is typed by nothing the mapping states, so no AddScalar declares the row; NHibernate reads its columns in the types the driver reports.",
    "Loss (query getInventoryQuantity, unit ItemMapper.xml, artifact XML): The statement states resultType=\"int\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Fallback (query getInventoryQuantity, unit ItemMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.INVENTORY', for which the output declares none: no entity of the conversion maps the table '{{schema}}.INVENTORY', so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Incompleteness (query getInventoryQuantity, unit ItemMapper.xml, artifact CSharpQuery): The column 'value' of the result is typed by nothing the mapping states, so no AddScalar declares the row; NHibernate reads its columns in the types the driver reports.",
    "Loss (query getLineItemsByOrderId, unit LineItemMapper.xml, artifact XML): The statement states resultType=\"LineItem\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Fallback (query getLineItemsByOrderId, unit LineItemMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.LINEITEM', for which the output declares none: the target did not generate the entity 'LineItem' the table '{{schema}}.LINEITEM' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Loss (query getOrder, unit OrderMapper.xml, artifact XML): The statement states resultType=\"Order\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Incompleteness (query getOrder, unit OrderMapper.xml): No database connection is configured, so the catalog cannot say which entity of the conversion the table '{{schema}}.ORDERS' is; the source states no mapping for it, and a parameter compared with one of its columns cannot be typed (decision 105).",
    "Fallback (query getOrder, unit OrderMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.ORDERS', for which the output declares none: the target did not generate the entity 'Order' the table '{{schema}}.ORDERS' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query getOrder, unit OrderMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.ORDERSTATUS', for which the output declares none: no entity of the conversion maps the table '{{schema}}.ORDERSTATUS', so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Incompleteness (query getOrder, unit OrderMapper.xml, artifact CSharpQuery): The column 'billAddress1' of the result is typed by nothing the mapping states, so no AddScalar declares the row; NHibernate reads its columns in the types the driver reports.",
    "Loss (query getOrdersByUsername, unit OrderMapper.xml, artifact XML): The statement states resultType=\"Order\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Fallback (query getOrdersByUsername, unit OrderMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.ORDERS', for which the output declares none: the target did not generate the entity 'Order' the table '{{schema}}.ORDERS' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query getOrdersByUsername, unit OrderMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.ORDERSTATUS', for which the output declares none: no entity of the conversion maps the table '{{schema}}.ORDERSTATUS', so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Incompleteness (query getOrdersByUsername, unit OrderMapper.xml, artifact CSharpQuery): The column 'billAddress1' of the result is typed by nothing the mapping states, so no AddScalar declares the row; NHibernate reads its columns in the types the driver reports.",
    "Loss (query getProduct, unit ProductMapper.xml, artifact XML): The statement states resultType=\"Product\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Fallback (query getProduct, unit ProductMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.PRODUCT', for which the output declares none: the target did not generate the entity 'Product' the table '{{schema}}.PRODUCT' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Loss (query getProductListByCategory, unit ProductMapper.xml, artifact XML): The statement states resultType=\"Product\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Fallback (query getProductListByCategory, unit ProductMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.PRODUCT', for which the output declares none: the target did not generate the entity 'Product' the table '{{schema}}.PRODUCT' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Loss (query searchProductList, unit ProductMapper.xml, artifact XML): The statement states resultType=\"Product\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Fallback (query searchProductList, unit ProductMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.PRODUCT', for which the output declares none: the target did not generate the entity 'Product' the table '{{schema}}.PRODUCT' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Loss (query getSequence, unit SequenceMapper.xml, artifact XML): The statement states resultType=\"Sequence\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Fallback (query getSequence, unit SequenceMapper.xml, artifact CSharpQuery): The query language of NHibernate names entities, and the query reads the table '{{schema}}.SEQUENCE', for which the output declares none: the target did not generate the entity 'Sequence' the table '{{schema}}.SEQUENCE' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect."
  ]
}
```
