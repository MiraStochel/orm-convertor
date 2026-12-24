FILE: Category.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "category", schema = "{{schema}}")
public class Category {

    @Id
    @Column(name = "CATID", length = 10)
    private String categoryId;

    @Column(name = "name", length = 80, nullable = true)
    private String name;

    @Column(name = "DESCN", length = 255, nullable = true)
    private String description;

    public String getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(String value) {
        this.categoryId = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        this.name = value;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String value) {
        this.description = value;
    }
}
```

FILE: Item.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "item", schema = "{{schema}}")
public class Item {

    @Id
    @Column(name = "itemid", length = 10)
    private String itemId;

    @Column(name = "listprice", precision = 10, scale = 2, nullable = true)
    private BigDecimal listPrice;

    @Column(name = "unitcost", precision = 10, scale = 2, nullable = true)
    private BigDecimal unitCost;

    @Column(name = "supplierId")
    private int supplierId;

    @Column(name = "status", length = 2, nullable = true)
    private String status;

    @Column(name = "attribute1")
    private String attribute1;

    @Column(name = "attribute2")
    private String attribute2;

    @Column(name = "attribute3")
    private String attribute3;

    @Column(name = "attribute4")
    private String attribute4;

    @Column(name = "attribute5")
    private String attribute5;

    @Column(name = "quantity")
    private int quantity;

    @ManyToOne
    @JoinColumn(name = "productid", referencedColumnName = "productid")
    private Product product;

    public String getItemId() {
        return itemId;
    }

    public void setItemId(String value) {
        this.itemId = value;
    }

    public BigDecimal getListPrice() {
        return listPrice;
    }

    public void setListPrice(BigDecimal value) {
        this.listPrice = value;
    }

    public BigDecimal getUnitCost() {
        return unitCost;
    }

    public void setUnitCost(BigDecimal value) {
        this.unitCost = value;
    }

    public int getSupplierId() {
        return supplierId;
    }

    public void setSupplierId(int value) {
        this.supplierId = value;
    }

    public String getStatus() {
        return status;
    }

    public void setStatus(String value) {
        this.status = value;
    }

    public String getAttribute1() {
        return attribute1;
    }

    public void setAttribute1(String value) {
        this.attribute1 = value;
    }

    public String getAttribute2() {
        return attribute2;
    }

    public void setAttribute2(String value) {
        this.attribute2 = value;
    }

    public String getAttribute3() {
        return attribute3;
    }

    public void setAttribute3(String value) {
        this.attribute3 = value;
    }

    public String getAttribute4() {
        return attribute4;
    }

    public void setAttribute4(String value) {
        this.attribute4 = value;
    }

    public String getAttribute5() {
        return attribute5;
    }

    public void setAttribute5(String value) {
        this.attribute5 = value;
    }

    public int getQuantity() {
        return quantity;
    }

    public void setQuantity(int value) {
        this.quantity = value;
    }

    public Product getProduct() {
        return product;
    }

    public void setProduct(Product value) {
        this.product = value;
    }
}
```

FILE: LineItem.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Objects;

@Entity
@Table(name = "lineitem", schema = "{{schema}}")
@IdClass(LineItem.LineItemId.class)
public class LineItem {

    @Id
    @Column(name = "orderid")
    private Integer orderId;

    @Id
    @Column(name = "LINENUM")
    private Integer lineNumber;

    @Column(name = "quantity", nullable = false)
    private int quantity;

    @Column(name = "itemid", length = 10, nullable = false)
    private String itemId;

    @Column(name = "unitprice", precision = 10, scale = 2, nullable = false)
    private BigDecimal unitPrice;

    @Transient
    private Item item;

    @Column(name = "total")
    private BigDecimal total;

    public static class LineItemId implements Serializable {
        private Integer orderId;
        private Integer lineNumber;

        public LineItemId() {
        }

        public LineItemId(Integer orderId, Integer lineNumber) {
            this.orderId = orderId;
            this.lineNumber = lineNumber;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof LineItemId other
                && Objects.equals(orderId, other.orderId)
                && Objects.equals(lineNumber, other.lineNumber);
        }

        @Override
        public int hashCode() {
            return Objects.hash(orderId, lineNumber);
        }
    }

    public Integer getOrderId() {
        return orderId;
    }

    public void setOrderId(Integer value) {
        this.orderId = value;
    }

    public Integer getLineNumber() {
        return lineNumber;
    }

    public void setLineNumber(Integer value) {
        this.lineNumber = value;
    }

    public int getQuantity() {
        return quantity;
    }

    public void setQuantity(int value) {
        this.quantity = value;
    }

    public String getItemId() {
        return itemId;
    }

    public void setItemId(String value) {
        this.itemId = value;
    }

    public BigDecimal getUnitPrice() {
        return unitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        this.unitPrice = value;
    }

    public Item getItem() {
        return item;
    }

    public void setItem(Item value) {
        this.item = value;
    }

    public BigDecimal getTotal() {
        return total;
    }
}
```

FILE: Order.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "orders", schema = "{{schema}}")
public class Order {

    @Id
    @Column(name = "orderid")
    private Integer orderId;

    @Column(name = "username")
    private String username;

    @Column(name = "orderdate", nullable = false)
    private LocalDateTime orderDate;

    @Column(name = "shipAddress1")
    private String shipAddress1;

    @Column(name = "shipAddress2")
    private String shipAddress2;

    @Column(name = "shipcity", length = 80, nullable = false)
    private String shipCity;

    @Column(name = "shipstate", length = 80, nullable = false)
    private String shipState;

    @Column(name = "shipzip", length = 20, nullable = false)
    private String shipZip;

    @Column(name = "shipcountry", length = 20, nullable = false)
    private String shipCountry;

    @Column(name = "billAddress1")
    private String billAddress1;

    @Column(name = "billAddress2")
    private String billAddress2;

    @Column(name = "billcity", length = 80, nullable = false)
    private String billCity;

    @Column(name = "billstate", length = 80, nullable = false)
    private String billState;

    @Column(name = "billzip", length = 20, nullable = false)
    private String billZip;

    @Column(name = "billcountry", length = 20, nullable = false)
    private String billCountry;

    @Column(name = "courier", length = 80, nullable = false)
    private String courier;

    @Column(name = "totalprice", precision = 10, scale = 2, nullable = false)
    private BigDecimal totalPrice;

    @Column(name = "billtofirstname", length = 80, nullable = false)
    private String billToFirstName;

    @Column(name = "billtolastname", length = 80, nullable = false)
    private String billToLastName;

    @Column(name = "shiptofirstname", length = 80, nullable = false)
    private String shipToFirstName;

    @Column(name = "shiptolastname", length = 80, nullable = false)
    private String shipToLastName;

    @Column(name = "creditcard", length = 80, nullable = false)
    private String creditCard;

    @Column(name = "expiryDate")
    private String expiryDate;

    @Column(name = "cardtype", length = 80, nullable = false)
    private String cardType;

    @Column(name = "locale", length = 80, nullable = false)
    private String locale;

    @Column(name = "status")
    private String status;

    @Transient
    private List<LineItem> lineItems = new ArrayList<>();

    public Integer getOrderId() {
        return orderId;
    }

    public void setOrderId(Integer value) {
        this.orderId = value;
    }

    public String getUsername() {
        return username;
    }

    public void setUsername(String value) {
        this.username = value;
    }

    public LocalDateTime getOrderDate() {
        return orderDate;
    }

    public void setOrderDate(LocalDateTime value) {
        this.orderDate = value;
    }

    public String getShipAddress1() {
        return shipAddress1;
    }

    public void setShipAddress1(String value) {
        this.shipAddress1 = value;
    }

    public String getShipAddress2() {
        return shipAddress2;
    }

    public void setShipAddress2(String value) {
        this.shipAddress2 = value;
    }

    public String getShipCity() {
        return shipCity;
    }

    public void setShipCity(String value) {
        this.shipCity = value;
    }

    public String getShipState() {
        return shipState;
    }

    public void setShipState(String value) {
        this.shipState = value;
    }

    public String getShipZip() {
        return shipZip;
    }

    public void setShipZip(String value) {
        this.shipZip = value;
    }

    public String getShipCountry() {
        return shipCountry;
    }

    public void setShipCountry(String value) {
        this.shipCountry = value;
    }

    public String getBillAddress1() {
        return billAddress1;
    }

    public void setBillAddress1(String value) {
        this.billAddress1 = value;
    }

    public String getBillAddress2() {
        return billAddress2;
    }

    public void setBillAddress2(String value) {
        this.billAddress2 = value;
    }

    public String getBillCity() {
        return billCity;
    }

    public void setBillCity(String value) {
        this.billCity = value;
    }

    public String getBillState() {
        return billState;
    }

    public void setBillState(String value) {
        this.billState = value;
    }

    public String getBillZip() {
        return billZip;
    }

    public void setBillZip(String value) {
        this.billZip = value;
    }

    public String getBillCountry() {
        return billCountry;
    }

    public void setBillCountry(String value) {
        this.billCountry = value;
    }

    public String getCourier() {
        return courier;
    }

    public void setCourier(String value) {
        this.courier = value;
    }

    public BigDecimal getTotalPrice() {
        return totalPrice;
    }

    public void setTotalPrice(BigDecimal value) {
        this.totalPrice = value;
    }

    public String getBillToFirstName() {
        return billToFirstName;
    }

    public void setBillToFirstName(String value) {
        this.billToFirstName = value;
    }

    public String getBillToLastName() {
        return billToLastName;
    }

    public void setBillToLastName(String value) {
        this.billToLastName = value;
    }

    public String getShipToFirstName() {
        return shipToFirstName;
    }

    public void setShipToFirstName(String value) {
        this.shipToFirstName = value;
    }

    public String getShipToLastName() {
        return shipToLastName;
    }

    public void setShipToLastName(String value) {
        this.shipToLastName = value;
    }

    public String getCreditCard() {
        return creditCard;
    }

    public void setCreditCard(String value) {
        this.creditCard = value;
    }

    public String getExpiryDate() {
        return expiryDate;
    }

    public void setExpiryDate(String value) {
        this.expiryDate = value;
    }

    public String getCardType() {
        return cardType;
    }

    public void setCardType(String value) {
        this.cardType = value;
    }

    public String getLocale() {
        return locale;
    }

    public void setLocale(String value) {
        this.locale = value;
    }

    public String getStatus() {
        return status;
    }

    public void setStatus(String value) {
        this.status = value;
    }

    public List<LineItem> getLineItems() {
        return lineItems;
    }

    public void setLineItems(List<LineItem> value) {
        this.lineItems = value;
    }
}
```

FILE: Product.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "product", schema = "{{schema}}")
public class Product {

    @Id
    @Column(name = "productid", length = 10)
    private String productId;

    @Column(name = "CATEGORY", length = 10, nullable = false)
    private String categoryId;

    @Column(name = "name", length = 80, nullable = true)
    private String name;

    @Column(name = "DESCN", length = 255, nullable = true)
    private String description;

    public String getProductId() {
        return productId;
    }

    public void setProductId(String value) {
        this.productId = value;
    }

    public String getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(String value) {
        this.categoryId = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        this.name = value;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String value) {
        this.description = value;
    }
}
```

FILE: Sequence.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "sequence", schema = "{{schema}}")
public class Sequence {

    @Id
    @Column(name = "name", length = 30)
    private String name;

    @Column(name = "nextid", nullable = false)
    private int nextId;

    public String getName() {
        return name;
    }

    public void setName(String value) {
        this.name = value;
    }

    public int getNextId() {
        return nextId;
    }

    public void setNextId(int value) {
        this.nextId = value;
    }
}
```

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
    return em.createQuery("""
        select CATEGORY.categoryId as categoryId, CATEGORY.name, CATEGORY.description as description
        from Category CATEGORY
        where CATEGORY.categoryId = :categoryId
        """)
        .setParameter("categoryId", categoryId);
}
}
```

FILE: JpqlQuery.jpql | JpqlQuery
```jpql
select CATEGORY.categoryId as categoryId, CATEGORY.name, CATEGORY.description as description
from Category CATEGORY
where CATEGORY.categoryId = :categoryId
```

FILE: GetCategoryListQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetCategoryListQuery {
public static Query getCategoryList(EntityManager em) {
    return em.createQuery("""
        select CATEGORY.categoryId as categoryId, CATEGORY.name, CATEGORY.description as description
        from Category CATEGORY
        """);
}
}
```

FILE: JpqlQuery2.jpql | JpqlQuery
```jpql
select CATEGORY.categoryId as categoryId, CATEGORY.name, CATEGORY.description as description
from Category CATEGORY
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

FILE: SqlQuery3.sql | SqlQuery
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
        SELECT I.ITEMID, I.LISTPRICE, I.UNITCOST, SUPPLIER AS supplierId, I.PRODUCTID AS [product.productId], P.NAME AS [product.name], P.DESCN AS [product.description], P.CATEGORY AS [product.categoryId], I.STATUS, ATTR1 AS attribute1, ATTR2 AS attribute2, ATTR3 AS attribute3, ATTR4 AS attribute4, ATTR5 AS attribute5, QTY AS quantity
        FROM {{schema}}.ITEM AS I
        INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID
        INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
        WHERE I.ITEMID = ?1
        """)
        .setParameter(1, itemId);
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

FILE: SqlQuery5.sql | SqlQuery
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
    return em.createQuery("""
        select LINEITEM.orderId, LINEITEM.lineNumber as lineNumber, LINEITEM.itemId, LINEITEM.quantity, LINEITEM.unitPrice
        from LineItem LINEITEM
        where LINEITEM.orderId = :orderId
        """)
        .setParameter("orderId", orderId);
}
}
```

FILE: JpqlQuery3.jpql | JpqlQuery
```jpql
select LINEITEM.orderId, LINEITEM.lineNumber as lineNumber, LINEITEM.itemId, LINEITEM.quantity, LINEITEM.unitPrice
from LineItem LINEITEM
where LINEITEM.orderId = :orderId
```

FILE: GetOrderQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetOrderQuery {
public static Query getOrder(EntityManager em, int orderId) {
    return em.createNativeQuery("""
        SELECT BILLADDR1 AS billAddress1, BILLADDR2 AS billAddress2, ORDERS.BILLCITY, ORDERS.BILLCOUNTRY, ORDERS.BILLSTATE, ORDERS.BILLTOFIRSTNAME, ORDERS.BILLTOLASTNAME, ORDERS.BILLZIP, SHIPADDR1 AS shipAddress1, SHIPADDR2 AS shipAddress2, ORDERS.SHIPCITY, ORDERS.SHIPCOUNTRY, ORDERS.SHIPSTATE, ORDERS.SHIPTOFIRSTNAME, ORDERS.SHIPTOLASTNAME, ORDERS.SHIPZIP, ORDERS.CARDTYPE, ORDERS.COURIER, ORDERS.CREDITCARD, EXPRDATE AS expiryDate, ORDERS.LOCALE, ORDERS.ORDERDATE, ORDERS.ORDERID, ORDERS.TOTALPRICE, USERID AS username, STATUS
        FROM {{schema}}.ORDERS AS ORDERS
        INNER JOIN {{schema}}.ORDERSTATUS ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
        WHERE ORDERS.ORDERID = ?1
        """)
        .setParameter(1, orderId);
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

FILE: GetOrdersByUsernameQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetOrdersByUsernameQuery {
public static Query getOrdersByUsername(EntityManager em, String username) {
    return em.createNativeQuery("""
        SELECT BILLADDR1 AS billAddress1, BILLADDR2 AS billAddress2, ORDERS.BILLCITY, ORDERS.BILLCOUNTRY, ORDERS.BILLSTATE, ORDERS.BILLTOFIRSTNAME, ORDERS.BILLTOLASTNAME, ORDERS.BILLZIP, SHIPADDR1 AS shipAddress1, SHIPADDR2 AS shipAddress2, ORDERS.SHIPCITY, ORDERS.SHIPCOUNTRY, ORDERS.SHIPSTATE, ORDERS.SHIPTOFIRSTNAME, ORDERS.SHIPTOLASTNAME, ORDERS.SHIPZIP, ORDERS.CARDTYPE, ORDERS.COURIER, ORDERS.CREDITCARD, EXPRDATE AS expiryDate, ORDERS.LOCALE, ORDERS.ORDERDATE, ORDERS.ORDERID, ORDERS.TOTALPRICE, USERID AS username, STATUS
        FROM {{schema}}.ORDERS AS ORDERS
        INNER JOIN {{schema}}.ORDERSTATUS ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
        WHERE ORDERS.USERID = ?1
        ORDER BY ORDERS.ORDERDATE ASC
        """)
        .setParameter(1, username);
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

FILE: GetProductQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetProductQuery {
public static Query getProduct(EntityManager em, String productId) {
    return em.createQuery("""
        select PRODUCT.productId, PRODUCT.name, PRODUCT.description as description, PRODUCT.categoryId as categoryId
        from Product PRODUCT
        where PRODUCT.productId = :productId
        """)
        .setParameter("productId", productId);
}
}
```

FILE: JpqlQuery4.jpql | JpqlQuery
```jpql
select PRODUCT.productId, PRODUCT.name, PRODUCT.description as description, PRODUCT.categoryId as categoryId
from Product PRODUCT
where PRODUCT.productId = :productId
```

FILE: GetProductListByCategoryQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetProductListByCategoryQuery {
public static Query getProductListByCategory(EntityManager em, String categoryId) {
    return em.createQuery("""
        select PRODUCT.productId, PRODUCT.name, PRODUCT.description as description, PRODUCT.categoryId as categoryId
        from Product PRODUCT
        where PRODUCT.categoryId = :categoryId
        """)
        .setParameter("categoryId", categoryId);
}
}
```

FILE: JpqlQuery5.jpql | JpqlQuery
```jpql
select PRODUCT.productId, PRODUCT.name, PRODUCT.description as description, PRODUCT.categoryId as categoryId
from Product PRODUCT
where PRODUCT.categoryId = :categoryId
```

FILE: SearchProductListQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class SearchProductListQuery {
public static Query searchProductList(EntityManager em, String keywords) {
    return em.createQuery("""
        select PRODUCT.productId, PRODUCT.name, PRODUCT.description as description, PRODUCT.categoryId as categoryId
        from Product PRODUCT
        where lower(PRODUCT.name) like :keywords
        """)
        .setParameter("keywords", keywords);
}
}
```

FILE: JpqlQuery6.jpql | JpqlQuery
```jpql
select PRODUCT.productId, PRODUCT.name, PRODUCT.description as description, PRODUCT.categoryId as categoryId
from Product PRODUCT
where lower(PRODUCT.name) like :keywords
```

FILE: GetSequenceQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetSequenceQuery {
public static Query getSequence(EntityManager em, String name) {
    return em.createQuery("""
        select SEQUENCE.name, SEQUENCE.nextId
        from Sequence SEQUENCE
        where SEQUENCE.name = :name
        """)
        .setParameter("name", name);
}
}
```

FILE: JpqlQuery7.jpql | JpqlQuery
```jpql
select SEQUENCE.name, SEQUENCE.nextId
from Sequence SEQUENCE
where SEQUENCE.name = :name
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
    "Convention (LineItem, artifact JavaEntity): The source recorded no key class, so the key class of the composite key is named 'LineItemId' by convention (decision 077).",
    "Incompleteness (LineItem.item, artifact JavaEntity): The reference to 'Item' has no relation behind it, so there is nothing to build its mapping from; a bare entity-typed field would claim a basic column named after the navigation, so the member is written @Transient and the mapping leaves it unmapped.",
    "Incompleteness (Order.lineItems, artifact JavaEntity): The collection has no relation behind it, so there is nothing to build its mapping from; a bare collection field would be read as a basic column holding the whole collection, so the member is written @Transient and the mapping leaves it unmapped.",
    "Loss (query getAccountByUsername, unit AccountMapper.xml, artifact XML): The statement states resultType=\"Account\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Fallback (query getAccountByUsername, unit AccountMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.ACCOUNT', for which the output declares none: the target did not generate the entity 'Account' the table '{{schema}}.ACCOUNT' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query getAccountByUsername, unit AccountMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.SIGNON', for which the output declares none: no entity of the conversion maps the table '{{schema}}.SIGNON', so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query getAccountByUsername, unit AccountMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.PROFILE', for which the output declares none: no entity of the conversion maps the table '{{schema}}.PROFILE', so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query getAccountByUsername, unit AccountMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.BANNERDATA', for which the output declares none: no entity of the conversion maps the table '{{schema}}.BANNERDATA', so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Loss (query getAccountByUsernameAndPassword, unit AccountMapper.xml, artifact XML): The statement states resultType=\"Account\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Incompleteness (query getAccountByUsernameAndPassword, unit AccountMapper.xml): No entity of the conversion is named so that the naming rule would put it in the table '{{schema}}.SIGNON', so the catalog was not asked about it; the source states no mapping for the table, and a parameter compared with one of its columns cannot be typed (decisions 050 and 105).",
    "Fallback (query getAccountByUsernameAndPassword, unit AccountMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.ACCOUNT', for which the output declares none: the target did not generate the entity 'Account' the table '{{schema}}.ACCOUNT' is mapped to: The target requires PrimaryKey and neither the source nor a catalog supplied it; the entity's artifacts are not generated, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query getAccountByUsernameAndPassword, unit AccountMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.SIGNON', for which the output declares none: no entity of the conversion maps the table '{{schema}}.SIGNON', so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query getAccountByUsernameAndPassword, unit AccountMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.PROFILE', for which the output declares none: no entity of the conversion maps the table '{{schema}}.PROFILE', so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query getAccountByUsernameAndPassword, unit AccountMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.BANNERDATA', for which the output declares none: no entity of the conversion maps the table '{{schema}}.BANNERDATA', so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Loss (query getCategory, unit CategoryMapper.xml, artifact XML): The statement states resultType=\"Category\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Loss (query getCategoryList, unit CategoryMapper.xml, artifact XML): The statement states resultType=\"Category\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Loss (query getItemListByProduct, unit ItemMapper.xml, artifact XML): The statement states resultType=\"Item\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Loss (query getItemListByProduct, unit ItemMapper.xml, artifact XML): The alias \"product.productId\" tells MyBatis to map the column into the nested property 'product.productId' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Loss (query getItemListByProduct, unit ItemMapper.xml, artifact XML): The alias \"product.name\" tells MyBatis to map the column into the nested property 'product.name' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Loss (query getItemListByProduct, unit ItemMapper.xml, artifact XML): The alias \"product.description\" tells MyBatis to map the column into the nested property 'product.description' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Loss (query getItemListByProduct, unit ItemMapper.xml, artifact XML): The alias \"product.categoryId\" tells MyBatis to map the column into the nested property 'product.categoryId' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Fallback (query getItemListByProduct, unit ItemMapper.xml, artifact JavaQuery): The column 'SUPPLIER' is written without its table in a query over 2 tables, and no mapping of the conversion says which of them holds it, so JavaQuery cannot name it as a member of its row; a catalog of the database supplies the mapping, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Loss (query getItem, unit ItemMapper.xml, artifact XML): The statement states resultType=\"Item\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Loss (query getItem, unit ItemMapper.xml, artifact XML): The alias \"product.productId\" tells MyBatis to map the column into the nested property 'product.productId' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Loss (query getItem, unit ItemMapper.xml, artifact XML): The alias \"product.name\" tells MyBatis to map the column into the nested property 'product.name' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Loss (query getItem, unit ItemMapper.xml, artifact XML): The alias \"product.description\" tells MyBatis to map the column into the nested property 'product.description' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Loss (query getItem, unit ItemMapper.xml, artifact XML): The alias \"product.categoryId\" tells MyBatis to map the column into the nested property 'product.categoryId' of the result; the query representation carries the name only, so the target reads a column of that name and nothing is nested.",
    "Fallback (query getItem, unit ItemMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.INVENTORY', for which the output declares none: no entity of the conversion maps the table '{{schema}}.INVENTORY', so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Loss (query getInventoryQuantity, unit ItemMapper.xml, artifact XML): The statement states resultType=\"int\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Fallback (query getInventoryQuantity, unit ItemMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.INVENTORY', for which the output declares none: no entity of the conversion maps the table '{{schema}}.INVENTORY', so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Loss (query getLineItemsByOrderId, unit LineItemMapper.xml, artifact XML): The statement states resultType=\"LineItem\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Loss (query getOrder, unit OrderMapper.xml, artifact XML): The statement states resultType=\"Order\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Fallback (query getOrder, unit OrderMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.ORDERSTATUS', for which the output declares none: no entity of the conversion maps the table '{{schema}}.ORDERSTATUS', so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Loss (query getOrdersByUsername, unit OrderMapper.xml, artifact XML): The statement states resultType=\"Order\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Fallback (query getOrdersByUsername, unit OrderMapper.xml, artifact JavaQuery): The query language of EclipseLink names entities, and the query reads the table '{{schema}}.ORDERSTATUS', for which the output declares none: no entity of the conversion maps the table '{{schema}}.ORDERSTATUS', so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Loss (query getProduct, unit ProductMapper.xml, artifact XML): The statement states resultType=\"Product\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Loss (query getProductListByCategory, unit ProductMapper.xml, artifact XML): The statement states resultType=\"Product\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Loss (query searchProductList, unit ProductMapper.xml, artifact XML): The statement states resultType=\"Product\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table.",
    "Loss (query getSequence, unit SequenceMapper.xml, artifact XML): The statement states resultType=\"Sequence\", which says how its result is mapped; the query representation does not carry it, so it was dropped and the result type is derived from the table."
  ]
}
```
