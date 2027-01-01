FILE: Account.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;

import org.hibernate.annotations.Subselect;

/**
 * The Class Account. Read-only view over the joined account, signon, profile and bannerdata rows.
 */
@Entity
@Subselect("SELECT SIGNON.USERNAME AS username, ACCOUNT.EMAIL AS email, ACCOUNT.FIRSTNAME AS firstName, ACCOUNT.LASTNAME AS lastName, ACCOUNT.STATUS AS status, ACCOUNT.ADDR1 AS address1, ACCOUNT.ADDR2 AS address2, ACCOUNT.CITY AS city, ACCOUNT.STATE AS state, ACCOUNT.ZIP AS zip, ACCOUNT.COUNTRY AS country, ACCOUNT.PHONE AS phone, SIGNON.PASSWORD AS password, PROFILE.LANGPREF AS languagePreference, PROFILE.FAVCATEGORY AS favouriteCategoryId, COALESCE(PROFILE.MYLISTOPT, 0) AS listOption, COALESCE(PROFILE.BANNEROPT, 0) AS bannerOption, BANNERDATA.BANNERNAME AS bannerName FROM {{schema}}.ACCOUNT INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY")
public class Account implements Serializable {

  /** The serial version uid. */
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

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * The Class Category.
 */
@Entity
@Table(name = "category", schema = "{{schema}}")
public class Category implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = 3992469837058393712L;

  private String categoryId;
  private String name;
  private String description;

  @Id
  @Column(name = "catid")
  public String getCategoryId() {
    return categoryId;
  }

  public void setCategoryId(String categoryId) {
    this.categoryId = categoryId.trim();
  }

  @Column(name = "name")
  public String getName() {
    return name;
  }

  public void setName(String name) {
    this.name = name;
  }

  @Column(name = "descn")
  public String getDescription() {
    return description;
  }

  public void setDescription(String description) {
    this.description = description;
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
 * The inventory row of an item.
 */
@Entity
@Table(name = "inventory", schema = "{{schema}}")
public class Inventory implements Serializable {

  private static final long serialVersionUID = 1L;

  private String itemId;
  private int qty;

  @Id
  @Column(name = "itemid")
  public String getItemId() {
    return itemId;
  }

  public void setItemId(String itemId) {
    this.itemId = itemId;
  }

  @Column(name = "qty")
  public int getQty() {
    return qty;
  }

  public void setQty(int qty) {
    this.qty = qty;
  }

}
```

FILE: Item.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;
import java.math.BigDecimal;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;

import org.hibernate.annotations.Subselect;

/**
 * The Class Item. Read-only view over item, inventory and product rows; the quantity is 0 when no inventory row exists.
 */
@Entity
@Subselect("SELECT I.ITEMID AS itemId, I.PRODUCTID AS productId, I.LISTPRICE AS listPrice, I.UNITCOST AS unitCost, COALESCE(I.SUPPLIER, 0) AS supplierId, I.STATUS AS status, I.ATTR1 AS attribute1, I.ATTR2 AS attribute2, I.ATTR3 AS attribute3, I.ATTR4 AS attribute4, I.ATTR5 AS attribute5, COALESCE(V.QTY, 0) AS quantity FROM {{schema}}.ITEM I LEFT OUTER JOIN {{schema}}.INVENTORY V ON V.ITEMID = I.ITEMID INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID")
public class Item implements Serializable {

  /** The serial version uid. */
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
  public String getItemId() {
    return itemId;
  }

  public void setItemId(String itemId) {
    this.itemId = itemId.trim();
  }

  public int getQuantity() {
    return quantity;
  }

  public void setQuantity(int quantity) {
    this.quantity = quantity;
  }

  @ManyToOne
  @JoinColumn(name = "productId")
  public Product getProduct() {
    return product;
  }

  public void setProduct(Product product) {
    this.product = product;
  }

  public int getSupplierId() {
    return supplierId;
  }

  public void setSupplierId(int supplierId) {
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

}
```

FILE: LineItemId.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;
import java.util.Objects;

/**
 * The composite identifier of LineItem.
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

  public int getOrderId() {
    return orderId;
  }

  public void setOrderId(int orderId) {
    this.orderId = orderId;
  }

  public int getLineNumber() {
    return lineNumber;
  }

  public void setLineNumber(int lineNumber) {
    this.lineNumber = lineNumber;
  }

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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

/**
 * The Class LineItem.
 */
@Entity
@Table(name = "lineitem", schema = "{{schema}}")
@IdClass(LineItemId.class)
public class LineItem implements Serializable {

  /** The serial version uid. */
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
  @Column(name = "orderid")
  public int getOrderId() {
    return orderId;
  }

  public void setOrderId(int orderId) {
    this.orderId = orderId;
  }

  @Id
  @Column(name = "linenum")
  public int getLineNumber() {
    return lineNumber;
  }

  public void setLineNumber(int lineNumber) {
    this.lineNumber = lineNumber;
  }

  @Column(name = "itemid")
  public String getItemId() {
    return itemId;
  }

  public void setItemId(String itemId) {
    this.itemId = itemId;
  }

  @Column(name = "quantity")
  public int getQuantity() {
    return quantity;
  }

  public void setQuantity(int quantity) {
    this.quantity = quantity;
  }

  @Column(name = "unitprice")
  public BigDecimal getUnitPrice() {
    return unitPrice;
  }

  public void setUnitPrice(BigDecimal unitPrice) {
    this.unitPrice = unitPrice;
  }

  @Transient
  public Item getItem() {
    return item;
  }

  public void setItem(Item item) {
    this.item = item;
  }

  @Transient
  public BigDecimal getTotal() {
    return total;
  }

}
```

FILE: Order.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Transient;

import org.hibernate.annotations.Subselect;

/**
 * The Class Order. Read-only view over the orders and orderstatus rows. The entity is named PurchaseOrder in
 * queries because ORDER is a reserved word of the query language.
 */
@Entity(name = "PurchaseOrder")
@Subselect("SELECT ORDERS.ORDERID AS orderId, ORDERS.USERID AS username, ORDERS.ORDERDATE AS orderDate, ORDERS.SHIPADDR1 AS shipAddress1, ORDERS.SHIPADDR2 AS shipAddress2, ORDERS.SHIPCITY AS shipCity, ORDERS.SHIPSTATE AS shipState, ORDERS.SHIPZIP AS shipZip, ORDERS.SHIPCOUNTRY AS shipCountry, ORDERS.BILLADDR1 AS billAddress1, ORDERS.BILLADDR2 AS billAddress2, ORDERS.BILLCITY AS billCity, ORDERS.BILLSTATE AS billState, ORDERS.BILLZIP AS billZip, ORDERS.BILLCOUNTRY AS billCountry, ORDERS.COURIER AS courier, ORDERS.TOTALPRICE AS totalPrice, ORDERS.BILLTOFIRSTNAME AS billToFirstName, ORDERS.BILLTOLASTNAME AS billToLastName, ORDERS.SHIPTOFIRSTNAME AS shipToFirstName, ORDERS.SHIPTOLASTNAME AS shipToLastName, ORDERS.CREDITCARD AS creditCard, ORDERS.EXPRDATE AS expiryDate, ORDERS.CARDTYPE AS cardType, ORDERS.LOCALE AS locale, ORDERSTATUS.STATUS AS status FROM {{schema}}.ORDERS INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID")
public class Order implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = 6321792448424424931L;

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
  public int getOrderId() {
    return orderId;
  }

  public void setOrderId(int orderId) {
    this.orderId = orderId;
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

  @Transient
  public List<LineItem> getLineItems() {
    return lineItems;
  }

  public void setLineItems(List<LineItem> lineItems) {
    this.lineItems = lineItems;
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
@Table(name = "product", schema = "{{schema}}")
public class Product implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = -7492639752670189553L;

  private String productId;
  private String categoryId;
  private String name;
  private String description;

  @Id
  @Column(name = "productid")
  public String getProductId() {
    return productId;
  }

  public void setProductId(String productId) {
    this.productId = productId.trim();
  }

  @Column(name = "category")
  public String getCategoryId() {
    return categoryId;
  }

  public void setCategoryId(String categoryId) {
    this.categoryId = categoryId;
  }

  @Column(name = "name")
  public String getName() {
    return name;
  }

  public void setName(String name) {
    this.name = name;
  }

  @Column(name = "descn")
  public String getDescription() {
    return description;
  }

  public void setDescription(String description) {
    this.description = description;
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
 * The Class Sequence.
 */
@Entity
@Table(name = "sequence", schema = "{{schema}}")
public class Sequence implements Serializable {

  /** The serial version uid. */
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
  @Column(name = "name")
  public String getName() {
    return name;
  }

  public void setName(String name) {
    this.name = name;
  }

  @Column(name = "nextid")
  public int getNextId() {
    return nextId;
  }

  public void setNextId(int nextId) {
    this.nextId = nextId;
  }

}
```

FILE: GetAccountByUsername.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsername {

  public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
    return em.createQuery("select a from Account a where a.username = :username", Account.class)
        .setParameter("username", username);
  }

}
```

FILE: getAccountByUsername.jpql | JpqlQuery
```jpql
select a from Account a where a.username = :username
```

FILE: GetAccountByUsernameAndPassword.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsernameAndPassword {

  public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username,
      String password) {
    return em
        .createQuery("select a from Account a where a.username = :username and a.password = :password", Account.class)
        .setParameter("username", username)
        .setParameter("password", password);
  }

}
```

FILE: getAccountByUsernameAndPassword.jpql | JpqlQuery
```jpql
select a from Account a where a.username = :username and a.password = :password
```

FILE: GetCategory.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategory {

  public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
    return em.createQuery("select c from Category c where c.categoryId = :categoryId", Category.class)
        .setParameter("categoryId", categoryId);
  }

}
```

FILE: getCategory.jpql | JpqlQuery
```jpql
select c from Category c where c.categoryId = :categoryId
```

FILE: GetCategoryList.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategoryList {

  public static TypedQuery<Category> getCategoryList(EntityManager em) {
    return em.createQuery("select c from Category c", Category.class);
  }

}
```

FILE: getCategoryList.jpql | JpqlQuery
```jpql
select c from Category c
```

FILE: GetItemListByProduct.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItemListByProduct {

  public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
    return em.createQuery("select i from Item i where i.product.productId = :productId", Item.class)
        .setParameter("productId", productId);
  }

}
```

FILE: getItemListByProduct.jpql | JpqlQuery
```jpql
select i from Item i where i.product.productId = :productId
```

FILE: GetItem.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItem {

  public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
    return em.createQuery(
        "select i from Item i where i.itemId = :itemId and exists (select v from Inventory v where v.itemId = i.itemId)",
        Item.class).setParameter("itemId", itemId);
  }

}
```

FILE: getItem.jpql | JpqlQuery
```jpql
select i from Item i where i.itemId = :itemId and exists (select v from Inventory v where v.itemId = i.itemId)
```

FILE: GetInventoryQuantity.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetInventoryQuantity {

  public static Query getInventoryQuantity(EntityManager em, String itemId) {
    return em.createQuery("select v.qty from Inventory v where v.itemId = :itemId", Object[].class)
        .setParameter("itemId", itemId);
  }

}
```

FILE: getInventoryQuantity.jpql | JpqlQuery
```jpql
select v.qty from Inventory v where v.itemId = :itemId
```

FILE: GetLineItemsByOrderId.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetLineItemsByOrderId {

  public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
    return em.createQuery("select l from LineItem l where l.orderId = :orderId", LineItem.class)
        .setParameter("orderId", orderId);
  }

}
```

FILE: getLineItemsByOrderId.jpql | JpqlQuery
```jpql
select l from LineItem l where l.orderId = :orderId
```

FILE: GetOrder.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrder {

  public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
    return em.createQuery("select o from PurchaseOrder o where o.orderId = :orderId", Order.class)
        .setParameter("orderId", orderId);
  }

}
```

FILE: getOrder.jpql | JpqlQuery
```jpql
select o from PurchaseOrder o where o.orderId = :orderId
```

FILE: GetOrdersByUsername.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrdersByUsername {

  public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
    return em.createQuery("select o from PurchaseOrder o where o.username = :username order by o.orderDate", Order.class)
        .setParameter("username", username);
  }

}
```

FILE: getOrdersByUsername.jpql | JpqlQuery
```jpql
select o from PurchaseOrder o where o.username = :username order by o.orderDate
```

FILE: GetProduct.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProduct {

  public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
    return em.createQuery("select p from Product p where p.productId = :productId", Product.class)
        .setParameter("productId", productId);
  }

}
```

FILE: getProduct.jpql | JpqlQuery
```jpql
select p from Product p where p.productId = :productId
```

FILE: GetProductListByCategory.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProductListByCategory {

  public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
    return em.createQuery("select p from Product p where p.categoryId = :categoryId", Product.class)
        .setParameter("categoryId", categoryId);
  }

}
```

FILE: getProductListByCategory.jpql | JpqlQuery
```jpql
select p from Product p where p.categoryId = :categoryId
```

FILE: SearchProductList.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class SearchProductList {

  public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
    return em.createQuery("select p from Product p where lower(p.name) like :keywords", Product.class)
        .setParameter("keywords", keywords);
  }

}
```

FILE: searchProductList.jpql | JpqlQuery
```jpql
select p from Product p where lower(p.name) like :keywords
```

FILE: GetSequence.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetSequence {

  public static TypedQuery<Sequence> getSequence(EntityManager em, Sequence sequence) {
    return em.createQuery("select s from Sequence s where s.name = :name", Sequence.class)
        .setParameter("name", sequence.getName());
  }

}
```

FILE: getSequence.jpql | JpqlQuery
```jpql
select s from Sequence s where s.name = :name
```

REPORT:
```json
{
  "model": "Claude (Anthropic model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package is org.mybatis.jpetstore.domain, the namespace of the input, used for entities and query classes alike.",
    "Account, Order and Item are read-only @Subselect entities (Hibernate annotation) that reproduce the MyBatis joins: Account joins account, signon, profile and bannerdata; Order joins orders and orderstatus; Item joins item, product and a LEFT JOIN to inventory.",
    "Item.quantity is COALESCE(qty, 0); getItem adds an EXISTS on inventory to keep the source's inner join. Nullable columns mapped to primitives (item.supplier, profile.mylistopt, profile.banneropt) are wrapped in COALESCE to 0, matching MyBatis, which leaves the primitive at its default.",
    "Order is named PurchaseOrder in JPQL because ORDER is a reserved word; the Java class keeps the name Order.",
    "Order assumes one orderstatus row per order; with several, the source returns one row per status row, which this mapping does not reproduce.",
    "getOrder is assumed to match at most one row, as the MyBatis single-object mapping requires.",
    "getInventoryQuantity returns Object[] rows through createQuery(jpql, Object[].class) with a single selected item; the check reported agreement.",
    "Entities use property access (annotations on getters) so that the trimming setters of Category, Item and Product run on load, as the MyBatis setters do.",
    "LineItem has a composite key via @IdClass(LineItemId); its item and total properties are @Transient and are not filled, as in the MyBatis rows.",
    "Non-persistence methods of the input classes (Order.initOrder, addLineItem, getFormattedOrderDate; LineItem constructor with CartItem, calculateTotal; toString methods) were omitted because they depend on Cart and CartItem, which are outside the translated set.",
    "Insert and update methods of the mapper interfaces have no SQL in the XML files and are not translated. getSequence is translated although it is not in the caller's list of queries.",
    "Table names follow the schema placeholder {{schema}} in every table annotation and SQL text; no table is created or altered."
  ]
}
```