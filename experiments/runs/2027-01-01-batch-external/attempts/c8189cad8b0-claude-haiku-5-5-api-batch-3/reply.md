FILE: Account.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.PrimaryKeyJoinColumn;
import jakarta.persistence.SecondaryTable;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

@Entity
@Table(name = "ACCOUNT", schema = "{{schema}}")
@SecondaryTable(name = "PROFILE", schema = "{{schema}}",
    pkJoinColumns = @PrimaryKeyJoinColumn(name = "USERID", referencedColumnName = "USERID"))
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

  @Id
  @Column(name = "USERID")
  public String getUsername() {
    return username;
  }

  public void setUsername(String username) {
    this.username = username;
  }

  @Transient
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

  @Column(name = "BANNERNAME")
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

  private String categoryId;
  private String name;
  private String description;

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

}
```

FILE: Item.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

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

  @ManyToOne(fetch = FetchType.EAGER)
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

  @Transient
  public Item getItem() {
    return item;
  }

  public void setItem(Item item) {
    this.item = item;
    calculateTotal();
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
package org.mybatis.jpetstore.domain;

import java.io.Serializable;
import java.util.Objects;

public class LineItemId implements Serializable {

  private static final long serialVersionUID = 1L;

  private int orderId;
  private int lineNumber;

  public LineItemId() {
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

  private String productId;
  private String categoryId;
  private String name;
  private String description;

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

FILE: GetAccountByUsername.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAccountByUsername {

  private static final String sql = """
      SELECT
        SIGNON.USERNAME AS USERID,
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
        BANNERDATA.BANNERNAME
      FROM {{schema}}.ACCOUNT
      INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
      INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
      INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
      WHERE ACCOUNT.USERID = ?
      """;

  public static Query getAccountByUsername(EntityManager em, String username) {
    Query query = em.createNativeQuery(sql, Account.class);
    query.setParameter(1, username);
    return query;
  }

}
```

FILE: GetAccountByUsername.sql | SqlQuery
```sql
SELECT
  SIGNON.USERNAME AS USERID,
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
  BANNERDATA.BANNERNAME
FROM {{schema}}.ACCOUNT
INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = ?
```

FILE: GetAccountByUsernameAndPassword.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAccountByUsernameAndPassword {

  private static final String sql = """
      SELECT
        SIGNON.USERNAME AS USERID,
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
        BANNERDATA.BANNERNAME
      FROM {{schema}}.ACCOUNT
      INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
      INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
      INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
      WHERE ACCOUNT.USERID = ?
        AND SIGNON.PASSWORD = ?
      """;

  public static Query getAccountByUsernameAndPassword(EntityManager em, String username, String password) {
    Query query = em.createNativeQuery(sql, Account.class);
    query.setParameter(1, username);
    query.setParameter(2, password);
    return query;
  }

}
```

FILE: GetAccountByUsernameAndPassword.sql | SqlQuery
```sql
SELECT
  SIGNON.USERNAME AS USERID,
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
  BANNERDATA.BANNERNAME
FROM {{schema}}.ACCOUNT
INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = ?
  AND SIGNON.PASSWORD = ?
```

FILE: GetCategory.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategory {

  private static final String jpql = "SELECT c FROM Category c WHERE c.categoryId = :categoryId";

  public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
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
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategoryList {

  private static final String jpql = "SELECT c FROM Category c";

  public static TypedQuery<Category> getCategoryList(EntityManager em) {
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
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetItemListByProduct {

  private static final String sql = """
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
        CAST(0 AS INT) AS QTY
      FROM {{schema}}.ITEM I
      INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
      WHERE I.PRODUCTID = ?
      """;

  public static Query getItemListByProduct(EntityManager em, String productId) {
    Query query = em.createNativeQuery(sql, Item.class);
    query.setParameter(1, productId);
    return query;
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
  I.PRODUCTID,
  I.STATUS,
  I.ATTR1,
  I.ATTR2,
  I.ATTR3,
  I.ATTR4,
  I.ATTR5,
  CAST(0 AS INT) AS QTY
FROM {{schema}}.ITEM I
INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
WHERE I.PRODUCTID = ?
```

FILE: GetItem.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetItem {

  private static final String sql = """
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
    Query query = em.createNativeQuery(sql, Item.class);
    query.setParameter(1, itemId);
    return query;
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

FILE: GetInventoryQuantity.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetInventoryQuantity {

  private static final String sql = """
      SELECT QTY AS value
      FROM {{schema}}.INVENTORY
      WHERE ITEMID = ?
      """;

  public static Query getInventoryQuantity(EntityManager em, String itemId) {
    Query query = em.createNativeQuery(sql);
    query.setParameter(1, itemId);
    return query;
  }

}
```

FILE: GetInventoryQuantity.sql | SqlQuery
```sql
SELECT QTY AS value
FROM {{schema}}.INVENTORY
WHERE ITEMID = ?
```

FILE: GetLineItemsByOrderId.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetLineItemsByOrderId {

  private static final String jpql = "SELECT l FROM LineItem l WHERE l.orderId = :orderId";

  public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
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
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetOrder {

  private static final String sql = """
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
    Query query = em.createNativeQuery(sql, Order.class);
    query.setParameter(1, orderId);
    return query;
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
WHERE ORDERS.ORDERID = ?
```

FILE: GetOrdersByUsername.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetOrdersByUsername {

  private static final String sql = """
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
      ORDER BY ORDERDATE
      """;

  public static Query getOrdersByUsername(EntityManager em, String username) {
    Query query = em.createNativeQuery(sql, Order.class);
    query.setParameter(1, username);
    return query;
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
WHERE ORDERS.USERID = ?
ORDER BY ORDERDATE
```

FILE: GetProduct.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProduct {

  private static final String jpql = "SELECT p FROM Product p WHERE p.productId = :productId";

  public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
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
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProductListByCategory {

  private static final String jpql = "SELECT p FROM Product p WHERE p.categoryId = :categoryId";

  public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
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
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class SearchProductList {

  private static final String jpql = "SELECT p FROM Product p WHERE LOWER(p.name) LIKE :keywords";

  public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
    return em.createQuery(jpql, Product.class).setParameter("keywords", keywords);
  }

}
```

FILE: SearchProductList.jpql | JpqlQuery
```text
SELECT p FROM Product p WHERE LOWER(p.name) LIKE :keywords
```

FILE: GetSequence.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetSequence {

  private static final String jpql = "SELECT s FROM Sequence s WHERE s.name = :name";

  public static TypedQuery<Sequence> getSequence(EntityManager em, Sequence sequence) {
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
  "model": "Claude, made by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: the input namespace org.mybatis.jpetstore.domain is used for all entity and query classes instead of the example name Shop, because the rule says to use the namespace of the input where it has one.",
    "Entities use property access (annotations on getters) so that the input setters run on load: Category.setCategoryId, Item.setItemId and Product.setProductId trim as in the source.",
    "Native SQL is used for every query that joins tables (getAccountByUsername, getAccountByUsernameAndPassword, getItemListByProduct, getItem, getInventoryQuantity, getOrder, getOrdersByUsername), so the rows are those of the original SQL. Single-table queries are JPQL. getSequence is translated although it is not in the caller's list.",
    "Native queries that return entities are returned as jakarta.persistence.Query, not TypedQuery<TEntity>, because EntityManager.createNativeQuery(sql, Class) does not return a TypedQuery. This is a deviation from the requested signature.",
    "Positional parameters (?) are used in native SQL and bound with setParameter(1, ...), setParameter(2, ...), since JPA native queries take positional parameters.",
    "getInventoryQuantity is a single-column projection. JPA returns one scalar per row, not an Object[]. The caller must read a scalar (or wrap it) for that query.",
    "Column types assumed: MYLISTOPT and BANNEROPT are BIT and not null, so they map to boolean; the other columns have the types the entity fields imply (varchar, decimal, int, datetime for ORDERDATE mapped to LocalDateTime).",
    "Primary keys assumed: ACCOUNT.USERID, CATEGORY.CATID, PRODUCT.PRODUCTID, ITEM.ITEMID, INVENTORY.ITEMID, ORDERS.ORDERID, LINEITEM (ORDERID, LINENUM), SEQUENCE.NAME. ORDERSTATUS.ORDERID is not unique per order (the join can return several rows, as the SQL does), and it is declared as a secondary table only.",
    "Account.username is mapped to ACCOUNT.USERID, and the native SQL selects SIGNON.USERNAME AS USERID, so the returned username is the value of SIGNON as in the source.",
    "Account.password is @Transient: the source queries do not select SIGNON.PASSWORD, so MyBatis leaves password null, and the transient mapping gives the same null.",
    "SIGNON is not declared as a secondary table, since no mapped field is on it once password is transient.",
    "Account.bannerName (BANNERDATA.BANNERNAME) is mapped as a column without a secondary table, because BANNERDATA is joined on FAVCATEGORY, which is not the primary key of ACCOUNT and cannot be a pk-join. This mapping is only valid for the native query; JPQL or find on Account would use the wrong table for that column.",
    "PROFILE is a secondary table of Account joined by USERID. Fields on it (LANGPREF, FAVCATEGORY, MYLISTOPT, BANNEROPT) carry table = PROFILE.",
    "Item.quantity is mapped to INVENTORY.QTY through a secondary table. getItemListByProduct does not select the inventory in the source, so its native SQL selects CAST(0 AS INT) AS QTY, which reproduces MyBatis's default quantity of 0 for that query without changing its rows.",
    "Item.product is a ManyToOne (EAGER) to Product via PRODUCTID, which reproduces the nested product that MyBatis fills in.",
    "LineItem.item and LineItem.total are @Transient because the source query does not populate them (item stays null, total stays null). LineItem uses @IdClass(LineItemId) with ORDERID and LINENUM as the key.",
    "Order.lineItems is @Transient: the source queries do not populate it, so it stays an empty list. Order.status is mapped to ORDERSTATUS.STATUS through a secondary table.",
    "Order is not used in JPQL, so the default entity name Order (a JPQL reserved word) is not a problem for these queries.",
    "Business methods that are not persistence mappings were removed from the entities: Order.initOrder, Order.addLineItem, Order.getFormattedOrderDate, LineItem(int, CartItem), toString methods. They depend on Cart, CartItem, which are not in the input. The persistence unit is not affected.",
    "Insert and update methods in the mapper interfaces (insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, insertOrder, insertOrderStatus, insertLineItem, updateInventoryQuantity, updateSequence) have no SQL in the input XML and are not translated.",
    "Query results of native queries are read by column name. The mapped column names are the labels of the selected columns (for example USERID, QTY, ORDERDATE), so the SELECT lists match the mappings exactly.",
    "All SQL and all table annotations use the schema placeholder {{schema}}."
  ]
}
```