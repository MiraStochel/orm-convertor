FILE: Account.java | JavaEntity
```java
/*
 * Copyright 2010-2026 the original author or authors.
 * Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
 * This file was modified from its original: mapped with Jakarta Persistence for EclipseLink.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.io.Serializable;

/**
 * The Class Account. The properties that come from SIGNON, PROFILE and BANNERDATA are transient here; the queries fill
 * them through the constructor.
 */
@Entity
@Access(AccessType.PROPERTY)
@Table(name = "ACCOUNT", schema = "{{schema}}")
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
    this.listOption = listOption != null && listOption.booleanValue();
    this.bannerOption = bannerOption != null && bannerOption.booleanValue();
    this.bannerName = bannerName;
  }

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

  @Transient
  public String getFavouriteCategoryId() {
    return favouriteCategoryId;
  }

  public void setFavouriteCategoryId(String favouriteCategoryId) {
    this.favouriteCategoryId = favouriteCategoryId;
  }

  @Transient
  public String getLanguagePreference() {
    return languagePreference;
  }

  public void setLanguagePreference(String languagePreference) {
    this.languagePreference = languagePreference;
  }

  @Transient
  public boolean isListOption() {
    return listOption;
  }

  public void setListOption(boolean listOption) {
    this.listOption = listOption;
  }

  @Transient
  public boolean isBannerOption() {
    return bannerOption;
  }

  public void setBannerOption(boolean bannerOption) {
    this.bannerOption = bannerOption;
  }

  @Transient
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * The table SIGNON, joined by the account queries.
 */
@Entity
@Access(AccessType.PROPERTY)
@Table(name = "SIGNON", schema = "{{schema}}")
public class Signon implements Serializable {

  private static final long serialVersionUID = 1L;

  private String username;
  private String password;

  @Id
  @Column(name = "USERNAME")
  public String getUsername() {
    return username;
  }

  public void setUsername(String username) {
    this.username = username;
  }

  @Column(name = "PASSWORD")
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * The table PROFILE, joined by the account queries.
 */
@Entity
@Access(AccessType.PROPERTY)
@Table(name = "PROFILE", schema = "{{schema}}")
public class Profile implements Serializable {

  private static final long serialVersionUID = 1L;

  private String userId;
  private String languagePreference;
  private String favouriteCategoryId;
  private Boolean listOption;
  private Boolean bannerOption;

  @Id
  @Column(name = "USERID")
  public String getUserId() {
    return userId;
  }

  public void setUserId(String userId) {
    this.userId = userId;
  }

  @Column(name = "LANGPREF")
  public String getLanguagePreference() {
    return languagePreference;
  }

  public void setLanguagePreference(String languagePreference) {
    this.languagePreference = languagePreference;
  }

  @Column(name = "FAVCATEGORY")
  public String getFavouriteCategoryId() {
    return favouriteCategoryId;
  }

  public void setFavouriteCategoryId(String favouriteCategoryId) {
    this.favouriteCategoryId = favouriteCategoryId;
  }

  @Column(name = "MYLISTOPT")
  public Boolean getListOption() {
    return listOption;
  }

  public void setListOption(Boolean listOption) {
    this.listOption = listOption;
  }

  @Column(name = "BANNEROPT")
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * The table BANNERDATA, joined by the account queries.
 */
@Entity
@Access(AccessType.PROPERTY)
@Table(name = "BANNERDATA", schema = "{{schema}}")
public class BannerData implements Serializable {

  private static final long serialVersionUID = 1L;

  private String favouriteCategoryId;
  private String bannerName;

  @Id
  @Column(name = "FAVCATEGORY")
  public String getFavouriteCategoryId() {
    return favouriteCategoryId;
  }

  public void setFavouriteCategoryId(String favouriteCategoryId) {
    this.favouriteCategoryId = favouriteCategoryId;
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
/*
 * Copyright 2010-2026 the original author or authors.
 * Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
 * This file was modified from its original: mapped with Jakarta Persistence for EclipseLink.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * The Class Category.
 */
@Entity
@Access(AccessType.PROPERTY)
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

  @Override
  public String toString() {
    return getCategoryId();
  }

}
```

FILE: Product.java | JavaEntity
```java
/*
 * Copyright 2010-2026 the original author or authors.
 * Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
 * This file was modified from its original: mapped with Jakarta Persistence for EclipseLink.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * The Class Product.
 */
@Entity
@Access(AccessType.PROPERTY)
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

  @Override
  public String toString() {
    return getName();
  }

}
```

FILE: Item.java | JavaEntity
```java
/*
 * Copyright 2010-2026 the original author or authors.
 * Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
 * This file was modified from its original: mapped with Jakarta Persistence for EclipseLink.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.io.Serializable;
import java.math.BigDecimal;

/**
 * The Class Item. The quantity comes from INVENTORY and is transient here; the query getItem fills it through the
 * constructor.
 */
@Entity
@Access(AccessType.PROPERTY)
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
  public Item(String itemId, BigDecimal listPrice, BigDecimal unitCost, Integer supplierId, String productId,
      String productName, String productDescription, String productCategoryId, String status, String attribute1,
      String attribute2, String attribute3, String attribute4, String attribute5, Integer quantity) {
    this.itemId = itemId == null ? null : itemId.trim();
    this.listPrice = listPrice;
    this.unitCost = unitCost;
    this.supplierId = supplierId == null ? 0 : supplierId.intValue();
    Product newProduct = new Product();
    if (productId != null) {
      newProduct.setProductId(productId);
    }
    newProduct.setName(productName);
    newProduct.setDescription(productDescription);
    newProduct.setCategoryId(productCategoryId);
    this.product = newProduct;
    this.status = status;
    this.attribute1 = attribute1;
    this.attribute2 = attribute2;
    this.attribute3 = attribute3;
    this.attribute4 = attribute4;
    this.attribute5 = attribute5;
    this.quantity = quantity == null ? 0 : quantity.intValue();
  }

  @Id
  @Column(name = "ITEMID")
  public String getItemId() {
    return itemId;
  }

  public void setItemId(String itemId) {
    this.itemId = itemId.trim();
  }

  @Transient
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

FILE: Inventory.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * The table INVENTORY, read by the queries getItem and getInventoryQuantity.
 */
@Entity
@Access(AccessType.PROPERTY)
@Table(name = "INVENTORY", schema = "{{schema}}")
public class Inventory implements Serializable {

  private static final long serialVersionUID = 1L;

  private String itemId;
  private Integer quantity;

  @Id
  @Column(name = "ITEMID")
  public String getItemId() {
    return itemId;
  }

  public void setItemId(String itemId) {
    this.itemId = itemId;
  }

  @Column(name = "QTY")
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
 * The primary key of LineItem.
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
    if (this == other) {
      return true;
    }
    if (!(other instanceof LineItemId)) {
      return false;
    }
    LineItemId that = (LineItemId) other;
    return orderId == that.orderId && lineNumber == that.lineNumber;
  }

  @Override
  public int hashCode() {
    return Objects.hash(orderId, lineNumber);
  }

}
```

FILE: LineItem.java | JavaEntity
```java
/*
 * Copyright 2010-2026 the original author or authors.
 * Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
 * This file was modified from its original: mapped with Jakarta Persistence for EclipseLink.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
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
 * The Class LineItem.
 */
@Entity
@Access(AccessType.PROPERTY)
@IdClass(LineItemId.class)
@Table(name = "LINEITEM", schema = "{{schema}}")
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

  public void setUnitPrice(BigDecimal unitprice) {
    this.unitPrice = unitprice;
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

FILE: Order.java | JavaEntity
```java
/*
 * Copyright 2010-2026 the original author or authors.
 * Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
 * This file was modified from its original: mapped with Jakarta Persistence for EclipseLink.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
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
 * The Class Order. Its entity name is Orders, because ORDER is a reserved word of JPQL. The status comes from
 * ORDERSTATUS and is transient here; the queries fill it through the constructor.
 */
@Entity(name = "Orders")
@Access(AccessType.PROPERTY)
@Table(name = "ORDERS", schema = "{{schema}}")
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

  /** Used by the constructor expressions of the order queries. */
  public Order(String billAddress1, String billAddress2, String billCity, String billCountry, String billState,
      String billToFirstName, String billToLastName, String billZip, String shipAddress1, String shipAddress2,
      String shipCity, String shipCountry, String shipState, String shipToFirstName, String shipToLastName,
      String shipZip, String cardType, String courier, String creditCard, String expiryDate, String locale,
      LocalDateTime orderDate, int orderId, BigDecimal totalPrice, String username, String status) {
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
    this.orderId = orderId;
    this.totalPrice = totalPrice;
    this.username = username;
    this.status = status;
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

  public void setShipToFirstName(String shipFoFirstName) {
    this.shipToFirstName = shipFoFirstName;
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

  @Transient
  public String getStatus() {
    return status;
  }

  public void setStatus(String status) {
    this.status = status;
  }

  public void setLineItems(List<LineItem> lineItems) {
    this.lineItems = lineItems;
  }

  @Transient
  public List<LineItem> getLineItems() {
    return lineItems;
  }

  public void addLineItem(LineItem lineItem) {
    lineItems.add(lineItem);
  }

  @Transient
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
 * The primary key of OrderStatus.
 */
public class OrderStatusId implements Serializable {

  private static final long serialVersionUID = 1L;

  private int orderId;
  private int lineNumber;

  public OrderStatusId() {
  }

  public OrderStatusId(int orderId, int lineNumber) {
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
    if (this == other) {
      return true;
    }
    if (!(other instanceof OrderStatusId)) {
      return false;
    }
    OrderStatusId that = (OrderStatusId) other;
    return orderId == that.orderId && lineNumber == that.lineNumber;
  }

  @Override
  public int hashCode() {
    return Objects.hash(orderId, lineNumber);
  }

}
```

FILE: OrderStatus.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * The table ORDERSTATUS, joined by the order queries.
 */
@Entity
@Access(AccessType.PROPERTY)
@IdClass(OrderStatusId.class)
@Table(name = "ORDERSTATUS", schema = "{{schema}}")
public class OrderStatus implements Serializable {

  private static final long serialVersionUID = 1L;

  private int orderId;
  private int lineNumber;
  private String status;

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

  @Column(name = "STATUS")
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
/*
 * Copyright 2010-2026 the original author or authors.
 * Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
 * This file was modified from its original: mapped with Jakarta Persistence for EclipseLink.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * The Class Sequence.
 */
@Entity
@Access(AccessType.PROPERTY)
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
import jakarta.persistence.TypedQuery;

public class GetAccountByUsername {

  private static final String JPQL = """
      SELECT NEW org.mybatis.jpetstore.domain.Account(
        s.username, a.email, a.firstName, a.lastName, a.status, a.address1, a.address2,
        a.city, a.state, a.zip, a.country, a.phone,
        p.languagePreference, p.favouriteCategoryId, p.listOption, p.bannerOption, b.bannerName)
      FROM Account a, Signon s, Profile p, BannerData b
      WHERE s.username = a.username
        AND p.userId = a.username
        AND p.favouriteCategoryId = b.favouriteCategoryId
        AND a.username = :username
      """;

  public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
    TypedQuery<Account> query = em.createQuery(JPQL, Account.class);
    query.setParameter("username", username);
    return query;
  }

}
```

FILE: GetAccountByUsername.jpql | JpqlQuery
```
SELECT NEW org.mybatis.jpetstore.domain.Account(
  s.username, a.email, a.firstName, a.lastName, a.status, a.address1, a.address2,
  a.city, a.state, a.zip, a.country, a.phone,
  p.languagePreference, p.favouriteCategoryId, p.listOption, p.bannerOption, b.bannerName)
FROM Account a, Signon s, Profile p, BannerData b
WHERE s.username = a.username
  AND p.userId = a.username
  AND p.favouriteCategoryId = b.favouriteCategoryId
  AND a.username = :username
```

FILE: GetAccountByUsernameAndPassword.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsernameAndPassword {

  private static final String JPQL = """
      SELECT NEW org.mybatis.jpetstore.domain.Account(
        s.username, a.email, a.firstName, a.lastName, a.status, a.address1, a.address2,
        a.city, a.state, a.zip, a.country, a.phone,
        p.languagePreference, p.favouriteCategoryId, p.listOption, p.bannerOption, b.bannerName)
      FROM Account a, Signon s, Profile p, BannerData b
      WHERE s.username = a.username
        AND p.userId = a.username
        AND p.favouriteCategoryId = b.favouriteCategoryId
        AND a.username = :username
        AND s.password = :password
      """;

  public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username,
      String password) {
    TypedQuery<Account> query = em.createQuery(JPQL, Account.class);
    query.setParameter("username", username);
    query.setParameter("password", password);
    return query;
  }

}
```

FILE: GetAccountByUsernameAndPassword.jpql | JpqlQuery
```
SELECT NEW org.mybatis.jpetstore.domain.Account(
  s.username, a.email, a.firstName, a.lastName, a.status, a.address1, a.address2,
  a.city, a.state, a.zip, a.country, a.phone,
  p.languagePreference, p.favouriteCategoryId, p.listOption, p.bannerOption, b.bannerName)
FROM Account a, Signon s, Profile p, BannerData b
WHERE s.username = a.username
  AND p.userId = a.username
  AND p.favouriteCategoryId = b.favouriteCategoryId
  AND a.username = :username
  AND s.password = :password
```

FILE: GetCategory.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategory {

  private static final String JPQL = """
      SELECT c
      FROM Category c
      WHERE c.categoryId = :categoryId
      """;

  public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
    TypedQuery<Category> query = em.createQuery(JPQL, Category.class);
    query.setParameter("categoryId", categoryId);
    return query;
  }

}
```

FILE: GetCategory.jpql | JpqlQuery
```
SELECT c
FROM Category c
WHERE c.categoryId = :categoryId
```

FILE: GetCategoryList.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategoryList {

  private static final String JPQL = """
      SELECT c
      FROM Category c
      """;

  public static TypedQuery<Category> getCategoryList(EntityManager em) {
    return em.createQuery(JPQL, Category.class);
  }

}
```

FILE: GetCategoryList.jpql | JpqlQuery
```
SELECT c
FROM Category c
```

FILE: GetItemListByProduct.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItemListByProduct {

  private static final String JPQL = """
      SELECT i
      FROM Item i
      JOIN FETCH i.product
      WHERE i.product.productId = :productId
      """;

  public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
    TypedQuery<Item> query = em.createQuery(JPQL, Item.class);
    query.setParameter("productId", productId);
    return query;
  }

}
```

FILE: GetItemListByProduct.jpql | JpqlQuery
```
SELECT i
FROM Item i
JOIN FETCH i.product
WHERE i.product.productId = :productId
```

FILE: GetItem.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItem {

  private static final String JPQL = """
      SELECT NEW org.mybatis.jpetstore.domain.Item(
        i.itemId, i.listPrice, i.unitCost, i.supplierId,
        p.productId, p.name, p.description, p.categoryId,
        i.status, i.attribute1, i.attribute2, i.attribute3, i.attribute4, i.attribute5,
        v.quantity)
      FROM Item i JOIN i.product p, Inventory v
      WHERE i.itemId = v.itemId
        AND i.itemId = :itemId
      """;

  public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
    TypedQuery<Item> query = em.createQuery(JPQL, Item.class);
    query.setParameter("itemId", itemId);
    return query;
  }

}
```

FILE: GetItem.jpql | JpqlQuery
```
SELECT NEW org.mybatis.jpetstore.domain.Item(
  i.itemId, i.listPrice, i.unitCost, i.supplierId,
  p.productId, p.name, p.description, p.categoryId,
  i.status, i.attribute1, i.attribute2, i.attribute3, i.attribute4, i.attribute5,
  v.quantity)
FROM Item i JOIN i.product p, Inventory v
WHERE i.itemId = v.itemId
  AND i.itemId = :itemId
```

FILE: GetInventoryQuantity.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetInventoryQuantity {

  private static final String JPQL = """
      SELECT v.quantity
      FROM Inventory v
      WHERE v.itemId = :itemId
      """;

  public static Query getInventoryQuantity(EntityManager em, String itemId) {
    Query query = em.createQuery(JPQL);
    query.setParameter("itemId", itemId);
    return query;
  }

}
```

FILE: GetInventoryQuantity.jpql | JpqlQuery
```
SELECT v.quantity
FROM Inventory v
WHERE v.itemId = :itemId
```

FILE: GetLineItemsByOrderId.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetLineItemsByOrderId {

  private static final String JPQL = """
      SELECT l
      FROM LineItem l
      WHERE l.orderId = :orderId
      """;

  public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
    TypedQuery<LineItem> query = em.createQuery(JPQL, LineItem.class);
    query.setParameter("orderId", orderId);
    return query;
  }

}
```

FILE: GetLineItemsByOrderId.jpql | JpqlQuery
```
SELECT l
FROM LineItem l
WHERE l.orderId = :orderId
```

FILE: GetOrder.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrder {

  private static final String JPQL = """
      SELECT NEW org.mybatis.jpetstore.domain.Order(
        o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState,
        o.billToFirstName, o.billToLastName, o.billZip,
        o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState,
        o.shipToFirstName, o.shipToLastName, o.shipZip,
        o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale,
        o.orderDate, o.orderId, o.totalPrice, o.username, s.status)
      FROM Orders o, OrderStatus s
      WHERE o.orderId = s.orderId
        AND o.orderId = :orderId
      """;

  public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
    TypedQuery<Order> query = em.createQuery(JPQL, Order.class);
    query.setParameter("orderId", orderId);
    return query;
  }

}
```

FILE: GetOrder.jpql | JpqlQuery
```
SELECT NEW org.mybatis.jpetstore.domain.Order(
  o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState,
  o.billToFirstName, o.billToLastName, o.billZip,
  o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState,
  o.shipToFirstName, o.shipToLastName, o.shipZip,
  o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale,
  o.orderDate, o.orderId, o.totalPrice, o.username, s.status)
FROM Orders o, OrderStatus s
WHERE o.orderId = s.orderId
  AND o.orderId = :orderId
```

FILE: GetOrdersByUsername.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrdersByUsername {

  private static final String JPQL = """
      SELECT NEW org.mybatis.jpetstore.domain.Order(
        o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState,
        o.billToFirstName, o.billToLastName, o.billZip,
        o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState,
        o.shipToFirstName, o.shipToLastName, o.shipZip,
        o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale,
        o.orderDate, o.orderId, o.totalPrice, o.username, s.status)
      FROM Orders o, OrderStatus s
      WHERE o.orderId = s.orderId
        AND o.username = :username
      ORDER BY o.orderDate
      """;

  public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
    TypedQuery<Order> query = em.createQuery(JPQL, Order.class);
    query.setParameter("username", username);
    return query;
  }

}
```

FILE: GetOrdersByUsername.jpql | JpqlQuery
```
SELECT NEW org.mybatis.jpetstore.domain.Order(
  o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState,
  o.billToFirstName, o.billToLastName, o.billZip,
  o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState,
  o.shipToFirstName, o.shipToLastName, o.shipZip,
  o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale,
  o.orderDate, o.orderId, o.totalPrice, o.username, s.status)
FROM Orders o, OrderStatus s
WHERE o.orderId = s.orderId
  AND o.username = :username
ORDER BY o.orderDate
```

FILE: GetProduct.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProduct {

  private static final String JPQL = """
      SELECT p
      FROM Product p
      WHERE p.productId = :productId
      """;

  public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
    TypedQuery<Product> query = em.createQuery(JPQL, Product.class);
    query.setParameter("productId", productId);
    return query;
  }

}
```

FILE: GetProduct.jpql | JpqlQuery
```
SELECT p
FROM Product p
WHERE p.productId = :productId
```

FILE: GetProductListByCategory.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProductListByCategory {

  private static final String JPQL = """
      SELECT p
      FROM Product p
      WHERE p.categoryId = :categoryId
      """;

  public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
    TypedQuery<Product> query = em.createQuery(JPQL, Product.class);
    query.setParameter("categoryId", categoryId);
    return query;
  }

}
```

FILE: GetProductListByCategory.jpql | JpqlQuery
```
SELECT p
FROM Product p
WHERE p.categoryId = :categoryId
```

FILE: SearchProductList.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class SearchProductList {

  private static final String JPQL = """
      SELECT p
      FROM Product p
      WHERE LOWER(p.name) LIKE :keywords
      """;

  public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
    TypedQuery<Product> query = em.createQuery(JPQL, Product.class);
    query.setParameter("keywords", keywords);
    return query;
  }

}
```

FILE: SearchProductList.jpql | JpqlQuery
```
SELECT p
FROM Product p
WHERE LOWER(p.name) LIKE :keywords
```

FILE: GetSequence.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetSequence {

  private static final String JPQL = """
      SELECT s
      FROM Sequence s
      WHERE s.name = :name
      """;

  public static TypedQuery<Sequence> getSequence(EntityManager em, String name) {
    TypedQuery<Sequence> query = em.createQuery(JPQL, Sequence.class);
    query.setParameter("name", name);
    return query;
  }

}
```

FILE: GetSequence.jpql | JpqlQuery
```
SELECT s
FROM Sequence s
WHERE s.name = :name
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface (Claude Code / Claude Agent SDK) supplied the e-mail address of the user's account; it was not used.",
    "The interface supplied environment information (working directory, platform, shell, operating system version, current date, model name) and general agent instructions; only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of EclipseLink and Jakarta Persistence only.",
    "All classes, the query classes included, are in the package org.mybatis.jpetstore.domain, the package of the input's domain classes. Each query class is named after its query with a capital first letter.",
    "The tables SIGNON, PROFILE, BANNERDATA, INVENTORY and ORDERSTATUS have no class in the input; the entities Signon, Profile, BannerData, Inventory and OrderStatus were added so that JPQL can join them. LineItemId and OrderStatusId are plain key classes for @IdClass.",
    "Primary keys, which the input does not state: ACCOUNT.USERID, SIGNON.USERNAME, PROFILE.USERID, BANNERDATA.FAVCATEGORY, CATEGORY.CATID, PRODUCT.PRODUCTID, ITEM.ITEMID, INVENTORY.ITEMID, ORDERS.ORDERID, SEQUENCE.NAME, LINEITEM (ORDERID, LINENUM) and ORDERSTATUS (ORDERID, LINENUM). The column ORDERSTATUS.LINENUM does not appear in the input; it is known from the JPetStore schema, and no query selects it.",
    "getAccountByUsername, getAccountByUsernameAndPassword, getItem, getOrder and getOrdersByUsername use a JPQL constructor expression (SELECT NEW) on the entity class. Every SQL row therefore becomes its own instance, as in MyBatis; an order with several ORDERSTATUS rows yields one Order per status instead of one shared managed instance. These instances are not managed by the entity manager.",
    "Properties that come from a joined table are @Transient in the entity and are filled by the constructor: password, languagePreference, favouriteCategoryId, listOption, bannerOption and bannerName of Account, quantity of Item, status of Order. The source queries do not select the password, so it stays null.",
    "Account.username is mapped to ACCOUNT.USERID, but the account queries return SIGNON.USERNAME, as the source does.",
    "quantity is not mapped through a secondary table, because that would remove items without an INVENTORY row from getItemListByProduct. In that query quantity stays 0, as in the source.",
    "Inner joins between entities without a mapped relationship are written as several range variables with the join condition in WHERE, which is equivalent to INNER JOIN.",
    "The entity name of the class Order is 'Orders', because ORDER is a reserved word of JPQL; the class name is unchanged.",
    "Property access is used so that EclipseLink calls the setters, as MyBatis does; the trim() in setCategoryId, setProductId and setItemId is therefore kept.",
    "A NULL in a column mapped to a primitive property (SUPPLIER, QTY, MYLISTOPT, BANNEROPT) becomes 0 or false, as in MyBatis; the constructors take wrapper types for these values.",
    "The string columns are assumed to be variable-length. EclipseLink by default removes trailing blanks of CHAR columns, which MyBatis does not do.",
    "ORDERDATE is assumed to be a date or datetime type that EclipseLink converts to LocalDateTime without loss.",
    "getInventoryQuantity selects a single value. Under Jakarta Persistence such a row comes back as the value itself and not as an Object[] of length one. The alias 'value' was left out because VALUE is a reserved word of JPQL.",
    "The order of rows with the same ORDERDATE in getOrdersByUsername is undefined in the source and was left so; no tie-breaker was added.",
    "getSequence is not in the list of called queries but was translated because it is in the input. Its parameter is the string name, the only property of the Sequence argument that the source SQL uses.",
    "The insert and update methods of the mapper interfaces have no statement in the XML files and were not translated.",
    "The classes Cart and CartItem are not in the input, so the members that need them were left out: the constructor LineItem(int, CartItem), Order.initOrder(Account, Cart) and Order.addLineItem(CartItem).",
    "Order.lineItems, LineItem.item and LineItem.total are @Transient, because no source query fills them.",
    "The MyBatis <cache /> elements were not translated: the caller switches the shared cache off, and a cache does not change the rows of a query.",
    "The licence headers were shortened to a notice, and the Javadoc of getters and setters was left out."
  ]
}
```