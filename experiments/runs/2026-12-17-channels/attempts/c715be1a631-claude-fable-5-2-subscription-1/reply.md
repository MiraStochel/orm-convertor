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

/*
 * Translation note: derived from mybatis/jpetstore-6, domain/Account.java.
 * Changed: mapped with Jakarta Persistence annotations onto the table account; the properties
 * that come from signon, profile and bannerdata are transient and are filled by the constructor
 * the account queries use.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.io.Serializable;

/**
 * The Class Account.
 */
@Entity
@Table(name = "account", schema = "{{schema}}")
public class Account implements Serializable {

  private static final long serialVersionUID = 8751282105532159742L;

  @Id
  @Column(name = "userid", nullable = false, length = 80)
  private String username;

  /** Lives in signon.password; no select of the source reads it. */
  @Transient
  private String password;

  @Column(name = "email", nullable = false, length = 80)
  private String email;

  @Column(name = "firstname", nullable = false, length = 80)
  private String firstName;

  @Column(name = "lastname", nullable = false, length = 80)
  private String lastName;

  @Column(name = "status", length = 2)
  private String status;

  @Column(name = "addr1", nullable = false, length = 80)
  private String address1;

  @Column(name = "addr2", length = 40)
  private String address2;

  @Column(name = "city", nullable = false, length = 80)
  private String city;

  @Column(name = "state", nullable = false, length = 80)
  private String state;

  @Column(name = "zip", nullable = false, length = 20)
  private String zip;

  @Column(name = "country", nullable = false, length = 20)
  private String country;

  @Column(name = "phone", nullable = false, length = 80)
  private String phone;

  /** Lives in profile.favcategory. */
  @Transient
  private String favouriteCategoryId;

  /** Lives in profile.langpref. */
  @Transient
  private String languagePreference;

  /** Lives in profile.mylistopt. */
  @Transient
  private boolean listOption;

  /** Lives in profile.banneropt. */
  @Transient
  private boolean bannerOption;

  /** Lives in bannerdata.bannername. */
  @Transient
  private String bannerName;

  /**
   * Instantiates a new account.
   */
  public Account() {
  }

  /**
   * Instantiates an account from one row of the account queries (account, signon, profile and
   * bannerdata joined). The arguments stand in the order of the select list of the source.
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

/*
 * Translation note: new class, written for the table signon of the jpetstore-6 schema, which
 * the account queries of AccountMapper.xml join.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * The table signon.
 */
@Entity
@Table(name = "signon", schema = "{{schema}}")
public class Signon implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "username", nullable = false, length = 25)
  private String username;

  @Column(name = "password", nullable = false, length = 25)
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

/*
 * Translation note: new class, written for the table profile of the jpetstore-6 schema, which
 * the account queries of AccountMapper.xml join.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * The table profile.
 */
@Entity
@Table(name = "profile", schema = "{{schema}}")
public class Profile implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "userid", nullable = false, length = 80)
  private String userId;

  @Column(name = "langpref", nullable = false, length = 80)
  private String languagePreference;

  @Column(name = "favcategory", length = 30)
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

/*
 * Translation note: new class, written for the table bannerdata of the jpetstore-6 schema,
 * which the account queries of AccountMapper.xml join.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * The table bannerdata.
 */
@Entity
@Table(name = "bannerdata", schema = "{{schema}}")
public class BannerData implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "favcategory", nullable = false, length = 80)
  private String favouriteCategoryId;

  @Column(name = "bannername", length = 255)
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

/*
 * Translation note: derived from mybatis/jpetstore-6, domain/Category.java.
 * Changed: mapped with Jakarta Persistence annotations onto the table category.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * The Class Category.
 */
@Entity
@Table(name = "category", schema = "{{schema}}")
public class Category implements Serializable {

  private static final long serialVersionUID = 3992469837058393712L;

  @Id
  @Column(name = "catid", nullable = false, length = 10)
  private String categoryId;

  @Column(name = "name", length = 80)
  private String name;

  @Column(name = "descn", length = 255)
  private String description;

  public Category() {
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

/*
 * Translation note: derived from mybatis/jpetstore-6, domain/Product.java.
 * Changed: mapped with Jakarta Persistence annotations onto the table product.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * The Class Product.
 */
@Entity
@Table(name = "product", schema = "{{schema}}")
public class Product implements Serializable {

  private static final long serialVersionUID = -7492639752670189553L;

  @Id
  @Column(name = "productid", nullable = false, length = 10)
  private String productId;

  @Column(name = "category", nullable = false, length = 10)
  private String categoryId;

  @Column(name = "name", length = 80)
  private String name;

  @Column(name = "descn", length = 255)
  private String description;

  public Product() {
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

/*
 * Translation note: derived from mybatis/jpetstore-6, domain/Item.java.
 * Changed: mapped with Jakarta Persistence annotations onto the table item; product is a
 * many-to-one association over item.productid; quantity (inventory.qty) is transient and is
 * filled by the constructor the query getItem uses; supplierId is held as an Integer, because
 * item.supplier is nullable, and is still read and written as an int.
 */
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
 * The Class Item.
 */
@Entity
@Table(name = "item", schema = "{{schema}}")
public class Item implements Serializable {

  private static final long serialVersionUID = -2159121673445254631L;

  @Id
  @Column(name = "itemid", nullable = false, length = 10)
  private String itemId;

  @Column(name = "listprice", precision = 10, scale = 2)
  private BigDecimal listPrice;

  @Column(name = "unitcost", precision = 10, scale = 2)
  private BigDecimal unitCost;

  @Column(name = "supplier")
  private Integer supplierId;

  @Column(name = "status", length = 2)
  private String status;

  @Column(name = "attr1", length = 80)
  private String attribute1;

  @Column(name = "attr2", length = 80)
  private String attribute2;

  @Column(name = "attr3", length = 80)
  private String attribute3;

  @Column(name = "attr4", length = 80)
  private String attribute4;

  @Column(name = "attr5", length = 80)
  private String attribute5;

  @ManyToOne(fetch = FetchType.LAZY, optional = false)
  @JoinColumn(name = "productid", nullable = false)
  private Product product;

  /** Lives in inventory.qty. */
  @Transient
  private int quantity;

  /**
   * Instantiates a new item.
   */
  public Item() {
  }

  /**
   * Instantiates an item from one row of the query getItem (item, inventory and product joined).
   * The arguments stand in the order of the select list of the source.
   */
  public Item(String itemId, BigDecimal listPrice, BigDecimal unitCost, Integer supplierId, String productId,
      String productName, String productDescription, String productCategoryId, String status, String attribute1,
      String attribute2, String attribute3, String attribute4, String attribute5, Integer quantity) {
    this.itemId = itemId == null ? null : itemId.trim();
    this.listPrice = listPrice;
    this.unitCost = unitCost;
    this.supplierId = supplierId;
    Product joinedProduct = new Product();
    if (productId != null) {
      joinedProduct.setProductId(productId);
    }
    joinedProduct.setName(productName);
    joinedProduct.setDescription(productDescription);
    joinedProduct.setCategoryId(productCategoryId);
    this.product = joinedProduct;
    this.status = status;
    this.attribute1 = attribute1;
    this.attribute2 = attribute2;
    this.attribute3 = attribute3;
    this.attribute4 = attribute4;
    this.attribute5 = attribute5;
    this.quantity = quantity == null ? 0 : quantity.intValue();
  }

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

/*
 * Translation note: new class, written for the table inventory of the jpetstore-6 schema,
 * which the queries getItem and getInventoryQuantity of ItemMapper.xml read.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * The table inventory.
 */
@Entity
@Table(name = "inventory", schema = "{{schema}}")
public class Inventory implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "itemid", nullable = false, length = 10)
  private String itemId;

  @Column(name = "qty", nullable = false)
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

/*
 * Translation note: derived from mybatis/jpetstore-6, domain/LineItem.java.
 * Changed: mapped with Jakarta Persistence annotations onto the table lineitem with the
 * composite key (orderid, linenum); item and total are transient, as no select of the source
 * reads them; the constructor that takes a CartItem is left out, because CartItem is not part
 * of the input.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Objects;
import java.util.Optional;

/**
 * The Class LineItem.
 */
@Entity
@Table(name = "lineitem", schema = "{{schema}}")
@IdClass(LineItem.LineItemId.class)
public class LineItem implements Serializable {

  private static final long serialVersionUID = 6804536240033522156L;

  @Id
  @Column(name = "orderid", nullable = false)
  private int orderId;

  @Id
  @Column(name = "linenum", nullable = false)
  private int lineNumber;

  @Column(name = "quantity", nullable = false)
  private int quantity;

  @Column(name = "itemid", nullable = false, length = 10)
  private String itemId;

  @Column(name = "unitprice", nullable = false, precision = 10, scale = 2)
  private BigDecimal unitPrice;

  @Transient
  private Item item;

  @Transient
  private BigDecimal total;

  /**
   * Instantiates a new line item.
   */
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

  /**
   * The composite key of the table lineitem.
   */
  public static class LineItemId implements Serializable {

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

/*
 * Translation note: derived from mybatis/jpetstore-6, domain/Order.java.
 * Changed: mapped with Jakarta Persistence annotations onto the table orders; status
 * (orderstatus.status) and lineItems are transient, status is filled by the constructor the
 * order queries use; orderDate stays a LocalDateTime and is converted to the date column
 * orderdate; initOrder(Account, Cart) and addLineItem(CartItem) are left out, because Cart and
 * CartItem are not part of the input.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Converter;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;

/**
 * The Class Order.
 */
@Entity
@Table(name = "orders", schema = "{{schema}}")
public class Order implements Serializable {

  private static final long serialVersionUID = 6321792448424424931L;

  @Id
  @Column(name = "orderid", nullable = false)
  private int orderId;

  @Column(name = "userid", nullable = false, length = 80)
  private String username;

  @Convert(converter = OrderDateConverter.class)
  @Column(name = "orderdate", nullable = false)
  private LocalDateTime orderDate;

  @Column(name = "shipaddr1", nullable = false, length = 80)
  private String shipAddress1;

  @Column(name = "shipaddr2", length = 80)
  private String shipAddress2;

  @Column(name = "shipcity", nullable = false, length = 80)
  private String shipCity;

  @Column(name = "shipstate", nullable = false, length = 80)
  private String shipState;

  @Column(name = "shipzip", nullable = false, length = 20)
  private String shipZip;

  @Column(name = "shipcountry", nullable = false, length = 20)
  private String shipCountry;

  @Column(name = "billaddr1", nullable = false, length = 80)
  private String billAddress1;

  @Column(name = "billaddr2", length = 80)
  private String billAddress2;

  @Column(name = "billcity", nullable = false, length = 80)
  private String billCity;

  @Column(name = "billstate", nullable = false, length = 80)
  private String billState;

  @Column(name = "billzip", nullable = false, length = 20)
  private String billZip;

  @Column(name = "billcountry", nullable = false, length = 20)
  private String billCountry;

  @Column(name = "courier", nullable = false, length = 80)
  private String courier;

  @Column(name = "totalprice", nullable = false, precision = 10, scale = 2)
  private BigDecimal totalPrice;

  @Column(name = "billtofirstname", nullable = false, length = 80)
  private String billToFirstName;

  @Column(name = "billtolastname", nullable = false, length = 80)
  private String billToLastName;

  @Column(name = "shiptofirstname", nullable = false, length = 80)
  private String shipToFirstName;

  @Column(name = "shiptolastname", nullable = false, length = 80)
  private String shipToLastName;

  @Column(name = "creditcard", nullable = false, length = 80)
  private String creditCard;

  @Column(name = "exprdate", nullable = false, length = 7)
  private String expiryDate;

  @Column(name = "cardtype", nullable = false, length = 80)
  private String cardType;

  @Column(name = "locale", nullable = false, length = 80)
  private String locale;

  /** Lives in orderstatus.status. */
  @Transient
  private String status;

  @Transient
  private List<LineItem> lineItems = new ArrayList<>();

  /**
   * Instantiates a new order.
   */
  public Order() {
  }

  /**
   * Instantiates an order from one row of the order queries (orders and orderstatus joined). The
   * arguments stand in the order of the select list of the source.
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
    this.orderId = orderId == null ? 0 : orderId.intValue();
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

  /**
   * Add line item.
   *
   * @param lineItem
   *          the line item
   */
  public void addLineItem(LineItem lineItem) {
    lineItems.add(lineItem);
  }

  /**
   * Gets the formatted order date.
   *
   * @return the formatted order date
   */
  public String getFormattedOrderDate() {
    return orderDate.format(ORDER_DATE_FORMATTER);
  }

  /** The Constant ORDER_DATE_FORMATTER. */
  private static final DateTimeFormatter ORDER_DATE_FORMATTER = DateTimeFormatter.ofPattern("yyyy/MM/dd HH:mm:ss");

  /**
   * Converts the LocalDateTime property orderDate to the date column orders.orderdate and back;
   * a date read from the column becomes the start of that day.
   */
  @Converter
  public static class OrderDateConverter implements AttributeConverter<LocalDateTime, LocalDate> {

    public OrderDateConverter() {
    }

    @Override
    public LocalDate convertToDatabaseColumn(LocalDateTime attribute) {
      return attribute == null ? null : attribute.toLocalDate();
    }

    @Override
    public LocalDateTime convertToEntityAttribute(LocalDate dbData) {
      return dbData == null ? null : dbData.atStartOfDay();
    }

  }

}
```

FILE: OrderStatus.java | JavaEntity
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

/*
 * Translation note: new class, written for the table orderstatus of the jpetstore-6 schema,
 * which the order queries of OrderMapper.xml join.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.time.LocalDate;
import java.util.Objects;

/**
 * The table orderstatus.
 */
@Entity
@Table(name = "orderstatus", schema = "{{schema}}")
@IdClass(OrderStatus.OrderStatusId.class)
public class OrderStatus implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "orderid", nullable = false)
  private Integer orderId;

  @Id
  @Column(name = "linenum", nullable = false)
  private Integer lineNumber;

  /** The column name is quoted: Hibernate writes it as [timestamp] in T-SQL. */
  @Column(name = "`timestamp`", nullable = false)
  private LocalDate timestamp;

  @Column(name = "status", nullable = false, length = 2)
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

  /**
   * The composite key of the table orderstatus.
   */
  public static class OrderStatusId implements Serializable {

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

/*
 * Translation note: derived from mybatis/jpetstore-6, domain/Sequence.java.
 * Changed: mapped with Jakarta Persistence annotations onto the table sequence.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * The Class Sequence.
 */
@Entity
@Table(name = "sequence", schema = "{{schema}}")
public class Sequence implements Serializable {

  private static final long serialVersionUID = 8278780133180137281L;

  @Id
  @Column(name = "name", nullable = false, length = 30)
  private String name;

  @Column(name = "nextid", nullable = false)
  private int nextId;

  /**
   * Instantiates a new sequence.
   */
  public Sequence() {
  }

  /**
   * Instantiates a new sequence.
   *
   * @param name
   *          the name
   * @param nextId
   *          the next id
   */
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

/*
 * Translation note: derived from mybatis/jpetstore-6, AccountMapper.xml, select getAccountByUsername.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsername {

  public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
    String jpql = """
        select new Account(
          s.username as username,
          a.email as email,
          a.firstName as firstName,
          a.lastName as lastName,
          a.status as status,
          a.address1 as address1,
          a.address2 as address2,
          a.city as city,
          a.state as state,
          a.zip as zip,
          a.country as country,
          a.phone as phone,
          p.languagePreference as languagePreference,
          p.favouriteCategoryId as favouriteCategoryId,
          p.listOption as listOption,
          p.bannerOption as bannerOption,
          b.bannerName as bannerName)
        from Account a
        join Signon s on s.username = a.username
        join Profile p on p.userId = a.username
        join BannerData b on p.favouriteCategoryId = b.favouriteCategoryId
        where a.username = :username""";
    TypedQuery<Account> query = em.createQuery(jpql, Account.class);
    query.setParameter("username", username);
    return query;
  }

}
```

FILE: GetAccountByUsername.jpql | JpqlQuery
```
select new Account(
  s.username as username,
  a.email as email,
  a.firstName as firstName,
  a.lastName as lastName,
  a.status as status,
  a.address1 as address1,
  a.address2 as address2,
  a.city as city,
  a.state as state,
  a.zip as zip,
  a.country as country,
  a.phone as phone,
  p.languagePreference as languagePreference,
  p.favouriteCategoryId as favouriteCategoryId,
  p.listOption as listOption,
  p.bannerOption as bannerOption,
  b.bannerName as bannerName)
from Account a
join Signon s on s.username = a.username
join Profile p on p.userId = a.username
join BannerData b on p.favouriteCategoryId = b.favouriteCategoryId
where a.username = :username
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

/*
 * Translation note: derived from mybatis/jpetstore-6, AccountMapper.xml, select
 * getAccountByUsernameAndPassword.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsernameAndPassword {

  public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username,
      String password) {
    String jpql = """
        select new Account(
          s.username as username,
          a.email as email,
          a.firstName as firstName,
          a.lastName as lastName,
          a.status as status,
          a.address1 as address1,
          a.address2 as address2,
          a.city as city,
          a.state as state,
          a.zip as zip,
          a.country as country,
          a.phone as phone,
          p.languagePreference as languagePreference,
          p.favouriteCategoryId as favouriteCategoryId,
          p.listOption as listOption,
          p.bannerOption as bannerOption,
          b.bannerName as bannerName)
        from Account a
        join Signon s on s.username = a.username
        join Profile p on p.userId = a.username
        join BannerData b on p.favouriteCategoryId = b.favouriteCategoryId
        where a.username = :username
          and s.password = :password""";
    TypedQuery<Account> query = em.createQuery(jpql, Account.class);
    query.setParameter("username", username);
    query.setParameter("password", password);
    return query;
  }

}
```

FILE: GetAccountByUsernameAndPassword.jpql | JpqlQuery
```
select new Account(
  s.username as username,
  a.email as email,
  a.firstName as firstName,
  a.lastName as lastName,
  a.status as status,
  a.address1 as address1,
  a.address2 as address2,
  a.city as city,
  a.state as state,
  a.zip as zip,
  a.country as country,
  a.phone as phone,
  p.languagePreference as languagePreference,
  p.favouriteCategoryId as favouriteCategoryId,
  p.listOption as listOption,
  p.bannerOption as bannerOption,
  b.bannerName as bannerName)
from Account a
join Signon s on s.username = a.username
join Profile p on p.userId = a.username
join BannerData b on p.favouriteCategoryId = b.favouriteCategoryId
where a.username = :username
  and s.password = :password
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

/*
 * Translation note: derived from mybatis/jpetstore-6, CategoryMapper.xml, select getCategory.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategory {

  public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
    String jpql = """
        select c
        from Category c
        where c.categoryId = :categoryId""";
    TypedQuery<Category> query = em.createQuery(jpql, Category.class);
    query.setParameter("categoryId", categoryId);
    return query;
  }

}
```

FILE: GetCategory.jpql | JpqlQuery
```
select c
from Category c
where c.categoryId = :categoryId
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

/*
 * Translation note: derived from mybatis/jpetstore-6, CategoryMapper.xml, select getCategoryList.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategoryList {

  public static TypedQuery<Category> getCategoryList(EntityManager em) {
    String jpql = """
        select c
        from Category c""";
    TypedQuery<Category> query = em.createQuery(jpql, Category.class);
    return query;
  }

}
```

FILE: GetCategoryList.jpql | JpqlQuery
```
select c
from Category c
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

/*
 * Translation note: derived from mybatis/jpetstore-6, ItemMapper.xml, select getItemListByProduct.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItemListByProduct {

  public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
    String jpql = """
        select i
        from Item i
        join fetch i.product
        where i.product.productId = :productId""";
    TypedQuery<Item> query = em.createQuery(jpql, Item.class);
    query.setParameter("productId", productId);
    return query;
  }

}
```

FILE: GetItemListByProduct.jpql | JpqlQuery
```
select i
from Item i
join fetch i.product
where i.product.productId = :productId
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

/*
 * Translation note: derived from mybatis/jpetstore-6, ItemMapper.xml, select getItem.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItem {

  public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
    String jpql = """
        select new Item(
          i.itemId as itemId,
          i.listPrice as listPrice,
          i.unitCost as unitCost,
          i.supplierId as supplierId,
          i.product.productId as productId,
          p.name as productName,
          p.description as productDescription,
          p.categoryId as productCategoryId,
          i.status as status,
          i.attribute1 as attribute1,
          i.attribute2 as attribute2,
          i.attribute3 as attribute3,
          i.attribute4 as attribute4,
          i.attribute5 as attribute5,
          v.quantity as quantity)
        from Item i
        join Inventory v on i.itemId = v.itemId
        join i.product p
        where i.itemId = :itemId""";
    TypedQuery<Item> query = em.createQuery(jpql, Item.class);
    query.setParameter("itemId", itemId);
    return query;
  }

}
```

FILE: GetItem.jpql | JpqlQuery
```
select new Item(
  i.itemId as itemId,
  i.listPrice as listPrice,
  i.unitCost as unitCost,
  i.supplierId as supplierId,
  i.product.productId as productId,
  p.name as productName,
  p.description as productDescription,
  p.categoryId as productCategoryId,
  i.status as status,
  i.attribute1 as attribute1,
  i.attribute2 as attribute2,
  i.attribute3 as attribute3,
  i.attribute4 as attribute4,
  i.attribute5 as attribute5,
  v.quantity as quantity)
from Item i
join Inventory v on i.itemId = v.itemId
join i.product p
where i.itemId = :itemId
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

/*
 * Translation note: derived from mybatis/jpetstore-6, ItemMapper.xml, select getInventoryQuantity.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetInventoryQuantity {

  public static Query getInventoryQuantity(EntityManager em, String itemId) {
    String jpql = """
        select v.quantity
        from Inventory v
        where v.itemId = :itemId""";
    Query query = em.createQuery(jpql);
    query.setParameter("itemId", itemId);
    return query;
  }

}
```

FILE: GetInventoryQuantity.jpql | JpqlQuery
```
select v.quantity
from Inventory v
where v.itemId = :itemId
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

/*
 * Translation note: derived from mybatis/jpetstore-6, LineItemMapper.xml, select getLineItemsByOrderId.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetLineItemsByOrderId {

  public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
    String jpql = """
        select l
        from LineItem l
        where l.orderId = :orderId""";
    TypedQuery<LineItem> query = em.createQuery(jpql, LineItem.class);
    query.setParameter("orderId", Integer.valueOf(orderId));
    return query;
  }

}
```

FILE: GetLineItemsByOrderId.jpql | JpqlQuery
```
select l
from LineItem l
where l.orderId = :orderId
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

/*
 * Translation note: derived from mybatis/jpetstore-6, OrderMapper.xml, select getOrder.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrder {

  public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
    String jpql = """
        select new Order(
          o.billAddress1 as billAddress1,
          o.billAddress2 as billAddress2,
          o.billCity as billCity,
          o.billCountry as billCountry,
          o.billState as billState,
          o.billToFirstName as billToFirstName,
          o.billToLastName as billToLastName,
          o.billZip as billZip,
          o.shipAddress1 as shipAddress1,
          o.shipAddress2 as shipAddress2,
          o.shipCity as shipCity,
          o.shipCountry as shipCountry,
          o.shipState as shipState,
          o.shipToFirstName as shipToFirstName,
          o.shipToLastName as shipToLastName,
          o.shipZip as shipZip,
          o.cardType as cardType,
          o.courier as courier,
          o.creditCard as creditCard,
          o.expiryDate as expiryDate,
          o.locale as locale,
          o.orderDate as orderDate,
          o.orderId as orderId,
          o.totalPrice as totalPrice,
          o.username as username,
          s.status as status)
        from Order o
        join OrderStatus s on o.orderId = s.orderId
        where o.orderId = :orderId""";
    TypedQuery<Order> query = em.createQuery(jpql, Order.class);
    query.setParameter("orderId", Integer.valueOf(orderId));
    return query;
  }

}
```

FILE: GetOrder.jpql | JpqlQuery
```
select new Order(
  o.billAddress1 as billAddress1,
  o.billAddress2 as billAddress2,
  o.billCity as billCity,
  o.billCountry as billCountry,
  o.billState as billState,
  o.billToFirstName as billToFirstName,
  o.billToLastName as billToLastName,
  o.billZip as billZip,
  o.shipAddress1 as shipAddress1,
  o.shipAddress2 as shipAddress2,
  o.shipCity as shipCity,
  o.shipCountry as shipCountry,
  o.shipState as shipState,
  o.shipToFirstName as shipToFirstName,
  o.shipToLastName as shipToLastName,
  o.shipZip as shipZip,
  o.cardType as cardType,
  o.courier as courier,
  o.creditCard as creditCard,
  o.expiryDate as expiryDate,
  o.locale as locale,
  o.orderDate as orderDate,
  o.orderId as orderId,
  o.totalPrice as totalPrice,
  o.username as username,
  s.status as status)
from Order o
join OrderStatus s on o.orderId = s.orderId
where o.orderId = :orderId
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

/*
 * Translation note: derived from mybatis/jpetstore-6, OrderMapper.xml, select getOrdersByUsername.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrdersByUsername {

  public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
    String jpql = """
        select new Order(
          o.billAddress1 as billAddress1,
          o.billAddress2 as billAddress2,
          o.billCity as billCity,
          o.billCountry as billCountry,
          o.billState as billState,
          o.billToFirstName as billToFirstName,
          o.billToLastName as billToLastName,
          o.billZip as billZip,
          o.shipAddress1 as shipAddress1,
          o.shipAddress2 as shipAddress2,
          o.shipCity as shipCity,
          o.shipCountry as shipCountry,
          o.shipState as shipState,
          o.shipToFirstName as shipToFirstName,
          o.shipToLastName as shipToLastName,
          o.shipZip as shipZip,
          o.cardType as cardType,
          o.courier as courier,
          o.creditCard as creditCard,
          o.expiryDate as expiryDate,
          o.locale as locale,
          o.orderDate as orderDate,
          o.orderId as orderId,
          o.totalPrice as totalPrice,
          o.username as username,
          s.status as status)
        from Order o
        join OrderStatus s on o.orderId = s.orderId
        where o.username = :username
        order by o.orderDate""";
    TypedQuery<Order> query = em.createQuery(jpql, Order.class);
    query.setParameter("username", username);
    return query;
  }

}
```

FILE: GetOrdersByUsername.jpql | JpqlQuery
```
select new Order(
  o.billAddress1 as billAddress1,
  o.billAddress2 as billAddress2,
  o.billCity as billCity,
  o.billCountry as billCountry,
  o.billState as billState,
  o.billToFirstName as billToFirstName,
  o.billToLastName as billToLastName,
  o.billZip as billZip,
  o.shipAddress1 as shipAddress1,
  o.shipAddress2 as shipAddress2,
  o.shipCity as shipCity,
  o.shipCountry as shipCountry,
  o.shipState as shipState,
  o.shipToFirstName as shipToFirstName,
  o.shipToLastName as shipToLastName,
  o.shipZip as shipZip,
  o.cardType as cardType,
  o.courier as courier,
  o.creditCard as creditCard,
  o.expiryDate as expiryDate,
  o.locale as locale,
  o.orderDate as orderDate,
  o.orderId as orderId,
  o.totalPrice as totalPrice,
  o.username as username,
  s.status as status)
from Order o
join OrderStatus s on o.orderId = s.orderId
where o.username = :username
order by o.orderDate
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

/*
 * Translation note: derived from mybatis/jpetstore-6, ProductMapper.xml, select getProduct.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProduct {

  public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
    String jpql = """
        select p
        from Product p
        where p.productId = :productId""";
    TypedQuery<Product> query = em.createQuery(jpql, Product.class);
    query.setParameter("productId", productId);
    return query;
  }

}
```

FILE: GetProduct.jpql | JpqlQuery
```
select p
from Product p
where p.productId = :productId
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

/*
 * Translation note: derived from mybatis/jpetstore-6, ProductMapper.xml, select
 * getProductListByCategory.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProductListByCategory {

  public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
    String jpql = """
        select p
        from Product p
        where p.categoryId = :categoryId""";
    TypedQuery<Product> query = em.createQuery(jpql, Product.class);
    query.setParameter("categoryId", categoryId);
    return query;
  }

}
```

FILE: GetProductListByCategory.jpql | JpqlQuery
```
select p
from Product p
where p.categoryId = :categoryId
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

/*
 * Translation note: derived from mybatis/jpetstore-6, ProductMapper.xml, select searchProductList.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class SearchProductList {

  public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
    String jpql = """
        select p
        from Product p
        where lower(p.name) like :keywords""";
    TypedQuery<Product> query = em.createQuery(jpql, Product.class);
    query.setParameter("keywords", keywords);
    return query;
  }

}
```

FILE: SearchProductList.jpql | JpqlQuery
```
select p
from Product p
where lower(p.name) like :keywords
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

/*
 * Translation note: derived from mybatis/jpetstore-6, SequenceMapper.xml, select getSequence.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetSequence {

  public static TypedQuery<Sequence> getSequence(EntityManager em, String name) {
    String jpql = """
        select s
        from Sequence s
        where s.name = :name""";
    TypedQuery<Sequence> query = em.createQuery(jpql, Sequence.class);
    query.setParameter("name", name);
    return query;
  }

}
```

FILE: GetSequence.jpql | JpqlQuery
```
select s
from Sequence s
where s.name = :name
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system prompt from the interface describing the agent, its environment (working directory, platform, shell, date) and the model name; only the model name was used, for this report.",
    "An automatically attached system reminder holding the user's e-mail address; it was ignored and is not reproduced."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of Hibernate ORM 7 and Jakarta Persistence 3.2 and is untested.",
    "Package: I read 'package Shop; - the namespace of the input where it has one' as 'use the namespace of the input'. All entity and query classes are therefore in org.mybatis.jpetstore.domain, the package of the input's domain classes. If the caller expects package Shop, only the package lines need changing: the JPQL uses simple class names in 'select new', so it does not depend on the package.",
    "One entity per table. Besides the seven input classes I added the entities Signon, Profile, BannerData, Inventory and OrderStatus, because the source selects join the tables signon, profile, bannerdata, inventory and orderstatus and none of the input classes maps exactly one of them. The table supplier is not mapped, as no input file reads it.",
    "The selects that MyBatis auto-maps from several tables (getAccountByUsername, getAccountByUsernameAndPassword, getItem, getOrder, getOrdersByUsername) are JPQL constructor expressions ('select new Account/Item/Order(...)') over inner entity joins with the same ON and WHERE conditions. They return one unmanaged object per SQL row, as MyBatis does, including one Order per orderstatus row when an order has several. They are declared TypedQuery<Account/Item/Order> because they yield objects of the input class; only the scalar query getInventoryQuantity is declared as Query.",
    "Properties that come from another table are @Transient on the input class and are filled only by the constructor used by those queries: Account.password, favouriteCategoryId, languagePreference, listOption, bannerOption, bannerName; Item.quantity; Order.status. Account.password stays null in query results, as in the source, whose selects do not read signon.password.",
    "Order.lineItems, LineItem.item and LineItem.total are @Transient, because no source select fills them.",
    "The constructor arguments carry aliases (the property names where one exists) so that Hibernate can fall back to bean injection; the public constructors with the matching signatures are the intended path.",
    "Account.listOption and bannerOption (profile.mylistopt and banneropt, nullable int): a non-zero value is true, zero or NULL is false, as the JDBC getBoolean conversion used by MyBatis gives.",
    "Item.supplierId is held in an Integer field because item.supplier is nullable; getter and setter keep the int signature and a NULL column reads as 0, as in MyBatis.",
    "Order.orderDate keeps the type LocalDateTime; the column orders.orderdate is a date, so a nested AttributeConverter<LocalDateTime, LocalDate> (Order.OrderDateConverter) maps it. A value read is the start of that day, which is what MyBatis yields for a date column.",
    "Composite keys of lineitem and orderstatus use @IdClass with public static nested classes (LineItem.LineItemId, OrderStatus.OrderStatusId), so no extra non-entity file is needed.",
    "Field access is used (annotations on fields). The trimming setters of the input (Category.setCategoryId, Item.setItemId, Product.setProductId) are kept but are not called by Hibernate when it loads managed entities. I assumed the varchar keys carry no leading or trailing whitespace; the constructor used by getItem does trim itemId and product.productId.",
    "The members of the input that depend on classes not in the input (Cart, CartItem) are left out so the files compile: the constructor LineItem(int, CartItem), Order.initOrder(Account, Cart) and Order.addLineItem(CartItem).",
    "Table and column names are written in lower case exactly as in the DDL, so they also resolve under a case-sensitive collation. The column orderstatus.timestamp is a quoted identifier, which Hibernate renders as [timestamp].",
    "The schema is written as schema = \"{{schema}}\" without quoting; I assumed the real schema name is a regular T-SQL identifier.",
    "Query files are named after the query in PascalCase (for example GetAccountByUsername.java and .jpql) and the static method keeps the source name (getAccountByUsername).",
    "Parameters: getSequence takes 'String name', because the source statement binds #{name} from the Sequence argument; getCategoryList takes only the EntityManager; the int parameters orderId are bound as Integer.",
    "getItemListByProduct returns managed Item entities with product join-fetched; quantity stays 0, as in the source, which does not select it there.",
    "searchProductList passes the keywords parameter to LIKE unchanged, as the source does; the caller supplies the pattern with its wildcards.",
    "getOrdersByUsername orders by the date column only, as the source does; the order of rows with the same date is undefined in both.",
    "The statements that write and the <cache/> elements of the mappers are not translated: the excerpt leaves the writes out, and no second-level cache was configured.",
    "No native SQL was needed, so there is no SqlQuery file.",
    "The Apache-2.0 licence header of the input is kept on every Java file, with a short note of what was changed."
  ]
}
```