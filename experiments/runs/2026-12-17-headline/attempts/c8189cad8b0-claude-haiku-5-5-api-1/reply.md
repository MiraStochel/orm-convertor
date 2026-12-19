FILE: Account.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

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
@Table(name = "PROFILE", schema = "{{schema}}")
@SecondaryTables({
    @SecondaryTable(name = "ACCOUNT", schema = "{{schema}}",
        pkJoinColumns = @PrimaryKeyJoinColumn(name = "USERID", referencedColumnName = "USERID")),
    @SecondaryTable(name = "BANNERDATA", schema = "{{schema}}",
        pkJoinColumns = @PrimaryKeyJoinColumn(name = "FAVCATEGORY", referencedColumnName = "FAVCATEGORY"))
})
public class Account implements Serializable {

  private static final long serialVersionUID = 8751282105532159742L;

  @Id
  @Column(name = "USERID")
  private String username;
  @Transient
  private String password;
  @Column(name = "EMAIL", table = "ACCOUNT")
  private String email;
  @Column(name = "FIRSTNAME", table = "ACCOUNT")
  private String firstName;
  @Column(name = "LASTNAME", table = "ACCOUNT")
  private String lastName;
  @Column(name = "STATUS", table = "ACCOUNT")
  private String status;
  @Column(name = "ADDR1", table = "ACCOUNT")
  private String address1;
  @Column(name = "ADDR2", table = "ACCOUNT")
  private String address2;
  @Column(name = "CITY", table = "ACCOUNT")
  private String city;
  @Column(name = "STATE", table = "ACCOUNT")
  private String state;
  @Column(name = "ZIP", table = "ACCOUNT")
  private String zip;
  @Column(name = "COUNTRY", table = "ACCOUNT")
  private String country;
  @Column(name = "PHONE", table = "ACCOUNT")
  private String phone;
  @Column(name = "FAVCATEGORY")
  private String favouriteCategoryId;
  @Column(name = "LANGPREF")
  private String languagePreference;
  @Column(name = "MYLISTOPT")
  private boolean listOption;
  @Column(name = "BANNEROPT")
  private boolean bannerOption;
  @Column(name = "BANNERNAME", table = "BANNERDATA")
  private String bannerName;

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

  public void setListOption(boolean listOption) {
    this.listOption = listOption;
  }

  public boolean isBannerOption() {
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

FILE: Category.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "CATEGORY", schema = "{{schema}}")
public class Category implements Serializable {

  private static final long serialVersionUID = 3992469837058393712L;

  @Id
  @Column(name = "CATID")
  private String categoryId;
  @Column(name = "NAME")
  private String name;
  @Column(name = "DESCN")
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
package org.mybatis.jpetstore.domain;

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

  public String getItemId() {
    return itemId;
  }

  public void setItemId(String itemId) {
    this.itemId = itemId.trim();
  }

  public int getQuantity() {
    return quantity;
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
    return supplierId;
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
package org.mybatis.jpetstore.domain;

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
package org.mybatis.jpetstore.domain;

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

FILE: Order.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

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
@Table(name = "ORDERS", schema = "{{schema}}")
@SecondaryTable(name = "ORDERSTATUS", schema = "{{schema}}",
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

FILE: Product.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "PRODUCT", schema = "{{schema}}")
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
package org.mybatis.jpetstore.domain;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "SEQUENCE", schema = "{{schema}}")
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

FILE: getAccountByUsername.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getAccountByUsername {

  public static Query getAccountByUsername(EntityManager em, String username) {
    String sql = """
        SELECT PROFILE.USERID,
               ACCOUNT.EMAIL, ACCOUNT.FIRSTNAME, ACCOUNT.LASTNAME, ACCOUNT.STATUS,
               ACCOUNT.ADDR1, ACCOUNT.ADDR2, ACCOUNT.CITY, ACCOUNT.STATE, ACCOUNT.ZIP,
               ACCOUNT.COUNTRY, ACCOUNT.PHONE,
               PROFILE.LANGPREF, PROFILE.FAVCATEGORY, PROFILE.MYLISTOPT, PROFILE.BANNEROPT,
               BANNERDATA.BANNERNAME
        FROM {{schema}}.ACCOUNT ACCOUNT
        INNER JOIN {{schema}}.SIGNON SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
        INNER JOIN {{schema}}.PROFILE PROFILE ON PROFILE.USERID = ACCOUNT.USERID
        INNER JOIN {{schema}}.BANNERDATA BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
        WHERE ACCOUNT.USERID = ?1
        """;
    return em.createNativeQuery(sql, Account.class).setParameter(1, username);
  }

}
```

FILE: getAccountByUsernameAndPassword.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getAccountByUsernameAndPassword {

  public static Query getAccountByUsernameAndPassword(EntityManager em, String username, String password) {
    String sql = """
        SELECT PROFILE.USERID,
               ACCOUNT.EMAIL, ACCOUNT.FIRSTNAME, ACCOUNT.LASTNAME, ACCOUNT.STATUS,
               ACCOUNT.ADDR1, ACCOUNT.ADDR2, ACCOUNT.CITY, ACCOUNT.STATE, ACCOUNT.ZIP,
               ACCOUNT.COUNTRY, ACCOUNT.PHONE,
               PROFILE.LANGPREF, PROFILE.FAVCATEGORY, PROFILE.MYLISTOPT, PROFILE.BANNEROPT,
               BANNERDATA.BANNERNAME
        FROM {{schema}}.ACCOUNT ACCOUNT
        INNER JOIN {{schema}}.SIGNON SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
        INNER JOIN {{schema}}.PROFILE PROFILE ON PROFILE.USERID = ACCOUNT.USERID
        INNER JOIN {{schema}}.BANNERDATA BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
        WHERE ACCOUNT.USERID = ?1
          AND SIGNON.PASSWORD = ?2
        """;
    return em.createNativeQuery(sql, Account.class)
        .setParameter(1, username)
        .setParameter(2, password);
  }

}
```

FILE: getCategoryList.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getCategoryList {

  public static TypedQuery<Category> getCategoryList(EntityManager em) {
    String jpql = "SELECT c FROM Category c";
    return em.createQuery(jpql, Category.class);
  }

}
```

FILE: getCategory.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getCategory {

  public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
    String jpql = "SELECT c FROM Category c WHERE c.categoryId = :categoryId";
    return em.createQuery(jpql, Category.class).setParameter("categoryId", categoryId);
  }

}
```

FILE: getItemListByProduct.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getItemListByProduct {

  public static Query getItemListByProduct(EntityManager em, String productId) {
    String sql = """
        SELECT I.ITEMID, I.LISTPRICE, I.UNITCOST, I.SUPPLIER, I.PRODUCTID,
               I.STATUS, I.ATTR1, I.ATTR2, I.ATTR3, I.ATTR4, I.ATTR5,
               0 AS QTY
        FROM {{schema}}.ITEM I
        INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
        WHERE I.PRODUCTID = ?1
        """;
    return em.createNativeQuery(sql, Item.class).setParameter(1, productId);
  }

}
```

FILE: getItem.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getItem {

  public static Query getItem(EntityManager em, String itemId) {
    String sql = """
        SELECT I.ITEMID, I.LISTPRICE, I.UNITCOST, I.SUPPLIER, I.PRODUCTID,
               I.STATUS, I.ATTR1, I.ATTR2, I.ATTR3, I.ATTR4, I.ATTR5,
               V.QTY
        FROM {{schema}}.ITEM I
        INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID
        INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
        WHERE I.ITEMID = ?1
        """;
    return em.createNativeQuery(sql, Item.class).setParameter(1, itemId);
  }

}
```

FILE: getInventoryQuantity.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getInventoryQuantity {

  public static Query getInventoryQuantity(EntityManager em, String itemId) {
    String sql = """
        SELECT V.QTY
        FROM {{schema}}.INVENTORY V
        WHERE V.ITEMID = ?1
        """;
    return em.createNativeQuery(sql).setParameter(1, itemId);
  }

}
```

FILE: getLineItemsByOrderId.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getLineItemsByOrderId {

  public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
    String jpql = "SELECT l FROM LineItem l WHERE l.orderId = :orderId";
    return em.createQuery(jpql, LineItem.class).setParameter("orderId", orderId);
  }

}
```

FILE: getOrder.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getOrder {

  public static Query getOrder(EntityManager em, int orderId) {
    String sql = """
        SELECT O.BILLADDR1, O.BILLADDR2, O.BILLCITY, O.BILLCOUNTRY, O.BILLSTATE,
               O.BILLTOFIRSTNAME, O.BILLTOLASTNAME, O.BILLZIP,
               O.SHIPADDR1, O.SHIPADDR2, O.SHIPCITY, O.SHIPCOUNTRY, O.SHIPSTATE,
               O.SHIPTOFIRSTNAME, O.SHIPTOLASTNAME, O.SHIPZIP,
               O.CARDTYPE, O.COURIER, O.CREDITCARD, O.EXPRDATE, O.LOCALE,
               O.ORDERDATE, O.ORDERID, O.TOTALPRICE, O.USERID, S.STATUS
        FROM {{schema}}.ORDERS O
        INNER JOIN {{schema}}.ORDERSTATUS S ON O.ORDERID = S.ORDERID
        WHERE O.ORDERID = ?1
        """;
    return em.createNativeQuery(sql, Order.class).setParameter(1, orderId);
  }

}
```

FILE: getOrdersByUsername.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getOrdersByUsername {

  public static Query getOrdersByUsername(EntityManager em, String username) {
    String sql = """
        SELECT O.BILLADDR1, O.BILLADDR2, O.BILLCITY, O.BILLCOUNTRY, O.BILLSTATE,
               O.BILLTOFIRSTNAME, O.BILLTOLASTNAME, O.BILLZIP,
               O.SHIPADDR1, O.SHIPADDR2, O.SHIPCITY, O.SHIPCOUNTRY, O.SHIPSTATE,
               O.SHIPTOFIRSTNAME, O.SHIPTOLASTNAME, O.SHIPZIP,
               O.CARDTYPE, O.COURIER, O.CREDITCARD, O.EXPRDATE, O.LOCALE,
               O.ORDERDATE, O.ORDERID, O.TOTALPRICE, O.USERID, S.STATUS
        FROM {{schema}}.ORDERS O
        INNER JOIN {{schema}}.ORDERSTATUS S ON O.ORDERID = S.ORDERID
        WHERE O.USERID = ?1
        ORDER BY O.ORDERDATE
        """;
    return em.createNativeQuery(sql, Order.class).setParameter(1, username);
  }

}
```

FILE: getProductListByCategory.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getProductListByCategory {

  public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
    String jpql = "SELECT p FROM Product p WHERE p.categoryId = :categoryId";
    return em.createQuery(jpql, Product.class).setParameter("categoryId", categoryId);
  }

}
```

FILE: getProduct.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getProduct {

  public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
    String jpql = "SELECT p FROM Product p WHERE p.productId = :productId";
    return em.createQuery(jpql, Product.class).setParameter("productId", productId);
  }

}
```

FILE: searchProductList.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class searchProductList {

  public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
    String jpql = "SELECT p FROM Product p WHERE LOWER(p.name) LIKE :keywords";
    return em.createQuery(jpql, Product.class).setParameter("keywords", keywords);
  }

}
```

FILE: getSequence.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getSequence {

  public static TypedQuery<Sequence> getSequence(EntityManager em, String name) {
    String jpql = "SELECT s FROM Sequence s WHERE s.name = :name";
    return em.createQuery(jpql, Sequence.class).setParameter("name", name);
  }

}
```

FILE: getCategoryList.jpql | JpqlQuery
```text
SELECT c FROM Category c
```

FILE: getCategory.jpql | JpqlQuery
```text
SELECT c FROM Category c WHERE c.categoryId = :categoryId
```

FILE: getLineItemsByOrderId.jpql | JpqlQuery
```text
SELECT l FROM LineItem l WHERE l.orderId = :orderId
```

FILE: getProductListByCategory.jpql | JpqlQuery
```text
SELECT p FROM Product p WHERE p.categoryId = :categoryId
```

FILE: getProduct.jpql | JpqlQuery
```text
SELECT p FROM Product p WHERE p.productId = :productId
```

FILE: searchProductList.jpql | JpqlQuery
```text
SELECT p FROM Product p WHERE LOWER(p.name) LIKE :keywords
```

FILE: getSequence.jpql | JpqlQuery
```text
SELECT s FROM Sequence s WHERE s.name = :name
```

FILE: getAccountByUsername.sql | SqlQuery
```sql
SELECT PROFILE.USERID,
       ACCOUNT.EMAIL, ACCOUNT.FIRSTNAME, ACCOUNT.LASTNAME, ACCOUNT.STATUS,
       ACCOUNT.ADDR1, ACCOUNT.ADDR2, ACCOUNT.CITY, ACCOUNT.STATE, ACCOUNT.ZIP,
       ACCOUNT.COUNTRY, ACCOUNT.PHONE,
       PROFILE.LANGPREF, PROFILE.FAVCATEGORY, PROFILE.MYLISTOPT, PROFILE.BANNEROPT,
       BANNERDATA.BANNERNAME
FROM {{schema}}.ACCOUNT ACCOUNT
INNER JOIN {{schema}}.SIGNON SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = ?1
```

FILE: getAccountByUsernameAndPassword.sql | SqlQuery
```sql
SELECT PROFILE.USERID,
       ACCOUNT.EMAIL, ACCOUNT.FIRSTNAME, ACCOUNT.LASTNAME, ACCOUNT.STATUS,
       ACCOUNT.ADDR1, ACCOUNT.ADDR2, ACCOUNT.CITY, ACCOUNT.STATE, ACCOUNT.ZIP,
       ACCOUNT.COUNTRY, ACCOUNT.PHONE,
       PROFILE.LANGPREF, PROFILE.FAVCATEGORY, PROFILE.MYLISTOPT, PROFILE.BANNEROPT,
       BANNERDATA.BANNERNAME
FROM {{schema}}.ACCOUNT ACCOUNT
INNER JOIN {{schema}}.SIGNON SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = ?1
  AND SIGNON.PASSWORD = ?2
```

FILE: getItemListByProduct.sql | SqlQuery
```sql
SELECT I.ITEMID, I.LISTPRICE, I.UNITCOST, I.SUPPLIER, I.PRODUCTID,
       I.STATUS, I.ATTR1, I.ATTR2, I.ATTR3, I.ATTR4, I.ATTR5,
       0 AS QTY
FROM {{schema}}.ITEM I
INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
WHERE I.PRODUCTID = ?1
```

FILE: getItem.sql | SqlQuery
```sql
SELECT I.ITEMID, I.LISTPRICE, I.UNITCOST, I.SUPPLIER, I.PRODUCTID,
       I.STATUS, I.ATTR1, I.ATTR2, I.ATTR3, I.ATTR4, I.ATTR5,
       V.QTY
FROM {{schema}}.ITEM I
INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID
INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
WHERE I.ITEMID = ?1
```

FILE: getInventoryQuantity.sql | SqlQuery
```sql
SELECT V.QTY
FROM {{schema}}.INVENTORY V
WHERE V.ITEMID = ?1
```

FILE: getOrder.sql | SqlQuery
```sql
SELECT O.BILLADDR1, O.BILLADDR2, O.BILLCITY, O.BILLCOUNTRY, O.BILLSTATE,
       O.BILLTOFIRSTNAME, O.BILLTOLASTNAME, O.BILLZIP,
       O.SHIPADDR1, O.SHIPADDR2, O.SHIPCITY, O.SHIPCOUNTRY, O.SHIPSTATE,
       O.SHIPTOFIRSTNAME, O.SHIPTOLASTNAME, O.SHIPZIP,
       O.CARDTYPE, O.COURIER, O.CREDITCARD, O.EXPRDATE, O.LOCALE,
       O.ORDERDATE, O.ORDERID, O.TOTALPRICE, O.USERID, S.STATUS
FROM {{schema}}.ORDERS O
INNER JOIN {{schema}}.ORDERSTATUS S ON O.ORDERID = S.ORDERID
WHERE O.ORDERID = ?1
```

FILE: getOrdersByUsername.sql | SqlQuery
```sql
SELECT O.BILLADDR1, O.BILLADDR2, O.BILLCITY, O.BILLCOUNTRY, O.BILLSTATE,
       O.BILLTOFIRSTNAME, O.BILLTOLASTNAME, O.BILLZIP,
       O.SHIPADDR1, O.SHIPADDR2, O.SHIPCITY, O.SHIPCOUNTRY, O.SHIPSTATE,
       O.SHIPTOFIRSTNAME, O.SHIPTOLASTNAME, O.SHIPZIP,
       O.CARDTYPE, O.COURIER, O.CREDITCARD, O.EXPRDATE, O.LOCALE,
       O.ORDERDATE, O.ORDERID, O.TOTALPRICE, O.USERID, S.STATUS
FROM {{schema}}.ORDERS O
INNER JOIN {{schema}}.ORDERSTATUS S ON O.ORDERID = S.ORDERID
WHERE O.USERID = ?1
ORDER BY O.ORDERDATE
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All classes are in package org.mybatis.jpetstore.domain, the namespace of the input domain classes; mapper namespaces were not used.",
    "Every table in @Table, @SecondaryTable and in native SQL is written as {{schema}}.TABLE; JPQL names no tables.",
    "Account is mapped on PROFILE as primary table, because a secondary table can only be joined through the primary table's columns and BANNERDATA joins on PROFILE.FAVCATEGORY; ACCOUNT and BANNERDATA are secondary tables joined by pkJoinColumns. SIGNON contributes only USERNAME and PASSWORD, which the source query uses in joins and filters, so it is not mapped as a table of the entity.",
    "The two Account queries, the item and order queries that join several tables, and getInventoryQuantity are native SQL with the source's INNER JOINs and conditions, so that they return the same rows; they are returned as Query and each has a SqlQuery file instead of a JpqlQuery file. The other seven queries are JPQL returned as TypedQuery.",
    "Native queries use positional parameters ?1, ?2 in the order of the source parameters; JPQL uses named parameters with the source parameter names.",
    "The write statements (updateAccount, insertAccount, insertProfile, insertSignon, updateProfile, updateSignon, updateInventoryQuantity, insertLineItem, insertOrder, insertOrderStatus, updateSequence) are not translated, because the input XML leaves them out; the mapper interfaces are therefore represented only by their query methods.",
    "The mapper query methods are translated to one class per query, named after the method (lowercase file and class name, e.g. getCategory.java), so the JPQL and SQL files are named after the method as the form requires.",
    "getSequence takes the String parameter name, which is the parameter of its SQL, instead of the Sequence object the mapper interface declares.",
    "Cart and CartItem are not part of the input, so Order.initOrder, Order.addLineItem(CartItem) and the LineItem constructor taking CartItem are omitted, as they cannot compile without those classes; Account is used only by initOrder and is therefore not referenced elsewhere.",
    "Javadoc and licence headers are omitted from the translated files.",
    "Item.product is a ManyToOne relation on PRODUCTID, replacing the dotted nested-result aliases of the source; Item.quantity is mapped to INVENTORY.QTY through a secondary table.",
    "getItemListByProduct does not join INVENTORY in the source, and MyBatis leaves quantity at 0; the translation selects 0 AS QTY so that quantity stays 0.",
    "Order.lineItems, LineItem.item and LineItem.total are transient, because the source queries never fill them; Account.password is transient, because no source query selects it.",
    "Order is mapped with entity name OrderEntity, since ORDER is a reserved word in JPQL; the class keeps its name Order. The ORDERSTATUS join is kept as an inner join on ORDERID, so duplicate status rows would give duplicate rows as in the source; this assumes one status row per order.",
    "LineItem uses LineItemId as its IdClass for the composite key (ORDERID, LINENUM).",
    "The MyBatis second-level cache (cache element) is not translated; no EclipseLink cache configuration is given, as no configuration is allowed.",
    "Column types are assumed compatible with the mapped Java types: the option columns of PROFILE map to boolean, quantities and prices to int and BigDecimal, ORDERDATE to LocalDateTime.",
    "Native queries returning entities with secondary-table fields are assumed to be mapped by EclipseLink through column names of the result set; this has not been run or verified.",
    "The code was not compiled or run."
  ]
}
```