FILE: Account.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;

import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;
import org.hibernate.annotations.Synchronize;

/**
 * The Class Account. Read-only entity over the join of ACCOUNT, SIGNON, PROFILE and BANNERDATA
 * with the same inner joins as the MyBatis select.
 */
@Entity
@Immutable
@Subselect("SELECT SIGNON.USERNAME, SIGNON.PASSWORD, ACCOUNT.EMAIL, ACCOUNT.FIRSTNAME, ACCOUNT.LASTNAME, "
    + "ACCOUNT.STATUS, ACCOUNT.ADDR1, ACCOUNT.ADDR2, ACCOUNT.CITY, ACCOUNT.STATE, ACCOUNT.ZIP, "
    + "ACCOUNT.COUNTRY, ACCOUNT.PHONE, PROFILE.FAVCATEGORY, PROFILE.LANGPREF, PROFILE.MYLISTOPT, "
    + "PROFILE.BANNEROPT, BANNERDATA.BANNERNAME "
    + "FROM {{schema}}.ACCOUNT "
    + "INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID "
    + "INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID "
    + "INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY")
@Synchronize({ "ACCOUNT", "SIGNON", "PROFILE", "BANNERDATA" })
public class Account implements Serializable {

  private static final long serialVersionUID = 8751282105532159742L;

  private String username;
  private String password;
  private String email;
  private String firstName;
  private String lastName;
  private String status;
  private String address1;
  private String address2;
  private String city;
  private String state;
  private String zip;
  private String country;
  private String phone;
  private String favouriteCategoryId;
  private String languagePreference;
  private boolean listOption;
  private boolean bannerOption;
  private String bannerName;

  @Id
  @Column(name = "USERNAME")
  public String getUsername() { return username; }

  public void setUsername(String username) { this.username = username; }

  @Column(name = "PASSWORD")
  public String getPassword() { return password; }

  public void setPassword(String password) { this.password = password; }

  @Column(name = "EMAIL")
  public String getEmail() { return email; }

  public void setEmail(String email) { this.email = email; }

  @Column(name = "FIRSTNAME")
  public String getFirstName() { return firstName; }

  public void setFirstName(String firstName) { this.firstName = firstName; }

  @Column(name = "LASTNAME")
  public String getLastName() { return lastName; }

  public void setLastName(String lastName) { this.lastName = lastName; }

  @Column(name = "STATUS")
  public String getStatus() { return status; }

  public void setStatus(String status) { this.status = status; }

  @Column(name = "ADDR1")
  public String getAddress1() { return address1; }

  public void setAddress1(String address1) { this.address1 = address1; }

  @Column(name = "ADDR2")
  public String getAddress2() { return address2; }

  public void setAddress2(String address2) { this.address2 = address2; }

  @Column(name = "CITY")
  public String getCity() { return city; }

  public void setCity(String city) { this.city = city; }

  @Column(name = "STATE")
  public String getState() { return state; }

  public void setState(String state) { this.state = state; }

  @Column(name = "ZIP")
  public String getZip() { return zip; }

  public void setZip(String zip) { this.zip = zip; }

  @Column(name = "COUNTRY")
  public String getCountry() { return country; }

  public void setCountry(String country) { this.country = country; }

  @Column(name = "PHONE")
  public String getPhone() { return phone; }

  public void setPhone(String phone) { this.phone = phone; }

  @Column(name = "FAVCATEGORY")
  public String getFavouriteCategoryId() { return favouriteCategoryId; }

  public void setFavouriteCategoryId(String favouriteCategoryId) { this.favouriteCategoryId = favouriteCategoryId; }

  @Column(name = "LANGPREF")
  public String getLanguagePreference() { return languagePreference; }

  public void setLanguagePreference(String languagePreference) { this.languagePreference = languagePreference; }

  @Column(name = "MYLISTOPT")
  public boolean isListOption() { return listOption; }

  public void setListOption(boolean listOption) { this.listOption = listOption; }

  @Column(name = "BANNEROPT")
  public boolean isBannerOption() { return bannerOption; }

  public void setBannerOption(boolean bannerOption) { this.bannerOption = bannerOption; }

  @Column(name = "BANNERNAME")
  public String getBannerName() { return bannerName; }

  public void setBannerName(String bannerName) { this.bannerName = bannerName; }

}
```

FILE: Category.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * The Class Category.
 */
@Entity
@Table(name = "CATEGORY", schema = "{{schema}}")
public class Category implements Serializable {

  private static final long serialVersionUID = 3992469837058393712L;

  private String categoryId;
  private String name;
  private String description;

  @Id
  @Column(name = "CATID")
  public String getCategoryId() { return categoryId; }

  public void setCategoryId(String categoryId) { this.categoryId = categoryId.trim(); }

  @Column(name = "NAME")
  public String getName() { return name; }

  public void setName(String name) { this.name = name; }

  @Column(name = "DESCN")
  public String getDescription() { return description; }

  public void setDescription(String description) { this.description = description; }

  @Override
  public String toString() {
    return getCategoryId();
  }

}
```

FILE: Inventory.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * The Class Inventory, mapped to the INVENTORY table.
 */
@Entity
@Table(name = "INVENTORY", schema = "{{schema}}")
public class Inventory implements Serializable {

  private static final long serialVersionUID = 1L;

  private String itemId;
  private int quantity;

  @Id
  @Column(name = "ITEMID")
  public String getItemId() { return itemId; }

  public void setItemId(String itemId) { this.itemId = itemId; }

  @Column(name = "QTY")
  public int getQuantity() { return quantity; }

  public void setQuantity(int quantity) { this.quantity = quantity; }

}
```

FILE: Item.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;
import java.math.BigDecimal;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;

import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;
import org.hibernate.annotations.Synchronize;

/**
 * The Class Item. Read-only entity over ITEM with the inner join to PRODUCT and the
 * inventory quantity (0 when no INVENTORY row exists).
 */
@Entity
@Immutable
@Subselect("SELECT I.ITEMID, I.LISTPRICE, I.UNITCOST, I.SUPPLIER, I.STATUS, I.ATTR1, I.ATTR2, I.ATTR3, "
    + "I.ATTR4, I.ATTR5, I.PRODUCTID, COALESCE(V.QTY, 0) AS QUANTITY "
    + "FROM {{schema}}.ITEM I "
    + "INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID "
    + "LEFT OUTER JOIN {{schema}}.INVENTORY V ON V.ITEMID = I.ITEMID")
@Synchronize({ "ITEM", "PRODUCT", "INVENTORY" })
public class Item implements Serializable {

  private static final long serialVersionUID = -2159121673445254631L;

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
  private Product product;
  private int quantity;

  @Id
  @Column(name = "ITEMID")
  public String getItemId() { return itemId; }

  public void setItemId(String itemId) { this.itemId = itemId.trim(); }

  @Column(name = "QUANTITY")
  public int getQuantity() { return quantity; }

  public void setQuantity(int quantity) { this.quantity = quantity; }

  @ManyToOne
  @JoinColumn(name = "PRODUCTID")
  public Product getProduct() { return product; }

  public void setProduct(Product product) { this.product = product; }

  @Column(name = "SUPPLIER")
  public int getSupplierId() { return supplierId; }

  public void setSupplierId(int supplierId) { this.supplierId = supplierId; }

  @Column(name = "LISTPRICE")
  public BigDecimal getListPrice() { return listPrice; }

  public void setListPrice(BigDecimal listPrice) { this.listPrice = listPrice; }

  @Column(name = "UNITCOST")
  public BigDecimal getUnitCost() { return unitCost; }

  public void setUnitCost(BigDecimal unitCost) { this.unitCost = unitCost; }

  @Column(name = "STATUS")
  public String getStatus() { return status; }

  public void setStatus(String status) { this.status = status; }

  @Column(name = "ATTR1")
  public String getAttribute1() { return attribute1; }

  public void setAttribute1(String attribute1) { this.attribute1 = attribute1; }

  @Column(name = "ATTR2")
  public String getAttribute2() { return attribute2; }

  public void setAttribute2(String attribute2) { this.attribute2 = attribute2; }

  @Column(name = "ATTR3")
  public String getAttribute3() { return attribute3; }

  public void setAttribute3(String attribute3) { this.attribute3 = attribute3; }

  @Column(name = "ATTR4")
  public String getAttribute4() { return attribute4; }

  public void setAttribute4(String attribute4) { this.attribute4 = attribute4; }

  @Column(name = "ATTR5")
  public String getAttribute5() { return attribute5; }

  public void setAttribute5(String attribute5) { this.attribute5 = attribute5; }

  @Override
  public String toString() {
    return "(" + getItemId() + "-" + getProduct().getProductId() + ")";
  }

}
```

FILE: LineItemId.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;
import java.util.Objects;

/**
 * The composite key of LineItem (ORDERID, LINENUM), used by @IdClass.
 */
public class LineItemId implements Serializable {

  private static final long serialVersionUID = 1L;

  private int orderId;
  private int lineNumber;

  public LineItemId() {
  }

  public LineItemId(int orderId, int lineNumber) {
    this.orderId = orderId;
    this.lineNumber = lineNumber;
  }

  public int getOrderId() { return orderId; }

  public void setOrderId(int orderId) { this.orderId = orderId; }

  public int getLineNumber() { return lineNumber; }

  public void setLineNumber(int lineNumber) { this.lineNumber = lineNumber; }

  @Override
  public boolean equals(Object o) {
    if (this == o) {
      return true;
    }
    if (!(o instanceof LineItemId)) {
      return false;
    }
    LineItemId other = (LineItemId) o;
    return orderId == other.orderId && lineNumber == other.lineNumber;
  }

  @Override
  public int hashCode() {
    return Objects.hash(orderId, lineNumber);
  }

}
```

FILE: LineItem.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Optional;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

/**
 * The Class LineItem, mapped to LINEITEM with the composite key (ORDERID, LINENUM).
 */
@Entity
@Table(name = "LINEITEM", schema = "{{schema}}")
@IdClass(LineItemId.class)
public class LineItem implements Serializable {

  private static final long serialVersionUID = 6804536240033522156L;

  private int orderId;
  private int lineNumber;
  private int quantity;
  private String itemId;
  private BigDecimal unitPrice;
  private Item item;
  private BigDecimal total;

  public LineItem() {
  }

  @Id
  @Column(name = "ORDERID")
  public int getOrderId() { return orderId; }

  public void setOrderId(int orderId) { this.orderId = orderId; }

  @Id
  @Column(name = "LINENUM")
  public int getLineNumber() { return lineNumber; }

  public void setLineNumber(int lineNumber) { this.lineNumber = lineNumber; }

  @Column(name = "ITEMID")
  public String getItemId() { return itemId; }

  public void setItemId(String itemId) { this.itemId = itemId; }

  @Column(name = "UNITPRICE")
  public BigDecimal getUnitPrice() { return unitPrice; }

  public void setUnitPrice(BigDecimal unitprice) { this.unitPrice = unitprice; }

  @Transient
  public BigDecimal getTotal() { return total; }

  @Transient
  public Item getItem() { return item; }

  public void setItem(Item item) {
    this.item = item;
    calculateTotal();
  }

  @Column(name = "QUANTITY")
  public int getQuantity() { return quantity; }

  public void setQuantity(int quantity) {
    this.quantity = quantity;
    calculateTotal();
  }

  private void calculateTotal() {
    total = Optional.ofNullable(item).map(Item::getListPrice).map(v -> v.multiply(new BigDecimal(quantity)))
        .orElse(null);
  }

}
```

FILE: Order.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Transient;

import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;
import org.hibernate.annotations.Synchronize;

/**
 * The Class Order. Entity name is Orders, because ORDER is a JPQL keyword. Read-only entity over
 * ORDERS joined with ORDERSTATUS, with the same inner join as the MyBatis select.
 */
@Entity(name = "Orders")
@Immutable
@Subselect("SELECT ORDERS.ORDERID, ORDERS.USERID, ORDERS.ORDERDATE, ORDERS.BILLADDR1, ORDERS.BILLADDR2, "
    + "ORDERS.BILLCITY, ORDERS.BILLCOUNTRY, ORDERS.BILLSTATE, ORDERS.BILLTOFIRSTNAME, ORDERS.BILLTOLASTNAME, "
    + "ORDERS.BILLZIP, ORDERS.SHIPADDR1, ORDERS.SHIPADDR2, ORDERS.SHIPCITY, ORDERS.SHIPCOUNTRY, "
    + "ORDERS.SHIPSTATE, ORDERS.SHIPTOFIRSTNAME, ORDERS.SHIPTOLASTNAME, ORDERS.SHIPZIP, ORDERS.CARDTYPE, "
    + "ORDERS.COURIER, ORDERS.CREDITCARD, ORDERS.EXPRDATE, ORDERS.LOCALE, ORDERS.TOTALPRICE, "
    + "ORDERSTATUS.STATUS "
    + "FROM {{schema}}.ORDERS "
    + "INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID")
@Synchronize({ "ORDERS", "ORDERSTATUS" })
public class Order implements Serializable {

  private static final long serialVersionUID = 6321792448424424931L;

  /** The Constant ORDER_DATE_FORMATTER. */
  private static final DateTimeFormatter ORDER_DATE_FORMATTER = DateTimeFormatter.ofPattern("yyyy/MM/dd HH:mm:ss");

  private int orderId;
  private String username;
  private LocalDateTime orderDate;
  private String shipAddress1;
  private String shipAddress2;
  private String shipCity;
  private String shipState;
  private String shipZip;
  private String shipCountry;
  private String billAddress1;
  private String billAddress2;
  private String billCity;
  private String billState;
  private String billZip;
  private String billCountry;
  private String courier;
  private BigDecimal totalPrice;
  private String billToFirstName;
  private String billToLastName;
  private String shipToFirstName;
  private String shipToLastName;
  private String creditCard;
  private String expiryDate;
  private String cardType;
  private String locale;
  private String status;
  private List<LineItem> lineItems = new ArrayList<>();

  @Id
  @Column(name = "ORDERID")
  public int getOrderId() { return orderId; }

  public void setOrderId(int orderId) { this.orderId = orderId; }

  @Column(name = "USERID")
  public String getUsername() { return username; }

  public void setUsername(String username) { this.username = username; }

  @Column(name = "ORDERDATE")
  public LocalDateTime getOrderDate() { return orderDate; }

  public void setOrderDate(LocalDateTime orderDate) { this.orderDate = orderDate; }

  @Column(name = "SHIPADDR1")
  public String getShipAddress1() { return shipAddress1; }

  public void setShipAddress1(String shipAddress1) { this.shipAddress1 = shipAddress1; }

  @Column(name = "SHIPADDR2")
  public String getShipAddress2() { return shipAddress2; }

  public void setShipAddress2(String shipAddress2) { this.shipAddress2 = shipAddress2; }

  @Column(name = "SHIPCITY")
  public String getShipCity() { return shipCity; }

  public void setShipCity(String shipCity) { this.shipCity = shipCity; }

  @Column(name = "SHIPSTATE")
  public String getShipState() { return shipState; }

  public void setShipState(String shipState) { this.shipState = shipState; }

  @Column(name = "SHIPZIP")
  public String getShipZip() { return shipZip; }

  public void setShipZip(String shipZip) { this.shipZip = shipZip; }

  @Column(name = "SHIPCOUNTRY")
  public String getShipCountry() { return shipCountry; }

  public void setShipCountry(String shipCountry) { this.shipCountry = shipCountry; }

  @Column(name = "BILLADDR1")
  public String getBillAddress1() { return billAddress1; }

  public void setBillAddress1(String billAddress1) { this.billAddress1 = billAddress1; }

  @Column(name = "BILLADDR2")
  public String getBillAddress2() { return billAddress2; }

  public void setBillAddress2(String billAddress2) { this.billAddress2 = billAddress2; }

  @Column(name = "BILLCITY")
  public String getBillCity() { return billCity; }

  public void setBillCity(String billCity) { this.billCity = billCity; }

  @Column(name = "BILLSTATE")
  public String getBillState() { return billState; }

  public void setBillState(String billState) { this.billState = billState; }

  @Column(name = "BILLZIP")
  public String getBillZip() { return billZip; }

  public void setBillZip(String billZip) { this.billZip = billZip; }

  @Column(name = "BILLCOUNTRY")
  public String getBillCountry() { return billCountry; }

  public void setBillCountry(String billCountry) { this.billCountry = billCountry; }

  @Column(name = "COURIER")
  public String getCourier() { return courier; }

  public void setCourier(String courier) { this.courier = courier; }

  @Column(name = "TOTALPRICE")
  public BigDecimal getTotalPrice() { return totalPrice; }

  public void setTotalPrice(BigDecimal totalPrice) { this.totalPrice = totalPrice; }

  @Column(name = "BILLTOFIRSTNAME")
  public String getBillToFirstName() { return billToFirstName; }

  public void setBillToFirstName(String billToFirstName) { this.billToFirstName = billToFirstName; }

  @Column(name = "BILLTOLASTNAME")
  public String getBillToLastName() { return billToLastName; }

  public void setBillToLastName(String billToLastName) { this.billToLastName = billToLastName; }

  @Column(name = "SHIPTOFIRSTNAME")
  public String getShipToFirstName() { return shipToFirstName; }

  public void setShipToFirstName(String shipFoFirstName) { this.shipToFirstName = shipFoFirstName; }

  @Column(name = "SHIPTOLASTNAME")
  public String getShipToLastName() { return shipToLastName; }

  public void setShipToLastName(String shipToLastName) { this.shipToLastName = shipToLastName; }

  @Column(name = "CREDITCARD")
  public String getCreditCard() { return creditCard; }

  public void setCreditCard(String creditCard) { this.creditCard = creditCard; }

  @Column(name = "EXPRDATE")
  public String getExpiryDate() { return expiryDate; }

  public void setExpiryDate(String expiryDate) { this.expiryDate = expiryDate; }

  @Column(name = "CARDTYPE")
  public String getCardType() { return cardType; }

  public void setCardType(String cardType) { this.cardType = cardType; }

  @Column(name = "LOCALE")
  public String getLocale() { return locale; }

  public void setLocale(String locale) { this.locale = locale; }

  @Column(name = "STATUS")
  public String getStatus() { return status; }

  public void setStatus(String status) { this.status = status; }

  @Transient
  public void setLineItems(List<LineItem> lineItems) { this.lineItems = lineItems; }

  @Transient
  public List<LineItem> getLineItems() { return lineItems; }

  public void addLineItem(LineItem lineItem) {
    lineItems.add(lineItem);
  }

  @Transient
  public String getFormattedOrderDate() {
    return orderDate.format(ORDER_DATE_FORMATTER);
  }

}
```

FILE: Product.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * The Class Product.
 */
@Entity
@Table(name = "PRODUCT", schema = "{{schema}}")
public class Product implements Serializable {

  private static final long serialVersionUID = -7492639752670189553L;

  private String productId;
  private String categoryId;
  private String name;
  private String description;

  @Id
  @Column(name = "PRODUCTID")
  public String getProductId() { return productId; }

  public void setProductId(String productId) { this.productId = productId.trim(); }

  @Column(name = "CATEGORY")
  public String getCategoryId() { return categoryId; }

  public void setCategoryId(String categoryId) { this.categoryId = categoryId; }

  @Column(name = "NAME")
  public String getName() { return name; }

  public void setName(String name) { this.name = name; }

  @Column(name = "DESCN")
  public String getDescription() { return description; }

  public void setDescription(String description) { this.description = description; }

  @Override
  public String toString() {
    return getName();
  }

}
```

FILE: Sequence.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * The Class Sequence, mapped to the SEQUENCE table.
 */
@Entity
@Table(name = "SEQUENCE", schema = "{{schema}}")
public class Sequence implements Serializable {

  private static final long serialVersionUID = 8278780133180137281L;

  private String name;
  private int nextId;

  public Sequence() {
  }

  public Sequence(String name, int nextId) {
    this.name = name;
    this.nextId = nextId;
  }

  @Id
  @Column(name = "NAME")
  public String getName() { return name; }

  public void setName(String name) { this.name = name; }

  @Column(name = "NEXTID")
  public int getNextId() { return nextId; }

  public void setNextId(int nextId) { this.nextId = nextId; }

}
```

FILE: getAccountByUsername.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getAccountByUsername {

  public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
    String jpql = """
        SELECT a FROM Account a WHERE a.username = :username
        """;
    TypedQuery<Account> query = em.createQuery(jpql, Account.class);
    query.setParameter("username", username);
    return query;
  }

}
```

FILE: getAccountByUsername.jpql | JpqlQuery
```jpql
SELECT a FROM Account a WHERE a.username = :username
```

FILE: getAccountByUsernameAndPassword.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getAccountByUsernameAndPassword {

  public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username, String password) {
    String jpql = """
        SELECT a FROM Account a WHERE a.username = :username AND a.password = :password
        """;
    TypedQuery<Account> query = em.createQuery(jpql, Account.class);
    query.setParameter("username", username);
    query.setParameter("password", password);
    return query;
  }

}
```

FILE: getAccountByUsernameAndPassword.jpql | JpqlQuery
```jpql
SELECT a FROM Account a WHERE a.username = :username AND a.password = :password
```

FILE: getCategory.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getCategory {

  public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
    String jpql = """
        SELECT c FROM Category c WHERE c.categoryId = :categoryId
        """;
    TypedQuery<Category> query = em.createQuery(jpql, Category.class);
    query.setParameter("categoryId", categoryId);
    return query;
  }

}
```

FILE: getCategory.jpql | JpqlQuery
```jpql
SELECT c FROM Category c WHERE c.categoryId = :categoryId
```

FILE: getCategoryList.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getCategoryList {

  public static TypedQuery<Category> getCategoryList(EntityManager em) {
    String jpql = """
        SELECT c FROM Category c
        """;
    return em.createQuery(jpql, Category.class);
  }

}
```

FILE: getCategoryList.jpql | JpqlQuery
```jpql
SELECT c FROM Category c
```

FILE: getItemListByProduct.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getItemListByProduct {

  public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
    String jpql = """
        SELECT i FROM Item i WHERE i.product.productId = :productId
        """;
    TypedQuery<Item> query = em.createQuery(jpql, Item.class);
    query.setParameter("productId", productId);
    return query;
  }

}
```

FILE: getItemListByProduct.jpql | JpqlQuery
```jpql
SELECT i FROM Item i WHERE i.product.productId = :productId
```

FILE: getItem.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getItem {

  public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
    String jpql = """
        SELECT i FROM Item i WHERE i.itemId = :itemId AND i.itemId IN (SELECT v.itemId FROM Inventory v)
        """;
    TypedQuery<Item> query = em.createQuery(jpql, Item.class);
    query.setParameter("itemId", itemId);
    return query;
  }

}
```

FILE: getItem.jpql | JpqlQuery
```jpql
SELECT i FROM Item i WHERE i.itemId = :itemId AND i.itemId IN (SELECT v.itemId FROM Inventory v)
```

FILE: getInventoryQuantity.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getInventoryQuantity {

  public static Query getInventoryQuantity(EntityManager em, String itemId) {
    String jpql = """
        SELECT v.quantity FROM Inventory v WHERE v.itemId = :itemId
        """;
    Query query = em.createQuery(jpql);
    query.setParameter("itemId", itemId);
    return query;
  }

}
```

FILE: getInventoryQuantity.jpql | JpqlQuery
```jpql
SELECT v.quantity FROM Inventory v WHERE v.itemId = :itemId
```

FILE: getLineItemsByOrderId.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getLineItemsByOrderId {

  public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
    String jpql = """
        SELECT l FROM LineItem l WHERE l.orderId = :orderId
        """;
    TypedQuery<LineItem> query = em.createQuery(jpql, LineItem.class);
    query.setParameter("orderId", orderId);
    return query;
  }

}
```

FILE: getLineItemsByOrderId.jpql | JpqlQuery
```jpql
SELECT l FROM LineItem l WHERE l.orderId = :orderId
```

FILE: getOrder.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getOrder {

  public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
    String jpql = """
        SELECT o FROM Orders o WHERE o.orderId = :orderId
        """;
    TypedQuery<Order> query = em.createQuery(jpql, Order.class);
    query.setParameter("orderId", orderId);
    return query;
  }

}
```

FILE: getOrder.jpql | JpqlQuery
```jpql
SELECT o FROM Orders o WHERE o.orderId = :orderId
```

FILE: getOrdersByUsername.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getOrdersByUsername {

  public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
    String jpql = """
        SELECT o FROM Orders o WHERE o.username = :username ORDER BY o.orderDate
        """;
    TypedQuery<Order> query = em.createQuery(jpql, Order.class);
    query.setParameter("username", username);
    return query;
  }

}
```

FILE: getOrdersByUsername.jpql | JpqlQuery
```jpql
SELECT o FROM Orders o WHERE o.username = :username ORDER BY o.orderDate
```

FILE: getProduct.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getProduct {

  public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
    String jpql = """
        SELECT p FROM Product p WHERE p.productId = :productId
        """;
    TypedQuery<Product> query = em.createQuery(jpql, Product.class);
    query.setParameter("productId", productId);
    return query;
  }

}
```

FILE: getProduct.jpql | JpqlQuery
```jpql
SELECT p FROM Product p WHERE p.productId = :productId
```

FILE: getProductListByCategory.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getProductListByCategory {

  public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
    String jpql = """
        SELECT p FROM Product p WHERE p.categoryId = :categoryId
        """;
    TypedQuery<Product> query = em.createQuery(jpql, Product.class);
    query.setParameter("categoryId", categoryId);
    return query;
  }

}
```

FILE: getProductListByCategory.jpql | JpqlQuery
```jpql
SELECT p FROM Product p WHERE p.categoryId = :categoryId
```

FILE: searchProductList.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class searchProductList {

  public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
    String jpql = """
        SELECT p FROM Product p WHERE lower(p.name) LIKE :keywords
        """;
    TypedQuery<Product> query = em.createQuery(jpql, Product.class);
    query.setParameter("keywords", keywords);
    return query;
  }

}
```

FILE: searchProductList.jpql | JpqlQuery
```jpql
SELECT p FROM Product p WHERE lower(p.name) LIKE :keywords
```

FILE: getSequence.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getSequence {

  public static TypedQuery<Sequence> getSequence(EntityManager em, String name) {
    String jpql = """
        SELECT s FROM Sequence s WHERE s.name = :name
        """;
    TypedQuery<Sequence> query = em.createQuery(jpql, Sequence.class);
    query.setParameter("name", name);
    return query;
  }

}
```

FILE: getSequence.jpql | JpqlQuery
```jpql
SELECT s FROM Sequence s WHERE s.name = :name
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: the input has namespace org.mybatis.jpetstore.domain for the entity classes, so every file uses that package instead of the example name Shop; the query files use the same package as the entities.",
    "Primary keys were not given in the input and were inferred from the MyBatis SQL and the usual JPetStore schema: ACCOUNT.USERID/SIGNON.USERNAME (Account id = USERNAME), CATEGORY.CATID, PRODUCT.PRODUCTID, ITEM.ITEMID, INVENTORY.ITEMID, LINEITEM (ORDERID, LINENUM), ORDERS.ORDERID, SEQUENCE.NAME.",
    "Account is a read-only @Subselect entity over ACCOUNT INNER JOIN SIGNON INNER JOIN PROFILE INNER JOIN BANNERDATA, reproducing the inner-join semantics of the MyBatis select. SIGNON.PASSWORD is exposed as the password property, so the password query can filter on it; the MyBatis result leaves password null, but password is not among the compared fields.",
    "Item is a read-only @Subselect entity over ITEM INNER JOIN PRODUCT with a LEFT OUTER JOIN to INVENTORY, quantity = COALESCE(QTY, 0). getItem adds the IN (SELECT ... FROM Inventory) filter to keep MyBatis's inner join on INVENTORY. getItemListByProduct therefore returns quantity from INVENTORY where MyBatis leaves it 0; quantity is not among its compared fields.",
    "Order is a read-only @Subselect entity over ORDERS INNER JOIN ORDERSTATUS, reproducing the MyBatis join. It is named Orders in JPQL (@Entity(name = \"Orders\")) because ORDER is a JPQL keyword; the Java class keeps the name Order. If an order has more than one ORDERSTATUS row, MyBatis returns one row per status row while Hibernate returns the same entity instance repeatedly with the status of its first row.",
    "getInventoryQuantity returns a Query whose rows are the scalar value of v.quantity, not Object[]: Hibernate returns a single selected item unwrapped. The source alias 'value' is not used because it is a reserved word in HQL/JPQL.",
    "Entity access is by property (annotations on getters), so the trimming setters of Category.categoryId, Product.productId and Item.itemId run as in MyBatis. These setters are not null-safe; the ids are primary keys and are never null.",
    "Read-only fields that the input does not load from the database are @Transient: Order.lineItems, Order.formattedOrderDate, LineItem.item and LineItem.total. MyBatis also leaves these unset in the listed queries.",
    "LineItemId is an extra public class needed for @IdClass on LineItem. It is not in the input.",
    "Order.initOrder, Order.addLineItem(CartItem) and the LineItem(int, CartItem) constructor were removed because they reference Cart and CartItem, which are not part of the input, so they could not compile.",
    "The insert, update and updateInventoryQuantity methods were not translated: they are not queries in the list given, and the input XML files contain no statements for them.",
    "getSequence is translated although it is not in the list of called queries, because its statement is in the input.",
    "Query class names equal the method names (as the file names require), so each Java file is named after its method and its class has the same name.",
    "The JPQL text is given inline in each Java file as a text block identical to the .jpql file.",
    "Columns of the input SQL are assumed to be NOT NULL where the Java type is a primitive (SUPPLIER, QUANTITY, LINENUM, ORDERID, NEXTID, QTY, MYLISTOPT, BANNEROPT).",
    "@Synchronize lists the unqualified table names; it affects only auto-flush and the read-only queries are unaffected.",
    "String parameters are bound as the JDBC driver sends them (nvarchar); the input's LIKE and lower() semantics are kept unchanged in searchProductList, and the caller passes the keyword pattern as the MyBatis caller does.",
    "All table references use the placeholder {{schema}} in annotations and SQL text."
  ]
}
```