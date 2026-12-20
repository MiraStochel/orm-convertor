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
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

import java.io.Serializable;

/**
 * The Class Account. Maps the table account; the values that the source queries read from signon,
 * profile and bannerdata are filled by the constructor used in the JPQL constructor expressions.
 */
@Entity
@Table(name = "account", schema = "{{schema}}")
public class Account implements Serializable {

  private static final long serialVersionUID = 8751282105532159742L;

  @Id
  @Column(name = "userid", nullable = false, length = 80)
  private String username;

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

  public Account(String username, String email, String firstName, String lastName, String status,
      String address1, String address2, String city, String state, String zip, String country, String phone,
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
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

import java.io.Serializable;

/**
 * Maps the table signon, which the account queries join.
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
 * Maps the table profile, which the account queries join.
 */
@Entity
@Table(name = "profile", schema = "{{schema}}")
public class Profile implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "userid", nullable = false, length = 80)
  private String userId;

  @Column(name = "langpref", nullable = false, length = 80)
  private String langPref;

  @Column(name = "favcategory", length = 30)
  private String favCategory;

  @Column(name = "mylistopt")
  private Integer myListOpt;

  @Column(name = "banneropt")
  private Integer bannerOpt;

  public String getUserId() {
    return userId;
  }

  public void setUserId(String userId) {
    this.userId = userId;
  }

  public String getLangPref() {
    return langPref;
  }

  public void setLangPref(String langPref) {
    this.langPref = langPref;
  }

  public String getFavCategory() {
    return favCategory;
  }

  public void setFavCategory(String favCategory) {
    this.favCategory = favCategory;
  }

  public Integer getMyListOpt() {
    return myListOpt;
  }

  public void setMyListOpt(Integer myListOpt) {
    this.myListOpt = myListOpt;
  }

  public Integer getBannerOpt() {
    return bannerOpt;
  }

  public void setBannerOpt(Integer bannerOpt) {
    this.bannerOpt = bannerOpt;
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
 * Maps the table bannerdata, which the account queries join.
 */
@Entity
@Table(name = "bannerdata", schema = "{{schema}}")
public class BannerData implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "favcategory", nullable = false, length = 80)
  private String favCategory;

  @Column(name = "bannername", length = 255)
  private String bannerName;

  public String getFavCategory() {
    return favCategory;
  }

  public void setFavCategory(String favCategory) {
    this.favCategory = favCategory;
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
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

import java.io.Serializable;

/**
 * The Class Category. Property access, so that Hibernate calls the trimming setter as MyBatis does.
 */
@Entity
@Table(name = "category", schema = "{{schema}}")
public class Category implements Serializable {

  private static final long serialVersionUID = 3992469837058393712L;

  private String categoryId;
  private String name;
  private String description;

  @Id
  @Column(name = "catid", nullable = false, length = 10)
  public String getCategoryId() {
    return categoryId;
  }

  public void setCategoryId(String categoryId) {
    this.categoryId = categoryId.trim();
  }

  @Column(name = "name", length = 80)
  public String getName() {
    return name;
  }

  public void setName(String name) {
    this.name = name;
  }

  @Column(name = "descn", length = 255)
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
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

import java.io.Serializable;

/**
 * The Class Product. Property access, so that Hibernate calls the trimming setter as MyBatis does.
 */
@Entity
@Table(name = "product", schema = "{{schema}}")
public class Product implements Serializable {

  private static final long serialVersionUID = -7492639752670189553L;

  private String productId;
  private String categoryId;
  private String name;
  private String description;

  @Id
  @Column(name = "productid", nullable = false, length = 10)
  public String getProductId() {
    return productId;
  }

  public void setProductId(String productId) {
    this.productId = productId.trim();
  }

  @Column(name = "category", nullable = false, length = 10)
  public String getCategoryId() {
    return categoryId;
  }

  public void setCategoryId(String categoryId) {
    this.categoryId = categoryId;
  }

  @Column(name = "name", length = 80)
  public String getName() {
    return name;
  }

  public void setName(String name) {
    this.name = name;
  }

  @Column(name = "descn", length = 255)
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

import org.hibernate.annotations.ColumnTransformer;

/**
 * The Class Item. Maps the table item; the quantity comes from inventory and is filled by the
 * constructor used in the JPQL constructor expression of getItem.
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
  @ColumnTransformer(read = "coalesce(supplier, 0)")
  private int supplierId;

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

  @Transient
  private int quantity;

  public Item() {
  }

  public Item(String itemId, BigDecimal listPrice, BigDecimal unitCost, Integer supplierId, String productId,
      String productName, String productDescription, String productCategoryId, String status, String attribute1,
      String attribute2, String attribute3, String attribute4, String attribute5) {
    if (itemId != null) {
      setItemId(itemId);
    }
    this.listPrice = listPrice;
    this.unitCost = unitCost;
    if (supplierId != null) {
      this.supplierId = supplierId.intValue();
    }
    Product p = new Product();
    if (productId != null) {
      p.setProductId(productId);
    }
    p.setName(productName);
    p.setDescription(productDescription);
    p.setCategoryId(productCategoryId);
    this.product = p;
    this.status = status;
    this.attribute1 = attribute1;
    this.attribute2 = attribute2;
    this.attribute3 = attribute3;
    this.attribute4 = attribute4;
    this.attribute5 = attribute5;
  }

  public Item(String itemId, BigDecimal listPrice, BigDecimal unitCost, Integer supplierId, String productId,
      String productName, String productDescription, String productCategoryId, String status, String attribute1,
      String attribute2, String attribute3, String attribute4, String attribute5, Integer quantity) {
    this(itemId, listPrice, unitCost, supplierId, productId, productName, productDescription, productCategoryId,
        status, attribute1, attribute2, attribute3, attribute4, attribute5);
    if (quantity != null) {
      this.quantity = quantity.intValue();
    }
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

FILE: Inventory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

import java.io.Serializable;

/**
 * Maps the table inventory, which getItem joins and getInventoryQuantity reads.
 */
@Entity
@Table(name = "inventory", schema = "{{schema}}")
public class Inventory implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "itemid", nullable = false, length = 10)
  private String itemId;

  @Column(name = "qty", nullable = false)
  private int qty;

  public String getItemId() {
    return itemId;
  }

  public void setItemId(String itemId) {
    this.itemId = itemId;
  }

  public int getQty() {
    return qty;
  }

  public void setQty(int qty) {
    this.qty = qty;
  }

}
```

FILE: LineItemId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

/**
 * Identifier class of LineItem (primary key orderid, linenum).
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
@Table(name = "lineitem", schema = "{{schema}}")
@IdClass(LineItemId.class)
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

FILE: OrderStatusId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

/**
 * Identifier class of OrderStatus (primary key orderid, linenum).
 */
public class OrderStatusId implements Serializable {

  private static final long serialVersionUID = 1L;

  private int orderId;
  private int lineNum;

  public OrderStatusId() {
  }

  public OrderStatusId(int orderId, int lineNum) {
    this.orderId = orderId;
    this.lineNum = lineNum;
  }

  public int getOrderId() {
    return orderId;
  }

  public void setOrderId(int orderId) {
    this.orderId = orderId;
  }

  public int getLineNum() {
    return lineNum;
  }

  public void setLineNum(int lineNum) {
    this.lineNum = lineNum;
  }

  @Override
  public boolean equals(Object o) {
    if (this == o) {
      return true;
    }
    if (!(o instanceof OrderStatusId)) {
      return false;
    }
    OrderStatusId other = (OrderStatusId) o;
    return orderId == other.orderId && lineNum == other.lineNum;
  }

  @Override
  public int hashCode() {
    return Objects.hash(orderId, lineNum);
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
import java.time.LocalDate;

/**
 * Maps the table orderstatus, which the order queries join.
 */
@Entity
@Table(name = "orderstatus", schema = "{{schema}}")
@IdClass(OrderStatusId.class)
public class OrderStatus implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "orderid", nullable = false)
  private int orderId;

  @Id
  @Column(name = "linenum", nullable = false)
  private int lineNum;

  @Column(name = "\"timestamp\"", nullable = false)
  private LocalDate timestamp;

  @Column(name = "status", nullable = false, length = 2)
  private String status;

  public int getOrderId() {
    return orderId;
  }

  public void setOrderId(int orderId) {
    this.orderId = orderId;
  }

  public int getLineNum() {
    return lineNum;
  }

  public void setLineNum(int lineNum) {
    this.lineNum = lineNum;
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
 * The Class Order. Maps the table orders; the status comes from orderstatus and is filled by the
 * constructor used in the JPQL constructor expressions. The entity name is ShopOrder because ORDER is
 * a query-language keyword.
 */
@Entity(name = "ShopOrder")
@Table(name = "orders", schema = "{{schema}}")
public class Order implements Serializable {

  private static final long serialVersionUID = 6321792448424424931L;

  @Id
  @Column(name = "orderid", nullable = false)
  private int orderId;

  @Column(name = "userid", nullable = false, length = 80)
  private String username;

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

  @Transient
  private String status;

  @Transient
  private List<LineItem> lineItems = new ArrayList<>();

  public Order() {
  }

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

  private static final DateTimeFormatter ORDER_DATE_FORMATTER = DateTimeFormatter.ofPattern("yyyy/MM/dd HH:mm:ss");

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
@Table(name = "sequence", schema = "{{schema}}")
public class Sequence implements Serializable {

  private static final long serialVersionUID = 8278780133180137281L;

  @Id
  @Column(name = "name", nullable = false, length = 30)
  private String name;

  @Column(name = "nextid", nullable = false)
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
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsername {

  public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
    String jpql = """
        select new Shop.Account(s.username, a.email, a.firstName, a.lastName, a.status, a.address1, a.address2, a.city, a.state, a.zip, a.country, a.phone, p.langPref, p.favCategory, p.myListOpt, p.bannerOpt, b.bannerName)
        from Account a
        join Signon s on s.username = a.username
        join Profile p on p.userId = a.username
        join BannerData b on p.favCategory = b.favCategory
        where a.username = :username""";
    TypedQuery<Account> query = em.createQuery(jpql, Account.class);
    query.setParameter("username", username);
    return query;
  }

}
```

FILE: GetAccountByUsername.jpql | JpqlQuery
```sql
select new Shop.Account(s.username, a.email, a.firstName, a.lastName, a.status, a.address1, a.address2, a.city, a.state, a.zip, a.country, a.phone, p.langPref, p.favCategory, p.myListOpt, p.bannerOpt, b.bannerName)
from Account a
join Signon s on s.username = a.username
join Profile p on p.userId = a.username
join BannerData b on p.favCategory = b.favCategory
where a.username = :username
```

FILE: GetAccountByUsernameAndPassword.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsernameAndPassword {

  public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username,
      String password) {
    String jpql = """
        select new Shop.Account(s.username, a.email, a.firstName, a.lastName, a.status, a.address1, a.address2, a.city, a.state, a.zip, a.country, a.phone, p.langPref, p.favCategory, p.myListOpt, p.bannerOpt, b.bannerName)
        from Account a
        join Signon s on s.username = a.username
        join Profile p on p.userId = a.username
        join BannerData b on p.favCategory = b.favCategory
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
```sql
select new Shop.Account(s.username, a.email, a.firstName, a.lastName, a.status, a.address1, a.address2, a.city, a.state, a.zip, a.country, a.phone, p.langPref, p.favCategory, p.myListOpt, p.bannerOpt, b.bannerName)
from Account a
join Signon s on s.username = a.username
join Profile p on p.userId = a.username
join BannerData b on p.favCategory = b.favCategory
where a.username = :username
  and s.password = :password
```

FILE: GetCategory.java | JavaQuery
```java
package Shop;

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
```sql
select c
from Category c
where c.categoryId = :categoryId
```

FILE: GetCategoryList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategoryList {

  public static TypedQuery<Category> getCategoryList(EntityManager em) {
    String jpql = """
        select c
        from Category c""";
    return em.createQuery(jpql, Category.class);
  }

}
```

FILE: GetCategoryList.jpql | JpqlQuery
```sql
select c
from Category c
```

FILE: GetItemListByProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItemListByProduct {

  public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
    String jpql = """
        select new Shop.Item(i.itemId, i.listPrice, i.unitCost, i.supplierId, i.product.productId, p.name, p.description, p.categoryId, i.status, i.attribute1, i.attribute2, i.attribute3, i.attribute4, i.attribute5)
        from Item i
        join i.product p
        where i.product.productId = :productId""";
    TypedQuery<Item> query = em.createQuery(jpql, Item.class);
    query.setParameter("productId", productId);
    return query;
  }

}
```

FILE: GetItemListByProduct.jpql | JpqlQuery
```sql
select new Shop.Item(i.itemId, i.listPrice, i.unitCost, i.supplierId, i.product.productId, p.name, p.description, p.categoryId, i.status, i.attribute1, i.attribute2, i.attribute3, i.attribute4, i.attribute5)
from Item i
join i.product p
where i.product.productId = :productId
```

FILE: GetItem.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItem {

  public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
    String jpql = """
        select new Shop.Item(i.itemId, i.listPrice, i.unitCost, i.supplierId, i.product.productId, p.name, p.description, p.categoryId, i.status, i.attribute1, i.attribute2, i.attribute3, i.attribute4, i.attribute5, v.qty)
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
```sql
select new Shop.Item(i.itemId, i.listPrice, i.unitCost, i.supplierId, i.product.productId, p.name, p.description, p.categoryId, i.status, i.attribute1, i.attribute2, i.attribute3, i.attribute4, i.attribute5, v.qty)
from Item i
join Inventory v on i.itemId = v.itemId
join i.product p
where i.itemId = :itemId
```

FILE: GetInventoryQuantity.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetInventoryQuantity {

  public static TypedQuery<Integer> getInventoryQuantity(EntityManager em, String itemId) {
    String jpql = """
        select v.qty
        from Inventory v
        where v.itemId = :itemId""";
    TypedQuery<Integer> query = em.createQuery(jpql, Integer.class);
    query.setParameter("itemId", itemId);
    return query;
  }

}
```

FILE: GetInventoryQuantity.jpql | JpqlQuery
```sql
select v.qty
from Inventory v
where v.itemId = :itemId
```

FILE: GetLineItemsByOrderId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetLineItemsByOrderId {

  public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
    String jpql = """
        select l
        from LineItem l
        where l.orderId = :orderId""";
    TypedQuery<LineItem> query = em.createQuery(jpql, LineItem.class);
    query.setParameter("orderId", orderId);
    return query;
  }

}
```

FILE: GetLineItemsByOrderId.jpql | JpqlQuery
```sql
select l
from LineItem l
where l.orderId = :orderId
```

FILE: GetOrder.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrder {

  public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
    String jpql = """
        select new Shop.Order(o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState, o.billToFirstName, o.billToLastName, o.billZip, o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState, o.shipToFirstName, o.shipToLastName, o.shipZip, o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale, o.orderDate, o.orderId, o.totalPrice, o.username, s.status)
        from ShopOrder o
        join OrderStatus s on o.orderId = s.orderId
        where o.orderId = :orderId""";
    TypedQuery<Order> query = em.createQuery(jpql, Order.class);
    query.setParameter("orderId", orderId);
    return query;
  }

}
```

FILE: GetOrder.jpql | JpqlQuery
```sql
select new Shop.Order(o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState, o.billToFirstName, o.billToLastName, o.billZip, o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState, o.shipToFirstName, o.shipToLastName, o.shipZip, o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale, o.orderDate, o.orderId, o.totalPrice, o.username, s.status)
from ShopOrder o
join OrderStatus s on o.orderId = s.orderId
where o.orderId = :orderId
```

FILE: GetOrdersByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrdersByUsername {

  public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
    String jpql = """
        select new Shop.Order(o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState, o.billToFirstName, o.billToLastName, o.billZip, o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState, o.shipToFirstName, o.shipToLastName, o.shipZip, o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale, o.orderDate, o.orderId, o.totalPrice, o.username, s.status)
        from ShopOrder o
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
```sql
select new Shop.Order(o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState, o.billToFirstName, o.billToLastName, o.billZip, o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState, o.shipToFirstName, o.shipToLastName, o.shipZip, o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale, o.orderDate, o.orderId, o.totalPrice, o.username, s.status)
from ShopOrder o
join OrderStatus s on o.orderId = s.orderId
where o.username = :username
order by o.orderDate
```

FILE: GetProduct.java | JavaQuery
```java
package Shop;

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
```sql
select p
from Product p
where p.productId = :productId
```

FILE: GetProductListByCategory.java | JavaQuery
```java
package Shop;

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
```sql
select p
from Product p
where p.categoryId = :categoryId
```

FILE: SearchProductList.java | JavaQuery
```java
package Shop;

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
```sql
select p
from Product p
where lower(p.name) like :keywords
```

FILE: GetSequence.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetSequence {

  public static TypedQuery<Sequence> getSequence(EntityManager em, Sequence sequence) {
    String jpql = """
        select s
        from Sequence s
        where s.name = :name""";
    TypedQuery<Sequence> query = em.createQuery(jpql, Sequence.class);
    query.setParameter("name", sequence.getName());
    return query;
  }

}
```

FILE: GetSequence.jpql | JpqlQuery
```sql
select s
from Sequence s
where s.name = :name
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder with the user's account email address (userEmail). It was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, OS version, shell, model name and current date). It was ignored for the translation; only the model name was used to fill the 'model' field of this report."
  ],
  "assumptions": [
    "The input files are in package org.mybatis.jpetstore.*. Following the instructions, all entity and query classes go in package Shop.",
    "Several source queries project columns from several tables into one domain object: Account from account, signon, profile and bannerdata; Item from item, product and inventory; Order from orders and orderstatus. These are translated as JPQL constructor expressions (select new Shop.X(...)) that return Account, Item or Order. This keeps the source's row multiplicity and its inner-join semantics, and it leaves unselected properties at their defaults, as MyBatis does (for example, Account.password stays null and Item.quantity stays 0 in getItemListByProduct). The public constructors this needs were added to Account, Item and Order.",
    "The joined tables were given extra entity classes so that JPQL can join them: Signon, Profile, BannerData, Inventory, OrderStatus, plus the id classes OrderStatusId and LineItemId. The supplier table is not mapped, because no query reads it.",
    "Account maps only the table account. password, favouriteCategoryId, languagePreference, listOption, bannerOption and bannerName are @Transient and are filled by the constructor. listOption and bannerOption are true when the int column is non-null and non-zero, as MyBatis rs.getBoolean behaves; a null value leaves them false.",
    "Order.status and Order.lineItems are @Transient. The entity name of Order is 'ShopOrder' because ORDER is a query-language keyword; the class name stays Order.",
    "Category and Product use property access (annotations on getters), so Hibernate calls the trimming setters as MyBatis does. The Item constructor calls Item.setItemId and Product.setProductId for the same reason.",
    "Item.supplierId is a primitive int over a nullable column. A @ColumnTransformer(read = \"coalesce(supplier, 0)\") yields 0 for null, which matches MyBatis leaving the primitive at 0. Item.product is mapped as a lazy @ManyToOne on productid, and Item.quantity is @Transient.",
    "Methods and constructors of the input that reference classes not supplied in the input (Cart, CartItem) cannot compile and were removed: LineItem(int, CartItem), Order.initOrder(Account, Cart) and Order.addLineItem(CartItem).",
    "Order.orderDate stays LocalDateTime over the SQL Server date column and is read as midnight of that date, as with MyBatis.",
    "The orderstatus column timestamp is mapped with a quoted name, which Hibernate renders as [timestamp].",
    "getInventoryQuantity returns TypedQuery<Integer>.",
    "getSequence takes the Sequence parameter as in the source and binds its name to :name. getLineItemsByOrderId and getOrder take int orderId.",
    "The MyBatis <cache/> second-level caches are not translated.",
    "The username and product id values come from the same table and column as the source projection (signon.username, item.productid), so values are equal even under case-insensitive join collations.",
    "Without ORDER BY, row order is unspecified, as in the source. getOrdersByUsername orders by orderDate, as in the source.",
    "searchProductList expects the caller to pass the LIKE pattern including wildcards, as the source does."
  ]
}
```