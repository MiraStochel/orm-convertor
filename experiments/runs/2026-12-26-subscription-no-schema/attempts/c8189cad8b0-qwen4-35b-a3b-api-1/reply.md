FILE: Account.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

import java.io.Serializable;

/**
 * The Class Account.
 *
 * <p>Mapped to the ACCOUNT table of the schema. The columns that the source query reads from
 * SIGNON, PROFILE and BANNERDATA are not columns of ACCOUNT; they are put into the entity by
 * the constructor expressions of the account queries and are therefore transient.</p>
 */
@Entity
@Table(name = "ACCOUNT", schema = "{{schema}}")
public class Account implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = 8751282105532159742L;

  /** The username (ACCOUNT.USERID, the same value as SIGNON.USERNAME). */
  @Id
  @Column(name = "USERID")
  private String username;

  /** The password (SIGNON.PASSWORD, not a column of ACCOUNT). */
  @Transient
  private String password;

  /** The email. */
  @Column(name = "EMAIL")
  private String email;

  /** The first name. */
  @Column(name = "FIRSTNAME")
  private String firstName;

  /** The last name. */
  @Column(name = "LASTNAME")
  private String lastName;

  /** The status. */
  @Column(name = "STATUS")
  private String status;

  /** The address1. */
  @Column(name = "ADDR1")
  private String address1;

  /** The address2. */
  @Column(name = "ADDR2")
  private String address2;

  /** The city. */
  @Column(name = "CITY")
  private String city;

  /** The state. */
  @Column(name = "STATE")
  private String state;

  /** The zip. */
  @Column(name = "ZIP")
  private String zip;

  /** The country. */
  @Column(name = "COUNTRY")
  private String country;

  /** The phone. */
  @Column(name = "PHONE")
  private String phone;

  /** The favourite category id (PROFILE.FAVCATEGORY). */
  @Transient
  private String favouriteCategoryId;

  /** The language preference (PROFILE.LANGPREF). */
  @Transient
  private String languagePreference;

  /** The list option (PROFILE.MYLISTOPT). */
  @Transient
  private boolean listOption;

  /** The banner option (PROFILE.BANNEROPT). */
  @Transient
  private boolean bannerOption;

  /** The banner name (BANNERDATA.BANNERNAME). */
  @Transient
  private String bannerName;

  /**
   * Instantiates a new account.
   */
  public Account() {
  }

  /**
   * Instantiates a new account, used by the JPQL constructor expressions of the account queries.
   */
  public Account(String username, String email, String firstName, String lastName, String status, String address1,
      String address2, String city, String state, String zip, String country, String phone,
      String languagePreference, String favouriteCategoryId, boolean listOption, boolean bannerOption,
      String bannerName) {
    this.username = username;
    this.email = email;
    this.firstName = firstName;
    this.lastName = lastName;
    this.status = status;
    this.address1 = address1;
    this.address2 = address2;
    this.city = city;
    this.state = state;
    this.zip = zip;
    this.country = country;
    this.phone = phone;
    this.languagePreference = languagePreference;
    this.favouriteCategoryId = favouriteCategoryId;
    this.listOption = listOption;
    this.bannerOption = bannerOption;
    this.bannerName = bannerName;
  }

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
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

import java.io.Serializable;

/**
 * The Class Category.
 */
@Entity
@Table(name = "CATEGORY", schema = "{{schema}}")
public class Category implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = 3992469837058393712L;

  /** The category id. */
  @Id
  @Column(name = "CATID")
  private String categoryId;

  /** The name. */
  @Column(name = "NAME")
  private String name;

  /** The description. */
  @Column(name = "DESCN")
  private String description;

  public Category() {
  }

  public String getCategoryId() {
    return categoryId;
  }

  public void setCategoryId(String categoryId) {
    this.categoryId = categoryId.trim();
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

FILE: Item.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

import java.io.Serializable;
import java.math.BigDecimal;

/**
 * The Class Item.
 *
 * <p>Mapped to the ITEM table. The quantity is read from the INVENTORY table by the item query
 * and is therefore transient.</p>
 */
@Entity
@Table(name = "ITEM", schema = "{{schema}}")
public class Item implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = -2159121673445254631L;

  /** The item id. */
  @Id
  @Column(name = "ITEMID")
  private String itemId;

  /** The list price. */
  @Column(name = "LISTPRICE")
  private BigDecimal listPrice;

  /** The unit cost. */
  @Column(name = "UNITCOST")
  private BigDecimal unitCost;

  /** The supplier id. */
  @Column(name = "SUPPLIER")
  private int supplierId;

  /** The status. */
  @Column(name = "STATUS")
  private String status;

  /** The attribute1. */
  @Column(name = "ATTR1")
  private String attribute1;

  /** The attribute2. */
  @Column(name = "ATTR2")
  private String attribute2;

  /** The attribute3. */
  @Column(name = "ATTR3")
  private String attribute3;

  /** The attribute4. */
  @Column(name = "ATTR4")
  private String attribute4;

  /** The attribute5. */
  @Column(name = "ATTR5")
  private String attribute5;

  /** The product. */
  @ManyToOne
  @JoinColumn(name = "PRODUCTID", referencedColumnName = "PRODUCTID", insertable = false, updatable = false)
  private Product product;

  /** The quantity (INVENTORY.QTY, not a column of ITEM). */
  @Transient
  private int quantity;

  public Item() {
  }

  /**
   * Instantiates a new item, used by the JPQL constructor expression of the item query.
   */
  public Item(String itemId, BigDecimal listPrice, BigDecimal unitCost, int supplierId, String status,
      String attribute1, String attribute2, String attribute3, String attribute4, String attribute5, int quantity,
      Product product) {
    this.itemId = itemId;
    this.listPrice = listPrice;
    this.unitCost = unitCost;
    this.supplierId = supplierId;
    this.status = status;
    this.attribute1 = attribute1;
    this.attribute2 = attribute2;
    this.attribute3 = attribute3;
    this.attribute4 = attribute4;
    this.attribute5 = attribute5;
    this.quantity = quantity;
    this.product = product;
  }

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

  @Override
  public String toString() {
    return "(" + getItemId() + "-" + getProduct().getProductId() + ")";
  }

}
```

FILE: LineItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Optional;

/**
 * The Class LineItem.
 */
@Entity
@Table(name = "LINEITEM", schema = "{{schema}}")
public class LineItem implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = 6804536240033522156L;

  /** The order id. */
  @Id
  @Column(name = "ORDERID")
  private int orderId;

  /** The line number. */
  @Column(name = "LINENUM")
  private int lineNumber;

  /** The quantity. */
  @Column(name = "QUANTITY")
  private int quantity;

  /** The item id. */
  @Column(name = "ITEMID")
  private String itemId;

  /** The unit price. */
  @Column(name = "UNITPRICE")
  private BigDecimal unitPrice;

  /** The item (not read by the queries). */
  @Transient
  private Item item;

  /** The total (computed, not a column). */
  @Transient
  private BigDecimal total;

  /**
   * Instantiates a new line item.
   */
  public LineItem() {
  }

  /**
   * Instantiates a new line item, used by the JPQL constructor expression of the line item query.
   */
  public LineItem(int orderId, int lineNumber, String itemId, int quantity, BigDecimal unitPrice) {
    this.orderId = orderId;
    this.lineNumber = lineNumber;
    this.itemId = itemId;
    this.quantity = quantity;
    this.unitPrice = unitPrice;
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

  public String getItemId() {
    return itemId;
  }

  public void setItemId(String itemId) {
    this.itemId = itemId;
  }

  public BigDecimal getUnitPrice() {
    return unitPrice;
  }

  public void setUnitPrice(BigDecimal unitprice) {
    this.unitPrice = unitprice;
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

  /**
   * Calculate total.
   */
  private void calculateTotal() {
    total = Optional.ofNullable(item).map(Item::getListPrice).map(v -> v.multiply(new BigDecimal(quantity)))
        .orElse(null);
  }

}
```

FILE: Order.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;

/**
 * The Class Order.
 *
 * <p>Mapped to the ORDERS table. The status is read from the ORDERSTATUS table by the order
 * queries and is therefore transient.</p>
 */
@Entity
@Table(name = "ORDERS", schema = "{{schema}}")
public class Order implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = 6321792448424424931L;

  /** The order id. */
  @Id
  @Column(name = "ORDERID")
  private int orderId;

  /** The username. */
  @Column(name = "USERID")
  private String username;

  /** The order date. */
  @Column(name = "ORDERDATE")
  private LocalDateTime orderDate;

  /** The ship address1. */
  @Column(name = "SHIPADDR1")
  private String shipAddress1;

  /** The ship address2. */
  @Column(name = "SHIPADDR2")
  private String shipAddress2;

  /** The ship city. */
  @Column(name = "SHIPCITY")
  private String shipCity;

  /** The ship state. */
  @Column(name = "SHIPSTATE")
  private String shipState;

  /** The ship zip. */
  @Column(name = "SHIPZIP")
  private String shipZip;

  /** The ship country. */
  @Column(name = "SHIPCOUNTRY")
  private String shipCountry;

  /** The bill address1. */
  @Column(name = "BILLADDR1")
  private String billAddress1;

  /** The bill address2. */
  @Column(name = "BILLADDR2")
  private String billAddress2;

  /** The bill city. */
  @Column(name = "BILLCITY")
  private String billCity;

  /** The bill state. */
  @Column(name = "BILLSTATE")
  private String billState;

  /** The bill zip. */
  @Column(name = "BILLZIP")
  private String billZip;

  /** The bill country. */
  @Column(name = "BILLCOUNTRY")
  private String billCountry;

  /** The courier. */
  @Column(name = "COURIER")
  private String courier;

  /** The total price. */
  @Column(name = "TOTALPRICE")
  private BigDecimal totalPrice;

  /** The bill to first name. */
  @Column(name = "BILLTOFIRSTNAME")
  private String billToFirstName;

  /** The bill to last name. */
  @Column(name = "BILLTOLASTNAME")
  private String billToLastName;

  /** The ship to first name. */
  @Column(name = "SHIPTOFIRSTNAME")
  private String shipToFirstName;

  /** The ship to last name. */
  @Column(name = "SHIPTOLASTNAME")
  private String shipToLastName;

  /** The credit card. */
  @Column(name = "CREDITCARD")
  private String creditCard;

  /** The expiry date. */
  @Column(name = "EXPRDATE")
  private String expiryDate;

  /** The card type. */
  @Column(name = "CARDTYPE")
  private String cardType;

  /** The locale. */
  @Column(name = "LOCALE")
  private String locale;

  /** The status (ORDERSTATUS.STATUS, not a column of ORDERS). */
  @Transient
  private String status;

  /** The line items (not read by the queries). */
  @Transient
  private List<LineItem> lineItems = new ArrayList<>();

  public Order() {
  }

  /**
   * Instantiates a new order, used by the JPQL constructor expressions of the order queries.
   */
  public Order(String billAddress1, String billAddress2, String billCity, String billCountry, String billState,
      String billToFirstName, String billToLastName, String billZip, String shipAddress1, String shipAddress2,
      String shipCity, String shipCountry, String shipState, String shipToFirstName, String shipToLastName,
      String shipZip, String cardType, String courier, String creditCard, String expiryDate, String locale,
      LocalDateTime orderDate, int orderId, BigDecimal totalPrice, String username, String status) {
    this.billAddress1 = billAddress1;
    this.billAddress2 = billAddress2;
    this.billCity = billCity;
    this.billCountry = billCountry;
    this.billState = billState;
    this.billToFirstName = billToFirstName;
    this.billToLastName = billToLastName;
    this.billZip = billZip;
    this.shipAddress1 = shipAddress1;
    this.shipAddress2 = shipAddress2;
    this.shipCity = shipCity;
    this.shipCountry = shipCountry;
    this.shipState = shipState;
    this.shipToFirstName = shipToFirstName;
    this.shipToLastName = shipToLastName;
    this.shipZip = shipZip;
    this.cardType = cardType;
    this.courier = courier;
    this.creditCard = creditCard;
    this.expiryDate = expiryDate;
    this.locale = locale;
    this.orderDate = orderDate;
    this.orderId = orderId;
    this.totalPrice = totalPrice;
    this.username = username;
    this.status = status;
  }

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

  public void setShipToFirstName(String shipFoFirstName) {
    this.shipToFirstName = shipFoFirstName;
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

  public void setLineItems(List<LineItem> lineItems) {
    this.lineItems = lineItems;
  }

  public List<LineItem> getLineItems() {
    return lineItems;
  }

  /**
   * Add line item.
   *
   * @param lineItem
   *          the line item
   */
  public void addLineItem(LineItem lineItem) {
    lineItems.add(lineItem);
  }

  /**
   * Gets the formatted order date.
   *
   * @return the formatted order date
   */
  public String getFormattedOrderDate() {
    return orderDate.format(ORDER_DATE_FORMATTER);
  }

  /** The Constant ORDER_DATE_FORMATTER. */
  private static final DateTimeFormatter ORDER_DATE_FORMATTER = DateTimeFormatter.ofPattern("yyyy/MM/dd HH:mm:ss");

}
```

FILE: Product.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

import java.io.Serializable;

/**
 * The Class Product.
 */
@Entity
@Table(name = "PRODUCT", schema = "{{schema}}")
public class Product implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = -7492639752670189553L;

  /** The product id. */
  @Id
  @Column(name = "PRODUCTID")
  private String productId;

  /** The category id. */
  @Column(name = "CATEGORY")
  private String categoryId;

  /** The name. */
  @Column(name = "NAME")
  private String name;

  /** The description. */
  @Column(name = "DESCN")
  private String description;

  public Product() {
  }

  public String getProductId() {
    return productId;
  }

  public void setProductId(String productId) {
    this.productId = productId.trim();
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

FILE: Sequence.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

import java.io.Serializable;

/**
 * The Class Sequence.
 */
@Entity
@Table(name = "SEQUENCE", schema = "{{schema}}")
public class Sequence implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = 8278780133180137281L;

  /** The name. */
  @Id
  @Column(name = "NAME")
  private String name;

  /** The next id. */
  @Column(name = "NEXTID")
  private int nextId;

  /**
   * Instantiates a new sequence.
   */
  public Sequence() {
  }

  /**
   * Instantiates a new sequence.
   *
   * @param name
   *          the name
   * @param nextId
   *          the next id
   */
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

FILE: Signon.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

import java.io.Serializable;

/**
 * The Class Signon, mapped to the SIGNON table (the username and password of an account).
 */
@Entity
@Table(name = "SIGNON", schema = "{{schema}}")
public class Signon implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "USERNAME")
  private String username;

  @Column(name = "PASSWORD")
  private String password;

  public Signon() {
  }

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

}
```

FILE: Profile.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

import java.io.Serializable;

/**
 * The Class Profile, mapped to the PROFILE table.
 */
@Entity
@Table(name = "PROFILE", schema = "{{schema}}")
public class Profile implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "USERID")
  private String userId;

  @Column(name = "LANGPREF")
  private String langPref;

  @Column(name = "FAVCATEGORY")
  private String favCategory;

  @Column(name = "MYLISTOPT")
  private boolean myListOpt;

  @Column(name = "BANNEROPT")
  private boolean bannerOpt;

  public Profile() {
  }

  public String getUserId() {
    return userId;
  }

  public void setUserId(String userId) {
    this.userId = userId;
  }

  public String getLangPref() {
    return langPref;
  }

  public void setLangPref(String langPref) {
    this.langPref = langPref;
  }

  public String getFavCategory() {
    return favCategory;
  }

  public void setFavCategory(String favCategory) {
    this.favCategory = favCategory;
  }

  public boolean isMyListOpt() {
    return myListOpt;
  }

  public void setMyListOpt(boolean myListOpt) {
    this.myListOpt = myListOpt;
  }

  public boolean isBannerOpt() {
    return bannerOpt;
  }

  public void setBannerOpt(boolean bannerOpt) {
    this.bannerOpt = bannerOpt;
  }

}
```

FILE: BannerData.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

import java.io.Serializable;

/**
 * The Class BannerData, mapped to the BANNERDATA table.
 */
@Entity
@Table(name = "BANNERDATA", schema = "{{schema}}")
public class BannerData implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "FAVCATEGORY")
  private String favCategory;

  @Column(name = "BANNERNAME")
  private String bannerName;

  public BannerData() {
  }

  public String getFavCategory() {
    return favCategory;
  }

  public void setFavCategory(String favCategory) {
    this.favCategory = favCategory;
  }

  public String getBannerName() {
    return bannerName;
  }

  public void setBannerName(String bannerName) {
    this.bannerName = bannerName;
  }

}
```

FILE: OrderStatus.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

import java.io.Serializable;

/**
 * The Class OrderStatus, mapped to the ORDERSTATUS table (the status of an order).
 */
@Entity
@Table(name = "ORDERSTATUS", schema = "{{schema}}")
public class OrderStatus implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "ORDERID")
  private int orderId;

  @Column(name = "STATUS")
  private String status;

  public OrderStatus() {
  }

  public int getOrderId() {
    return orderId;
  }

  public void setOrderId(int orderId) {
    this.orderId = orderId;
  }

  public String getStatus() {
    return status;
  }

  public void setStatus(String status) {
    this.status = status;
  }

}
```

FILE: Inventory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

import java.io.Serializable;

/**
 * The Class Inventory, mapped to the INVENTORY table.
 */
@Entity
@Table(name = "INVENTORY", schema = "{{schema}}")
public class Inventory implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "ITEMID")
  private String itemId;

  @Column(name = "QTY")
  private int quantity;

  public Inventory() {
  }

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

FILE: GetAccountByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * The query getAccountByUsername.
 */
public class GetAccountByUsername {

  private static final String JPQL =
      "SELECT NEW Shop.Account(s.username, a.email, a.firstName, a.lastName, a.status, a.address1, "
          + "a.address2, a.city, a.state, a.zip, a.country, a.phone, p.langPref, p.favCategory, "
          + "p.myListOpt, p.bannerOpt, b.bannerName) FROM Account a JOIN Signon s ON s.username = a.username "
          + "JOIN Profile p ON p.userId = a.username JOIN BannerData b ON b.favCategory = p.favCategory "
          + "WHERE a.username = :username";

  public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
    TypedQuery<Account> query = em.createQuery(JPQL, Account.class);
    query.setParameter("username", username);
    return query;
  }

}
```

FILE: GetAccountByUsername.jpql | JpqlQuery
```
SELECT NEW Shop.Account(s.username, a.email, a.firstName, a.lastName, a.status, a.address1, a.address2, a.city, a.state, a.zip, a.country, a.phone, p.langPref, p.favCategory, p.myListOpt, p.bannerOpt, b.bannerName) FROM Account a JOIN Signon s ON s.username = a.username JOIN Profile p ON p.userId = a.username JOIN BannerData b ON b.favCategory = p.favCategory WHERE a.username = :username
```

FILE: GetAccountByUsernameAndPassword.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * The query getAccountByUsernameAndPassword.
 */
public class GetAccountByUsernameAndPassword {

  private static final String JPQL =
      "SELECT NEW Shop.Account(s.username, a.email, a.firstName, a.lastName, a.status, a.address1, "
          + "a.address2, a.city, a.state, a.zip, a.country, a.phone, p.langPref, p.favCategory, "
          + "p.myListOpt, p.bannerOpt, b.bannerName) FROM Account a JOIN Signon s ON s.username = a.username "
          + "JOIN Profile p ON p.userId = a.username JOIN BannerData b ON b.favCategory = p.favCategory "
          + "WHERE a.username = :username AND s.password = :password";

  public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username,
      String password) {
    TypedQuery<Account> query = em.createQuery(JPQL, Account.class);
    query.setParameter("username", username);
    query.setParameter("password", password);
    return query;
  }

}
```

FILE: GetAccountByUsernameAndPassword.jpql | JpqlQuery
```
SELECT NEW Shop.Account(s.username, a.email, a.firstName, a.lastName, a.status, a.address1, a.address2, a.city, a.state, a.zip, a.country, a.phone, p.langPref, p.favCategory, p.myListOpt, p.bannerOpt, b.bannerName) FROM Account a JOIN Signon s ON s.username = a.username JOIN Profile p ON p.userId = a.username JOIN BannerData b ON b.favCategory = p.favCategory WHERE a.username = :username AND s.password = :password
```

FILE: GetCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * The query getCategory.
 */
public class GetCategory {

  private static final String JPQL = "SELECT c FROM Category c WHERE c.categoryId = :categoryId";

  public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
    TypedQuery<Category> query = em.createQuery(JPQL, Category.class);
    query.setParameter("categoryId", categoryId);
    return query;
  }

}
```

FILE: GetCategory.jpql | JpqlQuery
```
SELECT c FROM Category c WHERE c.categoryId = :categoryId
```

FILE: GetCategoryList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

/**
 * The query getCategoryList.
 */
public class GetCategoryList {

  private static final String JPQL = "SELECT c FROM Category c";

  public static TypedQuery<Category> getCategoryList(EntityManager em) {
    return em.createQuery(JPQL, Category.class);
  }

}
```

FILE: GetCategoryList.jpql | JpqlQuery
```
SELECT c FROM Category c
```

FILE: GetItemListByProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * The query getItemListByProduct.
 */
public class GetItemListByProduct {

  private static final String JPQL = "SELECT i FROM Item i WHERE i.product.productId = :productId";

  public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
    TypedQuery<Item> query = em.createQuery(JPQL, Item.class);
    query.setParameter("productId", productId);
    return query;
  }

}
```

FILE: GetItemListByProduct.jpql | JpqlQuery
```
SELECT i FROM Item i WHERE i.product.productId = :productId
```

FILE: GetItem.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * The query getItem.
 */
public class GetItem {

  private static final String JPQL =
      "SELECT NEW Shop.Item(i.itemId, i.listPrice, i.unitCost, i.supplierId, i.status, i.attribute1, i.attribute2, "
          + "i.attribute3, i.attribute4, i.attribute5, v.quantity, p) FROM Item i JOIN i.product p "
          + "JOIN Inventory v ON v.itemId = i.itemId WHERE i.itemId = :itemId";

  public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
    TypedQuery<Item> query = em.createQuery(JPQL, Item.class);
    query.setParameter("itemId", itemId);
    return query;
  }

}
```

FILE: GetItem.jpql | JpqlQuery
```
SELECT NEW Shop.Item(i.itemId, i.listPrice, i.unitCost, i.supplierId, i.status, i.attribute1, i.attribute2, i.attribute3, i.attribute4, i.attribute5, v.quantity, p) FROM Item i JOIN i.product p JOIN Inventory v ON v.itemId = i.itemId WHERE i.itemId = :itemId
```

FILE: GetInventoryQuantity.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

/**
 * The query getInventoryQuantity. It is a native SQL query so that every row comes back as an
 * Object[] holding the single selected column.
 */
public class GetInventoryQuantity {

  private static final String SQL = "SELECT QTY AS value FROM {{schema}}.INVENTORY WHERE ITEMID = :itemId";

  public static Query getInventoryQuantity(EntityManager em, String itemId) {
    Query query = em.createNativeQuery(SQL);
    query.setParameter("itemId", itemId);
    return query;
  }

}
```

FILE: GetInventoryQuantity.sql | SqlQuery
```
SELECT QTY AS value FROM {{schema}}.INVENTORY WHERE ITEMID = :itemId
```

FILE: GetLineItemsByOrderId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * The query getLineItemsByOrderId.
 */
public class GetLineItemsByOrderId {

  private static final String JPQL =
      "SELECT NEW Shop.LineItem(l.orderId, l.lineNumber, l.itemId, l.quantity, l.unitPrice) "
          + "FROM LineItem l WHERE l.orderId = :orderId";

  public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
    TypedQuery<LineItem> query = em.createQuery(JPQL, LineItem.class);
    query.setParameter("orderId", orderId);
    return query;
  }

}
```

FILE: GetLineItemsByOrderId.jpql | JpqlQuery
```
SELECT NEW Shop.LineItem(l.orderId, l.lineNumber, l.itemId, l.quantity, l.unitPrice) FROM LineItem l WHERE l.orderId = :orderId
```

FILE: GetOrder.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * The query getOrder.
 */
public class GetOrder {

  private static final String JPQL =
      "SELECT NEW Shop.Order(o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState, "
          + "o.billToFirstName, o.billToLastName, o.billZip, o.shipAddress1, o.shipAddress2, o.shipCity, "
          + "o.shipCountry, o.shipState, o.shipToFirstName, o.shipToLastName, o.shipZip, o.cardType, o.courier, "
          + "o.creditCard, o.expiryDate, o.locale, o.orderDate, o.orderId, o.totalPrice, o.username, os.status) "
          + "FROM Order o JOIN OrderStatus os ON os.orderId = o.orderId WHERE o.orderId = :orderId";

  public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
    TypedQuery<Order> query = em.createQuery(JPQL, Order.class);
    query.setParameter("orderId", orderId);
    return query;
  }

}
```

FILE: GetOrder.jpql | JpqlQuery
```
SELECT NEW Shop.Order(o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState, o.billToFirstName, o.billToLastName, o.billZip, o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState, o.shipToFirstName, o.shipToLastName, o.shipZip, o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale, o.orderDate, o.orderId, o.totalPrice, o.username, os.status) FROM Order o JOIN OrderStatus os ON os.orderId = o.orderId WHERE o.orderId = :orderId
```

FILE: GetOrdersByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * The query getOrdersByUsername.
 */
public class GetOrdersByUsername {

  private static final String JPQL =
      "SELECT NEW Shop.Order(o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState, "
          + "o.billToFirstName, o.billToLastName, o.billZip, o.shipAddress1, o.shipAddress2, o.shipCity, "
          + "o.shipCountry, o.shipState, o.shipToFirstName, o.shipToLastName, o.shipZip, o.cardType, o.courier, "
          + "o.creditCard, o.expiryDate, o.locale, o.orderDate, o.orderId, o.totalPrice, o.username, os.status) "
          + "FROM Order o JOIN OrderStatus os ON os.orderId = o.orderId WHERE o.username = :username "
          + "ORDER BY o.orderDate";

  public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
    TypedQuery<Order> query = em.createQuery(JPQL, Order.class);
    query.setParameter("username", username);
    return query;
  }

}
```

FILE: GetOrdersByUsername.jpql | JpqlQuery
```
SELECT NEW Shop.Order(o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState, o.billToFirstName, o.billToLastName, o.billZip, o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState, o.shipToFirstName, o.shipToLastName, o.shipZip, o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale, o.orderDate, o.orderId, o.totalPrice, o.username, os.status) FROM Order o JOIN OrderStatus os ON os.orderId = o.orderId WHERE o.username = :username ORDER BY o.orderDate
```

FILE: GetProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * The query getProduct.
 */
public class GetProduct {

  private static final String JPQL = "SELECT p FROM Product p WHERE p.productId = :productId";

  public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
    TypedQuery<Product> query = em.createQuery(JPQL, Product.class);
    query.setParameter("productId", productId);
    return query;
  }

}
```

FILE: GetProduct.jpql | JpqlQuery
```
SELECT p FROM Product p WHERE p.productId = :productId
```

FILE: GetProductListByCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * The query getProductListByCategory.
 */
public class GetProductListByCategory {

  private static final String JPQL = "SELECT p FROM Product p WHERE p.categoryId = :categoryId";

  public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
    TypedQuery<Product> query = em.createQuery(JPQL, Product.class);
    query.setParameter("categoryId", categoryId);
    return query;
  }

}
```

FILE: GetProductListByCategory.jpql | JpqlQuery
```
SELECT p FROM Product p WHERE p.categoryId = :categoryId
```

FILE: SearchProductList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * The query searchProductList.
 */
public class SearchProductList {

  private static final String JPQL = "SELECT p FROM Product p WHERE LOWER(p.name) LIKE :keywords";

  public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
    TypedQuery<Product> query = em.createQuery(JPQL, Product.class);
    query.setParameter("keywords", keywords);
    return query;
  }

}
```

FILE: SearchProductList.jpql | JpqlQuery
```
SELECT p FROM Product p WHERE LOWER(p.name) LIKE :keywords
```

FILE: GetSequence.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * The query getSequence.
 */
public class GetSequence {

  private static final String JPQL = "SELECT s FROM Sequence s WHERE s.name = :name";

  public static TypedQuery<Sequence> getSequence(EntityManager em, String name) {
    TypedQuery<Sequence> query = em.createQuery(JPQL, Sequence.class);
    query.setParameter("name", name);
    return query;
  }

}
```

FILE: GetSequence.jpql | JpqlQuery
```
SELECT s FROM Sequence s WHERE s.name = :name
```

REPORT:

```json
{
  "model": "Claude Opus 4 (claude-opus-4)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input domain classes live in package org.mybatis.jpetstore.domain and the mappers in org.mybatis.jpetstore.mapper; every translated class is put in the single package Shop, as the answer form requires.",
    "Order.initOrder(Account, Cart), Order.addLineItem(CartItem) and the LineItem(int, CartItem) constructor were dropped: the classes Cart and CartItem are not part of the input and the caller supplies no other type, so keeping them would not compile. Order.addLineItem(LineItem) and LineItem.calculateTotal() are kept.",
    "Only the SELECT statements of the mapper XML files were translated; the insert/update statements of the mapper interfaces have no query to translate and no query file was produced for them.",
    "SequenceMapper.getSequence is not among the queries the caller runs, but its SELECT was translated anyway so that every input file is covered; its method takes the single parameter name (String) that the SQL uses.",
    "The unqualified STATUS column of the two order queries is assumed to belong to ORDERSTATUS (the join to ORDERSTATUS has no other purpose, and an unqualified reference would be ambiguous if both tables had the column). A new entity OrderStatus maps ORDERSTATUS(ORDERID, STATUS) and the order queries join it ad hoc; Order.status is therefore @Transient.",
    "Item.quantity is assumed to come from INVENTORY.QTY (the source aliases QTY AS quantity), so a new entity Inventory maps INVENTORY(ITEMID, QTY) and Item.quantity is @Transient; getItem builds the Item with a JPQL constructor expression that reads v.quantity.",
    "Account.username is mapped to ACCOUNT.USERID, which the source join guarantees to equal SIGNON.USERNAME; the SIGNON.USERNAME column is the one actually selected by the account queries.",
    "Fields that are not columns of the entity's own table (Account.password/languagePreference/favouriteCategoryId/listOption/bannerOption/bannerName, Item.quantity, Order.status, Order.lineItems, LineItem.item, LineItem.total) are marked @Transient so that EclipseLink does not try to read them as columns of the mapped table; they are filled by the query constructor expressions.",
    "The five queries whose rows come from more than one table (both account queries, getItem, getOrder, getOrdersByUsername) plus getLineItemsByOrderId are written as JPQL constructor expressions (SELECT NEW Shop.X(...)) so that one row still comes back as an instance of the entity class with every property set. getLineItemsByOrderId uses a constructor expression as well because LINEITEM has a composite key (ORDERID, LINENUM) that could not be declared without an extra id class file, and a single-attribute id would let the persistence context collapse rows.",
    "getInventoryQuantity is written as a native SQL query because a JPQL select with a single item returns a list of scalars, while the caller expects one Object[] per row; the parameter is bound by name (:itemId), which EclipseLink accepts in native SQL.",
    "Column names not visible in the input were taken from the well known jPetStore schema: ACCOUNT.USERID/EMAIL/FIRSTNAME/LASTNAME/STATUS/ADDR1/ADDR2/CITY/STATE/ZIP/COUNTRY/PHONE, SIGNON.USERNAME/PASSWORD, PROFILE.USERID/LANGPREF/FAVCATEGORY/MYLISTOPT/BANNEROPT, BANNERDATA.FAVCATEGORY/BANNERNAME, CATEGORY.CATID/NAME/DESCN, PRODUCT.PRODUCTID/NAME/DESCN/CATEGORY, ITEM.ITEMID/LISTPRICE/UNITCOST/SUPPLIER/STATUS/ATTR1..ATTR5/PRODUCTID, INVENTORY.ITEMID/QTY, LINEITEM.ORDERID/LINENUM/ITEMID/QUANTITY/UNITPRICE, ORDERS.ORDERID/USERID/ORDERDATE/SHIP*/BILL*/COURIER/TOTALPRICE/CARDTYPE/EXPRDATE/LOCALE, ORDERSTATUS.ORDERID/STATUS, SEQUENCE.NAME/NEXTID. Only the columns a query needs are mapped, so a column that does not exist is never referenced.",
    "EclipseLink uses field access (all annotations are on fields), so the trimming setters of Category, Item and Product are never called while reading rows and the raw column values are returned, exactly as the source SQL returns them.",
    "Order.orderDate is mapped as LocalDateTime to the SQL Server datetime column; totalPrice/unitPrice/listPrice/unitCost as BigDecimal.",
    "searchProductList keeps LOWER(name) LIKE :keywords, exactly as the source does; the caller supplies the pattern.",
    "getOrdersByUsername keeps ORDER BY orderDate because the caller compares the row order of that query.",
    "The JPQL entity names are the simple class names (Account, Order, Item, ...); Order is used as an entity name although ORDER is a JPQL keyword - it is only ever used in a FROM clause, never in an ORDER BY of the JPQL."
  ]
}
```