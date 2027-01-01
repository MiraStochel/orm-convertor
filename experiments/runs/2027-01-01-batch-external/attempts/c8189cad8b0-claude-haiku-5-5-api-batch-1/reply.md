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

@Entity
@Table(name = "ACCOUNT", schema = "{{schema}}")
@SecondaryTables({
    @SecondaryTable(name = "SIGNON", schema = "{{schema}}",
        pkJoinColumns = @PrimaryKeyJoinColumn(name = "USERNAME", referencedColumnName = "USERID")),
    @SecondaryTable(name = "PROFILE", schema = "{{schema}}",
        pkJoinColumns = @PrimaryKeyJoinColumn(name = "USERID", referencedColumnName = "USERID")),
    @SecondaryTable(name = "BANNERDATA", schema = "{{schema}}",
        pkJoinColumns = @PrimaryKeyJoinColumn(name = "FAVCATEGORY", referencedColumnName = "FAVCATEGORY"))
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
  private String bannerName;

  public Account() {
  }

  @Id
  @Column(name = "USERNAME", table = "SIGNON")
  public String getUsername() {
    return username;
  }

  public void setUsername(String username) {
    this.username = username;
  }

  @Column(name = "PASSWORD", table = "SIGNON")
  public String getPassword() {
    return password;
  }

  public void setPassword(String password) {
    this.password = password;
  }

  @Column(name = "EMAIL")
  public String getEmail() {
    return email;
  }

  public void setEmail(String email) {
    this.email = email;
  }

  @Column(name = "FIRSTNAME")
  public String getFirstName() {
    return firstName;
  }

  public void setFirstName(String firstName) {
    this.firstName = firstName;
  }

  @Column(name = "LASTNAME")
  public String getLastName() {
    return lastName;
  }

  public void setLastName(String lastName) {
    this.lastName = lastName;
  }

  @Column(name = "STATUS")
  public String getStatus() {
    return status;
  }

  public void setStatus(String status) {
    this.status = status;
  }

  @Column(name = "ADDR1")
  public String getAddress1() {
    return address1;
  }

  public void setAddress1(String address1) {
    this.address1 = address1;
  }

  @Column(name = "ADDR2")
  public String getAddress2() {
    return address2;
  }

  public void setAddress2(String address2) {
    this.address2 = address2;
  }

  @Column(name = "CITY")
  public String getCity() {
    return city;
  }

  public void setCity(String city) {
    this.city = city;
  }

  @Column(name = "STATE")
  public String getState() {
    return state;
  }

  public void setState(String state) {
    this.state = state;
  }

  @Column(name = "ZIP")
  public String getZip() {
    return zip;
  }

  public void setZip(String zip) {
    this.zip = zip;
  }

  @Column(name = "COUNTRY")
  public String getCountry() {
    return country;
  }

  public void setCountry(String country) {
    this.country = country;
  }

  @Column(name = "PHONE")
  public String getPhone() {
    return phone;
  }

  public void setPhone(String phone) {
    this.phone = phone;
  }

  @Column(name = "FAVCATEGORY", table = "PROFILE")
  public String getFavouriteCategoryId() {
    return favouriteCategoryId;
  }

  public void setFavouriteCategoryId(String favouriteCategoryId) {
    this.favouriteCategoryId = favouriteCategoryId;
  }

  @Column(name = "LANGPREF", table = "PROFILE")
  public String getLanguagePreference() {
    return languagePreference;
  }

  public void setLanguagePreference(String languagePreference) {
    this.languagePreference = languagePreference;
  }

  @Column(name = "MYLISTOPT", table = "PROFILE")
  public boolean isListOption() {
    return listOption;
  }

  public void setListOption(boolean listOption) {
    this.listOption = listOption;
  }

  @Column(name = "BANNEROPT", table = "PROFILE")
  public boolean isBannerOption() {
    return bannerOption;
  }

  public void setBannerOption(boolean bannerOption) {
    this.bannerOption = bannerOption;
  }

  @Column(name = "BANNERNAME", table = "BANNERDATA")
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

@Entity
@Table(name = "CATEGORY", schema = "{{schema}}")
public class Category implements Serializable {

  private static final long serialVersionUID = 3992469837058393712L;

  private String categoryId;
  private String name;
  private String description;

  public Category() {
  }

  @Id
  @Column(name = "CATID")
  public String getCategoryId() {
    return categoryId;
  }

  public void setCategoryId(String categoryId) {
    this.categoryId = categoryId.trim();
  }

  @Column(name = "NAME")
  public String getName() {
    return name;
  }

  public void setName(String name) {
    this.name = name;
  }

  @Column(name = "DESCN")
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

  public Item() {
  }

  @Id
  @Column(name = "ITEMID")
  public String getItemId() {
    return itemId;
  }

  public void setItemId(String itemId) {
    this.itemId = itemId.trim();
  }

  @Column(name = "QTY", table = "INVENTORY")
  public int getQuantity() {
    return quantity;
  }

  public void setQuantity(int quantity) {
    this.quantity = quantity;
  }

  @ManyToOne
  @JoinColumn(name = "PRODUCTID", referencedColumnName = "PRODUCTID")
  public Product getProduct() {
    return product;
  }

  public void setProduct(Product product) {
    this.product = product;
  }

  @Column(name = "SUPPLIER")
  public int getSupplierId() {
    return supplierId;
  }

  public void setSupplierId(int supplierId) {
    this.supplierId = supplierId;
  }

  @Column(name = "LISTPRICE")
  public BigDecimal getListPrice() {
    return listPrice;
  }

  public void setListPrice(BigDecimal listPrice) {
    this.listPrice = listPrice;
  }

  @Column(name = "UNITCOST")
  public BigDecimal getUnitCost() {
    return unitCost;
  }

  public void setUnitCost(BigDecimal unitCost) {
    this.unitCost = unitCost;
  }

  @Column(name = "STATUS")
  public String getStatus() {
    return status;
  }

  public void setStatus(String status) {
    this.status = status;
  }

  @Column(name = "ATTR1")
  public String getAttribute1() {
    return attribute1;
  }

  public void setAttribute1(String attribute1) {
    this.attribute1 = attribute1;
  }

  @Column(name = "ATTR2")
  public String getAttribute2() {
    return attribute2;
  }

  public void setAttribute2(String attribute2) {
    this.attribute2 = attribute2;
  }

  @Column(name = "ATTR3")
  public String getAttribute3() {
    return attribute3;
  }

  public void setAttribute3(String attribute3) {
    this.attribute3 = attribute3;
  }

  @Column(name = "ATTR4")
  public String getAttribute4() {
    return attribute4;
  }

  public void setAttribute4(String attribute4) {
    this.attribute4 = attribute4;
  }

  @Column(name = "ATTR5")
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

  public LineItem() {
  }

  @Id
  @Column(name = "ORDERID")
  public int getOrderId() {
    return orderId;
  }

  public void setOrderId(int orderId) {
    this.orderId = orderId;
  }

  @Id
  @Column(name = "LINENUM")
  public int getLineNumber() {
    return lineNumber;
  }

  public void setLineNumber(int lineNumber) {
    this.lineNumber = lineNumber;
  }

  @Column(name = "ITEMID")
  public String getItemId() {
    return itemId;
  }

  public void setItemId(String itemId) {
    this.itemId = itemId;
  }

  @Column(name = "UNITPRICE")
  public BigDecimal getUnitPrice() {
    return unitPrice;
  }

  public void setUnitPrice(BigDecimal unitPrice) {
    this.unitPrice = unitPrice;
  }

  @Column(name = "QUANTITY")
  public int getQuantity() {
    return quantity;
  }

  public void setQuantity(int quantity) {
    this.quantity = quantity;
    calculateTotal();
  }

  @Transient
  public Item getItem() {
    return item;
  }

  public void setItem(Item item) {
    this.item = item;
    calculateTotal();
  }

  @Transient
  public BigDecimal getTotal() {
    return total;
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
    return Objects.hash(orderId, lineNumber);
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

  public Order() {
  }

  @Id
  @Column(name = "ORDERID")
  public int getOrderId() {
    return orderId;
  }

  public void setOrderId(int orderId) {
    this.orderId = orderId;
  }

  @Column(name = "USERID")
  public String getUsername() {
    return username;
  }

  public void setUsername(String username) {
    this.username = username;
  }

  @Column(name = "ORDERDATE")
  public LocalDateTime getOrderDate() {
    return orderDate;
  }

  public void setOrderDate(LocalDateTime orderDate) {
    this.orderDate = orderDate;
  }

  @Column(name = "SHIPADDR1")
  public String getShipAddress1() {
    return shipAddress1;
  }

  public void setShipAddress1(String shipAddress1) {
    this.shipAddress1 = shipAddress1;
  }

  @Column(name = "SHIPADDR2")
  public String getShipAddress2() {
    return shipAddress2;
  }

  public void setShipAddress2(String shipAddress2) {
    this.shipAddress2 = shipAddress2;
  }

  @Column(name = "SHIPCITY")
  public String getShipCity() {
    return shipCity;
  }

  public void setShipCity(String shipCity) {
    this.shipCity = shipCity;
  }

  @Column(name = "SHIPSTATE")
  public String getShipState() {
    return shipState;
  }

  public void setShipState(String shipState) {
    this.shipState = shipState;
  }

  @Column(name = "SHIPZIP")
  public String getShipZip() {
    return shipZip;
  }

  public void setShipZip(String shipZip) {
    this.shipZip = shipZip;
  }

  @Column(name = "SHIPCOUNTRY")
  public String getShipCountry() {
    return shipCountry;
  }

  public void setShipCountry(String shipCountry) {
    this.shipCountry = shipCountry;
  }

  @Column(name = "BILLADDR1")
  public String getBillAddress1() {
    return billAddress1;
  }

  public void setBillAddress1(String billAddress1) {
    this.billAddress1 = billAddress1;
  }

  @Column(name = "BILLADDR2")
  public String getBillAddress2() {
    return billAddress2;
  }

  public void setBillAddress2(String billAddress2) {
    this.billAddress2 = billAddress2;
  }

  @Column(name = "BILLCITY")
  public String getBillCity() {
    return billCity;
  }

  public void setBillCity(String billCity) {
    this.billCity = billCity;
  }

  @Column(name = "BILLSTATE")
  public String getBillState() {
    return billState;
  }

  public void setBillState(String billState) {
    this.billState = billState;
  }

  @Column(name = "BILLZIP")
  public String getBillZip() {
    return billZip;
  }

  public void setBillZip(String billZip) {
    this.billZip = billZip;
  }

  @Column(name = "BILLCOUNTRY")
  public String getBillCountry() {
    return billCountry;
  }

  public void setBillCountry(String billCountry) {
    this.billCountry = billCountry;
  }

  @Column(name = "COURIER")
  public String getCourier() {
    return courier;
  }

  public void setCourier(String courier) {
    this.courier = courier;
  }

  @Column(name = "TOTALPRICE")
  public BigDecimal getTotalPrice() {
    return totalPrice;
  }

  public void setTotalPrice(BigDecimal totalPrice) {
    this.totalPrice = totalPrice;
  }

  @Column(name = "BILLTOFIRSTNAME")
  public String getBillToFirstName() {
    return billToFirstName;
  }

  public void setBillToFirstName(String billToFirstName) {
    this.billToFirstName = billToFirstName;
  }

  @Column(name = "BILLTOLASTNAME")
  public String getBillToLastName() {
    return billToLastName;
  }

  public void setBillToLastName(String billToLastName) {
    this.billToLastName = billToLastName;
  }

  @Column(name = "SHIPTOFIRSTNAME")
  public String getShipToFirstName() {
    return shipToFirstName;
  }

  public void setShipToFirstName(String shipToFirstName) {
    this.shipToFirstName = shipToFirstName;
  }

  @Column(name = "SHIPTOLASTNAME")
  public String getShipToLastName() {
    return shipToLastName;
  }

  public void setShipToLastName(String shipToLastName) {
    this.shipToLastName = shipToLastName;
  }

  @Column(name = "CREDITCARD")
  public String getCreditCard() {
    return creditCard;
  }

  public void setCreditCard(String creditCard) {
    this.creditCard = creditCard;
  }

  @Column(name = "EXPRDATE")
  public String getExpiryDate() {
    return expiryDate;
  }

  public void setExpiryDate(String expiryDate) {
    this.expiryDate = expiryDate;
  }

  @Column(name = "CARDTYPE")
  public String getCardType() {
    return cardType;
  }

  public void setCardType(String cardType) {
    this.cardType = cardType;
  }

  @Column(name = "LOCALE")
  public String getLocale() {
    return locale;
  }

  public void setLocale(String locale) {
    this.locale = locale;
  }

  @Column(name = "STATUS", table = "ORDERSTATUS")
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

  public Product() {
  }

  @Id
  @Column(name = "PRODUCTID")
  public String getProductId() {
    return productId;
  }

  public void setProductId(String productId) {
    this.productId = productId.trim();
  }

  @Column(name = "CATEGORY")
  public String getCategoryId() {
    return categoryId;
  }

  public void setCategoryId(String categoryId) {
    this.categoryId = categoryId;
  }

  @Column(name = "NAME")
  public String getName() {
    return name;
  }

  public void setName(String name) {
    this.name = name;
  }

  @Column(name = "DESCN")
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
  public String getName() {
    return name;
  }

  public void setName(String name) {
    this.name = name;
  }

  @Column(name = "NEXTID")
  public int getNextId() {
    return nextId;
  }

  public void setNextId(int nextId) {
    this.nextId = nextId;
  }

}
```

FILE: getAccountByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getAccountByUsername {

  private static final String SQL = """
      SELECT
            SIGNON.USERNAME,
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
            BANNERDATA.BANNERNAME,
            CAST(NULL AS VARCHAR(50)) AS PASSWORD
      FROM {{schema}}.ACCOUNT
      INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
      INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
      INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
      WHERE ACCOUNT.USERID = ?
      """;

  public static Query getAccountByUsername(EntityManager em, String username) {
    return em.createNativeQuery(SQL, Account.class).setParameter(1, username);
  }

}
```

FILE: getAccountByUsername.sql | SqlQuery
```sql
SELECT
      SIGNON.USERNAME,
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
      BANNERDATA.BANNERNAME,
      CAST(NULL AS VARCHAR(50)) AS PASSWORD
FROM {{schema}}.ACCOUNT
INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = ?
```

FILE: getAccountByUsernameAndPassword.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getAccountByUsernameAndPassword {

  private static final String SQL = """
      SELECT
            SIGNON.USERNAME,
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
            BANNERDATA.BANNERNAME,
            CAST(NULL AS VARCHAR(50)) AS PASSWORD
      FROM {{schema}}.ACCOUNT
      INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
      INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
      INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
      WHERE ACCOUNT.USERID = ?
        AND SIGNON.PASSWORD = ?
      """;

  public static Query getAccountByUsernameAndPassword(EntityManager em, String username, String password) {
    return em.createNativeQuery(SQL, Account.class)
        .setParameter(1, username)
        .setParameter(2, password);
  }

}
```

FILE: getAccountByUsernameAndPassword.sql | SqlQuery
```sql
SELECT
      SIGNON.USERNAME,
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
      BANNERDATA.BANNERNAME,
      CAST(NULL AS VARCHAR(50)) AS PASSWORD
FROM {{schema}}.ACCOUNT
INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = ?
  AND SIGNON.PASSWORD = ?
```

FILE: getCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getCategory {

  private static final String JPQL = "SELECT c FROM Category c WHERE c.categoryId = :categoryId";

  public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
    return em.createQuery(JPQL, Category.class).setParameter("categoryId", categoryId);
  }

}
```

FILE: getCategory.jpql | JpqlQuery
```
SELECT c FROM Category c WHERE c.categoryId = :categoryId
```

FILE: getCategoryList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getCategoryList {

  private static final String JPQL = "SELECT c FROM Category c";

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
import jakarta.persistence.Query;

public class getItemListByProduct {

  private static final String SQL = """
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
            0 AS QTY
      FROM {{schema}}.ITEM I
      INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
      WHERE I.PRODUCTID = ?
      """;

  public static Query getItemListByProduct(EntityManager em, String productId) {
    return em.createNativeQuery(SQL, Item.class).setParameter(1, productId);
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
      0 AS QTY
FROM {{schema}}.ITEM I
INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
WHERE I.PRODUCTID = ?
```

FILE: getItem.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getItem {

  private static final String SQL = """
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
      WHERE I.ITEMID = ?
      """;

  public static Query getItem(EntityManager em, String itemId) {
    return em.createNativeQuery(SQL, Item.class).setParameter(1, itemId);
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
WHERE I.ITEMID = ?
```

FILE: getInventoryQuantity.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getInventoryQuantity {

  private static final String SQL = """
      SELECT QTY AS value
      FROM {{schema}}.INVENTORY
      WHERE ITEMID = ?
      """;

  public static Query getInventoryQuantity(EntityManager em, String itemId) {
    return em.createNativeQuery(SQL).setParameter(1, itemId);
  }

}
```

FILE: getInventoryQuantity.sql | SqlQuery
```sql
SELECT QTY AS value
FROM {{schema}}.INVENTORY
WHERE ITEMID = ?
```

FILE: getLineItemsByOrderId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getLineItemsByOrderId {

  private static final String JPQL = "SELECT l FROM LineItem l WHERE l.orderId = :orderId";

  public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
    return em.createQuery(JPQL, LineItem.class).setParameter("orderId", orderId);
  }

}
```

FILE: getLineItemsByOrderId.jpql | JpqlQuery
```
SELECT l FROM LineItem l WHERE l.orderId = :orderId
```

FILE: getOrder.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getOrder {

  private static final String SQL = """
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
      WHERE ORDERS.ORDERID = ?
      """;

  public static Query getOrder(EntityManager em, int orderId) {
    return em.createNativeQuery(SQL, Order.class).setParameter(1, orderId);
  }

}
```

FILE: getOrder.sql | SqlQuery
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
WHERE ORDERS.ORDERID = ?
```

FILE: getOrdersByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getOrdersByUsername {

  private static final String SQL = """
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
      WHERE ORDERS.USERID = ?
      ORDER BY ORDERS.ORDERDATE
      """;

  public static Query getOrdersByUsername(EntityManager em, String username) {
    return em.createNativeQuery(SQL, Order.class).setParameter(1, username);
  }

}
```

FILE: getOrdersByUsername.sql | SqlQuery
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
WHERE ORDERS.USERID = ?
ORDER BY ORDERS.ORDERDATE
```

FILE: getProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getProduct {

  private static final String JPQL = "SELECT p FROM Product p WHERE p.productId = :productId";

  public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
    return em.createQuery(JPQL, Product.class).setParameter("productId", productId);
  }

}
```

FILE: getProduct.jpql | JpqlQuery
```
SELECT p FROM Product p WHERE p.productId = :productId
```

FILE: getProductListByCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getProductListByCategory {

  private static final String JPQL = "SELECT p FROM Product p WHERE p.categoryId = :categoryId";

  public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
    return em.createQuery(JPQL, Product.class).setParameter("categoryId", categoryId);
  }

}
```

FILE: getProductListByCategory.jpql | JpqlQuery
```
SELECT p FROM Product p WHERE p.categoryId = :categoryId
```

FILE: searchProductList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class searchProductList {

  private static final String JPQL = "SELECT p FROM Product p WHERE LOWER(p.name) LIKE :keywords";

  public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
    return em.createQuery(JPQL, Product.class).setParameter("keywords", keywords);
  }

}
```

FILE: searchProductList.jpql | JpqlQuery
```
SELECT p FROM Product p WHERE LOWER(p.name) LIKE :keywords
```

FILE: getSequence.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getSequence {

  private static final String JPQL = "SELECT s FROM Sequence s WHERE s.name = :name";

  public static TypedQuery<Sequence> getSequence(EntityManager em, String name) {
    return em.createQuery(JPQL, Sequence.class).setParameter("name", name);
  }

}
```

FILE: getSequence.jpql | JpqlQuery
```
SELECT s FROM Sequence s WHERE s.name = :name
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Schema: every table is written as {{schema}}.TABLE in @Table, @SecondaryTable and in the native SQL text.",
    "Keys are assumed from the usual jPetStore schema: ACCOUNT.USERID, SIGNON.USERNAME, PROFILE.USERID, BANNERDATA.FAVCATEGORY, INVENTORY.ITEMID, ITEM.ITEMID, PRODUCT.PRODUCTID, CATEGORY.CATID, ORDERS.ORDERID, LINEITEM (ORDERID, LINENUM), SEQUENCE.NAME. The mapping does not depend on these keys except for the @Id choices.",
    "Property access is used everywhere (annotations on getters) so that the trimming setters of Category, Item and Product run when EclipseLink materializes rows, as MyBatis's setters do.",
    "Seven queries join several tables or need exact join semantics (Account x2, Item x2, Order x2 - ORDERSTATUS may hold several rows per order, and ORDER BY is required). They are native SQL via em.createNativeQuery(sql, Entity.class); the SQL is the MyBatis SQL with ? for #{...}, with column names instead of aliases where an alias is only a property name. Their methods therefore return jakarta.persistence.Query, not TypedQuery<TEntity>, which is a deviation from the requested form; EclipseLink offers no TypedQuery for native SQL.",
    "Seven queries are single-table JPQL (getCategory, getCategoryList, getProduct, getProductListByCategory, searchProductList, getLineItemsByOrderId, getSequence) and return TypedQuery<TEntity>.",
    "getInventoryQuantity is a native single-column select. JPA returns a single selected column unwrapped, so each row comes back as an Integer, not as an Object[] of one element as the brief states. I did not find a way to force Object[] without changing the select list.",
    "getAccountByUsername and getAccountByUsernameAndPassword: the MyBatis result has no password, so the SQL returns CAST(NULL AS VARCHAR(50)) AS PASSWORD to keep every mapped column present in the native result (a missing column could fail EclipseLink's mapping). The password is therefore null, as in MyBatis.",
    "Account: the @Id username is mapped to SIGNON.USERNAME (a secondary table) because the value returned must be the SIGNON value, not ACCOUNT.USERID (they compare equal only case-insensitively under the CI collation). Whether EclipseLink accepts an @Id in a secondary table is not verified.",
    "Account: BANNERDATA is joined on PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY, which is not a primary-key join. It is declared as a @SecondaryTable only so that its column has a declared table; its pkJoinColumns value is a placeholder that EclipseLink never uses to build SQL, because every Account read is native SQL. This is a known weak point.",
    "Item: quantity (QTY) is mapped to the secondary table INVENTORY (joined on ITEMID). getItemListByProduct does not join INVENTORY in MyBatis, so its native SQL selects 0 AS QTY, which is the MyBatis default of int quantity.",
    "Item.product is a @ManyToOne to Product via PRODUCTID; the native SQL selects I.PRODUCTID so EclipseLink can resolve it. The product fields are not in the brief's field lists for the item queries.",
    "LineItem uses @IdClass(LineItemId.class) because LINEITEM has a composite key (ORDERID, LINENUM); LineItemId is a separate plain class in the same file set. LineItem.item and total are @Transient as they are not mapped by MyBatis. The constructor LineItem(int, CartItem) was dropped because CartItem is not part of the input translation.",
    "Order: status comes from the secondary table ORDERSTATUS joined on ORDERID (a PK-side join); the native SQL returns one row per ORDERSTATUS row, as MyBatis does. lineItems is @Transient (MyBatis does not map it). initOrder and addLineItem(CartItem) were dropped because they depend on Account, Cart and CartItem, which are not translated; getFormattedOrderDate and addLineItem(LineItem) were kept.",
    "Order.orderDate is LocalDateTime, mapped to ORDERDATE as a basic type; EclipseLink is assumed to convert SQL Server datetime to LocalDateTime as MyBatis does.",
    "Queries without SQL in the input are not translated: insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, updateInventoryQuantity, insertLineItem, insertOrder, insertOrderStatus, updateSequence. getSequence was translated although the caller does not list it; its parameter is the name String instead of the Sequence object.",
    "Java query classes are named exactly like their query (for example the class getCategory in getCategory.java), so that the file name, the class name and the method name match and the JPQL/SQL file names match the query name. Native query classes carry their SQL as a Java text block; the same SQL is in the .sql file.",
    "Entity names are the class names (Order, LineItem, Sequence, ...) with no explicit name attribute; none of the JPQL queries uses the Order or Item entity names, so no JPQL keyword conflict arises.",
    "No persistence.xml, no configuration and no connection string were produced. The {{schema}} placeholder appears inside Java string literals and in the .sql files; it is replaced before compilation."
  ]
}
```