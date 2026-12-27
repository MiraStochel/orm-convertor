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

// This file was modified from its original.
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.io.Serializable;

/**
 * The Class Account. Mapped to the table ACCOUNT; the values of SIGNON, PROFILE and BANNERDATA are carried in
 * transient properties that the account queries fill through the constructor.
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
   * Used by the account queries: one instance per row of the join ACCOUNT - SIGNON - PROFILE - BANNERDATA.
   */
  public Account(String username, String email, String firstName, String lastName, String status, String address1,
      String address2, String city, String state, String zip, String country, String phone,
      String languagePreference, String favouriteCategoryId, Integer listOption, Integer bannerOption,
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

  public boolean getListOption() {
    return listOption;
  }

  public void setListOption(boolean listOption) {
    this.listOption = listOption;
  }

  public boolean isBannerOption() {
    return bannerOption;
  }

  public boolean getBannerOption() {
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
 * Maps the table SIGNON, which the account queries join.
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
 * Maps the table PROFILE, which the account queries join.
 */
@Entity
@Table(name = "PROFILE", schema = "{{schema}}")
public class Profile implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "USERID")
  private String username;

  @Column(name = "LANGPREF")
  private String languagePreference;

  @Column(name = "FAVCATEGORY")
  private String favouriteCategoryId;

  @Column(name = "MYLISTOPT")
  private Integer listOption;

  @Column(name = "BANNEROPT")
  private Integer bannerOption;

  public Profile() {
  }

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
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * Maps the table BANNERDATA, which the account queries join.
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

// This file was modified from its original.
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
   * Used by the category queries; trims the id as the setter of the source does.
   */
  public Category(String categoryId, String name, String description) {
    this.categoryId = categoryId == null ? null : categoryId.trim();
    this.name = name;
    this.description = description;
  }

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

// This file was modified from its original.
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
   * Used by the product queries; trims the id as the setter of the source does.
   */
  public Product(String productId, String name, String description, String categoryId) {
    this.productId = productId == null ? null : productId.trim();
    this.name = name;
    this.description = description;
    this.categoryId = categoryId;
  }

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

// This file was modified from its original.
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.io.Serializable;
import java.math.BigDecimal;

/**
 * The Class Item. Mapped to the table ITEM; the product and the quantity of INVENTORY are transient and filled by
 * the item queries through the constructors.
 */
@Entity
@Table(name = "ITEM", schema = "{{schema}}")
public class Item implements Serializable {

  private static final long serialVersionUID = -2159121673445254631L;

  @Id
  @Column(name = "ITEMID")
  private String itemId;

  @Column(name = "PRODUCTID")
  private String productId;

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

  @Transient
  private Product product;

  @Transient
  private int quantity;

  public Item() {
  }

  /**
   * Used by getItemListByProduct: one instance per row of the join ITEM - PRODUCT.
   */
  public Item(String itemId, BigDecimal listPrice, BigDecimal unitCost, Integer supplierId, String productId,
      String productName, String productDescription, String productCategoryId, String status, String attribute1,
      String attribute2, String attribute3, String attribute4, String attribute5) {
    this.itemId = itemId == null ? null : itemId.trim();
    this.listPrice = listPrice;
    this.unitCost = unitCost;
    this.supplierId = supplierId == null ? Integer.valueOf(0) : supplierId;
    this.productId = productId;
    this.status = status;
    this.attribute1 = attribute1;
    this.attribute2 = attribute2;
    this.attribute3 = attribute3;
    this.attribute4 = attribute4;
    this.attribute5 = attribute5;
    if (productId != null || productName != null || productDescription != null || productCategoryId != null) {
      Product nested = new Product();
      if (productId != null) {
        nested.setProductId(productId);
      }
      nested.setName(productName);
      nested.setDescription(productDescription);
      nested.setCategoryId(productCategoryId);
      this.product = nested;
    }
  }

  /**
   * Used by getItem: one instance per row of the join ITEM - INVENTORY - PRODUCT.
   */
  public Item(String itemId, BigDecimal listPrice, BigDecimal unitCost, Integer supplierId, String productId,
      String productName, String productDescription, String productCategoryId, String status, String attribute1,
      String attribute2, String attribute3, String attribute4, String attribute5, Integer quantity) {
    this(itemId, listPrice, unitCost, supplierId, productId, productName, productDescription, productCategoryId,
        status, attribute1, attribute2, attribute3, attribute4, attribute5);
    this.quantity = quantity == null ? 0 : quantity.intValue();
  }

  public String getItemId() {
    return itemId;
  }

  public void setItemId(String itemId) {
    this.itemId = itemId.trim();
  }

  public String getProductId() {
    return productId;
  }

  public void setProductId(String productId) {
    this.productId = productId;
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
 * Maps the table INVENTORY, which getItem joins and getInventoryQuantity reads.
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

FILE: LineItemId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

/**
 * The id class of LineItem: the key (ORDERID, LINENUM) of the table LINEITEM.
 */
public class LineItemId implements Serializable {

  private static final long serialVersionUID = 1L;

  private Integer orderId;

  private Integer lineNumber;

  public LineItemId() {
  }

  public LineItemId(Integer orderId, Integer lineNumber) {
    this.orderId = orderId;
    this.lineNumber = lineNumber;
  }

  public Integer getOrderId() {
    return orderId;
  }

  public void setOrderId(Integer orderId) {
    this.orderId = orderId;
  }

  public Integer getLineNumber() {
    return lineNumber;
  }

  public void setLineNumber(Integer lineNumber) {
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
    return Objects.equals(orderId, that.orderId) && Objects.equals(lineNumber, that.lineNumber);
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

// This file was modified from its original.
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
  private Integer orderId;

  @Id
  @Column(name = "LINENUM")
  private Integer lineNumber;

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

  /**
   * Used by getLineItemsByOrderId: one instance per row of LINEITEM.
   */
  public LineItem(Integer orderId, Integer lineNumber, String itemId, Integer quantity, BigDecimal unitPrice) {
    this.orderId = orderId == null ? Integer.valueOf(0) : orderId;
    this.lineNumber = lineNumber == null ? Integer.valueOf(0) : lineNumber;
    this.itemId = itemId;
    this.quantity = quantity == null ? Integer.valueOf(0) : quantity;
    this.unitPrice = unitPrice;
    calculateTotal();
  }

  public int getOrderId() {
    return orderId == null ? 0 : orderId.intValue();
  }

  public void setOrderId(int orderId) {
    this.orderId = orderId;
  }

  public int getLineNumber() {
    return lineNumber == null ? 0 : lineNumber.intValue();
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
    total = Optional.ofNullable(item).map(Item::getListPrice)
        .map(v -> v.multiply(new BigDecimal(getQuantity()))).orElse(null);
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

// This file was modified from its original.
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
 * The Class Order. Mapped to the table ORDERS; the status of ORDERSTATUS is transient and filled by the order
 * queries through the constructor.
 */
@Entity
@Table(name = "ORDERS", schema = "{{schema}}")
public class Order implements Serializable {

  private static final long serialVersionUID = 6321792448424424931L;

  @Id
  @Column(name = "ORDERID")
  private Integer orderId;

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
   * Used by the order queries: one instance per row of the join ORDERS - ORDERSTATUS.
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
    this.orderId = orderId == null ? Integer.valueOf(0) : orderId;
    this.totalPrice = totalPrice;
    this.username = username;
    this.status = status;
  }

  public int getOrderId() {
    return orderId == null ? 0 : orderId.intValue();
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

FILE: OrderStatusId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

/**
 * The id class of OrderStatus: the key (ORDERID, LINENUM) of the table ORDERSTATUS.
 */
public class OrderStatusId implements Serializable {

  private static final long serialVersionUID = 1L;

  private Integer orderId;

  private Integer lineNumber;

  public OrderStatusId() {
  }

  public OrderStatusId(Integer orderId, Integer lineNumber) {
    this.orderId = orderId;
    this.lineNumber = lineNumber;
  }

  public Integer getOrderId() {
    return orderId;
  }

  public void setOrderId(Integer orderId) {
    this.orderId = orderId;
  }

  public Integer getLineNumber() {
    return lineNumber;
  }

  public void setLineNumber(Integer lineNumber) {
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
    return Objects.equals(orderId, that.orderId) && Objects.equals(lineNumber, that.lineNumber);
  }

  @Override
  public int hashCode() {
    return Objects.hash(orderId, lineNumber);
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
import java.time.LocalDateTime;

/**
 * Maps the table ORDERSTATUS, which the order queries join.
 */
@Entity
@Table(name = "ORDERSTATUS", schema = "{{schema}}")
@IdClass(OrderStatusId.class)
public class OrderStatus implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "ORDERID")
  private Integer orderId;

  @Id
  @Column(name = "LINENUM")
  private Integer lineNumber;

  @Column(name = "TIMESTAMP")
  private LocalDateTime timestamp;

  @Column(name = "STATUS")
  private String status;

  public OrderStatus() {
  }

  public Integer getOrderId() {
    return orderId;
  }

  public void setOrderId(Integer orderId) {
    this.orderId = orderId;
  }

  public Integer getLineNumber() {
    return lineNumber;
  }

  public void setLineNumber(Integer lineNumber) {
    this.lineNumber = lineNumber;
  }

  public LocalDateTime getTimestamp() {
    return timestamp;
  }

  public void setTimestamp(LocalDateTime timestamp) {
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

// This file was modified from its original.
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

  /**
   * Used by getSequence: one instance per row of SEQUENCE.
   */
  public Sequence(String name, Integer nextId) {
    this.name = name;
    this.nextId = nextId == null ? Integer.valueOf(0) : nextId;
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

// This file was modified from its original.
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsername {

  public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
    String jpql = "SELECT NEW Shop.Account(sgn.username, acc.email, acc.firstName, acc.lastName, acc.status, "
        + "acc.address1, acc.address2, acc.city, acc.state, acc.zip, acc.country, acc.phone, "
        + "prf.languagePreference, prf.favouriteCategoryId, prf.listOption, prf.bannerOption, bnr.bannerName) "
        + "FROM Account acc, Signon sgn, Profile prf, BannerData bnr "
        + "WHERE sgn.username = acc.username AND prf.username = acc.username "
        + "AND prf.favouriteCategoryId = bnr.favouriteCategoryId AND acc.username = :username";
    TypedQuery<Account> query = em.createQuery(jpql, Account.class);
    query.setParameter("username", username);
    return query;
  }

}
```

FILE: GetAccountByUsername.jpql | JpqlQuery
```
SELECT NEW Shop.Account(sgn.username, acc.email, acc.firstName, acc.lastName, acc.status, acc.address1, acc.address2, acc.city, acc.state, acc.zip, acc.country, acc.phone, prf.languagePreference, prf.favouriteCategoryId, prf.listOption, prf.bannerOption, bnr.bannerName) FROM Account acc, Signon sgn, Profile prf, BannerData bnr WHERE sgn.username = acc.username AND prf.username = acc.username AND prf.favouriteCategoryId = bnr.favouriteCategoryId AND acc.username = :username
```

FILE: GetAccountByUsernameAndPassword.java | JavaQuery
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

// This file was modified from its original.
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsernameAndPassword {

  public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username,
      String password) {
    String jpql = "SELECT NEW Shop.Account(sgn.username, acc.email, acc.firstName, acc.lastName, acc.status, "
        + "acc.address1, acc.address2, acc.city, acc.state, acc.zip, acc.country, acc.phone, "
        + "prf.languagePreference, prf.favouriteCategoryId, prf.listOption, prf.bannerOption, bnr.bannerName) "
        + "FROM Account acc, Signon sgn, Profile prf, BannerData bnr "
        + "WHERE sgn.username = acc.username AND prf.username = acc.username "
        + "AND prf.favouriteCategoryId = bnr.favouriteCategoryId AND acc.username = :username "
        + "AND sgn.password = :password";
    TypedQuery<Account> query = em.createQuery(jpql, Account.class);
    query.setParameter("username", username);
    query.setParameter("password", password);
    return query;
  }

}
```

FILE: GetAccountByUsernameAndPassword.jpql | JpqlQuery
```
SELECT NEW Shop.Account(sgn.username, acc.email, acc.firstName, acc.lastName, acc.status, acc.address1, acc.address2, acc.city, acc.state, acc.zip, acc.country, acc.phone, prf.languagePreference, prf.favouriteCategoryId, prf.listOption, prf.bannerOption, bnr.bannerName) FROM Account acc, Signon sgn, Profile prf, BannerData bnr WHERE sgn.username = acc.username AND prf.username = acc.username AND prf.favouriteCategoryId = bnr.favouriteCategoryId AND acc.username = :username AND sgn.password = :password
```

FILE: GetCategory.java | JavaQuery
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

// This file was modified from its original.
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategory {

  public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
    String jpql = "SELECT NEW Shop.Category(cat.categoryId, cat.name, cat.description) "
        + "FROM Category cat WHERE cat.categoryId = :categoryId";
    TypedQuery<Category> query = em.createQuery(jpql, Category.class);
    query.setParameter("categoryId", categoryId);
    return query;
  }

}
```

FILE: GetCategory.jpql | JpqlQuery
```
SELECT NEW Shop.Category(cat.categoryId, cat.name, cat.description) FROM Category cat WHERE cat.categoryId = :categoryId
```

FILE: GetCategoryList.java | JavaQuery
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

// This file was modified from its original.
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategoryList {

  public static TypedQuery<Category> getCategoryList(EntityManager em) {
    String jpql = "SELECT NEW Shop.Category(cat.categoryId, cat.name, cat.description) FROM Category cat";
    TypedQuery<Category> query = em.createQuery(jpql, Category.class);
    return query;
  }

}
```

FILE: GetCategoryList.jpql | JpqlQuery
```
SELECT NEW Shop.Category(cat.categoryId, cat.name, cat.description) FROM Category cat
```

FILE: GetItemListByProduct.java | JavaQuery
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

// This file was modified from its original.
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItemListByProduct {

  public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
    String jpql = "SELECT NEW Shop.Item(itm.itemId, itm.listPrice, itm.unitCost, itm.supplierId, itm.productId, "
        + "prd.name, prd.description, prd.categoryId, itm.status, itm.attribute1, itm.attribute2, "
        + "itm.attribute3, itm.attribute4, itm.attribute5) "
        + "FROM Item itm, Product prd "
        + "WHERE prd.productId = itm.productId AND itm.productId = :productId";
    TypedQuery<Item> query = em.createQuery(jpql, Item.class);
    query.setParameter("productId", productId);
    return query;
  }

}
```

FILE: GetItemListByProduct.jpql | JpqlQuery
```
SELECT NEW Shop.Item(itm.itemId, itm.listPrice, itm.unitCost, itm.supplierId, itm.productId, prd.name, prd.description, prd.categoryId, itm.status, itm.attribute1, itm.attribute2, itm.attribute3, itm.attribute4, itm.attribute5) FROM Item itm, Product prd WHERE prd.productId = itm.productId AND itm.productId = :productId
```

FILE: GetItem.java | JavaQuery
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

// This file was modified from its original.
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItem {

  public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
    String jpql = "SELECT NEW Shop.Item(itm.itemId, itm.listPrice, itm.unitCost, itm.supplierId, itm.productId, "
        + "prd.name, prd.description, prd.categoryId, itm.status, itm.attribute1, itm.attribute2, "
        + "itm.attribute3, itm.attribute4, itm.attribute5, inv.quantity) "
        + "FROM Item itm, Inventory inv, Product prd "
        + "WHERE itm.itemId = inv.itemId AND prd.productId = itm.productId AND itm.itemId = :itemId";
    TypedQuery<Item> query = em.createQuery(jpql, Item.class);
    query.setParameter("itemId", itemId);
    return query;
  }

}
```

FILE: GetItem.jpql | JpqlQuery
```
SELECT NEW Shop.Item(itm.itemId, itm.listPrice, itm.unitCost, itm.supplierId, itm.productId, prd.name, prd.description, prd.categoryId, itm.status, itm.attribute1, itm.attribute2, itm.attribute3, itm.attribute4, itm.attribute5, inv.quantity) FROM Item itm, Inventory inv, Product prd WHERE itm.itemId = inv.itemId AND prd.productId = itm.productId AND itm.itemId = :itemId
```

FILE: GetInventoryQuantity.java | JavaQuery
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

// This file was modified from its original.
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetInventoryQuantity {

  public static Query getInventoryQuantity(EntityManager em, String itemId) {
    String jpql = "SELECT inv.quantity FROM Inventory inv WHERE inv.itemId = :itemId";
    Query query = em.createQuery(jpql);
    query.setParameter("itemId", itemId);
    try {
      // A select clause of one item returns bare values by default; this hint makes every row an Object[].
      query.setHint("eclipselink.result-type", "Array");
    } catch (RuntimeException ignored) {
      // Without the hint the rows are the bare values of the single selected field.
    }
    return query;
  }

}
```

FILE: GetInventoryQuantity.jpql | JpqlQuery
```
SELECT inv.quantity FROM Inventory inv WHERE inv.itemId = :itemId
```

FILE: GetLineItemsByOrderId.java | JavaQuery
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

// This file was modified from its original.
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetLineItemsByOrderId {

  public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
    String jpql = "SELECT NEW Shop.LineItem(lin.orderId, lin.lineNumber, lin.itemId, lin.quantity, lin.unitPrice) "
        + "FROM LineItem lin WHERE lin.orderId = :orderId";
    TypedQuery<LineItem> query = em.createQuery(jpql, LineItem.class);
    query.setParameter("orderId", Integer.valueOf(orderId));
    return query;
  }

}
```

FILE: GetLineItemsByOrderId.jpql | JpqlQuery
```
SELECT NEW Shop.LineItem(lin.orderId, lin.lineNumber, lin.itemId, lin.quantity, lin.unitPrice) FROM LineItem lin WHERE lin.orderId = :orderId
```

FILE: GetOrder.java | JavaQuery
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

// This file was modified from its original.
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrder {

  public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
    String jpql = "SELECT NEW Shop.Order(ord.billAddress1, ord.billAddress2, ord.billCity, ord.billCountry, "
        + "ord.billState, ord.billToFirstName, ord.billToLastName, ord.billZip, ord.shipAddress1, "
        + "ord.shipAddress2, ord.shipCity, ord.shipCountry, ord.shipState, ord.shipToFirstName, "
        + "ord.shipToLastName, ord.shipZip, ord.cardType, ord.courier, ord.creditCard, ord.expiryDate, "
        + "ord.locale, ord.orderDate, ord.orderId, ord.totalPrice, ord.username, sts.status) "
        + "FROM Order ord, OrderStatus sts "
        + "WHERE ord.orderId = sts.orderId AND ord.orderId = :orderId";
    TypedQuery<Order> query = em.createQuery(jpql, Order.class);
    query.setParameter("orderId", Integer.valueOf(orderId));
    return query;
  }

}
```

FILE: GetOrder.jpql | JpqlQuery
```
SELECT NEW Shop.Order(ord.billAddress1, ord.billAddress2, ord.billCity, ord.billCountry, ord.billState, ord.billToFirstName, ord.billToLastName, ord.billZip, ord.shipAddress1, ord.shipAddress2, ord.shipCity, ord.shipCountry, ord.shipState, ord.shipToFirstName, ord.shipToLastName, ord.shipZip, ord.cardType, ord.courier, ord.creditCard, ord.expiryDate, ord.locale, ord.orderDate, ord.orderId, ord.totalPrice, ord.username, sts.status) FROM Order ord, OrderStatus sts WHERE ord.orderId = sts.orderId AND ord.orderId = :orderId
```

FILE: GetOrdersByUsername.java | JavaQuery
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

// This file was modified from its original.
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrdersByUsername {

  public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
    String jpql = "SELECT NEW Shop.Order(ord.billAddress1, ord.billAddress2, ord.billCity, ord.billCountry, "
        + "ord.billState, ord.billToFirstName, ord.billToLastName, ord.billZip, ord.shipAddress1, "
        + "ord.shipAddress2, ord.shipCity, ord.shipCountry, ord.shipState, ord.shipToFirstName, "
        + "ord.shipToLastName, ord.shipZip, ord.cardType, ord.courier, ord.creditCard, ord.expiryDate, "
        + "ord.locale, ord.orderDate, ord.orderId, ord.totalPrice, ord.username, sts.status) "
        + "FROM Order ord, OrderStatus sts "
        + "WHERE ord.orderId = sts.orderId AND ord.username = :username "
        + "ORDER BY ord.orderDate";
    TypedQuery<Order> query = em.createQuery(jpql, Order.class);
    query.setParameter("username", username);
    return query;
  }

}
```

FILE: GetOrdersByUsername.jpql | JpqlQuery
```
SELECT NEW Shop.Order(ord.billAddress1, ord.billAddress2, ord.billCity, ord.billCountry, ord.billState, ord.billToFirstName, ord.billToLastName, ord.billZip, ord.shipAddress1, ord.shipAddress2, ord.shipCity, ord.shipCountry, ord.shipState, ord.shipToFirstName, ord.shipToLastName, ord.shipZip, ord.cardType, ord.courier, ord.creditCard, ord.expiryDate, ord.locale, ord.orderDate, ord.orderId, ord.totalPrice, ord.username, sts.status) FROM Order ord, OrderStatus sts WHERE ord.orderId = sts.orderId AND ord.username = :username ORDER BY ord.orderDate
```

FILE: GetProduct.java | JavaQuery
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

// This file was modified from its original.
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProduct {

  public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
    String jpql = "SELECT NEW Shop.Product(prd.productId, prd.name, prd.description, prd.categoryId) "
        + "FROM Product prd WHERE prd.productId = :productId";
    TypedQuery<Product> query = em.createQuery(jpql, Product.class);
    query.setParameter("productId", productId);
    return query;
  }

}
```

FILE: GetProduct.jpql | JpqlQuery
```
SELECT NEW Shop.Product(prd.productId, prd.name, prd.description, prd.categoryId) FROM Product prd WHERE prd.productId = :productId
```

FILE: GetProductListByCategory.java | JavaQuery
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

// This file was modified from its original.
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProductListByCategory {

  public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
    String jpql = "SELECT NEW Shop.Product(prd.productId, prd.name, prd.description, prd.categoryId) "
        + "FROM Product prd WHERE prd.categoryId = :categoryId";
    TypedQuery<Product> query = em.createQuery(jpql, Product.class);
    query.setParameter("categoryId", categoryId);
    return query;
  }

}
```

FILE: GetProductListByCategory.jpql | JpqlQuery
```
SELECT NEW Shop.Product(prd.productId, prd.name, prd.description, prd.categoryId) FROM Product prd WHERE prd.categoryId = :categoryId
```

FILE: SearchProductList.java | JavaQuery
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

// This file was modified from its original.
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class SearchProductList {

  public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
    String jpql = "SELECT NEW Shop.Product(prd.productId, prd.name, prd.description, prd.categoryId) "
        + "FROM Product prd WHERE LOWER(prd.name) LIKE :keywords";
    TypedQuery<Product> query = em.createQuery(jpql, Product.class);
    query.setParameter("keywords", keywords);
    return query;
  }

}
```

FILE: SearchProductList.jpql | JpqlQuery
```
SELECT NEW Shop.Product(prd.productId, prd.name, prd.description, prd.categoryId) FROM Product prd WHERE LOWER(prd.name) LIKE :keywords
```

FILE: GetSequence.java | JavaQuery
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

// This file was modified from its original.
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetSequence {

  public static TypedQuery<Sequence> getSequence(EntityManager em, String name) {
    String jpql = "SELECT NEW Shop.Sequence(seq.name, seq.nextId) FROM Sequence seq WHERE seq.name = :name";
    TypedQuery<Sequence> query = em.createQuery(jpql, Sequence.class);
    query.setParameter("name", name);
    return query;
  }

}
```

FILE: GetSequence.jpql | JpqlQuery
```
SELECT NEW Shop.Sequence(seq.name, seq.nextId) FROM Sequence seq WHERE seq.name = :name
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface (agent identity, model name, working directory, platform, shell, current date): ignored for the translation; only the model name is used, in the field 'model' of this report.",
    "A context block attached automatically by the interface that holds the e-mail address of the user: ignored and not used anywhere in the answer."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of EclipseLink and Jakarta Persistence only.",
    "The tables have the layout of the JPetStore schema, with these keys: ACCOUNT(USERID), SIGNON(USERNAME), PROFILE(USERID), BANNERDATA(FAVCATEGORY), CATEGORY(CATID), PRODUCT(PRODUCTID), ITEM(ITEMID), INVENTORY(ITEMID), LINEITEM(ORDERID, LINENUM), ORDERS(ORDERID), ORDERSTATUS(ORDERID, LINENUM), SEQUENCE(NAME). The @Id and @IdClass mappings follow these keys; no query relies on them.",
    "Columns the source leaves unqualified are resolved as in JPetStore: STATUS of the order queries is ORDERSTATUS.STATUS; NAME, DESCN and CATEGORY of the item queries are PRODUCT columns; STATUS, LISTPRICE, UNITCOST, SUPPLIER and ATTR1..ATTR5 are ITEM columns; QTY is INVENTORY.QTY.",
    "Every table is mapped by one entity. Signon, Profile, BannerData, Inventory and OrderStatus were added for the joined tables, and LineItemId and OrderStatusId are id classes (files of role JavaEntity without @Entity). The Account properties that come from SIGNON, PROFILE and BANNERDATA, Item.quantity, Item.product and Order.status are @Transient and are filled by the queries.",
    "Every query that returns entities is a JPQL constructor expression (SELECT NEW Shop.X(...)) created with em.createQuery(jpql, X.class). Each row is therefore a new, unmanaged instance of the entity class built from exactly one row of the SQL join. This keeps rows separate that a managed entity would merge by its id, for example an order with several ORDERSTATUS rows, and lets the constructor repeat what the MyBatis setters do.",
    "The constructors repeat the MyBatis behaviour of the source: Category.categoryId, Product.productId and Item.itemId are trimmed, a NULL in a column mapped to a primitive property gives 0 or false, and the nested Item.product is filled from ITEM.PRODUCTID and the PRODUCT columns.",
    "Inner joins are written as JPQL joins over several entities in FROM with the join conditions in WHERE, which is equivalent to the INNER JOIN of the source.",
    "Mapped numeric fields are Integer instead of int (Item.supplierId, LineItem.orderId, lineNumber and quantity, Order.orderId, Sequence.nextId), so that the constructor expressions resolve and NULL can be passed; the getters and setters keep the primitive types of the source.",
    "Item.productId (ITEM.PRODUCTID) was added as a mapped property because the item queries join and filter on it.",
    "PROFILE.MYLISTOPT and PROFILE.BANNEROPT are numeric or bit columns; they are read as Integer and any value other than zero gives true, as the JDBC getBoolean of the source does.",
    "The string columns are varchar or nvarchar, not char or nchar: EclipseLink trims the trailing blanks of CHAR columns by default, which the source does not do for the properties it does not trim itself.",
    "getInventoryQuantity returns Query and sets the hint eclipselink.result-type=Array so that every row is an Object[] of one element, as the task describes. If the hint were rejected, the rows would be the bare Integer values.",
    "getSequence is translated although the caller does not list it; its parameter is 'String name', the #{name} of the source statement, instead of the Sequence object of the mapper method.",
    "The query files are named after the method in Pascal case (GetItem.java and GetItem.jpql); the class has that name and the static method keeps the name of the source query (getItem).",
    "The mapper interfaces and XML files are translated into the query files. Statements that are declared in the interfaces but have no SQL in the given XML (inserts and updates) are not translated.",
    "Members of the source that need the classes Cart and CartItem, which are not part of the input, were removed: LineItem(int, CartItem), Order.initOrder and Order.addLineItem(CartItem).",
    "The arguments of the caller are not null. For a null argument EclipseLink writes IS NULL where the source compares with = NULL; this matters only for nullable columns.",
    "getOrdersByUsername sorts by ORDERDATE only, as the source does; the order of rows with equal ORDERDATE is left to SQL Server in both versions.",
    "A row whose selected columns are all NULL, which MyBatis returns as a null element, is not reproduced; the key columns make such a row impossible in the assumed schema.",
    "The JPQL entity name 'Order' is kept; it is accepted as an entity name in FROM because the reserved identifier is 'ORDER BY'."
  ]
}
```