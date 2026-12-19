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

  @Id
  @Column(name = "USERID")
  private String username;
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
  @Column(name = "FAVCATEGORY", table = "PROFILE")
  private String favouriteCategoryId;
  @Column(name = "LANGPREF", table = "PROFILE")
  private String languagePreference;
  @Column(name = "MYLISTOPT", table = "PROFILE")
  private boolean listOption;
  @Column(name = "BANNEROPT", table = "PROFILE")
  private boolean bannerOption;
  @Transient
  private String bannerName;

  public String getUsername() { return username; }
  public void setUsername(String username) { this.username = username; }

  public String getPassword() { return null; }
  public void setPassword(String password) { }

  public String getEmail() { return email; }
  public void setEmail(String email) { this.email = email; }

  public String getFirstName() { return firstName; }
  public void setFirstName(String firstName) { this.firstName = firstName; }

  public String getLastName() { return lastName; }
  public void setLastName(String lastName) { this.lastName = lastName; }

  public String getStatus() { return status; }
  public void setStatus(String status) { this.status = status; }

  public String getAddress1() { return address1; }
  public void setAddress1(String address1) { this.address1 = address1; }

  public String getAddress2() { return address2; }
  public void setAddress2(String address2) { this.address2 = address2; }

  public String getCity() { return city; }
  public void setCity(String city) { this.city = city; }

  public String getState() { return state; }
  public void setState(String state) { this.state = state; }

  public String getZip() { return zip; }
  public void setZip(String zip) { this.zip = zip; }

  public String getCountry() { return country; }
  public void setCountry(String country) { this.country = country; }

  public String getPhone() { return phone; }
  public void setPhone(String phone) { this.phone = phone; }

  public String getFavouriteCategoryId() { return favouriteCategoryId; }
  public void setFavouriteCategoryId(String favouriteCategoryId) { this.favouriteCategoryId = favouriteCategoryId; }

  public String getLanguagePreference() { return languagePreference; }
  public void setLanguagePreference(String languagePreference) { this.languagePreference = languagePreference; }

  public boolean isListOption() { return listOption; }
  public void setListOption(boolean listOption) { this.listOption = listOption; }

  public boolean isBannerOption() { return bannerOption; }
  public void setBannerOption(boolean bannerOption) { this.bannerOption = bannerOption; }

  public String getBannerName() { return bannerName; }
  public void setBannerName(String bannerName) { this.bannerName = bannerName; }

}
```

FILE: Signon.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "SIGNON", schema = "{{schema}}")
public class Signon implements Serializable {

  @Id
  @Column(name = "USERNAME")
  private String username;
  @Column(name = "PASSWORD")
  private String password;

  public String getUsername() { return username; }
  public void setUsername(String username) { this.username = username; }

  public String getPassword() { return password; }
  public void setPassword(String password) { this.password = password; }

}
```

FILE: Profile.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "PROFILE", schema = "{{schema}}")
public class Profile implements Serializable {

  @Id
  @Column(name = "USERID")
  private String userId;
  @Column(name = "LANGPREF")
  private String langPreference;
  @Column(name = "FAVCATEGORY")
  private String favCategory;
  @Column(name = "MYLISTOPT")
  private boolean listOption;
  @Column(name = "BANNEROPT")
  private boolean bannerOption;

  public String getUserId() { return userId; }
  public void setUserId(String userId) { this.userId = userId; }

  public String getLangPreference() { return langPreference; }
  public void setLangPreference(String langPreference) { this.langPreference = langPreference; }

  public String getFavCategory() { return favCategory; }
  public void setFavCategory(String favCategory) { this.favCategory = favCategory; }

  public boolean isListOption() { return listOption; }
  public void setListOption(boolean listOption) { this.listOption = listOption; }

  public boolean isBannerOption() { return bannerOption; }
  public void setBannerOption(boolean bannerOption) { this.bannerOption = bannerOption; }

}
```

FILE: BannerData.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "BANNERDATA", schema = "{{schema}}")
public class BannerData implements Serializable {

  @Id
  @Column(name = "FAVCATEGORY")
  private String favCategory;
  @Column(name = "BANNERNAME")
  private String bannerName;

  public String getFavCategory() { return favCategory; }
  public void setFavCategory(String favCategory) { this.favCategory = favCategory; }

  public String getBannerName() { return bannerName; }
  public void setBannerName(String bannerName) { this.bannerName = bannerName; }

}
```

FILE: Inventory.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "INVENTORY", schema = "{{schema}}")
public class Inventory implements Serializable {

  @Id
  @Column(name = "ITEMID")
  private String itemId;
  @Column(name = "QTY")
  private int quantity;

  public String getItemId() { return itemId; }
  public void setItemId(String itemId) { this.itemId = itemId; }

  public int getQuantity() { return quantity; }
  public void setQuantity(int quantity) { this.quantity = quantity; }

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

  @Id
  @Column(name = "CATID")
  private String categoryId;
  @Column(name = "NAME")
  private String name;
  @Column(name = "DESCN")
  private String description;

  public String getCategoryId() { return categoryId; }
  public void setCategoryId(String categoryId) { this.categoryId = categoryId.trim(); }

  public String getName() { return name; }
  public void setName(String name) { this.name = name; }

  public String getDescription() { return description; }
  public void setDescription(String description) { this.description = description; }

  @Override
  public String toString() {
    return getCategoryId();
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

  @Id
  @Column(name = "PRODUCTID")
  private String productId;
  @Column(name = "CATEGORY")
  private String categoryId;
  @Column(name = "NAME")
  private String name;
  @Column(name = "DESCN")
  private String description;

  public String getProductId() { return productId; }
  public void setProductId(String productId) { this.productId = productId.trim(); }

  public String getCategoryId() { return categoryId; }
  public void setCategoryId(String categoryId) { this.categoryId = categoryId; }

  public String getName() { return name; }
  public void setName(String name) { this.name = name; }

  public String getDescription() { return description; }
  public void setDescription(String description) { this.description = description; }

  @Override
  public String toString() {
    return getName();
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

  @Id
  @Column(name = "ITEMID")
  private String itemId;
  @Column(name = "LISTPRICE")
  private BigDecimal listPrice;
  @Column(name = "UNITCOST")
  private BigDecimal unitCost;
  @Column(name = "SUPPLIER")
  private int supplierId;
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
  @ManyToOne(optional = false)
  @JoinColumn(name = "PRODUCTID", referencedColumnName = "PRODUCTID")
  private Product product;
  @Column(name = "QTY", table = "INVENTORY")
  private int quantity;

  public String getItemId() { return itemId; }
  public void setItemId(String itemId) { this.itemId = itemId.trim(); }

  public int getQuantity() { return quantity; }
  public void setQuantity(int quantity) { this.quantity = quantity; }

  public Product getProduct() { return product; }
  public void setProduct(Product product) { this.product = product; }

  public int getSupplierId() { return supplierId; }
  public void setSupplierId(int supplierId) { this.supplierId = supplierId; }

  public BigDecimal getListPrice() { return listPrice; }
  public void setListPrice(BigDecimal listPrice) { this.listPrice = listPrice; }

  public BigDecimal getUnitCost() { return unitCost; }
  public void setUnitCost(BigDecimal unitCost) { this.unitCost = unitCost; }

  public String getStatus() { return status; }
  public void setStatus(String status) { this.status = status; }

  public String getAttribute1() { return attribute1; }
  public void setAttribute1(String attribute1) { this.attribute1 = attribute1; }

  public String getAttribute2() { return attribute2; }
  public void setAttribute2(String attribute2) { this.attribute2 = attribute2; }

  public String getAttribute3() { return attribute3; }
  public void setAttribute3(String attribute3) { this.attribute3 = attribute3; }

  public String getAttribute4() { return attribute4; }
  public void setAttribute4(String attribute4) { this.attribute4 = attribute4; }

  public String getAttribute5() { return attribute5; }
  public void setAttribute5(String attribute5) { this.attribute5 = attribute5; }

  @Override
  public String toString() {
    return "(" + getItemId() + "-" + getProduct().getProductId() + ")";
  }

}
```

FILE: LineItemId.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;
import java.util.Objects;

public class LineItemId implements Serializable {

  private int orderId;
  private int lineNumber;

  public LineItemId() {
  }

  public LineItemId(int orderId, int lineNumber) {
    this.orderId = orderId;
    this.lineNumber = lineNumber;
  }

  public int getOrderId() { return orderId; }
  public void setOrderId(int orderId) { this.orderId = orderId; }

  public int getLineNumber() { return lineNumber; }
  public void setLineNumber(int lineNumber) { this.lineNumber = lineNumber; }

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

  @Id
  @Column(name = "ORDERID")
  private int orderId;
  @Id
  @Column(name = "LINENUM")
  private int lineNumber;
  @Column(name = "QUANTITY")
  private int quantity;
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

  public int getOrderId() { return orderId; }
  public void setOrderId(int orderId) { this.orderId = orderId; }

  public int getLineNumber() { return lineNumber; }
  public void setLineNumber(int lineNumber) { this.lineNumber = lineNumber; }

  public String getItemId() { return itemId; }
  public void setItemId(String itemId) { this.itemId = itemId; }

  public BigDecimal getUnitPrice() { return unitPrice; }
  public void setUnitPrice(BigDecimal unitprice) { this.unitPrice = unitprice; }

  public BigDecimal getTotal() { return total; }

  public Item getItem() { return item; }
  public void setItem(Item item) {
    this.item = item;
    calculateTotal();
  }

  public int getQuantity() { return quantity; }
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
package org.mybatis.jpetstore.domain;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.PrimaryKeyJoinColumn;
import jakarta.persistence.SecondaryTable;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

@Entity(name = "Orders")
@Table(name = "ORDERS", schema = "{{schema}}")
@SecondaryTable(name = "ORDERSTATUS", schema = "{{schema}}",
    pkJoinColumns = @PrimaryKeyJoinColumn(name = "ORDERID", referencedColumnName = "ORDERID"))
public class Order implements Serializable {

  private static final long serialVersionUID = 6321792448424424931L;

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
  @Column(name = "STATUS", table = "ORDERSTATUS")
  private String status;
  @Transient
  private List<LineItem> lineItems = new ArrayList<>();

  public int getOrderId() { return orderId; }
  public void setOrderId(int orderId) { this.orderId = orderId; }

  public String getUsername() { return username; }
  public void setUsername(String username) { this.username = username; }

  public LocalDateTime getOrderDate() { return orderDate; }
  public void setOrderDate(LocalDateTime orderDate) { this.orderDate = orderDate; }

  public String getShipAddress1() { return shipAddress1; }
  public void setShipAddress1(String shipAddress1) { this.shipAddress1 = shipAddress1; }

  public String getShipAddress2() { return shipAddress2; }
  public void setShipAddress2(String shipAddress2) { this.shipAddress2 = shipAddress2; }

  public String getShipCity() { return shipCity; }
  public void setShipCity(String shipCity) { this.shipCity = shipCity; }

  public String getShipState() { return shipState; }
  public void setShipState(String shipState) { this.shipState = shipState; }

  public String getShipZip() { return shipZip; }
  public void setShipZip(String shipZip) { this.shipZip = shipZip; }

  public String getShipCountry() { return shipCountry; }
  public void setShipCountry(String shipCountry) { this.shipCountry = shipCountry; }

  public String getBillAddress1() { return billAddress1; }
  public void setBillAddress1(String billAddress1) { this.billAddress1 = billAddress1; }

  public String getBillAddress2() { return billAddress2; }
  public void setBillAddress2(String billAddress2) { this.billAddress2 = billAddress2; }

  public String getBillCity() { return billCity; }
  public void setBillCity(String billCity) { this.billCity = billCity; }

  public String getBillState() { return billState; }
  public void setBillState(String billState) { this.billState = billState; }

  public String getBillZip() { return billZip; }
  public void setBillZip(String billZip) { this.billZip = billZip; }

  public String getBillCountry() { return billCountry; }
  public void setBillCountry(String billCountry) { this.billCountry = billCountry; }

  public String getCourier() { return courier; }
  public void setCourier(String courier) { this.courier = courier; }

  public BigDecimal getTotalPrice() { return totalPrice; }
  public void setTotalPrice(BigDecimal totalPrice) { this.totalPrice = totalPrice; }

  public String getBillToFirstName() { return billToFirstName; }
  public void setBillToFirstName(String billToFirstName) { this.billToFirstName = billToFirstName; }

  public String getBillToLastName() { return billToLastName; }
  public void setBillToLastName(String billToLastName) { this.billToLastName = billToLastName; }

  public String getShipToFirstName() { return shipToFirstName; }
  public void setShipToFirstName(String shipFoFirstName) { this.shipToFirstName = shipFoFirstName; }

  public String getShipToLastName() { return shipToLastName; }
  public void setShipToLastName(String shipToLastName) { this.shipToLastName = shipToLastName; }

  public String getCreditCard() { return creditCard; }
  public void setCreditCard(String creditCard) { this.creditCard = creditCard; }

  public String getExpiryDate() { return expiryDate; }
  public void setExpiryDate(String expiryDate) { this.expiryDate = expiryDate; }

  public String getCardType() { return cardType; }
  public void setCardType(String cardType) { this.cardType = cardType; }

  public String getLocale() { return locale; }
  public void setLocale(String locale) { this.locale = locale; }

  public String getStatus() { return status; }
  public void setStatus(String status) { this.status = status; }

  public void setLineItems(List<LineItem> lineItems) { this.lineItems = lineItems; }
  public List<LineItem> getLineItems() { return lineItems; }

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
package org.mybatis.jpetstore.domain;

import java.io.Serializable;
import java.util.Objects;

public class OrderStatusId implements Serializable {

  private int orderId;
  private int lineNumber;

  public OrderStatusId() {
  }

  public OrderStatusId(int orderId, int lineNumber) {
    this.orderId = orderId;
    this.lineNumber = lineNumber;
  }

  public int getOrderId() { return orderId; }
  public void setOrderId(int orderId) { this.orderId = orderId; }

  public int getLineNumber() { return lineNumber; }
  public void setLineNumber(int lineNumber) { this.lineNumber = lineNumber; }

  @Override
  public boolean equals(Object o) {
    if (this == o) {
      return true;
    }
    if (!(o instanceof OrderStatusId other)) {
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

FILE: OrderStatus.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "ORDERSTATUS", schema = "{{schema}}")
@IdClass(OrderStatusId.class)
public class OrderStatus implements Serializable {

  @Id
  @Column(name = "ORDERID")
  private int orderId;
  @Id
  @Column(name = "LINENUM")
  private int lineNumber;
  @Column(name = "STATUS")
  private String status;

  public int getOrderId() { return orderId; }
  public void setOrderId(int orderId) { this.orderId = orderId; }

  public int getLineNumber() { return lineNumber; }
  public void setLineNumber(int lineNumber) { this.lineNumber = lineNumber; }

  public String getStatus() { return status; }
  public void setStatus(String status) { this.status = status; }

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

  @Id
  @Column(name = "NAME")
  private String name;
  @Column(name = "NEXTID")
  private int nextId;

  public Sequence() {
  }

  public Sequence(String name, int nextId) {
    this.name = name;
    this.nextId = nextId;
  }

  public String getName() { return name; }
  public void setName(String name) { this.name = name; }

  public int getNextId() { return nextId; }
  public void setNextId(int nextId) { this.nextId = nextId; }

}
```

FILE: GetAccountByUsername.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsername {

  public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
    String jpql = """
        select a
        from Account a
        where a.username = :username
          and exists (select s from Signon s where s.username = a.username)
          and exists (select p from Profile p
                      where p.userId = a.username
                        and exists (select b from BannerData b where b.favCategory = p.favCategory))
        """;
    TypedQuery<Account> query = em.createQuery(jpql, Account.class);
    query.setParameter("username", username);
    return query;
  }

}
```

FILE: GetAccountByUsername.jpql | JpqlQuery
```text
select a
from Account a
where a.username = :username
  and exists (select s from Signon s where s.username = a.username)
  and exists (select p from Profile p
              where p.userId = a.username
                and exists (select b from BannerData b where b.favCategory = p.favCategory))
```

FILE: GetAccountByUsernameAndPassword.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsernameAndPassword {

  public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username,
      String password) {
    String jpql = """
        select a
        from Account a
        where a.username = :username
          and exists (select s from Signon s where s.username = a.username and s.password = :password)
          and exists (select p from Profile p
                      where p.userId = a.username
                        and exists (select b from BannerData b where b.favCategory = p.favCategory))
        """;
    TypedQuery<Account> query = em.createQuery(jpql, Account.class);
    query.setParameter("username", username);
    query.setParameter("password", password);
    return query;
  }

}
```

FILE: GetAccountByUsernameAndPassword.jpql | JpqlQuery
```text
select a
from Account a
where a.username = :username
  and exists (select s from Signon s where s.username = a.username and s.password = :password)
  and exists (select p from Profile p
              where p.userId = a.username
                and exists (select b from BannerData b where b.favCategory = p.favCategory))
```

FILE: GetCategoryList.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategoryList {

  public static TypedQuery<Category> getCategoryList(EntityManager em) {
    String jpql = """
        select c from Category c
        """;
    TypedQuery<Category> query = em.createQuery(jpql, Category.class);
    return query;
  }

}
```

FILE: GetCategoryList.jpql | JpqlQuery
```text
select c from Category c
```

FILE: GetCategory.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategory {

  public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
    String jpql = """
        select c from Category c where c.categoryId = :categoryId
        """;
    TypedQuery<Category> query = em.createQuery(jpql, Category.class);
    query.setParameter("categoryId", categoryId);
    return query;
  }

}
```

FILE: GetCategory.jpql | JpqlQuery
```text
select c from Category c where c.categoryId = :categoryId
```

FILE: GetProductListByCategory.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProductListByCategory {

  public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
    String jpql = """
        select p from Product p where p.categoryId = :categoryId
        """;
    TypedQuery<Product> query = em.createQuery(jpql, Product.class);
    query.setParameter("categoryId", categoryId);
    return query;
  }

}
```

FILE: GetProductListByCategory.jpql | JpqlQuery
```text
select p from Product p where p.categoryId = :categoryId
```

FILE: GetProduct.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProduct {

  public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
    String jpql = """
        select p from Product p where p.productId = :productId
        """;
    TypedQuery<Product> query = em.createQuery(jpql, Product.class);
    query.setParameter("productId", productId);
    return query;
  }

}
```

FILE: GetProduct.jpql | JpqlQuery
```text
select p from Product p where p.productId = :productId
```

FILE: SearchProductList.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class SearchProductList {

  public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
    String jpql = """
        select p from Product p where lower(p.name) like :keywords
        """;
    TypedQuery<Product> query = em.createQuery(jpql, Product.class);
    query.setParameter("keywords", keywords);
    return query;
  }

}
```

FILE: SearchProductList.jpql | JpqlQuery
```text
select p from Product p where lower(p.name) like :keywords
```

FILE: GetItemListByProduct.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItemListByProduct {

  public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
    String jpql = """
        select i from Item i join i.product p where p.productId = :productId
        """;
    TypedQuery<Item> query = em.createQuery(jpql, Item.class);
    query.setParameter("productId", productId);
    return query;
  }

}
```

FILE: GetItemListByProduct.jpql | JpqlQuery
```text
select i from Item i join i.product p where p.productId = :productId
```

FILE: GetItem.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItem {

  public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
    String jpql = """
        select i
        from Item i
        join i.product p
        where i.itemId = :itemId
          and exists (select v from Inventory v where v.itemId = i.itemId)
        """;
    TypedQuery<Item> query = em.createQuery(jpql, Item.class);
    query.setParameter("itemId", itemId);
    return query;
  }

}
```

FILE: GetItem.jpql | JpqlQuery
```text
select i
from Item i
join i.product p
where i.itemId = :itemId
  and exists (select v from Inventory v where v.itemId = i.itemId)
```

FILE: GetInventoryQuantity.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetInventoryQuantity {

  public static Query getInventoryQuantity(EntityManager em, String itemId) {
    String jpql = """
        select v.quantity from Inventory v where v.itemId = :itemId
        """;
    Query query = em.createQuery(jpql);
    query.setParameter("itemId", itemId);
    return query;
  }

}
```

FILE: GetInventoryQuantity.jpql | JpqlQuery
```text
select v.quantity from Inventory v where v.itemId = :itemId
```

FILE: GetLineItemsByOrderId.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetLineItemsByOrderId {

  public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
    String jpql = """
        select l from LineItem l where l.orderId = :orderId
        """;
    TypedQuery<LineItem> query = em.createQuery(jpql, LineItem.class);
    query.setParameter("orderId", orderId);
    return query;
  }

}
```

FILE: GetLineItemsByOrderId.jpql | JpqlQuery
```text
select l from LineItem l where l.orderId = :orderId
```

FILE: GetOrder.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrder {

  public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
    String jpql = """
        select o
        from Orders o
        where o.orderId = :orderId
          and exists (select s from OrderStatus s where s.orderId = o.orderId)
        """;
    TypedQuery<Order> query = em.createQuery(jpql, Order.class);
    query.setParameter("orderId", orderId);
    return query;
  }

}
```

FILE: GetOrder.jpql | JpqlQuery
```text
select o
from Orders o
where o.orderId = :orderId
  and exists (select s from OrderStatus s where s.orderId = o.orderId)
```

FILE: GetOrdersByUsername.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrdersByUsername {

  public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
    String jpql = """
        select o
        from Orders o
        where o.username = :username
          and exists (select s from OrderStatus s where s.orderId = o.orderId)
        order by o.orderDate
        """;
    TypedQuery<Order> query = em.createQuery(jpql, Order.class);
    query.setParameter("username", username);
    return query;
  }

}
```

FILE: GetOrdersByUsername.jpql | JpqlQuery
```text
select o
from Orders o
where o.username = :username
  and exists (select s from OrderStatus s where s.orderId = o.orderId)
order by o.orderDate
```

FILE: GetSequence.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetSequence {

  public static TypedQuery<Sequence> getSequence(EntityManager em, Sequence sequence) {
    String jpql = """
        select s from Sequence s where s.name = :name
        """;
    TypedQuery<Sequence> query = em.createQuery(jpql, Sequence.class);
    query.setParameter("name", sequence.getName());
    return query;
  }

}
```

FILE: GetSequence.jpql | JpqlQuery
```text
select s from Sequence s where s.name = :name
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All classes use the package org.mybatis.jpetstore.domain, the namespace of the input domain classes. Every table is written in the schema {{schema}}.",
    "Only the fourteen select statements are translated. The write statements were left out of the input XML files, so the translation has no query for them, although the input mapper interfaces still declare them.",
    "The input references Cart and CartItem, which are not part of the input. The LineItem constructor taking a CartItem, and Order.initOrder and Order.addLineItem(CartItem), are left out so the files compile without those classes.",
    "Table layouts were taken from the column names used in the input SQL with the usual JPetStore key columns: ACCOUNT.USERID, PROFILE.USERID, SIGNON.USERNAME, BANNERDATA.FAVCATEGORY, CATEGORY.CATID, PRODUCT.PRODUCTID, ITEM.ITEMID, INVENTORY.ITEMID, ORDERS.ORDERID, ORDERSTATUS and LINEITEM keyed by (ORDERID, LINENUM), SEQUENCE.NAME. Identifiers are strings except the integer order, line and supplier keys. These are assumptions, not verified against the database.",
    "Account profile columns (LANGPREF, FAVCATEGORY, MYLISTOPT, BANNEROPT) are mapped through a secondary table PROFILE joined on USERID. Order status (STATUS) is mapped through a secondary table ORDERSTATUS joined on ORDERID. Item quantity (QTY) is mapped through a secondary table INVENTORY joined on ITEMID.",
    "Account.bannerName is marked @Transient and is not filled by the queries. The banner name lives in BANNERDATA, reached through PROFILE.FAVCATEGORY, which a secondary table keyed on USERID cannot express. The queries still keep only accounts with a matching BANNERDATA row, as the MyBatis INNER JOIN did, but bannerName is null in the returned objects. This is a known difference from the MyBatis result.",
    "Item.quantity is an int, so every item must have an INVENTORY row; otherwise the load fails on a null primitive. The MyBatis getItemListByProduct query did not read quantity and did not require an INVENTORY row, so this is a possible difference in the edge case of an item without inventory.",
    "Entity classes Signon, Profile, BannerData, Inventory, OrderStatus and Sequence are added so the JPQL can express the original joins and filters with the same conditions. MyBatis INNER JOIN conditions are written as exists subqueries, which keep the same rows when the joined keys are unique.",
    "The entity name of class Order is Orders in JPQL, because ORDER is a reserved word in the query language. The class name stays Order.",
    "LineItem.item and Order.lineItems are @Transient, because the MyBatis queries never filled them either. LineItem.total is @Transient and has only a getter, as in the input.",
    "LineItem uses @IdClass(LineItemId) on ORDERID and LINENUM. OrderStatus uses @IdClass(OrderStatusId) on the same key. Item.product is a ManyToOne on PRODUCTID with the default eager fetch.",
    "getInventoryQuantity is a scalar projection, so it returns Query. Its result is an Integer rather than an int, because a scalar query returns a boxed value.",
    "getSequence keeps the source parameter Sequence sequence. The SQL's #{name} is bound to sequence.getName() through the JPQL parameter name.",
    "The MyBatis ORDER BY ORDERDATE of getOrdersByUsername is written as order by o.orderDate. The one-row-per-order assumption for ORDERSTATUS means no duplicate orders arise from the join.",
    "The JPQL in each Java query file is the same text as its .jpql file, held in a Java text block. Methods return TypedQuery<TEntity> with the entity class as the result type, except getInventoryQuantity, which returns Query.",
    "The <cache /> elements of the mapper XML are not translated, because no configuration is supplied.",
    "The Account, Category, Product and Item setters keep the trim calls of the input. Hibernate uses field access here, so those setters are not called on load.",
    "Javadoc comments and the input license headers are not carried over into the translated files.",
    "The translation was not compiled or run against SQL Server 2022. Hibernate boot-time mapping validation for the secondary tables and the IdClass entities is not verified."
  ]
}
```