FILE: Account.java | JavaEntity
```java
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0: https://www.apache.org/licenses/LICENSE-2.0
// This file was modified from its original: translated from MyBatis to EclipseLink.
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.io.Serializable;

/**
 * The account. The columns of the table account are mapped; the values that the queries take from signon, profile and
 * bannerdata are transient here and filled by the constructor the queries call.
 */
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

  /** Called by the constructor expressions of the account queries. */
  public Account(String username, String email, String firstName, String lastName, String status, String address1,
      String address2, String city, String state, String zip, String country, String phone, String languagePreference,
      String favouriteCategoryId, Integer listOption, Integer bannerOption, String bannerName) {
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
    this.listOption = listOption != null && listOption.intValue() != 0;
    this.bannerOption = bannerOption != null && bannerOption.intValue() != 0;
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

/** A row of the table signon. */
@Entity
@Table(name = "signon", schema = "{{schema}}")
public class Signon implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "username")
  private String username;

  @Column(name = "password")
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

/** A row of the table profile. */
@Entity
@Table(name = "profile", schema = "{{schema}}")
public class Profile implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "userid")
  private String username;

  @Column(name = "langpref")
  private String languagePreference;

  @Column(name = "favcategory")
  private String favouriteCategoryId;

  @Column(name = "mylistopt")
  private Integer listOption;

  @Column(name = "banneropt")
  private Integer bannerOption;

  public String getUsername() {
    return username;
  }

  public void setUsername(String username) {
    this.username = username;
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

  public Integer getListOption() {
    return listOption;
  }

  public void setListOption(Integer listOption) {
    this.listOption = listOption;
  }

  public Integer getBannerOption() {
    return bannerOption;
  }

  public void setBannerOption(Integer bannerOption) {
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

/** A row of the table bannerdata. */
@Entity
@Table(name = "bannerdata", schema = "{{schema}}")
public class BannerData implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "favcategory")
  private String favouriteCategoryId;

  @Column(name = "bannername")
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
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0: https://www.apache.org/licenses/LICENSE-2.0
// This file was modified from its original: translated from MyBatis to EclipseLink.
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/** The category. */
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

  /** Trimmed here as well as in the setter, because EclipseLink fills the field directly. */
  public String getCategoryId() {
    return categoryId == null ? null : categoryId.trim();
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

FILE: Product.java | JavaEntity
```java
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0: https://www.apache.org/licenses/LICENSE-2.0
// This file was modified from its original: translated from MyBatis to EclipseLink.
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/** The product. */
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

  /** Trimmed here as well as in the setter, because EclipseLink fills the field directly. */
  public String getProductId() {
    return productId == null ? null : productId.trim();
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

FILE: Item.java | JavaEntity
```java
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0: https://www.apache.org/licenses/LICENSE-2.0
// This file was modified from its original: translated from MyBatis to EclipseLink.
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.io.Serializable;
import java.math.BigDecimal;

/** The item. The quantity comes from the table inventory and is filled by the query getItem only. */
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
  private Integer supplierId;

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
  @JoinColumn(name = "productid", referencedColumnName = "productid", nullable = false)
  private Product product;

  @Transient
  private int quantity;

  public Item() {
  }

  /** Called by the constructor expression of the query getItem. */
  public Item(String itemId, BigDecimal listPrice, BigDecimal unitCost, Integer supplierId, String productId,
      String productName, String productDescription, String productCategoryId, String status, String attribute1,
      String attribute2, String attribute3, String attribute4, String attribute5, int quantity) {
    this.itemId = itemId;
    this.listPrice = listPrice;
    this.unitCost = unitCost;
    this.supplierId = supplierId;
    Product itemProduct = new Product();
    itemProduct.setProductId(productId);
    itemProduct.setName(productName);
    itemProduct.setDescription(productDescription);
    itemProduct.setCategoryId(productCategoryId);
    this.product = itemProduct;
    this.status = status;
    this.attribute1 = attribute1;
    this.attribute2 = attribute2;
    this.attribute3 = attribute3;
    this.attribute4 = attribute4;
    this.attribute5 = attribute5;
    this.quantity = quantity;
  }

  /** Trimmed here as well as in the setter, because EclipseLink fills the field directly. */
  public String getItemId() {
    return itemId == null ? null : itemId.trim();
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

  /** The column is nullable; a null reads as 0, as in the source. */
  public int getSupplierId() {
    return supplierId == null ? 0 : supplierId.intValue();
  }

  public void setSupplierId(int supplierId) {
    this.supplierId = Integer.valueOf(supplierId);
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

FILE: Inventory.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/** A row of the table inventory. */
@Entity
@Table(name = "inventory", schema = "{{schema}}")
public class Inventory implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "itemid")
  private String itemId;

  @Column(name = "qty")
  private int quantity;

  public String getItemId() {
    return itemId;
  }

  public void setItemId(String itemId) {
    this.itemId = itemId;
  }

  public int getQuantity() {
    return quantity;
  }

  public void setQuantity(int quantity) {
    this.quantity = quantity;
  }

}
```

FILE: LineItemId.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;
import java.util.Objects;

/** The primary key of LineItem. */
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
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0: https://www.apache.org/licenses/LICENSE-2.0
// This file was modified from its original: translated from MyBatis to EclipseLink.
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

/** The line item. */
@Entity
@IdClass(LineItemId.class)
@Table(name = "lineitem", schema = "{{schema}}")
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

FILE: Order.java | JavaEntity
```java
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0: https://www.apache.org/licenses/LICENSE-2.0
// This file was modified from its original: translated from MyBatis to EclipseLink.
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
 * The order. The status comes from the table orderstatus, which can hold several rows for one order; the queries build
 * one instance for each joined row. The entity name is "Orders" because ORDER is a reserved word of JPQL.
 */
@Entity(name = "Orders")
@Table(name = "orders", schema = "{{schema}}")
public class Order implements Serializable {

  private static final long serialVersionUID = 6321792448424424931L;

  private static final DateTimeFormatter ORDER_DATE_FORMATTER = DateTimeFormatter.ofPattern("yyyy/MM/dd HH:mm:ss");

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

  @Transient
  private String status;

  @Transient
  private List<LineItem> lineItems = new ArrayList<>();

  public Order() {
  }

  /** Called by the constructor expressions of the order queries. */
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

}
```

FILE: OrderStatusId.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;
import java.util.Objects;

/** The primary key of OrderStatus. */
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.time.LocalDate;

/** A row of the table orderstatus. */
@Entity
@IdClass(OrderStatusId.class)
@Table(name = "orderstatus", schema = "{{schema}}")
public class OrderStatus implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "orderid")
  private int orderId;

  @Id
  @Column(name = "linenum")
  private int lineNumber;

  @Column(name = "timestamp")
  private LocalDate timestamp;

  @Column(name = "status")
  private String status;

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

  public LocalDate getTimestamp() {
    return timestamp;
  }

  public void setTimestamp(LocalDate timestamp) {
    this.timestamp = timestamp;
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
// Copyright 2010-2026 the original author or authors.
// Licensed under the Apache License, Version 2.0: https://www.apache.org/licenses/LICENSE-2.0
// This file was modified from its original: translated from MyBatis to EclipseLink.
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/** The sequence. */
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

FILE: GetAccountByUsername.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsername {

  private static final String JPQL = """
      SELECT NEW org.mybatis.jpetstore.domain.Account(
        s.username, a.email, a.firstName, a.lastName, a.status, a.address1, a.address2, a.city, a.state, a.zip,
        a.country, a.phone, p.languagePreference, p.favouriteCategoryId, p.listOption, p.bannerOption, b.bannerName)
      FROM Account a, Signon s, Profile p, BannerData b
      WHERE s.username = a.username
        AND p.username = a.username
        AND p.favouriteCategoryId = b.favouriteCategoryId
        AND a.username = :username""";

  public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
    return em.createQuery(JPQL, Account.class)
        .setParameter("username", username);
  }

}
```

FILE: GetAccountByUsername.jpql | JpqlQuery
```jpql
SELECT NEW org.mybatis.jpetstore.domain.Account(
  s.username, a.email, a.firstName, a.lastName, a.status, a.address1, a.address2, a.city, a.state, a.zip,
  a.country, a.phone, p.languagePreference, p.favouriteCategoryId, p.listOption, p.bannerOption, b.bannerName)
FROM Account a, Signon s, Profile p, BannerData b
WHERE s.username = a.username
  AND p.username = a.username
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
        s.username, a.email, a.firstName, a.lastName, a.status, a.address1, a.address2, a.city, a.state, a.zip,
        a.country, a.phone, p.languagePreference, p.favouriteCategoryId, p.listOption, p.bannerOption, b.bannerName)
      FROM Account a, Signon s, Profile p, BannerData b
      WHERE s.username = a.username
        AND p.username = a.username
        AND p.favouriteCategoryId = b.favouriteCategoryId
        AND a.username = :username
        AND s.password = :password""";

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
SELECT NEW org.mybatis.jpetstore.domain.Account(
  s.username, a.email, a.firstName, a.lastName, a.status, a.address1, a.address2, a.city, a.state, a.zip,
  a.country, a.phone, p.languagePreference, p.favouriteCategoryId, p.listOption, p.bannerOption, b.bannerName)
FROM Account a, Signon s, Profile p, BannerData b
WHERE s.username = a.username
  AND p.username = a.username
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
      WHERE c.categoryId = :categoryId""";

  public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
    return em.createQuery(JPQL, Category.class)
        .setParameter("categoryId", categoryId);
  }

}
```

FILE: GetCategory.jpql | JpqlQuery
```jpql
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
      FROM Category c""";

  public static TypedQuery<Category> getCategoryList(EntityManager em) {
    return em.createQuery(JPQL, Category.class);
  }

}
```

FILE: GetCategoryList.jpql | JpqlQuery
```jpql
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
      WHERE i.product.productId = :productId""";

  public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
    return em.createQuery(JPQL, Item.class)
        .setParameter("productId", productId);
  }

}
```

FILE: GetItemListByProduct.jpql | JpqlQuery
```jpql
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
        i.itemId, i.listPrice, i.unitCost, i.supplierId, p.productId, p.name, p.description, p.categoryId,
        i.status, i.attribute1, i.attribute2, i.attribute3, i.attribute4, i.attribute5, v.quantity)
      FROM Item i JOIN i.product p, Inventory v
      WHERE v.itemId = i.itemId
        AND i.itemId = :itemId""";

  public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
    return em.createQuery(JPQL, Item.class)
        .setParameter("itemId", itemId);
  }

}
```

FILE: GetItem.jpql | JpqlQuery
```jpql
SELECT NEW org.mybatis.jpetstore.domain.Item(
  i.itemId, i.listPrice, i.unitCost, i.supplierId, p.productId, p.name, p.description, p.categoryId,
  i.status, i.attribute1, i.attribute2, i.attribute3, i.attribute4, i.attribute5, v.quantity)
FROM Item i JOIN i.product p, Inventory v
WHERE v.itemId = i.itemId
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
      WHERE v.itemId = :itemId""";

  public static Query getInventoryQuantity(EntityManager em, String itemId) {
    return em.createQuery(JPQL)
        .setParameter("itemId", itemId);
  }

}
```

FILE: GetInventoryQuantity.jpql | JpqlQuery
```jpql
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
      WHERE l.orderId = :orderId""";

  public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
    return em.createQuery(JPQL, LineItem.class)
        .setParameter("orderId", orderId);
  }

}
```

FILE: GetLineItemsByOrderId.jpql | JpqlQuery
```jpql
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
        o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState, o.billToFirstName, o.billToLastName,
        o.billZip, o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState, o.shipToFirstName,
        o.shipToLastName, o.shipZip, o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale, o.orderDate,
        o.orderId, o.totalPrice, o.username, s.status)
      FROM Orders o, OrderStatus s
      WHERE o.orderId = s.orderId
        AND o.orderId = :orderId""";

  public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
    return em.createQuery(JPQL, Order.class)
        .setParameter("orderId", orderId);
  }

}
```

FILE: GetOrder.jpql | JpqlQuery
```jpql
SELECT NEW org.mybatis.jpetstore.domain.Order(
  o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState, o.billToFirstName, o.billToLastName,
  o.billZip, o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState, o.shipToFirstName,
  o.shipToLastName, o.shipZip, o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale, o.orderDate,
  o.orderId, o.totalPrice, o.username, s.status)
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
        o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState, o.billToFirstName, o.billToLastName,
        o.billZip, o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState, o.shipToFirstName,
        o.shipToLastName, o.shipZip, o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale, o.orderDate,
        o.orderId, o.totalPrice, o.username, s.status)
      FROM Orders o, OrderStatus s
      WHERE o.orderId = s.orderId
        AND o.username = :username
      ORDER BY o.orderDate""";

  public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
    return em.createQuery(JPQL, Order.class)
        .setParameter("username", username);
  }

}
```

FILE: GetOrdersByUsername.jpql | JpqlQuery
```jpql
SELECT NEW org.mybatis.jpetstore.domain.Order(
  o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState, o.billToFirstName, o.billToLastName,
  o.billZip, o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState, o.shipToFirstName,
  o.shipToLastName, o.shipZip, o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale, o.orderDate,
  o.orderId, o.totalPrice, o.username, s.status)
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
      WHERE p.productId = :productId""";

  public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
    return em.createQuery(JPQL, Product.class)
        .setParameter("productId", productId);
  }

}
```

FILE: GetProduct.jpql | JpqlQuery
```jpql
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
      WHERE p.categoryId = :categoryId""";

  public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
    return em.createQuery(JPQL, Product.class)
        .setParameter("categoryId", categoryId);
  }

}
```

FILE: GetProductListByCategory.jpql | JpqlQuery
```jpql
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
      WHERE LOWER(p.name) LIKE :keywords""";

  public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
    return em.createQuery(JPQL, Product.class)
        .setParameter("keywords", keywords);
  }

}
```

FILE: SearchProductList.jpql | JpqlQuery
```jpql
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
      WHERE s.name = :name""";

  public static TypedQuery<Sequence> getSequence(EntityManager em, String name) {
    return em.createQuery(JPQL, Sequence.class)
        .setParameter("name", name);
  }

}
```

FILE: GetSequence.jpql | JpqlQuery
```jpql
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
    "The interface (Claude Code / Claude Agent SDK) supplied the user's e-mail address; it was ignored and is not repeated here.",
    "The interface supplied a system prompt with environment details (working directory, platform, shell, OS version, current date, model name) and general instructions on handling downloaded files and time estimates; only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of EclipseLink, Jakarta Persistence and MyBatis alone.",
    "All classes, the query classes included, are in the package of the input's domain classes, org.mybatis.jpetstore.domain. Query files are named after the method in PascalCase; the methods keep the source names.",
    "The ORDERS-ORDERSTATUS join can return several rows for one order, because the key of orderstatus is (orderid, linenum). An entity identified by orderid would collapse them into one instance with one status, so getOrder and getOrdersByUsername use a JPQL constructor expression (SELECT NEW ... Order) that builds one Order instance per joined row, as MyBatis does.",
    "The two account queries and getItem also use constructor expressions, because their rows combine several tables. The instances are of the entity class but are not managed by the entity manager. Values from other tables (Order.status, Item.quantity, and in Account languagePreference, favouriteCategoryId, listOption, bannerOption and bannerName) are @Transient in the entity and filled by the constructor.",
    "The entities Signon, Profile, BannerData, Inventory and OrderStatus and the key classes LineItemId and OrderStatusId were added for tables the queries join and for composite keys. The table supplier has no class and no query in the input and is not mapped.",
    "Account.username is mapped to account.userid, but the queries return signon.username as the source does; the two can differ in letter case or trailing spaces under the collation.",
    "The entity name of the class Order is 'Orders', because ORDER is a reserved word of JPQL. The class name is unchanged.",
    "MyBatis fills Category.categoryId, Product.productId and Item.itemId through setters that trim. EclipseLink fills the fields directly, so the getters trim as well. Product.categoryId and LineItem.itemId are not trimmed, as in the source.",
    "MyBatis leaves a primitive property at its default for a NULL column: Item.supplierId is stored as Integer and its getter returns 0 for NULL; listOption and bannerOption are false for NULL and true for any non-zero value, which is taken to be the behaviour of the JDBC driver's getBoolean.",
    "Order.orderDate stays a LocalDateTime mapped to the DATE column and is expected to read as midnight of that day, as in the source.",
    "getInventoryQuantity selects one value. Under Jakarta Persistence a select clause with a single item returns each row as the value itself (an Integer), not as an Object[] of length 1; the caller is assumed to accept this. The source alias 'value' is omitted because VALUE is a reserved word of JPQL.",
    "getOrdersByUsername orders by orderDate only, as the source does; the order of rows with the same date is undefined in both.",
    "getItemListByProduct leaves quantity at 0, as the source does. In getItem the nested product is built from the columns of product, so its productId is product.productid rather than item.productid; the two are equal under the collation.",
    "getSequence is not in the list of called queries but is a select of the input, so it was translated; its parameter is the property 'name' that the source SQL reads from the Sequence argument.",
    "The insert and update methods of the mapper interfaces have no SQL statement in the given XML files and were not translated. The mapper interfaces are replaced by the query classes, and the MyBatis <cache/> elements have no counterpart.",
    "The classes Cart and CartItem are not part of the input, so the members that need them were left out so that the code compiles: the constructor LineItem(int, CartItem), Order.initOrder(Account, Cart) and Order.addLineItem(CartItem).",
    "Account.password, LineItem.item, LineItem.total and Order.lineItems are filled by no source query and are @Transient."
  ]
}
```