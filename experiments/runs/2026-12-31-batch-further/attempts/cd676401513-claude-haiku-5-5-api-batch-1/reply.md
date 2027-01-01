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
    select SIGNON.USERNAME as username,
        SIGNON.PASSWORD as password,
        ACCOUNT.EMAIL as email,
        ACCOUNT.FIRSTNAME as firstName,
        ACCOUNT.LASTNAME as lastName,
        ACCOUNT.STATUS as status,
        ACCOUNT.ADDR1 as address1,
        ACCOUNT.ADDR2 as address2,
        ACCOUNT.CITY as city,
        ACCOUNT.STATE as state,
        ACCOUNT.ZIP as zip,
        ACCOUNT.COUNTRY as country,
        ACCOUNT.PHONE as phone,
        PROFILE.FAVCATEGORY as favouriteCategoryId,
        PROFILE.LANGPREF as languagePreference,
        CAST(ISNULL(PROFILE.MYLISTOPT, 0) AS BIT) as listOption,
        CAST(ISNULL(PROFILE.BANNEROPT, 0) AS BIT) as bannerOption,
        BANNERDATA.BANNERNAME as bannerName
    from {{schema}}.ACCOUNT
    inner join {{schema}}.SIGNON on SIGNON.USERNAME = ACCOUNT.USERID
    inner join {{schema}}.PROFILE on PROFILE.USERID = ACCOUNT.USERID
    inner join {{schema}}.BANNERDATA on PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
    """)
public class Account {

    @Id
    @Column(name = "username")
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

    @Column(name = "listOption")
    private boolean listOption;

    @Column(name = "bannerOption")
    private boolean bannerOption;

    @Column(name = "bannerName")
    private String bannerName;

    public String getUsername() { return username; }
    public void setUsername(String username) { this.username = username; }

    public String getPassword() { return password; }
    public void setPassword(String password) { this.password = password; }

    public String getEmail() { return email; }
    public void setEmail(String email) { this.email = email; }

    public String getFirstName() { return firstName; }
    public void setFirstName(String firstName) { this.firstName = firstName; }

    public String getLastName() { return lastName; }
    public void setLastName(String lastName) { this.lastName = lastName; }

    public String getStatus() { return status; }
    public void setStatus(String status) { this.status = status; }

    public String getAddress1() { return address1; }
    public void setAddress1(String address1) { this.address1 = address1; }

    public String getAddress2() { return address2; }
    public void setAddress2(String address2) { this.address2 = address2; }

    public String getCity() { return city; }
    public void setCity(String city) { this.city = city; }

    public String getState() { return state; }
    public void setState(String state) { this.state = state; }

    public String getZip() { return zip; }
    public void setZip(String zip) { this.zip = zip; }

    public String getCountry() { return country; }
    public void setCountry(String country) { this.country = country; }

    public String getPhone() { return phone; }
    public void setPhone(String phone) { this.phone = phone; }

    public String getFavouriteCategoryId() { return favouriteCategoryId; }
    public void setFavouriteCategoryId(String favouriteCategoryId) { this.favouriteCategoryId = favouriteCategoryId; }

    public String getLanguagePreference() { return languagePreference; }
    public void setLanguagePreference(String languagePreference) { this.languagePreference = languagePreference; }

    public boolean isListOption() { return listOption; }
    public void setListOption(boolean listOption) { this.listOption = listOption; }

    public boolean isBannerOption() { return bannerOption; }
    public void setBannerOption(boolean bannerOption) { this.bannerOption = bannerOption; }

    public String getBannerName() { return bannerName; }
    public void setBannerName(String bannerName) { this.bannerName = bannerName; }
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
@Table(name = "CATEGORY", schema = "{{schema}}")
public class Category {

    private String categoryId;
    private String name;
    private String description;

    @Id
    @Column(name = "CATID", nullable = false)
    public String getCategoryId() { return categoryId; }
    public void setCategoryId(String value) { this.categoryId = value.trim(); }

    @Column(name = "NAME")
    public String getName() { return name; }
    public void setName(String value) { this.name = value; }

    @Column(name = "DESCN")
    public String getDescription() { return description; }
    public void setDescription(String value) { this.description = value; }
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
import java.math.BigDecimal;
import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;

@Entity
@Immutable
@Subselect("""
    select I.ITEMID as itemId,
        I.LISTPRICE as listPrice,
        I.UNITCOST as unitCost,
        ISNULL(I.SUPPLIER, 0) as supplierId,
        I.STATUS as status,
        I.ATTR1 as attribute1,
        I.ATTR2 as attribute2,
        I.ATTR3 as attribute3,
        I.ATTR4 as attribute4,
        I.ATTR5 as attribute5,
        ISNULL(V.QTY, 0) as quantity,
        I.PRODUCTID as productId
    from {{schema}}.ITEM I
    inner join {{schema}}.PRODUCT P on P.PRODUCTID = I.PRODUCTID
    left outer join {{schema}}.INVENTORY V on V.ITEMID = I.ITEMID
    """)
public class Item {

    private String itemId;
    private BigDecimal listPrice;
    private BigDecimal unitCost;
    private int supplierId;
    private String status;
    private String attribute1;
    private String attribute2;
    private String attribute3;
    private String attribute4;
    private String attribute5;
    private int quantity;
    private Product product;

    @Id
    @Column(name = "itemId", nullable = false)
    public String getItemId() { return itemId; }
    public void setItemId(String value) { this.itemId = value.trim(); }

    @Column(name = "listPrice")
    public BigDecimal getListPrice() { return listPrice; }
    public void setListPrice(BigDecimal listPrice) { this.listPrice = listPrice; }

    @Column(name = "unitCost")
    public BigDecimal getUnitCost() { return unitCost; }
    public void setUnitCost(BigDecimal unitCost) { this.unitCost = unitCost; }

    @Column(name = "supplierId")
    public int getSupplierId() { return supplierId; }
    public void setSupplierId(int supplierId) { this.supplierId = supplierId; }

    @Column(name = "status")
    public String getStatus() { return status; }
    public void setStatus(String status) { this.status = status; }

    @Column(name = "attribute1")
    public String getAttribute1() { return attribute1; }
    public void setAttribute1(String attribute1) { this.attribute1 = attribute1; }

    @Column(name = "attribute2")
    public String getAttribute2() { return attribute2; }
    public void setAttribute2(String attribute2) { this.attribute2 = attribute2; }

    @Column(name = "attribute3")
    public String getAttribute3() { return attribute3; }
    public void setAttribute3(String attribute3) { this.attribute3 = attribute3; }

    @Column(name = "attribute4")
    public String getAttribute4() { return attribute4; }
    public void setAttribute4(String attribute4) { this.attribute4 = attribute4; }

    @Column(name = "attribute5")
    public String getAttribute5() { return attribute5; }
    public void setAttribute5(String attribute5) { this.attribute5 = attribute5; }

    @Column(name = "quantity")
    public int getQuantity() { return quantity; }
    public void setQuantity(int quantity) { this.quantity = quantity; }

    @ManyToOne
    @JoinColumn(name = "productId")
    public Product getProduct() { return product; }
    public void setProduct(Product product) { this.product = product; }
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
@Table(name = "LINEITEM", schema = "{{schema}}")
@IdClass(LineItem.LineItemKey.class)
public class LineItem {

    @Id
    @Column(name = "ORDERID", nullable = false)
    private int orderId;

    @Id
    @Column(name = "LINENUM", nullable = false)
    private int lineNumber;

    @Column(name = "ITEMID", nullable = false)
    private String itemId;

    @Column(name = "QUANTITY", nullable = false)
    private int quantity;

    @Column(name = "UNITPRICE", nullable = false)
    private BigDecimal unitPrice;

    @Transient
    private Item item;

    @Transient
    private BigDecimal total;

    public LineItem() {
    }

    public int getOrderId() { return orderId; }
    public void setOrderId(int orderId) { this.orderId = orderId; }

    public int getLineNumber() { return lineNumber; }
    public void setLineNumber(int lineNumber) { this.lineNumber = lineNumber; }

    public String getItemId() { return itemId; }
    public void setItemId(String itemId) { this.itemId = itemId; }

    public BigDecimal getUnitPrice() { return unitPrice; }
    public void setUnitPrice(BigDecimal unitPrice) { this.unitPrice = unitPrice; }

    public BigDecimal getTotal() { return total; }

    public Item getItem() { return item; }
    public void setItem(Item item) { this.item = item; }

    public int getQuantity() { return quantity; }
    public void setQuantity(int quantity) { this.quantity = quantity; }

    public static class LineItemKey implements Serializable {
        private int orderId;
        private int lineNumber;

        public LineItemKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof LineItemKey other
                && orderId == other.orderId
                && lineNumber == other.lineNumber;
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
import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.Objects;
import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;

@Entity(name = "SalesOrder")
@Immutable
@IdClass(Order.OrderKey.class)
@Subselect("""
    select ORDERS.BILLADDR1 as billAddress1,
        ORDERS.BILLADDR2 as billAddress2,
        ORDERS.BILLCITY as billCity,
        ORDERS.BILLCOUNTRY as billCountry,
        ORDERS.BILLSTATE as billState,
        ORDERS.BILLTOFIRSTNAME as billToFirstName,
        ORDERS.BILLTOLASTNAME as billToLastName,
        ORDERS.BILLZIP as billZip,
        ORDERS.SHIPADDR1 as shipAddress1,
        ORDERS.SHIPADDR2 as shipAddress2,
        ORDERS.SHIPCITY as shipCity,
        ORDERS.SHIPCOUNTRY as shipCountry,
        ORDERS.SHIPSTATE as shipState,
        ORDERS.SHIPTOFIRSTNAME as shipToFirstName,
        ORDERS.SHIPTOLASTNAME as shipToLastName,
        ORDERS.SHIPZIP as shipZip,
        ORDERS.CARDTYPE as cardType,
        ORDERS.COURIER as courier,
        ORDERS.CREDITCARD as creditCard,
        ORDERS.EXPRDATE as expiryDate,
        ORDERS.LOCALE as locale,
        ORDERS.ORDERDATE as orderDate,
        ORDERS.ORDERID as orderId,
        ORDERS.TOTALPRICE as totalPrice,
        ORDERS.USERID as username,
        ORDERSTATUS.STATUS as status,
        ORDERSTATUS.LINENUM as lineNum
    from {{schema}}.ORDERS
    inner join {{schema}}.ORDERSTATUS on ORDERS.ORDERID = ORDERSTATUS.ORDERID
    """)
public class Order {

    @Id
    @Column(name = "orderId")
    private int orderId;

    @Id
    @Column(name = "lineNum")
    private int lineNum;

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

    @Column(name = "totalPrice")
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

    public int getOrderId() { return orderId; }
    public void setOrderId(int orderId) { this.orderId = orderId; }

    public int getLineNum() { return lineNum; }
    public void setLineNum(int lineNum) { this.lineNum = lineNum; }

    public String getUsername() { return username; }
    public void setUsername(String username) { this.username = username; }

    public LocalDateTime getOrderDate() { return orderDate; }
    public void setOrderDate(LocalDateTime orderDate) { this.orderDate = orderDate; }

    public String getShipAddress1() { return shipAddress1; }
    public void setShipAddress1(String shipAddress1) { this.shipAddress1 = shipAddress1; }

    public String getShipAddress2() { return shipAddress2; }
    public void setShipAddress2(String shipAddress2) { this.shipAddress2 = shipAddress2; }

    public String getShipCity() { return shipCity; }
    public void setShipCity(String shipCity) { this.shipCity = shipCity; }

    public String getShipState() { return shipState; }
    public void setShipState(String shipState) { this.shipState = shipState; }

    public String getShipZip() { return shipZip; }
    public void setShipZip(String shipZip) { this.shipZip = shipZip; }

    public String getShipCountry() { return shipCountry; }
    public void setShipCountry(String shipCountry) { this.shipCountry = shipCountry; }

    public String getBillAddress1() { return billAddress1; }
    public void setBillAddress1(String billAddress1) { this.billAddress1 = billAddress1; }

    public String getBillAddress2() { return billAddress2; }
    public void setBillAddress2(String billAddress2) { this.billAddress2 = billAddress2; }

    public String getBillCity() { return billCity; }
    public void setBillCity(String billCity) { this.billCity = billCity; }

    public String getBillState() { return billState; }
    public void setBillState(String billState) { this.billState = billState; }

    public String getBillZip() { return billZip; }
    public void setBillZip(String billZip) { this.billZip = billZip; }

    public String getBillCountry() { return billCountry; }
    public void setBillCountry(String billCountry) { this.billCountry = billCountry; }

    public String getCourier() { return courier; }
    public void setCourier(String courier) { this.courier = courier; }

    public BigDecimal getTotalPrice() { return totalPrice; }
    public void setTotalPrice(BigDecimal totalPrice) { this.totalPrice = totalPrice; }

    public String getBillToFirstName() { return billToFirstName; }
    public void setBillToFirstName(String billToFirstName) { this.billToFirstName = billToFirstName; }

    public String getBillToLastName() { return billToLastName; }
    public void setBillToLastName(String billToLastName) { this.billToLastName = billToLastName; }

    public String getShipToFirstName() { return shipToFirstName; }
    public void setShipToFirstName(String shipToFirstName) { this.shipToFirstName = shipToFirstName; }

    public String getShipToLastName() { return shipToLastName; }
    public void setShipToLastName(String shipToLastName) { this.shipToLastName = shipToLastName; }

    public String getCreditCard() { return creditCard; }
    public void setCreditCard(String creditCard) { this.creditCard = creditCard; }

    public String getExpiryDate() { return expiryDate; }
    public void setExpiryDate(String expiryDate) { this.expiryDate = expiryDate; }

    public String getCardType() { return cardType; }
    public void setCardType(String cardType) { this.cardType = cardType; }

    public String getLocale() { return locale; }
    public void setLocale(String locale) { this.locale = locale; }

    public String getStatus() { return status; }
    public void setStatus(String status) { this.status = status; }

    public List<LineItem> getLineItems() { return lineItems; }
    public void setLineItems(List<LineItem> lineItems) { this.lineItems = lineItems; }

    public static class OrderKey implements Serializable {
        private int orderId;
        private int lineNum;

        public OrderKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof OrderKey other
                && orderId == other.orderId
                && lineNum == other.lineNum;
        }

        @Override
        public int hashCode() {
            return Objects.hash(orderId, lineNum);
        }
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
@Table(name = "PRODUCT", schema = "{{schema}}")
public class Product {

    private String productId;
    private String categoryId;
    private String name;
    private String description;

    @Id
    @Column(name = "PRODUCTID", nullable = false)
    public String getProductId() { return productId; }
    public void setProductId(String value) { this.productId = value.trim(); }

    @Column(name = "CATEGORY", nullable = false)
    public String getCategoryId() { return categoryId; }
    public void setCategoryId(String value) { this.categoryId = value; }

    @Column(name = "NAME")
    public String getName() { return name; }
    public void setName(String value) { this.name = value; }

    @Column(name = "DESCN")
    public String getDescription() { return description; }
    public void setDescription(String value) { this.description = value; }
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
@Table(name = "SEQUENCE", schema = "{{schema}}")
public class Sequence {

    @Id
    @Column(name = "name", nullable = false)
    private String name;

    @Column(name = "nextid", nullable = false)
    private int nextId;

    public Sequence() {
    }

    public Sequence(String name, int nextId) {
        this.name = name;
        this.nextId = nextId;
    }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public int getNextId() { return nextId; }
    public void setNextId(int nextId) { this.nextId = nextId; }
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
@Table(name = "INVENTORY", schema = "{{schema}}")
public class Inventory {

    @Id
    @Column(name = "ITEMID", nullable = false)
    private String itemId;

    @Column(name = "QTY", nullable = false)
    private int qty;

    public String getItemId() { return itemId; }
    public void setItemId(String itemId) { this.itemId = itemId; }

    public int getQty() { return qty; }
    public void setQty(int qty) { this.qty = qty; }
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
                "select i from Item i where i.itemId = :itemId and exists (select v.itemId from Inventory v where v.itemId = i.itemId)",
                Item.class)
            .setParameter("itemId", itemId);
    }
}
```

FILE: GetItem.jpql | JpqlQuery
```jpql
select i from Item i where i.itemId = :itemId and exists (select v.itemId from Inventory v where v.itemId = i.itemId)
```

FILE: GetInventoryQuantityQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetInventoryQuantityQuery {

    public static Query getInventoryQuantity(EntityManager em, String itemId) {
        return em.createQuery(
                "select new array(v.qty) from Inventory v where v.itemId = :itemId")
            .setParameter("itemId", itemId);
    }
}
```

FILE: GetInventoryQuantity.jpql | JpqlQuery
```jpql
select new array(v.qty) from Inventory v where v.itemId = :itemId
```

FILE: GetLineItemsByOrderIdQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetLineItemsByOrderIdQuery {

    public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
        return em.createQuery(
                "select li from LineItem li where li.orderId = :orderId",
                LineItem.class)
            .setParameter("orderId", orderId);
    }
}
```

FILE: GetLineItemsByOrderId.jpql | JpqlQuery
```jpql
select li from LineItem li where li.orderId = :orderId
```

FILE: GetOrderQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetOrderQuery {

    public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
        return em.createQuery(
                "select o from SalesOrder o where o.orderId = :orderId",
                Order.class)
            .setParameter("orderId", orderId);
    }
}
```

FILE: GetOrder.jpql | JpqlQuery
```jpql
select o from SalesOrder o where o.orderId = :orderId
```

FILE: GetOrdersByUsernameQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetOrdersByUsernameQuery {

    public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
        return em.createQuery(
                "select o from SalesOrder o where o.username = :username order by o.orderDate",
                Order.class)
            .setParameter("username", username);
    }
}
```

FILE: GetOrdersByUsername.jpql | JpqlQuery
```jpql
select o from SalesOrder o where o.username = :username order by o.orderDate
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
  "model": "Claude (Anthropic); exact version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entities and queries use the package of the input domain classes, org.mybatis.jpetstore.domain, since that is the namespace of the input where it has one.",
    "Account, Order and Item are read-only @Subselect entities over the same tables and the same joins as the source SQL. One JPA entity row must carry columns of several joined tables, and the join conditions (including the BANNERDATA join on PROFILE.FAVCATEGORY, which is not a primary key) cannot be mapped with @SecondaryTable. The join conditions therefore live in the subselect text, and the JPQL only filters.",
    "The Order entity is named SalesOrder in JPQL, because Order is a JPQL keyword. The Java class keeps the name Order.",
    "Order uses the composite identity (orderId, lineNum) through @IdClass. The source joins ORDERSTATUS, which has one row per line number, so an order with several status rows yields several rows; the subselect keeps that row multiplicity. lineNum is an extra property that the source result does not list.",
    "getOrder and getOrdersByUsername return duplicate-free rows only where the source does; their row count equals the SQL row count, as in the source. getOrdersByUsername orders by ORDERDATE only, as the source does; ties stay unspecified.",
    "Account.password comes from SIGNON.PASSWORD. The source getAccountByUsername does not select it, so that property is populated here but not compared.",
    "listOption and bannerOption (int columns mapped to boolean in the source) use CAST(ISNULL(col, 0) AS BIT), which mimics the MyBatis boolean read: NULL gives false, non-zero gives true.",
    "Item.supplierId uses ISNULL(SUPPLIER, 0), mimicking the MyBatis read of a NULL into an int, which gives 0.",
    "Item.quantity comes from a left outer join to INVENTORY, with ISNULL(QTY, 0). getItem requires an inventory row through an EXISTS subquery on the Inventory entity, reproducing the source inner join. getItemListByProduct populates quantity, while the source leaves it at 0; quantity is not among the fields compared for that query.",
    "Item.product is a @ManyToOne to Product, as the source nested result mapping of product.* implies. Item, Product and Category have property access, because their source setters trim the identifiers, and Hibernate calls setters on load.",
    "The Inventory entity is a new class not present in the input. It is needed for getInventoryQuantity and for the EXISTS check.",
    "getInventoryQuantity returns a projection in which each row is an Object[], through select new array(v.qty). This relies on Hibernate 7 HQL dynamic instantiation to array. Without it, a single-item select would return Integer rows. The alias value is omitted, because it is a keyword-like word.",
    "LineItem.item and LineItem.total are @Transient and not populated, as in the source, where they stay null for these queries. The Order.lineItems list is @Transient, because the source has no mapping for it.",
    "Business methods (initOrder, addLineItem, getFormattedOrderDate, toString, calculateTotal, and the LineItem and Order constructors that take cart objects) are not data access and are dropped.",
    "getSequence is translated although the caller's list does not name it, because every input file must be translated. Its parameter keeps the source type Sequence, under the name sequence, and it binds the name property.",
    "The Account, Order and Item subselects do not use @Synchronize, because the entities are immutable and no writes take place in the caller's runs.",
    "The source XML files contain no insert or update statements, so none are translated.",
    "No SqlQuery file is included, because the translation uses no native query. The subselect SQL lives in entity annotations.",
    "Order.orderDate is a LocalDateTime read from a date column, as in the source.",
    "Table and column names are written as in the source, and every table carries the schema {{schema}}."
  ]
}
```