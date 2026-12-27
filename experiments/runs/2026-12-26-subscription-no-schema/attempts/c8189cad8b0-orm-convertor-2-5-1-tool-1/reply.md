FILE: GetAccountByUsernameQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetAccountByUsernameQuery {
public static Query getAccountByUsername(EntityManager em, String username) {
    return em.createNativeQuery("""
        SELECT SIGNON.USERNAME, ACCOUNT.EMAIL, ACCOUNT.FIRSTNAME, ACCOUNT.LASTNAME, ACCOUNT.STATUS, ACCOUNT.ADDR1 AS address1, ACCOUNT.ADDR2 AS address2, ACCOUNT.CITY, ACCOUNT.STATE, ACCOUNT.ZIP, ACCOUNT.COUNTRY, ACCOUNT.PHONE, PROFILE.LANGPREF AS languagePreference, PROFILE.FAVCATEGORY AS favouriteCategoryId, PROFILE.MYLISTOPT AS listOption, PROFILE.BANNEROPT AS bannerOption, BANNERDATA.BANNERNAME
        FROM {{schema}}.ACCOUNT AS ACCOUNT
        INNER JOIN {{schema}}.SIGNON SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
        INNER JOIN {{schema}}.PROFILE PROFILE ON PROFILE.USERID = ACCOUNT.USERID
        INNER JOIN {{schema}}.BANNERDATA BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
        WHERE ACCOUNT.USERID = ?1
        """)
        .setParameter(1, username);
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

FILE: GetAccountByUsernameAndPasswordQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetAccountByUsernameAndPasswordQuery {
public static Query getAccountByUsernameAndPassword(EntityManager em, String username, String password) {
    return em.createNativeQuery("""
        SELECT SIGNON.USERNAME, ACCOUNT.EMAIL, ACCOUNT.FIRSTNAME, ACCOUNT.LASTNAME, ACCOUNT.STATUS, ACCOUNT.ADDR1 AS address1, ACCOUNT.ADDR2 AS address2, ACCOUNT.CITY, ACCOUNT.STATE, ACCOUNT.ZIP, ACCOUNT.COUNTRY, ACCOUNT.PHONE, PROFILE.LANGPREF AS languagePreference, PROFILE.FAVCATEGORY AS favouriteCategoryId, PROFILE.MYLISTOPT AS listOption, PROFILE.BANNEROPT AS bannerOption, BANNERDATA.BANNERNAME
        FROM {{schema}}.ACCOUNT AS ACCOUNT
        INNER JOIN {{schema}}.SIGNON SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
        INNER JOIN {{schema}}.PROFILE PROFILE ON PROFILE.USERID = ACCOUNT.USERID
        INNER JOIN {{schema}}.BANNERDATA BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
        WHERE ACCOUNT.USERID = ?1 AND SIGNON.PASSWORD = ?2
        """)
        .setParameter(1, username)
        .setParameter(2, password);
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

FILE: GetCategoryQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetCategoryQuery {
public static Query getCategory(EntityManager em, String categoryId) {
    return em.createNativeQuery("""
        SELECT CATEGORY.CATID AS categoryId, CATEGORY.NAME, CATEGORY.DESCN AS description
        FROM {{schema}}.CATEGORY AS CATEGORY
        WHERE CATEGORY.CATID = ?1
        """)
        .setParameter(1, categoryId);
}
}
```

FILE: SqlQuery3.sql | SqlQuery
```sql
SELECT CATEGORY.CATID AS categoryId, CATEGORY.NAME, CATEGORY.DESCN AS description
FROM {{schema}}.CATEGORY AS CATEGORY
WHERE CATEGORY.CATID = @categoryId
```

FILE: GetCategoryListQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetCategoryListQuery {
public static Query getCategoryList(EntityManager em) {
    return em.createNativeQuery("""
        SELECT CATEGORY.CATID AS categoryId, CATEGORY.NAME, CATEGORY.DESCN AS description
        FROM {{schema}}.CATEGORY AS CATEGORY
        """);
}
}
```

FILE: SqlQuery4.sql | SqlQuery
```sql
SELECT CATEGORY.CATID AS categoryId, CATEGORY.NAME, CATEGORY.DESCN AS description
FROM {{schema}}.CATEGORY AS CATEGORY
```

FILE: GetItemListByProductQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetItemListByProductQuery {
public static Query getItemListByProduct(EntityManager em, String productId) {
    return em.createNativeQuery("""
        SELECT I.ITEMID, I.LISTPRICE, I.UNITCOST, SUPPLIER AS supplierId, I.PRODUCTID AS [product.productId], P.NAME AS [product.name], P.DESCN AS [product.description], P.CATEGORY AS [product.categoryId], I.STATUS, ATTR1 AS attribute1, ATTR2 AS attribute2, ATTR3 AS attribute3, ATTR4 AS attribute4, ATTR5 AS attribute5
        FROM {{schema}}.ITEM AS I
        INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
        WHERE I.PRODUCTID = ?1
        """)
        .setParameter(1, productId);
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

FILE: GetItemQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetItemQuery {
public static Query getItem(EntityManager em, String itemId) {
    return em.createNativeQuery("""
        SELECT I.ITEMID, LISTPRICE, UNITCOST, SUPPLIER AS supplierId, I.PRODUCTID AS [product.productId], NAME AS [product.name], P.DESCN AS [product.description], P.CATEGORY AS [product.categoryId], STATUS, ATTR1 AS attribute1, ATTR2 AS attribute2, ATTR3 AS attribute3, ATTR4 AS attribute4, ATTR5 AS attribute5, QTY AS quantity
        FROM {{schema}}.ITEM AS I
        INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID
        INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
        WHERE I.ITEMID = ?1
        """)
        .setParameter(1, itemId);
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

FILE: GetInventoryQuantityQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetInventoryQuantityQuery {
public static Query getInventoryQuantity(EntityManager em, String itemId) {
    return em.createNativeQuery("""
        SELECT INVENTORY.QTY AS value
        FROM {{schema}}.INVENTORY AS INVENTORY
        WHERE INVENTORY.ITEMID = ?1
        """)
        .setParameter(1, itemId);
}
}
```

FILE: SqlQuery7.sql | SqlQuery
```sql
SELECT INVENTORY.QTY AS value
FROM {{schema}}.INVENTORY AS INVENTORY
WHERE INVENTORY.ITEMID = @itemId
```

FILE: GetLineItemsByOrderIdQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetLineItemsByOrderIdQuery {
public static Query getLineItemsByOrderId(EntityManager em, int orderId) {
    return em.createNativeQuery("""
        SELECT LINEITEM.ORDERID, LINEITEM.LINENUM AS lineNumber, LINEITEM.ITEMID, LINEITEM.QUANTITY, LINEITEM.UNITPRICE
        FROM {{schema}}.LINEITEM AS LINEITEM
        WHERE LINEITEM.ORDERID = ?1
        """)
        .setParameter(1, orderId);
}
}
```

FILE: SqlQuery8.sql | SqlQuery
```sql
SELECT LINEITEM.ORDERID, LINEITEM.LINENUM AS lineNumber, LINEITEM.ITEMID, LINEITEM.QUANTITY, LINEITEM.UNITPRICE
FROM {{schema}}.LINEITEM AS LINEITEM
WHERE LINEITEM.ORDERID = @orderId
```

FILE: GetOrderQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetOrderQuery {
public static Query getOrder(EntityManager em, int orderId) {
    return em.createNativeQuery("""
        SELECT BILLADDR1 AS billAddress1, BILLADDR2 AS billAddress2, BILLCITY, BILLCOUNTRY, BILLSTATE, BILLTOFIRSTNAME, BILLTOLASTNAME, BILLZIP, SHIPADDR1 AS shipAddress1, SHIPADDR2 AS shipAddress2, SHIPCITY, SHIPCOUNTRY, SHIPSTATE, SHIPTOFIRSTNAME, SHIPTOLASTNAME, SHIPZIP, CARDTYPE, COURIER, CREDITCARD, EXPRDATE AS expiryDate, LOCALE, ORDERDATE, ORDERS.ORDERID, TOTALPRICE, USERID AS username, STATUS
        FROM {{schema}}.ORDERS AS ORDERS
        INNER JOIN {{schema}}.ORDERSTATUS ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
        WHERE ORDERS.ORDERID = ?1
        """)
        .setParameter(1, orderId);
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

FILE: GetOrdersByUsernameQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetOrdersByUsernameQuery {
public static Query getOrdersByUsername(EntityManager em, String username) {
    return em.createNativeQuery("""
        SELECT BILLADDR1 AS billAddress1, BILLADDR2 AS billAddress2, BILLCITY, BILLCOUNTRY, BILLSTATE, BILLTOFIRSTNAME, BILLTOLASTNAME, BILLZIP, SHIPADDR1 AS shipAddress1, SHIPADDR2 AS shipAddress2, SHIPCITY, SHIPCOUNTRY, SHIPSTATE, SHIPTOFIRSTNAME, SHIPTOLASTNAME, SHIPZIP, CARDTYPE, COURIER, CREDITCARD, EXPRDATE AS expiryDate, LOCALE, ORDERDATE, ORDERS.ORDERID, TOTALPRICE, USERID AS username, STATUS
        FROM {{schema}}.ORDERS AS ORDERS
        INNER JOIN {{schema}}.ORDERSTATUS ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
        WHERE ORDERS.USERID = ?1
        ORDER BY ORDERDATE ASC
        """)
        .setParameter(1, username);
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

FILE: GetProductQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetProductQuery {
public static Query getProduct(EntityManager em, String productId) {
    return em.createNativeQuery("""
        SELECT PRODUCT.PRODUCTID, PRODUCT.NAME, PRODUCT.DESCN AS description, PRODUCT.CATEGORY AS categoryId
        FROM {{schema}}.PRODUCT AS PRODUCT
        WHERE PRODUCT.PRODUCTID = ?1
        """)
        .setParameter(1, productId);
}
}
```

FILE: SqlQuery11.sql | SqlQuery
```sql
SELECT PRODUCT.PRODUCTID, PRODUCT.NAME, PRODUCT.DESCN AS description, PRODUCT.CATEGORY AS categoryId
FROM {{schema}}.PRODUCT AS PRODUCT
WHERE PRODUCT.PRODUCTID = @productId
```

FILE: GetProductListByCategoryQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetProductListByCategoryQuery {
public static Query getProductListByCategory(EntityManager em, String categoryId) {
    return em.createNativeQuery("""
        SELECT PRODUCT.PRODUCTID, PRODUCT.NAME, PRODUCT.DESCN AS description, PRODUCT.CATEGORY AS categoryId
        FROM {{schema}}.PRODUCT AS PRODUCT
        WHERE PRODUCT.CATEGORY = ?1
        """)
        .setParameter(1, categoryId);
}
}
```

FILE: SqlQuery12.sql | SqlQuery
```sql
SELECT PRODUCT.PRODUCTID, PRODUCT.NAME, PRODUCT.DESCN AS description, PRODUCT.CATEGORY AS categoryId
FROM {{schema}}.PRODUCT AS PRODUCT
WHERE PRODUCT.CATEGORY = @categoryId
```

FILE: SearchProductListQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class SearchProductListQuery {
public static Query searchProductList(EntityManager em, String keywords) {
    return em.createNativeQuery("""
        SELECT PRODUCT.PRODUCTID, PRODUCT.NAME, PRODUCT.DESCN AS description, PRODUCT.CATEGORY AS categoryId
        FROM {{schema}}.PRODUCT AS PRODUCT
        WHERE LOWER(PRODUCT.name) LIKE ?1
        """)
        .setParameter(1, keywords);
}
}
```

FILE: SqlQuery13.sql | SqlQuery
```sql
SELECT PRODUCT.PRODUCTID, PRODUCT.NAME, PRODUCT.DESCN AS description, PRODUCT.CATEGORY AS categoryId
FROM {{schema}}.PRODUCT AS PRODUCT
WHERE LOWER(PRODUCT.name) LIKE @keywords
```

FILE: GetSequenceQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetSequenceQuery {
public static Query getSequence(EntityManager em, String name) {
    return em.createNativeQuery("""
        SELECT SEQUENCE.name, SEQUENCE.nextid
        FROM {{schema}}.SEQUENCE AS SEQUENCE
        WHERE SEQUENCE.NAME = ?1
        """)
        .setParameter(1, name);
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
    "Fallback (query getAccountByUsername, unit AccountMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.ACCOUNT', for which the output declares none: the target did not generate the entity 'Account' the table '{{schema}}.ACCOUNT' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query getAccountByUsername, unit AccountMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.SIGNON', for which the output declares none: no entity of the conversion maps the table '{{schema}}.SIGNON', so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query getAccountByUsername, unit AccountMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.PROFILE', for which the output declares none: no entity of the conversion maps the table '{{schema}}.PROFILE', so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query getAccountByUsername, unit AccountMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.BANNERDATA', for which the output declares none: no entity of the conversion maps the table '{{schema}}.BANNERDATA', so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Incompleteness (query getAccountByUsername, unit AccountMapper.xml, artifact JavaQuery): EclipseLink hands a value of a fixed-width column (CHAR, NCHAR) over without the trailing spaces SQL pads it with, and neither the source nor a catalog states the database type of 'ACCOUNT.email', 'ACCOUNT.firstName', 'ACCOUNT.lastName', 'ACCOUNT.status', 'ACCOUNT.ADDR1', 'ACCOUNT.ADDR2', 'ACCOUNT.city', 'ACCOUNT.state', 'ACCOUNT.zip', 'ACCOUNT.country', 'ACCOUNT.phone'; if such a column is fixed-width, its value comes back trimmed. A conversion with a database connection writes the projection so that the padding stays (decision 169).",
    "Loss (query getAccountByUsernameAndPassword, unit AccountMapper.xml, artifact XML): The statement states resultType=\"Account\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Incompleteness (query getAccountByUsernameAndPassword, unit AccountMapper.xml): No database connection is configured, so the catalog cannot say which entity of the conversion the table '{{schema}}.SIGNON' is; the source states no mapping for it, and a parameter compared with one of its columns cannot be typed (decision 105).",
    "Fallback (query getAccountByUsernameAndPassword, unit AccountMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.ACCOUNT', for which the output declares none: the target did not generate the entity 'Account' the table '{{schema}}.ACCOUNT' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query getAccountByUsernameAndPassword, unit AccountMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.SIGNON', for which the output declares none: no entity of the conversion maps the table '{{schema}}.SIGNON', so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query getAccountByUsernameAndPassword, unit AccountMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.PROFILE', for which the output declares none: no entity of the conversion maps the table '{{schema}}.PROFILE', so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query getAccountByUsernameAndPassword, unit AccountMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.BANNERDATA', for which the output declares none: no entity of the conversion maps the table '{{schema}}.BANNERDATA', so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Incompleteness (query getAccountByUsernameAndPassword, unit AccountMapper.xml, artifact JavaQuery): EclipseLink hands a value of a fixed-width column (CHAR, NCHAR) over without the trailing spaces SQL pads it with, and neither the source nor a catalog states the database type of 'ACCOUNT.email', 'ACCOUNT.firstName', 'ACCOUNT.lastName', 'ACCOUNT.status', 'ACCOUNT.ADDR1', 'ACCOUNT.ADDR2', 'ACCOUNT.city', 'ACCOUNT.state', 'ACCOUNT.zip', 'ACCOUNT.country', 'ACCOUNT.phone'; if such a column is fixed-width, its value comes back trimmed. A conversion with a database connection writes the projection so that the padding stays (decision 169).",
    "Loss (query getCategory, unit CategoryMapper.xml, artifact XML): The statement states resultType=\"Category\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Fallback (query getCategory, unit CategoryMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.CATEGORY', for which the output declares none: the target did not generate the entity 'Category' the table '{{schema}}.CATEGORY' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Incompleteness (query getCategory, unit CategoryMapper.xml, artifact JavaQuery): EclipseLink hands a value of a fixed-width column (CHAR, NCHAR) over without the trailing spaces SQL pads it with, and neither the source nor a catalog states the database type of 'CATEGORY.CATID', 'CATEGORY.name', 'CATEGORY.DESCN'; if such a column is fixed-width, its value comes back trimmed. A conversion with a database connection writes the projection so that the padding stays (decision 169).",
    "Loss (query getCategoryList, unit CategoryMapper.xml, artifact XML): The statement states resultType=\"Category\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Fallback (query getCategoryList, unit CategoryMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.CATEGORY', for which the output declares none: the target did not generate the entity 'Category' the table '{{schema}}.CATEGORY' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Incompleteness (query getCategoryList, unit CategoryMapper.xml, artifact JavaQuery): EclipseLink hands a value of a fixed-width column (CHAR, NCHAR) over without the trailing spaces SQL pads it with, and neither the source nor a catalog states the database type of 'CATEGORY.CATID', 'CATEGORY.name', 'CATEGORY.DESCN'; if such a column is fixed-width, its value comes back trimmed. A conversion with a database connection writes the projection so that the padding stays (decision 169).",
    "Loss (query getItemListByProduct, unit ItemMapper.xml, artifact XML): The statement states resultType=\"Item\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Loss (query getItemListByProduct, unit ItemMapper.xml, artifact XML): The alias \"product.productId\" tells MyBatis to map the column into the nested property 'product.productId' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Loss (query getItemListByProduct, unit ItemMapper.xml, artifact XML): The alias \"product.name\" tells MyBatis to map the column into the nested property 'product.name' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Loss (query getItemListByProduct, unit ItemMapper.xml, artifact XML): The alias \"product.description\" tells MyBatis to map the column into the nested property 'product.description' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Loss (query getItemListByProduct, unit ItemMapper.xml, artifact XML): The alias \"product.categoryId\" tells MyBatis to map the column into the nested property 'product.categoryId' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Fallback (query getItemListByProduct, unit ItemMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.ITEM', for which the output declares none: the target did not generate the entity 'Item' the table '{{schema}}.ITEM' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query getItemListByProduct, unit ItemMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.PRODUCT', for which the output declares none: the target did not generate the entity 'Product' the table '{{schema}}.PRODUCT' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Incompleteness (query getItemListByProduct, unit ItemMapper.xml, artifact JavaQuery): EclipseLink hands a value of a fixed-width column (CHAR, NCHAR) over without the trailing spaces SQL pads it with, and neither the source nor a catalog states the database type of 'I.itemId', 'P.name', 'P.DESCN', 'P.CATEGORY', 'I.status'; if such a column is fixed-width, its value comes back trimmed. A conversion with a database connection writes the projection so that the padding stays (decision 169).",
    "Loss (query getItem, unit ItemMapper.xml, artifact XML): The statement states resultType=\"Item\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Loss (query getItem, unit ItemMapper.xml, artifact XML): The alias \"product.productId\" tells MyBatis to map the column into the nested property 'product.productId' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Loss (query getItem, unit ItemMapper.xml, artifact XML): The alias \"product.name\" tells MyBatis to map the column into the nested property 'product.name' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Loss (query getItem, unit ItemMapper.xml, artifact XML): The alias \"product.description\" tells MyBatis to map the column into the nested property 'product.description' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Loss (query getItem, unit ItemMapper.xml, artifact XML): The alias \"product.categoryId\" tells MyBatis to map the column into the nested property 'product.categoryId' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Fallback (query getItem, unit ItemMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.ITEM', for which the output declares none: the target did not generate the entity 'Item' the table '{{schema}}.ITEM' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query getItem, unit ItemMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.INVENTORY', for which the output declares none: no entity of the conversion maps the table '{{schema}}.INVENTORY', so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query getItem, unit ItemMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.PRODUCT', for which the output declares none: the target did not generate the entity 'Product' the table '{{schema}}.PRODUCT' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Incompleteness (query getItem, unit ItemMapper.xml, artifact JavaQuery): EclipseLink hands a value of a fixed-width column (CHAR, NCHAR) over without the trailing spaces SQL pads it with, and neither the source nor a catalog states the database type of 'I.itemId', 'P.DESCN', 'P.CATEGORY'; if such a column is fixed-width, its value comes back trimmed. A conversion with a database connection writes the projection so that the padding stays (decision 169).",
    "Loss (query getInventoryQuantity, unit ItemMapper.xml, artifact XML): The statement states resultType=\"int\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Fallback (query getInventoryQuantity, unit ItemMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.INVENTORY', for which the output declares none: no entity of the conversion maps the table '{{schema}}.INVENTORY', so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Loss (query getLineItemsByOrderId, unit LineItemMapper.xml, artifact XML): The statement states resultType=\"LineItem\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Fallback (query getLineItemsByOrderId, unit LineItemMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.LINEITEM', for which the output declares none: the target did not generate the entity 'LineItem' the table '{{schema}}.LINEITEM' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Incompleteness (query getLineItemsByOrderId, unit LineItemMapper.xml, artifact JavaQuery): EclipseLink hands a value of a fixed-width column (CHAR, NCHAR) over without the trailing spaces SQL pads it with, and neither the source nor a catalog states the database type of 'LINEITEM.itemId'; if such a column is fixed-width, its value comes back trimmed. A conversion with a database connection writes the projection so that the padding stays (decision 169).",
    "Loss (query getOrder, unit OrderMapper.xml, artifact XML): The statement states resultType=\"Order\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Incompleteness (query getOrder, unit OrderMapper.xml): No database connection is configured, so the catalog cannot say which entity of the conversion the table '{{schema}}.ORDERS' is; the source states no mapping for it, and a parameter compared with one of its columns cannot be typed (decision 105).",
    "Fallback (query getOrder, unit OrderMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.ORDERS', for which the output declares none: the target did not generate the entity 'Order' the table '{{schema}}.ORDERS' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query getOrder, unit OrderMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.ORDERSTATUS', for which the output declares none: no entity of the conversion maps the table '{{schema}}.ORDERSTATUS', so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Loss (query getOrdersByUsername, unit OrderMapper.xml, artifact XML): The statement states resultType=\"Order\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Fallback (query getOrdersByUsername, unit OrderMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.ORDERS', for which the output declares none: the target did not generate the entity 'Order' the table '{{schema}}.ORDERS' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query getOrdersByUsername, unit OrderMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.ORDERSTATUS', for which the output declares none: no entity of the conversion maps the table '{{schema}}.ORDERSTATUS', so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Loss (query getProduct, unit ProductMapper.xml, artifact XML): The statement states resultType=\"Product\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Fallback (query getProduct, unit ProductMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.PRODUCT', for which the output declares none: the target did not generate the entity 'Product' the table '{{schema}}.PRODUCT' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Incompleteness (query getProduct, unit ProductMapper.xml, artifact JavaQuery): EclipseLink hands a value of a fixed-width column (CHAR, NCHAR) over without the trailing spaces SQL pads it with, and neither the source nor a catalog states the database type of 'PRODUCT.productId', 'PRODUCT.name', 'PRODUCT.DESCN', 'PRODUCT.CATEGORY'; if such a column is fixed-width, its value comes back trimmed. A conversion with a database connection writes the projection so that the padding stays (decision 169).",
    "Loss (query getProductListByCategory, unit ProductMapper.xml, artifact XML): The statement states resultType=\"Product\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Fallback (query getProductListByCategory, unit ProductMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.PRODUCT', for which the output declares none: the target did not generate the entity 'Product' the table '{{schema}}.PRODUCT' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Incompleteness (query getProductListByCategory, unit ProductMapper.xml, artifact JavaQuery): EclipseLink hands a value of a fixed-width column (CHAR, NCHAR) over without the trailing spaces SQL pads it with, and neither the source nor a catalog states the database type of 'PRODUCT.productId', 'PRODUCT.name', 'PRODUCT.DESCN', 'PRODUCT.CATEGORY'; if such a column is fixed-width, its value comes back trimmed. A conversion with a database connection writes the projection so that the padding stays (decision 169).",
    "Loss (query searchProductList, unit ProductMapper.xml, artifact XML): The statement states resultType=\"Product\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Fallback (query searchProductList, unit ProductMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.PRODUCT', for which the output declares none: the target did not generate the entity 'Product' the table '{{schema}}.PRODUCT' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Incompleteness (query searchProductList, unit ProductMapper.xml, artifact JavaQuery): EclipseLink hands a value of a fixed-width column (CHAR, NCHAR) over without the trailing spaces SQL pads it with, and neither the source nor a catalog states the database type of 'PRODUCT.productId', 'PRODUCT.name', 'PRODUCT.DESCN', 'PRODUCT.CATEGORY'; if such a column is fixed-width, its value comes back trimmed. A conversion with a database connection writes the projection so that the padding stays (decision 169).",
    "Loss (query getSequence, unit SequenceMapper.xml, artifact XML): The statement states resultType=\"Sequence\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Fallback (query getSequence, unit SequenceMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.SEQUENCE', for which the output declares none: the target did not generate the entity 'Sequence' the table '{{schema}}.SEQUENCE' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Incompleteness (query getSequence, unit SequenceMapper.xml, artifact JavaQuery): EclipseLink hands a value of a fixed-width column (CHAR, NCHAR) over without the trailing spaces SQL pads it with, and neither the source nor a catalog states the database type of 'SEQUENCE.name'; if such a column is fixed-width, its value comes back trimmed. A conversion with a database connection writes the projection so that the padding stays (decision 169)."
  ]
}
```
