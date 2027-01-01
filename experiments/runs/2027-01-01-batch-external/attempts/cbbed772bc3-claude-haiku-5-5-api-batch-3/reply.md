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

@Entity
@Table(name = "account", schema = "{{schema}}")
public class Account implements Serializable {

  private static final long serialVersionUID = 8751282105532159742L;

  @Id
  @Column(name = "userid")
  private String username;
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

  @OneToOne(fetch = FetchType.EAGER, optional = false)
  @JoinColumn(name = "userid", referencedColumnName = "username", insertable = false, updatable = false)
  private Signon signon;

  @OneToOne(fetch = FetchType.EAGER, optional = false)
  @JoinColumn(name = "userid", referencedColumnName = "userid", insertable = false, updatable = false)
  private Profile profile;

  public String getUsername() { return username; }
  public void setUsername(String username) { this.username = username; }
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

  public Signon getSignon() { return signon; }
  public void setSignon(Signon signon) { this.signon = signon; }
  public Profile getProfile() { return profile; }
  public void setProfile(Profile profile) { this.profile = profile; }

  public String getPassword() { return signon.getPassword(); }
  public void setPassword(String password) { signon.setPassword(password); }
  public String getLanguagePreference() { return profile.getLanguagePreference(); }
  public void setLanguagePreference(String languagePreference) { profile.setLanguagePreference(languagePreference); }
  public String getFavouriteCategoryId() { return profile.getFavouriteCategoryId(); }
  public void setFavouriteCategoryId(String favouriteCategoryId) { profile.setFavouriteCategoryId(favouriteCategoryId); }
  public boolean isListOption() { return profile.isListOption(); }
  public void setListOption(boolean listOption) { profile.setListOption(listOption); }
  public boolean isBannerOption() { return profile.isBannerOption(); }
  public void setBannerOption(boolean bannerOption) { profile.setBannerOption(bannerOption); }
  public String getBannerName() { return profile.getBannerData().getBannerName(); }
  public void setBannerName(String bannerName) { profile.getBannerData().setBannerName(bannerName); }

}
```

FILE: Profile.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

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
public class Profile implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "userid")
  private String userId;
  @Column(name = "langpref")
  private String languagePreference;
  @Column(name = "favcategory")
  private String favouriteCategoryId;
  @Convert(converter = IntBooleanConverter.class)
  @Column(name = "mylistopt")
  private boolean listOption;
  @Convert(converter = IntBooleanConverter.class)
  @Column(name = "banneropt")
  private boolean bannerOption;

  @ManyToOne(fetch = FetchType.EAGER, optional = false)
  @JoinColumn(name = "favcategory", referencedColumnName = "favcategory", insertable = false, updatable = false)
  private BannerData bannerData;

  public String getUserId() { return userId; }
  public void setUserId(String userId) { this.userId = userId; }
  public String getLanguagePreference() { return languagePreference; }
  public void setLanguagePreference(String languagePreference) { this.languagePreference = languagePreference; }
  public String getFavouriteCategoryId() { return favouriteCategoryId; }
  public void setFavouriteCategoryId(String favouriteCategoryId) { this.favouriteCategoryId = favouriteCategoryId; }
  public boolean isListOption() { return listOption; }
  public void setListOption(boolean listOption) { this.listOption = listOption; }
  public boolean isBannerOption() { return bannerOption; }
  public void setBannerOption(boolean bannerOption) { this.bannerOption = bannerOption; }
  public BannerData getBannerData() { return bannerData; }
  public void setBannerData(BannerData bannerData) { this.bannerData = bannerData; }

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

@Entity
@Table(name = "bannerdata", schema = "{{schema}}")
public class BannerData implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "favcategory")
  private String favCategory;
  @Column(name = "bannername")
  private String bannerName;

  public String getFavCategory() { return favCategory; }
  public void setFavCategory(String favCategory) { this.favCategory = favCategory; }
  public String getBannerName() { return bannerName; }
  public void setBannerName(String bannerName) { this.bannerName = bannerName; }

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

@Entity
@Table(name = "signon", schema = "{{schema}}")
public class Signon implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "username")
  private String username;
  @Column(name = "password")
  private String password;

  public String getUsername() { return username; }
  public void setUsername(String username) { this.username = username; }
  public String getPassword() { return password; }
  public void setPassword(String password) { this.password = password; }

}
```

FILE: IntBooleanConverter.java | JavaEntity
```java
package Shop;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Converter;

@Converter
public class IntBooleanConverter implements AttributeConverter<Boolean, Integer> {

  @Override
  public Integer convertToDatabaseColumn(Boolean value) {
    return value == null ? null : (value ? 1 : 0);
  }

  @Override
  public Boolean convertToEntityAttribute(Integer value) {
    return value != null && value != 0;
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

@Entity
@Table(name = "inventory", schema = "{{schema}}")
public class Inventory implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "itemid")
  private String itemId;
  @Column(name = "qty")
  private int quantity;

  public String getItemId() { return itemId; }
  public void setItemId(String itemId) { this.itemId = itemId; }
  public int getQuantity() { return quantity; }
  public void setQuantity(int quantity) { this.quantity = quantity; }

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
  @ManyToOne(fetch = FetchType.EAGER, optional = false)
  @JoinColumn(name = "productid", referencedColumnName = "productid")
  private Product product;
  @Column(name = "qty", table = "inventory")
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

FILE: LineItemId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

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

  @Override
  public boolean equals(Object o) {
    if (this == o) {
      return true;
    }
    if (!(o instanceof LineItemId other)) {
      return false;
    }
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
import jakarta.persistence.PrimaryKeyJoinColumn;
import jakarta.persistence.SecondaryTable;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

@Entity(name = "OrderEntity")
@Table(name = "orders", schema = "{{schema}}")
@SecondaryTable(name = "orderstatus", schema = "{{schema}}",
    pkJoinColumns = @PrimaryKeyJoinColumn(name = "orderid", referencedColumnName = "orderid"))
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
  @Column(name = "status", table = "orderstatus")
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
  public void setShipToFirstName(String shipToFirstName) { this.shipToFirstName = shipToFirstName; }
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

FILE: getAccountByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getAccountByUsername {

  private static final String JPQL = """
      SELECT a FROM Account a
      JOIN a.signon s
      JOIN a.profile p
      JOIN p.bannerData b
      WHERE a.username = :username
      """;

  public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
    return em.createQuery(JPQL, Account.class)
        .setParameter("username", username);
  }

}
```

FILE: getAccountByUsername.jpql | JpqlQuery
```
SELECT a FROM Account a
JOIN a.signon s
JOIN a.profile p
JOIN p.bannerData b
WHERE a.username = :username
```

FILE: getAccountByUsernameAndPassword.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getAccountByUsernameAndPassword {

  private static final String JPQL = """
      SELECT a FROM Account a
      JOIN a.signon s
      JOIN a.profile p
      JOIN p.bannerData b
      WHERE a.username = :username
      AND s.password = :password
      """;

  public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username,
      String password) {
    return em.createQuery(JPQL, Account.class)
        .setParameter("username", username)
        .setParameter("password", password);
  }

}
```

FILE: getAccountByUsernameAndPassword.jpql | JpqlQuery
```
SELECT a FROM Account a
JOIN a.signon s
JOIN a.profile p
JOIN p.bannerData b
WHERE a.username = :username
AND s.password = :password
```

FILE: getCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getCategory {

  private static final String JPQL = """
      SELECT c FROM Category c
      WHERE c.categoryId = :categoryId
      """;

  public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
    return em.createQuery(JPQL, Category.class)
        .setParameter("categoryId", categoryId);
  }

}
```

FILE: getCategory.jpql | JpqlQuery
```
SELECT c FROM Category c
WHERE c.categoryId = :categoryId
```

FILE: getCategoryList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getCategoryList {

  private static final String JPQL = """
      SELECT c FROM Category c
      """;

  public static TypedQuery<Category> getCategoryList(EntityManager em) {
    return em.createQuery(JPQL, Category.class);
  }

}
```

FILE: getCategoryList.jpql | JpqlQuery
```
SELECT c FROM Category c
```

FILE: getItemListByProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getItemListByProduct {

  private static final String JPQL = """
      SELECT i FROM Item i
      JOIN i.product p
      WHERE p.productId = :productId
      """;

  public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
    return em.createQuery(JPQL, Item.class)
        .setParameter("productId", productId);
  }

}
```

FILE: getItemListByProduct.jpql | JpqlQuery
```
SELECT i FROM Item i
JOIN i.product p
WHERE p.productId = :productId
```

FILE: getItem.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getItem {

  private static final String JPQL = """
      SELECT i FROM Item i
      JOIN i.product p
      WHERE i.itemId = :itemId
      AND i.quantity IS NOT NULL
      """;

  public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
    return em.createQuery(JPQL, Item.class)
        .setParameter("itemId", itemId);
  }

}
```

FILE: getItem.jpql | JpqlQuery
```
SELECT i FROM Item i
JOIN i.product p
WHERE i.itemId = :itemId
AND i.quantity IS NOT NULL
```

FILE: getInventoryQuantity.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getInventoryQuantity {

  private static final String JPQL = """
      SELECT v.quantity FROM Inventory v
      WHERE v.itemId = :itemId
      """;

  public static Query getInventoryQuantity(EntityManager em, String itemId) {
    return em.createQuery(JPQL)
        .setParameter("itemId", itemId);
  }

}
```

FILE: getInventoryQuantity.jpql | JpqlQuery
```
SELECT v.quantity FROM Inventory v
WHERE v.itemId = :itemId
```

FILE: getLineItemsByOrderId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getLineItemsByOrderId {

  private static final String JPQL = """
      SELECT l FROM LineItem l
      WHERE l.orderId = :orderId
      """;

  public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
    return em.createQuery(JPQL, LineItem.class)
        .setParameter("orderId", orderId);
  }

}
```

FILE: getLineItemsByOrderId.jpql | JpqlQuery
```
SELECT l FROM LineItem l
WHERE l.orderId = :orderId
```

FILE: getOrder.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getOrder {

  private static final String JPQL = """
      SELECT o FROM OrderEntity o
      WHERE o.orderId = :orderId
      AND o.status IS NOT NULL
      """;

  public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
    return em.createQuery(JPQL, Order.class)
        .setParameter("orderId", orderId);
  }

}
```

FILE: getOrder.jpql | JpqlQuery
```
SELECT o FROM OrderEntity o
WHERE o.orderId = :orderId
AND o.status IS NOT NULL
```

FILE: getOrdersByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getOrdersByUsername {

  private static final String JPQL = """
      SELECT o FROM OrderEntity o
      WHERE o.username = :username
      AND o.status IS NOT NULL
      ORDER BY o.orderDate
      """;

  public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
    return em.createQuery(JPQL, Order.class)
        .setParameter("username", username);
  }

}
```

FILE: getOrdersByUsername.jpql | JpqlQuery
```
SELECT o FROM OrderEntity o
WHERE o.username = :username
AND o.status IS NOT NULL
ORDER BY o.orderDate
```

FILE: getProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getProduct {

  private static final String JPQL = """
      SELECT p FROM Product p
      WHERE p.productId = :productId
      """;

  public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
    return em.createQuery(JPQL, Product.class)
        .setParameter("productId", productId);
  }

}
```

FILE: getProduct.jpql | JpqlQuery
```
SELECT p FROM Product p
WHERE p.productId = :productId
```

FILE: getProductListByCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getProductListByCategory {

  private static final String JPQL = """
      SELECT p FROM Product p
      WHERE p.categoryId = :categoryId
      """;

  public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
    return em.createQuery(JPQL, Product.class)
        .setParameter("categoryId", categoryId);
  }

}
```

FILE: getProductListByCategory.jpql | JpqlQuery
```
SELECT p FROM Product p
WHERE p.categoryId = :categoryId
```

FILE: searchProductList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class searchProductList {

  private static final String JPQL = """
      SELECT p FROM Product p
      WHERE LOWER(p.name) LIKE :keywords
      """;

  public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
    return em.createQuery(JPQL, Product.class)
        .setParameter("keywords", keywords);
  }

}
```

FILE: searchProductList.jpql | JpqlQuery
```
SELECT p FROM Product p
WHERE LOWER(p.name) LIKE :keywords
```

FILE: getSequence.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getSequence {

  private static final String JPQL = """
      SELECT s FROM Sequence s
      WHERE s.name = :name
      """;

  public static TypedQuery<Sequence> getSequence(EntityManager em, Sequence sequence) {
    return em.createQuery(JPQL, Sequence.class)
        .setParameter("name", sequence.getName());
  }

}
```

FILE: getSequence.jpql | JpqlQuery
```
SELECT s FROM Sequence s
WHERE s.name = :name
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic; the exact version is not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "No native SQL is used, so no SqlQuery file is given. Every query is JPQL.",
    "Insert and update methods (AccountMapper, ItemMapper.updateInventoryQuantity, LineItemMapper.insertLineItem, OrderMapper, SequenceMapper.updateSequence) have no statement in the input XML and are not translated. getSequence is translated as an extra query because its statement exists in the input.",
    "LineItem(int, CartItem), Order.initOrder and Order.addLineItem(CartItem) are dropped because they refer to Cart, CartItem and Account, which are not in the input and cannot compile. The remaining methods are kept.",
    "Extra entity classes Profile, BannerData, Signon and Inventory map tables the input joins (profile, bannerdata, signon, inventory). Account reaches them through OneToOne relations, and Profile reaches BannerData through a ManyToOne on FAVCATEGORY, so each source join becomes an explicit inner JOIN. Account's delegating getters and setters read and write through these relations.",
    "Entity name of Order is OrderEntity because ORDER is a reserved word in JPQL. The class stays named Order.",
    "Boolean properties listOption and bannerOption are stored in int columns (mylistopt, banneropt). IntBooleanConverter maps 0 to false and non-zero to true, and it is the only converter. The class is marked @Converter and is filed as JavaEntity.",
    "Primitive int and boolean fields assume their columns are never NULL (supplier, qty, mylistopt, banneropt, quantity, linenum, orderid). A NULL would make EclipseLink fail to set the primitive field.",
    "Item.quantity is read from the inventory table through a secondary table. Items without an inventory row would make getItemListByProduct fail, so the translation assumes every item has one, as the seed data does.",
    "getItem and getOrder filter with IS NOT NULL on a secondary-table attribute, which forces an inner match on that table as the source's INNER JOIN does. The source's inner join on orderstatus is replicated this way. Each order is assumed to have one orderstatus row, because the entity is read once per order, whereas the source returns one row per orderstatus row.",
    "getInventoryQuantity uses the Inventory entity, so it reads the inventory table directly, as the source does. The select clause has no alias: 'value' is a reserved word in JPQL. Its rows come back as Integer scalars, not Object[], because JPA returns a scalar for a single select item. This is a deviation from the stated contract.",
    "Order.orderDate is LocalDateTime on a SQL Server date column. EclipseLink reads it as a timestamp, which is assumed to work.",
    "Field access is used (annotations on fields), so the trimming done in setCategoryId, setProductId and setItemId is not applied when EclipseLink loads rows. Stored values are assumed to have no surrounding blanks.",
    "Order.lineItems, LineItem.item and LineItem.total are @Transient, because they are not columns. LineItem keeps its id as LineItemId with @IdClass.",
    "Account.password comes from signon, and languagePreference, favouriteCategoryId, listOption, bannerOption and bannerName come from profile and bannerdata, through the delegating getters and setters.",
    "Relations use EAGER fetch so that the getters still return values after the query has returned and the entity manager is closed.",
    "Every table annotation and every secondary table uses schema {{schema}}.",
    "Query results for getOrdersByUsername are ordered by orderdate only, so rows with equal dates may come back in any order, as in the source.",
    "Each query method returns the TypedQuery or Query with parameters set and does not execute it. The JPQL text is kept in a constant, identical to the .jpql file with a trailing newline.",
    "For getCategory and getProduct the source MyBatis returns one object, while the translation returns a TypedQuery whose result list the caller reads."
  ]
}
```