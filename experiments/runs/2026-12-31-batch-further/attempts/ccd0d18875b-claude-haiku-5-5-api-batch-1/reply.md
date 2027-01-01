FILE: Account.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;

import org.hibernate.annotations.Subselect;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;

@Entity
@Subselect("SELECT s.username AS username, s.password AS password, a.email AS email, a.firstname AS firstName, a.lastname AS lastName, a.status AS status, a.addr1 AS address1, a.addr2 AS address2, a.city AS city, a.state AS state, a.zip AS zip, a.country AS country, a.phone AS phone, p.favcategory AS favouriteCategoryId, p.langpref AS languagePreference, COALESCE(p.mylistopt, 0) AS listOption, COALESCE(p.banneropt, 0) AS bannerOption, b.bannername AS bannerName FROM {{schema}}.account a INNER JOIN {{schema}}.signon s ON s.username = a.userid INNER JOIN {{schema}}.profile p ON p.userid = a.userid INNER JOIN {{schema}}.bannerdata b ON b.favcategory = p.favcategory")
public class Account implements Serializable {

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
  @Column(name = "username")
  public String getUsername() {
    return username;
  }

  public void setUsername(String username) {
    this.username = username;
  }

  @Column(name = "password")
  public String getPassword() {
    return password;
  }

  public void setPassword(String password) {
    this.password = password;
  }

  @Column(name = "email")
  public String getEmail() {
    return email;
  }

  public void setEmail(String email) {
    this.email = email;
  }

  @Column(name = "firstName")
  public String getFirstName() {
    return firstName;
  }

  public void setFirstName(String firstName) {
    this.firstName = firstName;
  }

  @Column(name = "lastName")
  public String getLastName() {
    return lastName;
  }

  public void setLastName(String lastName) {
    this.lastName = lastName;
  }

  @Column(name = "status")
  public String getStatus() {
    return status;
  }

  public void setStatus(String status) {
    this.status = status;
  }

  @Column(name = "address1")
  public String getAddress1() {
    return address1;
  }

  public void setAddress1(String address1) {
    this.address1 = address1;
  }

  @Column(name = "address2")
  public String getAddress2() {
    return address2;
  }

  public void setAddress2(String address2) {
    this.address2 = address2;
  }

  @Column(name = "city")
  public String getCity() {
    return city;
  }

  public void setCity(String city) {
    this.city = city;
  }

  @Column(name = "state")
  public String getState() {
    return state;
  }

  public void setState(String state) {
    this.state = state;
  }

  @Column(name = "zip")
  public String getZip() {
    return zip;
  }

  public void setZip(String zip) {
    this.zip = zip;
  }

  @Column(name = "country")
  public String getCountry() {
    return country;
  }

  public void setCountry(String country) {
    this.country = country;
  }

  @Column(name = "phone")
  public String getPhone() {
    return phone;
  }

  public void setPhone(String phone) {
    this.phone = phone;
  }

  @Column(name = "favouriteCategoryId")
  public String getFavouriteCategoryId() {
    return favouriteCategoryId;
  }

  public void setFavouriteCategoryId(String favouriteCategoryId) {
    this.favouriteCategoryId = favouriteCategoryId;
  }

  @Column(name = "languagePreference")
  public String getLanguagePreference() {
    return languagePreference;
  }

  public void setLanguagePreference(String languagePreference) {
    this.languagePreference = languagePreference;
  }

  @Column(name = "listOption")
  public boolean isListOption() {
    return listOption;
  }

  public void setListOption(boolean listOption) {
    this.listOption = listOption;
  }

  @Column(name = "bannerOption")
  public boolean isBannerOption() {
    return bannerOption;
  }

  public void setBannerOption(boolean bannerOption) {
    this.bannerOption = bannerOption;
  }

  @Column(name = "bannerName")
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

@Entity
@Table(name = "category", schema = "{{schema}}")
public class Category implements Serializable {

  private String categoryId;
  private String name;
  private String description;

  @Id
  @Column(name = "catid", length = 10)
  public String getCategoryId() {
    return categoryId;
  }

  public void setCategoryId(String categoryId) {
    this.categoryId = categoryId.trim();
  }

  @Column(name = "name", length = 80)
  public String getName() {
    return name;
  }

  public void setName(String name) {
    this.name = name;
  }

  @Column(name = "descn", length = 255)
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

FILE: Inventory.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "inventory", schema = "{{schema}}")
public class Inventory implements Serializable {

  private String itemId;
  private int quantity;

  @Id
  @Column(name = "itemid", length = 10)
  public String getItemId() {
    return itemId;
  }

  public void setItemId(String itemId) {
    this.itemId = itemId;
  }

  @Column(name = "qty")
  public int getQuantity() {
    return quantity;
  }

  public void setQuantity(int quantity) {
    this.quantity = quantity;
  }

}
```

FILE: Item.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;
import java.math.BigDecimal;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.PrimaryKeyJoinColumn;
import jakarta.persistence.SecondaryTable;
import jakarta.persistence.Table;

@Entity
@Table(name = "item", schema = "{{schema}}")
@SecondaryTable(name = "inventory", schema = "{{schema}}", pkJoinColumns = @PrimaryKeyJoinColumn(name = "itemid", referencedColumnName = "itemid"))
public class Item implements Serializable {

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
  private Integer quantity;

  @Id
  @Column(name = "itemid", length = 10)
  public String getItemId() {
    return itemId;
  }

  public void setItemId(String itemId) {
    this.itemId = itemId.trim();
  }

  @Column(name = "qty", table = "inventory")
  public Integer getQuantity() {
    return quantity;
  }

  public void setQuantity(Integer quantity) {
    this.quantity = quantity;
  }

  @ManyToOne(fetch = FetchType.EAGER, optional = false)
  @JoinColumn(name = "productid", referencedColumnName = "productid", nullable = false)
  public Product getProduct() {
    return product;
  }

  public void setProduct(Product product) {
    this.product = product;
  }

  @Column(name = "supplier")
  public int getSupplierId() {
    return supplierId;
  }

  public void setSupplierId(int supplierId) {
    this.supplierId = supplierId;
  }

  @Column(name = "listprice", precision = 10, scale = 2)
  public BigDecimal getListPrice() {
    return listPrice;
  }

  public void setListPrice(BigDecimal listPrice) {
    this.listPrice = listPrice;
  }

  @Column(name = "unitcost", precision = 10, scale = 2)
  public BigDecimal getUnitCost() {
    return unitCost;
  }

  public void setUnitCost(BigDecimal unitCost) {
    this.unitCost = unitCost;
  }

  @Column(name = "status", length = 2)
  public String getStatus() {
    return status;
  }

  public void setStatus(String status) {
    this.status = status;
  }

  @Column(name = "attr1", length = 80)
  public String getAttribute1() {
    return attribute1;
  }

  public void setAttribute1(String attribute1) {
    this.attribute1 = attribute1;
  }

  @Column(name = "attr2", length = 80)
  public String getAttribute2() {
    return attribute2;
  }

  public void setAttribute2(String attribute2) {
    this.attribute2 = attribute2;
  }

  @Column(name = "attr3", length = 80)
  public String getAttribute3() {
    return attribute3;
  }

  public void setAttribute3(String attribute3) {
    this.attribute3 = attribute3;
  }

  @Column(name = "attr4", length = 80)
  public String getAttribute4() {
    return attribute4;
  }

  public void setAttribute4(String attribute4) {
    this.attribute4 = attribute4;
  }

  @Column(name = "attr5", length = 80)
  public String getAttribute5() {
    return attribute5;
  }

  public void setAttribute5(String attribute5) {
    this.attribute5 = attribute5;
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

@Entity
@Table(name = "lineitem", schema = "{{schema}}")
@IdClass(LineItemId.class)
public class LineItem implements Serializable {

  private int orderId;
  private int lineNumber;
  private int quantity;
  private String itemId;
  private BigDecimal unitPrice;
  private Item item;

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

  @Column(name = "itemid", length = 10)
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

  @Column(name = "unitprice", precision = 10, scale = 2)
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
    if (item == null || item.getListPrice() == null) {
      return null;
    }
    return item.getListPrice().multiply(new BigDecimal(quantity));
  }

}
```

FILE: LineItemId.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;
import java.util.Objects;

public class LineItemId implements Serializable {

  private int orderId;
  private int lineNumber;

  public LineItemId() {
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

FILE: Order.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

import org.hibernate.annotations.Subselect;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Transient;

@Entity
@Subselect("SELECT o.orderid AS orderId, o.userid AS username, o.orderdate AS orderDate, o.shipaddr1 AS shipAddress1, o.shipaddr2 AS shipAddress2, o.shipcity AS shipCity, o.shipstate AS shipState, o.shipzip AS shipZip, o.shipcountry AS shipCountry, o.billaddr1 AS billAddress1, o.billaddr2 AS billAddress2, o.billcity AS billCity, o.billstate AS billState, o.billzip AS billZip, o.billcountry AS billCountry, o.courier AS courier, o.totalprice AS totalPrice, o.billtofirstname AS billToFirstName, o.billtolastname AS billToLastName, o.shiptofirstname AS shipToFirstName, o.shiptolastname AS shipToLastName, o.creditcard AS creditCard, o.exprdate AS expiryDate, o.cardtype AS cardType, o.locale AS locale, s.status AS status FROM {{schema}}.orders o INNER JOIN {{schema}}.orderstatus s ON o.orderid = s.orderid")
public class Order implements Serializable {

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
  @Column(name = "orderId")
  public int getOrderId() {
    return orderId;
  }

  public void setOrderId(int orderId) {
    this.orderId = orderId;
  }

  @Column(name = "username")
  public String getUsername() {
    return username;
  }

  public void setUsername(String username) {
    this.username = username;
  }

  @Column(name = "orderDate")
  public LocalDateTime getOrderDate() {
    return orderDate;
  }

  public void setOrderDate(LocalDateTime orderDate) {
    this.orderDate = orderDate;
  }

  @Column(name = "shipAddress1")
  public String getShipAddress1() {
    return shipAddress1;
  }

  public void setShipAddress1(String shipAddress1) {
    this.shipAddress1 = shipAddress1;
  }

  @Column(name = "shipAddress2")
  public String getShipAddress2() {
    return shipAddress2;
  }

  public void setShipAddress2(String shipAddress2) {
    this.shipAddress2 = shipAddress2;
  }

  @Column(name = "shipCity")
  public String getShipCity() {
    return shipCity;
  }

  public void setShipCity(String shipCity) {
    this.shipCity = shipCity;
  }

  @Column(name = "shipState")
  public String getShipState() {
    return shipState;
  }

  public void setShipState(String shipState) {
    this.shipState = shipState;
  }

  @Column(name = "shipZip")
  public String getShipZip() {
    return shipZip;
  }

  public void setShipZip(String shipZip) {
    this.shipZip = shipZip;
  }

  @Column(name = "shipCountry")
  public String getShipCountry() {
    return shipCountry;
  }

  public void setShipCountry(String shipCountry) {
    this.shipCountry = shipCountry;
  }

  @Column(name = "billAddress1")
  public String getBillAddress1() {
    return billAddress1;
  }

  public void setBillAddress1(String billAddress1) {
    this.billAddress1 = billAddress1;
  }

  @Column(name = "billAddress2")
  public String getBillAddress2() {
    return billAddress2;
  }

  public void setBillAddress2(String billAddress2) {
    this.billAddress2 = billAddress2;
  }

  @Column(name = "billCity")
  public String getBillCity() {
    return billCity;
  }

  public void setBillCity(String billCity) {
    this.billCity = billCity;
  }

  @Column(name = "billState")
  public String getBillState() {
    return billState;
  }

  public void setBillState(String billState) {
    this.billState = billState;
  }

  @Column(name = "billZip")
  public String getBillZip() {
    return billZip;
  }

  public void setBillZip(String billZip) {
    this.billZip = billZip;
  }

  @Column(name = "billCountry")
  public String getBillCountry() {
    return billCountry;
  }

  public void setBillCountry(String billCountry) {
    this.billCountry = billCountry;
  }

  @Column(name = "courier")
  public String getCourier() {
    return courier;
  }

  public void setCourier(String courier) {
    this.courier = courier;
  }

  @Column(name = "totalPrice")
  public BigDecimal getTotalPrice() {
    return totalPrice;
  }

  public void setTotalPrice(BigDecimal totalPrice) {
    this.totalPrice = totalPrice;
  }

  @Column(name = "billToFirstName")
  public String getBillToFirstName() {
    return billToFirstName;
  }

  public void setBillToFirstName(String billToFirstName) {
    this.billToFirstName = billToFirstName;
  }

  @Column(name = "billToLastName")
  public String getBillToLastName() {
    return billToLastName;
  }

  public void setBillToLastName(String billToLastName) {
    this.billToLastName = billToLastName;
  }

  @Column(name = "shipToFirstName")
  public String getShipToFirstName() {
    return shipToFirstName;
  }

  public void setShipToFirstName(String shipToFirstName) {
    this.shipToFirstName = shipToFirstName;
  }

  @Column(name = "shipToLastName")
  public String getShipToLastName() {
    return shipToLastName;
  }

  public void setShipToLastName(String shipToLastName) {
    this.shipToLastName = shipToLastName;
  }

  @Column(name = "creditCard")
  public String getCreditCard() {
    return creditCard;
  }

  public void setCreditCard(String creditCard) {
    this.creditCard = creditCard;
  }

  @Column(name = "expiryDate")
  public String getExpiryDate() {
    return expiryDate;
  }

  public void setExpiryDate(String expiryDate) {
    this.expiryDate = expiryDate;
  }

  @Column(name = "cardType")
  public String getCardType() {
    return cardType;
  }

  public void setCardType(String cardType) {
    this.cardType = cardType;
  }

  @Column(name = "locale")
  public String getLocale() {
    return locale;
  }

  public void setLocale(String locale) {
    this.locale = locale;
  }

  @Column(name = "status")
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

@Entity
@Table(name = "product", schema = "{{schema}}")
public class Product implements Serializable {

  private String productId;
  private String categoryId;
  private String name;
  private String description;

  @Id
  @Column(name = "productid", length = 10)
  public String getProductId() {
    return productId;
  }

  public void setProductId(String productId) {
    this.productId = productId.trim();
  }

  @Column(name = "category", length = 10)
  public String getCategoryId() {
    return categoryId;
  }

  public void setCategoryId(String categoryId) {
    this.categoryId = categoryId;
  }

  @Column(name = "name", length = 80)
  public String getName() {
    return name;
  }

  public void setName(String name) {
    this.name = name;
  }

  @Column(name = "descn", length = 255)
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

FILE: Sequence.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "sequence", schema = "{{schema}}")
public class Sequence implements Serializable {

  private String name;
  private int nextId;

  public Sequence() {
  }

  public Sequence(String name, int nextId) {
    this.name = name;
    this.nextId = nextId;
  }

  @Id
  @Column(name = "name", length = 30)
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

FILE: GetAccountByUsername.jpql | JpqlQuery
```text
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
    return em.createQuery(
        "select a from Account a where a.username = :username and a.password = :password", Account.class)
        .setParameter("username", username)
        .setParameter("password", password);
  }

}
```

FILE: GetAccountByUsernameAndPassword.jpql | JpqlQuery
```text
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

FILE: GetCategory.jpql | JpqlQuery
```text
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

FILE: GetCategoryList.jpql | JpqlQuery
```text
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

FILE: GetItemListByProduct.jpql | JpqlQuery
```text
select i from Item i where i.product.productId = :productId
```

FILE: GetItem.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItem {

  public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
    return em.createQuery("select i from Item i where i.itemId = :itemId and i.quantity is not null", Item.class)
        .setParameter("itemId", itemId);
  }

}
```

FILE: GetItem.jpql | JpqlQuery
```text
select i from Item i where i.itemId = :itemId and i.quantity is not null
```

FILE: GetInventoryQuantity.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetInventoryQuantity {

  public static Query getInventoryQuantity(EntityManager em, String itemId) {
    return em.createQuery("select v.quantity as value from Inventory v where v.itemId = :itemId")
        .setParameter("itemId", itemId);
  }

}
```

FILE: GetInventoryQuantity.jpql | JpqlQuery
```text
select v.quantity as value from Inventory v where v.itemId = :itemId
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

FILE: GetLineItemsByOrderId.jpql | JpqlQuery
```text
select l from LineItem l where l.orderId = :orderId
```

FILE: GetOrder.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrder {

  public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
    return em.createQuery("select o from Order o where o.orderId = :orderId", Order.class)
        .setParameter("orderId", orderId);
  }

}
```

FILE: GetOrder.jpql | JpqlQuery
```text
select o from Order o where o.orderId = :orderId
```

FILE: GetOrdersByUsername.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrdersByUsername {

  public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
    return em.createQuery("select o from Order o where o.username = :username order by o.orderDate", Order.class)
        .setParameter("username", username);
  }

}
```

FILE: GetOrdersByUsername.jpql | JpqlQuery
```text
select o from Order o where o.username = :username order by o.orderDate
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

FILE: GetProduct.jpql | JpqlQuery
```text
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

FILE: GetProductListByCategory.jpql | JpqlQuery
```text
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

FILE: SearchProductList.jpql | JpqlQuery
```text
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

FILE: GetSequence.jpql | JpqlQuery
```text
select s from Sequence s where s.name = :name
```

REPORT:
```json
{
  "model": "Claude (Anthropic), exact version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is org.mybatis.jpetstore.domain, the namespace of the input, rather than the example package Shop.",
    "Account and Order are mapped with the Hibernate annotation @Subselect over the same joins as the MyBatis statements (account/signon/profile/bannerdata and orders/orderstatus), because a secondary table cannot join bannerdata through profile.favcategory and the orders join must keep MyBatis row semantics. The entities therefore carry no @Table; this is the one Hibernate-specific annotation used.",
    "Account.listOption and bannerOption read COALESCE(mylistopt/banneropt, 0), so a NULL flag gives false as MyBatis does for a primitive boolean.",
    "Item.quantity is an Integer on the secondary table inventory (left join), so items without an inventory row still load in getItemListByProduct; getItem keeps the MyBatis inner join with 'i.quantity is not null'.",
    "Item.supplierId stays a primitive int; it assumes SUPPLIER is not NULL in the test data, since MyBatis would give 0 for NULL where Hibernate would fail.",
    "Item.product is a mandatory EAGER ManyToOne on PRODUCTID, which replaces the inner join to PRODUCT; the foreign key fk_item_1 guarantees the row exists.",
    "Property access is used (annotations on getters) so that the trimming setters of Category, Item and Product still run when rows are hydrated, as in MyBatis.",
    "LineItemId is a separate public class in its own file, used as the @IdClass of LineItem over the composite key (orderid, linenum).",
    "The projection getInventoryQuantity returns the single column as a scalar row, not an Object[]; the check reported that it agrees with the source query.",
    "The JPQL keyword-like entity name Order is accepted by Hibernate as is; the check built the queries.",
    "Transient members LineItem.item, LineItem.total and Order.lineItems are not loaded by any query, as in the MyBatis result mapping; business methods of the input (initOrder, addLineItem, the LineItem constructor taking a CartItem, getFormattedOrderDate) are not translated because they depend on classes that are not in the input (Cart, CartItem) or are not mapping.",
    "The insert and update methods of the mapper interfaces (insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, insertLineItem, insertOrder, insertOrderStatus, updateInventoryQuantity, updateSequence) have no statement in the input XML, so they are not translated.",
    "SequenceMapper.getSequence is translated as GetSequence even though it is not in the list of queries the caller runs; its parameter keeps the name sequence and its name property is bound to :name.",
    "No SqlQuery file is written because every query is JPQL.",
    "The license headers of the input files are omitted from the translated files.",
    "The {{schema}} placeholder is written as is in @Table, @SecondaryTable and @Subselect texts."
  ]
}
```