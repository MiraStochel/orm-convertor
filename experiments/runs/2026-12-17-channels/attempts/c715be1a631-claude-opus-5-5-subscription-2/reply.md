FILE: Account.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.PrimaryKeyJoinColumn;
import jakarta.persistence.SecondaryTable;
import jakarta.persistence.SecondaryTables;
import jakarta.persistence.Table;
import java.io.Serializable;
import org.hibernate.annotations.Formula;

/**
 * The Class Account. Primary table account, secondary tables signon and profile;
 * the banner name is read from bannerdata through the favourite category of the profile.
 */
@Entity
@Table(name = "account", schema = "{{schema}}")
@SecondaryTables({
    @SecondaryTable(name = "signon", schema = "{{schema}}",
        pkJoinColumns = @PrimaryKeyJoinColumn(name = "username", referencedColumnName = "userid")),
    @SecondaryTable(name = "profile", schema = "{{schema}}",
        pkJoinColumns = @PrimaryKeyJoinColumn(name = "userid", referencedColumnName = "userid")) })
public class Account implements Serializable {

  private static final long serialVersionUID = 8751282105532159742L;

  @Id
  @Column(name = "userid", length = 80)
  private String username;

  @Column(name = "password", table = "signon", length = 25)
  private String password;

  @Column(name = "email", length = 80)
  private String email;

  @Column(name = "firstname", length = 80)
  private String firstName;

  @Column(name = "lastname", length = 80)
  private String lastName;

  @Column(name = "status", length = 2)
  private String status;

  @Column(name = "addr1", length = 80)
  private String address1;

  @Column(name = "addr2", length = 40)
  private String address2;

  @Column(name = "city", length = 80)
  private String city;

  @Column(name = "state", length = 80)
  private String state;

  @Column(name = "zip", length = 20)
  private String zip;

  @Column(name = "country", length = 20)
  private String country;

  @Column(name = "phone", length = 80)
  private String phone;

  @Column(name = "favcategory", table = "profile", length = 30)
  private String favouriteCategoryId;

  @Column(name = "langpref", table = "profile", length = 80)
  private String languagePreference;

  /** Raw value of profile.mylistopt (nullable int); exposed as boolean. */
  @Column(name = "mylistopt", table = "profile")
  private Integer listOption;

  /** Raw value of profile.banneropt (nullable int); exposed as boolean. */
  @Column(name = "banneropt", table = "profile")
  private Integer bannerOption;

  @Formula("(select bannerdata.bannername from {{schema}}.bannerdata where bannerdata.favcategory = "
      + "(select profile.favcategory from {{schema}}.profile where profile.userid = userid))")
  private String bannerName;

  public Account() {
  }

  /**
   * Used by the JPQL constructor expressions of getAccountByUsername and
   * getAccountByUsernameAndPassword; carries exactly the columns those queries select.
   */
  public Account(String username, String email, String firstName, String lastName, String status,
      String address1, String address2, String city, String state, String zip, String country, String phone,
      String languagePreference, String favouriteCategoryId, Integer listOption, Integer bannerOption,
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
    return listOption != null && listOption.intValue() != 0;
  }

  public void setListOption(boolean listOption) {
    this.listOption = listOption ? 1 : 0;
  }

  public boolean isBannerOption() {
    return bannerOption != null && bannerOption.intValue() != 0;
  }

  public void setBannerOption(boolean bannerOption) {
    this.bannerOption = bannerOption ? 1 : 0;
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
@Table(name = "category", schema = "{{schema}}")
public class Category implements Serializable {

  private static final long serialVersionUID = 3992469837058393712L;

  @Id
  @Column(name = "catid", length = 10)
  private String categoryId;

  @Column(name = "name", length = 80)
  private String name;

  @Column(name = "descn", length = 255)
  private String description;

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
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.PrimaryKeyJoinColumn;
import jakarta.persistence.SecondaryTable;
import jakarta.persistence.SecondaryTables;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.math.BigDecimal;

/**
 * The Class Item. Primary table item, secondary table inventory (quantity).
 */
@Entity
@Table(name = "item", schema = "{{schema}}")
@SecondaryTables({
    @SecondaryTable(name = "inventory", schema = "{{schema}}",
        pkJoinColumns = @PrimaryKeyJoinColumn(name = "itemid", referencedColumnName = "itemid")) })
public class Item implements Serializable {

  private static final long serialVersionUID = -2159121673445254631L;

  @Id
  @Column(name = "itemid", length = 10)
  private String itemId;

  @Column(name = "listprice", precision = 10, scale = 2)
  private BigDecimal listPrice;

  @Column(name = "unitcost", precision = 10, scale = 2)
  private BigDecimal unitCost;

  /** item.supplier is nullable; exposed as int (0 when null). */
  @Column(name = "supplier")
  private Integer supplierId;

  @Column(name = "status", length = 2)
  private String status;

  @Column(name = "attr1", length = 80)
  private String attribute1;

  @Column(name = "attr2", length = 80)
  private String attribute2;

  @Column(name = "attr3", length = 80)
  private String attribute3;

  @Column(name = "attr4", length = 80)
  private String attribute4;

  @Column(name = "attr5", length = 80)
  private String attribute5;

  @ManyToOne(fetch = FetchType.LAZY)
  @JoinColumn(name = "productid", referencedColumnName = "productid")
  private Product product;

  /** inventory.qty; exposed as int (0 when absent). */
  @Column(name = "qty", table = "inventory")
  private Integer quantity;

  public Item() {
  }

  /**
   * Used by the JPQL constructor expression of getItemListByProduct (no quantity selected).
   */
  public Item(String itemId, BigDecimal listPrice, BigDecimal unitCost, Integer supplierId, String productId,
      String productName, String productDescription, String productCategoryId, String status, String attribute1,
      String attribute2, String attribute3, String attribute4, String attribute5) {
    setItemId(itemId);
    this.listPrice = listPrice;
    this.unitCost = unitCost;
    this.supplierId = supplierId;
    Product p = new Product();
    p.setProductId(productId);
    p.setName(productName);
    p.setDescription(productDescription);
    p.setCategoryId(productCategoryId);
    this.product = p;
    this.status = status;
    this.attribute1 = attribute1;
    this.attribute2 = attribute2;
    this.attribute3 = attribute3;
    this.attribute4 = attribute4;
    this.attribute5 = attribute5;
  }

  /**
   * Used by the JPQL constructor expression of getItem (quantity from inventory).
   */
  public Item(String itemId, BigDecimal listPrice, BigDecimal unitCost, Integer supplierId, String productId,
      String productName, String productDescription, String productCategoryId, String status, String attribute1,
      String attribute2, String attribute3, String attribute4, String attribute5, Integer quantity) {
    this(itemId, listPrice, unitCost, supplierId, productId, productName, productDescription, productCategoryId,
        status, attribute1, attribute2, attribute3, attribute4, attribute5);
    this.quantity = quantity;
  }

  public String getItemId() {
    return itemId;
  }

  public void setItemId(String itemId) {
    this.itemId = itemId.trim();
  }

  public int getQuantity() {
    return quantity == null ? 0 : quantity.intValue();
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
    return supplierId == null ? 0 : supplierId.intValue();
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
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Optional;

/**
 * The Class LineItem.
 */
@Entity
@Table(name = "lineitem", schema = "{{schema}}")
@IdClass(LineItemId.class)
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

  @Column(name = "itemid", length = 10)
  private String itemId;

  @Column(name = "unitprice", precision = 10, scale = 2)
  private BigDecimal unitPrice;

  @Transient
  private Item item;

  @Transient
  private BigDecimal total;

  public LineItem() {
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

  private void calculateTotal() {
    total = Optional.ofNullable(item).map(Item::getListPrice).map(v -> v.multiply(new BigDecimal(quantity)))
        .orElse(null);
  }

}
```

FILE: LineItemId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

/**
 * Identifier class of LineItem (lineitem: orderid, linenum).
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
    return 31 * orderId + lineNumber;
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
 * The Class Order. Table orders; the status comes from orderstatus and is filled by the queries.
 */
@Entity
@Table(name = "orders", schema = "{{schema}}")
public class Order implements Serializable {

  private static final long serialVersionUID = 6321792448424424931L;

  @Id
  @Column(name = "orderid")
  private int orderId;

  @Column(name = "userid", length = 80)
  private String username;

  @Column(name = "orderdate")
  private LocalDateTime orderDate;

  @Column(name = "shipaddr1", length = 80)
  private String shipAddress1;

  @Column(name = "shipaddr2", length = 80)
  private String shipAddress2;

  @Column(name = "shipcity", length = 80)
  private String shipCity;

  @Column(name = "shipstate", length = 80)
  private String shipState;

  @Column(name = "shipzip", length = 20)
  private String shipZip;

  @Column(name = "shipcountry", length = 20)
  private String shipCountry;

  @Column(name = "billaddr1", length = 80)
  private String billAddress1;

  @Column(name = "billaddr2", length = 80)
  private String billAddress2;

  @Column(name = "billcity", length = 80)
  private String billCity;

  @Column(name = "billstate", length = 80)
  private String billState;

  @Column(name = "billzip", length = 20)
  private String billZip;

  @Column(name = "billcountry", length = 20)
  private String billCountry;

  @Column(name = "courier", length = 80)
  private String courier;

  @Column(name = "totalprice", precision = 10, scale = 2)
  private BigDecimal totalPrice;

  @Column(name = "billtofirstname", length = 80)
  private String billToFirstName;

  @Column(name = "billtolastname", length = 80)
  private String billToLastName;

  @Column(name = "shiptofirstname", length = 80)
  private String shipToFirstName;

  @Column(name = "shiptolastname", length = 80)
  private String shipToLastName;

  @Column(name = "creditcard", length = 80)
  private String creditCard;

  @Column(name = "exprdate", length = 7)
  private String expiryDate;

  @Column(name = "cardtype", length = 80)
  private String cardType;

  @Column(name = "locale", length = 80)
  private String locale;

  /** orderstatus.status (an order may have several orderstatus rows). */
  @Transient
  private String status;

  @Transient
  private List<LineItem> lineItems = new ArrayList<>();

  public Order() {
  }

  /**
   * Used by the JPQL constructor expressions of getOrder and getOrdersByUsername; one instance per
   * joined orders/orderstatus row.
   */
  public Order(Integer orderId, String username, LocalDateTime orderDate, String shipAddress1, String shipAddress2,
      String shipCity, String shipState, String shipZip, String shipCountry, String billAddress1,
      String billAddress2, String billCity, String billState, String billZip, String billCountry, String courier,
      BigDecimal totalPrice, String billToFirstName, String billToLastName, String shipToFirstName,
      String shipToLastName, String creditCard, String expiryDate, String cardType, String locale, String status) {
    this.orderId = orderId == null ? 0 : orderId.intValue();
    this.username = username;
    this.orderDate = orderDate;
    this.shipAddress1 = shipAddress1;
    this.shipAddress2 = shipAddress2;
    this.shipCity = shipCity;
    this.shipState = shipState;
    this.shipZip = shipZip;
    this.shipCountry = shipCountry;
    this.billAddress1 = billAddress1;
    this.billAddress2 = billAddress2;
    this.billCity = billCity;
    this.billState = billState;
    this.billZip = billZip;
    this.billCountry = billCountry;
    this.courier = courier;
    this.totalPrice = totalPrice;
    this.billToFirstName = billToFirstName;
    this.billToLastName = billToLastName;
    this.shipToFirstName = shipToFirstName;
    this.shipToLastName = shipToLastName;
    this.creditCard = creditCard;
    this.expiryDate = expiryDate;
    this.cardType = cardType;
    this.locale = locale;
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

  public void addLineItem(LineItem lineItem) {
    lineItems.add(lineItem);
  }

  public String getFormattedOrderDate() {
    return orderDate.format(ORDER_DATE_FORMATTER);
  }

  private static final DateTimeFormatter ORDER_DATE_FORMATTER = DateTimeFormatter.ofPattern("yyyy/MM/dd HH:mm:ss");

}
```

FILE: OrderStatus.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.time.LocalDate;

/**
 * Table orderstatus.
 */
@Entity
@Table(name = "orderstatus", schema = "{{schema}}")
@IdClass(OrderStatusId.class)
public class OrderStatus implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "orderid")
  private int orderId;

  @Id
  @Column(name = "linenum")
  private int lineNumber;

  @Column(name = "`timestamp`")
  private LocalDate timestamp;

  @Column(name = "status", length = 2)
  private String status;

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

  public LocalDate getTimestamp() {
    return timestamp;
  }

  public void setTimestamp(LocalDate timestamp) {
    this.timestamp = timestamp;
  }

  public String getStatus() {
    return status;
  }

  public void setStatus(String status) {
    this.status = status;
  }

}
```

FILE: OrderStatusId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

/**
 * Identifier class of OrderStatus (orderstatus: orderid, linenum).
 */
public class OrderStatusId implements Serializable {

  private static final long serialVersionUID = 1L;

  private int orderId;
  private int lineNumber;

  public OrderStatusId() {
  }

  public OrderStatusId(int orderId, int lineNumber) {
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
    if (!(o instanceof OrderStatusId)) {
      return false;
    }
    OrderStatusId other = (OrderStatusId) o;
    return orderId == other.orderId && lineNumber == other.lineNumber;
  }

  @Override
  public int hashCode() {
    return 31 * orderId + lineNumber;
  }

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
@Table(name = "product", schema = "{{schema}}")
public class Product implements Serializable {

  private static final long serialVersionUID = -7492639752670189553L;

  @Id
  @Column(name = "productid", length = 10)
  private String productId;

  @Column(name = "category", length = 10)
  private String categoryId;

  @Column(name = "name", length = 80)
  private String name;

  @Column(name = "descn", length = 255)
  private String description;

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
@Table(name = "sequence", schema = "{{schema}}")
public class Sequence implements Serializable {

  private static final long serialVersionUID = 8278780133180137281L;

  @Id
  @Column(name = "name", length = 30)
  private String name;

  @Column(name = "nextid")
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

FILE: Signon.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * Table signon.
 */
@Entity
@Table(name = "signon", schema = "{{schema}}")
public class Signon implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "username", length = 25)
  private String username;

  @Column(name = "password", length = 25)
  private String password;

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
 * Table profile.
 */
@Entity
@Table(name = "profile", schema = "{{schema}}")
public class Profile implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "userid", length = 80)
  private String userId;

  @Column(name = "langpref", length = 80)
  private String languagePreference;

  @Column(name = "favcategory", length = 30)
  private String favouriteCategoryId;

  @Column(name = "mylistopt")
  private Integer listOption;

  @Column(name = "banneropt")
  private Integer bannerOption;

  public String getUserId() {
    return userId;
  }

  public void setUserId(String userId) {
    this.userId = userId;
  }

  public String getLanguagePreference() {
    return languagePreference;
  }

  public void setLanguagePreference(String languagePreference) {
    this.languagePreference = languagePreference;
  }

  public String getFavouriteCategoryId() {
    return favouriteCategoryId;
  }

  public void setFavouriteCategoryId(String favouriteCategoryId) {
    this.favouriteCategoryId = favouriteCategoryId;
  }

  public Integer getListOption() {
    return listOption;
  }

  public void setListOption(Integer listOption) {
    this.listOption = listOption;
  }

  public Integer getBannerOption() {
    return bannerOption;
  }

  public void setBannerOption(Integer bannerOption) {
    this.bannerOption = bannerOption;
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
 * Table bannerdata.
 */
@Entity
@Table(name = "bannerdata", schema = "{{schema}}")
public class BannerData implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "favcategory", length = 80)
  private String favouriteCategoryId;

  @Column(name = "bannername", length = 255)
  private String bannerName;

  public String getFavouriteCategoryId() {
    return favouriteCategoryId;
  }

  public void setFavouriteCategoryId(String favouriteCategoryId) {
    this.favouriteCategoryId = favouriteCategoryId;
  }

  public String getBannerName() {
    return bannerName;
  }

  public void setBannerName(String bannerName) {
    this.bannerName = bannerName;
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
 * Table inventory.
 */
@Entity
@Table(name = "inventory", schema = "{{schema}}")
public class Inventory implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "itemid", length = 10)
  private String itemId;

  @Column(name = "qty")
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

FILE: Supplier.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * Table supplier.
 */
@Entity
@Table(name = "supplier", schema = "{{schema}}")
public class Supplier implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "suppid")
  private int suppId;

  @Column(name = "name", length = 80)
  private String name;

  @Column(name = "status", length = 2)
  private String status;

  @Column(name = "addr1", length = 80)
  private String address1;

  @Column(name = "addr2", length = 80)
  private String address2;

  @Column(name = "city", length = 80)
  private String city;

  @Column(name = "state", length = 80)
  private String state;

  @Column(name = "zip", length = 5)
  private String zip;

  @Column(name = "phone", length = 80)
  private String phone;

  public int getSuppId() {
    return suppId;
  }

  public void setSuppId(int suppId) {
    this.suppId = suppId;
  }

  public String getName() {
    return name;
  }

  public void setName(String name) {
    this.name = name;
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

  public String getPhone() {
    return phone;
  }

  public void setPhone(String phone) {
    this.phone = phone;
  }

}
```

FILE: GetAccountByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsername {

  private static final String JPQL = """
      select new Shop.Account(s.username, a.email, a.firstName, a.lastName, a.status, a.address1, a.address2, a.city, a.state, a.zip, a.country, a.phone, p.languagePreference, p.favouriteCategoryId, p.listOption, p.bannerOption, b.bannerName)
      from Account a
      join Signon s on s.username = a.username
      join Profile p on p.userId = a.username
      join BannerData b on p.favouriteCategoryId = b.favouriteCategoryId
      where a.username = :username
      """;

  public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
    TypedQuery<Account> query = em.createQuery(JPQL, Account.class);
    query.setParameter("username", username);
    return query;
  }

}
```

FILE: GetAccountByUsername.jpql | JpqlQuery
```
select new Shop.Account(s.username, a.email, a.firstName, a.lastName, a.status, a.address1, a.address2, a.city, a.state, a.zip, a.country, a.phone, p.languagePreference, p.favouriteCategoryId, p.listOption, p.bannerOption, b.bannerName)
from Account a
join Signon s on s.username = a.username
join Profile p on p.userId = a.username
join BannerData b on p.favouriteCategoryId = b.favouriteCategoryId
where a.username = :username
```

FILE: GetAccountByUsernameAndPassword.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsernameAndPassword {

  private static final String JPQL = """
      select new Shop.Account(s.username, a.email, a.firstName, a.lastName, a.status, a.address1, a.address2, a.city, a.state, a.zip, a.country, a.phone, p.languagePreference, p.favouriteCategoryId, p.listOption, p.bannerOption, b.bannerName)
      from Account a
      join Signon s on s.username = a.username
      join Profile p on p.userId = a.username
      join BannerData b on p.favouriteCategoryId = b.favouriteCategoryId
      where a.username = :username
        and s.password = :password
      """;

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
select new Shop.Account(s.username, a.email, a.firstName, a.lastName, a.status, a.address1, a.address2, a.city, a.state, a.zip, a.country, a.phone, p.languagePreference, p.favouriteCategoryId, p.listOption, p.bannerOption, b.bannerName)
from Account a
join Signon s on s.username = a.username
join Profile p on p.userId = a.username
join BannerData b on p.favouriteCategoryId = b.favouriteCategoryId
where a.username = :username
  and s.password = :password
```

FILE: GetCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategory {

  private static final String JPQL = """
      select c
      from Category c
      where c.categoryId = :categoryId
      """;

  public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
    TypedQuery<Category> query = em.createQuery(JPQL, Category.class);
    query.setParameter("categoryId", categoryId);
    return query;
  }

}
```

FILE: GetCategory.jpql | JpqlQuery
```
select c
from Category c
where c.categoryId = :categoryId
```

FILE: GetCategoryList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategoryList {

  private static final String JPQL = """
      select c
      from Category c
      """;

  public static TypedQuery<Category> getCategoryList(EntityManager em) {
    return em.createQuery(JPQL, Category.class);
  }

}
```

FILE: GetCategoryList.jpql | JpqlQuery
```
select c
from Category c
```

FILE: GetItemListByProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItemListByProduct {

  private static final String JPQL = """
      select new Shop.Item(i.itemId, i.listPrice, i.unitCost, i.supplierId, p.productId, p.name, p.description, p.categoryId, i.status, i.attribute1, i.attribute2, i.attribute3, i.attribute4, i.attribute5)
      from Item i
      join i.product p
      where p.productId = :productId
      """;

  public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
    TypedQuery<Item> query = em.createQuery(JPQL, Item.class);
    query.setParameter("productId", productId);
    return query;
  }

}
```

FILE: GetItemListByProduct.jpql | JpqlQuery
```
select new Shop.Item(i.itemId, i.listPrice, i.unitCost, i.supplierId, p.productId, p.name, p.description, p.categoryId, i.status, i.attribute1, i.attribute2, i.attribute3, i.attribute4, i.attribute5)
from Item i
join i.product p
where p.productId = :productId
```

FILE: GetItem.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItem {

  private static final String JPQL = """
      select new Shop.Item(i.itemId, i.listPrice, i.unitCost, i.supplierId, p.productId, p.name, p.description, p.categoryId, i.status, i.attribute1, i.attribute2, i.attribute3, i.attribute4, i.attribute5, v.quantity)
      from Item i
      join Inventory v on i.itemId = v.itemId
      join i.product p
      where i.itemId = :itemId
      """;

  public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
    TypedQuery<Item> query = em.createQuery(JPQL, Item.class);
    query.setParameter("itemId", itemId);
    return query;
  }

}
```

FILE: GetItem.jpql | JpqlQuery
```
select new Shop.Item(i.itemId, i.listPrice, i.unitCost, i.supplierId, p.productId, p.name, p.description, p.categoryId, i.status, i.attribute1, i.attribute2, i.attribute3, i.attribute4, i.attribute5, v.quantity)
from Item i
join Inventory v on i.itemId = v.itemId
join i.product p
where i.itemId = :itemId
```

FILE: GetInventoryQuantity.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetInventoryQuantity {

  private static final String JPQL = """
      select v.quantity
      from Inventory v
      where v.itemId = :itemId
      """;

  public static Query getInventoryQuantity(EntityManager em, String itemId) {
    Query query = em.createQuery(JPQL);
    query.setParameter("itemId", itemId);
    return query;
  }

}
```

FILE: GetInventoryQuantity.jpql | JpqlQuery
```
select v.quantity
from Inventory v
where v.itemId = :itemId
```

FILE: GetLineItemsByOrderId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetLineItemsByOrderId {

  private static final String JPQL = """
      select l
      from LineItem l
      where l.orderId = :orderId
      """;

  public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
    TypedQuery<LineItem> query = em.createQuery(JPQL, LineItem.class);
    query.setParameter("orderId", orderId);
    return query;
  }

}
```

FILE: GetLineItemsByOrderId.jpql | JpqlQuery
```
select l
from LineItem l
where l.orderId = :orderId
```

FILE: GetOrder.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrder {

  private static final String JPQL = """
      select new Shop.Order(o.orderId, o.username, o.orderDate, o.shipAddress1, o.shipAddress2, o.shipCity, o.shipState, o.shipZip, o.shipCountry, o.billAddress1, o.billAddress2, o.billCity, o.billState, o.billZip, o.billCountry, o.courier, o.totalPrice, o.billToFirstName, o.billToLastName, o.shipToFirstName, o.shipToLastName, o.creditCard, o.expiryDate, o.cardType, o.locale, s.status)
      from Order o
      join OrderStatus s on o.orderId = s.orderId
      where o.orderId = :orderId
      """;

  public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
    TypedQuery<Order> query = em.createQuery(JPQL, Order.class);
    query.setParameter("orderId", orderId);
    return query;
  }

}
```

FILE: GetOrder.jpql | JpqlQuery
```
select new Shop.Order(o.orderId, o.username, o.orderDate, o.shipAddress1, o.shipAddress2, o.shipCity, o.shipState, o.shipZip, o.shipCountry, o.billAddress1, o.billAddress2, o.billCity, o.billState, o.billZip, o.billCountry, o.courier, o.totalPrice, o.billToFirstName, o.billToLastName, o.shipToFirstName, o.shipToLastName, o.creditCard, o.expiryDate, o.cardType, o.locale, s.status)
from Order o
join OrderStatus s on o.orderId = s.orderId
where o.orderId = :orderId
```

FILE: GetOrdersByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrdersByUsername {

  private static final String JPQL = """
      select new Shop.Order(o.orderId, o.username, o.orderDate, o.shipAddress1, o.shipAddress2, o.shipCity, o.shipState, o.shipZip, o.shipCountry, o.billAddress1, o.billAddress2, o.billCity, o.billState, o.billZip, o.billCountry, o.courier, o.totalPrice, o.billToFirstName, o.billToLastName, o.shipToFirstName, o.shipToLastName, o.creditCard, o.expiryDate, o.cardType, o.locale, s.status)
      from Order o
      join OrderStatus s on o.orderId = s.orderId
      where o.username = :username
      order by o.orderDate
      """;

  public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
    TypedQuery<Order> query = em.createQuery(JPQL, Order.class);
    query.setParameter("username", username);
    return query;
  }

}
```

FILE: GetOrdersByUsername.jpql | JpqlQuery
```
select new Shop.Order(o.orderId, o.username, o.orderDate, o.shipAddress1, o.shipAddress2, o.shipCity, o.shipState, o.shipZip, o.shipCountry, o.billAddress1, o.billAddress2, o.billCity, o.billState, o.billZip, o.billCountry, o.courier, o.totalPrice, o.billToFirstName, o.billToLastName, o.shipToFirstName, o.shipToLastName, o.creditCard, o.expiryDate, o.cardType, o.locale, s.status)
from Order o
join OrderStatus s on o.orderId = s.orderId
where o.username = :username
order by o.orderDate
```

FILE: GetProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProduct {

  private static final String JPQL = """
      select p
      from Product p
      where p.productId = :productId
      """;

  public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
    TypedQuery<Product> query = em.createQuery(JPQL, Product.class);
    query.setParameter("productId", productId);
    return query;
  }

}
```

FILE: GetProduct.jpql | JpqlQuery
```
select p
from Product p
where p.productId = :productId
```

FILE: GetProductListByCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProductListByCategory {

  private static final String JPQL = """
      select p
      from Product p
      where p.categoryId = :categoryId
      """;

  public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
    TypedQuery<Product> query = em.createQuery(JPQL, Product.class);
    query.setParameter("categoryId", categoryId);
    return query;
  }

}
```

FILE: GetProductListByCategory.jpql | JpqlQuery
```
select p
from Product p
where p.categoryId = :categoryId
```

FILE: SearchProductList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class SearchProductList {

  private static final String JPQL = """
      select p
      from Product p
      where lower(p.name) like :keywords
      """;

  public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
    TypedQuery<Product> query = em.createQuery(JPQL, Product.class);
    query.setParameter("keywords", keywords);
    return query;
  }

}
```

FILE: SearchProductList.jpql | JpqlQuery
```
select p
from Product p
where lower(p.name) like :keywords
```

FILE: GetSequence.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetSequence {

  private static final String JPQL = """
      select s
      from Sequence s
      where s.name = :name
      """;

  public static TypedQuery<Sequence> getSequence(EntityManager em, Sequence sequence) {
    TypedQuery<Sequence> query = em.createQuery(JPQL, Sequence.class);
    query.setParameter("name", sequence.getName());
    return query;
  }

}
```

FILE: GetSequence.jpql | JpqlQuery
```
select s
from Sequence s
where s.name = :name
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's email address as a system context item (userEmail); it was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, date, model name); it was ignored apart from naming the model in this report."
  ],
  "assumptions": [
    "All classes go into package Shop as the task requires; the input packages org.mybatis.jpetstore.domain/mapper are dropped. The mapper interfaces and XML become one query class plus one .jpql file per select; the write statements are absent from the input and are not translated, and neither is the MyBatis <cache/>.",
    "Each query class is named after its method with an upper-case first letter (e.g. GetAccountByUsername.getAccountByUsername).",
    "Account, Item and Order queries use JPQL constructor expressions (select new Shop.X(...)), so each returned object holds exactly the columns the MyBatis select returns. Account.password stays null, Item.quantity is 0 in getItemListByProduct, and getOrder/getOrdersByUsername return one Order per joined orders/orderstatus row, each with its own status, as the MyBatis result set does. These results are unmanaged instances. Category, Product, LineItem and Sequence queries select the entity itself, because their selects cover exactly one table.",
    "Every MyBatis inner join is written as an explicit JPQL join with the same ON condition. These use the extra entities Signon, Profile, BannerData, Inventory and OrderStatus. Supplier is mapped as well, so all thirteen tables are mapped. LineItemId and OrderStatusId are @IdClass identifier classes (role JavaEntity) for the two composite keys.",
    "Account maps account as its primary table, with signon and profile as secondary tables joined on userid. bannerName is an @Formula correlated subquery on bannerdata via profile.favcategory, which only matters when Account is loaded as an entity. Item maps item, with inventory as a secondary table for quantity, and has a lazy @ManyToOne to Product on productid. Order.status and Order.lineItems, and LineItem.item and LineItem.total, are @Transient.",
    "Annotations are on the fields (field access), so Hibernate does not call the trimming setters (Category.setCategoryId, Product.setProductId) when it loads entities. Values differ from MyBatis only if the stored keys have trailing spaces. The constructor expressions do call setItemId and setProductId, as MyBatis does.",
    "Where a primitive property sits on a nullable column (Item.supplierId, Item.quantity, Account.listOption/bannerOption), the backing field is a wrapper type and the public getter/setter keep the original primitive signature. Null reads as 0/false, matching MyBatis, which leaves primitives at their default when the column is null. Account's boolean options are stored as the raw int: true means non-zero, which mirrors JDBC getBoolean.",
    "Members that depend on classes absent from the input (CartItem, Cart) were removed so that the code compiles: the constructor LineItem(int, CartItem), Order.initOrder(Account, Cart) and Order.addLineItem(CartItem). Public constructors used by the queries, plus explicit no-arg constructors, were added to Account, Item and Order.",
    "getSequence keeps the source signature (Sequence sequence) and binds sequence.getName() to :name, as #{name} does in MyBatis.",
    "getInventoryQuantity returns a projection, so it returns jakarta.persistence.Query; its single result is an Integer.",
    "Order.orderDate stays LocalDateTime over the SQL date column, as in the input, and reads as midnight of the stored date. OrderStatus.timestamp is LocalDate on the quoted column `timestamp`.",
    "The entity names stay the class names, including Order, which HQL accepts as an identifier. searchProductList keeps lower(name) like :keywords; the caller supplies any wildcards, as in MyBatis. Case sensitivity follows the database collation in both versions.",
    "No native SQL was needed, so there are no SqlQuery files. {{schema}} is written in every @Table/@SecondaryTable schema attribute and in the @Formula SQL text."
  ]
}
```