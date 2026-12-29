FILE: Account.java | JavaEntity
```java
// Derived from work Copyright 2010-2026 the original author or authors, licensed under the Apache License, Version 2.0.
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.io.Serializable;

/**
 * The account. The transient properties are stored in SIGNON, PROFILE and BANNERDATA and are filled by the queries.
 */
@Entity
@Table(name = "ACCOUNT", schema = "{{schema}}")
public class Account implements Serializable {

  private static final long serialVersionUID = 8751282105532159742L;

  @Id
  @Column(name = "USERID")
  private String username;

  @Transient
  private String password;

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

  @Transient
  private String favouriteCategoryId;

  @Transient
  private String languagePreference;

  @Transient
  private boolean listOption;

  @Transient
  private boolean bannerOption;

  @Transient
  private String bannerName;

  public Account() {
  }

  /** Used by the constructor expressions of the account queries. */
  public Account(String username, String email, String firstName, String lastName, String status, String address1,
      String address2, String city, String state, String zip, String country, String phone, String languagePreference,
      String favouriteCategoryId, Boolean listOption, Boolean bannerOption, String bannerName) {
    this.username = username;
    this.email = email;
    this.firstName = firstName;
    this.lastName = lastName;
    this.status = status;
    this.address1 = address1;
    this.address2 = address2;
    this.city = city;
    this.state = state;
    this.zip = zip;
    this.country = country;
    this.phone = phone;
    this.languagePreference = languagePreference;
    this.favouriteCategoryId = favouriteCategoryId;
    this.listOption = listOption != null && listOption;
    this.bannerOption = bannerOption != null && bannerOption;
    this.bannerName = bannerName;
  }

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

FILE: Signon.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

@Entity
@Table(name = "SIGNON", schema = "{{schema}}")
public class Signon implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "USERNAME")
  private String username;

  @Column(name = "PASSWORD")
  private String password;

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

}
```

FILE: Profile.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

@Entity
@Table(name = "PROFILE", schema = "{{schema}}")
public class Profile implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "USERID")
  private String userId;

  @Column(name = "LANGPREF")
  private String languagePreference;

  @Column(name = "FAVCATEGORY")
  private String favouriteCategoryId;

  @Column(name = "MYLISTOPT")
  private Boolean listOption;

  @Column(name = "BANNEROPT")
  private Boolean bannerOption;

  public String getUserId() {
    return userId;
  }

  public void setUserId(String userId) {
    this.userId = userId;
  }

  public String getLanguagePreference() {
    return languagePreference;
  }

  public void setLanguagePreference(String languagePreference) {
    this.languagePreference = languagePreference;
  }

  public String getFavouriteCategoryId() {
    return favouriteCategoryId;
  }

  public void setFavouriteCategoryId(String favouriteCategoryId) {
    this.favouriteCategoryId = favouriteCategoryId;
  }

  public Boolean getListOption() {
    return listOption;
  }

  public void setListOption(Boolean listOption) {
    this.listOption = listOption;
  }

  public Boolean getBannerOption() {
    return bannerOption;
  }

  public void setBannerOption(Boolean bannerOption) {
    this.bannerOption = bannerOption;
  }

}
```

FILE: BannerData.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

@Entity
@Table(name = "BANNERDATA", schema = "{{schema}}")
public class BannerData implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "FAVCATEGORY")
  private String favouriteCategoryId;

  @Column(name = "BANNERNAME")
  private String bannerName;

  public String getFavouriteCategoryId() {
    return favouriteCategoryId;
  }

  public void setFavouriteCategoryId(String favouriteCategoryId) {
    this.favouriteCategoryId = favouriteCategoryId;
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
// Derived from work Copyright 2010-2026 the original author or authors, licensed under the Apache License, Version 2.0.
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * The category. Mapped by property access, so that the trimming setter runs when a row is loaded.
 */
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
    this.categoryId = categoryId == null ? null : categoryId.trim();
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

FILE: Product.java | JavaEntity
```java
// Derived from work Copyright 2010-2026 the original author or authors, licensed under the Apache License, Version 2.0.
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * The product. Mapped by property access, so that the trimming setter runs when a row is loaded.
 */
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
    this.productId = productId == null ? null : productId.trim();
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

FILE: Item.java | JavaEntity
```java
// Derived from work Copyright 2010-2026 the original author or authors, licensed under the Apache License, Version 2.0.
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.io.Serializable;
import java.math.BigDecimal;

/**
 * The item. Mapped by property access, so that the setters run when a row is loaded. The quantity is stored in
 * INVENTORY and is filled by the query getItem.
 */
@Entity
@Table(name = "ITEM", schema = "{{schema}}")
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

  /** Used by the constructor expression of the query getItem. */
  public Item(String itemId, BigDecimal listPrice, BigDecimal unitCost, Integer supplierId, Product product,
      String status, String attribute1, String attribute2, String attribute3, String attribute4, String attribute5,
      Integer quantity) {
    this.itemId = itemId == null ? null : itemId.trim();
    this.listPrice = listPrice;
    this.unitCost = unitCost;
    this.supplierId = supplierId == null ? 0 : supplierId;
    this.product = product;
    this.status = status;
    this.attribute1 = attribute1;
    this.attribute2 = attribute2;
    this.attribute3 = attribute3;
    this.attribute4 = attribute4;
    this.attribute5 = attribute5;
    this.quantity = quantity == null ? 0 : quantity;
  }

  @Id
  @Column(name = "ITEMID")
  public String getItemId() {
    return itemId;
  }

  public void setItemId(String itemId) {
    this.itemId = itemId == null ? null : itemId.trim();
  }

  @Transient
  public int getQuantity() {
    return quantity;
  }

  public void setQuantity(int quantity) {
    this.quantity = quantity;
  }

  @ManyToOne(fetch = FetchType.LAZY)
  @JoinColumn(name = "PRODUCTID")
  public Product getProduct() {
    return product;
  }

  public void setProduct(Product product) {
    this.product = product;
  }

  @Column(name = "SUPPLIER")
  public Integer getSupplierId() {
    return supplierId;
  }

  public void setSupplierId(Integer supplierId) {
    this.supplierId = supplierId == null ? 0 : supplierId;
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

FILE: Inventory.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

@Entity
@Table(name = "INVENTORY", schema = "{{schema}}")
public class Inventory implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "ITEMID")
  private String itemId;

  @Column(name = "QTY")
  private Integer quantity;

  public String getItemId() {
    return itemId;
  }

  public void setItemId(String itemId) {
    this.itemId = itemId;
  }

  public Integer getQuantity() {
    return quantity;
  }

  public void setQuantity(Integer quantity) {
    this.quantity = quantity;
  }

}
```

FILE: LineItemId.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;
import java.util.Objects;

/**
 * The key class of LineItem.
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
  public boolean equals(Object other) {
    return this == other || other instanceof LineItemId that && orderId == that.orderId
        && lineNumber == that.lineNumber;
  }

  @Override
  public int hashCode() {
    return Objects.hash(orderId, lineNumber);
  }

}
```

FILE: LineItem.java | JavaEntity
```java
// Derived from work Copyright 2010-2026 the original author or authors, licensed under the Apache License, Version 2.0.
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Optional;

/**
 * The line item. Mapped by property access, so that the setters run when a row is loaded.
 */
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

  @Column(name = "QUANTITY")
  public Integer getQuantity() {
    return quantity;
  }

  public void setQuantity(Integer quantity) {
    this.quantity = quantity == null ? 0 : quantity;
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
// Derived from work Copyright 2010-2026 the original author or authors, licensed under the Apache License, Version 2.0.
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;

/**
 * The order. The status is stored in ORDERSTATUS and is filled by the queries.
 */
@Entity
@Table(name = "ORDERS", schema = "{{schema}}")
public class Order implements Serializable {

  private static final long serialVersionUID = 6321792448424424931L;

  private static final DateTimeFormatter ORDER_DATE_FORMATTER = DateTimeFormatter.ofPattern("yyyy/MM/dd HH:mm:ss");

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

  @Transient
  private String status;

  @Transient
  private List<LineItem> lineItems = new ArrayList<>();

  public Order() {
  }

  /** Used by the constructor expressions of the order queries. */
  public Order(String billAddress1, String billAddress2, String billCity, String billCountry, String billState,
      String billToFirstName, String billToLastName, String billZip, String shipAddress1, String shipAddress2,
      String shipCity, String shipCountry, String shipState, String shipToFirstName, String shipToLastName,
      String shipZip, String cardType, String courier, String creditCard, String expiryDate, String locale,
      LocalDateTime orderDate, Integer orderId, BigDecimal totalPrice, String username, String status) {
    this.billAddress1 = billAddress1;
    this.billAddress2 = billAddress2;
    this.billCity = billCity;
    this.billCountry = billCountry;
    this.billState = billState;
    this.billToFirstName = billToFirstName;
    this.billToLastName = billToLastName;
    this.billZip = billZip;
    this.shipAddress1 = shipAddress1;
    this.shipAddress2 = shipAddress2;
    this.shipCity = shipCity;
    this.shipCountry = shipCountry;
    this.shipState = shipState;
    this.shipToFirstName = shipToFirstName;
    this.shipToLastName = shipToLastName;
    this.shipZip = shipZip;
    this.cardType = cardType;
    this.courier = courier;
    this.creditCard = creditCard;
    this.expiryDate = expiryDate;
    this.locale = locale;
    this.orderDate = orderDate;
    this.orderId = orderId == null ? 0 : orderId;
    this.totalPrice = totalPrice;
    this.username = username;
    this.status = status;
  }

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

  public void setShipToFirstName(String shipToFirstName) {
    this.shipToFirstName = shipToFirstName;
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

FILE: OrderStatusId.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;
import java.util.Objects;

/**
 * The key class of OrderStatus.
 */
public class OrderStatusId implements Serializable {

  private static final long serialVersionUID = 1L;

  private int orderId;
  private String status;

  public OrderStatusId() {
  }

  public OrderStatusId(int orderId, String status) {
    this.orderId = orderId;
    this.status = status;
  }

  public int getOrderId() {
    return orderId;
  }

  public void setOrderId(int orderId) {
    this.orderId = orderId;
  }

  public String getStatus() {
    return status;
  }

  public void setStatus(String status) {
    this.status = status;
  }

  @Override
  public boolean equals(Object other) {
    return this == other || other instanceof OrderStatusId that && orderId == that.orderId
        && Objects.equals(status, that.status);
  }

  @Override
  public int hashCode() {
    return Objects.hash(orderId, status);
  }

}
```

FILE: OrderStatus.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * A status of an order; an order can have more than one.
 */
@Entity
@Table(name = "ORDERSTATUS", schema = "{{schema}}")
@IdClass(OrderStatusId.class)
public class OrderStatus implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "ORDERID")
  private int orderId;

  @Id
  @Column(name = "STATUS")
  private String status;

  public int getOrderId() {
    return orderId;
  }

  public void setOrderId(int orderId) {
    this.orderId = orderId;
  }

  public String getStatus() {
    return status;
  }

  public void setStatus(String status) {
    this.status = status;
  }

}
```

FILE: Sequence.java | JavaEntity
```java
// Derived from work Copyright 2010-2026 the original author or authors, licensed under the Apache License, Version 2.0.
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * The sequence. Mapped by property access, so that the setters run when a row is loaded.
 */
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
  public Integer getNextId() {
    return nextId;
  }

  public void setNextId(Integer nextId) {
    this.nextId = nextId == null ? 0 : nextId;
  }

}
```

FILE: GetAccountByUsername.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsername {

  private static final String JPQL = """
      select new org.mybatis.jpetstore.domain.Account(
        s.username, a.email, a.firstName, a.lastName, a.status,
        a.address1, a.address2, a.city, a.state, a.zip, a.country, a.phone,
        p.languagePreference, p.favouriteCategoryId, p.listOption, p.bannerOption,
        b.bannerName)
      from Account a
      join Signon s on s.username = a.username
      join Profile p on p.userId = a.username
      join BannerData b on p.favouriteCategoryId = b.favouriteCategoryId
      where a.username = :username
      """;

  public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
    return em.createQuery(JPQL, Account.class)
        .setParameter("username", username);
  }

}
```

FILE: GetAccountByUsername.jpql | JpqlQuery
```jpql
select new org.mybatis.jpetstore.domain.Account(
  s.username, a.email, a.firstName, a.lastName, a.status,
  a.address1, a.address2, a.city, a.state, a.zip, a.country, a.phone,
  p.languagePreference, p.favouriteCategoryId, p.listOption, p.bannerOption,
  b.bannerName)
from Account a
join Signon s on s.username = a.username
join Profile p on p.userId = a.username
join BannerData b on p.favouriteCategoryId = b.favouriteCategoryId
where a.username = :username
```

FILE: GetAccountByUsernameAndPassword.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsernameAndPassword {

  private static final String JPQL = """
      select new org.mybatis.jpetstore.domain.Account(
        s.username, a.email, a.firstName, a.lastName, a.status,
        a.address1, a.address2, a.city, a.state, a.zip, a.country, a.phone,
        p.languagePreference, p.favouriteCategoryId, p.listOption, p.bannerOption,
        b.bannerName)
      from Account a
      join Signon s on s.username = a.username
      join Profile p on p.userId = a.username
      join BannerData b on p.favouriteCategoryId = b.favouriteCategoryId
      where a.username = :username
        and s.password = :password
      """;

  public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username,
      String password) {
    return em.createQuery(JPQL, Account.class)
        .setParameter("username", username)
        .setParameter("password", password);
  }

}
```

FILE: GetAccountByUsernameAndPassword.jpql | JpqlQuery
```jpql
select new org.mybatis.jpetstore.domain.Account(
  s.username, a.email, a.firstName, a.lastName, a.status,
  a.address1, a.address2, a.city, a.state, a.zip, a.country, a.phone,
  p.languagePreference, p.favouriteCategoryId, p.listOption, p.bannerOption,
  b.bannerName)
from Account a
join Signon s on s.username = a.username
join Profile p on p.userId = a.username
join BannerData b on p.favouriteCategoryId = b.favouriteCategoryId
where a.username = :username
  and s.password = :password
```

FILE: GetCategory.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategory {

  private static final String JPQL = """
      select c
      from Category c
      where c.categoryId = :categoryId
      """;

  public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
    return em.createQuery(JPQL, Category.class)
        .setParameter("categoryId", categoryId);
  }

}
```

FILE: GetCategory.jpql | JpqlQuery
```jpql
select c
from Category c
where c.categoryId = :categoryId
```

FILE: GetCategoryList.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategoryList {

  private static final String JPQL = """
      select c
      from Category c
      """;

  public static TypedQuery<Category> getCategoryList(EntityManager em) {
    return em.createQuery(JPQL, Category.class);
  }

}
```

FILE: GetCategoryList.jpql | JpqlQuery
```jpql
select c
from Category c
```

FILE: GetItemListByProduct.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItemListByProduct {

  private static final String JPQL = """
      select i
      from Item i
      join fetch i.product
      where i.product.productId = :productId
      """;

  public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
    return em.createQuery(JPQL, Item.class)
        .setParameter("productId", productId);
  }

}
```

FILE: GetItemListByProduct.jpql | JpqlQuery
```jpql
select i
from Item i
join fetch i.product
where i.product.productId = :productId
```

FILE: GetItem.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItem {

  private static final String JPQL = """
      select new org.mybatis.jpetstore.domain.Item(
        i.itemId, i.listPrice, i.unitCost, i.supplierId, p, i.status,
        i.attribute1, i.attribute2, i.attribute3, i.attribute4, i.attribute5,
        v.quantity)
      from Item i
      join Inventory v on i.itemId = v.itemId
      join i.product p
      where i.itemId = :itemId
      """;

  public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
    return em.createQuery(JPQL, Item.class)
        .setParameter("itemId", itemId);
  }

}
```

FILE: GetItem.jpql | JpqlQuery
```jpql
select new org.mybatis.jpetstore.domain.Item(
  i.itemId, i.listPrice, i.unitCost, i.supplierId, p, i.status,
  i.attribute1, i.attribute2, i.attribute3, i.attribute4, i.attribute5,
  v.quantity)
from Item i
join Inventory v on i.itemId = v.itemId
join i.product p
where i.itemId = :itemId
```

FILE: GetInventoryQuantity.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetInventoryQuantity {

  private static final String JPQL = """
      select v.quantity
      from Inventory v
      where v.itemId = :itemId
      """;

  public static Query getInventoryQuantity(EntityManager em, String itemId) {
    return em.createQuery(JPQL, Object[].class)
        .setParameter("itemId", itemId);
  }

}
```

FILE: GetInventoryQuantity.jpql | JpqlQuery
```jpql
select v.quantity
from Inventory v
where v.itemId = :itemId
```

FILE: GetLineItemsByOrderId.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetLineItemsByOrderId {

  private static final String JPQL = """
      select l
      from LineItem l
      where l.orderId = :orderId
      """;

  public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
    return em.createQuery(JPQL, LineItem.class)
        .setParameter("orderId", orderId);
  }

}
```

FILE: GetLineItemsByOrderId.jpql | JpqlQuery
```jpql
select l
from LineItem l
where l.orderId = :orderId
```

FILE: GetOrder.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrder {

  private static final String JPQL = """
      select new org.mybatis.jpetstore.domain.Order(
        o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState,
        o.billToFirstName, o.billToLastName, o.billZip,
        o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState,
        o.shipToFirstName, o.shipToLastName, o.shipZip,
        o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale,
        o.orderDate, o.orderId, o.totalPrice, o.username, s.status)
      from Order o
      join OrderStatus s on o.orderId = s.orderId
      where o.orderId = :orderId
      """;

  public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
    return em.createQuery(JPQL, Order.class)
        .setParameter("orderId", orderId);
  }

}
```

FILE: GetOrder.jpql | JpqlQuery
```jpql
select new org.mybatis.jpetstore.domain.Order(
  o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState,
  o.billToFirstName, o.billToLastName, o.billZip,
  o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState,
  o.shipToFirstName, o.shipToLastName, o.shipZip,
  o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale,
  o.orderDate, o.orderId, o.totalPrice, o.username, s.status)
from Order o
join OrderStatus s on o.orderId = s.orderId
where o.orderId = :orderId
```

FILE: GetOrdersByUsername.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrdersByUsername {

  private static final String JPQL = """
      select new org.mybatis.jpetstore.domain.Order(
        o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState,
        o.billToFirstName, o.billToLastName, o.billZip,
        o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState,
        o.shipToFirstName, o.shipToLastName, o.shipZip,
        o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale,
        o.orderDate, o.orderId, o.totalPrice, o.username, s.status)
      from Order o
      join OrderStatus s on o.orderId = s.orderId
      where o.username = :username
      order by o.orderDate
      """;

  public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
    return em.createQuery(JPQL, Order.class)
        .setParameter("username", username);
  }

}
```

FILE: GetOrdersByUsername.jpql | JpqlQuery
```jpql
select new org.mybatis.jpetstore.domain.Order(
  o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState,
  o.billToFirstName, o.billToLastName, o.billZip,
  o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState,
  o.shipToFirstName, o.shipToLastName, o.shipZip,
  o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale,
  o.orderDate, o.orderId, o.totalPrice, o.username, s.status)
from Order o
join OrderStatus s on o.orderId = s.orderId
where o.username = :username
order by o.orderDate
```

FILE: GetProduct.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProduct {

  private static final String JPQL = """
      select p
      from Product p
      where p.productId = :productId
      """;

  public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
    return em.createQuery(JPQL, Product.class)
        .setParameter("productId", productId);
  }

}
```

FILE: GetProduct.jpql | JpqlQuery
```jpql
select p
from Product p
where p.productId = :productId
```

FILE: GetProductListByCategory.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProductListByCategory {

  private static final String JPQL = """
      select p
      from Product p
      where p.categoryId = :categoryId
      """;

  public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
    return em.createQuery(JPQL, Product.class)
        .setParameter("categoryId", categoryId);
  }

}
```

FILE: GetProductListByCategory.jpql | JpqlQuery
```jpql
select p
from Product p
where p.categoryId = :categoryId
```

FILE: SearchProductList.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class SearchProductList {

  private static final String JPQL = """
      select p
      from Product p
      where lower(p.name) like :keywords
      """;

  public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
    return em.createQuery(JPQL, Product.class)
        .setParameter("keywords", keywords);
  }

}
```

FILE: SearchProductList.jpql | JpqlQuery
```jpql
select p
from Product p
where lower(p.name) like :keywords
```

FILE: GetSequence.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetSequence {

  private static final String JPQL = """
      select s
      from Sequence s
      where s.name = :name
      """;

  public static TypedQuery<Sequence> getSequence(EntityManager em, String name) {
    return em.createQuery(JPQL, Sequence.class)
        .setParameter("name", name);
  }

}
```

FILE: GetSequence.jpql | JpqlQuery
```jpql
select s
from Sequence s
where s.name = :name
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface (Claude Agent SDK): general instructions and environment details such as working directory, operating system, shell and date; not used for the translation",
    "System reminder of the interface with the user's email address; not used for the translation"
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of Hibernate ORM and of the input only.",
    "The input shows no DDL. Assumed unique, non-null keys: ACCOUNT.USERID, SIGNON.USERNAME, PROFILE.USERID, BANNERDATA.FAVCATEGORY, CATEGORY.CATID, PRODUCT.PRODUCTID, ITEM.ITEMID, INVENTORY.ITEMID, ORDERS.ORDERID, SEQUENCE.NAME and LINEITEM (ORDERID, LINENUM).",
    "An order can have several rows in ORDERSTATUS. The order queries therefore use a constructor expression (select new Order(...)), so each joined row becomes its own Order instance with its own status instead of being merged by entity identity.",
    "OrderStatus is mapped with the key (ORDERID, STATUS), because these are the only columns of ORDERSTATUS the input shows. The queries read it only through scalar expressions, so this key does not affect the rows.",
    "The account queries and getItem also use constructor expressions, because their rows combine several tables. The instances of Account, Order and Item they return are not managed by the entity manager.",
    "Properties of Account, Item and Order that are stored in other tables are @Transient; the entities Signon, Profile, BannerData, Inventory and OrderStatus were added to map those tables. Account.username is mapped to ACCOUNT.USERID, but the queries return SIGNON.USERNAME, as the source does.",
    "MyBatis calls the setters, and the setters of Category.categoryId, Product.productId and Item.itemId trim the value. These entities use property access so that the trimming also happens under Hibernate; the trimming was made null-safe.",
    "MyBatis leaves a primitive property at its default when the column is NULL. To keep this, Item.supplierId, LineItem.quantity and Sequence.nextId have accessors of type Integer whose setter turns null into 0, and the constructors turn null into 0 or false.",
    "getInventoryQuantity is created with the result type Object[].class, so that its single column comes back as an Object[] as the task describes. The source alias 'value' is omitted because the row is read by position.",
    "getOrdersByUsername sorts by ORDERDATE only, as the source does; the order of rows with equal dates is unspecified in both versions.",
    "getSequence is not in the list of queries to be run but was translated as part of the input; its parameter is the string 'name' that the statement uses instead of the whole Sequence object.",
    "The insert and update methods of the mapper interfaces have no SQL statement in the input and were not translated.",
    "The LineItem constructor taking a CartItem, Order.initOrder and Order.addLineItem(CartItem) were left out, because the classes Cart and CartItem are not part of the input and the files would not compile.",
    "LineItem.item, LineItem.total and Order.lineItems are @Transient, because no source query fills them.",
    "The query classes are named after the methods with an initial capital and are placed in the package of the entities, org.mybatis.jpetstore.domain. The mapper interfaces, the MyBatis caches and the Javadoc comments were not carried over; the licence headers were shortened to one line."
  ]
}
```