FILE: Account.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToOne;
import jakarta.persistence.PrimaryKeyJoinColumn;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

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
  @OneToOne
  @PrimaryKeyJoinColumn(name = "userid", referencedColumnName = "userid")
  private Profile profile;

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
  public Profile getProfile() { return profile; }
  public void setProfile(Profile profile) { this.profile = profile; }

  public String getFavouriteCategoryId() {
    return profile == null ? null : profile.getFavouriteCategoryId();
  }

  public String getLanguagePreference() {
    return profile == null ? null : profile.getLanguagePreference();
  }

  public boolean isListOption() {
    return profile != null && profile.isListOption();
  }

  public boolean isBannerOption() {
    return profile != null && profile.isBannerOption();
  }

  public String getBannerName() {
    return profile == null || profile.getBannerdata() == null ? null : profile.getBannerdata().getBannerName();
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
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToOne;
import jakarta.persistence.PrimaryKeyJoinColumn;
import jakarta.persistence.Table;

@Entity
@Table(name = "item", schema = "{{schema}}")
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
  @ManyToOne(optional = false)
  @JoinColumn(name = "productid", referencedColumnName = "productid")
  private Product product;
  @OneToOne
  @PrimaryKeyJoinColumn(name = "itemid", referencedColumnName = "itemid")
  private Inventory inventory;

  public String getItemId() { return itemId; }
  public void setItemId(String itemId) { this.itemId = itemId.trim(); }
  public BigDecimal getListPrice() { return listPrice; }
  public void setListPrice(BigDecimal listPrice) { this.listPrice = listPrice; }
  public BigDecimal getUnitCost() { return unitCost; }
  public void setUnitCost(BigDecimal unitCost) { this.unitCost = unitCost; }
  public int getSupplierId() { return supplierId; }
  public void setSupplierId(int supplierId) { this.supplierId = supplierId; }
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
  public Product getProduct() { return product; }
  public void setProduct(Product product) { this.product = product; }
  public Inventory getInventory() { return inventory; }
  public void setInventory(Inventory inventory) { this.inventory = inventory; }

  public int getQuantity() {
    return inventory == null ? 0 : inventory.getQuantity();
  }

  public void setQuantity(int quantity) {
    if (inventory == null) {
      inventory = new Inventory();
      inventory.setItemId(itemId);
    }
    inventory.setQuantity(quantity);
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

FILE: LineItem.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Objects;
import java.util.Optional;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

@Entity
@Table(name = "lineitem", schema = "{{schema}}")
@IdClass(LineItem.LineItemKey.class)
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

  public static class LineItemKey implements Serializable {

    private static final long serialVersionUID = 1L;

    private int orderId;
    private int lineNumber;

    public LineItemKey() {
    }

    public LineItemKey(int orderId, int lineNumber) {
      this.orderId = orderId;
      this.lineNumber = lineNumber;
    }

    @Override
    public boolean equals(Object o) {
      if (this == o) {
        return true;
      }
      if (!(o instanceof LineItemKey)) {
        return false;
      }
      LineItemKey other = (LineItemKey) o;
      return orderId == other.orderId && lineNumber == other.lineNumber;
    }

    @Override
    public int hashCode() {
      return Objects.hash(orderId, lineNumber);
    }

  }

}
```

FILE: OrderStatus.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "orderstatus", schema = "{{schema}}")
@IdClass(OrderStatus.OrderStatusKey.class)
public class OrderStatus implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "orderid")
  private int orderId;
  @Id
  @Column(name = "linenum")
  private int lineNumber;
  @Column(name = "status")
  private String status;

  public OrderStatus() {
  }

  public int getOrderId() { return orderId; }
  public void setOrderId(int orderId) { this.orderId = orderId; }
  public int getLineNumber() { return lineNumber; }
  public void setLineNumber(int lineNumber) { this.lineNumber = lineNumber; }
  public String getStatus() { return status; }
  public void setStatus(String status) { this.status = status; }

  public static class OrderStatusKey implements Serializable {

    private static final long serialVersionUID = 1L;

    private int orderId;
    private int lineNumber;

    public OrderStatusKey() {
    }

    @Override
    public boolean equals(Object o) {
      if (this == o) {
        return true;
      }
      if (!(o instanceof OrderStatusKey)) {
        return false;
      }
      OrderStatusKey other = (OrderStatusKey) o;
      return orderId == other.orderId && lineNumber == other.lineNumber;
    }

    @Override
    public int hashCode() {
      return Objects.hash(orderId, lineNumber);
    }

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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OrderBy;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

@Entity(name = "Orders")
@Table(name = "orders", schema = "{{schema}}")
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
  @OneToMany
  @JoinColumn(name = "orderid", referencedColumnName = "orderid", insertable = false, updatable = false)
  @OrderBy("lineNumber")
  private List<OrderStatus> orderStatuses = new ArrayList<>();
  @Transient
  private List<LineItem> lineItems = new ArrayList<>();

  private static final DateTimeFormatter ORDER_DATE_FORMATTER = DateTimeFormatter.ofPattern("yyyy/MM/dd HH:mm:ss");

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
  public List<OrderStatus> getOrderStatuses() { return orderStatuses; }
  public void setOrderStatuses(List<OrderStatus> orderStatuses) { this.orderStatuses = orderStatuses; }

  public String getStatus() {
    return orderStatuses == null || orderStatuses.isEmpty() ? null : orderStatuses.get(0).getStatus();
  }

  public void setLineItems(List<LineItem> lineItems) { this.lineItems = lineItems; }
  public List<LineItem> getLineItems() { return lineItems; }

  public void addLineItem(LineItem lineItem) {
    lineItems.add(lineItem);
  }

  public String getFormattedOrderDate() {
    return orderDate.format(ORDER_DATE_FORMATTER);
  }

}
```

FILE: Profile.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Converter;
import jakarta.persistence.Entity;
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
  @Convert(converter = IntegerFlagConverter.class)
  @Column(name = "mylistopt")
  private boolean listOption;
  @Convert(converter = IntegerFlagConverter.class)
  @Column(name = "banneropt")
  private boolean bannerOption;
  @ManyToOne
  @JoinColumn(name = "favcategory", referencedColumnName = "favcategory", insertable = false, updatable = false)
  private Bannerdata bannerdata;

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
  public Bannerdata getBannerdata() { return bannerdata; }
  public void setBannerdata(Bannerdata bannerdata) { this.bannerdata = bannerdata; }

  @Converter
  public static class IntegerFlagConverter implements AttributeConverter<Boolean, Integer> {

    @Override
    public Integer convertToDatabaseColumn(Boolean value) {
      return Boolean.TRUE.equals(value) ? 1 : 0;
    }

    @Override
    public Boolean convertToEntityAttribute(Integer column) {
      return column != null && column != 0;
    }

  }

}
```

FILE: Bannerdata.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "bannerdata", schema = "{{schema}}")
public class Bannerdata implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "favcategory")
  private String favouriteCategoryId;
  @Column(name = "bannername")
  private String bannerName;

  public String getFavouriteCategoryId() { return favouriteCategoryId; }
  public void setFavouriteCategoryId(String favouriteCategoryId) { this.favouriteCategoryId = favouriteCategoryId; }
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

FILE: GetAccountByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsername {

  public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
    String jpql = "SELECT a FROM Account a JOIN a.profile p JOIN p.bannerdata b, Signon s WHERE s.username = a.username AND a.username = :username";
    return em.createQuery(jpql, Account.class).setParameter("username", username);
  }

}
```

FILE: getAccountByUsername.jpql | JpqlQuery
```text
SELECT a FROM Account a JOIN a.profile p JOIN p.bannerdata b, Signon s WHERE s.username = a.username AND a.username = :username
```

FILE: GetAccountByUsernameAndPassword.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsernameAndPassword {

  public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username, String password) {
    String jpql = "SELECT a FROM Account a JOIN a.profile p JOIN p.bannerdata b, Signon s WHERE s.username = a.username AND a.username = :username AND s.password = :password";
    return em.createQuery(jpql, Account.class)
        .setParameter("username", username)
        .setParameter("password", password);
  }

}
```

FILE: getAccountByUsernameAndPassword.jpql | JpqlQuery
```text
SELECT a FROM Account a JOIN a.profile p JOIN p.bannerdata b, Signon s WHERE s.username = a.username AND a.username = :username AND s.password = :password
```

FILE: GetCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategory {

  public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
    String jpql = "SELECT c FROM Category c WHERE c.categoryId = :categoryId";
    return em.createQuery(jpql, Category.class).setParameter("categoryId", categoryId);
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
    String jpql = "SELECT c FROM Category c";
    return em.createQuery(jpql, Category.class);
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
    String jpql = "SELECT i FROM Item i JOIN i.product p WHERE p.productId = :productId";
    return em.createQuery(jpql, Item.class).setParameter("productId", productId);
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
    String jpql = "SELECT i FROM Item i JOIN i.product p JOIN i.inventory v WHERE i.itemId = :itemId";
    return em.createQuery(jpql, Item.class).setParameter("itemId", itemId);
  }

}
```

FILE: getItem.jpql | JpqlQuery
```text
SELECT i FROM Item i JOIN i.product p JOIN i.inventory v WHERE i.itemId = :itemId
```

FILE: GetInventoryQuantity.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetInventoryQuantity {

  public static Query getInventoryQuantity(EntityManager em, String itemId) {
    String jpql = "SELECT v.quantity FROM Inventory v WHERE v.itemId = :itemId";
    return em.createQuery(jpql).setParameter("itemId", itemId);
  }

}
```

FILE: getInventoryQuantity.jpql | JpqlQuery
```text
SELECT v.quantity FROM Inventory v WHERE v.itemId = :itemId
```

FILE: GetLineItemsByOrderId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetLineItemsByOrderId {

  public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
    String jpql = "SELECT l FROM LineItem l WHERE l.orderId = :orderId";
    return em.createQuery(jpql, LineItem.class).setParameter("orderId", orderId);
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
import jakarta.persistence.TypedQuery;

public class GetOrder {

  public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
    String jpql = "SELECT o FROM Orders o JOIN o.orderStatuses s WHERE o.orderId = :orderId";
    return em.createQuery(jpql, Order.class).setParameter("orderId", orderId);
  }

}
```

FILE: getOrder.jpql | JpqlQuery
```text
SELECT o FROM Orders o JOIN o.orderStatuses s WHERE o.orderId = :orderId
```

FILE: GetOrdersByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrdersByUsername {

  public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
    String jpql = "SELECT o FROM Orders o JOIN o.orderStatuses s WHERE o.username = :username ORDER BY o.orderDate";
    return em.createQuery(jpql, Order.class).setParameter("username", username);
  }

}
```

FILE: getOrdersByUsername.jpql | JpqlQuery
```text
SELECT o FROM Orders o JOIN o.orderStatuses s WHERE o.username = :username ORDER BY o.orderDate
```

FILE: GetProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProduct {

  public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
    String jpql = "SELECT p FROM Product p WHERE p.productId = :productId";
    return em.createQuery(jpql, Product.class).setParameter("productId", productId);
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
    String jpql = "SELECT p FROM Product p WHERE p.categoryId = :categoryId";
    return em.createQuery(jpql, Product.class).setParameter("categoryId", categoryId);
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
    String jpql = "SELECT p FROM Product p WHERE LOWER(p.name) LIKE :keywords";
    return em.createQuery(jpql, Product.class).setParameter("keywords", keywords);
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
    String jpql = "SELECT s FROM Sequence s WHERE s.name = :name";
    return em.createQuery(jpql, Sequence.class).setParameter("name", sequence.getName());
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
  "model": "Claude, made by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Shop, as the example in the rules gives it, not the input's namespace org.mybatis.jpetstore.domain.",
    "Every table annotation and every SQL text uses the schema {{schema}}; no native SQL is used, so no SqlQuery file is needed.",
    "Only the select statements are translated. The write methods of the mapper interfaces (insert and update) have no statement in the XML excerpts, so they are left out.",
    "Cart and CartItem are not in the input and cannot be compiled, so LineItem(int, CartItem), Order.initOrder(Account, Cart) and Order.addLineItem(CartItem) are removed. All other members are kept.",
    "Order is mapped with the entity name Orders, because ORDER is a reserved word in JPQL. The class keeps the name Order, and the Order queries use the entity name Orders.",
    "Account is spread over ACCOUNT, PROFILE, SIGNON and BANNERDATA through relations: Account.profile is a one-to-one on the shared key USERID, Profile.bannerdata is a many-to-one on FAVCATEGORY, and Signon is joined by a theta join on USERNAME = USERID. The queries use inner joins, as the INNER JOINs of the source do, so rows without a matching signon, profile or banner row are dropped.",
    "Account.password is transient and not populated, because the source selects no password and only filters on SIGNON.PASSWORD.",
    "Account.languagePreference, favouriteCategoryId, listOption, bannerOption and bannerName are derived from Profile and Bannerdata. They have getters only, since their values live in other rows.",
    "PROFILE.MYLISTOPT and PROFILE.BANNEROPT are int columns mapped to boolean through a nested converter: nonzero is true, and null is false, as MyBatis reads them.",
    "Item.quantity is derived from INVENTORY through a one-to-one on the shared key ITEMID. The item list query returns items without an inventory row, as the source does, but it fills quantity from the inventory where the source leaves it at 0. This is a deliberate difference in field values, not in rows.",
    "Item.product is a many-to-one on PRODUCTID; the foreign key guarantees the product row exists, so the inner join drops nothing that the source keeps.",
    "Order.status is read from the ORDERSTATUS rows through a one-to-many on ORDERID, ordered by LINENUM, and returns the status of the first row. Queries join ORDERSTATUS as the source does, so one Order is returned per status row, as in the source. The ORDERSTATUS column TIMESTAMP is not mapped, because no query reads it.",
    "Order.lineItems is transient and empty after a read, as the source leaves it; the service layer fills it, as the source does.",
    "ORDERS.ORDERDATE is a date column mapped to LocalDateTime, so the time part is zero, as in the source.",
    "ITEM.SUPPLIER is a nullable int mapped to a primitive int. A null value in the database fails to load, a limitation of the source's design as well as of the mapping.",
    "Setters that trim (setCategoryId, setProductId, setItemId) are kept, but JPA sets fields directly through field access, so the trimming does not run on load.",
    "getInventoryQuantity returns Query, not TypedQuery, because the result is a scalar int; it returns the quantity as an Integer.",
    "Mapper-level second-level caching (the cache element in each XML) is not translated; EclipseLink uses its own shared cache settings.",
    "Entity mapping uses field access (annotations on fields), and the persistence unit lists the classes; the caller provides persistence.xml.",
    "The JPQL in each Java query file is the same text as its .jpql file, held in a local string variable.",
    "The MyBatis queries have no ORDER BY, except GetOrdersByUsername, which orders by ORDERDATE; the JPQL keeps the same ordering."
  ]
}
```