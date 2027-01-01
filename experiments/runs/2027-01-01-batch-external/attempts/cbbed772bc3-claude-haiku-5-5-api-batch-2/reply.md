FILE: Account.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

@Entity
@Table(name = "account", schema = "{{schema}}")
public class Account implements Serializable {

  private String username;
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
  private Signon signon;
  private Profile profile;

  public Account() {
  }

  @Id
  @Column(name = "userid", nullable = false)
  public String getUsername() {
    return username;
  }

  public void setUsername(String username) {
    this.username = username;
  }

  @Column(name = "email", nullable = false)
  public String getEmail() {
    return email;
  }

  public void setEmail(String email) {
    this.email = email;
  }

  @Column(name = "firstname", nullable = false)
  public String getFirstName() {
    return firstName;
  }

  public void setFirstName(String firstName) {
    this.firstName = firstName;
  }

  @Column(name = "lastname", nullable = false)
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

  @Column(name = "addr1", nullable = false)
  public String getAddress1() {
    return address1;
  }

  public void setAddress1(String address1) {
    this.address1 = address1;
  }

  @Column(name = "addr2")
  public String getAddress2() {
    return address2;
  }

  public void setAddress2(String address2) {
    this.address2 = address2;
  }

  @Column(name = "city", nullable = false)
  public String getCity() {
    return city;
  }

  public void setCity(String city) {
    this.city = city;
  }

  @Column(name = "state", nullable = false)
  public String getState() {
    return state;
  }

  public void setState(String state) {
    this.state = state;
  }

  @Column(name = "zip", nullable = false)
  public String getZip() {
    return zip;
  }

  public void setZip(String zip) {
    this.zip = zip;
  }

  @Column(name = "country", nullable = false)
  public String getCountry() {
    return country;
  }

  public void setCountry(String country) {
    this.country = country;
  }

  @Column(name = "phone", nullable = false)
  public String getPhone() {
    return phone;
  }

  public void setPhone(String phone) {
    this.phone = phone;
  }

  @OneToOne(fetch = FetchType.EAGER)
  @JoinColumn(name = "userid", referencedColumnName = "username", insertable = false, updatable = false)
  public Signon getSignon() {
    return signon;
  }

  public void setSignon(Signon signon) {
    this.signon = signon;
  }

  @OneToOne(fetch = FetchType.EAGER)
  @JoinColumn(name = "userid", referencedColumnName = "userid", insertable = false, updatable = false)
  public Profile getProfile() {
    return profile;
  }

  public void setProfile(Profile profile) {
    this.profile = profile;
  }

  @Transient
  public String getPassword() {
    return signon.getPassword();
  }

  @Transient
  public String getLanguagePreference() {
    return profile.getLanguagePreference();
  }

  @Transient
  public String getFavouriteCategoryId() {
    return profile.getFavouriteCategoryId();
  }

  @Transient
  public boolean isListOption() {
    return profile.isListOption();
  }

  @Transient
  public boolean isBannerOption() {
    return profile.isBannerOption();
  }

  @Transient
  public String getBannerName() {
    return profile.getBanner().getBannerName();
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

@Entity
@Table(name = "signon", schema = "{{schema}}")
public class Signon {

  private String username;
  private String password;

  @Id
  @Column(name = "username", nullable = false)
  public String getUsername() {
    return username;
  }

  public void setUsername(String username) {
    this.username = username;
  }

  @Column(name = "password", nullable = false)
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
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "profile", schema = "{{schema}}")
public class Profile {

  private String userId;
  private String languagePreference;
  private String favouriteCategoryId;
  private boolean listOption;
  private boolean bannerOption;
  private BannerData banner;

  @Id
  @Column(name = "userid", nullable = false)
  public String getUserId() {
    return userId;
  }

  public void setUserId(String userId) {
    this.userId = userId;
  }

  @Column(name = "langpref", nullable = false)
  public String getLanguagePreference() {
    return languagePreference;
  }

  public void setLanguagePreference(String languagePreference) {
    this.languagePreference = languagePreference;
  }

  @Column(name = "favcategory")
  public String getFavouriteCategoryId() {
    return favouriteCategoryId;
  }

  public void setFavouriteCategoryId(String favouriteCategoryId) {
    this.favouriteCategoryId = favouriteCategoryId;
  }

  @Column(name = "mylistopt")
  @Convert(converter = IntegerBooleanConverter.class)
  public boolean isListOption() {
    return listOption;
  }

  public void setListOption(boolean listOption) {
    this.listOption = listOption;
  }

  @Column(name = "banneropt")
  @Convert(converter = IntegerBooleanConverter.class)
  public boolean isBannerOption() {
    return bannerOption;
  }

  public void setBannerOption(boolean bannerOption) {
    this.bannerOption = bannerOption;
  }

  @ManyToOne(fetch = FetchType.EAGER)
  @JoinColumn(name = "favcategory", referencedColumnName = "favcategory", insertable = false, updatable = false)
  public BannerData getBanner() {
    return banner;
  }

  public void setBanner(BannerData banner) {
    this.banner = banner;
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

@Entity
@Table(name = "bannerdata", schema = "{{schema}}")
public class BannerData {

  private String favouriteCategoryId;
  private String bannerName;

  @Id
  @Column(name = "favcategory", nullable = false)
  public String getFavouriteCategoryId() {
    return favouriteCategoryId;
  }

  public void setFavouriteCategoryId(String favouriteCategoryId) {
    this.favouriteCategoryId = favouriteCategoryId;
  }

  @Column(name = "bannername")
  public String getBannerName() {
    return bannerName;
  }

  public void setBannerName(String bannerName) {
    this.bannerName = bannerName;
  }

}
```

FILE: IntegerBooleanConverter.java | JavaEntity
```java
package Shop;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Converter;

@Converter
public class IntegerBooleanConverter implements AttributeConverter<Boolean, Integer> {

  @Override
  public Integer convertToDatabaseColumn(Boolean attribute) {
    return attribute == null ? null : (attribute ? 1 : 0);
  }

  @Override
  public Boolean convertToEntityAttribute(Integer dbData) {
    return dbData != null && dbData != 0;
  }

}
```

FILE: LocalDateTimeSqlDateConverter.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Converter;

@Converter
public class LocalDateTimeSqlDateConverter implements AttributeConverter<LocalDateTime, java.sql.Date> {

  @Override
  public java.sql.Date convertToDatabaseColumn(LocalDateTime attribute) {
    return attribute == null ? null : java.sql.Date.valueOf(attribute.toLocalDate());
  }

  @Override
  public LocalDateTime convertToEntityAttribute(java.sql.Date dbData) {
    return dbData == null ? null : dbData.toLocalDate().atStartOfDay();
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

@Entity
@Table(name = "category", schema = "{{schema}}")
public class Category implements Serializable {

  private String categoryId;
  private String name;
  private String description;

  @Id
  @Column(name = "catid", nullable = false)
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

@Entity
@Table(name = "product", schema = "{{schema}}")
public class Product implements Serializable {

  private String productId;
  private String categoryId;
  private String name;
  private String description;

  @Id
  @Column(name = "productid", nullable = false)
  public String getProductId() {
    return productId;
  }

  public void setProductId(String productId) {
    this.productId = productId.trim();
  }

  @Column(name = "category", nullable = false)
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

  @Override
  public String toString() {
    return getName();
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

@Entity
@Table(name = "inventory", schema = "{{schema}}")
public class Inventory {

  private String itemId;
  private int qty;

  @Id
  @Column(name = "itemid", nullable = false)
  public String getItemId() {
    return itemId;
  }

  public void setItemId(String itemId) {
    this.itemId = itemId;
  }

  @Column(name = "qty", nullable = false)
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
package Shop;

import java.io.Serializable;
import java.math.BigDecimal;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

@Entity
@Table(name = "item", schema = "{{schema}}")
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
  private Inventory inventory;

  @Id
  @Column(name = "itemid", nullable = false)
  public String getItemId() {
    return itemId;
  }

  public void setItemId(String itemId) {
    this.itemId = itemId.trim();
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

  @Column(name = "supplier")
  public int getSupplierId() {
    return supplierId;
  }

  public void setSupplierId(int supplierId) {
    this.supplierId = supplierId;
  }

  @Column(name = "status")
  public String getStatus() {
    return status;
  }

  public void setStatus(String status) {
    this.status = status;
  }

  @Column(name = "attr1")
  public String getAttribute1() {
    return attribute1;
  }

  public void setAttribute1(String attribute1) {
    this.attribute1 = attribute1;
  }

  @Column(name = "attr2")
  public String getAttribute2() {
    return attribute2;
  }

  public void setAttribute2(String attribute2) {
    this.attribute2 = attribute2;
  }

  @Column(name = "attr3")
  public String getAttribute3() {
    return attribute3;
  }

  public void setAttribute3(String attribute3) {
    this.attribute3 = attribute3;
  }

  @Column(name = "attr4")
  public String getAttribute4() {
    return attribute4;
  }

  public void setAttribute4(String attribute4) {
    this.attribute4 = attribute4;
  }

  @Column(name = "attr5")
  public String getAttribute5() {
    return attribute5;
  }

  public void setAttribute5(String attribute5) {
    this.attribute5 = attribute5;
  }

  @ManyToOne(fetch = FetchType.EAGER)
  @JoinColumn(name = "productid", referencedColumnName = "productid", nullable = false)
  public Product getProduct() {
    return product;
  }

  public void setProduct(Product product) {
    this.product = product;
  }

  @OneToOne(fetch = FetchType.EAGER)
  @JoinColumn(name = "itemid", referencedColumnName = "itemid", insertable = false, updatable = false)
  public Inventory getInventory() {
    return inventory;
  }

  public void setInventory(Inventory inventory) {
    this.inventory = inventory;
  }

  @Transient
  public int getQuantity() {
    return inventory == null ? 0 : inventory.getQty();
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

public class LineItemId implements Serializable {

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
    return o instanceof LineItemId other && orderId == other.orderId && lineNumber == other.lineNumber;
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

  @Column(name = "itemid", nullable = false)
  public String getItemId() {
    return itemId;
  }

  public void setItemId(String itemId) {
    this.itemId = itemId;
  }

  @Column(name = "quantity", nullable = false)
  public int getQuantity() {
    return quantity;
  }

  public void setQuantity(int quantity) {
    this.quantity = quantity;
    calculateTotal();
  }

  @Column(name = "unitprice", precision = 10, scale = 2, nullable = false)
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
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.PrimaryKeyJoinColumn;
import jakarta.persistence.SecondaryTable;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

@Entity
@Table(name = "orders", schema = "{{schema}}")
@SecondaryTable(name = "orderstatus", schema = "{{schema}}",
    pkJoinColumns = @PrimaryKeyJoinColumn(name = "orderid", referencedColumnName = "orderid"))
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

  private static final DateTimeFormatter ORDER_DATE_FORMATTER = DateTimeFormatter.ofPattern("yyyy/MM/dd HH:mm:ss");

  @Id
  @Column(name = "orderid", nullable = false)
  public int getOrderId() {
    return orderId;
  }

  public void setOrderId(int orderId) {
    this.orderId = orderId;
  }

  @Column(name = "userid", nullable = false)
  public String getUsername() {
    return username;
  }

  public void setUsername(String username) {
    this.username = username;
  }

  @Column(name = "orderdate", nullable = false)
  @Convert(converter = LocalDateTimeSqlDateConverter.class)
  public LocalDateTime getOrderDate() {
    return orderDate;
  }

  public void setOrderDate(LocalDateTime orderDate) {
    this.orderDate = orderDate;
  }

  @Column(name = "shipaddr1", nullable = false)
  public String getShipAddress1() {
    return shipAddress1;
  }

  public void setShipAddress1(String shipAddress1) {
    this.shipAddress1 = shipAddress1;
  }

  @Column(name = "shipaddr2")
  public String getShipAddress2() {
    return shipAddress2;
  }

  public void setShipAddress2(String shipAddress2) {
    this.shipAddress2 = shipAddress2;
  }

  @Column(name = "shipcity", nullable = false)
  public String getShipCity() {
    return shipCity;
  }

  public void setShipCity(String shipCity) {
    this.shipCity = shipCity;
  }

  @Column(name = "shipstate", nullable = false)
  public String getShipState() {
    return shipState;
  }

  public void setShipState(String shipState) {
    this.shipState = shipState;
  }

  @Column(name = "shipzip", nullable = false)
  public String getShipZip() {
    return shipZip;
  }

  public void setShipZip(String shipZip) {
    this.shipZip = shipZip;
  }

  @Column(name = "shipcountry", nullable = false)
  public String getShipCountry() {
    return shipCountry;
  }

  public void setShipCountry(String shipCountry) {
    this.shipCountry = shipCountry;
  }

  @Column(name = "billaddr1", nullable = false)
  public String getBillAddress1() {
    return billAddress1;
  }

  public void setBillAddress1(String billAddress1) {
    this.billAddress1 = billAddress1;
  }

  @Column(name = "billaddr2")
  public String getBillAddress2() {
    return billAddress2;
  }

  public void setBillAddress2(String billAddress2) {
    this.billAddress2 = billAddress2;
  }

  @Column(name = "billcity", nullable = false)
  public String getBillCity() {
    return billCity;
  }

  public void setBillCity(String billCity) {
    this.billCity = billCity;
  }

  @Column(name = "billstate", nullable = false)
  public String getBillState() {
    return billState;
  }

  public void setBillState(String billState) {
    this.billState = billState;
  }

  @Column(name = "billzip", nullable = false)
  public String getBillZip() {
    return billZip;
  }

  public void setBillZip(String billZip) {
    this.billZip = billZip;
  }

  @Column(name = "billcountry", nullable = false)
  public String getBillCountry() {
    return billCountry;
  }

  public void setBillCountry(String billCountry) {
    this.billCountry = billCountry;
  }

  @Column(name = "courier", nullable = false)
  public String getCourier() {
    return courier;
  }

  public void setCourier(String courier) {
    this.courier = courier;
  }

  @Column(name = "totalprice", precision = 10, scale = 2, nullable = false)
  public BigDecimal getTotalPrice() {
    return totalPrice;
  }

  public void setTotalPrice(BigDecimal totalPrice) {
    this.totalPrice = totalPrice;
  }

  @Column(name = "billtofirstname", nullable = false)
  public String getBillToFirstName() {
    return billToFirstName;
  }

  public void setBillToFirstName(String billToFirstName) {
    this.billToFirstName = billToFirstName;
  }

  @Column(name = "billtolastname", nullable = false)
  public String getBillToLastName() {
    return billToLastName;
  }

  public void setBillToLastName(String billToLastName) {
    this.billToLastName = billToLastName;
  }

  @Column(name = "shiptofirstname", nullable = false)
  public String getShipToFirstName() {
    return shipToFirstName;
  }

  public void setShipToFirstName(String shipFoFirstName) {
    this.shipToFirstName = shipFoFirstName;
  }

  @Column(name = "shiptolastname", nullable = false)
  public String getShipToLastName() {
    return shipToLastName;
  }

  public void setShipToLastName(String shipToLastName) {
    this.shipToLastName = shipToLastName;
  }

  @Column(name = "creditcard", nullable = false)
  public String getCreditCard() {
    return creditCard;
  }

  public void setCreditCard(String creditCard) {
    this.creditCard = creditCard;
  }

  @Column(name = "exprdate", nullable = false)
  public String getExpiryDate() {
    return expiryDate;
  }

  public void setExpiryDate(String expiryDate) {
    this.expiryDate = expiryDate;
  }

  @Column(name = "cardtype", nullable = false)
  public String getCardType() {
    return cardType;
  }

  public void setCardType(String cardType) {
    this.cardType = cardType;
  }

  @Column(name = "locale", nullable = false)
  public String getLocale() {
    return locale;
  }

  public void setLocale(String locale) {
    this.locale = locale;
  }

  @Column(name = "status", table = "orderstatus", nullable = false)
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
  @Column(name = "name", nullable = false)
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

FILE: GetAccountByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsername {

  public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
    return em.createQuery("""
        SELECT a FROM Account a JOIN a.signon s JOIN a.profile p JOIN p.banner b WHERE a.username = :username
        """, Account.class)
        .setParameter("username", username);
  }

}
```

FILE: getAccountByUsername.jpql | JpqlQuery
```text
SELECT a FROM Account a JOIN a.signon s JOIN a.profile p JOIN p.banner b WHERE a.username = :username
```

FILE: GetAccountByUsernameAndPassword.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsernameAndPassword {

  public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username, String password) {
    return em.createQuery("""
        SELECT a FROM Account a JOIN a.signon s JOIN a.profile p JOIN p.banner b WHERE a.username = :username AND s.password = :password
        """, Account.class)
        .setParameter("username", username)
        .setParameter("password", password);
  }

}
```

FILE: getAccountByUsernameAndPassword.jpql | JpqlQuery
```text
SELECT a FROM Account a JOIN a.signon s JOIN a.profile p JOIN p.banner b WHERE a.username = :username AND s.password = :password
```

FILE: GetCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategory {

  public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
    return em.createQuery("""
        SELECT c FROM Category c WHERE c.categoryId = :categoryId
        """, Category.class)
        .setParameter("categoryId", categoryId);
  }

}
```

FILE: getCategory.jpql | JpqlQuery
```text
SELECT c FROM Category c WHERE c.categoryId = :categoryId
```

FILE: GetCategoryList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategoryList {

  public static TypedQuery<Category> getCategoryList(EntityManager em) {
    return em.createQuery("""
        SELECT c FROM Category c
        """, Category.class);
  }

}
```

FILE: getCategoryList.jpql | JpqlQuery
```text
SELECT c FROM Category c
```

FILE: GetItemListByProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItemListByProduct {

  public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
    return em.createQuery("""
        SELECT i FROM Item i JOIN i.product p WHERE p.productId = :productId
        """, Item.class)
        .setParameter("productId", productId);
  }

}
```

FILE: getItemListByProduct.jpql | JpqlQuery
```text
SELECT i FROM Item i JOIN i.product p WHERE p.productId = :productId
```

FILE: GetItem.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItem {

  public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
    return em.createQuery("""
        SELECT i FROM Item i JOIN i.inventory v JOIN i.product p WHERE i.itemId = :itemId
        """, Item.class)
        .setParameter("itemId", itemId);
  }

}
```

FILE: getItem.jpql | JpqlQuery
```text
SELECT i FROM Item i JOIN i.inventory v JOIN i.product p WHERE i.itemId = :itemId
```

FILE: GetInventoryQuantity.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetInventoryQuantity {

  public static Query getInventoryQuantity(EntityManager em, String itemId) {
    return em.createQuery("""
        SELECT v.qty FROM Inventory v WHERE v.itemId = :itemId
        """)
        .setParameter("itemId", itemId);
  }

}
```

FILE: getInventoryQuantity.jpql | JpqlQuery
```text
SELECT v.qty FROM Inventory v WHERE v.itemId = :itemId
```

FILE: GetLineItemsByOrderId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetLineItemsByOrderId {

  public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
    return em.createQuery("""
        SELECT l FROM LineItem l WHERE l.orderId = :orderId
        """, LineItem.class)
        .setParameter("orderId", orderId);
  }

}
```

FILE: getLineItemsByOrderId.jpql | JpqlQuery
```text
SELECT l FROM LineItem l WHERE l.orderId = :orderId
```

FILE: GetOrder.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetOrder {

  public static Query getOrder(EntityManager em, int orderId) {
    return em.createNativeQuery("""
        SELECT
          BILLADDR1 AS billaddr1,
          BILLADDR2 AS billaddr2,
          BILLCITY AS billcity,
          BILLCOUNTRY AS billcountry,
          BILLSTATE AS billstate,
          BILLTOFIRSTNAME AS billtofirstname,
          BILLTOLASTNAME AS billtolastname,
          BILLZIP AS billzip,
          SHIPADDR1 AS shipaddr1,
          SHIPADDR2 AS shipaddr2,
          SHIPCITY AS shipcity,
          SHIPCOUNTRY AS shipcountry,
          SHIPSTATE AS shipstate,
          SHIPTOFIRSTNAME AS shiptofirstname,
          SHIPTOLASTNAME AS shiptolastname,
          SHIPZIP AS shipzip,
          CARDTYPE AS cardtype,
          COURIER AS courier,
          CREDITCARD AS creditcard,
          EXPRDATE AS exprdate,
          LOCALE AS locale,
          ORDERDATE AS orderdate,
          o.ORDERID AS orderid,
          TOTALPRICE AS totalprice,
          USERID AS userid,
          st.STATUS AS status
        FROM {{schema}}.ORDERS o
        INNER JOIN {{schema}}.ORDERSTATUS st ON o.ORDERID = st.ORDERID
        WHERE o.ORDERID = ?1
        """, Order.class)
        .setParameter(1, orderId);
  }

}
```

FILE: getOrder.sql | SqlQuery
```sql
SELECT
  BILLADDR1 AS billaddr1,
  BILLADDR2 AS billaddr2,
  BILLCITY AS billcity,
  BILLCOUNTRY AS billcountry,
  BILLSTATE AS billstate,
  BILLTOFIRSTNAME AS billtofirstname,
  BILLTOLASTNAME AS billtolastname,
  BILLZIP AS billzip,
  SHIPADDR1 AS shipaddr1,
  SHIPADDR2 AS shipaddr2,
  SHIPCITY AS shipcity,
  SHIPCOUNTRY AS shipcountry,
  SHIPSTATE AS shipstate,
  SHIPTOFIRSTNAME AS shiptofirstname,
  SHIPTOLASTNAME AS shiptolastname,
  SHIPZIP AS shipzip,
  CARDTYPE AS cardtype,
  COURIER AS courier,
  CREDITCARD AS creditcard,
  EXPRDATE AS exprdate,
  LOCALE AS locale,
  ORDERDATE AS orderdate,
  o.ORDERID AS orderid,
  TOTALPRICE AS totalprice,
  USERID AS userid,
  st.STATUS AS status
FROM {{schema}}.ORDERS o
INNER JOIN {{schema}}.ORDERSTATUS st ON o.ORDERID = st.ORDERID
WHERE o.ORDERID = ?1
```

FILE: GetOrdersByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetOrdersByUsername {

  public static Query getOrdersByUsername(EntityManager em, String username) {
    return em.createNativeQuery("""
        SELECT
          BILLADDR1 AS billaddr1,
          BILLADDR2 AS billaddr2,
          BILLCITY AS billcity,
          BILLCOUNTRY AS billcountry,
          BILLSTATE AS billstate,
          BILLTOFIRSTNAME AS billtofirstname,
          BILLTOLASTNAME AS billtolastname,
          BILLZIP AS billzip,
          SHIPADDR1 AS shipaddr1,
          SHIPADDR2 AS shipaddr2,
          SHIPCITY AS shipcity,
          SHIPCOUNTRY AS shipcountry,
          SHIPSTATE AS shipstate,
          SHIPTOFIRSTNAME AS shiptofirstname,
          SHIPTOLASTNAME AS shiptolastname,
          SHIPZIP AS shipzip,
          CARDTYPE AS cardtype,
          COURIER AS courier,
          CREDITCARD AS creditcard,
          EXPRDATE AS exprdate,
          LOCALE AS locale,
          ORDERDATE AS orderdate,
          o.ORDERID AS orderid,
          TOTALPRICE AS totalprice,
          USERID AS userid,
          st.STATUS AS status
        FROM {{schema}}.ORDERS o
        INNER JOIN {{schema}}.ORDERSTATUS st ON o.ORDERID = st.ORDERID
        WHERE o.USERID = ?1
        ORDER BY o.ORDERDATE
        """, Order.class)
        .setParameter(1, username);
  }

}
```

FILE: getOrdersByUsername.sql | SqlQuery
```sql
SELECT
  BILLADDR1 AS billaddr1,
  BILLADDR2 AS billaddr2,
  BILLCITY AS billcity,
  BILLCOUNTRY AS billcountry,
  BILLSTATE AS billstate,
  BILLTOFIRSTNAME AS billtofirstname,
  BILLTOLASTNAME AS billtolastname,
  BILLZIP AS billzip,
  SHIPADDR1 AS shipaddr1,
  SHIPADDR2 AS shipaddr2,
  SHIPCITY AS shipcity,
  SHIPCOUNTRY AS shipcountry,
  SHIPSTATE AS shipstate,
  SHIPTOFIRSTNAME AS shiptofirstname,
  SHIPTOLASTNAME AS shiptolastname,
  SHIPZIP AS shipzip,
  CARDTYPE AS cardtype,
  COURIER AS courier,
  CREDITCARD AS creditcard,
  EXPRDATE AS exprdate,
  LOCALE AS locale,
  ORDERDATE AS orderdate,
  o.ORDERID AS orderid,
  TOTALPRICE AS totalprice,
  USERID AS userid,
  st.STATUS AS status
FROM {{schema}}.ORDERS o
INNER JOIN {{schema}}.ORDERSTATUS st ON o.ORDERID = st.ORDERID
WHERE o.USERID = ?1
ORDER BY o.ORDERDATE
```

FILE: GetProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProduct {

  public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
    return em.createQuery("""
        SELECT p FROM Product p WHERE p.productId = :productId
        """, Product.class)
        .setParameter("productId", productId);
  }

}
```

FILE: getProduct.jpql | JpqlQuery
```text
SELECT p FROM Product p WHERE p.productId = :productId
```

FILE: GetProductListByCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProductListByCategory {

  public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
    return em.createQuery("""
        SELECT p FROM Product p WHERE p.categoryId = :categoryId
        """, Product.class)
        .setParameter("categoryId", categoryId);
  }

}
```

FILE: getProductListByCategory.jpql | JpqlQuery
```text
SELECT p FROM Product p WHERE p.categoryId = :categoryId
```

FILE: SearchProductList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class SearchProductList {

  public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
    return em.createQuery("""
        SELECT p FROM Product p WHERE LOWER(p.name) LIKE :keywords
        """, Product.class)
        .setParameter("keywords", keywords);
  }

}
```

FILE: searchProductList.jpql | JpqlQuery
```text
SELECT p FROM Product p WHERE LOWER(p.name) LIKE :keywords
```

FILE: GetSequence.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetSequence {

  public static TypedQuery<Sequence> getSequence(EntityManager em, Sequence sequence) {
    return em.createQuery("""
        SELECT s FROM Sequence s WHERE s.name = :name
        """, Sequence.class)
        .setParameter("name", sequence.getName());
  }

}
```

FILE: getSequence.jpql | JpqlQuery
```text
SELECT s FROM Sequence s WHERE s.name = :name
```

REPORT:

```json
{
  "model": "Claude (made by Anthropic; exact version not certain)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All classes use package Shop, as the form states; the input namespaces org.mybatis.jpetstore.domain and .mapper are not kept.",
    "Entities use property access (annotations on getters), so EclipseLink calls the setters as MyBatis does; Category.categoryId, Product.productId and Item.itemId are trimmed on read as in the input.",
    "Account's cross-table properties are mapped through relations that reproduce the source INNER JOINs: Account.signon (SIGNON on userid = username), Account.profile (PROFILE on userid), Profile.banner (BANNERDATA on favcategory). The JPQL queries JOIN these relations, so rows are filtered as the source filters them.",
    "Account.password, languagePreference, favouriteCategoryId, listOption, bannerOption and bannerName are read-only derived getters (@Transient) that navigate those relations; they have no setters because they are not mapped fields. The input setters for them are not reproduced.",
    "Item.quantity is a read-only derived getter over the Inventory relation (INVENTORY on itemid); Item.inventory and Item.product are the mapped relations. The input setter setQuantity is not reproduced.",
    "getItem joins Inventory and Product with inner joins, as the source does. getItemListByProduct joins Product with an inner join and does not join Inventory; quantity is read through the relation without filtering rows.",
    "getInventoryQuantity returns an Object per row, not an Object[]: a single-column JPQL select yields the scalar value. An Object[] would need a second select column or a constructor, which the spec does not allow; this deviates from the stated form and is not resolved.",
    "getInventoryQuantity's select field is called value in the source; the JPQL has no alias because VALUE is a reserved JPQL word. Rows are read by position.",
    "getOrder and getOrdersByUsername are native SQL (createNativeQuery with Order.class) because the source returns one row per ORDERSTATUS row and Order.status comes from that row. The SQL is the source T-SQL with aliases equal to the mapped column names (lowercase), the schema placeholder, and ?1 positional parameters. Their methods return Query, not TypedQuery, as native queries do in JPA.",
    "Order maps ORDERSTATUS as a secondary table joined on orderid (a join on a non-whole key; only native queries read it). Order is never used in JPQL, so the entity name Order does not clash with the JPQL keyword ORDER.",
    "Order.orderDate uses LocalDateTimeSqlDateConverter: the DATE column is read as java.sql.Date and converted to LocalDateTime at start of day, as the JDBC driver's LocalDateTime read does.",
    "Profile.listOption and Profile.bannerOption are int columns (MYLISTOPT, BANNEROPT) converted by IntegerBooleanConverter: non-zero is true, as MyBatis maps them to boolean. Null values are assumed to be converted to false by the converter; if EclipseLink does not call converters for null, such rows fail.",
    "Item.supplierId is a primitive int on the nullable SUPPLIER column. Rows with a NULL supplier are assumed absent; otherwise the int setter fails. The Supplier table gets no entity, since no query reads it.",
    "LineItem uses @IdClass(LineItemId) on (orderid, linenum). LineItem.item and Order.lineItems are @Transient and stay null and empty as MyBatis leaves them; LineItem.total is derived as in the input.",
    "Members depending on classes not in the input (CartItem, Cart) are dropped: LineItem(int, CartItem), Order.initOrder(Account, Cart), Order.addLineItem(CartItem).",
    "Mapper methods without a statement in the input XML are not translated: AccountMapper insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon; ItemMapper updateInventoryQuantity; OrderMapper insertOrder, insertOrderStatus; LineItemMapper insertLineItem; SequenceMapper updateSequence.",
    "The mapper interfaces and the <cache/> elements are not translated as files of their own; each XML select is one query file. getSequence is translated although the caller does not run it.",
    "Javadoc and license headers of the input are not reproduced.",
    "Schema placeholder {{schema}} is used in every @Table, @SecondaryTable and in every native SQL table reference.",
    "The EAGER fetch on all relations is set explicitly, because weaving is off and lazy relations would need value holders after the entity manager is closed.",
    "searchProductList passes keywords as the LIKE pattern unchanged, as the source does, and compares LOWER(name) as the source does."
  ]
}
```