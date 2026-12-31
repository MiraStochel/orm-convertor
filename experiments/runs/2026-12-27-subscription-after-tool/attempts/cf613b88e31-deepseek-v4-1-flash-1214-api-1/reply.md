FILE: Account.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

@Entity
@Table(name = "account", schema = "{{schema}}")
public class Account {

    @Id
    @Column(name = "username", length = 25)
    private String username;

    @Transient
    private String password;

    @Column(name = "email", length = 80)
    private String email;

    @Column(name = "firstName", length = 80)
    private String firstName;

    @Column(name = "lastName", length = 80)
    private String lastName;

    @Column(name = "status", length = 2)
    private String status;

    @Column(name = "address1", length = 80)
    private String address1;

    @Column(name = "address2", length = 40)
    private String address2;

    @Column(name = "city", length = 80)
    private String city;

    @Column(name = "state", length = 80)
    private String state;

    @Column(name = "zip", length = 20)
    private String zip;

    @Column(name = "country", length = 20)
    private String country;

    @Column(name = "phone", length = 80)
    private String phone;

    @Column(name = "languagePreference", length = 80)
    private String languagePreference;

    @Column(name = "favouriteCategoryId", length = 30)
    private String favouriteCategoryId;

    @Column(name = "listOption")
    private boolean listOption;

    @Column(name = "bannerOption")
    private boolean bannerOption;

    @Column(name = "bannerName", length = 255)
    private String bannerName;

    public String getUsername() {
        return username;
    }

    public void setUsername(String value) {
        this.username = value;
    }

    public String getPassword() {
        return password;
    }

    public void setPassword(String value) {
        this.password = value;
    }

    public String getEmail() {
        return email;
    }

    public void setEmail(String value) {
        this.email = value;
    }

    public String getFirstName() {
        return firstName;
    }

    public void setFirstName(String value) {
        this.firstName = value;
    }

    public String getLastName() {
        return lastName;
    }

    public void setLastName(String value) {
        this.lastName = value;
    }

    public String getStatus() {
        return status;
    }

    public void setStatus(String value) {
        this.status = value;
    }

    public String getAddress1() {
        return address1;
    }

    public void setAddress1(String value) {
        this.address1 = value;
    }

    public String getAddress2() {
        return address2;
    }

    public void setAddress2(String value) {
        this.address2 = value;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String value) {
        this.city = value;
    }

    public String getState() {
        return state;
    }

    public void setState(String value) {
        this.state = value;
    }

    public String getZip() {
        return zip;
    }

    public void setZip(String value) {
        this.zip = value;
    }

    public String getCountry() {
        return country;
    }

    public void setCountry(String value) {
        this.country = value;
    }

    public String getPhone() {
        return phone;
    }

    public void setPhone(String value) {
        this.phone = value;
    }

    public String getLanguagePreference() {
        return languagePreference;
    }

    public void setLanguagePreference(String value) {
        this.languagePreference = value;
    }

    public String getFavouriteCategoryId() {
        return favouriteCategoryId;
    }

    public void setFavouriteCategoryId(String value) {
        this.favouriteCategoryId = value;
    }

    public boolean isListOption() {
        return listOption;
    }

    public void setListOption(boolean value) {
        this.listOption = value;
    }

    public boolean isBannerOption() {
        return bannerOption;
    }

    public void setBannerOption(boolean value) {
        this.bannerOption = value;
    }

    public String getBannerName() {
        return bannerName;
    }

    public void setBannerName(String value) {
        this.bannerName = value;
    }
}
```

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
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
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

    @Transient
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

    @Transient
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
import jakarta.persistence.TypedQuery;

public final class GetAccountByUsernameQuery {
    public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
        return em.createNativeQuery("""
            SELECT SIGNON.USERNAME AS username,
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
                   PROFILE.MYLISTOPT AS listOption,
                   PROFILE.BANNEROPT AS bannerOption,
                   BANNERDATA.BANNERNAME AS bannerName
            FROM {{schema}}.ACCOUNT AS ACCOUNT
            INNER JOIN {{schema}}.SIGNON AS SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
            INNER JOIN {{schema}}.PROFILE AS PROFILE ON PROFILE.USERID = ACCOUNT.USERID
            INNER JOIN {{schema}}.BANNERDATA AS BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
            WHERE ACCOUNT.USERID = ?1
            """, Account.class)
            .setParameter(1, username);
    }
}
```

FILE: GetAccountByUsernameAndPasswordQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAccountByUsernameAndPasswordQuery {
    public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username, String password) {
        return em.createNativeQuery("""
            SELECT SIGNON.USERNAME AS username,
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
                   PROFILE.MYLISTOPT AS listOption,
                   PROFILE.BANNEROPT AS bannerOption,
                   BANNERDATA.BANNERNAME AS bannerName
            FROM {{schema}}.ACCOUNT AS ACCOUNT
            INNER JOIN {{schema}}.SIGNON AS SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
            INNER JOIN {{schema}}.PROFILE AS PROFILE ON PROFILE.USERID = ACCOUNT.USERID
            INNER JOIN {{schema}}.BANNERDATA AS BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
            WHERE ACCOUNT.USERID = ?1
              AND SIGNON.PASSWORD = ?2
            """, Account.class)
            .setParameter(1, username)
            .setParameter(2, password);
    }
}
```

FILE: GetCategoryQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetCategoryQuery {
    public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
        return em.createQuery("""
            select c from Category c
            where c.categoryId = :categoryId
            """, Category.class)
            .setParameter("categoryId", categoryId);
    }
}
```

FILE: GetCategoryListQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetCategoryListQuery {
    public static TypedQuery<Category> getCategoryList(EntityManager em) {
        return em.createQuery("""
            select c from Category c
            """, Category.class);
    }
}
```

FILE: GetItemListByProductQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetItemListByProductQuery {
    public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
        return em.createNativeQuery("""
            SELECT I.ITEMID AS itemid,
                   I.LISTPRICE AS listprice,
                   I.UNITCOST AS unitcost,
                   I.SUPPLIER AS supplierId,
                   I.PRODUCTID AS [product.productId],
                   P.NAME AS [product.name],
                   P.DESCN AS [product.description],
                   P.CATEGORY AS [product.categoryId],
                   I.STATUS AS status,
                   I.ATTR1 AS attribute1,
                   I.ATTR2 AS attribute2,
                   I.ATTR3 AS attribute3,
                   I.ATTR4 AS attribute4,
                   I.ATTR5 AS attribute5,
                   0 AS quantity
            FROM {{schema}}.ITEM AS I
            INNER JOIN {{schema}}.PRODUCT AS P ON P.PRODUCTID = I.PRODUCTID
            WHERE I.PRODUCTID = ?1
            """, Item.class)
            .setParameter(1, productId);
    }
}
```

FILE: GetItemQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetItemQuery {
    public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
        return em.createNativeQuery("""
            SELECT I.ITEMID AS itemid,
                   I.LISTPRICE AS listprice,
                   I.UNITCOST AS unitcost,
                   I.SUPPLIER AS supplierId,
                   I.PRODUCTID AS [product.productId],
                   P.NAME AS [product.name],
                   P.DESCN AS [product.description],
                   P.CATEGORY AS [product.categoryId],
                   I.STATUS AS status,
                   I.ATTR1 AS attribute1,
                   I.ATTR2 AS attribute2,
                   I.ATTR3 AS attribute3,
                   I.ATTR4 AS attribute4,
                   I.ATTR5 AS attribute5,
                   V.QTY AS quantity
            FROM {{schema}}.ITEM AS I
            INNER JOIN {{schema}}.INVENTORY AS V ON I.ITEMID = V.ITEMID
            INNER JOIN {{schema}}.PRODUCT AS P ON P.PRODUCTID = I.PRODUCTID
            WHERE I.ITEMID = ?1
            """, Item.class)
            .setParameter(1, itemId);
    }
}
```

FILE: GetInventoryQuantityQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import org.hibernate.query.TupleTransformer;

public final class GetInventoryQuantityQuery {
    public static Query getInventoryQuantity(EntityManager em, String itemId) {
        Query query = em.createNativeQuery("""
            SELECT INVENTORY.QTY AS value
            FROM {{schema}}.INVENTORY AS INVENTORY
            WHERE INVENTORY.ITEMID = ?1
            """)
            .setParameter(1, itemId);
        query.unwrap(org.hibernate.query.Query.class)
            .setTupleTransformer((TupleTransformer<Object[]>) (tuple, aliases) -> tuple);
        return query;
    }
}
```

FILE: GetLineItemsByOrderIdQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetLineItemsByOrderIdQuery {
    public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
        return em.createQuery("""
            select l from LineItem l
            where l.orderId = :orderId
            """, LineItem.class)
            .setParameter("orderId", orderId);
    }
}
```

FILE: GetOrderQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetOrderQuery {
    public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
        return em.createNativeQuery("""
            SELECT ORDERS.BILLADDR1 AS billAddress1,
                   ORDERS.BILLADDR2 AS billAddress2,
                   ORDERS.BILLCITY AS billcity,
                   ORDERS.BILLCOUNTRY AS billcountry,
                   ORDERS.BILLSTATE AS billstate,
                   ORDERS.BILLTOFIRSTNAME AS billtofirstname,
                   ORDERS.BILLTOLASTNAME AS billtolastname,
                   ORDERS.BILLZIP AS billzip,
                   ORDERS.SHIPADDR1 AS shipAddress1,
                   ORDERS.SHIPADDR2 AS shipAddress2,
                   ORDERS.SHIPCITY AS shipcity,
                   ORDERS.SHIPCOUNTRY AS shipcountry,
                   ORDERS.SHIPSTATE AS shipstate,
                   ORDERS.SHIPTOFIRSTNAME AS shiptofirstname,
                   ORDERS.SHIPTOLASTNAME AS shiptolastname,
                   ORDERS.SHIPZIP AS shipzip,
                   ORDERS.CARDTYPE AS cardtype,
                   ORDERS.COURIER AS courier,
                   ORDERS.CREDITCARD AS creditcard,
                   ORDERS.EXPRDATE AS expiryDate,
                   ORDERS.LOCALE AS locale,
                   ORDERS.ORDERDATE AS orderdate,
                   ORDERS.ORDERID AS orderid,
                   ORDERS.TOTALPRICE AS totalprice,
                   ORDERS.USERID AS username,
                   ORDERSTATUS.STATUS AS status
            FROM {{schema}}.ORDERS AS ORDERS
            INNER JOIN {{schema}}.ORDERSTATUS AS ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
            WHERE ORDERS.ORDERID = ?1
            """, Order.class)
            .setParameter(1, orderId);
    }
}
```

FILE: GetOrdersByUsernameQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetOrdersByUsernameQuery {
    public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
        return em.createNativeQuery("""
            SELECT ORDERS.BILLADDR1 AS billAddress1,
                   ORDERS.BILLADDR2 AS billAddress2,
                   ORDERS.BILLCITY AS billcity,
                   ORDERS.BILLCOUNTRY AS billcountry,
                   ORDERS.BILLSTATE AS billstate,
                   ORDERS.BILLTOFIRSTNAME AS billtofirstname,
                   ORDERS.BILLTOLASTNAME AS billtolastname,
                   ORDERS.BILLZIP AS billzip,
                   ORDERS.SHIPADDR1 AS shipAddress1,
                   ORDERS.SHIPADDR2 AS shipAddress2,
                   ORDERS.SHIPCITY AS shipcity,
                   ORDERS.SHIPCOUNTRY AS shipcountry,
                   ORDERS.SHIPSTATE AS shipstate,
                   ORDERS.SHIPTOFIRSTNAME AS shiptofirstname,
                   ORDERS.SHIPTOLASTNAME AS shiptolastname,
                   ORDERS.SHIPZIP AS shipzip,
                   ORDERS.CARDTYPE AS cardtype,
                   ORDERS.COURIER AS courier,
                   ORDERS.CREDITCARD AS creditcard,
                   ORDERS.EXPRDATE AS expiryDate,
                   ORDERS.LOCALE AS locale,
                   ORDERS.ORDERDATE AS orderdate,
                   ORDERS.ORDERID AS orderid,
                   ORDERS.TOTALPRICE AS totalprice,
                   ORDERS.USERID AS username,
                   ORDERSTATUS.STATUS AS status
            FROM {{schema}}.ORDERS AS ORDERS
            INNER JOIN {{schema}}.ORDERSTATUS AS ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
            WHERE ORDERS.USERID = ?1
            ORDER BY ORDERS.ORDERDATE ASC
            """, Order.class)
            .setParameter(1, username);
    }
}
```

FILE: GetProductQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetProductQuery {
    public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
        return em.createQuery("""
            select p from Product p
            where p.productId = :productId
            """, Product.class)
            .setParameter("productId", productId);
    }
}
```

FILE: GetProductListByCategoryQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetProductListByCategoryQuery {
    public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
        return em.createQuery("""
            select p from Product p
            where p.categoryId = :categoryId
            """, Product.class)
            .setParameter("categoryId", categoryId);
    }
}
```

FILE: SearchProductListQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class SearchProductListQuery {
    public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
        return em.createQuery("""
            select p from Product p
            where lower(p.name) like :keywords
            """, Product.class)
            .setParameter("keywords", keywords);
    }
}
```

FILE: GetSequenceQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetSequenceQuery {
    public static TypedQuery<Sequence> getSequence(EntityManager em, String name) {
        return em.createQuery("""
            select s from Sequence s
            where s.name = :name
            """, Sequence.class)
            .setParameter("name", name);
    }
}
```

FILE: JpqlQuery.jpql | JpqlQuery
```jpql
select c from Category c
where c.categoryId = :categoryId
```

FILE: JpqlQuery2.jpql | JpqlQuery
```jpql
select c from Category c
```

FILE: JpqlQuery3.jpql | JpqlQuery
```jpql
select l from LineItem l
where l.orderId = :orderId
```

FILE: JpqlQuery4.jpql | JpqlQuery
```jpql
select p from Product p
where p.productId = :productId
```

FILE: JpqlQuery5.jpql | JpqlQuery
```jpql
select p from Product p
where p.categoryId = :categoryId
```

FILE: JpqlQuery6.jpql | JpqlQuery
```jpql
select p from Product p
where lower(p.name) like :keywords
```

FILE: JpqlQuery7.jpql | JpqlQuery
```jpql
select s from Sequence s
where s.name = :name
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT SIGNON.USERNAME AS username,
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
       PROFILE.MYLISTOPT AS listOption,
       PROFILE.BANNEROPT AS bannerOption,
       BANNERDATA.BANNERNAME AS bannerName
FROM {{schema}}.ACCOUNT AS ACCOUNT
INNER JOIN {{schema}}.SIGNON AS SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE AS PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA AS BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = @username
```

FILE: SqlQuery2.sql | SqlQuery
```sql
SELECT SIGNON.USERNAME AS username,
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
       PROFILE.MYLISTOPT AS listOption,
       PROFILE.BANNEROPT AS bannerOption,
       BANNERDATA.BANNERNAME AS bannerName
FROM {{schema}}.ACCOUNT AS ACCOUNT
INNER JOIN {{schema}}.SIGNON AS SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE AS PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA AS BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = @username
  AND SIGNON.PASSWORD = @password
```

FILE: SqlQuery3.sql | SqlQuery
```sql
SELECT I.ITEMID AS itemid,
       I.LISTPRICE AS listprice,
       I.UNITCOST AS unitcost,
       I.SUPPLIER AS supplierId,
       I.PRODUCTID AS [product.productId],
       P.NAME AS [product.name],
       P.DESCN AS [product.description],
       P.CATEGORY AS [product.categoryId],
       I.STATUS AS status,
       I.ATTR1 AS attribute1,
       I.ATTR2 AS attribute2,
       I.ATTR3 AS attribute3,
       I.ATTR4 AS attribute4,
       I.ATTR5 AS attribute5,
       0 AS quantity
FROM {{schema}}.ITEM AS I
INNER JOIN {{schema}}.PRODUCT AS P ON P.PRODUCTID = I.PRODUCTID
WHERE I.PRODUCTID = @productId
```

FILE: SqlQuery4.sql | SqlQuery
```sql
SELECT I.ITEMID AS itemid,
       I.LISTPRICE AS listprice,
       I.UNITCOST AS unitcost,
       I.SUPPLIER AS supplierId,
       I.PRODUCTID AS [product.productId],
       P.NAME AS [product.name],
       P.DESCN AS [product.description],
       P.CATEGORY AS [product.categoryId],
       I.STATUS AS status,
       I.ATTR1 AS attribute1,
       I.ATTR2 AS attribute2,
       I.ATTR3 AS attribute3,
       I.ATTR4 AS attribute4,
       I.ATTR5 AS attribute5,
       V.QTY AS quantity
FROM {{schema}}.ITEM AS I
INNER JOIN {{schema}}.INVENTORY AS V ON I.ITEMID = V.ITEMID
INNER JOIN {{schema}}.PRODUCT AS P ON P.PRODUCTID = I.PRODUCTID
WHERE I.ITEMID = @itemId
```

FILE: SqlQuery5.sql | SqlQuery
```sql
SELECT INVENTORY.QTY AS value
FROM {{schema}}.INVENTORY AS INVENTORY
WHERE INVENTORY.ITEMID = @itemId
```

FILE: SqlQuery6.sql | SqlQuery
```sql
SELECT ORDERS.BILLADDR1 AS billAddress1,
       ORDERS.BILLADDR2 AS billAddress2,
       ORDERS.BILLCITY AS billcity,
       ORDERS.BILLCOUNTRY AS billcountry,
       ORDERS.BILLSTATE AS billstate,
       ORDERS.BILLTOFIRSTNAME AS billtofirstname,
       ORDERS.BILLTOLASTNAME AS billtolastname,
       ORDERS.BILLZIP AS billzip,
       ORDERS.SHIPADDR1 AS shipAddress1,
       ORDERS.SHIPADDR2 AS shipAddress2,
       ORDERS.SHIPCITY AS shipcity,
       ORDERS.SHIPCOUNTRY AS shipcountry,
       ORDERS.SHIPSTATE AS shipstate,
       ORDERS.SHIPTOFIRSTNAME AS shiptofirstname,
       ORDERS.SHIPTOLASTNAME AS shiptolastname,
       ORDERS.SHIPZIP AS shipzip,
       ORDERS.CARDTYPE AS cardtype,
       ORDERS.COURIER AS courier,
       ORDERS.CREDITCARD AS creditcard,
       ORDERS.EXPRDATE AS expiryDate,
       ORDERS.LOCALE AS locale,
       ORDERS.ORDERDATE AS orderdate,
       ORDERS.ORDERID AS orderid,
       ORDERS.TOTALPRICE AS totalprice,
       ORDERS.USERID AS username,
       ORDERSTATUS.STATUS AS status
FROM {{schema}}.ORDERS AS ORDERS
INNER JOIN {{schema}}.ORDERSTATUS AS ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
WHERE ORDERS.ORDERID = @orderId
```

FILE: SqlQuery7.sql | SqlQuery
```sql
SELECT ORDERS.BILLADDR1 AS billAddress1,
       ORDERS.BILLADDR2 AS billAddress2,
       ORDERS.BILLCITY AS billcity,
       ORDERS.BILLCOUNTRY AS billcountry,
       ORDERS.BILLSTATE AS billstate,
       ORDERS.BILLTOFIRSTNAME AS billtofirstname,
       ORDERS.BILLTOLASTNAME AS billtolastname,
       ORDERS.BILLZIP AS billzip,
       ORDERS.SHIPADDR1 AS shipAddress1,
       ORDERS.SHIPADDR2 AS shipAddress2,
       ORDERS.SHIPCITY AS shipcity,
       ORDERS.SHIPCOUNTRY AS shipcountry,
       ORDERS.SHIPSTATE AS shipstate,
       ORDERS.SHIPTOFIRSTNAME AS shiptofirstname,
       ORDERS.SHIPTOLASTNAME AS shiptolastname,
       ORDERS.SHIPZIP AS shipzip,
       ORDERS.CARDTYPE AS cardtype,
       ORDERS.COURIER AS courier,
       ORDERS.CREDITCARD AS creditcard,
       ORDERS.EXPRDATE AS expiryDate,
       ORDERS.LOCALE AS locale,
       ORDERS.ORDERDATE AS orderdate,
       ORDERS.ORDERID AS orderid,
       ORDERS.TOTALPRICE AS totalprice,
       ORDERS.USERID AS username,
       ORDERSTATUS.STATUS AS status
FROM {{schema}}.ORDERS AS ORDERS
INNER JOIN {{schema}}.ORDERSTATUS AS ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
WHERE ORDERS.USERID = @username
ORDER BY ORDERS.ORDERDATE ASC
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Account is mapped with username as its identifier because the source query obtains username from SIGNON.USERNAME and equates it with ACCOUNT.USERID; password is transient because the source SELECT lists do not return it.",
    "The input supplies no domain classes or entity mappings for SIGNON, PROFILE, BANNERDATA, ORDERSTATUS or INVENTORY. Consequently getAccountByUsername, getAccountByUsernameAndPassword, getOrder, getOrdersByUsername, getItem, getItemListByProduct and getInventoryQuantity remain native SQL queries.",
    "Item.product is transient because the source queries' nested product columns are not read by the caller; the outer Item fields are mapped from explicit result aliases. getItemListByProduct supplies a constant 0 for quantity, matching the unselected primitive default of the source result.",
    "LineItem.total is transient because it is derived and is neither a column of LINEITEM nor returned by getLineItemsByOrderId.",
    "Whole-entity native queries specify their entity result class and alias every selected column to the corresponding mapped column name. The single-column projection getInventoryQuantity uses Hibernate's tuple transformer so each row is returned as an Object[] containing value.",
    "The JPQL query files retain the file names used by the given translation; their contents now select whole entities."
  ]
}
```