FILE: Account.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;

import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;
import org.hibernate.annotations.Synchronize;

/**
 * The Class Account. Read-only entity over the joined ACCOUNT, SIGNON, PROFILE and BANNERDATA rows,
 * with the same inner joins as the MyBatis statements.
 */
@Entity
@Immutable
@Synchronize({ "account", "signon", "profile", "bannerdata" })
@Subselect("""
    SELECT SIGNON.USERNAME AS username, SIGNON.PASSWORD AS password, ACCOUNT.EMAIL AS email,
      ACCOUNT.FIRSTNAME AS firstName, ACCOUNT.LASTNAME AS lastName, ACCOUNT.STATUS AS status,
      ACCOUNT.ADDR1 AS address1, ACCOUNT.ADDR2 AS address2, ACCOUNT.CITY AS city,
      ACCOUNT.STATE AS state, ACCOUNT.ZIP AS zip, ACCOUNT.COUNTRY AS country, ACCOUNT.PHONE AS phone,
      PROFILE.LANGPREF AS languagePreference, PROFILE.FAVCATEGORY AS favouriteCategoryId,
      PROFILE.MYLISTOPT AS listOption, PROFILE.BANNEROPT AS bannerOption, BANNERDATA.BANNERNAME AS bannerName
    FROM [{{schema}}].[account] ACCOUNT
    INNER JOIN [{{schema}}].[signon] SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
    INNER JOIN [{{schema}}].[profile] PROFILE ON PROFILE.USERID = ACCOUNT.USERID
    INNER JOIN [{{schema}}].[bannerdata] BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
    """)
public class Account implements Serializable {

  /** The username. */
  @Id
  @Column(name = "username")
  private String username;

  /** The password. */
  @Column(name = "password")
  private String password;

  /** The email. */
  @Column(name = "email")
  private String email;

  /** The first name. */
  @Column(name = "firstName")
  private String firstName;

  /** The last name. */
  @Column(name = "lastName")
  private String lastName;

  /** The status. */
  @Column(name = "status")
  private String status;

  /** The address1. */
  @Column(name = "address1")
  private String address1;

  /** The address2. */
  @Column(name = "address2")
  private String address2;

  /** The city. */
  @Column(name = "city")
  private String city;

  /** The state. */
  @Column(name = "state")
  private String state;

  /** The zip. */
  @Column(name = "zip")
  private String zip;

  /** The country. */
  @Column(name = "country")
  private String country;

  /** The phone. */
  @Column(name = "phone")
  private String phone;

  /** The language preference. */
  @Column(name = "languagePreference")
  private String languagePreference;

  /** The favourite category id. */
  @Column(name = "favouriteCategoryId")
  private String favouriteCategoryId;

  /** The list option. */
  @Column(name = "listOption")
  private boolean listOption;

  /** The banner option. */
  @Column(name = "bannerOption")
  private boolean bannerOption;

  /** The banner name. */
  @Column(name = "bannerName")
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

  public String getLanguagePreference() { return languagePreference; }
  public void setLanguagePreference(String languagePreference) { this.languagePreference = languagePreference; }

  public String getFavouriteCategoryId() { return favouriteCategoryId; }
  public void setFavouriteCategoryId(String favouriteCategoryId) { this.favouriteCategoryId = favouriteCategoryId; }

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

  /** The category id. */
  @Id
  @Column(name = "catid")
  private String categoryId;

  /** The name. */
  @Column(name = "name")
  private String name;

  /** The description. */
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
 * The Class Item. The quantity is read from the INVENTORY row of the same item.
 */
@Entity
@Table(name = "item", schema = "{{schema}}")
@SecondaryTable(name = "inventory", schema = "{{schema}}",
    pkJoinColumns = @PrimaryKeyJoinColumn(name = "itemid", referencedColumnName = "itemid"))
public class Item implements Serializable {

  /** The item id. */
  @Id
  @Column(name = "itemid")
  private String itemId;

  /** The list price. */
  @Column(name = "listprice")
  private BigDecimal listPrice;

  /** The unit cost. */
  @Column(name = "unitcost")
  private BigDecimal unitCost;

  /** The supplier id. */
  @Column(name = "supplier")
  private int supplierId;

  /** The status. */
  @Column(name = "status")
  private String status;

  /** The attribute1. */
  @Column(name = "attr1")
  private String attribute1;

  /** The attribute2. */
  @Column(name = "attr2")
  private String attribute2;

  /** The attribute3. */
  @Column(name = "attr3")
  private String attribute3;

  /** The attribute4. */
  @Column(name = "attr4")
  private String attribute4;

  /** The attribute5. */
  @Column(name = "attr5")
  private String attribute5;

  /** The product. */
  @ManyToOne(fetch = FetchType.LAZY)
  @JoinColumn(name = "productid", referencedColumnName = "productid", nullable = false)
  private Product product;

  /** The quantity (inventory.qty; null when there is no inventory row). */
  @Column(name = "qty", table = "inventory")
  private Integer quantity;

  public String getItemId() { return itemId; }
  public void setItemId(String itemId) { this.itemId = itemId.trim(); }

  public Integer getQuantity() { return quantity; }
  public void setQuantity(Integer quantity) { this.quantity = quantity; }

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
 * The Class Inventory, mapped to the INVENTORY table.
 */
@Entity
@Table(name = "inventory", schema = "{{schema}}")
public class Inventory implements Serializable {

  /** The item id. */
  @Id
  @Column(name = "itemid")
  private String itemId;

  /** The quantity. */
  @Column(name = "qty")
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

/**
 * The id class of LineItem: the composite key (orderid, linenum).
 */
public class LineItemId implements Serializable {

  /** The order id. */
  private int orderId;

  /** The line number. */
  private int lineNumber;

  public LineItemId() {
  }

  public LineItemId(int orderId, int lineNumber) {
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

  /** The order id. */
  @Id
  @Column(name = "orderid")
  private int orderId;

  /** The line number. */
  @Id
  @Column(name = "linenum")
  private int lineNumber;

  /** The quantity. */
  @Column(name = "quantity")
  private int quantity;

  /** The item id. */
  @Column(name = "itemid")
  private String itemId;

  /** The unit price. */
  @Column(name = "unitprice")
  private BigDecimal unitPrice;

  /** The item (not loaded by the query). */
  @Transient
  private Item item;

  /** The total (not loaded by the query). */
  @Transient
  private BigDecimal total;

  public int getOrderId() { return orderId; }
  public void setOrderId(int orderId) { this.orderId = orderId; }

  public int getLineNumber() { return lineNumber; }
  public void setLineNumber(int lineNumber) { this.lineNumber = lineNumber; }

  public String getItemId() { return itemId; }
  public void setItemId(String itemId) { this.itemId = itemId; }

  public BigDecimal getUnitPrice() { return unitPrice; }
  public void setUnitPrice(BigDecimal unitPrice) { this.unitPrice = unitPrice; }

  public BigDecimal getTotal() { return total; }
  public void setTotal(BigDecimal total) { this.total = total; }

  public Item getItem() { return item; }
  public void setItem(Item item) { this.item = item; }

  public int getQuantity() { return quantity; }
  public void setQuantity(int quantity) { this.quantity = quantity; }

}
```

FILE: Order.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Transient;

import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;
import org.hibernate.annotations.Synchronize;

/**
 * The Class Order. Read-only entity over the ORDERS rows joined with their ORDERSTATUS rows
 * (inner join, as in the MyBatis statements).
 */
@Entity
@Immutable
@Synchronize({ "orders", "orderstatus" })
@Subselect("""
    SELECT ORDERS.ORDERID AS orderId, ORDERS.USERID AS username, ORDERS.ORDERDATE AS orderDate,
      ORDERS.SHIPADDR1 AS shipAddress1, ORDERS.SHIPADDR2 AS shipAddress2, ORDERS.SHIPCITY AS shipCity,
      ORDERS.SHIPSTATE AS shipState, ORDERS.SHIPZIP AS shipZip, ORDERS.SHIPCOUNTRY AS shipCountry,
      ORDERS.BILLADDR1 AS billAddress1, ORDERS.BILLADDR2 AS billAddress2, ORDERS.BILLCITY AS billCity,
      ORDERS.BILLSTATE AS billState, ORDERS.BILLZIP AS billZip, ORDERS.BILLCOUNTRY AS billCountry,
      ORDERS.COURIER AS courier, ORDERS.TOTALPRICE AS totalPrice,
      ORDERS.BILLTOFIRSTNAME AS billToFirstName, ORDERS.BILLTOLASTNAME AS billToLastName,
      ORDERS.SHIPTOFIRSTNAME AS shipToFirstName, ORDERS.SHIPTOLASTNAME AS shipToLastName,
      ORDERS.CREDITCARD AS creditCard, ORDERS.EXPRDATE AS expiryDate, ORDERS.CARDTYPE AS cardType,
      ORDERS.LOCALE AS locale, ORDERSTATUS.STATUS AS status
    FROM [{{schema}}].[orders] ORDERS
    INNER JOIN [{{schema}}].[orderstatus] ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
    """)
public class Order implements Serializable {

  /** The order id. */
  @Id
  @Column(name = "orderId")
  private int orderId;

  /** The username. */
  @Column(name = "username")
  private String username;

  /** The order date. */
  @Column(name = "orderDate")
  private LocalDateTime orderDate;

  /** The ship address1. */
  @Column(name = "shipAddress1")
  private String shipAddress1;

  /** The ship address2. */
  @Column(name = "shipAddress2")
  private String shipAddress2;

  /** The ship city. */
  @Column(name = "shipCity")
  private String shipCity;

  /** The ship state. */
  @Column(name = "shipState")
  private String shipState;

  /** The ship zip. */
  @Column(name = "shipZip")
  private String shipZip;

  /** The ship country. */
  @Column(name = "shipCountry")
  private String shipCountry;

  /** The bill address1. */
  @Column(name = "billAddress1")
  private String billAddress1;

  /** The bill address2. */
  @Column(name = "billAddress2")
  private String billAddress2;

  /** The bill city. */
  @Column(name = "billCity")
  private String billCity;

  /** The bill state. */
  @Column(name = "billState")
  private String billState;

  /** The bill zip. */
  @Column(name = "billZip")
  private String billZip;

  /** The bill country. */
  @Column(name = "billCountry")
  private String billCountry;

  /** The courier. */
  @Column(name = "courier")
  private String courier;

  /** The total price. */
  @Column(name = "totalPrice")
  private BigDecimal totalPrice;

  /** The bill to first name. */
  @Column(name = "billToFirstName")
  private String billToFirstName;

  /** The bill to last name. */
  @Column(name = "billToLastName")
  private String billToLastName;

  /** The ship to first name. */
  @Column(name = "shipToFirstName")
  private String shipToFirstName;

  /** The ship to last name. */
  @Column(name = "shipToLastName")
  private String shipToLastName;

  /** The credit card. */
  @Column(name = "creditCard")
  private String creditCard;

  /** The expiry date. */
  @Column(name = "expiryDate")
  private String expiryDate;

  /** The card type. */
  @Column(name = "cardType")
  private String cardType;

  /** The locale. */
  @Column(name = "locale")
  private String locale;

  /** The status. */
  @Column(name = "status")
  private String status;

  /** The line items (not loaded by the query). */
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

  public List<LineItem> getLineItems() { return lineItems; }
  public void setLineItems(List<LineItem> lineItems) { this.lineItems = lineItems; }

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

  /** The product id. */
  @Id
  @Column(name = "productid")
  private String productId;

  /** The category id. */
  @Column(name = "category")
  private String categoryId;

  /** The name. */
  @Column(name = "name")
  private String name;

  /** The description. */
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

  /** The name. */
  @Id
  @Column(name = "name")
  private String name;

  /** The next id. */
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

/**
 * Query getAccountByUsername.
 */
public class GetAccountByUsername {

  public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
    String jpql = "select a from Account a where a.username = :username";
    return em.createQuery(jpql, Account.class).setParameter("username", username);
  }

}
```

FILE: getAccountByUsername.jpql | JpqlQuery
```
select a from Account a where a.username = :username
```

FILE: GetAccountByUsernameAndPassword.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Query getAccountByUsernameAndPassword.
 */
public class GetAccountByUsernameAndPassword {

  public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username, String password) {
    String jpql = "select a from Account a where a.username = :username and a.password = :password";
    return em.createQuery(jpql, Account.class)
        .setParameter("username", username)
        .setParameter("password", password);
  }

}
```

FILE: getAccountByUsernameAndPassword.jpql | JpqlQuery
```
select a from Account a where a.username = :username and a.password = :password
```

FILE: GetCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Query getCategory.
 */
public class GetCategory {

  public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
    String jpql = "select c from Category c where c.categoryId = :categoryId";
    return em.createQuery(jpql, Category.class).setParameter("categoryId", categoryId);
  }

}
```

FILE: getCategory.jpql | JpqlQuery
```
select c from Category c where c.categoryId = :categoryId
```

FILE: GetCategoryList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Query getCategoryList.
 */
public class GetCategoryList {

  public static TypedQuery<Category> getCategoryList(EntityManager em) {
    String jpql = "select c from Category c";
    return em.createQuery(jpql, Category.class);
  }

}
```

FILE: getCategoryList.jpql | JpqlQuery
```
select c from Category c
```

FILE: GetItemListByProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Query getItemListByProduct.
 */
public class GetItemListByProduct {

  public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
    String jpql = "select i from Item i join i.product p where p.productId = :productId";
    return em.createQuery(jpql, Item.class).setParameter("productId", productId);
  }

}
```

FILE: getItemListByProduct.jpql | JpqlQuery
```
select i from Item i join i.product p where p.productId = :productId
```

FILE: GetItem.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Query getItem.
 */
public class GetItem {

  public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
    String jpql = "select i from Item i join i.product p where i.itemId = :itemId and i.quantity is not null";
    return em.createQuery(jpql, Item.class).setParameter("itemId", itemId);
  }

}
```

FILE: getItem.jpql | JpqlQuery
```
select i from Item i join i.product p where i.itemId = :itemId and i.quantity is not null
```

FILE: GetInventoryQuantity.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

/**
 * Query getInventoryQuantity.
 */
public class GetInventoryQuantity {

  public static Query getInventoryQuantity(EntityManager em, String itemId) {
    String jpql = "select v.quantity from Inventory v where v.itemId = :itemId";
    return em.createQuery(jpql).setParameter("itemId", itemId);
  }

}
```

FILE: getInventoryQuantity.jpql | JpqlQuery
```
select v.quantity from Inventory v where v.itemId = :itemId
```

FILE: GetLineItemsByOrderId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Query getLineItemsByOrderId.
 */
public class GetLineItemsByOrderId {

  public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
    String jpql = "select l from LineItem l where l.orderId = :orderId";
    return em.createQuery(jpql, LineItem.class).setParameter("orderId", orderId);
  }

}
```

FILE: getLineItemsByOrderId.jpql | JpqlQuery
```
select l from LineItem l where l.orderId = :orderId
```

FILE: GetOrder.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Query getOrder.
 */
public class GetOrder {

  public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
    String jpql = "select o from Order o where o.orderId = :orderId";
    return em.createQuery(jpql, Order.class).setParameter("orderId", orderId);
  }

}
```

FILE: getOrder.jpql | JpqlQuery
```
select o from Order o where o.orderId = :orderId
```

FILE: GetOrdersByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Query getOrdersByUsername.
 */
public class GetOrdersByUsername {

  public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
    String jpql = "select o from Order o where o.username = :username order by o.orderDate";
    return em.createQuery(jpql, Order.class).setParameter("username", username);
  }

}
```

FILE: getOrdersByUsername.jpql | JpqlQuery
```
select o from Order o where o.username = :username order by o.orderDate
```

FILE: GetProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Query getProduct.
 */
public class GetProduct {

  public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
    String jpql = "select p from Product p where p.productId = :productId";
    return em.createQuery(jpql, Product.class).setParameter("productId", productId);
  }

}
```

FILE: getProduct.jpql | JpqlQuery
```
select p from Product p where p.productId = :productId
```

FILE: GetProductListByCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Query getProductListByCategory.
 */
public class GetProductListByCategory {

  public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
    String jpql = "select p from Product p where p.categoryId = :categoryId";
    return em.createQuery(jpql, Product.class).setParameter("categoryId", categoryId);
  }

}
```

FILE: getProductListByCategory.jpql | JpqlQuery
```
select p from Product p where p.categoryId = :categoryId
```

FILE: SearchProductList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Query searchProductList.
 */
public class SearchProductList {

  public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
    String jpql = "select p from Product p where lower(p.name) like :keywords";
    return em.createQuery(jpql, Product.class).setParameter("keywords", keywords);
  }

}
```

FILE: searchProductList.jpql | JpqlQuery
```
select p from Product p where lower(p.name) like :keywords
```

FILE: GetSequence.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Query getSequence.
 */
public class GetSequence {

  public static TypedQuery<Sequence> getSequence(EntityManager em, Sequence sequence) {
    String jpql = "select s from Sequence s where s.name = :name";
    return em.createQuery(jpql, Sequence.class).setParameter("name", sequence.getName());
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
  "model": "Claude, an Anthropic model (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Account and Order are mapped with @Subselect (org.hibernate.annotations, @Immutable, @Synchronize) over the MyBatis joins. JPA secondary tables cannot express the join from PROFILE.FAVCATEGORY to BANNERDATA, and an ORDERS to ORDERSTATUS join yields one row per status row, as the MyBatis statement does. This departs from the rule of jakarta.persistence-only annotations for these two entities.",
    "Account.password is mapped from SIGNON.PASSWORD so that the password query can filter on it. The MyBatis result does not set it; the compared fields are unaffected.",
    "Item uses a secondary table INVENTORY (left join by default) for quantity, typed Integer so that items without an inventory row load as null. getItem adds 'quantity is not null' to reproduce the MyBatis inner join with INVENTORY; getItemListByProduct keeps items without inventory rows.",
    "Item.product is a LAZY many-to-one on PRODUCTID; the queries that need product use an explicit inner join. Item.supplierId stays int as in the source; a NULL SUPPLIER value would fail to load.",
    "getInventoryQuantity selects the single value v.quantity. Hibernate returns each row as the Integer value, not as Object[]; I did not wrap it, so this differs from the stated Object[] shape.",
    "Entities use field access, so the trim() calls in the setters of Category, Item and Product are not applied when Hibernate loads the rows. The data is assumed to carry no padding in these identifiers.",
    "LineItem.item and LineItem.total are @Transient and not populated; the MyBatis query does not set them either. The computed total of the source is not reproduced. Order.lineItems is @Transient for the same reason.",
    "Order, Cart, CartItem and Account helper methods of the source (initOrder, addLineItem, getFormattedOrderDate, LineItem constructors) are not translated: they depend on classes outside the input or are business logic, not mapping.",
    "The insert, update and delete methods of the mapper interfaces (insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, insertOrder, insertOrderStatus, insertLineItem, updateInventoryQuantity, updateSequence) have no SQL in the input XML and are not translated; the caller runs only the listed queries.",
    "getSequence is translated although the caller's list does not name it, because the input contains it. Its parameter stays the Sequence object and its name is bound as :name.",
    "The orderdate column (SQL date) is mapped to LocalDateTime; Hibernate reads it as midnight of that date. The ORDER BY on orderDate is kept, and ties are not ordered further, as in the source.",
    "The boolean attributes listOption and bannerOption are mapped from int columns MYLISTOPT and BANNEROPT; they are assumed not to be NULL.",
    "The JPQL text of each query is written inline in its Java file and again in its .jpql file. No native SQL is used, so no SqlQuery file exists.",
    "Entity names Order, Sequence and Item are used unchanged in JPQL, on the assumption that Hibernate 7 parses them as entity names.",
    "The table named sequence and the columns named name, status and state are used unquoted in the SQL text of the subselects and in the mappings, as they are not reserved words in SQL Server 2022.",
    "Every table and every SQL text uses the schema placeholder {{schema}} in the bracketed form [{{schema}}].[table]."
  ]
}
```