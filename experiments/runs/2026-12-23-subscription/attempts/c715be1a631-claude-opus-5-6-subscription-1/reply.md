FILE: Account.java | JavaEntity
```java
// Derived from MyBatis JPetStore, Copyright 2010-2026 the original author or authors,
// licensed under the Apache License, Version 2.0. This file was modified from its original.
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.io.Serializable;

@Entity
@Table(name = "account", schema = "{{schema}}")
public class Account implements Serializable {

  private static final long serialVersionUID = 8751282105532159742L;

  @Id
  @Column(name = "userid")
  private String username;

  /** Stored in SIGNON; not filled by any query of the source. */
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

  /** Stored in PROFILE, filled by the account queries. */
  @Transient
  private String favouriteCategoryId;

  /** Stored in PROFILE, filled by the account queries. */
  @Transient
  private String languagePreference;

  /** Stored in PROFILE, filled by the account queries. */
  @Transient
  private boolean listOption;

  /** Stored in PROFILE, filled by the account queries. */
  @Transient
  private boolean bannerOption;

  /** Stored in BANNERDATA, filled by the account queries. */
  @Transient
  private String bannerName;

  public Account() {
  }

  /** Used by the select new clause of the account queries. */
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

@Entity
@Table(name = "signon", schema = "{{schema}}")
public class Signon implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "username")
  private String username;

  @Column(name = "password")
  private String password;

  public Signon() {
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
@Table(name = "profile", schema = "{{schema}}")
public class Profile implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "userid")
  private String userId;

  @Column(name = "langpref")
  private String languagePreference;

  @Column(name = "favcategory")
  private String favouriteCategoryId;

  @Column(name = "mylistopt")
  private Integer listOption;

  @Column(name = "banneropt")
  private Integer bannerOption;

  public Profile() {
  }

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

@Entity
@Table(name = "bannerdata", schema = "{{schema}}")
public class BannerData implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "favcategory")
  private String favouriteCategoryId;

  @Column(name = "bannername")
  private String bannerName;

  public BannerData() {
  }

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
// Derived from MyBatis JPetStore, Copyright 2010-2026 the original author or authors,
// licensed under the Apache License, Version 2.0. This file was modified from its original.
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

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

  public Category() {
  }

  /** Trims as the setter does, because Hibernate fills the field without calling the setter. */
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
// Derived from MyBatis JPetStore, Copyright 2010-2026 the original author or authors,
// licensed under the Apache License, Version 2.0. This file was modified from its original.
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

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

  public Product() {
  }

  /** Trims as the setter does, because Hibernate fills the field without calling the setter. */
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
// Derived from MyBatis JPetStore, Copyright 2010-2026 the original author or authors,
// licensed under the Apache License, Version 2.0. This file was modified from its original.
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

  /** Nullable in the table; the getter returns 0 for null, as the source does. */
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

  @ManyToOne(fetch = FetchType.LAZY, optional = false)
  @JoinColumn(name = "productid", nullable = false)
  private Product product;

  /** Stored in INVENTORY, filled by getItem only. */
  @Transient
  private int quantity;

  public Item() {
  }

  /** Used by the select new clause of getItem. */
  public Item(String itemId, BigDecimal listPrice, BigDecimal unitCost, Integer supplierId, Product product,
      String status, String attribute1, String attribute2, String attribute3, String attribute4, String attribute5,
      Integer quantity) {
    this.itemId = itemId == null ? null : itemId.trim();
    this.listPrice = listPrice;
    this.unitCost = unitCost;
    this.supplierId = supplierId == null ? Integer.valueOf(0) : supplierId;
    this.product = product;
    this.status = status;
    this.attribute1 = attribute1;
    this.attribute2 = attribute2;
    this.attribute3 = attribute3;
    this.attribute4 = attribute4;
    this.attribute5 = attribute5;
    this.quantity = quantity == null ? 0 : quantity.intValue();
  }

  /** Trims as the setter does, because Hibernate fills the field without calling the setter. */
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

  public int getSupplierId() {
    return supplierId == null ? 0 : supplierId.intValue();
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

FILE: Inventory.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

@Entity
@Table(name = "inventory", schema = "{{schema}}")
public class Inventory implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "itemid")
  private String itemId;

  @Column(name = "qty")
  private int quantity;

  public Inventory() {
  }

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

/** Primary key of LineItem. */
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
// Derived from MyBatis JPetStore, Copyright 2010-2026 the original author or authors,
// licensed under the Apache License, Version 2.0. This file was modified from its original.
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

@Entity
@Table(name = "lineitem", schema = "{{schema}}")
@IdClass(LineItemId.class)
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

  /** Not filled by any query of the source. */
  @Transient
  private Item item;

  /** Calculated from the item and the quantity. */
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
// Derived from MyBatis JPetStore, Copyright 2010-2026 the original author or authors,
// licensed under the Apache License, Version 2.0. This file was modified from its original.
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

@Entity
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

  /** Stored in ORDERSTATUS (several rows per order are possible), filled by the order queries. */
  @Transient
  private String status;

  /** Not filled by any query of the source. */
  @Transient
  private List<LineItem> lineItems = new ArrayList<>();

  public Order() {
  }

  /** Used by the select new clause of the order queries. */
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
    this.orderId = orderId.intValue();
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

/** Primary key of OrderStatus. */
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

@Entity
@Table(name = "orderstatus", schema = "{{schema}}")
@IdClass(OrderStatusId.class)
public class OrderStatus implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "orderid")
  private int orderId;

  @Id
  @Column(name = "linenum")
  private int lineNumber;

  @Column(name = "`timestamp`")
  private LocalDate timestamp;

  @Column(name = "status")
  private String status;

  public OrderStatus() {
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
// Derived from MyBatis JPetStore, Copyright 2010-2026 the original author or authors,
// licensed under the Apache License, Version 2.0. This file was modified from its original.
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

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
      select new org.mybatis.jpetstore.domain.Account(
        s.username,
        a.email,
        a.firstName,
        a.lastName,
        a.status,
        a.address1,
        a.address2,
        a.city,
        a.state,
        a.zip,
        a.country,
        a.phone,
        p.languagePreference,
        p.favouriteCategoryId,
        p.listOption,
        p.bannerOption,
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
  s.username,
  a.email,
  a.firstName,
  a.lastName,
  a.status,
  a.address1,
  a.address2,
  a.city,
  a.state,
  a.zip,
  a.country,
  a.phone,
  p.languagePreference,
  p.favouriteCategoryId,
  p.listOption,
  p.bannerOption,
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
        s.username,
        a.email,
        a.firstName,
        a.lastName,
        a.status,
        a.address1,
        a.address2,
        a.city,
        a.state,
        a.zip,
        a.country,
        a.phone,
        p.languagePreference,
        p.favouriteCategoryId,
        p.listOption,
        p.bannerOption,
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
  s.username,
  a.email,
  a.firstName,
  a.lastName,
  a.status,
  a.address1,
  a.address2,
  a.city,
  a.state,
  a.zip,
  a.country,
  a.phone,
  p.languagePreference,
  p.favouriteCategoryId,
  p.listOption,
  p.bannerOption,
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
        i.itemId,
        i.listPrice,
        i.unitCost,
        i.supplierId,
        p,
        i.status,
        i.attribute1,
        i.attribute2,
        i.attribute3,
        i.attribute4,
        i.attribute5,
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
  i.itemId,
  i.listPrice,
  i.unitCost,
  i.supplierId,
  p,
  i.status,
  i.attribute1,
  i.attribute2,
  i.attribute3,
  i.attribute4,
  i.attribute5,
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
      select v.quantity as value
      from Inventory v
      where v.itemId = :itemId
      """;

  public static Query getInventoryQuantity(EntityManager em, String itemId) {
    // Object[].class makes Hibernate return an array even for a single selected value.
    return em.createQuery(JPQL, Object[].class)
        .setParameter("itemId", itemId);
  }

}
```

FILE: GetInventoryQuantity.jpql | JpqlQuery
```jpql
select v.quantity as value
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
        o.billAddress1,
        o.billAddress2,
        o.billCity,
        o.billCountry,
        o.billState,
        o.billToFirstName,
        o.billToLastName,
        o.billZip,
        o.shipAddress1,
        o.shipAddress2,
        o.shipCity,
        o.shipCountry,
        o.shipState,
        o.shipToFirstName,
        o.shipToLastName,
        o.shipZip,
        o.cardType,
        o.courier,
        o.creditCard,
        o.expiryDate,
        o.locale,
        o.orderDate,
        o.orderId,
        o.totalPrice,
        o.username,
        s.status)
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
  o.billAddress1,
  o.billAddress2,
  o.billCity,
  o.billCountry,
  o.billState,
  o.billToFirstName,
  o.billToLastName,
  o.billZip,
  o.shipAddress1,
  o.shipAddress2,
  o.shipCity,
  o.shipCountry,
  o.shipState,
  o.shipToFirstName,
  o.shipToLastName,
  o.shipZip,
  o.cardType,
  o.courier,
  o.creditCard,
  o.expiryDate,
  o.locale,
  o.orderDate,
  o.orderId,
  o.totalPrice,
  o.username,
  s.status)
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
        o.billAddress1,
        o.billAddress2,
        o.billCity,
        o.billCountry,
        o.billState,
        o.billToFirstName,
        o.billToLastName,
        o.billZip,
        o.shipAddress1,
        o.shipAddress2,
        o.shipCity,
        o.shipCountry,
        o.shipState,
        o.shipToFirstName,
        o.shipToLastName,
        o.shipZip,
        o.cardType,
        o.courier,
        o.creditCard,
        o.expiryDate,
        o.locale,
        o.orderDate,
        o.orderId,
        o.totalPrice,
        o.username,
        s.status)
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
  o.billAddress1,
  o.billAddress2,
  o.billCity,
  o.billCountry,
  o.billState,
  o.billToFirstName,
  o.billToLastName,
  o.billZip,
  o.shipAddress1,
  o.shipAddress2,
  o.shipCity,
  o.shipCountry,
  o.shipState,
  o.shipToFirstName,
  o.shipToLastName,
  o.shipZip,
  o.cardType,
  o.courier,
  o.creditCard,
  o.expiryDate,
  o.locale,
  o.orderDate,
  o.orderId,
  o.totalPrice,
  o.username,
  s.status)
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
    "A system prompt of the interface (Claude Agent SDK / Claude Code) with general instructions and a note on the model's writing speed; not used for the translation, except for the model name and version given in this report",
    "A description of the local environment (working directory, operating system, shell, current date); not used for the translation",
    "The e-mail address of the user, attached automatically by the interface; not used"
  ],
  "assumptions": [
    "The code was neither compiled nor run; it rests on knowledge of Hibernate ORM 7 only.",
    "Account, Order and Item are mapped to ACCOUNT, ORDERS and ITEM. The properties that the source reads from other tables (Account: languagePreference, favouriteCategoryId, listOption, bannerOption, bannerName; Order: status; Item: quantity) are @Transient and are filled by a JPQL constructor expression (select new) in getAccountByUsername, getAccountByUsernameAndPassword, getOrder, getOrdersByUsername and getItem. The rows of these queries are instances of the entity class, but not managed ones, much like the plain objects MyBatis returns.",
    "ORDERSTATUS can hold several rows per order. The constructor expression gives each joined row its own Order instance with its own status; a managed entity keyed by orderId would have shown one status for all of them.",
    "getOrder returns every joined row, although the MyBatis mapper method, which returns a single object, would fail on more than one row.",
    "The entities Signon, Profile, BannerData, Inventory and OrderStatus and the key classes LineItemId and OrderStatusId were added, because the queries read these tables or the keys are composite. The table supplier is not used by any class or query of the input and is not mapped.",
    "Account.username is mapped to ACCOUNT.USERID, but the account queries select SIGNON.USERNAME as the source does, since the two may differ in letter case under the case-insensitive collation.",
    "MyBatis leaves a primitive property at its default for a NULL column: a NULL supplier is read as 0, a NULL mylistopt or banneropt as false. Any non-zero option value is read as true, as the JDBC driver does.",
    "Item.supplierId is held in an Integer field, because the column is nullable; its getter and setter keep the type int.",
    "The setters of Category.categoryId, Product.productId and Item.itemId trim the value in the source, and MyBatis calls them. Hibernate uses field access here, so the getters trim as well.",
    "orderDate stays a LocalDateTime over a date column and is read as midnight of that day.",
    "getOrdersByUsername orders by orderDate only, as the source does; the order of rows with the same date is undefined in both versions.",
    "getInventoryQuantity is created with Object[].class, so that its single value comes back as an Object[].",
    "searchProductList passes the pattern in keywords unchanged; it is assumed that Hibernate renders a plain LIKE without an ESCAPE clause or any change to the pattern, so the T-SQL wildcards, square brackets included, keep their meaning.",
    "getSequence is not in the list of called queries but stands in the input, so it was translated too; its parameter is name, the property that the source reads from its Sequence argument.",
    "The insert and update methods of the mapper interfaces have no SQL statement in the input and were not translated. The mapper interfaces themselves are replaced by the query classes.",
    "Cart and CartItem are not part of the input. The members that need them were left out: the LineItem constructor with a CartItem, Order.initOrder and Order.addLineItem(CartItem).",
    "LineItem.item, LineItem.total, Order.lineItems and Account.password are filled by no query of the source and are @Transient.",
    "The MyBatis <cache/> elements were not translated, because the caller sets the shared cache mode to NONE.",
    "The query classes are in the package of the entity classes, org.mybatis.jpetstore.domain, and are named after their methods with a capital first letter.",
    "The schema name is written without quotes in the mappings, as in the SQL of the input."
  ]
}
```