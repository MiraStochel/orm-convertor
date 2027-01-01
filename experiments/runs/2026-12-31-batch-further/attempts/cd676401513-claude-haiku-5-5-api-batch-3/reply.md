FILE: Account.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;

@Entity
@Immutable
@Subselect("""
        SELECT SIGNON.USERNAME AS username,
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
               CAST(CASE WHEN PROFILE.MYLISTOPT <> 0 THEN 1 ELSE 0 END AS BIT) AS listOption,
               CAST(CASE WHEN PROFILE.BANNEROPT <> 0 THEN 1 ELSE 0 END AS BIT) AS bannerOption,
               BANNERDATA.BANNERNAME AS bannerName
        FROM {{schema}}.ACCOUNT
        INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
        INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
        INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
        """)
public class Account {

    @Id
    @Column(name = "username", nullable = false)
    private String username;

    @Column(name = "password")
    private String password;

    @Column(name = "email")
    private String email;

    @Column(name = "firstName")
    private String firstName;

    @Column(name = "lastName")
    private String lastName;

    @Column(name = "status")
    private String status;

    @Column(name = "address1")
    private String address1;

    @Column(name = "address2")
    private String address2;

    @Column(name = "city")
    private String city;

    @Column(name = "state")
    private String state;

    @Column(name = "zip")
    private String zip;

    @Column(name = "country")
    private String country;

    @Column(name = "phone")
    private String phone;

    @Column(name = "favouriteCategoryId")
    private String favouriteCategoryId;

    @Column(name = "languagePreference")
    private String languagePreference;

    @Column(name = "listOption", nullable = false)
    private boolean listOption;

    @Column(name = "bannerOption", nullable = false)
    private boolean bannerOption;

    @Column(name = "bannerName")
    private String bannerName;

    public String getUsername() {
        return username;
    }

    public void setUsername(String username) {
        this.username = username;
    }

    public String getPassword() {
        return password;
    }

    public void setPassword(String password) {
        this.password = password;
    }

    public String getEmail() {
        return email;
    }

    public void setEmail(String email) {
        this.email = email;
    }

    public String getFirstName() {
        return firstName;
    }

    public void setFirstName(String firstName) {
        this.firstName = firstName;
    }

    public String getLastName() {
        return lastName;
    }

    public void setLastName(String lastName) {
        this.lastName = lastName;
    }

    public String getStatus() {
        return status;
    }

    public void setStatus(String status) {
        this.status = status;
    }

    public String getAddress1() {
        return address1;
    }

    public void setAddress1(String address1) {
        this.address1 = address1;
    }

    public String getAddress2() {
        return address2;
    }

    public void setAddress2(String address2) {
        this.address2 = address2;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String city) {
        this.city = city;
    }

    public String getState() {
        return state;
    }

    public void setState(String state) {
        this.state = state;
    }

    public String getZip() {
        return zip;
    }

    public void setZip(String zip) {
        this.zip = zip;
    }

    public String getCountry() {
        return country;
    }

    public void setCountry(String country) {
        this.country = country;
    }

    public String getPhone() {
        return phone;
    }

    public void setPhone(String phone) {
        this.phone = phone;
    }

    public String getFavouriteCategoryId() {
        return favouriteCategoryId;
    }

    public void setFavouriteCategoryId(String favouriteCategoryId) {
        this.favouriteCategoryId = favouriteCategoryId;
    }

    public String getLanguagePreference() {
        return languagePreference;
    }

    public void setLanguagePreference(String languagePreference) {
        this.languagePreference = languagePreference;
    }

    public boolean isListOption() {
        return listOption;
    }

    public void setListOption(boolean listOption) {
        this.listOption = listOption;
    }

    public boolean isBannerOption() {
        return bannerOption;
    }

    public void setBannerOption(boolean bannerOption) {
        this.bannerOption = bannerOption;
    }

    public String getBannerName() {
        return bannerName;
    }

    public void setBannerName(String bannerName) {
        this.bannerName = bannerName;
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
    @Column(name = "catid", length = 10, nullable = false)
    private String categoryId;

    @Column(name = "name", length = 80)
    private String name;

    @Column(name = "descn", length = 255)
    private String description;

    public String getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(String categoryId) {
        this.categoryId = categoryId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    @Override
    public String toString() {
        return getCategoryId();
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
    @Column(name = "productid", length = 10, nullable = false)
    private String productId;

    @Column(name = "category", length = 10, nullable = false)
    private String categoryId;

    @Column(name = "name", length = 80)
    private String name;

    @Column(name = "descn", length = 255)
    private String description;

    public String getProductId() {
        return productId;
    }

    public void setProductId(String productId) {
        this.productId = productId;
    }

    public String getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(String categoryId) {
        this.categoryId = categoryId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    @Override
    public String toString() {
        return getName();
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
import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;
import java.math.BigDecimal;

@Entity
@Immutable
@Subselect("""
        SELECT I.ITEMID AS itemId,
               I.PRODUCTID AS productId,
               I.LISTPRICE AS listPrice,
               I.UNITCOST AS unitCost,
               I.SUPPLIER AS supplierId,
               I.STATUS AS status,
               I.ATTR1 AS attribute1,
               I.ATTR2 AS attribute2,
               I.ATTR3 AS attribute3,
               I.ATTR4 AS attribute4,
               I.ATTR5 AS attribute5,
               V.QTY AS quantity
        FROM {{schema}}.ITEM I
        LEFT OUTER JOIN {{schema}}.INVENTORY V ON V.ITEMID = I.ITEMID
        """)
public class Item {

    @Id
    @Column(name = "itemId", length = 10, nullable = false)
    private String itemId;

    @ManyToOne
    @JoinColumn(name = "productId", nullable = false)
    private Product product;

    @Column(name = "listPrice", precision = 10, scale = 2)
    private BigDecimal listPrice;

    @Column(name = "unitCost", precision = 10, scale = 2)
    private BigDecimal unitCost;

    @Column(name = "supplierId")
    private Integer supplierId;

    @Column(name = "status", length = 2)
    private String status;

    @Column(name = "attribute1", length = 80)
    private String attribute1;

    @Column(name = "attribute2", length = 80)
    private String attribute2;

    @Column(name = "attribute3", length = 80)
    private String attribute3;

    @Column(name = "attribute4", length = 80)
    private String attribute4;

    @Column(name = "attribute5", length = 80)
    private String attribute5;

    @Column(name = "quantity")
    private Integer quantity;

    public String getItemId() {
        return itemId;
    }

    public void setItemId(String itemId) {
        this.itemId = itemId;
    }

    public Integer getQuantity() {
        return quantity;
    }

    public void setQuantity(Integer quantity) {
        this.quantity = quantity;
    }

    public Product getProduct() {
        return product;
    }

    public void setProduct(Product product) {
        this.product = product;
    }

    public Integer getSupplierId() {
        return supplierId;
    }

    public void setSupplierId(Integer supplierId) {
        this.supplierId = supplierId;
    }

    public BigDecimal getListPrice() {
        return listPrice;
    }

    public void setListPrice(BigDecimal listPrice) {
        this.listPrice = listPrice;
    }

    public BigDecimal getUnitCost() {
        return unitCost;
    }

    public void setUnitCost(BigDecimal unitCost) {
        this.unitCost = unitCost;
    }

    public String getStatus() {
        return status;
    }

    public void setStatus(String status) {
        this.status = status;
    }

    public String getAttribute1() {
        return attribute1;
    }

    public void setAttribute1(String attribute1) {
        this.attribute1 = attribute1;
    }

    public String getAttribute2() {
        return attribute2;
    }

    public void setAttribute2(String attribute2) {
        this.attribute2 = attribute2;
    }

    public String getAttribute3() {
        return attribute3;
    }

    public void setAttribute3(String attribute3) {
        this.attribute3 = attribute3;
    }

    public String getAttribute4() {
        return attribute4;
    }

    public void setAttribute4(String attribute4) {
        this.attribute4 = attribute4;
    }

    public String getAttribute5() {
        return attribute5;
    }

    public void setAttribute5(String attribute5) {
        this.attribute5 = attribute5;
    }

    @Override
    public String toString() {
        return "(" + getItemId() + "-" + getProduct().getProductId() + ")";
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
import java.util.Optional;

@Entity
@Table(name = "lineitem", schema = "{{schema}}")
@IdClass(LineItem.LineItemKey.class)
public class LineItem {

    @Id
    @Column(name = "orderid", nullable = false)
    private Integer orderId;

    @Id
    @Column(name = "linenum", nullable = false)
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

    public LineItem() {
    }

    public Integer getOrderId() {
        return orderId;
    }

    public void setOrderId(Integer orderId) {
        this.orderId = orderId;
    }

    public Integer getLineNumber() {
        return lineNumber;
    }

    public void setLineNumber(Integer lineNumber) {
        this.lineNumber = lineNumber;
    }

    public String getItemId() {
        return itemId;
    }

    public void setItemId(String itemId) {
        this.itemId = itemId;
    }

    public BigDecimal getUnitPrice() {
        return unitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        this.unitPrice = unitPrice;
    }

    public BigDecimal getTotal() {
        return total;
    }

    public Item getItem() {
        return item;
    }

    public void setItem(Item item) {
        this.item = item;
        calculateTotal();
    }

    public int getQuantity() {
        return quantity;
    }

    public void setQuantity(int quantity) {
        this.quantity = quantity;
        calculateTotal();
    }

    private void calculateTotal() {
        total = Optional.ofNullable(item).map(Item::getListPrice)
                .map(v -> v.multiply(new BigDecimal(quantity)))
                .orElse(null);
    }

    public static class LineItemKey implements Serializable {

        private Integer orderId;
        private Integer lineNumber;

        public LineItemKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof LineItemKey other
                    && Objects.equals(orderId, other.orderId)
                    && Objects.equals(lineNumber, other.lineNumber);
        }

        @Override
        public int hashCode() {
            return Objects.hash(orderId, lineNumber);
        }
    }
}
```

FILE: Order.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Transient;
import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;
import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;
import java.util.Objects;

@Entity
@Immutable
@IdClass(Order.OrderKey.class)
@Subselect("""
        SELECT ORDERS.BILLADDR1 AS billAddress1,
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
               ORDERS.ORDERID AS orderId,
               ORDERS.TOTALPRICE AS totalPrice,
               ORDERS.USERID AS username,
               ORDERSTATUS.STATUS AS status,
               ORDERSTATUS.LINENUM AS lineNum
        FROM {{schema}}.ORDERS
        INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
        """)
public class Order {

    @Id
    @Column(name = "orderId", nullable = false)
    private Integer orderId;

    @Id
    @Column(name = "lineNum", nullable = false)
    private Integer lineNum;

    @Column(name = "username")
    private String username;

    @Column(name = "orderDate")
    private LocalDateTime orderDate;

    @Column(name = "shipAddress1")
    private String shipAddress1;

    @Column(name = "shipAddress2")
    private String shipAddress2;

    @Column(name = "shipCity")
    private String shipCity;

    @Column(name = "shipState")
    private String shipState;

    @Column(name = "shipZip")
    private String shipZip;

    @Column(name = "shipCountry")
    private String shipCountry;

    @Column(name = "billAddress1")
    private String billAddress1;

    @Column(name = "billAddress2")
    private String billAddress2;

    @Column(name = "billCity")
    private String billCity;

    @Column(name = "billState")
    private String billState;

    @Column(name = "billZip")
    private String billZip;

    @Column(name = "billCountry")
    private String billCountry;

    @Column(name = "courier")
    private String courier;

    @Column(name = "totalPrice", precision = 10, scale = 2)
    private BigDecimal totalPrice;

    @Column(name = "billToFirstName")
    private String billToFirstName;

    @Column(name = "billToLastName")
    private String billToLastName;

    @Column(name = "shipToFirstName")
    private String shipToFirstName;

    @Column(name = "shipToLastName")
    private String shipToLastName;

    @Column(name = "creditCard")
    private String creditCard;

    @Column(name = "expiryDate")
    private String expiryDate;

    @Column(name = "cardType")
    private String cardType;

    @Column(name = "locale")
    private String locale;

    @Column(name = "status")
    private String status;

    @Transient
    private List<LineItem> lineItems = new ArrayList<>();

    @Transient
    private static final DateTimeFormatter ORDER_DATE_FORMATTER = DateTimeFormatter.ofPattern("yyyy/MM/dd HH:mm:ss");

    public Integer getOrderId() {
        return orderId;
    }

    public void setOrderId(Integer orderId) {
        this.orderId = orderId;
    }

    public Integer getLineNum() {
        return lineNum;
    }

    public void setLineNum(Integer lineNum) {
        this.lineNum = lineNum;
    }

    public String getUsername() {
        return username;
    }

    public void setUsername(String username) {
        this.username = username;
    }

    public LocalDateTime getOrderDate() {
        return orderDate;
    }

    public void setOrderDate(LocalDateTime orderDate) {
        this.orderDate = orderDate;
    }

    public String getShipAddress1() {
        return shipAddress1;
    }

    public void setShipAddress1(String shipAddress1) {
        this.shipAddress1 = shipAddress1;
    }

    public String getShipAddress2() {
        return shipAddress2;
    }

    public void setShipAddress2(String shipAddress2) {
        this.shipAddress2 = shipAddress2;
    }

    public String getShipCity() {
        return shipCity;
    }

    public void setShipCity(String shipCity) {
        this.shipCity = shipCity;
    }

    public String getShipState() {
        return shipState;
    }

    public void setShipState(String shipState) {
        this.shipState = shipState;
    }

    public String getShipZip() {
        return shipZip;
    }

    public void setShipZip(String shipZip) {
        this.shipZip = shipZip;
    }

    public String getShipCountry() {
        return shipCountry;
    }

    public void setShipCountry(String shipCountry) {
        this.shipCountry = shipCountry;
    }

    public String getBillAddress1() {
        return billAddress1;
    }

    public void setBillAddress1(String billAddress1) {
        this.billAddress1 = billAddress1;
    }

    public String getBillAddress2() {
        return billAddress2;
    }

    public void setBillAddress2(String billAddress2) {
        this.billAddress2 = billAddress2;
    }

    public String getBillCity() {
        return billCity;
    }

    public void setBillCity(String billCity) {
        this.billCity = billCity;
    }

    public String getBillState() {
        return billState;
    }

    public void setBillState(String billState) {
        this.billState = billState;
    }

    public String getBillZip() {
        return billZip;
    }

    public void setBillZip(String billZip) {
        this.billZip = billZip;
    }

    public String getBillCountry() {
        return billCountry;
    }

    public void setBillCountry(String billCountry) {
        this.billCountry = billCountry;
    }

    public String getCourier() {
        return courier;
    }

    public void setCourier(String courier) {
        this.courier = courier;
    }

    public BigDecimal getTotalPrice() {
        return totalPrice;
    }

    public void setTotalPrice(BigDecimal totalPrice) {
        this.totalPrice = totalPrice;
    }

    public String getBillToFirstName() {
        return billToFirstName;
    }

    public void setBillToFirstName(String billToFirstName) {
        this.billToFirstName = billToFirstName;
    }

    public String getBillToLastName() {
        return billToLastName;
    }

    public void setBillToLastName(String billToLastName) {
        this.billToLastName = billToLastName;
    }

    public String getShipToFirstName() {
        return shipToFirstName;
    }

    public void setShipToFirstName(String shipToFirstName) {
        this.shipToFirstName = shipToFirstName;
    }

    public String getShipToLastName() {
        return shipToLastName;
    }

    public void setShipToLastName(String shipToLastName) {
        this.shipToLastName = shipToLastName;
    }

    public String getCreditCard() {
        return creditCard;
    }

    public void setCreditCard(String creditCard) {
        this.creditCard = creditCard;
    }

    public String getExpiryDate() {
        return expiryDate;
    }

    public void setExpiryDate(String expiryDate) {
        this.expiryDate = expiryDate;
    }

    public String getCardType() {
        return cardType;
    }

    public void setCardType(String cardType) {
        this.cardType = cardType;
    }

    public String getLocale() {
        return locale;
    }

    public void setLocale(String locale) {
        this.locale = locale;
    }

    public String getStatus() {
        return status;
    }

    public void setStatus(String status) {
        this.status = status;
    }

    public List<LineItem> getLineItems() {
        return lineItems;
    }

    public void setLineItems(List<LineItem> lineItems) {
        this.lineItems = lineItems;
    }

    public void addLineItem(LineItem lineItem) {
        lineItems.add(lineItem);
    }

    public String getFormattedOrderDate() {
        return orderDate.format(ORDER_DATE_FORMATTER);
    }

    public static class OrderKey implements Serializable {

        private Integer orderId;
        private Integer lineNum;

        public OrderKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof OrderKey other
                    && Objects.equals(orderId, other.orderId)
                    && Objects.equals(lineNum, other.lineNum);
        }

        @Override
        public int hashCode() {
            return Objects.hash(orderId, lineNum);
        }
    }
}
```

FILE: Inventory.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "inventory", schema = "{{schema}}")
public class Inventory {

    @Id
    @Column(name = "itemid", length = 10, nullable = false)
    private String itemId;

    @Column(name = "qty", nullable = false)
    private int quantity;

    public String getItemId() {
        return itemId;
    }

    public void setItemId(String itemId) {
        this.itemId = itemId;
    }

    public int getQuantity() {
        return quantity;
    }

    public void setQuantity(int quantity) {
        this.quantity = quantity;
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
    @Column(name = "name", length = 30, nullable = false)
    private String name;

    @Column(name = "nextid", nullable = false)
    private int nextId;

    public Sequence() {
    }

    public Sequence(String name, int nextId) {
        this.name = name;
        this.nextId = nextId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public int getNextId() {
        return nextId;
    }

    public void setNextId(int nextId) {
        this.nextId = nextId;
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
        return em.createQuery(
                "select a from Account a where a.username = :username",
                Account.class)
            .setParameter("username", username);
    }
}
```

FILE: GetAccountByUsername.jpql | JpqlQuery
```jpql
select a from Account a where a.username = :username
```

FILE: GetAccountByUsernameAndPasswordQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAccountByUsernameAndPasswordQuery {

    public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username, String password) {
        return em.createQuery(
                "select a from Account a where a.username = :username and a.password = :password",
                Account.class)
            .setParameter("username", username)
            .setParameter("password", password);
    }
}
```

FILE: GetAccountByUsernameAndPassword.jpql | JpqlQuery
```jpql
select a from Account a where a.username = :username and a.password = :password
```

FILE: GetCategoryQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetCategoryQuery {

    public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
        return em.createQuery(
                "select c from Category c where c.categoryId = :categoryId",
                Category.class)
            .setParameter("categoryId", categoryId);
    }
}
```

FILE: GetCategory.jpql | JpqlQuery
```jpql
select c from Category c where c.categoryId = :categoryId
```

FILE: GetCategoryListQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetCategoryListQuery {

    public static TypedQuery<Category> getCategoryList(EntityManager em) {
        return em.createQuery(
                "select c from Category c",
                Category.class);
    }
}
```

FILE: GetCategoryList.jpql | JpqlQuery
```jpql
select c from Category c
```

FILE: GetItemListByProductQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetItemListByProductQuery {

    public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
        return em.createQuery(
                "select i from Item i where i.product.productId = :productId",
                Item.class)
            .setParameter("productId", productId);
    }
}
```

FILE: GetItemListByProduct.jpql | JpqlQuery
```jpql
select i from Item i where i.product.productId = :productId
```

FILE: GetItemQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetItemQuery {

    public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
        return em.createQuery(
                "select i from Item i where i.itemId = :itemId and i.quantity is not null",
                Item.class)
            .setParameter("itemId", itemId);
    }
}
```

FILE: GetItem.jpql | JpqlQuery
```jpql
select i from Item i where i.itemId = :itemId and i.quantity is not null
```

FILE: GetInventoryQuantityQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetInventoryQuantityQuery {

    public static Query getInventoryQuantity(EntityManager em, String itemId) {
        return em.createQuery(
                "select v.quantity from Inventory v where v.itemId = :itemId")
            .setParameter("itemId", itemId);
    }
}
```

FILE: GetInventoryQuantity.jpql | JpqlQuery
```jpql
select v.quantity from Inventory v where v.itemId = :itemId
```

FILE: GetLineItemsByOrderIdQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetLineItemsByOrderIdQuery {

    public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
        return em.createQuery(
                "select l from LineItem l where l.orderId = :orderId",
                LineItem.class)
            .setParameter("orderId", orderId);
    }
}
```

FILE: GetLineItemsByOrderId.jpql | JpqlQuery
```jpql
select l from LineItem l where l.orderId = :orderId
```

FILE: GetOrderQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetOrderQuery {

    public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
        return em.createQuery(
                "select o from Order o where o.orderId = :orderId",
                Order.class)
            .setParameter("orderId", orderId);
    }
}
```

FILE: GetOrder.jpql | JpqlQuery
```jpql
select o from Order o where o.orderId = :orderId
```

FILE: GetOrdersByUsernameQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetOrdersByUsernameQuery {

    public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
        return em.createQuery(
                "select o from Order o where o.username = :username order by o.orderDate",
                Order.class)
            .setParameter("username", username);
    }
}
```

FILE: GetOrdersByUsername.jpql | JpqlQuery
```jpql
select o from Order o where o.username = :username order by o.orderDate
```

FILE: GetProductQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetProductQuery {

    public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
        return em.createQuery(
                "select p from Product p where p.productId = :productId",
                Product.class)
            .setParameter("productId", productId);
    }
}
```

FILE: GetProduct.jpql | JpqlQuery
```jpql
select p from Product p where p.productId = :productId
```

FILE: GetProductListByCategoryQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetProductListByCategoryQuery {

    public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
        return em.createQuery(
                "select p from Product p where p.categoryId = :categoryId",
                Product.class)
            .setParameter("categoryId", categoryId);
    }
}
```

FILE: GetProductListByCategory.jpql | JpqlQuery
```jpql
select p from Product p where p.categoryId = :categoryId
```

FILE: SearchProductListQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class SearchProductListQuery {

    public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
        return em.createQuery(
                "select p from Product p where lower(p.name) like :keywords",
                Product.class)
            .setParameter("keywords", keywords);
    }
}
```

FILE: SearchProductList.jpql | JpqlQuery
```jpql
select p from Product p where lower(p.name) like :keywords
```

FILE: GetSequenceQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetSequenceQuery {

    public static TypedQuery<Sequence> getSequence(EntityManager em, Sequence sequence) {
        return em.createQuery(
                "select s from Sequence s where s.name = :name",
                Sequence.class)
            .setParameter("name", sequence.getName());
    }
}
```

FILE: GetSequence.jpql | JpqlQuery
```jpql
select s from Sequence s where s.name = :name
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not reported to me by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package of all files is org.mybatis.jpetstore.domain, the namespace of the input domain classes, and no import is needed between files of that package.",
    "Account is a read-only @Subselect entity over the same inner joins as the source query (ACCOUNT, SIGNON, PROFILE, BANNERDATA), because BANNERDATA is reachable only through PROFILE.FAVCATEGORY and not through the primary key. The Account.password property is mapped from SIGNON.PASSWORD so the getAccountByUsernameAndPassword filter can be expressed in JPQL; rows of getAccountByUsername therefore carry the password too, which is not among the compared fields.",
    "MyBatis filled listOption and bannerOption as boolean from int columns with NULL as false; the subselect reproduces this with CASE WHEN column <> 0 THEN 1 ELSE 0 END cast to BIT.",
    "Item is a read-only @Subselect over ITEM with a LEFT OUTER JOIN to INVENTORY, so getItemListByProduct returns the same items as the source (which does not join INVENTORY). getItem adds 'i.quantity is not null' to reproduce the source inner join with INVENTORY, since QTY is NOT NULL. The inner join with PRODUCT is not repeated: item.productid is a foreign key to product, so every item has its product.",
    "Item.supplierId and Item.quantity, and LineItem.orderId and LineItem.lineNumber, and Order.orderId and Order.lineNum are declared as Integer instead of int, because their columns can be NULL (supplier, and the outer join to inventory) or because they are key fields of an @IdClass. Getter return types for these properties change accordingly.",
    "Order is a read-only @Subselect over ORDERS joined to ORDERSTATUS. ORDERSTATUS has one row per (orderid, linenum), so the identity of Order is (orderId, lineNum) with a lineNum property added (not in the source class). Each joined row therefore becomes its own entity, as each row of the source result is its own Order object.",
    "Order.orderDate is a LocalDateTime read from the SQL date column; the value read is midnight, as with MyBatis.",
    "getOrdersByUsername orders by orderDate only, as the source does; the relative order of rows with equal dates is not defined in either version.",
    "getInventoryQuantity: Inventory is a new entity over INVENTORY (not in the input). The query selects the single field qty; Hibernate returns each row as the scalar Integer, not as an Object[], because one selected expression is not wrapped in an array. No alias is given, since 'value' is an HQL keyword risk and the caller reads the one field by position.",
    "getSequence is translated although the task does not list it; its parameter is the source parameter 'sequence' (Sequence), and its name property is bound to :name.",
    "The insert and update methods declared in AccountMapper, ItemMapper (updateInventoryQuantity), LineItemMapper (insertLineItem), OrderMapper (insertOrder, insertOrderStatus) and SequenceMapper (updateSequence) have no statement in their XML files, so no translation exists for them and none was written; the cache elements are not translated, since the caller uses no second-level or query cache.",
    "LineItem.item and LineItem.total, and Order.lineItems, are @Transient: the source queries do not fill them. Source methods that depend on classes not in the input (Cart, CartItem, the Account-based initOrder, the LineItem(int, CartItem) constructor and the Order.addLineItem(CartItem) method) are not translated; Order.addLineItem(LineItem) is kept.",
    "Setters that trimmed categoryId, itemId and productId in the source are not reproduced, because the mapping uses field access, so Hibernate does not call the setters. The stored varchar values are taken as they are.",
    "The entity name Order and the entity name Sequence are used as JPQL entity names as they are; no Hibernate spelling change was judged necessary.",
    "No native SQL is used, so no SqlQuery file is written. The Java query files hold the JPQL text inline and the .jpql files hold the same text.",
    "Hibernate-specific annotations @Subselect and @Immutable from org.hibernate.annotations are used, because the required join shapes cannot be expressed through jakarta.persistence mappings alone; they come from hibernate-core, which is on the class path.",
    "Table and column names follow the DDL spelling in lower case; SQL Server collation SQL_Latin1_General_CP1_CI_AS makes the comparison insensitive to case as in the source."
  ]
}
```