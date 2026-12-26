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

import java.io.Serializable;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;

import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;
import org.hibernate.annotations.Synchronize;

/**
 * The Class Account. One instance is one row of ACCOUNT joined with SIGNON, PROFILE and BANNERDATA, exactly as the
 * source queries join them.
 */
@Entity
@Immutable
@Subselect("""
    select
      ACCOUNT.USERID as USERID,
      SIGNON.USERNAME as USERNAME,
      SIGNON.PASSWORD as PASSWORD,
      ACCOUNT.EMAIL as EMAIL,
      ACCOUNT.FIRSTNAME as FIRSTNAME,
      ACCOUNT.LASTNAME as LASTNAME,
      ACCOUNT.STATUS as STATUS,
      ACCOUNT.ADDR1 as ADDR1,
      ACCOUNT.ADDR2 as ADDR2,
      ACCOUNT.CITY as CITY,
      ACCOUNT.STATE as STATE,
      ACCOUNT.ZIP as ZIP,
      ACCOUNT.COUNTRY as COUNTRY,
      ACCOUNT.PHONE as PHONE,
      PROFILE.LANGPREF as LANGPREF,
      PROFILE.FAVCATEGORY as FAVCATEGORY,
      coalesce(PROFILE.MYLISTOPT, 0) as MYLISTOPT,
      coalesce(PROFILE.BANNEROPT, 0) as BANNEROPT,
      BANNERDATA.BANNERNAME as BANNERNAME
    from {{schema}}.ACCOUNT
    inner join {{schema}}.SIGNON on SIGNON.USERNAME = ACCOUNT.USERID
    inner join {{schema}}.PROFILE on PROFILE.USERID = ACCOUNT.USERID
    inner join {{schema}}.BANNERDATA on PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
    """)
@Synchronize({ "{{schema}}.ACCOUNT", "{{schema}}.SIGNON", "{{schema}}.PROFILE", "{{schema}}.BANNERDATA" })
@Access(AccessType.PROPERTY)
public class Account implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = 8751282105532159742L;

  /** The user id (ACCOUNT.USERID), the identifier of the row. */
  private String userId;
  /** The username. */
  private String username;
  /** The password. */
  private String password;
  /** The email. */
  private String email;
  /** The first name. */
  private String firstName;
  /** The last name. */
  private String lastName;
  /** The status. */
  private String status;
  /** The address1. */
  private String address1;
  /** The address2. */
  private String address2;
  /** The city. */
  private String city;
  /** The state. */
  private String state;
  /** The zip. */
  private String zip;
  /** The country. */
  private String country;
  /** The phone. */
  private String phone;
  /** The favourite category id. */
  private String favouriteCategoryId;
  /** The language preference. */
  private String languagePreference;
  /** The list option. */
  private boolean listOption;
  /** The banner option. */
  private boolean bannerOption;
  /** The banner name. */
  private String bannerName;

  @Id
  @Column(name = "USERID")
  public String getUserId() {
    return userId;
  }

  public void setUserId(String userId) {
    this.userId = userId;
  }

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

  @Column(name = "FAVCATEGORY")
  public String getFavouriteCategoryId() {
    return favouriteCategoryId;
  }

  public void setFavouriteCategoryId(String favouriteCategoryId) {
    this.favouriteCategoryId = favouriteCategoryId;
  }

  @Column(name = "LANGPREF")
  public String getLanguagePreference() {
    return languagePreference;
  }

  public void setLanguagePreference(String languagePreference) {
    this.languagePreference = languagePreference;
  }

  @Column(name = "MYLISTOPT")
  public boolean isListOption() {
    return listOption;
  }

  public void setListOption(boolean listOption) {
    this.listOption = listOption;
  }

  @Column(name = "BANNEROPT")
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

import java.io.Serializable;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * The Class Category.
 */
@Entity
@Table(name = "CATEGORY", schema = "{{schema}}")
@Access(AccessType.PROPERTY)
public class Category implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = 3992469837058393712L;

  /** The category id. */
  private String categoryId;
  /** The name. */
  private String name;
  /** The description. */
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

import java.io.Serializable;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * The Class Product.
 */
@Entity
@Table(name = "PRODUCT", schema = "{{schema}}")
@Access(AccessType.PROPERTY)
public class Product implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = -7492639752670189553L;

  /** The product id. */
  private String productId;
  /** The category id. */
  private String categoryId;
  /** The name. */
  private String name;
  /** The description. */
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

import java.io.Serializable;
import java.math.BigDecimal;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.PrimaryKeyJoinColumn;
import jakarta.persistence.SecondaryTable;
import jakarta.persistence.Table;

import org.hibernate.annotations.ColumnTransformer;

/**
 * The Class Item. The quantity comes from the INVENTORY row of the item, the product from PRODUCT.
 */
@Entity
@Table(name = "ITEM", schema = "{{schema}}")
@SecondaryTable(
    name = "INVENTORY",
    schema = "{{schema}}",
    pkJoinColumns = @PrimaryKeyJoinColumn(name = "ITEMID", referencedColumnName = "ITEMID"))
@Access(AccessType.PROPERTY)
public class Item implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = -2159121673445254631L;

  /** The item id. */
  private String itemId;
  /** The list price. */
  private BigDecimal listPrice;
  /** The unit cost. */
  private BigDecimal unitCost;
  /** The supplier id. */
  private int supplierId;
  /** The status. */
  private String status;
  /** The attribute1. */
  private String attribute1;
  /** The attribute2. */
  private String attribute2;
  /** The attribute3. */
  private String attribute3;
  /** The attribute4. */
  private String attribute4;
  /** The attribute5. */
  private String attribute5;
  /** The product. */
  private Product product;
  /** The quantity. */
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
  @ColumnTransformer(read = "coalesce(QTY, 0)")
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
  @ColumnTransformer(read = "coalesce(SUPPLIER, 0)")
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
package Shop;

import java.io.Serializable;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * The Class Inventory: one row of the table INVENTORY, which the source queries read directly
 * (getInventoryQuantity) and join to ITEM (getItem).
 */
@Entity
@Table(name = "INVENTORY", schema = "{{schema}}")
@Access(AccessType.PROPERTY)
public class Inventory implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = 1L;

  /** The item id. */
  private String itemId;
  /** The quantity. */
  private int quantity;

  @Id
  @Column(name = "ITEMID")
  public String getItemId() {
    return itemId;
  }

  public void setItemId(String itemId) {
    this.itemId = itemId;
  }

  @Column(name = "QTY")
  public int getQuantity() {
    return quantity;
  }

  public void setQuantity(int quantity) {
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

// This file was modified from its original.
package Shop;

import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Objects;
import java.util.Optional;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

import org.hibernate.annotations.ColumnTransformer;

/**
 * The Class LineItem.
 */
@Entity
@Table(name = "LINEITEM", schema = "{{schema}}")
@IdClass(LineItem.LineItemId.class)
@Access(AccessType.PROPERTY)
public class LineItem implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = 6804536240033522156L;

  /** The order id. */
  private int orderId;
  /** The line number. */
  private int lineNumber;
  /** The quantity. */
  private int quantity;
  /** The item id. */
  private String itemId;
  /** The unit price. */
  private BigDecimal unitPrice;
  /** The item. */
  private Item item;
  /** The total. */
  private BigDecimal total;

  /**
   * Instantiates a new line item.
   */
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
  @ColumnTransformer(read = "coalesce(QUANTITY, 0)")
  public int getQuantity() {
    return quantity;
  }

  public void setQuantity(int quantity) {
    this.quantity = quantity;
    calculateTotal();
  }

  /**
   * Calculate total.
   */
  private void calculateTotal() {
    total = Optional.ofNullable(item).map(Item::getListPrice).map(v -> v.multiply(new BigDecimal(quantity)))
        .orElse(null);
  }

  /**
   * The identifier of a line item: the order id and the line number.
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

// This file was modified from its original.
package Shop;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;
import java.util.Objects;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Transient;

import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;
import org.hibernate.annotations.Synchronize;

/**
 * The Class Order. One instance is one row of ORDERS joined with ORDERSTATUS, exactly as the source queries join
 * them: an order with several status rows gives several instances, told apart by the line number of the status row.
 */
@Entity
@Immutable
@Subselect("""
    select
      ORDERS.ORDERID as ORDERID,
      ORDERSTATUS.LINENUM as STATUSLINENUM,
      BILLADDR1,
      BILLADDR2,
      BILLCITY,
      BILLCOUNTRY,
      BILLSTATE,
      BILLTOFIRSTNAME,
      BILLTOLASTNAME,
      BILLZIP,
      SHIPADDR1,
      SHIPADDR2,
      SHIPCITY,
      SHIPCOUNTRY,
      SHIPSTATE,
      SHIPTOFIRSTNAME,
      SHIPTOLASTNAME,
      SHIPZIP,
      CARDTYPE,
      COURIER,
      CREDITCARD,
      EXPRDATE,
      LOCALE,
      ORDERDATE,
      TOTALPRICE,
      USERID,
      STATUS
    from {{schema}}.ORDERS
    inner join {{schema}}.ORDERSTATUS on ORDERS.ORDERID = ORDERSTATUS.ORDERID
    """)
@Synchronize({ "{{schema}}.ORDERS", "{{schema}}.ORDERSTATUS" })
@IdClass(Order.OrderId.class)
@Access(AccessType.PROPERTY)
public class Order implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = 6321792448424424931L;

  /** The order id. */
  private int orderId;
  /** The line number of the status row (ORDERSTATUS.LINENUM). */
  private int statusLineNumber;
  /** The username. */
  private String username;
  /** The order date. */
  private LocalDateTime orderDate;
  /** The ship address1. */
  private String shipAddress1;
  /** The ship address2. */
  private String shipAddress2;
  /** The ship city. */
  private String shipCity;
  /** The ship state. */
  private String shipState;
  /** The ship zip. */
  private String shipZip;
  /** The ship country. */
  private String shipCountry;
  /** The bill address1. */
  private String billAddress1;
  /** The bill address2. */
  private String billAddress2;
  /** The bill city. */
  private String billCity;
  /** The bill state. */
  private String billState;
  /** The bill zip. */
  private String billZip;
  /** The bill country. */
  private String billCountry;
  /** The courier. */
  private String courier;
  /** The total price. */
  private BigDecimal totalPrice;
  /** The bill to first name. */
  private String billToFirstName;
  /** The bill to last name. */
  private String billToLastName;
  /** The ship to first name. */
  private String shipToFirstName;
  /** The ship to last name. */
  private String shipToLastName;
  /** The credit card. */
  private String creditCard;
  /** The expiry date. */
  private String expiryDate;
  /** The card type. */
  private String cardType;
  /** The locale. */
  private String locale;
  /** The status. */
  private String status;
  /** The line items. */
  private List<LineItem> lineItems = new ArrayList<>();

  @Id
  @Column(name = "ORDERID")
  public int getOrderId() {
    return orderId;
  }

  public void setOrderId(int orderId) {
    this.orderId = orderId;
  }

  @Id
  @Column(name = "STATUSLINENUM")
  public int getStatusLineNumber() {
    return statusLineNumber;
  }

  public void setStatusLineNumber(int statusLineNumber) {
    this.statusLineNumber = statusLineNumber;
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

  @Column(name = "STATUS")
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
  @Transient
  public String getFormattedOrderDate() {
    return orderDate.format(ORDER_DATE_FORMATTER);
  }

  /** The Constant ORDER_DATE_FORMATTER. */
  private static final DateTimeFormatter ORDER_DATE_FORMATTER = DateTimeFormatter.ofPattern("yyyy/MM/dd HH:mm:ss");

  /**
   * The identifier of a row: the order id and the line number of the status row.
   */
  public static class OrderId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int orderId;
    private int statusLineNumber;

    public OrderId() {
    }

    public OrderId(int orderId, int statusLineNumber) {
      this.orderId = orderId;
      this.statusLineNumber = statusLineNumber;
    }

    public int getOrderId() {
      return orderId;
    }

    public void setOrderId(int orderId) {
      this.orderId = orderId;
    }

    public int getStatusLineNumber() {
      return statusLineNumber;
    }

    public void setStatusLineNumber(int statusLineNumber) {
      this.statusLineNumber = statusLineNumber;
    }

    @Override
    public boolean equals(Object other) {
      if (this == other) {
        return true;
      }
      if (!(other instanceof OrderId)) {
        return false;
      }
      OrderId that = (OrderId) other;
      return orderId == that.orderId && statusLineNumber == that.statusLineNumber;
    }

    @Override
    public int hashCode() {
      return Objects.hash(orderId, statusLineNumber);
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

// This file was modified from its original.
package Shop;

import java.io.Serializable;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

import org.hibernate.annotations.ColumnTransformer;

/**
 * The Class Sequence.
 */
@Entity
@Table(name = "SEQUENCE", schema = "{{schema}}")
@Access(AccessType.PROPERTY)
public class Sequence implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = 8278780133180137281L;

  /** The name. */
  private String name;
  /** The next id. */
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

  @Id
  @Column(name = "NAME")
  public String getName() {
    return name;
  }

  public void setName(String name) {
    this.name = name;
  }

  @Column(name = "NEXTID")
  @ColumnTransformer(read = "coalesce(NEXTID, 0)")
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
// Translated from AccountMapper.java / AccountMapper.xml of MyBatis JPetStore (Apache License 2.0); modified.
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsername {

  public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
    TypedQuery<Account> query = em.createQuery(
        "select a from Account a where a.userId = :username",
        Account.class);
    query.setParameter("username", username);
    return query;
  }

}
```

FILE: GetAccountByUsername.jpql | JpqlQuery
```
select a from Account a where a.userId = :username
```

FILE: GetAccountByUsernameAndPassword.java | JavaQuery
```java
// Translated from AccountMapper.java / AccountMapper.xml of MyBatis JPetStore (Apache License 2.0); modified.
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsernameAndPassword {

  public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username,
      String password) {
    TypedQuery<Account> query = em.createQuery(
        "select a from Account a where a.userId = :username and a.password = :password",
        Account.class);
    query.setParameter("username", username);
    query.setParameter("password", password);
    return query;
  }

}
```

FILE: GetAccountByUsernameAndPassword.jpql | JpqlQuery
```
select a from Account a where a.userId = :username and a.password = :password
```

FILE: GetCategory.java | JavaQuery
```java
// Translated from CategoryMapper.java / CategoryMapper.xml of MyBatis JPetStore (Apache License 2.0); modified.
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategory {

  public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
    TypedQuery<Category> query = em.createQuery(
        "select c from Category c where c.categoryId = :categoryId",
        Category.class);
    query.setParameter("categoryId", categoryId);
    return query;
  }

}
```

FILE: GetCategory.jpql | JpqlQuery
```
select c from Category c where c.categoryId = :categoryId
```

FILE: GetCategoryList.java | JavaQuery
```java
// Translated from CategoryMapper.java / CategoryMapper.xml of MyBatis JPetStore (Apache License 2.0); modified.
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategoryList {

  public static TypedQuery<Category> getCategoryList(EntityManager em) {
    TypedQuery<Category> query = em.createQuery(
        "select c from Category c",
        Category.class);
    return query;
  }

}
```

FILE: GetCategoryList.jpql | JpqlQuery
```
select c from Category c
```

FILE: GetItemListByProduct.java | JavaQuery
```java
// Translated from ItemMapper.java / ItemMapper.xml of MyBatis JPetStore (Apache License 2.0); modified.
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItemListByProduct {

  public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
    TypedQuery<Item> query = em.createQuery(
        "select i from Item i join fetch i.product where i.product.productId = :productId",
        Item.class);
    query.setParameter("productId", productId);
    return query;
  }

}
```

FILE: GetItemListByProduct.jpql | JpqlQuery
```
select i from Item i join fetch i.product where i.product.productId = :productId
```

FILE: GetItem.java | JavaQuery
```java
// Translated from ItemMapper.java / ItemMapper.xml of MyBatis JPetStore (Apache License 2.0); modified.
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItem {

  public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
    TypedQuery<Item> query = em.createQuery(
        "select i from Item i join fetch i.product join Inventory v on v.itemId = i.itemId where i.itemId = :itemId",
        Item.class);
    query.setParameter("itemId", itemId);
    return query;
  }

}
```

FILE: GetItem.jpql | JpqlQuery
```
select i from Item i join fetch i.product join Inventory v on v.itemId = i.itemId where i.itemId = :itemId
```

FILE: GetInventoryQuantity.java | JavaQuery
```java
// Translated from ItemMapper.java / ItemMapper.xml of MyBatis JPetStore (Apache License 2.0); modified.
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetInventoryQuantity {

  public static Query getInventoryQuantity(EntityManager em, String itemId) {
    // The result type Object[] makes every row an Object[] of one element (the quantity).
    Query query = em.createQuery(
        "select v.quantity from Inventory v where v.itemId = :itemId",
        Object[].class);
    query.setParameter("itemId", itemId);
    return query;
  }

}
```

FILE: GetInventoryQuantity.jpql | JpqlQuery
```
select v.quantity from Inventory v where v.itemId = :itemId
```

FILE: GetLineItemsByOrderId.java | JavaQuery
```java
// Translated from LineItemMapper.java / LineItemMapper.xml of MyBatis JPetStore (Apache License 2.0); modified.
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetLineItemsByOrderId {

  public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
    TypedQuery<LineItem> query = em.createQuery(
        "select l from LineItem l where l.orderId = :orderId",
        LineItem.class);
    query.setParameter("orderId", orderId);
    return query;
  }

}
```

FILE: GetLineItemsByOrderId.jpql | JpqlQuery
```
select l from LineItem l where l.orderId = :orderId
```

FILE: GetOrder.java | JavaQuery
```java
// Translated from OrderMapper.java / OrderMapper.xml of MyBatis JPetStore (Apache License 2.0); modified.
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrder {

  public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
    TypedQuery<Order> query = em.createQuery(
        "select o from Order o where o.orderId = :orderId",
        Order.class);
    query.setParameter("orderId", orderId);
    return query;
  }

}
```

FILE: GetOrder.jpql | JpqlQuery
```
select o from Order o where o.orderId = :orderId
```

FILE: GetOrdersByUsername.java | JavaQuery
```java
// Translated from OrderMapper.java / OrderMapper.xml of MyBatis JPetStore (Apache License 2.0); modified.
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrdersByUsername {

  public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
    TypedQuery<Order> query = em.createQuery(
        "select o from Order o where o.username = :username order by o.orderDate",
        Order.class);
    query.setParameter("username", username);
    return query;
  }

}
```

FILE: GetOrdersByUsername.jpql | JpqlQuery
```
select o from Order o where o.username = :username order by o.orderDate
```

FILE: GetProduct.java | JavaQuery
```java
// Translated from ProductMapper.java / ProductMapper.xml of MyBatis JPetStore (Apache License 2.0); modified.
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProduct {

  public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
    TypedQuery<Product> query = em.createQuery(
        "select p from Product p where p.productId = :productId",
        Product.class);
    query.setParameter("productId", productId);
    return query;
  }

}
```

FILE: GetProduct.jpql | JpqlQuery
```
select p from Product p where p.productId = :productId
```

FILE: GetProductListByCategory.java | JavaQuery
```java
// Translated from ProductMapper.java / ProductMapper.xml of MyBatis JPetStore (Apache License 2.0); modified.
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProductListByCategory {

  public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
    TypedQuery<Product> query = em.createQuery(
        "select p from Product p where p.categoryId = :categoryId",
        Product.class);
    query.setParameter("categoryId", categoryId);
    return query;
  }

}
```

FILE: GetProductListByCategory.jpql | JpqlQuery
```
select p from Product p where p.categoryId = :categoryId
```

FILE: SearchProductList.java | JavaQuery
```java
// Translated from ProductMapper.java / ProductMapper.xml of MyBatis JPetStore (Apache License 2.0); modified.
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class SearchProductList {

  public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
    TypedQuery<Product> query = em.createQuery(
        "select p from Product p where lower(p.name) like :keywords",
        Product.class);
    query.setParameter("keywords", keywords);
    return query;
  }

}
```

FILE: SearchProductList.jpql | JpqlQuery
```
select p from Product p where lower(p.name) like :keywords
```

FILE: GetSequence.java | JavaQuery
```java
// Translated from SequenceMapper.java / SequenceMapper.xml of MyBatis JPetStore (Apache License 2.0); modified.
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetSequence {

  public static TypedQuery<Sequence> getSequence(EntityManager em, String name) {
    TypedQuery<Sequence> query = em.createQuery(
        "select s from Sequence s where s.name = :name",
        Sequence.class);
    query.setParameter("name", name);
    return query;
  }

}
```

FILE: GetSequence.jpql | JpqlQuery
```
select s from Sequence s where s.name = :name
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached automatically by the interface, containing the user's email address. It was ignored and not used anywhere in the answer.",
    "Environment information in the system prompt (working directory, platform, shell, OS version, current date, model name). It was ignored, except the model name, which is used only for the 'model' field of this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from this message and from what I know of Hibernate ORM, MyBatis and the JPetStore schema.",
    "Package: all classes are in the package Shop, as the task writes it literally (`package Shop;`), not in org.mybatis.jpetstore.domain.",
    "Naming: each query is a class named after the query in PascalCase (e.g. GetAccountByUsername.java) with one static method in the source's camelCase name (getAccountByUsername); the JPQL file has the same base name.",
    "Keys: the message gives no DDL, so I assumed the primary keys of the standard JPetStore schema: ACCOUNT(USERID), SIGNON(USERNAME), PROFILE(USERID), BANNERDATA(FAVCATEGORY), CATEGORY(CATID), PRODUCT(PRODUCTID), ITEM(ITEMID), INVENTORY(ITEMID), ORDERS(ORDERID), ORDERSTATUS(ORDERID, LINENUM), LINEITEM(ORDERID, LINENUM), SEQUENCE(NAME).",
    "ORDERSTATUS.LINENUM: this column is not named anywhere in the input. If it does not exist, or (ORDERID, LINENUM) is not unique, getOrder and getOrdersByUsername fail or collapse rows.",
    "Order: mapped with Hibernate's @Subselect over ORDERS inner join ORDERSTATUS (the join of the source queries), read-only (@Immutable). Its identifier is (orderId, statusLineNumber), so an order with several status rows gives one entity per joined row, as the source does. statusLineNumber and the nested id class Order.OrderId are additions that Hibernate's identity requires.",
    "Account: mapped with @Subselect over ACCOUNT, SIGNON, PROFILE and BANNERDATA with the inner joins of the source, read-only (@Immutable). The added property userId (ACCOUNT.USERID) is the identifier and the column both queries filter on; username is SIGNON.USERNAME as in the source.",
    "Account.password: mapped to SIGNON.PASSWORD so that getAccountByUsernameAndPassword can filter on it. Returned accounts therefore carry the password, where the source leaves it null; the caller does not read that field.",
    "Item: mapped to ITEM, with quantity from INVENTORY as a secondary table (left join) and product as a many-to-one to PRODUCT, fetched with an inner join in both item queries as the source joins PRODUCT.",
    "Item.quantity in getItemListByProduct: it is filled from INVENTORY there, where the source leaves it 0; the caller does not read quantity for that query.",
    "getItem: the inner join to INVENTORY of the source is an entity join to the added entity Inventory, so items without an inventory row are excluded as in the source.",
    "Inventory: an added entity for the table INVENTORY, needed by getInventoryQuantity and getItem.",
    "NULL into primitives: MyBatis leaves a primitive property at 0/false when the column is NULL. This is reproduced with coalesce(..., 0), via @ColumnTransformer on Item.supplierId, Item.quantity, LineItem.quantity and Sequence.nextId, and inside the subselect for Account.listOption and Account.bannerOption. Key columns are assumed NOT NULL.",
    "Boolean columns: PROFILE.MYLISTOPT and PROFILE.BANNEROPT are assumed numeric (INT or BIT) and are read with getBoolean, as MyBatis reads them.",
    "Property access: all entities use property access, so Hibernate fills them through the setters as MyBatis does. The trimming setters of Category.categoryId, Product.productId and Item.itemId therefore apply to loaded values exactly as in the source.",
    "Trimmed identifiers: a trimmed id may differ from the stored key; this is harmless here because the caller never flushes.",
    "Removed members: Order.initOrder(Account, Cart), Order.addLineItem(CartItem) and the constructor LineItem(int, CartItem) are dropped, because Cart and CartItem are not part of the input and the files must compile on their own.",
    "Transient members: Order.lineItems, LineItem.item and LineItem.total are @Transient, because no query of the input maps them.",
    "getInventoryQuantity: created with em.createQuery(jpql, Object[].class) and returned as Query, so that each row is an Object[] with the quantity as its only element, as the task describes projection rows. A plain em.createQuery(jpql) would return bare Integer rows for a single select item.",
    "getInventoryQuantity alias: the alias `value` of the source is not written in the JPQL, because VALUE is a JPQL keyword; the row is positional.",
    "getSequence: translated although it is not in the caller's list. Its parameter is `String name` (the SQL parameter #{name} of the source), not the Sequence object the mapper method takes.",
    "Untranslated mapper methods: the methods declared without a statement in the given XML (insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, updateInventoryQuantity, insertLineItem, insertOrder, insertOrderStatus, updateSequence) have no SQL to translate and are not translated.",
    "Cache: the MyBatis <cache/> elements are not carried over; the caller runs with shared cache mode NONE.",
    "getOrdersByUsername ordering: it orders by ORDERDATE only, as the source does. The order of rows with equal ORDERDATE is left to the server in both versions.",
    "Order.orderDate: read as LocalDateTime from ORDERDATE whatever its SQL type (date, datetime or datetime2); process and server are in UTC.",
    "@Synchronize: it lists the schema-qualified base tables of the two subselect entities; it only affects auto-flush bookkeeping.",
    "Licence headers: the Apache licence header of the source files is kept on the entity classes derived from them."
  ]
}
```