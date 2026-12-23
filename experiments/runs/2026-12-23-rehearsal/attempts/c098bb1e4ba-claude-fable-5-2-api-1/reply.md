FILE: Account.java | JavaEntity
```java
/*
 *    Copyright 2010-2026 the original author or authors.
 *
 *    Licensed under the Apache License, Version 2.0 (the "License");
 *    you may not use this file except in compliance with the License.
 *    You may obtain a copy of the License at
 *
 *       https://www.apache.org/licenses/LICENSE-2.0
 *
 *    Unless required by applicable law or agreed to in writing, software
 *    distributed under the License is distributed on an "AS IS" BASIS,
 *    WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 *    See the License for the specific language governing permissions and
 *    limitations under the License.
 */

// This file was modified from its original (translated to Hibernate ORM).
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.io.Serializable;

/**
 * The Class Account. Maps the table ACCOUNT; the properties that the source fills from SIGNON, PROFILE and
 * BANNERDATA are transient and are filled by the constructor expression of the account queries.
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

  /**
   * Constructor used by the account queries; the arguments follow the select list of the source query.
   */
  public Account(String username, String email, String firstName, String lastName, String status, String address1,
      String address2, String city, String state, String zip, String country, String phone,
      String languagePreference, String favouriteCategoryId, Boolean listOption, Boolean bannerOption,
      String bannerName) {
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
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * Maps the table SIGNON, which the account queries of the source join.
 */
@Entity
@Table(name = "SIGNON", schema = "{{schema}}")
public class Signon implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "USERNAME")
  private String username;

  @Column(name = "PASSWORD")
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
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * Maps the table PROFILE, which the account queries of the source join.
 */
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
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * Maps the table BANNERDATA, which the account queries of the source join.
 */
@Entity
@Table(name = "BANNERDATA", schema = "{{schema}}")
public class BannerData implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "FAVCATEGORY")
  private String favouriteCategoryId;

  @Column(name = "BANNERNAME")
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
/*
 *    Copyright 2010-2026 the original author or authors.
 *
 *    Licensed under the Apache License, Version 2.0 (the "License");
 *    you may not use this file except in compliance with the License.
 *    You may obtain a copy of the License at
 *
 *       https://www.apache.org/licenses/LICENSE-2.0
 *
 *    Unless required by applicable law or agreed to in writing, software
 *    distributed under the License is distributed on an "AS IS" BASIS,
 *    WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 *    See the License for the specific language governing permissions and
 *    limitations under the License.
 */

// This file was modified from its original (translated to Hibernate ORM).
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * The Class Category.
 */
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

  public Category() {
  }

  /**
   * Gets the category id. The source trims the id in its setter, which MyBatis calls; Hibernate fills the field
   * directly, so the trimming is repeated here.
   */
  public String getCategoryId() {
    return categoryId == null ? null : categoryId.trim();
  }

  public void setCategoryId(String categoryId) {
    this.categoryId = categoryId == null ? null : categoryId.trim();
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
/*
 *    Copyright 2010-2026 the original author or authors.
 *
 *    Licensed under the Apache License, Version 2.0 (the "License");
 *    you may not use this file except in compliance with the License.
 *    You may obtain a copy of the License at
 *
 *       https://www.apache.org/licenses/LICENSE-2.0
 *
 *    Unless required by applicable law or agreed to in writing, software
 *    distributed under the License is distributed on an "AS IS" BASIS,
 *    WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 *    See the License for the specific language governing permissions and
 *    limitations under the License.
 */

// This file was modified from its original (translated to Hibernate ORM).
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * The Class Product.
 */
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

  public Product() {
  }

  /**
   * Gets the product id. The source trims the id in its setter, which MyBatis calls; Hibernate fills the field
   * directly, so the trimming is repeated here.
   */
  public String getProductId() {
    return productId == null ? null : productId.trim();
  }

  public void setProductId(String productId) {
    this.productId = productId == null ? null : productId.trim();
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
/*
 *    Copyright 2010-2026 the original author or authors.
 *
 *    Licensed under the Apache License, Version 2.0 (the "License");
 *    you may not use this file except in compliance with the License.
 *    You may obtain a copy of the License at
 *
 *       https://www.apache.org/licenses/LICENSE-2.0
 *
 *    Unless required by applicable law or agreed to in writing, software
 *    distributed under the License is distributed on an "AS IS" BASIS,
 *    WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 *    See the License for the specific language governing permissions and
 *    limitations under the License.
 */

// This file was modified from its original (translated to Hibernate ORM).
package Shop;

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
 * The Class Item. Maps the table ITEM; the quantity comes from INVENTORY and is filled by the constructor
 * expression of the query getItem.
 */
@Entity
@Table(name = "ITEM", schema = "{{schema}}")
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
  private Integer supplierId;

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

  @ManyToOne(fetch = FetchType.LAZY)
  @JoinColumn(name = "PRODUCTID")
  private Product product;

  @Transient
  private int quantity;

  public Item() {
  }

  /**
   * Constructor used by the query getItemListByProduct; the arguments follow the select list of the source query.
   * As MyBatis does, a null column leaves the property at its default.
   */
  public Item(String itemId, BigDecimal listPrice, BigDecimal unitCost, Integer supplierId, String productId,
      String productName, String productDescription, String productCategoryId, String status, String attribute1,
      String attribute2, String attribute3, String attribute4, String attribute5) {
    if (itemId != null) {
      setItemId(itemId);
    }
    this.listPrice = listPrice;
    this.unitCost = unitCost;
    this.supplierId = supplierId == null ? Integer.valueOf(0) : supplierId;
    if (productId != null || productName != null || productDescription != null || productCategoryId != null) {
      Product nested = new Product();
      if (productId != null) {
        nested.setProductId(productId);
      }
      if (productName != null) {
        nested.setName(productName);
      }
      if (productDescription != null) {
        nested.setDescription(productDescription);
      }
      if (productCategoryId != null) {
        nested.setCategoryId(productCategoryId);
      }
      this.product = nested;
    }
    this.status = status;
    this.attribute1 = attribute1;
    this.attribute2 = attribute2;
    this.attribute3 = attribute3;
    this.attribute4 = attribute4;
    this.attribute5 = attribute5;
  }

  /**
   * Constructor used by the query getItem; the arguments follow the select list of the source query.
   */
  public Item(String itemId, BigDecimal listPrice, BigDecimal unitCost, Integer supplierId, String productId,
      String productName, String productDescription, String productCategoryId, String status, String attribute1,
      String attribute2, String attribute3, String attribute4, String attribute5, Integer quantity) {
    this(itemId, listPrice, unitCost, supplierId, productId, productName, productDescription, productCategoryId,
        status, attribute1, attribute2, attribute3, attribute4, attribute5);
    this.quantity = quantity == null ? 0 : quantity.intValue();
  }

  public String getItemId() {
    return itemId == null ? null : itemId.trim();
  }

  public void setItemId(String itemId) {
    this.itemId = itemId == null ? null : itemId.trim();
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
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * Maps the table INVENTORY, which the item queries of the source read.
 */
@Entity
@Table(name = "INVENTORY", schema = "{{schema}}")
public class Inventory implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "ITEMID")
  private String itemId;

  @Column(name = "QTY")
  private Integer quantity;

  public Inventory() {
  }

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

FILE: LineItem.java | JavaEntity
```java
/*
 *    Copyright 2010-2026 the original author or authors.
 *
 *    Licensed under the Apache License, Version 2.0 (the "License");
 *    you may not use this file except in compliance with the License.
 *    You may obtain a copy of the License at
 *
 *       https://www.apache.org/licenses/LICENSE-2.0
 *
 *    Unless required by applicable law or agreed to in writing, software
 *    distributed under the License is distributed on an "AS IS" BASIS,
 *    WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 *    See the License for the specific language governing permissions and
 *    limitations under the License.
 */

// This file was modified from its original (translated to Hibernate ORM).
package Shop;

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
  private Integer quantity;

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
    return quantity == null ? 0 : quantity.intValue();
  }

  public void setQuantity(int quantity) {
    this.quantity = quantity;
    calculateTotal();
  }

  private void calculateTotal() {
    total = Optional.ofNullable(item).map(Item::getListPrice).map(v -> v.multiply(new BigDecimal(getQuantity())))
        .orElse(null);
  }

}
```

FILE: LineItemId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

/**
 * The id class of LineItem: the primary key of LINEITEM is (ORDERID, LINENUM).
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
    return 31 * orderId + lineNumber;
  }

}
```

FILE: Order.java | JavaEntity
```java
/*
 *    Copyright 2010-2026 the original author or authors.
 *
 *    Licensed under the Apache License, Version 2.0 (the "License");
 *    you may not use this file except in compliance with the License.
 *    You may obtain a copy of the License at
 *
 *       https://www.apache.org/licenses/LICENSE-2.0
 *
 *    Unless required by applicable law or agreed to in writing, software
 *    distributed under the License is distributed on an "AS IS" BASIS,
 *    WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 *    See the License for the specific language governing permissions and
 *    limitations under the License.
 */

// This file was modified from its original (translated to Hibernate ORM).
package Shop;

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
 * The Class Order. Maps the table ORDERS; the status comes from ORDERSTATUS and is filled by the constructor
 * expression of the order queries.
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

  /**
   * Constructor used by the order queries; the arguments follow the select list of the source query.
   */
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
    if (orderId != null) {
      this.orderId = orderId.intValue();
    }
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

FILE: OrderStatus.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * Maps the table ORDERSTATUS, which the order queries of the source join.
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
  @Column(name = "LINENUM")
  private int lineNumber;

  @Column(name = "STATUS")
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

  public String getStatus() {
    return status;
  }

  public void setStatus(String status) {
    this.status = status;
  }

}
```

FILE: OrderStatusId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

/**
 * The id class of OrderStatus: the primary key of ORDERSTATUS is (ORDERID, LINENUM).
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
    return 31 * orderId + lineNumber;
  }

}
```

FILE: Sequence.java | JavaEntity
```java
/*
 *    Copyright 2010-2026 the original author or authors.
 *
 *    Licensed under the Apache License, Version 2.0 (the "License");
 *    you may not use this file except in compliance with the License.
 *    You may obtain a copy of the License at
 *
 *       https://www.apache.org/licenses/LICENSE-2.0
 *
 *    Unless required by applicable law or agreed to in writing, software
 *    distributed under the License is distributed on an "AS IS" BASIS,
 *    WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 *    See the License for the specific language governing permissions and
 *    limitations under the License.
 */

// This file was modified from its original (translated to Hibernate ORM).
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * The Class Sequence.
 */
@Entity
@Table(name = "SEQUENCE", schema = "{{schema}}")
public class Sequence implements Serializable {

  private static final long serialVersionUID = 8278780133180137281L;

  @Id
  @Column(name = "NAME")
  private String name;

  @Column(name = "NEXTID")
  private Integer nextId;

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
    return nextId == null ? 0 : nextId.intValue();
  }

  public void setNextId(int nextId) {
    this.nextId = nextId;
  }

}
```

FILE: GetAccountByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsername {

  public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
    String jpql = "select new Shop.Account(s.username, a.email, a.firstName, a.lastName, a.status, a.address1, "
        + "a.address2, a.city, a.state, a.zip, a.country, a.phone, p.languagePreference, p.favouriteCategoryId, "
        + "p.listOption, p.bannerOption, b.bannerName) "
        + "from Account a "
        + "join Signon s on s.username = a.username "
        + "join Profile p on p.userId = a.username "
        + "join BannerData b on p.favouriteCategoryId = b.favouriteCategoryId "
        + "where a.username = :username";
    TypedQuery<Account> query = em.createQuery(jpql, Account.class);
    query.setParameter("username", username);
    return query;
  }

}
```

FILE: GetAccountByUsername.jpql | JpqlQuery
```jpql
select new Shop.Account(s.username, a.email, a.firstName, a.lastName, a.status, a.address1, a.address2, a.city, a.state, a.zip, a.country, a.phone, p.languagePreference, p.favouriteCategoryId, p.listOption, p.bannerOption, b.bannerName) from Account a join Signon s on s.username = a.username join Profile p on p.userId = a.username join BannerData b on p.favouriteCategoryId = b.favouriteCategoryId where a.username = :username
```

FILE: GetAccountByUsernameAndPassword.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsernameAndPassword {

  public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username,
      String password) {
    String jpql = "select new Shop.Account(s.username, a.email, a.firstName, a.lastName, a.status, a.address1, "
        + "a.address2, a.city, a.state, a.zip, a.country, a.phone, p.languagePreference, p.favouriteCategoryId, "
        + "p.listOption, p.bannerOption, b.bannerName) "
        + "from Account a "
        + "join Signon s on s.username = a.username "
        + "join Profile p on p.userId = a.username "
        + "join BannerData b on p.favouriteCategoryId = b.favouriteCategoryId "
        + "where a.username = :username and s.password = :password";
    TypedQuery<Account> query = em.createQuery(jpql, Account.class);
    query.setParameter("username", username);
    query.setParameter("password", password);
    return query;
  }

}
```

FILE: GetAccountByUsernameAndPassword.jpql | JpqlQuery
```jpql
select new Shop.Account(s.username, a.email, a.firstName, a.lastName, a.status, a.address1, a.address2, a.city, a.state, a.zip, a.country, a.phone, p.languagePreference, p.favouriteCategoryId, p.listOption, p.bannerOption, b.bannerName) from Account a join Signon s on s.username = a.username join Profile p on p.userId = a.username join BannerData b on p.favouriteCategoryId = b.favouriteCategoryId where a.username = :username and s.password = :password
```

FILE: GetCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategory {

  public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
    String jpql = "select c from Category c where c.categoryId = :categoryId";
    TypedQuery<Category> query = em.createQuery(jpql, Category.class);
    query.setParameter("categoryId", categoryId);
    return query;
  }

}
```

FILE: GetCategory.jpql | JpqlQuery
```jpql
select c from Category c where c.categoryId = :categoryId
```

FILE: GetCategoryList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategoryList {

  public static TypedQuery<Category> getCategoryList(EntityManager em) {
    String jpql = "select c from Category c";
    TypedQuery<Category> query = em.createQuery(jpql, Category.class);
    return query;
  }

}
```

FILE: GetCategoryList.jpql | JpqlQuery
```jpql
select c from Category c
```

FILE: GetItemListByProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItemListByProduct {

  public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
    String jpql = "select new Shop.Item(i.itemId, i.listPrice, i.unitCost, i.supplierId, i.product.productId, "
        + "p.name, p.description, p.categoryId, i.status, i.attribute1, i.attribute2, i.attribute3, "
        + "i.attribute4, i.attribute5) "
        + "from Item i "
        + "join Product p on p.productId = i.product.productId "
        + "where i.product.productId = :productId";
    TypedQuery<Item> query = em.createQuery(jpql, Item.class);
    query.setParameter("productId", productId);
    return query;
  }

}
```

FILE: GetItemListByProduct.jpql | JpqlQuery
```jpql
select new Shop.Item(i.itemId, i.listPrice, i.unitCost, i.supplierId, i.product.productId, p.name, p.description, p.categoryId, i.status, i.attribute1, i.attribute2, i.attribute3, i.attribute4, i.attribute5) from Item i join Product p on p.productId = i.product.productId where i.product.productId = :productId
```

FILE: GetItem.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItem {

  public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
    String jpql = "select new Shop.Item(i.itemId, i.listPrice, i.unitCost, i.supplierId, i.product.productId, "
        + "p.name, p.description, p.categoryId, i.status, i.attribute1, i.attribute2, i.attribute3, "
        + "i.attribute4, i.attribute5, v.quantity) "
        + "from Item i "
        + "join Inventory v on i.itemId = v.itemId "
        + "join Product p on p.productId = i.product.productId "
        + "where i.itemId = :itemId";
    TypedQuery<Item> query = em.createQuery(jpql, Item.class);
    query.setParameter("itemId", itemId);
    return query;
  }

}
```

FILE: GetItem.jpql | JpqlQuery
```jpql
select new Shop.Item(i.itemId, i.listPrice, i.unitCost, i.supplierId, i.product.productId, p.name, p.description, p.categoryId, i.status, i.attribute1, i.attribute2, i.attribute3, i.attribute4, i.attribute5, v.quantity) from Item i join Inventory v on i.itemId = v.itemId join Product p on p.productId = i.product.productId where i.itemId = :itemId
```

FILE: GetInventoryQuantity.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetInventoryQuantity {

  public static Query getInventoryQuantity(EntityManager em, String itemId) {
    String jpql = "select v.quantity from Inventory v where v.itemId = :itemId";
    // Object[].class makes every row an Object[] of one element, also with a single select item.
    Query query = em.createQuery(jpql, Object[].class);
    query.setParameter("itemId", itemId);
    return query;
  }

}
```

FILE: GetInventoryQuantity.jpql | JpqlQuery
```jpql
select v.quantity from Inventory v where v.itemId = :itemId
```

FILE: GetLineItemsByOrderId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetLineItemsByOrderId {

  public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
    String jpql = "select l from LineItem l where l.orderId = :orderId";
    TypedQuery<LineItem> query = em.createQuery(jpql, LineItem.class);
    query.setParameter("orderId", orderId);
    return query;
  }

}
```

FILE: GetLineItemsByOrderId.jpql | JpqlQuery
```jpql
select l from LineItem l where l.orderId = :orderId
```

FILE: GetOrder.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrder {

  public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
    String jpql = "select new Shop.Order(o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState, "
        + "o.billToFirstName, o.billToLastName, o.billZip, o.shipAddress1, o.shipAddress2, o.shipCity, "
        + "o.shipCountry, o.shipState, o.shipToFirstName, o.shipToLastName, o.shipZip, o.cardType, o.courier, "
        + "o.creditCard, o.expiryDate, o.locale, o.orderDate, o.orderId, o.totalPrice, o.username, os.status) "
        + "from Order o "
        + "join OrderStatus os on o.orderId = os.orderId "
        + "where o.orderId = :orderId";
    TypedQuery<Order> query = em.createQuery(jpql, Order.class);
    query.setParameter("orderId", orderId);
    return query;
  }

}
```

FILE: GetOrder.jpql | JpqlQuery
```jpql
select new Shop.Order(o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState, o.billToFirstName, o.billToLastName, o.billZip, o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState, o.shipToFirstName, o.shipToLastName, o.shipZip, o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale, o.orderDate, o.orderId, o.totalPrice, o.username, os.status) from Order o join OrderStatus os on o.orderId = os.orderId where o.orderId = :orderId
```

FILE: GetOrdersByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrdersByUsername {

  public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
    String jpql = "select new Shop.Order(o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState, "
        + "o.billToFirstName, o.billToLastName, o.billZip, o.shipAddress1, o.shipAddress2, o.shipCity, "
        + "o.shipCountry, o.shipState, o.shipToFirstName, o.shipToLastName, o.shipZip, o.cardType, o.courier, "
        + "o.creditCard, o.expiryDate, o.locale, o.orderDate, o.orderId, o.totalPrice, o.username, os.status) "
        + "from Order o "
        + "join OrderStatus os on o.orderId = os.orderId "
        + "where o.username = :username "
        + "order by o.orderDate";
    TypedQuery<Order> query = em.createQuery(jpql, Order.class);
    query.setParameter("username", username);
    return query;
  }

}
```

FILE: GetOrdersByUsername.jpql | JpqlQuery
```jpql
select new Shop.Order(o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState, o.billToFirstName, o.billToLastName, o.billZip, o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState, o.shipToFirstName, o.shipToLastName, o.shipZip, o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale, o.orderDate, o.orderId, o.totalPrice, o.username, os.status) from Order o join OrderStatus os on o.orderId = os.orderId where o.username = :username order by o.orderDate
```

FILE: GetProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProduct {

  public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
    String jpql = "select p from Product p where p.productId = :productId";
    TypedQuery<Product> query = em.createQuery(jpql, Product.class);
    query.setParameter("productId", productId);
    return query;
  }

}
```

FILE: GetProduct.jpql | JpqlQuery
```jpql
select p from Product p where p.productId = :productId
```

FILE: GetProductListByCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProductListByCategory {

  public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
    String jpql = "select p from Product p where p.categoryId = :categoryId";
    TypedQuery<Product> query = em.createQuery(jpql, Product.class);
    query.setParameter("categoryId", categoryId);
    return query;
  }

}
```

FILE: GetProductListByCategory.jpql | JpqlQuery
```jpql
select p from Product p where p.categoryId = :categoryId
```

FILE: SearchProductList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class SearchProductList {

  public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
    String jpql = "select p from Product p where lower(p.name) like :keywords";
    TypedQuery<Product> query = em.createQuery(jpql, Product.class);
    query.setParameter("keywords", keywords);
    return query;
  }

}
```

FILE: SearchProductList.jpql | JpqlQuery
```jpql
select p from Product p where lower(p.name) like :keywords
```

FILE: GetSequence.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetSequence {

  public static TypedQuery<Sequence> getSequence(EntityManager em, String name) {
    String jpql = "select s from Sequence s where s.name = :name";
    TypedQuery<Sequence> query = em.createQuery(jpql, Sequence.class);
    query.setParameter("name", name);
    return query;
  }

}
```

FILE: GetSequence.jpql | JpqlQuery
```jpql
select s from Sequence s where s.name = :name
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not known to the model",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Nothing was compiled or run; the code is written from knowledge of Hibernate ORM 6.x/7.x and is assumed to behave the same under 7.4.5.Final.",
    "The tables are assumed to have the keys of the jPetStore schema: ACCOUNT(USERID), SIGNON(USERNAME), PROFILE(USERID), BANNERDATA(FAVCATEGORY), CATEGORY(CATID), PRODUCT(PRODUCTID), ITEM(ITEMID), INVENTORY(ITEMID), ORDERS(ORDERID), ORDERSTATUS(ORDERID, LINENUM), LINEITEM(ORDERID, LINENUM), SEQUENCE(NAME).",
    "Every table read by the input has one entity. Signon, Profile, BannerData, Inventory and OrderStatus are new entity classes for the tables that the source only joins. LineItemId and OrderStatusId are id classes for @IdClass; they carry the role JavaEntity because no other role fits, although they are not annotated with @Entity.",
    "The queries over several tables (both account queries, both item queries, both order queries) are JPQL constructor expressions (select new Shop.X(...)) over explicit inner entity joins that mirror the joins of the source SQL. This keeps the inner-join semantics and the row count exactly, for example several ORDERSTATUS rows for one order give several rows with different status. Their rows are instances of the entity classes Account, Item and Order, but they are not managed by the persistence context.",
    "Properties that the source fills from a joined table are @Transient on the entity and are set by the constructor: Account.password, languagePreference, favouriteCategoryId, listOption, bannerOption, bannerName; Item.quantity; Order.status. If the caller reads properties through the JPA metamodel instead of getters or fields, these would not be found.",
    "Account.username is mapped to ACCOUNT.USERID (used in the where clause as the source does); in the returned rows it holds SIGNON.USERNAME, as the source selects it.",
    "Item.product is mapped as a lazy @ManyToOne on ITEM.PRODUCTID; in the item queries the constructor builds a nested Product from the selected columns, as MyBatis does for the product.* aliases.",
    "MyBatis leaves a property at its default when the column is NULL. This is reproduced: the constructors turn a NULL number or boolean into 0 or false, and nullable or possibly nullable numeric columns of managed entities (LineItem.quantity, Sequence.nextId, Item.supplierId) are held in wrapper-typed fields with getters that return 0 for NULL. The getter and setter types stay as in the source.",
    "The source setters setCategoryId, setProductId and setItemId trim the value and MyBatis calls them. Hibernate uses field access here, so the trim is repeated in the getters of Category, Product and Item (and applied by the constructors of Item). The caller is assumed to read properties through getters; for managed Category and Product rows the raw field is untrimmed.",
    "PROFILE.MYLISTOPT and PROFILE.BANNEROPT are mapped as Boolean, so that Hibernate reads them with ResultSet.getBoolean, as the BooleanTypeHandler of MyBatis does for the boolean properties of Account.",
    "ORDERS.ORDERDATE is mapped as LocalDateTime as in the source; whatever date or datetime type the column has, it is assumed to be readable as a timestamp.",
    "getInventoryQuantity returns Query built with em.createQuery(jpql, Object[].class), so that each row is an Object[] of one element even though only one item is selected; the alias 'value' of the source is not kept, because the row is read by position.",
    "getOrdersByUsername keeps only ORDER BY ORDERDATE as the source does; rows with equal ORDERDATE have no defined order in the source or in the translation.",
    "getSequence is translated although the caller does not list it; its parameter is the String name (the #{name} property of the Sequence parameter object of the source).",
    "Query classes are named in PascalCase after the query (GetAccountByUsername and so on), each with one public static method named exactly like the source query.",
    "The mapper interfaces and XML files are translated into the query files. The insert and update methods of the interfaces have no statement in the input XML and are not translated. The <cache/> elements are not translated (the caller uses shared cache mode NONE).",
    "The methods and the constructor that depend on Cart and CartItem (Order.initOrder, Order.addLineItem(CartItem), LineItem(int, CartItem)) are removed, because these classes are not part of the input and the files would not compile. LineItem.item, LineItem.total and Order.lineItems are @Transient, because no query of the input fills them.",
    "Columns that no query of the input reads are not mapped (for example ORDERSTATUS.TIMESTAMP); the table SUPPLIER is not mapped.",
    "No native SQL is used, so there is no file of role SqlQuery."
  ]
}
```