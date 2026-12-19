FILE: Account.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;

import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;
import org.hibernate.annotations.Synchronize;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;

/**
 * Account, read through the joins of the source query: ACCOUNT with SIGNON, PROFILE and BANNERDATA.
 */
@Entity(name = "Account")
@Immutable
@Synchronize({ "account", "signon", "profile", "bannerdata" })
@Subselect("SELECT a.userid AS userid, a.email AS email, a.firstname AS firstname, "
    + "a.lastname AS lastname, a.status AS status, a.addr1 AS addr1, a.addr2 AS addr2, "
    + "a.city AS city, a.state AS state, a.zip AS zip, a.country AS country, a.phone AS phone, "
    + "g.password AS password, p.langpref AS langpref, p.favcategory AS favcategory, "
    + "p.mylistopt AS mylistopt, p.banneropt AS banneropt, b.bannername AS bannername "
    + "FROM [{{schema}}].account a "
    + "INNER JOIN [{{schema}}].signon g ON g.username = a.userid "
    + "INNER JOIN [{{schema}}].profile p ON p.userid = a.userid "
    + "INNER JOIN [{{schema}}].bannerdata b ON b.favcategory = p.favcategory")
public class Account implements Serializable {

  private static final long serialVersionUID = 8751282105532159742L;

  @Id
  @Column(name = "userid")
  private String username;
  @Column(name = "password")
  private String password;
  @Column(name = "email")
  private String email;
  @Column(name = "firstname")
  private String firstName;
  @Column(name = "lastname")
  private String lastName;
  @Column(name = "status")
  private String status;
  @Column(name = "addr1")
  private String address1;
  @Column(name = "addr2")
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
  @Column(name = "favcategory")
  private String favouriteCategoryId;
  @Column(name = "langpref")
  private String languagePreference;
  @Column(name = "mylistopt")
  private boolean listOption;
  @Column(name = "banneropt")
  private boolean bannerOption;
  @Column(name = "bannername")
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

  private static final long serialVersionUID = 3992469837058393712L;

  @Id
  @Column(name = "catid")
  private String categoryId;
  @Column(name = "name")
  private String name;
  @Column(name = "descn")
  private String description;

  public String getCategoryId() { return categoryId; }
  public void setCategoryId(String categoryId) { this.categoryId = categoryId.trim(); }

  public String getName() { return name; }
  public void setName(String name) { this.name = name; }

  public String getDescription() { return description; }
  public void setDescription(String description) { this.description = description; }

  @Override
  public String toString() {
    return getCategoryId();
  }

}
```

FILE: Item.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;
import java.math.BigDecimal;

import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;
import org.hibernate.annotations.Synchronize;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;

/**
 * Item, read through the joins of the source query getItem: ITEM with INVENTORY and PRODUCT.
 */
@Entity(name = "Item")
@Immutable
@Synchronize({ "item", "inventory", "product" })
@Subselect("SELECT i.itemid AS itemid, i.listprice AS listprice, i.unitcost AS unitcost, "
    + "i.supplier AS supplier, i.productid AS productid, i.status AS status, "
    + "i.attr1 AS attr1, i.attr2 AS attr2, i.attr3 AS attr3, i.attr4 AS attr4, i.attr5 AS attr5, "
    + "v.qty AS quantity "
    + "FROM [{{schema}}].item i "
    + "INNER JOIN [{{schema}}].inventory v ON v.itemid = i.itemid "
    + "INNER JOIN [{{schema}}].product p ON p.productid = i.productid")
public class Item implements Serializable {

  private static final long serialVersionUID = -2159121673445254631L;

  @Id
  @Column(name = "itemid")
  private String itemId;
  @Column(name = "listprice")
  private BigDecimal listPrice;
  @Column(name = "unitcost")
  private BigDecimal unitCost;
  @Column(name = "supplier")
  private int supplierId;
  @Column(name = "status")
  private String status;
  @Column(name = "attr1")
  private String attribute1;
  @Column(name = "attr2")
  private String attribute2;
  @Column(name = "attr3")
  private String attribute3;
  @Column(name = "attr4")
  private String attribute4;
  @Column(name = "attr5")
  private String attribute5;
  @ManyToOne(fetch = FetchType.EAGER)
  @JoinColumn(name = "productid", referencedColumnName = "productid")
  private Product product;
  @Column(name = "quantity")
  private int quantity;

  public String getItemId() { return itemId; }
  public void setItemId(String itemId) { this.itemId = itemId.trim(); }

  public int getQuantity() { return quantity; }
  public void setQuantity(int quantity) { this.quantity = quantity; }

  public Product getProduct() { return product; }
  public void setProduct(Product product) { this.product = product; }

  public int getSupplierId() { return supplierId; }
  public void setSupplierId(int supplierId) { this.supplierId = supplierId; }

  public BigDecimal getListPrice() { return listPrice; }
  public void setListPrice(BigDecimal listPrice) { this.listPrice = listPrice; }

  public BigDecimal getUnitCost() { return unitCost; }
  public void setUnitCost(BigDecimal unitCost) { this.unitCost = unitCost; }

  public String getStatus() { return status; }
  public void setStatus(String status) { this.status = status; }

  public String getAttribute1() { return attribute1; }
  public void setAttribute1(String attribute1) { this.attribute1 = attribute1; }

  public String getAttribute2() { return attribute2; }
  public void setAttribute2(String attribute2) { this.attribute2 = attribute2; }

  public String getAttribute3() { return attribute3; }
  public void setAttribute3(String attribute3) { this.attribute3 = attribute3; }

  public String getAttribute4() { return attribute4; }
  public void setAttribute4(String attribute4) { this.attribute4 = attribute4; }

  public String getAttribute5() { return attribute5; }
  public void setAttribute5(String attribute5) { this.attribute5 = attribute5; }

  @Override
  public String toString() {
    return "(" + getItemId() + "-" + getProduct().getProductId() + ")";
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
 * The Class LineItem.
 */
@Entity
@Table(name = "lineitem", schema = "{{schema}}")
@IdClass(LineItemKey.class)
public class LineItem implements Serializable {

  private static final long serialVersionUID = 6804536240033522156L;

  @Id
  @Column(name = "orderid")
  private int orderId;
  @Id
  @Column(name = "linenum")
  private int lineNumber;
  @Column(name = "quantity")
  private int quantity;
  @Column(name = "itemid")
  private String itemId;
  @Column(name = "unitprice")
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
  public void setUnitPrice(BigDecimal unitprice) { this.unitPrice = unitprice; }

  public BigDecimal getTotal() { return total; }

  public Item getItem() { return item; }
  public void setItem(Item item) {
    this.item = item;
    calculateTotal();
  }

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

FILE: LineItemKey.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;
import java.util.Objects;

/**
 * The identifier class of LineItem: order id and line number.
 */
public class LineItemKey implements Serializable {

  private static final long serialVersionUID = 1L;

  private int orderId;
  private int lineNumber;

  public LineItemKey() {
  }

  public LineItemKey(int orderId, int lineNumber) {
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
    if (!(o instanceof LineItemKey)) {
      return false;
    }
    LineItemKey that = (LineItemKey) o;
    return orderId == that.orderId && lineNumber == that.lineNumber;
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
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;

import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;
import org.hibernate.annotations.Synchronize;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Transient;

/**
 * Order, read through the join of the source queries: ORDERS with ORDERSTATUS.
 * The entity name is Orders, because ORDER is a reserved word of JPQL.
 */
@Entity(name = "Orders")
@Immutable
@Synchronize({ "orders", "orderstatus" })
@Subselect("SELECT o.orderid AS orderid, o.userid AS userid, o.orderdate AS orderdate, "
    + "o.shipaddr1 AS shipaddr1, o.shipaddr2 AS shipaddr2, o.shipcity AS shipcity, "
    + "o.shipstate AS shipstate, o.shipzip AS shipzip, o.shipcountry AS shipcountry, "
    + "o.billaddr1 AS billaddr1, o.billaddr2 AS billaddr2, o.billcity AS billcity, "
    + "o.billstate AS billstate, o.billzip AS billzip, o.billcountry AS billcountry, "
    + "o.courier AS courier, o.totalprice AS totalprice, "
    + "o.billtofirstname AS billtofirstname, o.billtolastname AS billtolastname, "
    + "o.shiptofirstname AS shiptofirstname, o.shiptolastname AS shiptolastname, "
    + "o.creditcard AS creditcard, o.exprdate AS exprdate, o.cardtype AS cardtype, "
    + "o.locale AS locale, s.status AS status "
    + "FROM [{{schema}}].orders o "
    + "INNER JOIN [{{schema}}].orderstatus s ON o.orderid = s.orderid")
public class Order implements Serializable {

  private static final long serialVersionUID = 6321792448424424931L;

  @Id
  @Column(name = "orderid")
  private int orderId;
  @Column(name = "userid")
  private String username;
  @Column(name = "orderdate")
  private LocalDateTime orderDate;
  @Column(name = "shipaddr1")
  private String shipAddress1;
  @Column(name = "shipaddr2")
  private String shipAddress2;
  @Column(name = "shipcity")
  private String shipCity;
  @Column(name = "shipstate")
  private String shipState;
  @Column(name = "shipzip")
  private String shipZip;
  @Column(name = "shipcountry")
  private String shipCountry;
  @Column(name = "billaddr1")
  private String billAddress1;
  @Column(name = "billaddr2")
  private String billAddress2;
  @Column(name = "billcity")
  private String billCity;
  @Column(name = "billstate")
  private String billState;
  @Column(name = "billzip")
  private String billZip;
  @Column(name = "billcountry")
  private String billCountry;
  @Column(name = "courier")
  private String courier;
  @Column(name = "totalprice")
  private BigDecimal totalPrice;
  @Column(name = "billtofirstname")
  private String billToFirstName;
  @Column(name = "billtolastname")
  private String billToLastName;
  @Column(name = "shiptofirstname")
  private String shipToFirstName;
  @Column(name = "shiptolastname")
  private String shipToLastName;
  @Column(name = "creditcard")
  private String creditCard;
  @Column(name = "exprdate")
  private String expiryDate;
  @Column(name = "cardtype")
  private String cardType;
  @Column(name = "locale")
  private String locale;
  @Column(name = "status")
  private String status;
  @Transient
  private List<LineItem> lineItems = new ArrayList<>();

  public int getOrderId() { return orderId; }
  public void setOrderId(int orderId) { this.orderId = orderId; }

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
  public void setShipToFirstName(String shipFoFirstName) { this.shipToFirstName = shipFoFirstName; }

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

  public void setLineItems(List<LineItem> lineItems) { this.lineItems = lineItems; }
  public List<LineItem> getLineItems() { return lineItems; }

  public void addLineItem(LineItem lineItem) {
    lineItems.add(lineItem);
  }

  public String getFormattedOrderDate() {
    return orderDate.format(ORDER_DATE_FORMATTER);
  }

  private static final DateTimeFormatter ORDER_DATE_FORMATTER = DateTimeFormatter.ofPattern("yyyy/MM/dd HH:mm:ss");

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

  private static final long serialVersionUID = -7492639752670189553L;

  @Id
  @Column(name = "productid")
  private String productId;
  @Column(name = "category")
  private String categoryId;
  @Column(name = "name")
  private String name;
  @Column(name = "descn")
  private String description;

  public String getProductId() { return productId; }
  public void setProductId(String productId) { this.productId = productId.trim(); }

  public String getCategoryId() { return categoryId; }
  public void setCategoryId(String categoryId) { this.categoryId = categoryId; }

  public String getName() { return name; }
  public void setName(String name) { this.name = name; }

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
 * The Class Sequence.
 */
@Entity
@Table(name = "sequence", schema = "{{schema}}")
public class Sequence implements Serializable {

  private static final long serialVersionUID = 8278780133180137281L;

  @Id
  @Column(name = "name")
  private String name;
  @Column(name = "nextid")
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

FILE: GetAccountByUsername.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsername {

  private static final String JPQL = "select a from Account a where a.username = :username";

  public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
    return em.createQuery(JPQL, Account.class).setParameter("username", username);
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

  private static final String JPQL = "select a from Account a where a.username = :username and a.password = :password";

  public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username, String password) {
    return em.createQuery(JPQL, Account.class)
        .setParameter("username", username)
        .setParameter("password", password);
  }

}
```

FILE: GetAccountByUsernameAndPassword.jpql | JpqlQuery
```text
select a from Account a where a.username = :username and a.password = :password
```

FILE: GetCategoryList.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategoryList {

  private static final String JPQL = "select c from Category c";

  public static TypedQuery<Category> getCategoryList(EntityManager em) {
    return em.createQuery(JPQL, Category.class);
  }

}
```

FILE: GetCategoryList.jpql | JpqlQuery
```text
select c from Category c
```

FILE: GetCategory.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategory {

  private static final String JPQL = "select c from Category c where c.categoryId = :categoryId";

  public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
    return em.createQuery(JPQL, Category.class).setParameter("categoryId", categoryId);
  }

}
```

FILE: GetCategory.jpql | JpqlQuery
```text
select c from Category c where c.categoryId = :categoryId
```

FILE: GetInventoryQuantity.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetInventoryQuantity {

  private static final String SQL = "SELECT QTY FROM [{{schema}}].inventory WHERE ITEMID = :itemId";

  public static Query getInventoryQuantity(EntityManager em, String itemId) {
    return em.createNativeQuery(SQL).setParameter("itemId", itemId);
  }

}
```

FILE: GetInventoryQuantity.sql | SqlQuery
```sql
SELECT QTY FROM [{{schema}}].inventory WHERE ITEMID = :itemId
```

FILE: GetItemListByProduct.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetItemListByProduct {

  private static final String SQL = "SELECT I.ITEMID AS itemid, I.LISTPRICE AS listprice, "
      + "I.UNITCOST AS unitcost, I.SUPPLIER AS supplier, I.PRODUCTID AS productid, I.STATUS AS status, "
      + "I.ATTR1 AS attr1, I.ATTR2 AS attr2, I.ATTR3 AS attr3, I.ATTR4 AS attr4, I.ATTR5 AS attr5, "
      + "CAST(0 AS int) AS quantity "
      + "FROM [{{schema}}].item I "
      + "INNER JOIN [{{schema}}].product P ON P.PRODUCTID = I.PRODUCTID "
      + "WHERE I.PRODUCTID = :productId";

  public static Query getItemListByProduct(EntityManager em, String productId) {
    return em.createNativeQuery(SQL, Item.class).setParameter("productId", productId);
  }

}
```

FILE: GetItemListByProduct.sql | SqlQuery
```sql
SELECT I.ITEMID AS itemid, I.LISTPRICE AS listprice,
    I.UNITCOST AS unitcost, I.SUPPLIER AS supplier, I.PRODUCTID AS productid, I.STATUS AS status,
    I.ATTR1 AS attr1, I.ATTR2 AS attr2, I.ATTR3 AS attr3, I.ATTR4 AS attr4, I.ATTR5 AS attr5,
    CAST(0 AS int) AS quantity
FROM [{{schema}}].item I
INNER JOIN [{{schema}}].product P ON P.PRODUCTID = I.PRODUCTID
WHERE I.PRODUCTID = :productId
```

FILE: GetItem.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItem {

  private static final String JPQL = "select i from Item i where i.itemId = :itemId";

  public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
    return em.createQuery(JPQL, Item.class).setParameter("itemId", itemId);
  }

}
```

FILE: GetItem.jpql | JpqlQuery
```text
select i from Item i where i.itemId = :itemId
```

FILE: GetLineItemsByOrderId.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetLineItemsByOrderId {

  private static final String JPQL = "select l from LineItem l where l.orderId = :orderId";

  public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
    return em.createQuery(JPQL, LineItem.class).setParameter("orderId", orderId);
  }

}
```

FILE: GetLineItemsByOrderId.jpql | JpqlQuery
```text
select l from LineItem l where l.orderId = :orderId
```

FILE: GetOrdersByUsername.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrdersByUsername {

  private static final String JPQL = "select o from Orders o where o.username = :username order by o.orderDate";

  public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
    return em.createQuery(JPQL, Order.class).setParameter("username", username);
  }

}
```

FILE: GetOrdersByUsername.jpql | JpqlQuery
```text
select o from Orders o where o.username = :username order by o.orderDate
```

FILE: GetOrder.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrder {

  private static final String JPQL = "select o from Orders o where o.orderId = :orderId";

  public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
    return em.createQuery(JPQL, Order.class).setParameter("orderId", orderId);
  }

}
```

FILE: GetOrder.jpql | JpqlQuery
```text
select o from Orders o where o.orderId = :orderId
```

FILE: GetProductListByCategory.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProductListByCategory {

  private static final String JPQL = "select p from Product p where p.categoryId = :categoryId";

  public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
    return em.createQuery(JPQL, Product.class).setParameter("categoryId", categoryId);
  }

}
```

FILE: GetProductListByCategory.jpql | JpqlQuery
```text
select p from Product p where p.categoryId = :categoryId
```

FILE: GetProduct.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProduct {

  private static final String JPQL = "select p from Product p where p.productId = :productId";

  public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
    return em.createQuery(JPQL, Product.class).setParameter("productId", productId);
  }

}
```

FILE: GetProduct.jpql | JpqlQuery
```text
select p from Product p where p.productId = :productId
```

FILE: SearchProductList.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class SearchProductList {

  private static final String JPQL = "select p from Product p where lower(p.name) like :keywords";

  public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
    return em.createQuery(JPQL, Product.class).setParameter("keywords", keywords);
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

  private static final String JPQL = "select s from Sequence s where s.name = :name";

  public static TypedQuery<Sequence> getSequence(EntityManager em, Sequence sequence) {
    return em.createQuery(JPQL, Sequence.class).setParameter("name", sequence.getName());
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
  "model": "Claude, made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package is org.mybatis.jpetstore.domain, the namespace of the input's domain classes; query classes are in the same package.",
    "Schema placeholder {{schema}} is written in every @Table, in the @Subselect texts and in the native SQL texts.",
    "Query classes are named by the PascalCase form of the query name (GetOrder.java, GetOrder.jpql); the method keeps the source name.",
    "Account, Item and Order are mapped with @Subselect (a Hibernate annotation, with @Immutable and @Synchronize), because the source queries join several tables and JPA alone cannot express the chained join ACCOUNT-PROFILE-BANNERDATA or the per-row join with ORDERSTATUS. The subselect carries the same inner joins as the MyBatis SQL, so the rows returned are the same; the filters are plain JPQL on the mapped attributes.",
    "Account.password is mapped from SIGNON, so getAccountByUsername also fills password, which the MyBatis result leaves null. The filter on password in getAccountByUsernameAndPassword needs this mapping. Row sets are the same.",
    "Item's subselect inner-joins INVENTORY and PRODUCT as getItem does. getItemListByProduct therefore runs as native SQL without the inventory join, and returns quantity 0 (CAST(0 AS int)), as the MyBatis result does.",
    "Native queries that return an entity (GetItemListByProduct) and native scalar queries (GetInventoryQuantity) return the raw jakarta.persistence.Query, not TypedQuery.",
    "GetInventoryQuantity is native SQL because INVENTORY has no entity; it returns Integer values for the int column.",
    "Entity name Orders is used for the class Order, because ORDER is a reserved word of JPQL; the class name is kept.",
    "Order.status comes from ORDERSTATUS. A join with several status rows yields several rows, as in MyBatis, but Hibernate returns one managed instance per order id within a persistence context, so repeated rows show the status of the first row loaded.",
    "LineItem is mapped to LINEITEM with a composite key through @IdClass(LineItemKey); LineItemKey is an extra class added to the output for that purpose.",
    "LineItem.item, LineItem.total and Order.lineItems are @Transient: the source queries never populate them.",
    "Order.initOrder, Order.addLineItem(CartItem) and the LineItem(int, CartItem) constructor are not translated: they depend on Cart and CartItem, which are not part of the input, and they are business logic rather than data access.",
    "The mapper write methods (updateInventoryQuantity, insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, insertLineItem, insertOrder, insertOrderStatus, updateSequence) are not translated, because the mapper documents leave their statements out.",
    "The boolean fields listOption and bannerOption read the int columns MYLISTOPT and BANNEROPT through the JDBC boolean read; a NULL reads as false.",
    "The LocalDateTime field orderDate reads the DATE column ORDERDATE as a timestamp at midnight.",
    "getSequence takes the Sequence object as parameter sequence and binds its name property to the JPQL parameter :name, as the source #{name} does.",
    "Setters that trim (Category, Item, Product) are kept; Hibernate uses field access, so they are not called on load.",
    "Entity fields are mapped with field access (the @Id annotations sit on fields).",
    "Javadoc and license headers are omitted from the translated files.",
    "Hibernate 7.4.5 with Jakarta Persistence 3.2 is assumed for the API used (createQuery, createNativeQuery, setParameter returning TypedQuery)."
  ]
}
```