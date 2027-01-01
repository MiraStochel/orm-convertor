FILE: Account.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;
import org.hibernate.annotations.Synchronize;

@Entity
@Immutable
@Synchronize({"ACCOUNT", "SIGNON", "PROFILE", "BANNERDATA"})
@Subselect("SELECT SIGNON.USERNAME AS username, SIGNON.PASSWORD AS password, "
        + "ACCOUNT.EMAIL AS email, ACCOUNT.FIRSTNAME AS firstName, ACCOUNT.LASTNAME AS lastName, "
        + "ACCOUNT.STATUS AS status, ACCOUNT.ADDR1 AS address1, ACCOUNT.ADDR2 AS address2, "
        + "ACCOUNT.CITY AS city, ACCOUNT.STATE AS state, ACCOUNT.ZIP AS zip, "
        + "ACCOUNT.COUNTRY AS country, ACCOUNT.PHONE AS phone, "
        + "PROFILE.LANGPREF AS languagePreference, PROFILE.FAVCATEGORY AS favouriteCategoryId, "
        + "PROFILE.MYLISTOPT AS listOption, PROFILE.BANNEROPT AS bannerOption, "
        + "BANNERDATA.BANNERNAME AS bannerName "
        + "FROM {{schema}}.ACCOUNT "
        + "INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID "
        + "INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID "
        + "INNER JOIN {{schema}}.BANNERDATA ON BANNERDATA.FAVCATEGORY = PROFILE.FAVCATEGORY")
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

    public String getUsername() {
        return username;
    }

    public void setUsername(String value) {
        username = value;
    }

    public String getPassword() {
        return password;
    }

    public void setPassword(String value) {
        password = value;
    }

    public String getEmail() {
        return email;
    }

    public void setEmail(String value) {
        email = value;
    }

    public String getFirstName() {
        return firstName;
    }

    public void setFirstName(String value) {
        firstName = value;
    }

    public String getLastName() {
        return lastName;
    }

    public void setLastName(String value) {
        lastName = value;
    }

    public String getStatus() {
        return status;
    }

    public void setStatus(String value) {
        status = value;
    }

    public String getAddress1() {
        return address1;
    }

    public void setAddress1(String value) {
        address1 = value;
    }

    public String getAddress2() {
        return address2;
    }

    public void setAddress2(String value) {
        address2 = value;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String value) {
        city = value;
    }

    public String getState() {
        return state;
    }

    public void setState(String value) {
        state = value;
    }

    public String getZip() {
        return zip;
    }

    public void setZip(String value) {
        zip = value;
    }

    public String getCountry() {
        return country;
    }

    public void setCountry(String value) {
        country = value;
    }

    public String getPhone() {
        return phone;
    }

    public void setPhone(String value) {
        phone = value;
    }

    public String getFavouriteCategoryId() {
        return favouriteCategoryId;
    }

    public void setFavouriteCategoryId(String value) {
        favouriteCategoryId = value;
    }

    public String getLanguagePreference() {
        return languagePreference;
    }

    public void setLanguagePreference(String value) {
        languagePreference = value;
    }

    public boolean isListOption() {
        return listOption;
    }

    public void setListOption(boolean value) {
        listOption = value;
    }

    public boolean isBannerOption() {
        return bannerOption;
    }

    public void setBannerOption(boolean value) {
        bannerOption = value;
    }

    public String getBannerName() {
        return bannerName;
    }

    public void setBannerName(String value) {
        bannerName = value;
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
@Table(name = "CATEGORY", schema = "{{schema}}")
public class Category {

    @Id
    @Column(name = "CATID")
    private String categoryId;

    @Column(name = "NAME")
    private String name;

    @Column(name = "DESCN")
    private String description;

    public String getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(String value) {
        categoryId = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        name = value;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String value) {
        description = value;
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

    @Id
    @Column(name = "PRODUCTID")
    private String productId;

    @Column(name = "CATEGORY", nullable = false)
    private String categoryId;

    @Column(name = "NAME")
    private String name;

    @Column(name = "DESCN")
    private String description;

    public String getProductId() {
        return productId;
    }

    public void setProductId(String value) {
        productId = value;
    }

    public String getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(String value) {
        categoryId = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        name = value;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String value) {
        description = value;
    }
}
```

FILE: Item.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import org.hibernate.annotations.Formula;

@Entity
@Table(name = "ITEM", schema = "{{schema}}")
public class Item {

    @Id
    @Column(name = "ITEMID")
    private String itemId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PRODUCTID", nullable = false)
    private Product product;

    @Column(name = "LISTPRICE")
    private BigDecimal listPrice;

    @Column(name = "UNITCOST")
    private BigDecimal unitCost;

    @Column(name = "SUPPLIER")
    private int supplierId;

    @Column(name = "STATUS")
    private String status;

    @Column(name = "ATTR1")
    private String attribute1;

    @Column(name = "ATTR2")
    private String attribute2;

    @Column(name = "ATTR3")
    private String attribute3;

    @Column(name = "ATTR4")
    private String attribute4;

    @Column(name = "ATTR5")
    private String attribute5;

    @Formula("(select inv.QTY from {{schema}}.INVENTORY inv where inv.ITEMID = {alias}.ITEMID)")
    private Integer quantity;

    public String getItemId() {
        return itemId;
    }

    public void setItemId(String value) {
        itemId = value;
    }

    public Product getProduct() {
        return product;
    }

    public void setProduct(Product value) {
        product = value;
    }

    public BigDecimal getListPrice() {
        return listPrice;
    }

    public void setListPrice(BigDecimal value) {
        listPrice = value;
    }

    public BigDecimal getUnitCost() {
        return unitCost;
    }

    public void setUnitCost(BigDecimal value) {
        unitCost = value;
    }

    public int getSupplierId() {
        return supplierId;
    }

    public void setSupplierId(int value) {
        supplierId = value;
    }

    public String getStatus() {
        return status;
    }

    public void setStatus(String value) {
        status = value;
    }

    public String getAttribute1() {
        return attribute1;
    }

    public void setAttribute1(String value) {
        attribute1 = value;
    }

    public String getAttribute2() {
        return attribute2;
    }

    public void setAttribute2(String value) {
        attribute2 = value;
    }

    public String getAttribute3() {
        return attribute3;
    }

    public void setAttribute3(String value) {
        attribute3 = value;
    }

    public String getAttribute4() {
        return attribute4;
    }

    public void setAttribute4(String value) {
        attribute4 = value;
    }

    public String getAttribute5() {
        return attribute5;
    }

    public void setAttribute5(String value) {
        attribute5 = value;
    }

    public Integer getQuantity() {
        return quantity;
    }

    public void setQuantity(Integer value) {
        quantity = value;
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
@Table(name = "INVENTORY", schema = "{{schema}}")
public class Inventory {

    @Id
    @Column(name = "ITEMID")
    private String itemId;

    @Column(name = "QTY", nullable = false)
    private int qty;

    public String getItemId() {
        return itemId;
    }

    public void setItemId(String value) {
        itemId = value;
    }

    public int getQty() {
        return qty;
    }

    public void setQty(int value) {
        qty = value;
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
import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Objects;

@Entity
@Table(name = "LINEITEM", schema = "{{schema}}")
@IdClass(LineItem.LineItemKey.class)
public class LineItem {

    @Id
    @Column(name = "ORDERID")
    private Integer orderId;

    @Id
    @Column(name = "LINENUM")
    private Integer lineNumber;

    @Column(name = "ITEMID", nullable = false)
    private String itemId;

    @Column(name = "QUANTITY", nullable = false)
    private int quantity;

    @Column(name = "UNITPRICE", nullable = false)
    private BigDecimal unitPrice;

    public Integer getOrderId() {
        return orderId;
    }

    public void setOrderId(Integer value) {
        orderId = value;
    }

    public Integer getLineNumber() {
        return lineNumber;
    }

    public void setLineNumber(Integer value) {
        lineNumber = value;
    }

    public String getItemId() {
        return itemId;
    }

    public void setItemId(String value) {
        itemId = value;
    }

    public int getQuantity() {
        return quantity;
    }

    public void setQuantity(int value) {
        quantity = value;
    }

    public BigDecimal getUnitPrice() {
        return unitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        unitPrice = value;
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
import java.math.BigDecimal;
import java.time.LocalDateTime;
import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;
import org.hibernate.annotations.Synchronize;

@Entity(name = "PurchaseOrder")
@Immutable
@Synchronize({"ORDERS", "ORDERSTATUS"})
@Subselect("SELECT ORDERS.BILLADDR1 AS billAddress1, ORDERS.BILLADDR2 AS billAddress2, "
        + "ORDERS.BILLCITY AS billCity, ORDERS.BILLCOUNTRY AS billCountry, "
        + "ORDERS.BILLSTATE AS billState, ORDERS.BILLTOFIRSTNAME AS billToFirstName, "
        + "ORDERS.BILLTOLASTNAME AS billToLastName, ORDERS.BILLZIP AS billZip, "
        + "ORDERS.SHIPADDR1 AS shipAddress1, ORDERS.SHIPADDR2 AS shipAddress2, "
        + "ORDERS.SHIPCITY AS shipCity, ORDERS.SHIPCOUNTRY AS shipCountry, "
        + "ORDERS.SHIPSTATE AS shipState, ORDERS.SHIPTOFIRSTNAME AS shipToFirstName, "
        + "ORDERS.SHIPTOLASTNAME AS shipToLastName, ORDERS.SHIPZIP AS shipZip, "
        + "ORDERS.CARDTYPE AS cardType, ORDERS.COURIER AS courier, "
        + "ORDERS.CREDITCARD AS creditCard, ORDERS.EXPRDATE AS expiryDate, "
        + "ORDERS.LOCALE AS locale, ORDERS.ORDERDATE AS orderDate, "
        + "ORDERS.ORDERID AS orderId, ORDERS.TOTALPRICE AS totalPrice, "
        + "ORDERS.USERID AS username, ORDERSTATUS.STATUS AS status "
        + "FROM {{schema}}.ORDERS "
        + "INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID")
public class Order {

    @Column(name = "billAddress1")
    private String billAddress1;

    @Column(name = "billAddress2")
    private String billAddress2;

    @Column(name = "billCity")
    private String billCity;

    @Column(name = "billCountry")
    private String billCountry;

    @Column(name = "billState")
    private String billState;

    @Column(name = "billToFirstName")
    private String billToFirstName;

    @Column(name = "billToLastName")
    private String billToLastName;

    @Column(name = "billZip")
    private String billZip;

    @Column(name = "shipAddress1")
    private String shipAddress1;

    @Column(name = "shipAddress2")
    private String shipAddress2;

    @Column(name = "shipCity")
    private String shipCity;

    @Column(name = "shipCountry")
    private String shipCountry;

    @Column(name = "shipState")
    private String shipState;

    @Column(name = "shipToFirstName")
    private String shipToFirstName;

    @Column(name = "shipToLastName")
    private String shipToLastName;

    @Column(name = "shipZip")
    private String shipZip;

    @Column(name = "cardType")
    private String cardType;

    @Column(name = "courier")
    private String courier;

    @Column(name = "creditCard")
    private String creditCard;

    @Column(name = "expiryDate")
    private String expiryDate;

    @Column(name = "locale")
    private String locale;

    @Column(name = "orderDate")
    private LocalDateTime orderDate;

    @Id
    @Column(name = "orderId")
    private Integer orderId;

    @Column(name = "totalPrice")
    private BigDecimal totalPrice;

    @Column(name = "username")
    private String username;

    @Column(name = "status")
    private String status;

    public String getBillAddress1() {
        return billAddress1;
    }

    public void setBillAddress1(String value) {
        billAddress1 = value;
    }

    public String getBillAddress2() {
        return billAddress2;
    }

    public void setBillAddress2(String value) {
        billAddress2 = value;
    }

    public String getBillCity() {
        return billCity;
    }

    public void setBillCity(String value) {
        billCity = value;
    }

    public String getBillCountry() {
        return billCountry;
    }

    public void setBillCountry(String value) {
        billCountry = value;
    }

    public String getBillState() {
        return billState;
    }

    public void setBillState(String value) {
        billState = value;
    }

    public String getBillToFirstName() {
        return billToFirstName;
    }

    public void setBillToFirstName(String value) {
        billToFirstName = value;
    }

    public String getBillToLastName() {
        return billToLastName;
    }

    public void setBillToLastName(String value) {
        billToLastName = value;
    }

    public String getBillZip() {
        return billZip;
    }

    public void setBillZip(String value) {
        billZip = value;
    }

    public String getShipAddress1() {
        return shipAddress1;
    }

    public void setShipAddress1(String value) {
        shipAddress1 = value;
    }

    public String getShipAddress2() {
        return shipAddress2;
    }

    public void setShipAddress2(String value) {
        shipAddress2 = value;
    }

    public String getShipCity() {
        return shipCity;
    }

    public void setShipCity(String value) {
        shipCity = value;
    }

    public String getShipCountry() {
        return shipCountry;
    }

    public void setShipCountry(String value) {
        shipCountry = value;
    }

    public String getShipState() {
        return shipState;
    }

    public void setShipState(String value) {
        shipState = value;
    }

    public String getShipToFirstName() {
        return shipToFirstName;
    }

    public void setShipToFirstName(String value) {
        shipToFirstName = value;
    }

    public String getShipToLastName() {
        return shipToLastName;
    }

    public void setShipToLastName(String value) {
        shipToLastName = value;
    }

    public String getShipZip() {
        return shipZip;
    }

    public void setShipZip(String value) {
        shipZip = value;
    }

    public String getCardType() {
        return cardType;
    }

    public void setCardType(String value) {
        cardType = value;
    }

    public String getCourier() {
        return courier;
    }

    public void setCourier(String value) {
        courier = value;
    }

    public String getCreditCard() {
        return creditCard;
    }

    public void setCreditCard(String value) {
        creditCard = value;
    }

    public String getExpiryDate() {
        return expiryDate;
    }

    public void setExpiryDate(String value) {
        expiryDate = value;
    }

    public String getLocale() {
        return locale;
    }

    public void setLocale(String value) {
        locale = value;
    }

    public LocalDateTime getOrderDate() {
        return orderDate;
    }

    public void setOrderDate(LocalDateTime value) {
        orderDate = value;
    }

    public Integer getOrderId() {
        return orderId;
    }

    public void setOrderId(Integer value) {
        orderId = value;
    }

    public BigDecimal getTotalPrice() {
        return totalPrice;
    }

    public void setTotalPrice(BigDecimal value) {
        totalPrice = value;
    }

    public String getUsername() {
        return username;
    }

    public void setUsername(String value) {
        username = value;
    }

    public String getStatus() {
        return status;
    }

    public void setStatus(String value) {
        status = value;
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
@Table(name = "SEQUENCE", schema = "{{schema}}")
public class Sequence {

    @Id
    @Column(name = "name")
    private String name;

    @Column(name = "nextid", nullable = false)
    private int nextId;

    public String getName() {
        return name;
    }

    public void setName(String value) {
        name = value;
    }

    public int getNextId() {
        return nextId;
    }

    public void setNextId(int value) {
        nextId = value;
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
        return em.createQuery("select c from Category c", Category.class);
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
                "select new array(inv.qty) from Inventory inv where inv.itemId = :itemId")
            .setParameter("itemId", itemId);
    }
}
```

FILE: GetInventoryQuantity.jpql | JpqlQuery
```jpql
select new array(inv.qty) from Inventory inv where inv.itemId = :itemId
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
                "select o from PurchaseOrder o where o.orderId = :orderId",
                Order.class)
            .setParameter("orderId", orderId);
    }
}
```

FILE: GetOrder.jpql | JpqlQuery
```jpql
select o from PurchaseOrder o where o.orderId = :orderId
```

FILE: GetOrdersByUsernameQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetOrdersByUsernameQuery {

    public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
        return em.createQuery(
                "select o from PurchaseOrder o where o.username = :username order by o.orderDate",
                Order.class)
            .setParameter("username", username);
    }
}
```

FILE: GetOrdersByUsername.jpql | JpqlQuery
```jpql
select o from PurchaseOrder o where o.username = :username order by o.orderDate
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
  "model": "Claude, made by Anthropic; the exact model version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package is org.mybatis.jpetstore.domain, the namespace of the domain classes; all entities and query classes are in it.",
    "Account and Order (entity name PurchaseOrder) are read-only @Subselect entities over the same joins as the MyBatis statements, with @Synchronize listing the joined tables. The schema is written in each SQL text.",
    "Order is named PurchaseOrder in JPQL because ORDER is a reserved word of JPQL; the class keeps the name Order.",
    "Account maps SIGNON.PASSWORD as property password, so entities from getAccountByUsername carry the password, while the MyBatis row leaves it null. Password is not in the compared fields.",
    "getOrder and getOrdersByUsername inherit the join with ORDERSTATUS: one row per status line, as the MyBatis join returns. Data is assumed to hold one status line per order; otherwise the same entity instance repeats with the first status.",
    "getOrdersByUsername orders by ORDERDATE only; rows with equal dates have no defined order on either side.",
    "ORDERS.ORDERDATE is a date column mapped to LocalDateTime, as the source property type.",
    "Item.quantity is a @Formula subquery on INVENTORY, typed Integer because it is null when no inventory row exists. getItem filters i.quantity is not null, which is the inner join of the source; getItemListByProduct does not filter, as the source does not join INVENTORY.",
    "The PRODUCT join of getItem and getItemListByProduct is dropped: ITEM.PRODUCTID is a not-null foreign key to PRODUCT, so the join yields the same rows. Item.product is a lazy @ManyToOne and the query uses i.product.productId, which reads the foreign key.",
    "getInventoryQuantity returns Query with 'select new array(...)' so that each row is an Object[] as the task requires; the alias value of the source is not kept because the array constructor takes no alias. The Inventory entity maps INVENTORY.",
    "The MyBatis setters that trim categoryId (Category), itemId (Item) and productId (Product) are not replicated; the stored values are assumed to have no leading or trailing blanks.",
    "Item.supplierId (int) and Account.listOption / bannerOption (boolean) keep their primitive types, as in the source; a NULL in SUPPLIER, MYLISTOPT or BANNEROPT would make Hibernate fail, where MyBatis keeps 0 or false. Such nulls are assumed absent.",
    "LineItem.orderId and lineNumber are Integer, matching the Integer fields of the IdClass key class; getLineItemsByOrderId takes an int parameter.",
    "Order.orderId and the id of the other entities are Integer or String as the columns require; Order.lineItems, LineItem.item and LineItem.total are not mapped because they are not columns and no listed query fills them.",
    "Methods of the domain classes that are not data access (toString, initOrder, addLineItem, calculateTotal, getFormattedOrderDate, the LineItem constructor from CartItem) are not translated; Cart and CartItem are not in the input.",
    "The write methods declared in the mapper interfaces (insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, updateInventoryQuantity, insertLineItem, insertOrder, insertOrderStatus, updateSequence) have no statements in the mapper XML files of the input, so no translation is made for them.",
    "getSequence is translated although it is not in the caller's list of queries, because the input contains the Sequence class and its mapper statement; its parameter is the Sequence object, whose name property is passed.",
    "Hibernate-specific annotations (@Subselect, @Formula, @Immutable, @Synchronize) from org.hibernate.annotations are used, which hibernate-core provides; the {alias} placeholder of @Formula is assumed to be supported by Hibernate ORM 7.4.5.",
    "Entities use field access with getters and setters for every mapped field, and no-argument default constructors."
  ]
}
```