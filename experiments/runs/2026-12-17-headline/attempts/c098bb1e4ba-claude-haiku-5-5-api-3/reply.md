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

/**
 * The Class Account. ACCOUNT is the primary table; SIGNON and PROFILE are
 * secondary tables joined on their key. BANNERDATA is not mapped: it is joined
 * on FAVCATEGORY, which is not a key of ACCOUNT, so bannerName is transient.
 */
@Entity
@Table(name = "ACCOUNT", schema = "{{schema}}")
@SecondaryTables({
    @SecondaryTable(name = "SIGNON", schema = "{{schema}}",
        pkJoinColumns = @PrimaryKeyJoinColumn(name = "USERNAME", referencedColumnName = "USERID")),
    @SecondaryTable(name = "PROFILE", schema = "{{schema}}",
        pkJoinColumns = @PrimaryKeyJoinColumn(name = "USERID", referencedColumnName = "USERID"))
})
public class Account implements Serializable {

  private static final long serialVersionUID = 8751282105532159742L;

  @Id
  @Column(name = "USERID", nullable = false)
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

  @Column(table = "SIGNON", name = "PASSWORD")
  private String password;

  @Column(table = "PROFILE", name = "LANGPREF")
  private String languagePreference;

  @Column(table = "PROFILE", name = "FAVCATEGORY")
  private String favouriteCategoryId;

  @Column(table = "PROFILE", name = "MYLISTOPT")
  private boolean listOption;

  @Column(table = "PROFILE", name = "BANNEROPT")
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
@Table(name = "CATEGORY", schema = "{{schema}}")
public class Category implements Serializable {

  private static final long serialVersionUID = 3992469837058393712L;

  @Id
  @Column(name = "CATID", nullable = false)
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

/**
 * The Class Item. ITEM is the primary table; INVENTORY is a secondary table
 * joined on ITEMID and supplies the quantity.
 */
@Entity
@Table(name = "ITEM", schema = "{{schema}}")
@SecondaryTable(name = "INVENTORY", schema = "{{schema}}",
    pkJoinColumns = @PrimaryKeyJoinColumn(name = "ITEMID", referencedColumnName = "ITEMID"))
public class Item implements Serializable {

  private static final long serialVersionUID = -2159121673445254631L;

  @Id
  @Column(name = "ITEMID", nullable = false)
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
  @JoinColumn(name = "PRODUCTID")
  private Product product;

  @Column(table = "INVENTORY", name = "QTY")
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
 * The Class LineItem. The original queries did not fill item or total, so
 * both are transient here.
 */
@Entity
@Table(name = "LINEITEM", schema = "{{schema}}")
@IdClass(LineItemId.class)
public class LineItem implements Serializable {

  private static final long serialVersionUID = 6804536240033522156L;

  @Id
  @Column(name = "ORDERID", nullable = false)
  private int orderId;

  @Id
  @Column(name = "LINENUM", nullable = false)
  private int lineNumber;

  @Column(name = "QUANTITY")
  private int quantity;

  @Column(name = "ITEMID")
  private String itemId;

  @Column(name = "UNITPRICE")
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

FILE: LineItemId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

/**
 * The composite key of LineItem.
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
    return 31 * orderId + lineNumber;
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

/**
 * The Class Order. ORDERS is the primary table; the status comes from
 * ORDERSTATUS, a secondary table joined on ORDERID. The line items are not
 * loaded with the order (as in the original queries), so they are transient.
 */
@Entity
@Table(name = "ORDERS", schema = "{{schema}}")
@SecondaryTable(name = "ORDERSTATUS", schema = "{{schema}}",
    pkJoinColumns = @PrimaryKeyJoinColumn(name = "ORDERID", referencedColumnName = "ORDERID"))
public class Order implements Serializable {

  private static final long serialVersionUID = 6321792448424424931L;

  @Id
  @Column(name = "ORDERID", nullable = false)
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

  @Column(table = "ORDERSTATUS", name = "STATUS")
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

  /** The Constant ORDER_DATE_FORMATTER. */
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
@Table(name = "PRODUCT", schema = "{{schema}}")
public class Product implements Serializable {

  private static final long serialVersionUID = -7492639752670189553L;

  @Id
  @Column(name = "PRODUCTID", nullable = false)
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
@Table(name = "SEQUENCE", schema = "{{schema}}")
public class Sequence implements Serializable {

  private static final long serialVersionUID = 8278780133180137281L;

  @Id
  @Column(name = "NAME", nullable = false)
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
import jakarta.persistence.Query;

public class GetAccountByUsername {

  public static Query getAccountByUsername(EntityManager em, String username) {
    return em.createNativeQuery("""
        SELECT
          ACCOUNT.USERID,
          ACCOUNT.EMAIL,
          ACCOUNT.FIRSTNAME,
          ACCOUNT.LASTNAME,
          ACCOUNT.STATUS,
          ACCOUNT.ADDR1,
          ACCOUNT.ADDR2,
          ACCOUNT.CITY,
          ACCOUNT.STATE,
          ACCOUNT.ZIP,
          ACCOUNT.COUNTRY,
          ACCOUNT.PHONE,
          SIGNON.PASSWORD,
          PROFILE.FAVCATEGORY,
          PROFILE.LANGPREF,
          PROFILE.MYLISTOPT,
          PROFILE.BANNEROPT,
          BANNERDATA.BANNERNAME
        FROM {{schema}}.ACCOUNT
        INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
        INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
        INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
        WHERE ACCOUNT.USERID = :username
        """, Account.class)
        .setParameter("username", username);
  }

}
```

FILE: getAccountByUsername.sql | SqlQuery
```sql
SELECT
  ACCOUNT.USERID,
  ACCOUNT.EMAIL,
  ACCOUNT.FIRSTNAME,
  ACCOUNT.LASTNAME,
  ACCOUNT.STATUS,
  ACCOUNT.ADDR1,
  ACCOUNT.ADDR2,
  ACCOUNT.CITY,
  ACCOUNT.STATE,
  ACCOUNT.ZIP,
  ACCOUNT.COUNTRY,
  ACCOUNT.PHONE,
  SIGNON.PASSWORD,
  PROFILE.FAVCATEGORY,
  PROFILE.LANGPREF,
  PROFILE.MYLISTOPT,
  PROFILE.BANNEROPT,
  BANNERDATA.BANNERNAME
FROM {{schema}}.ACCOUNT
INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = :username
```

FILE: GetAccountByUsernameAndPassword.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAccountByUsernameAndPassword {

  public static Query getAccountByUsernameAndPassword(EntityManager em, String username, String password) {
    return em.createNativeQuery("""
        SELECT
          ACCOUNT.USERID,
          ACCOUNT.EMAIL,
          ACCOUNT.FIRSTNAME,
          ACCOUNT.LASTNAME,
          ACCOUNT.STATUS,
          ACCOUNT.ADDR1,
          ACCOUNT.ADDR2,
          ACCOUNT.CITY,
          ACCOUNT.STATE,
          ACCOUNT.ZIP,
          ACCOUNT.COUNTRY,
          ACCOUNT.PHONE,
          SIGNON.PASSWORD,
          PROFILE.FAVCATEGORY,
          PROFILE.LANGPREF,
          PROFILE.MYLISTOPT,
          PROFILE.BANNEROPT,
          BANNERDATA.BANNERNAME
        FROM {{schema}}.ACCOUNT
        INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
        INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
        INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
        WHERE ACCOUNT.USERID = :username
          AND SIGNON.PASSWORD = :password
        """, Account.class)
        .setParameter("username", username)
        .setParameter("password", password);
  }

}
```

FILE: getAccountByUsernameAndPassword.sql | SqlQuery
```sql
SELECT
  ACCOUNT.USERID,
  ACCOUNT.EMAIL,
  ACCOUNT.FIRSTNAME,
  ACCOUNT.LASTNAME,
  ACCOUNT.STATUS,
  ACCOUNT.ADDR1,
  ACCOUNT.ADDR2,
  ACCOUNT.CITY,
  ACCOUNT.STATE,
  ACCOUNT.ZIP,
  ACCOUNT.COUNTRY,
  ACCOUNT.PHONE,
  SIGNON.PASSWORD,
  PROFILE.FAVCATEGORY,
  PROFILE.LANGPREF,
  PROFILE.MYLISTOPT,
  PROFILE.BANNEROPT,
  BANNERDATA.BANNERNAME
FROM {{schema}}.ACCOUNT
INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = :username
  AND SIGNON.PASSWORD = :password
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

FILE: GetItem.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetItem {

  public static Query getItem(EntityManager em, String itemId) {
    return em.createNativeQuery("""
        SELECT
          I.ITEMID,
          I.LISTPRICE,
          I.UNITCOST,
          I.SUPPLIER,
          I.PRODUCTID,
          I.STATUS,
          I.ATTR1,
          I.ATTR2,
          I.ATTR3,
          I.ATTR4,
          I.ATTR5,
          V.QTY
        FROM {{schema}}.ITEM I
        INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID
        INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
        WHERE I.ITEMID = :itemId
        """, Item.class)
        .setParameter("itemId", itemId);
  }

}
```

FILE: getItem.sql | SqlQuery
```sql
SELECT
  I.ITEMID,
  I.LISTPRICE,
  I.UNITCOST,
  I.SUPPLIER,
  I.PRODUCTID,
  I.STATUS,
  I.ATTR1,
  I.ATTR2,
  I.ATTR3,
  I.ATTR4,
  I.ATTR5,
  V.QTY
FROM {{schema}}.ITEM I
INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID
INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
WHERE I.ITEMID = :itemId
```

FILE: GetItemListByProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetItemListByProduct {

  public static Query getItemListByProduct(EntityManager em, String productId) {
    return em.createNativeQuery("""
        SELECT
          I.ITEMID,
          I.LISTPRICE,
          I.UNITCOST,
          I.SUPPLIER,
          I.PRODUCTID,
          I.STATUS,
          I.ATTR1,
          I.ATTR2,
          I.ATTR3,
          I.ATTR4,
          I.ATTR5,
          V.QTY
        FROM {{schema}}.ITEM I
        INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
        LEFT OUTER JOIN {{schema}}.INVENTORY V ON V.ITEMID = I.ITEMID
        WHERE I.PRODUCTID = :productId
        """, Item.class)
        .setParameter("productId", productId);
  }

}
```

FILE: getItemListByProduct.sql | SqlQuery
```sql
SELECT
  I.ITEMID,
  I.LISTPRICE,
  I.UNITCOST,
  I.SUPPLIER,
  I.PRODUCTID,
  I.STATUS,
  I.ATTR1,
  I.ATTR2,
  I.ATTR3,
  I.ATTR4,
  I.ATTR5,
  V.QTY
FROM {{schema}}.ITEM I
INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
LEFT OUTER JOIN {{schema}}.INVENTORY V ON V.ITEMID = I.ITEMID
WHERE I.PRODUCTID = :productId
```

FILE: GetInventoryQuantity.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetInventoryQuantity {

  public static Query getInventoryQuantity(EntityManager em, String itemId) {
    return em.createNativeQuery("""
        SELECT QTY AS value
        FROM {{schema}}.INVENTORY
        WHERE ITEMID = :itemId
        """)
        .setParameter("itemId", itemId);
  }

}
```

FILE: getInventoryQuantity.sql | SqlQuery
```sql
SELECT QTY AS value
FROM {{schema}}.INVENTORY
WHERE ITEMID = :itemId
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
          BILLADDR1,
          BILLADDR2,
          BILLCITY,
          BILLCOUNTRY,
          BILLSTATE,
          BILLTOFIRSTNAME,
          BILLTOLASTNAME,
          BILLZIP,
          SHIPADDR1,
          SHIPADDR2,
          SHIPCITY,
          SHIPCOUNTRY,
          SHIPSTATE,
          SHIPTOFIRSTNAME,
          SHIPTOLASTNAME,
          SHIPZIP,
          CARDTYPE,
          COURIER,
          CREDITCARD,
          EXPRDATE,
          LOCALE,
          ORDERDATE,
          ORDERS.ORDERID,
          TOTALPRICE,
          USERID,
          ORDERSTATUS.STATUS
        FROM {{schema}}.ORDERS
        INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
        WHERE ORDERS.ORDERID = :orderId
        """, Order.class)
        .setParameter("orderId", orderId);
  }

}
```

FILE: getOrder.sql | SqlQuery
```sql
SELECT
  BILLADDR1,
  BILLADDR2,
  BILLCITY,
  BILLCOUNTRY,
  BILLSTATE,
  BILLTOFIRSTNAME,
  BILLTOLASTNAME,
  BILLZIP,
  SHIPADDR1,
  SHIPADDR2,
  SHIPCITY,
  SHIPCOUNTRY,
  SHIPSTATE,
  SHIPTOFIRSTNAME,
  SHIPTOLASTNAME,
  SHIPZIP,
  CARDTYPE,
  COURIER,
  CREDITCARD,
  EXPRDATE,
  LOCALE,
  ORDERDATE,
  ORDERS.ORDERID,
  TOTALPRICE,
  USERID,
  ORDERSTATUS.STATUS
FROM {{schema}}.ORDERS
INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
WHERE ORDERS.ORDERID = :orderId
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
          BILLADDR1,
          BILLADDR2,
          BILLCITY,
          BILLCOUNTRY,
          BILLSTATE,
          BILLTOFIRSTNAME,
          BILLTOLASTNAME,
          BILLZIP,
          SHIPADDR1,
          SHIPADDR2,
          SHIPCITY,
          SHIPCOUNTRY,
          SHIPSTATE,
          SHIPTOFIRSTNAME,
          SHIPTOLASTNAME,
          SHIPZIP,
          CARDTYPE,
          COURIER,
          CREDITCARD,
          EXPRDATE,
          LOCALE,
          ORDERDATE,
          ORDERS.ORDERID,
          TOTALPRICE,
          USERID,
          ORDERSTATUS.STATUS
        FROM {{schema}}.ORDERS
        INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
        WHERE ORDERS.USERID = :username
        ORDER BY ORDERDATE
        """, Order.class)
        .setParameter("username", username);
  }

}
```

FILE: getOrdersByUsername.sql | SqlQuery
```sql
SELECT
  BILLADDR1,
  BILLADDR2,
  BILLCITY,
  BILLCOUNTRY,
  BILLSTATE,
  BILLTOFIRSTNAME,
  BILLTOLASTNAME,
  BILLZIP,
  SHIPADDR1,
  SHIPADDR2,
  SHIPCITY,
  SHIPCOUNTRY,
  SHIPSTATE,
  SHIPTOFIRSTNAME,
  SHIPTOLASTNAME,
  SHIPZIP,
  CARDTYPE,
  COURIER,
  CREDITCARD,
  EXPRDATE,
  LOCALE,
  ORDERDATE,
  ORDERS.ORDERID,
  TOTALPRICE,
  USERID,
  ORDERSTATUS.STATUS
FROM {{schema}}.ORDERS
INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
WHERE ORDERS.USERID = :username
ORDER BY ORDERDATE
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
        SELECT p FROM Product p WHERE lower(p.name) LIKE :keywords
        """, Product.class)
        .setParameter("keywords", keywords);
  }

}
```

FILE: searchProductList.jpql | JpqlQuery
```text
SELECT p FROM Product p WHERE lower(p.name) LIKE :keywords
```

FILE: GetSequence.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetSequence {

  public static TypedQuery<Sequence> getSequence(EntityManager em, String name) {
    return em.createQuery("""
        SELECT s FROM Sequence s WHERE s.name = :name
        """, Sequence.class)
        .setParameter("name", name);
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
  "model": "Claude (Anthropic); the exact model version is not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All classes and queries use the package Shop, as the rule's example names it; the input namespace org.mybatis.jpetstore.domain is not kept. License headers and Javadoc of the input are not carried over.",
    "Only the SELECT statements are translated. The write statements were already left out of the mapper XML files by the excerpt, and their interface methods (insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, updateInventoryQuantity, insertOrder, insertOrderStatus, insertLineItem, updateSequence) have no SQL in the input, so they are not translated.",
    "Cart and CartItem are not in the input and cannot compile. The constructor LineItem(int, CartItem), Order.initOrder(Account, Cart) and Order.addLineItem(CartItem) were dropped; they are not data access.",
    "getSequence takes String name, because the source query has the parameter #{name}; the Java parameter Sequence sequence of the input is not a query parameter.",
    "Queries that join several tables, or that must keep the inner-join semantics of the original, are written as native SQL (createNativeQuery with the entity class). The native statements are the T-SQL of the input with the same joins and conditions, and the table names are written with the schema placeholder. Their result is returned as jakarta.persistence.Query, because EntityManager.createNativeQuery(String, Class) is declared to return Query; the TypedQuery return type is used for the JPQL queries only.",
    "Column labels of the native statements are the mapped column names (for example ACCOUNT.ADDR1 instead of ADDR1 AS address1), so that the entity mapping reads them without aliases. The rows and their values are the same.",
    "The entity Account has ACCOUNT as primary table and SIGNON and PROFILE as secondary tables, joined on their key. BANNERDATA is joined on FAVCATEGORY, which is not a key of ACCOUNT, so Account.bannerName is @Transient: the native query selects BANNERNAME, but the field is not populated. The rows are the same.",
    "The native queries of Account now also select SIGNON.PASSWORD, so that the password mapping has its column; the original queries did not return the password. Callers receive the password value in these results.",
    "Item.quantity is mapped from INVENTORY.QTY through the secondary table INVENTORY. getItem keeps the inner join to INVENTORY and PRODUCT; getItemListByProduct uses a LEFT OUTER JOIN to INVENTORY so that the quantity is filled without removing rows, assuming INVENTORY.ITEMID is unique.",
    "Order.status is mapped from ORDERSTATUS.STATUS through a secondary table joined on ORDERID. ORDERSTATUS may hold several rows per order; the native queries keep the same row multiplicity as the original joins. The secondary-table mapping is used only to read the columns, so em.find on Order would be wrong if ORDERSTATUS had several rows per order.",
    "Order.lineItems, LineItem.item and LineItem.total are @Transient, because the original queries did not fill them (MyBatis result mapping without associations; the total was only computed in setters that were not called on load).",
    "LineItem uses @IdClass(LineItemId.class) on the composite key ORDERID and LINENUM; LineItemId is a separate JavaEntity file.",
    "The entity Order keeps its name. No JPQL uses the entity name Order; the only queries on Order are native.",
    "Column types assumed: MYLISTOPT and BANNEROPT are integers read as boolean; SUPPLIER, QTY, QUANTITY, LINENUM, ORDERID, NEXTID are integers; LISTPRICE, UNITCOST, UNITPRICE, TOTALPRICE are decimals; ORDERDATE is a datetime mapped to LocalDateTime.",
    "Item.product is a @ManyToOne on ITEM.PRODUCTID with the default fetch type; Order.status and the other columns are read from the native result labels.",
    "The entity mapping uses field access, so the setters that trim (Category, Item, Product) and the calculateTotal calls are not run by the persistence provider.",
    "The JPQL texts are the same in the .jpql files and in the Java text blocks; the native SQL texts are the same in the .sql files and in the Java text blocks. Java 25 text blocks are used.",
    "Each query class is named after its method with a capital first letter (for example GetCategory with method getCategory); the JPQL file is named after the method, as MethodName.jpql, and the native SQL file after the method as .sql.",
    "The LIKE pattern for searchProductList is passed unchanged, as MyBatis did; the caller adds the % signs.",
    "The reply was not compiled or run, and no Hibernate SQL output was checked against the database; the native mapping relies on Hibernate reading result columns by their mapped column names."
  ]
}
```