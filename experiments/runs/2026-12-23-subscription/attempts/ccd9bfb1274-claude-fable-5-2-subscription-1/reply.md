FILE: Account.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

/**
 * The Class Account. Maps the table account; the values of the tables signon, profile and bannerdata are carried in
 * transient properties which the account queries fill by a constructor expression.
 */
@Entity
@Table(name = "account", schema = "{{schema}}")
public class Account implements Serializable {

  private static final long serialVersionUID = 8751282105532159742L;

  @Id
  @Column(name = "userid")
  private String username;

  @Transient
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

  @Transient
  private String favouriteCategoryId;

  @Transient
  private String languagePreference;

  @Transient
  private boolean listOption;

  @Transient
  private boolean bannerOption;

  @Transient
  private String bannerName;

  public Account() {
  }

  /**
   * Constructor used by the account queries (one instance per joined row).
   */
  public Account(String username, String email, String firstName, String lastName, String status, String address1,
      String address2, String city, String state, String zip, String country, String phone,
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
    this.listOption = listOption != null && listOption.intValue() != 0;
    this.bannerOption = bannerOption != null && bannerOption.intValue() != 0;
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

  public boolean getListOption() {
    return listOption;
  }

  public void setListOption(boolean listOption) {
    this.listOption = listOption;
  }

  public boolean isBannerOption() {
    return bannerOption;
  }

  public boolean getBannerOption() {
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

FILE: Signon.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * Maps the table signon.
 */
@Entity
@Table(name = "signon", schema = "{{schema}}")
public class Signon implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "username")
  private String username;

  @Column(name = "password")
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

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * Maps the table profile.
 */
@Entity
@Table(name = "profile", schema = "{{schema}}")
public class Profile implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "userid")
  private String username;

  @Column(name = "langpref")
  private String languagePreference;

  @Column(name = "favcategory")
  private String favouriteCategoryId;

  @Column(name = "mylistopt")
  private Integer listOption;

  @Column(name = "banneropt")
  private Integer bannerOption;

  public Profile() {
  }

  public String getUsername() {
    return username;
  }

  public void setUsername(String username) {
    this.username = username;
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

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * Maps the table bannerdata.
 */
@Entity
@Table(name = "bannerdata", schema = "{{schema}}")
public class BannerData implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "favcategory")
  private String favouriteCategoryId;

  @Column(name = "bannername")
  private String bannerName;

  public BannerData() {
  }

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

  private static final long serialVersionUID = 3992469837058393712L;

  @Id
  @Column(name = "catid")
  private String categoryId;

  @Column(name = "name")
  private String name;

  @Column(name = "descn")
  private String description;

  public Category() {
  }

  /**
   * Gets the category id, trimmed as the setter of the source trims it.
   */
  public String getCategoryId() {
    return categoryId == null ? null : categoryId.trim();
  }

  public void setCategoryId(String categoryId) {
    this.categoryId = categoryId == null ? null : categoryId.trim();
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

  public Product() {
  }

  /**
   * Gets the product id, trimmed as the setter of the source trims it.
   */
  public String getProductId() {
    return productId == null ? null : productId.trim();
  }

  public void setProductId(String productId) {
    this.productId = productId == null ? null : productId.trim();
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
import jakarta.persistence.PrimaryKeyJoinColumn;
import jakarta.persistence.SecondaryTable;
import jakarta.persistence.Table;

/**
 * The Class Item. Maps the table item; the quantity comes from the table inventory (secondary table, joined by
 * itemid).
 */
@Entity
@Table(name = "item", schema = "{{schema}}")
@SecondaryTable(name = "inventory", schema = "{{schema}}",
    pkJoinColumns = @PrimaryKeyJoinColumn(name = "itemid", referencedColumnName = "itemid"))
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
  private Integer supplierId;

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

  @ManyToOne(fetch = FetchType.LAZY, optional = false)
  @JoinColumn(name = "productid")
  private Product product;

  @Column(name = "qty", table = "inventory")
  private Integer quantity;

  public Item() {
  }

  /**
   * Gets the item id, trimmed as the setter of the source trims it.
   */
  public String getItemId() {
    return itemId == null ? null : itemId.trim();
  }

  public void setItemId(String itemId) {
    this.itemId = itemId == null ? null : itemId.trim();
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

FILE: Inventory.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * Maps the table inventory.
 */
@Entity
@Table(name = "inventory", schema = "{{schema}}")
public class Inventory implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "itemid")
  private String itemId;

  @Column(name = "qty")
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

FILE: LineItemId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

/**
 * The id class of LineItem: the primary key (orderid, linenum) of the table lineitem.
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
  public boolean equals(Object other) {
    if (this == other) {
      return true;
    }
    if (!(other instanceof LineItemId)) {
      return false;
    }
    LineItemId that = (LineItemId) other;
    return orderId == that.orderId && lineNumber == that.lineNumber;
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
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

/**
 * The Class Order. Maps the table orders; the status comes from the table orderstatus and is filled by the order
 * queries through a constructor expression, one instance per joined row.
 */
@Entity
@Table(name = "orders", schema = "{{schema}}")
public class Order implements Serializable {

  private static final long serialVersionUID = 6321792448424424931L;

  private static final DateTimeFormatter ORDER_DATE_FORMATTER = DateTimeFormatter.ofPattern("yyyy/MM/dd HH:mm:ss");

  @Id
  @Column(name = "orderid")
  private Integer orderId;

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

  @Transient
  private String status;

  @Transient
  private List<LineItem> lineItems = new ArrayList<>();

  public Order() {
  }

  /**
   * Constructor used by the order queries (one instance per joined row of orders and orderstatus).
   */
  public Order(String billAddress1, String billAddress2, String billCity, String billCountry, String billState,
      String billToFirstName, String billToLastName, String billZip, String shipAddress1, String shipAddress2,
      String shipCity, String shipCountry, String shipState, String shipToFirstName, String shipToLastName,
      String shipZip, String cardType, String courier, String creditCard, String expiryDate, String locale,
      LocalDateTime orderDate, Integer orderId, BigDecimal totalPrice, String username, String status) {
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
    return orderId == null ? 0 : orderId.intValue();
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

}
```

FILE: OrderStatusId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

/**
 * The id class of OrderStatus: the primary key (orderid, linenum) of the table orderstatus.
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
  public boolean equals(Object other) {
    if (this == other) {
      return true;
    }
    if (!(other instanceof OrderStatusId)) {
      return false;
    }
    OrderStatusId that = (OrderStatusId) other;
    return orderId == that.orderId && lineNumber == that.lineNumber;
  }

  @Override
  public int hashCode() {
    return Objects.hash(orderId, lineNumber);
  }

}
```

FILE: OrderStatus.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.time.LocalDate;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

/**
 * Maps the table orderstatus.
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

  @Column(name = "status")
  private String status;

  public OrderStatus() {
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

FILE: GetAccountByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsername {

  public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
    String jpql = "select new Shop.Account(s.username, a.email, a.firstName, a.lastName, a.status, "
        + "a.address1, a.address2, a.city, a.state, a.zip, a.country, a.phone, "
        + "p.languagePreference, p.favouriteCategoryId, p.listOption, p.bannerOption, b.bannerName) "
        + "from Account a "
        + "join Signon s on s.username = a.username "
        + "join Profile p on p.username = a.username "
        + "join BannerData b on p.favouriteCategoryId = b.favouriteCategoryId "
        + "where a.username = :username";
    TypedQuery<Account> query = em.createQuery(jpql, Account.class);
    query.setParameter("username", username);
    return query;
  }

}
```

FILE: GetAccountByUsername.jpql | JpqlQuery
```
select new Shop.Account(s.username, a.email, a.firstName, a.lastName, a.status, a.address1, a.address2, a.city, a.state, a.zip, a.country, a.phone, p.languagePreference, p.favouriteCategoryId, p.listOption, p.bannerOption, b.bannerName) from Account a join Signon s on s.username = a.username join Profile p on p.username = a.username join BannerData b on p.favouriteCategoryId = b.favouriteCategoryId where a.username = :username
```

FILE: GetAccountByUsernameAndPassword.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsernameAndPassword {

  public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username,
      String password) {
    String jpql = "select new Shop.Account(s.username, a.email, a.firstName, a.lastName, a.status, "
        + "a.address1, a.address2, a.city, a.state, a.zip, a.country, a.phone, "
        + "p.languagePreference, p.favouriteCategoryId, p.listOption, p.bannerOption, b.bannerName) "
        + "from Account a "
        + "join Signon s on s.username = a.username "
        + "join Profile p on p.username = a.username "
        + "join BannerData b on p.favouriteCategoryId = b.favouriteCategoryId "
        + "where a.username = :username and s.password = :password";
    TypedQuery<Account> query = em.createQuery(jpql, Account.class);
    query.setParameter("username", username);
    query.setParameter("password", password);
    return query;
  }

}
```

FILE: GetAccountByUsernameAndPassword.jpql | JpqlQuery
```
select new Shop.Account(s.username, a.email, a.firstName, a.lastName, a.status, a.address1, a.address2, a.city, a.state, a.zip, a.country, a.phone, p.languagePreference, p.favouriteCategoryId, p.listOption, p.bannerOption, b.bannerName) from Account a join Signon s on s.username = a.username join Profile p on p.username = a.username join BannerData b on p.favouriteCategoryId = b.favouriteCategoryId where a.username = :username and s.password = :password
```

FILE: GetCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategory {

  public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
    String jpql = "select c from Category c where c.categoryId = :categoryId";
    TypedQuery<Category> query = em.createQuery(jpql, Category.class);
    query.setParameter("categoryId", categoryId);
    return query;
  }

}
```

FILE: GetCategory.jpql | JpqlQuery
```
select c from Category c where c.categoryId = :categoryId
```

FILE: GetCategoryList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategoryList {

  public static TypedQuery<Category> getCategoryList(EntityManager em) {
    String jpql = "select c from Category c";
    TypedQuery<Category> query = em.createQuery(jpql, Category.class);
    return query;
  }

}
```

FILE: GetCategoryList.jpql | JpqlQuery
```
select c from Category c
```

FILE: GetItemListByProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItemListByProduct {

  public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
    String jpql = "select i from Item i join fetch i.product where i.product.productId = :productId";
    TypedQuery<Item> query = em.createQuery(jpql, Item.class);
    query.setParameter("productId", productId);
    return query;
  }

}
```

FILE: GetItemListByProduct.jpql | JpqlQuery
```
select i from Item i join fetch i.product where i.product.productId = :productId
```

FILE: GetItem.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItem {

  public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
    String jpql = "select i from Item i join fetch i.product where i.itemId = :itemId and i.quantity is not null";
    TypedQuery<Item> query = em.createQuery(jpql, Item.class);
    query.setParameter("itemId", itemId);
    return query;
  }

}
```

FILE: GetItem.jpql | JpqlQuery
```
select i from Item i join fetch i.product where i.itemId = :itemId and i.quantity is not null
```

FILE: GetInventoryQuantity.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import jakarta.persistence.TypedQuery;

public class GetInventoryQuantity {

  public static Query getInventoryQuantity(EntityManager em, String itemId) {
    String jpql = "select v.quantity from Inventory v where v.itemId = :itemId";
    TypedQuery<Object[]> query = em.createQuery(jpql, Object[].class);
    query.setParameter("itemId", itemId);
    return query;
  }

}
```

FILE: GetInventoryQuantity.jpql | JpqlQuery
```
select v.quantity from Inventory v where v.itemId = :itemId
```

FILE: GetLineItemsByOrderId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetLineItemsByOrderId {

  public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
    String jpql = "select l from LineItem l where l.orderId = :orderId";
    TypedQuery<LineItem> query = em.createQuery(jpql, LineItem.class);
    query.setParameter("orderId", orderId);
    return query;
  }

}
```

FILE: GetLineItemsByOrderId.jpql | JpqlQuery
```
select l from LineItem l where l.orderId = :orderId
```

FILE: GetOrder.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrder {

  public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
    String jpql = "select new Shop.Order(o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState, "
        + "o.billToFirstName, o.billToLastName, o.billZip, "
        + "o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState, "
        + "o.shipToFirstName, o.shipToLastName, o.shipZip, "
        + "o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale, o.orderDate, o.orderId, o.totalPrice, "
        + "o.username, s.status) "
        + "from Order o "
        + "join OrderStatus s on o.orderId = s.orderId "
        + "where o.orderId = :orderId";
    TypedQuery<Order> query = em.createQuery(jpql, Order.class);
    query.setParameter("orderId", orderId);
    return query;
  }

}
```

FILE: GetOrder.jpql | JpqlQuery
```
select new Shop.Order(o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState, o.billToFirstName, o.billToLastName, o.billZip, o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState, o.shipToFirstName, o.shipToLastName, o.shipZip, o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale, o.orderDate, o.orderId, o.totalPrice, o.username, s.status) from Order o join OrderStatus s on o.orderId = s.orderId where o.orderId = :orderId
```

FILE: GetOrdersByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrdersByUsername {

  public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
    String jpql = "select new Shop.Order(o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState, "
        + "o.billToFirstName, o.billToLastName, o.billZip, "
        + "o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState, "
        + "o.shipToFirstName, o.shipToLastName, o.shipZip, "
        + "o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale, o.orderDate, o.orderId, o.totalPrice, "
        + "o.username, s.status) "
        + "from Order o "
        + "join OrderStatus s on o.orderId = s.orderId "
        + "where o.username = :username "
        + "order by o.orderDate";
    TypedQuery<Order> query = em.createQuery(jpql, Order.class);
    query.setParameter("username", username);
    return query;
  }

}
```

FILE: GetOrdersByUsername.jpql | JpqlQuery
```
select new Shop.Order(o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState, o.billToFirstName, o.billToLastName, o.billZip, o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState, o.shipToFirstName, o.shipToLastName, o.shipZip, o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale, o.orderDate, o.orderId, o.totalPrice, o.username, s.status) from Order o join OrderStatus s on o.orderId = s.orderId where o.username = :username order by o.orderDate
```

FILE: GetProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProduct {

  public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
    String jpql = "select p from Product p where p.productId = :productId";
    TypedQuery<Product> query = em.createQuery(jpql, Product.class);
    query.setParameter("productId", productId);
    return query;
  }

}
```

FILE: GetProduct.jpql | JpqlQuery
```
select p from Product p where p.productId = :productId
```

FILE: GetProductListByCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProductListByCategory {

  public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
    String jpql = "select p from Product p where p.categoryId = :categoryId";
    TypedQuery<Product> query = em.createQuery(jpql, Product.class);
    query.setParameter("categoryId", categoryId);
    return query;
  }

}
```

FILE: GetProductListByCategory.jpql | JpqlQuery
```
select p from Product p where p.categoryId = :categoryId
```

FILE: SearchProductList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class SearchProductList {

  public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
    String jpql = "select p from Product p where lower(p.name) like :keywords";
    TypedQuery<Product> query = em.createQuery(jpql, Product.class);
    query.setParameter("keywords", keywords);
    return query;
  }

}
```

FILE: SearchProductList.jpql | JpqlQuery
```
select p from Product p where lower(p.name) like :keywords
```

FILE: GetSequence.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetSequence {

  public static TypedQuery<Sequence> getSequence(EntityManager em, String name) {
    String jpql = "select s from Sequence s where s.name = :name";
    TypedQuery<Sequence> query = em.createQuery(jpql, Sequence.class);
    query.setParameter("name", name);
    return query;
  }

}
```

FILE: GetSequence.jpql | JpqlQuery
```
select s from Sequence s where s.name = :name
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder holding the user's e-mail address; it was ignored and is not repeated here.",
    "The interface supplied an environment block (primary working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of Hibernate ORM 7 and is untested.",
    "The domain classes are put into package Shop; the mapper interfaces and XML files become one query class per select statement.",
    "The insert and update methods of the mapper interfaces have no SQL statement in the input, so they are not translated.",
    "The classes Cart and CartItem are not part of the input; Order.initOrder(Account, Cart), Order.addLineItem(CartItem) and the constructor LineItem(int, CartItem) are therefore omitted.",
    "The table supplier has no class and no query in the input and is not mapped; Item.supplierId stays a plain column value.",
    "Extra entity classes Signon, Profile, BannerData, Inventory and OrderStatus and the id classes LineItemId and OrderStatusId were added to map the tables the queries join; the id classes carry the role JavaEntity because no other role fits.",
    "The account queries use a JPQL constructor expression (select new Shop.Account(...)) over explicit inner entity joins, so that username is SIGNON.USERNAME as in the source and a row exists only when signon, profile and bannerdata rows exist. The returned Account instances are not managed; password, languagePreference, favouriteCategoryId, listOption, bannerOption and bannerName are transient on Account.",
    "The order queries use a constructor expression (select new Shop.Order(...)) over orders inner join orderstatus, because the source returns one row per orderstatus row and one managed entity per orderid could not carry different status values. The returned Order instances are not managed; status is transient on Order.",
    "PROFILE.MYLISTOPT and PROFILE.BANNEROPT (int) become boolean as MyBatis reads them with getBoolean: NULL and 0 give false, any other value gives true. Account has both isListOption/getListOption and isBannerOption/getBannerOption.",
    "Item.quantity is mapped to INVENTORY.QTY through a secondary table (left join). getItem adds 'i.quantity is not null' to reproduce the inner join, QTY being NOT NULL. getItemListByProduct also loads the quantity, which the source leaves at 0; that field is not read for this query.",
    "The inner join to product in the item queries is a fetch join of Item.product; the fetched Product replaces the nested product.* columns of the source.",
    "Nullable int columns read into primitive int properties in the source (Item.supplierId) are held as Integer fields whose getters return 0 for NULL, as MyBatis leaves the primitive default.",
    "The source setters of Category.categoryId, Product.productId and Item.itemId trim the value; Hibernate uses field access here, so the getters return the trimmed value instead.",
    "Order.orderDate stays LocalDateTime over the date column and is expected to come back as midnight of that date, as the MyBatis LocalDateTime handler returns it.",
    "getOrdersByUsername orders by orderDate only, as the source does; rows with equal order dates have no defined order in either version.",
    "getInventoryQuantity passes Object[].class to createQuery so that each row is an Object[] of one element (the quantity as Integer), and returns it as Query; the alias 'value' is not written because it is a JPQL keyword and is not visible in an Object[].",
    "getSequence is translated although it is not in the list of called queries; its parameter is the property name of the source's Sequence parameter, passed as String name.",
    "Order.lineItems, LineItem.item and LineItem.total are transient, since no query of the input fills them from the database.",
    "The column [timestamp] of orderstatus is mapped as a quoted identifier with type LocalDate; no query reads it.",
    "No native SQL is used, so there is no SqlQuery file."
  ]
}
```