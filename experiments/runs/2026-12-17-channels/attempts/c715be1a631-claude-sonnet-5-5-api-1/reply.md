FILE: Account.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.PrimaryKeyJoinColumn;
import jakarta.persistence.SecondaryTable;
import jakarta.persistence.SecondaryTables;
import jakarta.persistence.Table;

import org.hibernate.annotations.Formula;
import org.hibernate.annotations.JdbcTypeCode;
import org.hibernate.annotations.SecondaryRow;
import org.hibernate.annotations.SecondaryRows;
import org.hibernate.type.SqlTypes;

/**
 * The Class Account (tables account, signon and profile; the banner name comes from bannerdata).
 */
@Entity
@Table(name = "account", schema = "{{schema}}")
@SecondaryTables({
    @SecondaryTable(name = "signon", schema = "{{schema}}", pkJoinColumns = @PrimaryKeyJoinColumn(name = "username", referencedColumnName = "userid")),
    @SecondaryTable(name = "profile", schema = "{{schema}}", pkJoinColumns = @PrimaryKeyJoinColumn(name = "userid", referencedColumnName = "userid")) })
@SecondaryRows({ @SecondaryRow(table = "signon", optional = false),
    @SecondaryRow(table = "profile", optional = false) })
public class Account implements Serializable {

  private static final long serialVersionUID = 8751282105532159742L;

  @Id
  @Column(name = "userid")
  private String username;

  @Column(name = "password", table = "signon")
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

  @Column(name = "favcategory", table = "profile")
  private String favouriteCategoryId;

  @Column(name = "langpref", table = "profile")
  private String languagePreference;

  @JdbcTypeCode(SqlTypes.INTEGER)
  @Column(name = "mylistopt", table = "profile")
  private boolean listOption;

  @JdbcTypeCode(SqlTypes.INTEGER)
  @Column(name = "banneropt", table = "profile")
  private boolean bannerOption;

  @Formula("(select b.bannername from [{{schema}}].bannerdata b where b.favcategory = (select p.favcategory from [{{schema}}].profile p where p.userid = userid))")
  private String bannerName;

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

FILE: BannerData.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * The table bannerdata, joined by the account queries.
 */
@Entity
@Table(name = "bannerdata", schema = "{{schema}}")
public class BannerData implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "favcategory")
  private String favCategory;

  @Column(name = "bannername")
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
package org.mybatis.jpetstore.domain;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * The Class Category.
 */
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

FILE: Inventory.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * The table inventory, read by getItem and getInventoryQuantity.
 */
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

FILE: Item.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;
import java.math.BigDecimal;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

import org.hibernate.annotations.Formula;

/**
 * The Class Item.
 */
@Entity
@Table(name = "item", schema = "{{schema}}")
public class Item implements Serializable {

  private static final long serialVersionUID = -2159121673445254631L;

  @Id
  @Column(name = "itemid")
  private String itemId;

  @Column(name = "listprice", precision = 10, scale = 2)
  private BigDecimal listPrice;

  @Column(name = "unitcost", precision = 10, scale = 2)
  private BigDecimal unitCost;

  @Column(name = "supplier")
  private int supplierId;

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

  @ManyToOne(fetch = FetchType.EAGER)
  @JoinColumn(name = "productid", nullable = false)
  private Product product;

  @Formula("(select coalesce(max(v.qty), 0) from [{{schema}}].inventory v where v.itemid = itemid)")
  private int quantity;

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

FILE: LineItemId.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;
import java.util.Objects;

/**
 * The composite key of LineItem (orderid, linenum).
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

/**
 * The Class LineItem.
 */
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

  @Column(name = "unitprice", precision = 10, scale = 2)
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
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

import org.hibernate.annotations.Formula;

/**
 * The Class Order.
 */
@Entity
@Table(name = "orders", schema = "{{schema}}")
public class Order implements Serializable {

  private static final long serialVersionUID = 6321792448424424931L;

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

  @Column(name = "totalprice", precision = 10, scale = 2)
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

  @Formula("(select max(s.status) from [{{schema}}].orderstatus s where s.orderid = orderid)")
  private String status;

  @Transient
  private List<LineItem> lineItems = new ArrayList<>();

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

FILE: Product.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * The Class Product.
 */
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

FILE: Sequence.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * The Class Sequence.
 */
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

  public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
    String jpql = "select a from Account a join BannerData b on b.favCategory = a.favouriteCategoryId where a.username = :username";
    TypedQuery<Account> query = em.createQuery(jpql, Account.class);
    query.setParameter("username", username);
    return query;
  }

}
```

FILE: GetAccountByUsername.jpql | JpqlQuery
```
select a from Account a join BannerData b on b.favCategory = a.favouriteCategoryId where a.username = :username
```

FILE: GetAccountByUsernameAndPassword.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsernameAndPassword {

  public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username,
      String password) {
    String jpql = "select a from Account a join BannerData b on b.favCategory = a.favouriteCategoryId where a.username = :username and a.password = :password";
    TypedQuery<Account> query = em.createQuery(jpql, Account.class);
    query.setParameter("username", username);
    query.setParameter("password", password);
    return query;
  }

}
```

FILE: GetAccountByUsernameAndPassword.jpql | JpqlQuery
```
select a from Account a join BannerData b on b.favCategory = a.favouriteCategoryId where a.username = :username and a.password = :password
```

FILE: GetCategoryList.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategoryList {

  public static TypedQuery<Category> getCategoryList(EntityManager em) {
    String jpql = "select c from Category c";
    return em.createQuery(jpql, Category.class);
  }

}
```

FILE: GetCategoryList.jpql | JpqlQuery
```
select c from Category c
```

FILE: GetCategory.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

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
```
select c from Category c where c.categoryId = :categoryId
```

FILE: GetItemListByProduct.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItemListByProduct {

  public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
    String jpql = "select i from Item i join fetch i.product where i.product.productId = :productId";
    TypedQuery<Item> query = em.createQuery(jpql, Item.class);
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
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItem {

  public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
    String jpql = "select i from Item i join fetch i.product join Inventory v on v.itemId = i.itemId where i.itemId = :itemId";
    TypedQuery<Item> query = em.createQuery(jpql, Item.class);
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
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetInventoryQuantity {

  public static Query getInventoryQuantity(EntityManager em, String itemId) {
    String jpql = "select v.quantity from Inventory v where v.itemId = :itemId";
    Query query = em.createQuery(jpql);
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
package org.mybatis.jpetstore.domain;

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
```
select l from LineItem l where l.orderId = :orderId
```

FILE: GetOrder.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrder {

  public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
    String jpql = "select o from Order o where o.orderId = :orderId and o.status is not null";
    TypedQuery<Order> query = em.createQuery(jpql, Order.class);
    query.setParameter("orderId", orderId);
    return query;
  }

}
```

FILE: GetOrder.jpql | JpqlQuery
```
select o from Order o where o.orderId = :orderId and o.status is not null
```

FILE: GetOrdersByUsername.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrdersByUsername {

  public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
    String jpql = "select o from Order o where o.username = :username and o.status is not null order by o.orderDate";
    TypedQuery<Order> query = em.createQuery(jpql, Order.class);
    query.setParameter("username", username);
    return query;
  }

}
```

FILE: GetOrdersByUsername.jpql | JpqlQuery
```
select o from Order o where o.username = :username and o.status is not null order by o.orderDate
```

FILE: GetProduct.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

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
```
select p from Product p where p.productId = :productId
```

FILE: GetProductListByCategory.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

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
```
select p from Product p where p.categoryId = :categoryId
```

FILE: SearchProductList.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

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
```
select p from Product p where lower(p.name) like :keywords
```

FILE: GetSequence.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetSequence {

  public static TypedQuery<Sequence> getSequence(EntityManager em, Sequence sequence) {
    String jpql = "select s from Sequence s where s.name = :name";
    TypedQuery<Sequence> query = em.createQuery(jpql, Sequence.class);
    query.setParameter("name", sequence.getName());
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
  "model": "Claude (Anthropic), model family Claude; exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: the input domain classes live in org.mybatis.jpetstore.domain, so entities and query classes all use that package.",
    "Account spans four tables. It is mapped on account with @SecondaryTable signon and profile (@SecondaryRow optional=false, so the joins are inner as in the MyBatis SQL). bannerName is a @Formula subselect on bannerdata. The inner join on bannerdata is reproduced in the two account queries by an entity join to the extra entity BannerData (table bannerdata).",
    "Extra entities not in the input: BannerData (bannerdata), Inventory (inventory, used by getItem and getInventoryQuantity) and LineItemId (the @IdClass of LineItem).",
    "Order.status comes from orderstatus through a @Formula (max(status) per orderid). The inner join with orderstatus is reproduced by 'o.status is not null' (the status column is NOT NULL). If an order had several orderstatus rows, MyBatis would return one Order per row, whereas the translation returns one Order.",
    "Item.quantity is a @Formula on inventory with coalesce(...,0). getItemListByProduct therefore fills quantity with the real value, where MyBatis leaves it at 0 because that statement does not select qty. getItem inner-joins Inventory as the original does.",
    "Item.product is an eager @ManyToOne on productid. The item queries use join fetch, so the product is loaded in the same statement.",
    "LineItem.item, LineItem.total and Order.lineItems are @Transient. The MyBatis statements do not fill them, and no table column backs them.",
    "Cart and CartItem are not part of the input, so Order.initOrder, Order.addLineItem(CartItem) and the LineItem(int, CartItem) constructor were left out because they would not compile. All other members are kept.",
    "Entities use field access, so Hibernate does not call the setters. The trim() calls in the setters of Category, Item and Product therefore do not run when loading. The data is assumed to hold no padded ids.",
    "listOption and bannerOption are boolean fields on int columns, mapped with @JdbcTypeCode(SqlTypes.INTEGER). Primitive fields (supplierId, listOption, bannerOption) are kept as in the input, so a NULL in those nullable columns would fail on load, whereas MyBatis would skip it.",
    "Order.orderDate stays LocalDateTime over the SQL Server date column; Hibernate's default timestamp mapping is assumed to read it as midnight.",
    "@Formula texts use [{{schema}}].table; the template parser is assumed to qualify the bare column (userid, orderid, itemid) with the root alias of the entity.",
    "getSequence takes the Sequence object as in the Java mapper (parameter name sequence) and binds its name property to :name.",
    "getInventoryQuantity is a projection and returns Query; the others return TypedQuery of the entity. JPQL texts in the .jpql files are identical to the strings in the Java files.",
    "The entity name Order is used in JPQL as 'Order o', assuming Hibernate 7 accepts the keyword as an entity name.",
    "No tools, sources or outside context were used. The tables supplier and orderstatus have no entity of their own; supplier is read only as the integer column item.supplier."
  ]
}
```