FILE: Account.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.PrimaryKeyJoinColumn;
import jakarta.persistence.SecondaryTable;
import jakarta.persistence.SecondaryTables;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

@Entity
@Table(schema = "{{schema}}", name = "ACCOUNT")
@SecondaryTables({
    @SecondaryTable(schema = "{{schema}}", name = "SIGNON",
        pkJoinColumns = @PrimaryKeyJoinColumn(name = "USERNAME", referencedColumnName = "USERID")),
    @SecondaryTable(schema = "{{schema}}", name = "PROFILE",
        pkJoinColumns = @PrimaryKeyJoinColumn(name = "USERID", referencedColumnName = "USERID"))
})
public class Account implements Serializable {

  private static final long serialVersionUID = 8751282105532159742L;

  @Id
  @Column(name = "USERID")
  private String username;
  @Column(name = "EMAIL")
  private String email;
  @Column(name = "FIRSTNAME")
  private String firstName;
  @Column(name = "LASTNAME")
  private String lastName;
  @Column(name = "STATUS")
  private String status;
  @Column(name = "ADDR1")
  private String address1;
  @Column(name = "ADDR2")
  private String address2;
  @Column(name = "CITY")
  private String city;
  @Column(name = "STATE")
  private String state;
  @Column(name = "ZIP")
  private String zip;
  @Column(name = "COUNTRY")
  private String country;
  @Column(name = "PHONE")
  private String phone;
  @Column(name = "PASSWORD", table = "SIGNON")
  private String password;
  @Column(name = "LANGPREF", table = "PROFILE")
  private String languagePreference;
  @Column(name = "FAVCATEGORY", table = "PROFILE")
  private String favouriteCategoryId;
  @Column(name = "MYLISTOPT", table = "PROFILE")
  private boolean listOption;
  @Column(name = "BANNEROPT", table = "PROFILE")
  private boolean bannerOption;
  @Transient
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

FILE: Signon.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(schema = "{{schema}}", name = "SIGNON")
public class Signon implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "USERNAME")
  private String username;
  @Column(name = "PASSWORD")
  private String password;

  public String getUsername() { return username; }
  public void setUsername(String username) { this.username = username; }

  public String getPassword() { return password; }
  public void setPassword(String password) { this.password = password; }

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

@Entity
@Table(schema = "{{schema}}", name = "PROFILE")
public class Profile implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "USERID")
  private String username;
  @Column(name = "LANGPREF")
  private String languagePreference;
  @Column(name = "FAVCATEGORY")
  private String favouriteCategoryId;
  @Column(name = "MYLISTOPT")
  private boolean listOption;
  @Column(name = "BANNEROPT")
  private boolean bannerOption;

  public String getUsername() { return username; }
  public void setUsername(String username) { this.username = username; }

  public String getLanguagePreference() { return languagePreference; }
  public void setLanguagePreference(String languagePreference) { this.languagePreference = languagePreference; }

  public String getFavouriteCategoryId() { return favouriteCategoryId; }
  public void setFavouriteCategoryId(String favouriteCategoryId) { this.favouriteCategoryId = favouriteCategoryId; }

  public boolean isListOption() { return listOption; }
  public void setListOption(boolean listOption) { this.listOption = listOption; }

  public boolean isBannerOption() { return bannerOption; }
  public void setBannerOption(boolean bannerOption) { this.bannerOption = bannerOption; }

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
@Table(schema = "{{schema}}", name = "BANNERDATA")
public class BannerData implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "FAVCATEGORY")
  private String favouriteCategoryId;
  @Column(name = "BANNERNAME")
  private String bannerName;

  public String getFavouriteCategoryId() { return favouriteCategoryId; }
  public void setFavouriteCategoryId(String favouriteCategoryId) { this.favouriteCategoryId = favouriteCategoryId; }

  public String getBannerName() { return bannerName; }
  public void setBannerName(String bannerName) { this.bannerName = bannerName; }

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
@Table(schema = "{{schema}}", name = "CATEGORY")
public class Category implements Serializable {

  private static final long serialVersionUID = 3992469837058393712L;

  @Id
  @Column(name = "CATID")
  private String categoryId;
  @Column(name = "NAME")
  private String name;
  @Column(name = "DESCN")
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
@Table(schema = "{{schema}}", name = "PRODUCT")
public class Product implements Serializable {

  private static final long serialVersionUID = -7492639752670189553L;

  @Id
  @Column(name = "PRODUCTID")
  private String productId;
  @Column(name = "CATEGORY")
  private String categoryId;
  @Column(name = "NAME")
  private String name;
  @Column(name = "DESCN")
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
import jakarta.persistence.PrimaryKeyJoinColumn;
import jakarta.persistence.SecondaryTable;
import jakarta.persistence.Table;

@Entity
@Table(schema = "{{schema}}", name = "ITEM")
@SecondaryTable(schema = "{{schema}}", name = "INVENTORY",
    pkJoinColumns = @PrimaryKeyJoinColumn(name = "ITEMID", referencedColumnName = "ITEMID"))
public class Item implements Serializable {

  private static final long serialVersionUID = -2159121673445254631L;

  @Id
  @Column(name = "ITEMID")
  private String itemId;
  @Column(name = "LISTPRICE")
  private BigDecimal listPrice;
  @Column(name = "UNITCOST")
  private BigDecimal unitCost;
  @Column(name = "SUPPLIER")
  private int supplierId;
  @Column(name = "STATUS")
  private String status;
  @Column(name = "ATTR1")
  private String attribute1;
  @Column(name = "ATTR2")
  private String attribute2;
  @Column(name = "ATTR3")
  private String attribute3;
  @Column(name = "ATTR4")
  private String attribute4;
  @Column(name = "ATTR5")
  private String attribute5;
  @ManyToOne
  @JoinColumn(name = "PRODUCTID", referencedColumnName = "PRODUCTID")
  private Product product;
  @Column(name = "QTY", table = "INVENTORY")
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

FILE: Inventory.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(schema = "{{schema}}", name = "INVENTORY")
public class Inventory implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "ITEMID")
  private String itemId;
  @Column(name = "QTY")
  private int quantity;

  public String getItemId() { return itemId; }
  public void setItemId(String itemId) { this.itemId = itemId; }

  public int getQuantity() { return quantity; }
  public void setQuantity(int quantity) { this.quantity = quantity; }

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

  public int getOrderId() { return orderId; }
  public void setOrderId(int orderId) { this.orderId = orderId; }

  public int getLineNumber() { return lineNumber; }
  public void setLineNumber(int lineNumber) { this.lineNumber = lineNumber; }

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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

@Entity
@IdClass(LineItemId.class)
@Table(schema = "{{schema}}", name = "LINEITEM")
public class LineItem implements Serializable {

  private static final long serialVersionUID = 6804536240033522156L;

  @Id
  @Column(name = "ORDERID")
  private int orderId;
  @Id
  @Column(name = "LINENUM")
  private int lineNumber;
  @Column(name = "QUANTITY")
  private int quantity;
  @Column(name = "ITEMID")
  private String itemId;
  @Column(name = "UNITPRICE")
  private BigDecimal unitPrice;
  @ManyToOne
  @JoinColumn(name = "ITEMID", referencedColumnName = "ITEMID", insertable = false, updatable = false)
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

@Entity(name = "Orders")
@Table(schema = "{{schema}}", name = "ORDERS")
@SecondaryTable(schema = "{{schema}}", name = "ORDERSTATUS",
    pkJoinColumns = @PrimaryKeyJoinColumn(name = "ORDERID", referencedColumnName = "ORDERID"))
public class Order implements Serializable {

  private static final long serialVersionUID = 6321792448424424931L;

  @Id
  @Column(name = "ORDERID")
  private int orderId;
  @Column(name = "USERID")
  private String username;
  @Column(name = "ORDERDATE")
  private LocalDateTime orderDate;
  @Column(name = "SHIPADDR1")
  private String shipAddress1;
  @Column(name = "SHIPADDR2")
  private String shipAddress2;
  @Column(name = "SHIPCITY")
  private String shipCity;
  @Column(name = "SHIPSTATE")
  private String shipState;
  @Column(name = "SHIPZIP")
  private String shipZip;
  @Column(name = "SHIPCOUNTRY")
  private String shipCountry;
  @Column(name = "BILLADDR1")
  private String billAddress1;
  @Column(name = "BILLADDR2")
  private String billAddress2;
  @Column(name = "BILLCITY")
  private String billCity;
  @Column(name = "BILLSTATE")
  private String billState;
  @Column(name = "BILLZIP")
  private String billZip;
  @Column(name = "BILLCOUNTRY")
  private String billCountry;
  @Column(name = "COURIER")
  private String courier;
  @Column(name = "TOTALPRICE")
  private BigDecimal totalPrice;
  @Column(name = "BILLTOFIRSTNAME")
  private String billToFirstName;
  @Column(name = "BILLTOLASTNAME")
  private String billToLastName;
  @Column(name = "SHIPTOFIRSTNAME")
  private String shipToFirstName;
  @Column(name = "SHIPTOLASTNAME")
  private String shipToLastName;
  @Column(name = "CREDITCARD")
  private String creditCard;
  @Column(name = "EXPRDATE")
  private String expiryDate;
  @Column(name = "CARDTYPE")
  private String cardType;
  @Column(name = "LOCALE")
  private String locale;
  @Column(name = "STATUS", table = "ORDERSTATUS")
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

FILE: OrderStatus.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(schema = "{{schema}}", name = "ORDERSTATUS")
public class OrderStatus implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "ORDERID")
  private int orderId;
  @Column(name = "STATUS")
  private String status;

  public int getOrderId() { return orderId; }
  public void setOrderId(int orderId) { this.orderId = orderId; }

  public String getStatus() { return status; }
  public void setStatus(String status) { this.status = status; }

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
@Table(schema = "{{schema}}", name = "SEQUENCE")
public class Sequence implements Serializable {

  private static final long serialVersionUID = 8278780133180137281L;

  @Id
  @Column(name = "NAME")
  private String name;
  @Column(name = "NEXTID")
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
    String jpql = """
        SELECT a
        FROM Account a, Signon s, Profile p, BannerData b
        WHERE s.username = a.username
          AND p.username = a.username
          AND b.favouriteCategoryId = p.favouriteCategoryId
          AND a.username = :username
        """;
    return em.createQuery(jpql, Account.class).setParameter("username", username);
  }

}
```

FILE: GetAccountByUsername.jpql | JpqlQuery
```
SELECT a
FROM Account a, Signon s, Profile p, BannerData b
WHERE s.username = a.username
  AND p.username = a.username
  AND b.favouriteCategoryId = p.favouriteCategoryId
  AND a.username = :username
```

FILE: GetAccountByUsernameAndPassword.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsernameAndPassword {

  public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username,
      String password) {
    String jpql = """
        SELECT a
        FROM Account a, Signon s, Profile p, BannerData b
        WHERE s.username = a.username
          AND p.username = a.username
          AND b.favouriteCategoryId = p.favouriteCategoryId
          AND a.username = :username
          AND s.password = :password
        """;
    return em.createQuery(jpql, Account.class)
        .setParameter("username", username)
        .setParameter("password", password);
  }

}
```

FILE: GetAccountByUsernameAndPassword.jpql | JpqlQuery
```
SELECT a
FROM Account a, Signon s, Profile p, BannerData b
WHERE s.username = a.username
  AND p.username = a.username
  AND b.favouriteCategoryId = p.favouriteCategoryId
  AND a.username = :username
  AND s.password = :password
```

FILE: GetCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategory {

  public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
    String jpql = """
        SELECT c FROM Category c WHERE c.categoryId = :categoryId
        """;
    return em.createQuery(jpql, Category.class).setParameter("categoryId", categoryId);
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

public class GetCategoryList {

  public static TypedQuery<Category> getCategoryList(EntityManager em) {
    String jpql = """
        SELECT c FROM Category c
        """;
    return em.createQuery(jpql, Category.class);
  }

}
```

FILE: GetCategoryList.jpql | JpqlQuery
```
SELECT c FROM Category c
```

FILE: GetItem.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItem {

  public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
    String jpql = """
        SELECT i
        FROM Item i, Inventory v, Product p
        WHERE v.itemId = i.itemId
          AND i.product = p
          AND i.itemId = :itemId
        """;
    return em.createQuery(jpql, Item.class).setParameter("itemId", itemId);
  }

}
```

FILE: GetItem.jpql | JpqlQuery
```
SELECT i
FROM Item i, Inventory v, Product p
WHERE v.itemId = i.itemId
  AND i.product = p
  AND i.itemId = :itemId
```

FILE: GetItemListByProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItemListByProduct {

  public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
    String jpql = """
        SELECT i
        FROM Item i, Product p
        WHERE i.product = p
          AND p.productId = :productId
        """;
    return em.createQuery(jpql, Item.class).setParameter("productId", productId);
  }

}
```

FILE: GetItemListByProduct.jpql | JpqlQuery
```
SELECT i
FROM Item i, Product p
WHERE i.product = p
  AND p.productId = :productId
```

FILE: GetInventoryQuantity.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetInventoryQuantity {

  public static Query getInventoryQuantity(EntityManager em, String itemId) {
    String jpql = """
        SELECT v.quantity FROM Inventory v WHERE v.itemId = :itemId
        """;
    return em.createQuery(jpql).setParameter("itemId", itemId);
  }

}
```

FILE: GetInventoryQuantity.jpql | JpqlQuery
```
SELECT v.quantity FROM Inventory v WHERE v.itemId = :itemId
```

FILE: GetLineItemsByOrderId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetLineItemsByOrderId {

  public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
    String jpql = """
        SELECT l FROM LineItem l WHERE l.orderId = :orderId
        """;
    return em.createQuery(jpql, LineItem.class).setParameter("orderId", orderId);
  }

}
```

FILE: GetLineItemsByOrderId.jpql | JpqlQuery
```
SELECT l FROM LineItem l WHERE l.orderId = :orderId
```

FILE: GetOrder.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrder {

  public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
    String jpql = """
        SELECT o
        FROM Orders o, OrderStatus s
        WHERE s.orderId = o.orderId
          AND o.orderId = :orderId
        """;
    return em.createQuery(jpql, Order.class).setParameter("orderId", orderId);
  }

}
```

FILE: GetOrder.jpql | JpqlQuery
```
SELECT o
FROM Orders o, OrderStatus s
WHERE s.orderId = o.orderId
  AND o.orderId = :orderId
```

FILE: GetOrdersByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrdersByUsername {

  public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
    String jpql = """
        SELECT o
        FROM Orders o, OrderStatus s
        WHERE s.orderId = o.orderId
          AND o.username = :username
        ORDER BY o.orderDate
        """;
    return em.createQuery(jpql, Order.class).setParameter("username", username);
  }

}
```

FILE: GetOrdersByUsername.jpql | JpqlQuery
```
SELECT o
FROM Orders o, OrderStatus s
WHERE s.orderId = o.orderId
  AND o.username = :username
ORDER BY o.orderDate
```

FILE: GetProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProduct {

  public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
    String jpql = """
        SELECT p FROM Product p WHERE p.productId = :productId
        """;
    return em.createQuery(jpql, Product.class).setParameter("productId", productId);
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

public class GetProductListByCategory {

  public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
    String jpql = """
        SELECT p FROM Product p WHERE p.categoryId = :categoryId
        """;
    return em.createQuery(jpql, Product.class).setParameter("categoryId", categoryId);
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

public class SearchProductList {

  public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
    String jpql = """
        SELECT p FROM Product p WHERE LOWER(p.name) LIKE :keywords
        """;
    return em.createQuery(jpql, Product.class).setParameter("keywords", keywords);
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

public class GetSequence {

  public static TypedQuery<Sequence> getSequence(EntityManager em, Sequence sequence) {
    String jpql = """
        SELECT s FROM Sequence s WHERE s.name = :name
        """;
    return em.createQuery(jpql, Sequence.class).setParameter("name", sequence.getName());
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
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: the form's stated package 'Shop' is used for every class and query file; the input namespace org.mybatis.jpetstore.domain was not used. Changing the package is a rename only.",
    "Schema: every @Table and @SecondaryTable carries schema = \"{{schema}}\"; JPQL names no tables.",
    "Entity names: class Order keeps its name but is mapped as entity 'Orders', because ORDER is a reserved word in JPQL.",
    "Writes are not translated: the input XML excerpts leave out every insert and update statement, so the write methods of the mapper interfaces (insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, updateInventoryQuantity, insertLineItem, insertOrder, insertOrderStatus, updateSequence) have no statement to translate and no query file was written for them.",
    "Missing input classes: Cart and CartItem are not in the input. Order.initOrder(Account, Cart), Order.addLineItem(CartItem) and the LineItem(int, CartItem) constructor were dropped because they depend on those classes; the remaining methods are kept.",
    "Added entity classes: Signon, Profile, BannerData, Inventory and OrderStatus map the joined tables so that JPQL can keep every inner join of the original as an explicit join condition. LineItemId is the key class for LineItem.",
    "Assumed keys: ACCOUNT.USERID, SIGNON.USERNAME, PROFILE.USERID, BANNERDATA.FAVCATEGORY, ITEM.ITEMID, INVENTORY.ITEMID, PRODUCT.PRODUCTID, CATEGORY.CATID, ORDERS.ORDERID, ORDERSTATUS.ORDERID, SEQUENCE.NAME, and (ORDERID, LINENUM) for LINEITEM. Each joined table is assumed to have at most one row per key, so inner joins do not duplicate Account, Item or Order rows.",
    "ORDERSTATUS: the original getOrder and getOrdersByUsername join it with no key on the status row. Orders is assumed to have one status row per order. If there are several, the JPQL join returns one Orders row per status row, as the MyBatis join did for lists.",
    "Column types: MYLISTOPT and BANNEROPT are assumed to be SQL Server bit columns, mapped to boolean. If they are int columns, the boolean mapping must be changed.",
    "Item quantity: QTY is read from INVENTORY as a secondary table of Item. Every ITEM is assumed to have an INVENTORY row; a missing row would leave the primitive int quantity unset, and the original getItemListByProduct would not have failed in that case.",
    "bannerName: BANNERDATA is reached from ACCOUNT only through PROFILE.FAVCATEGORY, which a JPA secondary table cannot express. Account.bannerName is therefore @Transient and is not populated by the entity; the query still enforces the inner join to BANNERDATA, so the same rows are returned. This differs from MyBatis, which filled bannerName.",
    "Account.password, languagePreference, favouriteCategoryId, listOption and bannerOption are mapped from SIGNON and PROFILE, so they are populated here. The original selects never returned SIGNON.PASSWORD, so its password was null there.",
    "Order.lineItems is @Transient and starts empty, as in MyBatis, where no collection mapping existed. Item.product, LineItem.item and Item.quantity are populated through the mappings, which is more data than the original returned but the same rows.",
    "Fields are annotated, so EclipseLink uses field access and the trimming setters are not called by the provider. Table and column names follow the input's SQL exactly.",
    "Query methods: each takes EntityManager first and then the source parameters by their source names. getSequence takes the Sequence object and binds its name property to the :name parameter. Single-result queries return TypedQuery and are meant to be run with getSingleResult by the caller. getInventoryQuantity is a scalar projection and returns Query.",
    "No native SQL was used, so no SqlQuery files were written.",
    "Java text blocks are used for the JPQL inside each query method; each .jpql file holds the same text.",
    "The MyBatis <cache /> elements are not translated; second-level caching would be an EclipseLink configuration outside this answer.",
    "The mappers' ORDER BY, LIKE and LOWER expressions are kept as JPQL equivalents: ORDER BY o.orderDate, LOWER(p.name) LIKE :keywords."
  ]
}
```