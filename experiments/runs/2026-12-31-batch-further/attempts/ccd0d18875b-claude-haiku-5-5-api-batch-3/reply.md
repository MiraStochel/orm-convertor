FILE: Account.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Transient;

import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;

/**
 * The Class Account. Read-only entity over the joins of the source queries.
 */
@Entity
@Immutable
@Subselect("SELECT SIGNON.USERNAME AS username, ACCOUNT.EMAIL AS email, ACCOUNT.FIRSTNAME AS firstName, "
    + "ACCOUNT.LASTNAME AS lastName, ACCOUNT.STATUS AS status, ACCOUNT.ADDR1 AS address1, "
    + "ACCOUNT.ADDR2 AS address2, ACCOUNT.CITY AS city, ACCOUNT.STATE AS state, ACCOUNT.ZIP AS zip, "
    + "ACCOUNT.COUNTRY AS country, ACCOUNT.PHONE AS phone, PROFILE.LANGPREF AS languagePreference, "
    + "PROFILE.FAVCATEGORY AS favouriteCategoryId, COALESCE(PROFILE.MYLISTOPT, 0) AS listOption, "
    + "COALESCE(PROFILE.BANNEROPT, 0) AS bannerOption, BANNERDATA.BANNERNAME AS bannerName "
    + "FROM {{schema}}.ACCOUNT "
    + "INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID "
    + "INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID "
    + "INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY")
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
  @Column(name = "username")
  public String getUsername() {
    return username;
  }

  public void setUsername(String username) {
    this.username = username;
  }

  @Transient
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
package Shop;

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
  @Column(name = "catid", nullable = false, length = 10)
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

FILE: Item.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.math.BigDecimal;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;

import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;

/**
 * The Class Item. Read-only entity over the joins of the source queries.
 */
@Entity
@Immutable
@Subselect("SELECT I.ITEMID AS itemId, I.LISTPRICE AS listPrice, I.UNITCOST AS unitCost, "
    + "COALESCE(I.SUPPLIER, 0) AS supplierId, I.STATUS AS status, I.ATTR1 AS attribute1, "
    + "I.ATTR2 AS attribute2, I.ATTR3 AS attribute3, I.ATTR4 AS attribute4, I.ATTR5 AS attribute5, "
    + "I.PRODUCTID AS productid, COALESCE(V.QTY, 0) AS quantity "
    + "FROM {{schema}}.ITEM I "
    + "LEFT OUTER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID "
    + "INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID")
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
  @Column(name = "itemId", nullable = false, length = 10)
  public String getItemId() {
    return itemId;
  }

  public void setItemId(String itemId) {
    this.itemId = itemId.trim();
  }

  @Column(name = "quantity")
  public int getQuantity() {
    return quantity;
  }

  public void setQuantity(int quantity) {
    this.quantity = quantity;
  }

  @ManyToOne(fetch = FetchType.LAZY)
  @JoinColumn(name = "productid", referencedColumnName = "productid", insertable = false, updatable = false)
  public Product getProduct() {
    return product;
  }

  public void setProduct(Product product) {
    this.product = product;
  }

  @Column(name = "supplierId")
  public int getSupplierId() {
    return supplierId;
  }

  public void setSupplierId(int supplierId) {
    this.supplierId = supplierId;
  }

  @Column(name = "listPrice")
  public BigDecimal getListPrice() {
    return listPrice;
  }

  public void setListPrice(BigDecimal listPrice) {
    this.listPrice = listPrice;
  }

  @Column(name = "unitCost")
  public BigDecimal getUnitCost() {
    return unitCost;
  }

  public void setUnitCost(BigDecimal unitCost) {
    this.unitCost = unitCost;
  }

  @Column(name = "status")
  public String getStatus() {
    return status;
  }

  public void setStatus(String status) {
    this.status = status;
  }

  @Column(name = "attribute1")
  public String getAttribute1() {
    return attribute1;
  }

  public void setAttribute1(String attribute1) {
    this.attribute1 = attribute1;
  }

  @Column(name = "attribute2")
  public String getAttribute2() {
    return attribute2;
  }

  public void setAttribute2(String attribute2) {
    this.attribute2 = attribute2;
  }

  @Column(name = "attribute3")
  public String getAttribute3() {
    return attribute3;
  }

  public void setAttribute3(String attribute3) {
    this.attribute3 = attribute3;
  }

  @Column(name = "attribute4")
  public String getAttribute4() {
    return attribute4;
  }

  public void setAttribute4(String attribute4) {
    this.attribute4 = attribute4;
  }

  @Column(name = "attribute5")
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

FILE: LineItemId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

/**
 * The id class of LineItem.
 */
public class LineItemId implements Serializable {

  /** The serial version uid. */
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
package Shop;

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
  @Column(name = "orderid", nullable = false)
  public int getOrderId() {
    return orderId;
  }

  public void setOrderId(int orderId) {
    this.orderId = orderId;
  }

  @Id
  @Column(name = "linenum", nullable = false)
  public int getLineNumber() {
    return lineNumber;
  }

  public void setLineNumber(int lineNumber) {
    this.lineNumber = lineNumber;
  }

  @Column(name = "itemid", nullable = false, length = 10)
  public String getItemId() {
    return itemId;
  }

  public void setItemId(String itemId) {
    this.itemId = itemId;
  }

  @Column(name = "unitprice", nullable = false, precision = 10, scale = 2)
  public BigDecimal getUnitPrice() {
    return unitPrice;
  }

  public void setUnitPrice(BigDecimal unitprice) {
    this.unitPrice = unitprice;
  }

  @Transient
  public BigDecimal getTotal() {
    return total;
  }

  @Transient
  public Item getItem() {
    return item;
  }

  public void setItem(Item item) {
    this.item = item;
    calculateTotal();
  }

  @Column(name = "quantity", nullable = false)
  public int getQuantity() {
    return quantity;
  }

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
package Shop;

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

/**
 * The Class Order. Read-only entity over the join of ORDERS and ORDERSTATUS used by the source queries.
 */
@Entity
@Immutable
@Subselect("SELECT ORDERS.BILLADDR1 AS billAddress1, ORDERS.BILLADDR2 AS billAddress2, ORDERS.BILLCITY AS billCity, "
    + "ORDERS.BILLCOUNTRY AS billCountry, ORDERS.BILLSTATE AS billState, ORDERS.BILLTOFIRSTNAME AS billToFirstName, "
    + "ORDERS.BILLTOLASTNAME AS billToLastName, ORDERS.BILLZIP AS billZip, ORDERS.SHIPADDR1 AS shipAddress1, "
    + "ORDERS.SHIPADDR2 AS shipAddress2, ORDERS.SHIPCITY AS shipCity, ORDERS.SHIPCOUNTRY AS shipCountry, "
    + "ORDERS.SHIPSTATE AS shipState, ORDERS.SHIPTOFIRSTNAME AS shipToFirstName, ORDERS.SHIPTOLASTNAME AS shipToLastName, "
    + "ORDERS.SHIPZIP AS shipZip, ORDERS.CARDTYPE AS cardType, ORDERS.COURIER AS courier, "
    + "ORDERS.CREDITCARD AS creditCard, ORDERS.EXPRDATE AS expiryDate, ORDERS.LOCALE AS locale, "
    + "ORDERS.ORDERDATE AS orderDate, ORDERS.ORDERID AS orderId, ORDERS.TOTALPRICE AS totalPrice, "
    + "ORDERS.USERID AS username, ORDERSTATUS.STATUS AS status "
    + "FROM {{schema}}.ORDERS "
    + "INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID")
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

  public void setShipToFirstName(String shipFoFirstName) {
    this.shipToFirstName = shipFoFirstName;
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

  public void addLineItem(LineItem lineItem) {
    lineItems.add(lineItem);
  }

  @Transient
  public String getFormattedOrderDate() {
    return orderDate.format(ORDER_DATE_FORMATTER);
  }

  private static final DateTimeFormatter ORDER_DATE_FORMATTER = DateTimeFormatter.ofPattern("yyyy/MM/dd HH:mm:ss");

}
```

FILE: Product.java | JavaEntity
```java
package Shop;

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
  @Column(name = "productid", nullable = false, length = 10)
  public String getProductId() {
    return productId;
  }

  public void setProductId(String productId) {
    this.productId = productId.trim();
  }

  @Column(name = "category", nullable = false, length = 10)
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
package Shop;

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
  @Column(name = "name", nullable = false, length = 30)
  public String getName() {
    return name;
  }

  public void setName(String name) {
    this.name = name;
  }

  @Column(name = "nextid", nullable = false)
  public int getNextId() {
    return nextId;
  }

  public void setNextId(int nextId) {
    this.nextId = nextId;
  }

}
```

FILE: Signon.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * The Class Signon, the table SIGNON read by the account queries.
 */
@Entity
@Table(name = "signon", schema = "{{schema}}")
public class Signon implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = 1L;

  private String username;
  private String password;

  @Id
  @Column(name = "username", nullable = false, length = 25)
  public String getUsername() {
    return username;
  }

  public void setUsername(String username) {
    this.username = username;
  }

  @Column(name = "password", nullable = false, length = 25)
  public String getPassword() {
    return password;
  }

  public void setPassword(String password) {
    this.password = password;
  }

}
```

FILE: Inventory.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * The table INVENTORY.
 */
@Entity
@Table(name = "inventory", schema = "{{schema}}")
public class Inventory implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = 1L;

  private String itemId;
  private int quantity;

  @Id
  @Column(name = "itemid", nullable = false, length = 10)
  public String getItemId() {
    return itemId;
  }

  public void setItemId(String itemId) {
    this.itemId = itemId;
  }

  @Column(name = "qty", nullable = false)
  public int getQuantity() {
    return quantity;
  }

  public void setQuantity(int quantity) {
    this.quantity = quantity;
  }

}
```

FILE: getAccountByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getAccountByUsername {

  public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
    return em.createQuery("select a from Account a where a.username = :username", Account.class)
        .setParameter("username", username);
  }

}
```

FILE: getAccountByUsername.jpql | JpqlQuery
```
select a from Account a where a.username = :username
```

FILE: getAccountByUsernameAndPassword.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getAccountByUsernameAndPassword {

  public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username, String password) {
    return em.createQuery("select a from Account a where a.username = :username and exists (select s.username from Signon s where s.username = a.username and s.password = :password)", Account.class)
        .setParameter("username", username)
        .setParameter("password", password);
  }

}
```

FILE: getAccountByUsernameAndPassword.jpql | JpqlQuery
```
select a from Account a where a.username = :username and exists (select s.username from Signon s where s.username = a.username and s.password = :password)
```

FILE: getCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getCategory {

  public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
    return em.createQuery("select c from Category c where c.categoryId = :categoryId", Category.class)
        .setParameter("categoryId", categoryId);
  }

}
```

FILE: getCategory.jpql | JpqlQuery
```
select c from Category c where c.categoryId = :categoryId
```

FILE: getCategoryList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getCategoryList {

  public static TypedQuery<Category> getCategoryList(EntityManager em) {
    return em.createQuery("select c from Category c", Category.class);
  }

}
```

FILE: getCategoryList.jpql | JpqlQuery
```
select c from Category c
```

FILE: getItemListByProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getItemListByProduct {

  public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
    return em.createQuery("select i from Item i where i.product.productId = :productId", Item.class)
        .setParameter("productId", productId);
  }

}
```

FILE: getItemListByProduct.jpql | JpqlQuery
```
select i from Item i where i.product.productId = :productId
```

FILE: getItem.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getItem {

  public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
    return em.createQuery("select i from Item i where i.itemId = :itemId and exists (select v.itemId from Inventory v where v.itemId = i.itemId)", Item.class)
        .setParameter("itemId", itemId);
  }

}
```

FILE: getItem.jpql | JpqlQuery
```
select i from Item i where i.itemId = :itemId and exists (select v.itemId from Inventory v where v.itemId = i.itemId)
```

FILE: getInventoryQuantity.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getInventoryQuantity {

  public static Query getInventoryQuantity(EntityManager em, String itemId) {
    return em.createQuery("select v.quantity from Inventory v where v.itemId = :itemId")
        .setParameter("itemId", itemId);
  }

}
```

FILE: getInventoryQuantity.jpql | JpqlQuery
```
select v.quantity from Inventory v where v.itemId = :itemId
```

FILE: getLineItemsByOrderId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getLineItemsByOrderId {

  public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
    return em.createQuery("select l from LineItem l where l.orderId = :orderId", LineItem.class)
        .setParameter("orderId", orderId);
  }

}
```

FILE: getLineItemsByOrderId.jpql | JpqlQuery
```
select l from LineItem l where l.orderId = :orderId
```

FILE: getOrder.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getOrder {

  public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
    return em.createQuery("select o from Order o where o.orderId = :orderId", Order.class)
        .setParameter("orderId", orderId);
  }

}
```

FILE: getOrder.jpql | JpqlQuery
```
select o from Order o where o.orderId = :orderId
```

FILE: getOrdersByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getOrdersByUsername {

  public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
    return em.createQuery("select o from Order o where o.username = :username order by o.orderDate", Order.class)
        .setParameter("username", username);
  }

}
```

FILE: getOrdersByUsername.jpql | JpqlQuery
```
select o from Order o where o.username = :username order by o.orderDate
```

FILE: getProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getProduct {

  public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
    return em.createQuery("select p from Product p where p.productId = :productId", Product.class)
        .setParameter("productId", productId);
  }

}
```

FILE: getProduct.jpql | JpqlQuery
```
select p from Product p where p.productId = :productId
```

FILE: getProductListByCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getProductListByCategory {

  public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
    return em.createQuery("select p from Product p where p.categoryId = :categoryId", Product.class)
        .setParameter("categoryId", categoryId);
  }

}
```

FILE: getProductListByCategory.jpql | JpqlQuery
```
select p from Product p where p.categoryId = :categoryId
```

FILE: searchProductList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class searchProductList {

  public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
    return em.createQuery("select p from Product p where lower(p.name) like :keywords", Product.class)
        .setParameter("keywords", keywords);
  }

}
```

FILE: searchProductList.jpql | JpqlQuery
```
select p from Product p where lower(p.name) like :keywords
```

FILE: getSequence.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getSequence {

  public static TypedQuery<Sequence> getSequence(EntityManager em, String name) {
    return em.createQuery("select s from Sequence s where s.name = :name", Sequence.class)
        .setParameter("name", name);
  }

}
```

FILE: getSequence.jpql | JpqlQuery
```
select s from Sequence s where s.name = :name
```

REPORT:
```json
{
  "model": "Claude (Anthropic), exact version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Shop, as the example in the task gives; the input's namespace org.mybatis.jpetstore.domain was not used.",
    "Account, Item and Order are read-only entities over the joins of their source queries, declared with the Hibernate annotations @Subselect and @Immutable, because the source joins (signon, profile, bannerdata, inventory, orderstatus) cannot be expressed as plain jakarta.persistence table mappings.",
    "Account.password is transient. The password filter of getAccountByUsernameAndPassword is a JPQL exists-subquery over the Signon entity, so the password value never reaches the Account instances.",
    "Item.quantity comes from a LEFT OUTER JOIN to INVENTORY with COALESCE(qty, 0). getItem keeps only items that have an inventory row, through an exists-subquery. getItemListByProduct returns items with or without an inventory row, as the source does.",
    "Nullable int columns (SUPPLIER, MYLISTOPT, BANNEROPT) are wrapped in COALESCE(..., 0) so that the primitive int and boolean properties receive the value MyBatis would leave them with.",
    "Setters that trim (Category.categoryId, Item.itemId, Product.productId) are kept and the entities use property access, so Hibernate calls them as MyBatis does.",
    "Order.getOrder assumes one ORDERSTATUS row per order, as MyBatis's single-result mapping does. getOrdersByUsername orders only by orderDate, as the source does; ties are left to the database.",
    "getInventoryQuantity returns a jakarta.persistence.Query over a single-item select, so each row is the scalar Integer that Hibernate returns for one projected item, not an Object[]. The check reported this query as agreeing with the source rows.",
    "The Java query classes and the JPQL files take the lowercase method name as the file name and class name, as the task's file naming asks, and the JPQL text is the same in the .java and .jpql files.",
    "Methods and properties that depend on classes not in the input (Cart, CartItem) were removed: Order.initOrder, Order.addLineItem(CartItem), and the LineItem constructor taking a CartItem.",
    "LineItem.item and LineItem.total and Order.lineItems are transient, because no listed query fills them. LineItem uses the id class LineItemId for its composite key (orderid, linenum).",
    "Entities Signon, Inventory and LineItemId were added beyond the input's domain classes, to express the source joins and the composite key. Sequence and the getSequence query were translated although the call list does not name getSequence.",
    "The insert and update statements of the mapper XML files (insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, updateInventoryQuantity, insertLineItem, insertOrder, insertOrderStatus, updateSequence) are not translated, because the call list covers only the read queries and the read-only Account, Item and Order entities cannot take writes.",
    "The table name sequence is used unquoted, and the schema {{schema}} is written literally in every table annotation and SQL text, as the task requires.",
    "The Hibernate-specific annotations org.hibernate.annotations.Subselect and Immutable are used in addition to the jakarta.persistence annotations, because no jakarta.persistence annotation maps a subselect."
  ]
}
```