FILE: Account.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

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
import jakarta.persistence.Transient;

@Entity
@Table(name = "PROFILE", schema = "{{schema}}")
@SecondaryTables({
    @SecondaryTable(name = "ACCOUNT", schema = "{{schema}}",
        pkJoinColumns = @PrimaryKeyJoinColumn(name = "USERID", referencedColumnName = "USERID")),
    @SecondaryTable(name = "SIGNON", schema = "{{schema}}",
        pkJoinColumns = @PrimaryKeyJoinColumn(name = "USERNAME", referencedColumnName = "USERID"))
})
public class Account implements Serializable {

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
  private BannerData bannerData;

  @Id
  @Column(name = "USERID")
  public String getUsername() { return username; }

  public void setUsername(String username) { this.username = username; }

  @Column(name = "PASSWORD", table = "SIGNON")
  public String getPassword() { return password; }

  public void setPassword(String password) { this.password = password; }

  @Column(name = "EMAIL", table = "ACCOUNT")
  public String getEmail() { return email; }

  public void setEmail(String email) { this.email = email; }

  @Column(name = "FIRSTNAME", table = "ACCOUNT")
  public String getFirstName() { return firstName; }

  public void setFirstName(String firstName) { this.firstName = firstName; }

  @Column(name = "LASTNAME", table = "ACCOUNT")
  public String getLastName() { return lastName; }

  public void setLastName(String lastName) { this.lastName = lastName; }

  @Column(name = "STATUS", table = "ACCOUNT")
  public String getStatus() { return status; }

  public void setStatus(String status) { this.status = status; }

  @Column(name = "ADDR1", table = "ACCOUNT")
  public String getAddress1() { return address1; }

  public void setAddress1(String address1) { this.address1 = address1; }

  @Column(name = "ADDR2", table = "ACCOUNT")
  public String getAddress2() { return address2; }

  public void setAddress2(String address2) { this.address2 = address2; }

  @Column(name = "CITY", table = "ACCOUNT")
  public String getCity() { return city; }

  public void setCity(String city) { this.city = city; }

  @Column(name = "STATE", table = "ACCOUNT")
  public String getState() { return state; }

  public void setState(String state) { this.state = state; }

  @Column(name = "ZIP", table = "ACCOUNT")
  public String getZip() { return zip; }

  public void setZip(String zip) { this.zip = zip; }

  @Column(name = "COUNTRY", table = "ACCOUNT")
  public String getCountry() { return country; }

  public void setCountry(String country) { this.country = country; }

  @Column(name = "PHONE", table = "ACCOUNT")
  public String getPhone() { return phone; }

  public void setPhone(String phone) { this.phone = phone; }

  @Column(name = "FAVCATEGORY")
  public String getFavouriteCategoryId() { return favouriteCategoryId; }

  public void setFavouriteCategoryId(String favouriteCategoryId) { this.favouriteCategoryId = favouriteCategoryId; }

  @Column(name = "LANGPREF")
  public String getLanguagePreference() { return languagePreference; }

  public void setLanguagePreference(String languagePreference) { this.languagePreference = languagePreference; }

  @Column(name = "MYLISTOPT")
  public boolean isListOption() { return listOption; }

  public void setListOption(boolean listOption) { this.listOption = listOption; }

  @Column(name = "BANNEROPT")
  public boolean isBannerOption() { return bannerOption; }

  public void setBannerOption(boolean bannerOption) { this.bannerOption = bannerOption; }

  @ManyToOne(fetch = FetchType.EAGER, optional = false)
  @JoinColumn(name = "FAVCATEGORY", referencedColumnName = "FAVCATEGORY", insertable = false, updatable = false)
  public BannerData getBannerData() { return bannerData; }

  public void setBannerData(BannerData bannerData) { this.bannerData = bannerData; }

  @Transient
  public String getBannerName() {
    return bannerData == null ? null : bannerData.getBannerName();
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

@Entity
@Table(name = "BANNERDATA", schema = "{{schema}}")
public class BannerData implements Serializable {

  private static final long serialVersionUID = 1L;

  private String favouriteCategoryId;
  private String bannerName;

  @Id
  @Column(name = "FAVCATEGORY")
  public String getFavouriteCategoryId() { return favouriteCategoryId; }

  public void setFavouriteCategoryId(String favouriteCategoryId) { this.favouriteCategoryId = favouriteCategoryId; }

  @Column(name = "BANNERNAME")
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
@Table(name = "CATEGORY", schema = "{{schema}}")
public class Category implements Serializable {

  private static final long serialVersionUID = 3992469837058393712L;

  private String categoryId;
  private String name;
  private String description;

  @Id
  @Column(name = "CATID")
  public String getCategoryId() { return categoryId; }

  public void setCategoryId(String categoryId) { this.categoryId = categoryId.trim(); }

  @Column(name = "NAME")
  public String getName() { return name; }

  public void setName(String name) { this.name = name; }

  @Column(name = "DESCN")
  public String getDescription() { return description; }

  public void setDescription(String description) { this.description = description; }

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
@Table(name = "ITEM", schema = "{{schema}}")
@SecondaryTable(name = "INVENTORY", schema = "{{schema}}",
    pkJoinColumns = @PrimaryKeyJoinColumn(name = "ITEMID", referencedColumnName = "ITEMID"))
public class Item implements Serializable {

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
  @Column(name = "ITEMID")
  public String getItemId() { return itemId; }

  public void setItemId(String itemId) { this.itemId = itemId.trim(); }

  @Column(name = "QTY", table = "INVENTORY")
  public int getQuantity() { return quantity; }

  public void setQuantity(int quantity) { this.quantity = quantity; }

  @ManyToOne(fetch = FetchType.EAGER)
  @JoinColumn(name = "PRODUCTID", referencedColumnName = "PRODUCTID")
  public Product getProduct() { return product; }

  public void setProduct(Product product) { this.product = product; }

  @Column(name = "SUPPLIER")
  public int getSupplierId() { return supplierId; }

  public void setSupplierId(int supplierId) { this.supplierId = supplierId; }

  @Column(name = "LISTPRICE")
  public BigDecimal getListPrice() { return listPrice; }

  public void setListPrice(BigDecimal listPrice) { this.listPrice = listPrice; }

  @Column(name = "UNITCOST")
  public BigDecimal getUnitCost() { return unitCost; }

  public void setUnitCost(BigDecimal unitCost) { this.unitCost = unitCost; }

  @Column(name = "STATUS")
  public String getStatus() { return status; }

  public void setStatus(String status) { this.status = status; }

  @Column(name = "ATTR1")
  public String getAttribute1() { return attribute1; }

  public void setAttribute1(String attribute1) { this.attribute1 = attribute1; }

  @Column(name = "ATTR2")
  public String getAttribute2() { return attribute2; }

  public void setAttribute2(String attribute2) { this.attribute2 = attribute2; }

  @Column(name = "ATTR3")
  public String getAttribute3() { return attribute3; }

  public void setAttribute3(String attribute3) { this.attribute3 = attribute3; }

  @Column(name = "ATTR4")
  public String getAttribute4() { return attribute4; }

  public void setAttribute4(String attribute4) { this.attribute4 = attribute4; }

  @Column(name = "ATTR5")
  public String getAttribute5() { return attribute5; }

  public void setAttribute5(String attribute5) { this.attribute5 = attribute5; }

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

@Entity
@Table(name = "LINEITEM", schema = "{{schema}}")
@IdClass(LineItemId.class)
public class LineItem implements Serializable {

  private static final long serialVersionUID = 6804536240033522156L;

  private int orderId;
  private int lineNumber;
  private int quantity;
  private String itemId;
  private BigDecimal unitPrice;
  private Item item;
  private BigDecimal total;

  @Id
  @Column(name = "ORDERID")
  public int getOrderId() { return orderId; }

  public void setOrderId(int orderId) { this.orderId = orderId; }

  @Id
  @Column(name = "LINENUM")
  public int getLineNumber() { return lineNumber; }

  public void setLineNumber(int lineNumber) { this.lineNumber = lineNumber; }

  @Column(name = "ITEMID")
  public String getItemId() { return itemId; }

  public void setItemId(String itemId) { this.itemId = itemId; }

  @Column(name = "UNITPRICE")
  public BigDecimal getUnitPrice() { return unitPrice; }

  public void setUnitPrice(BigDecimal unitPrice) { this.unitPrice = unitPrice; }

  @Transient
  public BigDecimal getTotal() { return total; }

  @Transient
  public Item getItem() { return item; }

  public void setItem(Item item) {
    this.item = item;
    calculateTotal();
  }

  @Column(name = "QUANTITY")
  public int getQuantity() { return quantity; }

  public void setQuantity(int quantity) {
    this.quantity = quantity;
    calculateTotal();
  }

  private void calculateTotal() {
    total = (item == null || item.getListPrice() == null)
        ? null
        : item.getListPrice().multiply(new BigDecimal(quantity));
  }

}
```

FILE: LineItemId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

public class LineItemId implements Serializable {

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
    if (!(o instanceof LineItemId that)) {
      return false;
    }
    return orderId == that.orderId && lineNumber == that.lineNumber;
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

@Entity
@Table(name = "ORDERS", schema = "{{schema}}")
@SecondaryTable(name = "ORDERSTATUS", schema = "{{schema}}",
    pkJoinColumns = @PrimaryKeyJoinColumn(name = "ORDERID", referencedColumnName = "ORDERID"))
public class Order implements Serializable {

  private static final long serialVersionUID = 6321792448424424931L;

  private static final DateTimeFormatter ORDER_DATE_FORMATTER = DateTimeFormatter.ofPattern("yyyy/MM/dd HH:mm:ss");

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
  @Column(name = "ORDERID")
  public int getOrderId() { return orderId; }

  public void setOrderId(int orderId) { this.orderId = orderId; }

  @Column(name = "USERID")
  public String getUsername() { return username; }

  public void setUsername(String username) { this.username = username; }

  @Column(name = "ORDERDATE")
  public LocalDateTime getOrderDate() { return orderDate; }

  public void setOrderDate(LocalDateTime orderDate) { this.orderDate = orderDate; }

  @Column(name = "SHIPADDR1")
  public String getShipAddress1() { return shipAddress1; }

  public void setShipAddress1(String shipAddress1) { this.shipAddress1 = shipAddress1; }

  @Column(name = "SHIPADDR2")
  public String getShipAddress2() { return shipAddress2; }

  public void setShipAddress2(String shipAddress2) { this.shipAddress2 = shipAddress2; }

  @Column(name = "SHIPCITY")
  public String getShipCity() { return shipCity; }

  public void setShipCity(String shipCity) { this.shipCity = shipCity; }

  @Column(name = "SHIPSTATE")
  public String getShipState() { return shipState; }

  public void setShipState(String shipState) { this.shipState = shipState; }

  @Column(name = "SHIPZIP")
  public String getShipZip() { return shipZip; }

  public void setShipZip(String shipZip) { this.shipZip = shipZip; }

  @Column(name = "SHIPCOUNTRY")
  public String getShipCountry() { return shipCountry; }

  public void setShipCountry(String shipCountry) { this.shipCountry = shipCountry; }

  @Column(name = "BILLADDR1")
  public String getBillAddress1() { return billAddress1; }

  public void setBillAddress1(String billAddress1) { this.billAddress1 = billAddress1; }

  @Column(name = "BILLADDR2")
  public String getBillAddress2() { return billAddress2; }

  public void setBillAddress2(String billAddress2) { this.billAddress2 = billAddress2; }

  @Column(name = "BILLCITY")
  public String getBillCity() { return billCity; }

  public void setBillCity(String billCity) { this.billCity = billCity; }

  @Column(name = "BILLSTATE")
  public String getBillState() { return billState; }

  public void setBillState(String billState) { this.billState = billState; }

  @Column(name = "BILLZIP")
  public String getBillZip() { return billZip; }

  public void setBillZip(String billZip) { this.billZip = billZip; }

  @Column(name = "BILLCOUNTRY")
  public String getBillCountry() { return billCountry; }

  public void setBillCountry(String billCountry) { this.billCountry = billCountry; }

  @Column(name = "COURIER")
  public String getCourier() { return courier; }

  public void setCourier(String courier) { this.courier = courier; }

  @Column(name = "TOTALPRICE")
  public BigDecimal getTotalPrice() { return totalPrice; }

  public void setTotalPrice(BigDecimal totalPrice) { this.totalPrice = totalPrice; }

  @Column(name = "BILLTOFIRSTNAME")
  public String getBillToFirstName() { return billToFirstName; }

  public void setBillToFirstName(String billToFirstName) { this.billToFirstName = billToFirstName; }

  @Column(name = "BILLTOLASTNAME")
  public String getBillToLastName() { return billToLastName; }

  public void setBillToLastName(String billToLastName) { this.billToLastName = billToLastName; }

  @Column(name = "SHIPTOFIRSTNAME")
  public String getShipToFirstName() { return shipToFirstName; }

  public void setShipToFirstName(String shipToFirstName) { this.shipToFirstName = shipToFirstName; }

  @Column(name = "SHIPTOLASTNAME")
  public String getShipToLastName() { return shipToLastName; }

  public void setShipToLastName(String shipToLastName) { this.shipToLastName = shipToLastName; }

  @Column(name = "CREDITCARD")
  public String getCreditCard() { return creditCard; }

  public void setCreditCard(String creditCard) { this.creditCard = creditCard; }

  @Column(name = "EXPRDATE")
  public String getExpiryDate() { return expiryDate; }

  public void setExpiryDate(String expiryDate) { this.expiryDate = expiryDate; }

  @Column(name = "CARDTYPE")
  public String getCardType() { return cardType; }

  public void setCardType(String cardType) { this.cardType = cardType; }

  @Column(name = "LOCALE")
  public String getLocale() { return locale; }

  public void setLocale(String locale) { this.locale = locale; }

  @Column(name = "STATUS", table = "ORDERSTATUS")
  public String getStatus() { return status; }

  public void setStatus(String status) { this.status = status; }

  @Transient
  public List<LineItem> getLineItems() { return lineItems; }

  public void setLineItems(List<LineItem> lineItems) { this.lineItems = lineItems; }

  public void addLineItem(LineItem lineItem) { lineItems.add(lineItem); }

  @Transient
  public String getFormattedOrderDate() {
    return orderDate.format(ORDER_DATE_FORMATTER);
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
@Table(name = "PRODUCT", schema = "{{schema}}")
public class Product implements Serializable {

  private static final long serialVersionUID = -7492639752670189553L;

  private String productId;
  private String categoryId;
  private String name;
  private String description;

  @Id
  @Column(name = "PRODUCTID")
  public String getProductId() { return productId; }

  public void setProductId(String productId) { this.productId = productId.trim(); }

  @Column(name = "CATEGORY")
  public String getCategoryId() { return categoryId; }

  public void setCategoryId(String categoryId) { this.categoryId = categoryId; }

  @Column(name = "NAME")
  public String getName() { return name; }

  public void setName(String name) { this.name = name; }

  @Column(name = "DESCN")
  public String getDescription() { return description; }

  public void setDescription(String description) { this.description = description; }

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
@Table(name = "SEQUENCE", schema = "{{schema}}")
public class Sequence implements Serializable {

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
  @Column(name = "NAME")
  public String getName() { return name; }

  public void setName(String name) { this.name = name; }

  @Column(name = "NEXTID")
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
    String sql = """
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
          PROFILE.LANGPREF,
          PROFILE.FAVCATEGORY,
          PROFILE.MYLISTOPT,
          PROFILE.BANNEROPT,
          CAST(NULL AS VARCHAR(50)) AS PASSWORD
        FROM {{schema}}.ACCOUNT
        INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
        INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
        INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
        WHERE ACCOUNT.USERID = :username
        """;
    return em.createNativeQuery(sql, Account.class).setParameter("username", username);
  }

}
```

FILE: GetAccountByUsername.sql | SqlQuery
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
  PROFILE.LANGPREF,
  PROFILE.FAVCATEGORY,
  PROFILE.MYLISTOPT,
  PROFILE.BANNEROPT,
  CAST(NULL AS VARCHAR(50)) AS PASSWORD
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
    String sql = """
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
          PROFILE.LANGPREF,
          PROFILE.FAVCATEGORY,
          PROFILE.MYLISTOPT,
          PROFILE.BANNEROPT,
          CAST(NULL AS VARCHAR(50)) AS PASSWORD
        FROM {{schema}}.ACCOUNT
        INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
        INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
        INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
        WHERE ACCOUNT.USERID = :username
          AND SIGNON.PASSWORD = :password
        """;
    return em.createNativeQuery(sql, Account.class)
        .setParameter("username", username)
        .setParameter("password", password);
  }

}
```

FILE: GetAccountByUsernameAndPassword.sql | SqlQuery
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
  PROFILE.LANGPREF,
  PROFILE.FAVCATEGORY,
  PROFILE.MYLISTOPT,
  PROFILE.BANNEROPT,
  CAST(NULL AS VARCHAR(50)) AS PASSWORD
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
    String jpql = "SELECT c FROM Category c WHERE c.categoryId = :categoryId";
    return em.createQuery(jpql, Category.class).setParameter("categoryId", categoryId);
  }

}
```

FILE: GetCategory.jpql | JpqlQuery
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

FILE: GetCategoryList.jpql | JpqlQuery
```text
SELECT c FROM Category c
```

FILE: GetItemListByProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetItemListByProduct {

  public static Query getItemListByProduct(EntityManager em, String productId) {
    String sql = """
        SELECT
          I.ITEMID,
          I.LISTPRICE,
          I.UNITCOST,
          I.SUPPLIER,
          I.STATUS,
          I.ATTR1,
          I.ATTR2,
          I.ATTR3,
          I.ATTR4,
          I.ATTR5,
          I.PRODUCTID,
          CAST(0 AS INT) AS QTY
        FROM {{schema}}.ITEM I
        INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
        WHERE I.PRODUCTID = :productId
        """;
    return em.createNativeQuery(sql, Item.class).setParameter("productId", productId);
  }

}
```

FILE: GetItemListByProduct.sql | SqlQuery
```sql
SELECT
  I.ITEMID,
  I.LISTPRICE,
  I.UNITCOST,
  I.SUPPLIER,
  I.STATUS,
  I.ATTR1,
  I.ATTR2,
  I.ATTR3,
  I.ATTR4,
  I.ATTR5,
  I.PRODUCTID,
  CAST(0 AS INT) AS QTY
FROM {{schema}}.ITEM I
INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
WHERE I.PRODUCTID = :productId
```

FILE: GetItem.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetItem {

  public static Query getItem(EntityManager em, String itemId) {
    String sql = """
        SELECT
          I.ITEMID,
          I.LISTPRICE,
          I.UNITCOST,
          I.SUPPLIER,
          I.STATUS,
          I.ATTR1,
          I.ATTR2,
          I.ATTR3,
          I.ATTR4,
          I.ATTR5,
          I.PRODUCTID,
          V.QTY
        FROM {{schema}}.ITEM I
        INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID
        INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
        WHERE I.ITEMID = :itemId
        """;
    return em.createNativeQuery(sql, Item.class).setParameter("itemId", itemId);
  }

}
```

FILE: GetItem.sql | SqlQuery
```sql
SELECT
  I.ITEMID,
  I.LISTPRICE,
  I.UNITCOST,
  I.SUPPLIER,
  I.STATUS,
  I.ATTR1,
  I.ATTR2,
  I.ATTR3,
  I.ATTR4,
  I.ATTR5,
  I.PRODUCTID,
  V.QTY
FROM {{schema}}.ITEM I
INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID
INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
WHERE I.ITEMID = :itemId
```

FILE: GetInventoryQuantity.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetInventoryQuantity {

  public static Query getInventoryQuantity(EntityManager em, String itemId) {
    String sql = """
        SELECT QTY AS value FROM {{schema}}.INVENTORY WHERE ITEMID = :itemId
        """;
    return em.createNativeQuery(sql).setParameter("itemId", itemId);
  }

}
```

FILE: GetInventoryQuantity.sql | SqlQuery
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
    String jpql = "SELECT l FROM LineItem l WHERE l.orderId = :orderId";
    return em.createQuery(jpql, LineItem.class).setParameter("orderId", orderId);
  }

}
```

FILE: GetLineItemsByOrderId.jpql | JpqlQuery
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
    String sql = """
        SELECT
          ORDERS.BILLADDR1,
          ORDERS.BILLADDR2,
          ORDERS.BILLCITY,
          ORDERS.BILLCOUNTRY,
          ORDERS.BILLSTATE,
          ORDERS.BILLTOFIRSTNAME,
          ORDERS.BILLTOLASTNAME,
          ORDERS.BILLZIP,
          ORDERS.SHIPADDR1,
          ORDERS.SHIPADDR2,
          ORDERS.SHIPCITY,
          ORDERS.SHIPCOUNTRY,
          ORDERS.SHIPSTATE,
          ORDERS.SHIPTOFIRSTNAME,
          ORDERS.SHIPTOLASTNAME,
          ORDERS.SHIPZIP,
          ORDERS.CARDTYPE,
          ORDERS.COURIER,
          ORDERS.CREDITCARD,
          ORDERS.EXPRDATE,
          ORDERS.LOCALE,
          ORDERS.ORDERDATE,
          ORDERS.ORDERID,
          ORDERS.TOTALPRICE,
          ORDERS.USERID,
          ORDERSTATUS.STATUS
        FROM {{schema}}.ORDERS
        INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
        WHERE ORDERS.ORDERID = :orderId
        """;
    return em.createNativeQuery(sql, Order.class).setParameter("orderId", orderId);
  }

}
```

FILE: GetOrder.sql | SqlQuery
```sql
SELECT
  ORDERS.BILLADDR1,
  ORDERS.BILLADDR2,
  ORDERS.BILLCITY,
  ORDERS.BILLCOUNTRY,
  ORDERS.BILLSTATE,
  ORDERS.BILLTOFIRSTNAME,
  ORDERS.BILLTOLASTNAME,
  ORDERS.BILLZIP,
  ORDERS.SHIPADDR1,
  ORDERS.SHIPADDR2,
  ORDERS.SHIPCITY,
  ORDERS.SHIPCOUNTRY,
  ORDERS.SHIPSTATE,
  ORDERS.SHIPTOFIRSTNAME,
  ORDERS.SHIPTOLASTNAME,
  ORDERS.SHIPZIP,
  ORDERS.CARDTYPE,
  ORDERS.COURIER,
  ORDERS.CREDITCARD,
  ORDERS.EXPRDATE,
  ORDERS.LOCALE,
  ORDERS.ORDERDATE,
  ORDERS.ORDERID,
  ORDERS.TOTALPRICE,
  ORDERS.USERID,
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
    String sql = """
        SELECT
          ORDERS.BILLADDR1,
          ORDERS.BILLADDR2,
          ORDERS.BILLCITY,
          ORDERS.BILLCOUNTRY,
          ORDERS.BILLSTATE,
          ORDERS.BILLTOFIRSTNAME,
          ORDERS.BILLTOLASTNAME,
          ORDERS.BILLZIP,
          ORDERS.SHIPADDR1,
          ORDERS.SHIPADDR2,
          ORDERS.SHIPCITY,
          ORDERS.SHIPCOUNTRY,
          ORDERS.SHIPSTATE,
          ORDERS.SHIPTOFIRSTNAME,
          ORDERS.SHIPTOLASTNAME,
          ORDERS.SHIPZIP,
          ORDERS.CARDTYPE,
          ORDERS.COURIER,
          ORDERS.CREDITCARD,
          ORDERS.EXPRDATE,
          ORDERS.LOCALE,
          ORDERS.ORDERDATE,
          ORDERS.ORDERID,
          ORDERS.TOTALPRICE,
          ORDERS.USERID,
          ORDERSTATUS.STATUS
        FROM {{schema}}.ORDERS
        INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
        WHERE ORDERS.USERID = :username
        ORDER BY ORDERDATE
        """;
    return em.createNativeQuery(sql, Order.class).setParameter("username", username);
  }

}
```

FILE: GetOrdersByUsername.sql | SqlQuery
```sql
SELECT
  ORDERS.BILLADDR1,
  ORDERS.BILLADDR2,
  ORDERS.BILLCITY,
  ORDERS.BILLCOUNTRY,
  ORDERS.BILLSTATE,
  ORDERS.BILLTOFIRSTNAME,
  ORDERS.BILLTOLASTNAME,
  ORDERS.BILLZIP,
  ORDERS.SHIPADDR1,
  ORDERS.SHIPADDR2,
  ORDERS.SHIPCITY,
  ORDERS.SHIPCOUNTRY,
  ORDERS.SHIPSTATE,
  ORDERS.SHIPTOFIRSTNAME,
  ORDERS.SHIPTOLASTNAME,
  ORDERS.SHIPZIP,
  ORDERS.CARDTYPE,
  ORDERS.COURIER,
  ORDERS.CREDITCARD,
  ORDERS.EXPRDATE,
  ORDERS.LOCALE,
  ORDERS.ORDERDATE,
  ORDERS.ORDERID,
  ORDERS.TOTALPRICE,
  ORDERS.USERID,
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
    String jpql = "SELECT p FROM Product p WHERE p.productId = :productId";
    return em.createQuery(jpql, Product.class).setParameter("productId", productId);
  }

}
```

FILE: GetProduct.jpql | JpqlQuery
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

FILE: GetProductListByCategory.jpql | JpqlQuery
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
    String jpql = "SELECT p FROM Product p WHERE lower(p.name) LIKE :keywords";
    return em.createQuery(jpql, Product.class).setParameter("keywords", keywords);
  }

}
```

FILE: SearchProductList.jpql | JpqlQuery
```text
SELECT p FROM Product p WHERE lower(p.name) LIKE :keywords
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

FILE: GetSequence.jpql | JpqlQuery
```text
SELECT s FROM Sequence s WHERE s.name = :name
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Account is mapped with PROFILE as the root table, ACCOUNT and SIGNON as secondary tables joined on USERID and USERNAME; Account.username is PROFILE.USERID, which equals SIGNON.USERNAME under the join.",
    "BannerData is a new entity (not in the input) for BANNERDATA, reached through a read-only ManyToOne on PROFILE.FAVCATEGORY; Account.bannerName is a derived getter without a setter.",
    "The account queries do not select the password, as in the source; they project CAST(NULL AS VARCHAR(50)) AS PASSWORD so the mapped column is present and the field stays null, as in the source.",
    "Native queries map result columns by name, so the SQL selects entity column names without property aliases; the source aliases such as address1 were replaced by column names.",
    "Native queries return jakarta Query, because createNativeQuery(String, Class) is typed Query in Jakarta Persistence; TypedQuery is used only for JPQL queries.",
    "Queries that join several tables or need columns of secondary tables (Account, Item, Order) are native SQL; single-entity queries (Category, Product, LineItem, Sequence) are JPQL.",
    "Item.quantity maps INVENTORY.QTY through a secondary table. getItemListByProduct does not join INVENTORY and projects CAST(0 AS INT) AS QTY, the value the source leaves in quantity.",
    "getInventoryQuantity is a native single-column select: Hibernate returns each row as a scalar, not as an Object[]. Returning Object[] would require changing the selected fields, so this deviates from the brief.",
    "ORDERSTATUS is assumed to hold at most one row per ORDERID, because Order identity is ORDERID; with several status rows the source returns one row per status and the entity would collapse them.",
    "Order.lineItems is transient and starts empty, as in the source; none of the listed queries loads line items.",
    "LineItem uses @IdClass with a new LineItemId class (not in the input) for the key ORDERID and LINENUM. LineItem.item is transient because the source queries do not load it; total is transient and computed as in the source, so it stays null here.",
    "Property access is used (annotations on getters) so that the trimming setters of Category, Item and Product still run on load, as MyBatis calls setters.",
    "The boolean properties listOption and bannerOption map to INT-or-BIT columns MYLISTOPT and BANNEROPT and are read through getBoolean, as MyBatis does.",
    "Primary keys assumed: CATEGORY.CATID, PRODUCT.PRODUCTID, ITEM.ITEMID, INVENTORY.ITEMID, LINEITEM (ORDERID, LINENUM), ORDERS.ORDERID, SEQUENCE.NAME, BANNERDATA.FAVCATEGORY, PROFILE.USERID, SIGNON.USERNAME.",
    "Methods with no statement in the input were not translated: insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, updateInventoryQuantity, insertLineItem, insertOrder, insertOrderStatus, updateSequence. getSequence is translated although the caller does not run it.",
    "Methods and code depending on Cart, CartItem or other classes not in the input were dropped: LineItem(int, CartItem), Order.initOrder, Order.addLineItem(CartItem). toString methods were dropped. addLineItem(LineItem), getFormattedOrderDate and calculateTotal were kept.",
    "Query classes are named after the source method with an initial capital (GetAccountByUsername, and so on); files GetX.java, GetX.jpql and GetX.sql share that name; method names and parameter names follow the source.",
    "getSequence takes the Sequence object as in the source and binds its name property to the parameter name.",
    "Entity name Order is kept and used only in native queries, to avoid ambiguity with the JPQL ORDER keyword; the JPQL queries use Sequence, LineItem, Product and Category, which are not JPQL keywords.",
    "The SQL and JPQL text is written both in the .sql or .jpql file and inline as a string in the Java query file, because the Java file cannot read the other file at run time.",
    "Eager ManyToOne loads (Item to Product, Account to BannerData) happen during the query call, while the entity manager is open.",
    "The ORDERDATE column is mapped to LocalDateTime without time zone conversion, as in the source.",
    "The inner joins of the source are kept in the native SQL, so the secondary tables are never left-joined by Hibernate."
  ]
}
```