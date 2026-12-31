FILE: Account.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.hibernate.annotations.Subselect;

/**
 * The Class Account.
 *
 * No single table of the database holds the columns of this class: the source query reads
 * {{schema}}.ACCOUNT, {{schema}}.SIGNON, {{schema}}.PROFILE and {{schema}}.BANNERDATA in one
 * inner-joined select, and the input states no mapping for the three latter tables. The entity is
 * therefore mapped to that very select, so that a query over it returns the same rows the source
 * query returns.
 */
@Entity
@Table(name = "account", schema = "{{schema}}")
@Subselect("select S.USERNAME as userid, S.PASSWORD as password, A.EMAIL as email, A.FIRSTNAME as firstname, A.LASTNAME as lastname, A.STATUS as status, A.ADDR1 as addr1, A.ADDR2 as addr2, A.CITY as city, A.STATE as state, A.ZIP as zip, A.COUNTRY as country, A.PHONE as phone, P.LANGPREF as langpref, P.FAVCATEGORY as favcategory, P.MYLISTOPT as mylistopt, P.BANNEROPT as banneropt, B.BANNERNAME as bannername from {{schema}}.ACCOUNT A inner join {{schema}}.SIGNON S on S.USERNAME = A.USERID inner join {{schema}}.PROFILE P on P.USERID = A.USERID inner join {{schema}}.BANNERDATA B on P.FAVCATEGORY = B.FAVCATEGORY")
public class Account {

    @Id
    @Column(name = "userid", length = 25, nullable = false)
    private String username;

    @Column(name = "password", length = 25, nullable = false)
    private String password;

    @Column(name = "email", length = 80, nullable = false)
    private String email;

    @Column(name = "firstname", length = 80, nullable = false)
    private String firstName;

    @Column(name = "lastname", length = 80, nullable = false)
    private String lastName;

    @Column(name = "status", length = 2, nullable = true)
    private String status;

    @Column(name = "addr1", length = 80, nullable = false)
    private String address1;

    @Column(name = "addr2", length = 40, nullable = true)
    private String address2;

    @Column(name = "city", length = 80, nullable = false)
    private String city;

    @Column(name = "state", length = 80, nullable = false)
    private String state;

    @Column(name = "zip", length = 20, nullable = false)
    private String zip;

    @Column(name = "country", length = 20, nullable = false)
    private String country;

    @Column(name = "phone", length = 80, nullable = false)
    private String phone;

    @Column(name = "langpref", length = 80, nullable = false)
    private String languagePreference;

    @Column(name = "favcategory", length = 80, nullable = true)
    private String favouriteCategoryId;

    @Column(name = "mylistopt", nullable = true)
    private boolean listOption;

    @Column(name = "banneropt", nullable = true)
    private boolean bannerOption;

    @Column(name = "bannername", length = 255, nullable = true)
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

    public String getFavouriteCategoryId() {
        return favouriteCategoryId;
    }

    public void setFavouriteCategoryId(String value) {
        this.favouriteCategoryId = value;
    }

    public String getLanguagePreference() {
        return languagePreference;
    }

    public void setLanguagePreference(String value) {
        this.languagePreference = value;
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
    @Column(name = "CATID", length = 10, nullable = false)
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
import jakarta.persistence.SecondaryTable;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "item", schema = "{{schema}}", secondaryTables = {
        @SecondaryTable(name = "inventory", schema = "{{schema}}", pkColumnNames = { "itemid" }) })
public class Item {

    @Id
    @Column(name = "itemid", length = 10, nullable = false)
    private String itemId;

    @Column(name = "listprice", precision = 10, scale = 2, nullable = true)
    private BigDecimal listPrice;

    @Column(name = "unitcost", precision = 10, scale = 2, nullable = true)
    private BigDecimal unitCost;

    @Column(name = "supplier", nullable = true)
    private int supplierId;

    @Column(name = "status", length = 2, nullable = true)
    private String status;

    @Column(name = "attr1", length = 80, nullable = true)
    private String attribute1;

    @Column(name = "attr2", length = 80, nullable = true)
    private String attribute2;

    @Column(name = "attr3", length = 80, nullable = true)
    private String attribute3;

    @Column(name = "attr4", length = 80, nullable = true)
    private String attribute4;

    @Column(name = "attr5", length = 80, nullable = true)
    private String attribute5;

    @Column(name = "qty", table = "inventory", nullable = false)
    private int quantity;

    @ManyToOne
    @JoinColumn(name = "productid", referencedColumnName = "productid", nullable = false)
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
    @Column(name = "orderid", nullable = false)
    private Integer orderId;

    @Id
    @Column(name = "LINENUM", nullable = false)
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
                && Objects.equals(orderId, other.lineNumber) == false
                ? false
                : obj instanceof LineItemId o
                    && Objects.equals(orderId, o.orderId)
                    && Objects.equals(lineNumber, o.lineNumber);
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
import jakarta.persistence.SecondaryTable;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "orders", schema = "{{schema}}", secondaryTables = {
        @SecondaryTable(name = "orderstatus", schema = "{{schema}}", pkColumnNames = { "orderid" }) })
public class Order {

    @Id
    @Column(name = "orderid", nullable = false)
    private Integer orderId;

    @Column(name = "userid", length = 80, nullable = false)
    private String username;

    @Column(name = "orderdate", nullable = false)
    private LocalDateTime orderDate;

    @Column(name = "shipaddr1", length = 80, nullable = false)
    private String shipAddress1;

    @Column(name = "shipaddr2", length = 80, nullable = true)
    private String shipAddress2;

    @Column(name = "shipcity", length = 80, nullable = false)
    private String shipCity;

    @Column(name = "shipstate", length = 80, nullable = false)
    private String shipState;

    @Column(name = "shipzip", length = 20, nullable = false)
    private String shipZip;

    @Column(name = "shipcountry", length = 20, nullable = false)
    private String shipCountry;

    @Column(name = "billaddr1", length = 80, nullable = false)
    private String billAddress1;

    @Column(name = "billaddr2", length = 80, nullable = true)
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

    @Column(name = "exprdate", length = 7, nullable = false)
    private String expiryDate;

    @Column(name = "cardtype", length = 80, nullable = false)
    private String cardType;

    @Column(name = "locale", length = 80, nullable = false)
    private String locale;

    @Column(name = "status", table = "orderstatus", length = 2, nullable = false)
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
    @Column(name = "productid", length = 10, nullable = false)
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
    @Column(name = "name", length = 30, nullable = false)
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
        return em.createQuery("""
                select a from Account a where a.username = :username
                """, Account.class)
                .setParameter("username", username);
    }
}
```

FILE: JpqlQuery.jpql | JpqlQuery
```jpql
select a from Account a where a.username = :username
```

FILE: GetAccountByUsernameAndPasswordQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAccountByUsernameAndPasswordQuery {

    public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username,
            String password) {
        return em.createQuery("""
                select a from Account a where a.username = :username and a.password = :password
                """, Account.class)
                .setParameter("username", username)
                .setParameter("password", password);
    }
}
```

FILE: JpqlQuery2.jpql | JpqlQuery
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
        return em.createQuery("""
                select c from Category c where c.categoryId = :categoryId
                """, Category.class)
                .setParameter("categoryId", categoryId);
    }
}
```

FILE: JpqlQuery3.jpql | JpqlQuery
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
        return em.createQuery("""
                select c from Category c
                """, Category.class);
    }
}
```

FILE: JpqlQuery4.jpql | JpqlQuery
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
        return em.createQuery("""
                select i from Item i inner join i.product p where p.productId = :productId
                """, Item.class)
                .setParameter("productId", productId);
    }
}
```

FILE: JpqlQuery5.jpql | JpqlQuery
```jpql
select i from Item i inner join i.product p where p.productId = :productId
```

FILE: GetItemQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetItemQuery {

    public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
        return em.createQuery("""
                select i from Item i inner join i.product p where i.itemId = :itemId
                """, Item.class)
                .setParameter("itemId", itemId);
    }
}
```

FILE: JpqlQuery6.jpql | JpqlQuery
```jpql
select i from Item i inner join i.product p where i.itemId = :itemId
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

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT INVENTORY.QTY AS value
FROM {{schema}}.INVENTORY AS INVENTORY
WHERE INVENTORY.ITEMID = @itemId
```

FILE: GetLineItemsByOrderIdQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetLineItemsByOrderIdQuery {

    public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
        return em.createQuery("""
                select l from LineItem l where l.orderId = :orderId
                """, LineItem.class)
                .setParameter("orderId", orderId);
    }
}
```

FILE: JpqlQuery7.jpql | JpqlQuery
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
        return em.createQuery("""
                select o from Order o where o.orderId = :orderId
                """, Order.class)
                .setParameter("orderId", orderId);
    }
}
```

FILE: JpqlQuery8.jpql | JpqlQuery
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
        return em.createQuery("""
                select o from Order o where o.username = :username order by o.orderDate
                """, Order.class)
                .setParameter("username", username);
    }
}
```

FILE: JpqlQuery9.jpql | JpqlQuery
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
        return em.createQuery("""
                select p from Product p where p.productId = :productId
                """, Product.class)
                .setParameter("productId", productId);
    }
}
```

FILE: JpqlQuery10.jpql | JpqlQuery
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
        return em.createQuery("""
                select p from Product p where p.categoryId = :categoryId
                """, Product.class)
                .setParameter("categoryId", categoryId);
    }
}
```

FILE: JpqlQuery11.jpql | JpqlQuery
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
        return em.createQuery("""
                select p from Product p where lower(p.name) like :keywords
                """, Product.class)
                .setParameter("keywords", keywords);
    }
}
```

FILE: JpqlQuery12.jpql | JpqlQuery
```jpql
select p from Product p where lower(p.name) like :keywords
```

FILE: GetSequenceQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetSequenceQuery {

    public static TypedQuery<Sequence> getSequence(EntityManager em, String name) {
        return em.createQuery("""
                select s from Sequence s where s.name = :name
                """, Sequence.class)
                .setParameter("name", name);
    }
}
```

FILE: JpqlQuery13.jpql | JpqlQuery
```jpql
select s from Sequence s where s.name = :name
```

REPORT:

```json
{
  "model": "not stated to me; no name or version of the model was supplied with this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Failure (Account, artifact JavaEntity): the program did not generate the entity because no single table holds its columns; it is generated here anyway. The input states no mapping for {{schema}}.signon, {{schema}}.profile and {{schema}}.bannerdata, so the entity is mapped with @Subselect to the very inner-joined select the source query getAccountByUsername reads, which is the only mapping that yields all seventeen properties of the input class.",
    "Convention (Account): the entity keeps the name 'account' and the schema '{{schema}}' in @Table for the table it is built on; the rows come from the @Subselect SQL text.",
    "Convention (Account.username): the source selects SIGNON.USERNAME; the entity reads {{schema}}.account.userid, which the inner join makes equal, and takes its length from signon.username (25).",
    "Incompleteness (AccountMapper.java, AccountMapper.xml): the input holds no SQL for insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, insertLineItem, insertOrder, insertOrderStatus, updateInventoryQuantity and updateSequence - the mapper interfaces name them, the XML files carry only selects - so nothing of them is translated.",
    "Convention (Item.quantity): {{schema}}.item has no quantity column; the property is mapped to {{schema}}.inventory.qty through a @SecondaryTable joined on itemid, which is the inner join the source query getItem makes. getItemListByProduct does not join inventory in the source, so it would return fewer rows than the source should an item have no inventory row; the test data is assumed to hold one inventory row for every item.",
    "Convention (Item.supplierId, attribute1..attribute5): the columns of {{schema}}.item are 'supplier' and 'attr1'..'attr5'; the program's names 'supplierId' and 'attribute1'..'attribute5' match no column and were corrected, or getItemListByProduct and getItem would name columns that do not exist.",
    "Convention (LineItem.total): the source computes it from the item and the quantity and no column holds it; the field is @Transient, or the query would name a column of that name.",
    "Convention (Order.status): {{schema}}.orders has no status column; the source reads the unqualified column STATUS of the inner-joined {{schema}}.orderstatus, so the property is mapped to orderstatus.status through a @SecondaryTable joined on orderid alone, which reproduces that inner join.",
    "Convention (Order): username, shipAddress1, shipAddress2, billAddress1, billAddress2 and expiryDate are mapped to userid, shipaddr1, shipaddr2, billaddr1, billaddr2 and exprdate, the column names of {{schema}}.orders; the program's names matched no column.",
    "Assumption (Order): the inner join to orderstatus is an inner join on orderid only, so an order with more than one orderstatus row would yield more than one row; the test data is assumed to hold one orderstatus row per order, as the source query of the input's own insertOrderStatus suggests.",
    "Assumption (Order.orderDate): the column is of type date and the property is LocalDateTime as in the input; it is read at midnight.",
    "Assumption (Account.listOption, Account.bannerOption): the columns mylistopt and banneropt are int and the properties are boolean as in the input; they are read as the driver reads an integer into a boolean, which is what the source query does as well.",
    "Convention (query getAccountByUsername, query getAccountByUsernameAndPassword, query getCategory, query getCategoryList, query getItemListByProduct, query getItem, query getLineItemsByOrderId, query getOrder, query getOrdersByUsername, query getProduct, query getProductListByCategory, query searchProductList, query getSequence): the program's queries selected single attributes, which returns a row of scalars and not the entity the source resultType names; they now select the entity, so each row is an instance of it read by its properties.",
    "Loss (queries of every mapper XML): the <cache/> element of each mapper - the second-level cache of the namespace - has no counterpart in the answer, and the caller's persistence unit carries no query cache; it was dropped.",
    "Loss (domain classes): the license headers, the javadoc, serialVersionUID, the toString overrides, the constructors that take CartItem and Cart, initOrder, addLineItem, getFormattedOrderDate, the calculateTotal side effects of the setters and the trimming of setCategoryId, setItemId and setProductId are not part of the data access and were not translated.",
    "Convention (package): the classes and the query files are in the namespace of the input, org.mybatis.jpetstore.domain, as the program's translation had them.",
    "Note: the caller runs no query named getSequence; it is translated from SequenceMapper.xml although the list of the queries it calls does not name it.",
    "Convention (query getInventoryQuantity): no entity maps {{schema}}.inventory for its own sake, and the query returns a projection, so it stays native SQL with the parameter of the source; the single selected column comes back as the row the caller reads."
  ]
}
```