FILE: Account.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;

import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;

/**
 * The Class Account. Read from the inner join of account, signon, profile and bannerdata.
 */
@Entity
@Immutable
@Subselect("select signon.username as username, "
    + "signon.password as password, "
    + "account.email as email, "
    + "account.firstname as firstname, "
    + "account.lastname as lastname, "
    + "account.status as status, "
    + "account.addr1 as address1, "
    + "account.addr2 as address2, "
    + "account.city as city, "
    + "account.state as state, "
    + "account.zip as zip, "
    + "account.country as country, "
    + "account.phone as phone, "
    + "profile.langpref as languagepreference, "
    + "profile.favcategory as favouritecategoryid, "
    + "cast(case when coalesce(profile.mylistopt, 0) <> 0 then 1 else 0 end as bit) as listoption, "
    + "cast(case when coalesce(profile.banneropt, 0) <> 0 then 1 else 0 end as bit) as banneroption, "
    + "bannerdata.bannername as bannername "
    + "from [{{schema}}].account account "
    + "inner join [{{schema}}].signon signon on signon.username = account.userid "
    + "inner join [{{schema}}].profile profile on profile.userid = account.userid "
    + "inner join [{{schema}}].bannerdata bannerdata on profile.favcategory = bannerdata.favcategory")
public class Account implements Serializable {

  private static final long serialVersionUID = 8751282105532159742L;

  @Id
  @Column(name = "username")
  private String username;
  @Column(name = "password")
  private String password;
  @Column(name = "email")
  private String email;
  @Column(name = "firstname")
  private String firstName;
  @Column(name = "lastname")
  private String lastName;
  @Column(name = "status")
  private String status;
  @Column(name = "address1")
  private String address1;
  @Column(name = "address2")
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
  @Column(name = "favouritecategoryid")
  private String favouriteCategoryId;
  @Column(name = "languagepreference")
  private String languagePreference;
  @Column(name = "listoption")
  private boolean listOption;
  @Column(name = "banneroption")
  private boolean bannerOption;
  @Column(name = "bannername")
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

FILE: Category.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * The Class Category. Property access, so that the trimming setter of the id runs on load.
 */
@Entity
@Table(name = "category", schema = "{{schema}}")
public class Category implements Serializable {

  private static final long serialVersionUID = 3992469837058393712L;

  private String categoryId;
  private String name;
  private String description;

  @Id
  @Column(name = "catid")
  public String getCategoryId() {
    return categoryId;
  }

  public void setCategoryId(String categoryId) {
    this.categoryId = categoryId.trim();
  }

  @Column(name = "name")
  public String getName() {
    return name;
  }

  public void setName(String name) {
    this.name = name;
  }

  @Column(name = "descn")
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
package org.mybatis.jpetstore.domain;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * The Class Product. Property access, so that the trimming setter of the id runs on load.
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
  @Column(name = "productid")
  public String getProductId() {
    return productId;
  }

  public void setProductId(String productId) {
    this.productId = productId.trim();
  }

  @Column(name = "category")
  public String getCategoryId() {
    return categoryId;
  }

  public void setCategoryId(String categoryId) {
    this.categoryId = categoryId;
  }

  @Column(name = "name")
  public String getName() {
    return name;
  }

  public void setName(String name) {
    this.name = name;
  }

  @Column(name = "descn")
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

import org.hibernate.annotations.ColumnTransformer;

/**
 * The Class Item. Property access, so that the trimming setter of the id runs on load. The quantity comes from the
 * table inventory (left join).
 */
@Entity
@Table(name = "item", schema = "{{schema}}")
@SecondaryTable(name = "inventory", schema = "{{schema}}", pkJoinColumns = @PrimaryKeyJoinColumn(name = "itemid"))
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

  @Id
  @Column(name = "itemid")
  public String getItemId() {
    return itemId;
  }

  public void setItemId(String itemId) {
    this.itemId = itemId.trim();
  }

  @Column(table = "inventory", name = "qty")
  @ColumnTransformer(read = "coalesce(qty, 0)")
  public int getQuantity() {
    return quantity;
  }

  public void setQuantity(int quantity) {
    this.quantity = quantity;
  }

  @ManyToOne
  @JoinColumn(name = "productid")
  public Product getProduct() {
    return product;
  }

  public void setProduct(Product product) {
    this.product = product;
  }

  @Column(name = "supplier")
  @ColumnTransformer(read = "coalesce(supplier, 0)")
  public int getSupplierId() {
    return supplierId;
  }

  public void setSupplierId(int supplierId) {
    this.supplierId = supplierId;
  }

  @Column(name = "listprice")
  public BigDecimal getListPrice() {
    return listPrice;
  }

  public void setListPrice(BigDecimal listPrice) {
    this.listPrice = listPrice;
  }

  @Column(name = "unitcost")
  public BigDecimal getUnitCost() {
    return unitCost;
  }

  public void setUnitCost(BigDecimal unitCost) {
    this.unitCost = unitCost;
  }

  @Column(name = "status")
  public String getStatus() {
    return status;
  }

  public void setStatus(String status) {
    this.status = status;
  }

  @Column(name = "attr1")
  public String getAttribute1() {
    return attribute1;
  }

  public void setAttribute1(String attribute1) {
    this.attribute1 = attribute1;
  }

  @Column(name = "attr2")
  public String getAttribute2() {
    return attribute2;
  }

  public void setAttribute2(String attribute2) {
    this.attribute2 = attribute2;
  }

  @Column(name = "attr3")
  public String getAttribute3() {
    return attribute3;
  }

  public void setAttribute3(String attribute3) {
    this.attribute3 = attribute3;
  }

  @Column(name = "attr4")
  public String getAttribute4() {
    return attribute4;
  }

  public void setAttribute4(String attribute4) {
    this.attribute4 = attribute4;
  }

  @Column(name = "attr5")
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

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * The table inventory, mapped for the queries getInventoryQuantity and getItem.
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

FILE: LineItemId.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;
import java.util.Objects;

/**
 * The id class of LineItem.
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

FILE: OrderId.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import java.io.Serializable;
import java.util.Objects;

/**
 * The id class of Order: one Order per row of orders joined with orderstatus.
 */
public class OrderId implements Serializable {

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
  public boolean equals(Object o) {
    if (this == o) {
      return true;
    }
    if (!(o instanceof OrderId)) {
      return false;
    }
    OrderId other = (OrderId) o;
    return orderId == other.orderId && statusLineNumber == other.statusLineNumber;
  }

  @Override
  public int hashCode() {
    return Objects.hash(orderId, statusLineNumber);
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
import jakarta.persistence.IdClass;
import jakarta.persistence.Transient;

import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;

/**
 * The Class Order. Read from the inner join of orders and orderstatus; one Order per joined row.
 */
@Entity
@Immutable
@IdClass(OrderId.class)
@Subselect("select orders.orderid as orderid, "
    + "orderstatus.linenum as statuslinenum, "
    + "orders.userid as username, "
    + "orders.orderdate as orderdate, "
    + "orders.shipaddr1 as shipaddress1, "
    + "orders.shipaddr2 as shipaddress2, "
    + "orders.shipcity as shipcity, "
    + "orders.shipstate as shipstate, "
    + "orders.shipzip as shipzip, "
    + "orders.shipcountry as shipcountry, "
    + "orders.billaddr1 as billaddress1, "
    + "orders.billaddr2 as billaddress2, "
    + "orders.billcity as billcity, "
    + "orders.billstate as billstate, "
    + "orders.billzip as billzip, "
    + "orders.billcountry as billcountry, "
    + "orders.courier as courier, "
    + "orders.totalprice as totalprice, "
    + "orders.billtofirstname as billtofirstname, "
    + "orders.billtolastname as billtolastname, "
    + "orders.shiptofirstname as shiptofirstname, "
    + "orders.shiptolastname as shiptolastname, "
    + "orders.creditcard as creditcard, "
    + "orders.exprdate as expirydate, "
    + "orders.cardtype as cardtype, "
    + "orders.locale as locale, "
    + "orderstatus.status as status "
    + "from [{{schema}}].orders orders "
    + "inner join [{{schema}}].orderstatus orderstatus on orders.orderid = orderstatus.orderid")
public class Order implements Serializable {

  private static final long serialVersionUID = 6321792448424424931L;

  @Id
  @Column(name = "orderid")
  private int orderId;
  @Id
  @Column(name = "statuslinenum")
  private int statusLineNumber;
  @Column(name = "username")
  private String username;
  @Column(name = "orderdate")
  private LocalDateTime orderDate;
  @Column(name = "shipaddress1")
  private String shipAddress1;
  @Column(name = "shipaddress2")
  private String shipAddress2;
  @Column(name = "shipcity")
  private String shipCity;
  @Column(name = "shipstate")
  private String shipState;
  @Column(name = "shipzip")
  private String shipZip;
  @Column(name = "shipcountry")
  private String shipCountry;
  @Column(name = "billaddress1")
  private String billAddress1;
  @Column(name = "billaddress2")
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
  @Column(name = "expirydate")
  private String expiryDate;
  @Column(name = "cardtype")
  private String cardType;
  @Column(name = "locale")
  private String locale;
  @Column(name = "status")
  private String status;
  @Transient
  private List<LineItem> lineItems = new ArrayList<>();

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
    String jpql = "select a from Account a where a.username = :username";
    return em.createQuery(jpql, Account.class).setParameter("username", username);
  }

}
```

FILE: GetAccountByUsername.jpql | JpqlQuery
```
select a from Account a where a.username = :username
```

FILE: GetAccountByUsernameAndPassword.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsernameAndPassword {

  public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username,
      String password) {
    String jpql = "select a from Account a where a.username = :username and a.password = :password";
    return em.createQuery(jpql, Account.class).setParameter("username", username).setParameter("password", password);
  }

}
```

FILE: GetAccountByUsernameAndPassword.jpql | JpqlQuery
```
select a from Account a where a.username = :username and a.password = :password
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
    return em.createQuery(jpql, Category.class).setParameter("categoryId", categoryId);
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
    String jpql = "select i from Item i join fetch i.product p where p.productId = :productId";
    return em.createQuery(jpql, Item.class).setParameter("productId", productId);
  }

}
```

FILE: GetItemListByProduct.jpql | JpqlQuery
```
select i from Item i join fetch i.product p where p.productId = :productId
```

FILE: GetItem.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItem {

  public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
    String jpql = "select i from Item i join fetch i.product p where i.itemId = :itemId "
        + "and exists (select 1 from Inventory v where v.itemId = i.itemId)";
    return em.createQuery(jpql, Item.class).setParameter("itemId", itemId);
  }

}
```

FILE: GetItem.jpql | JpqlQuery
```
select i from Item i join fetch i.product p where i.itemId = :itemId and exists (select 1 from Inventory v where v.itemId = i.itemId)
```

FILE: GetInventoryQuantity.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetInventoryQuantity {

  public static Query getInventoryQuantity(EntityManager em, String itemId) {
    String jpql = "select v.quantity from Inventory v where v.itemId = :itemId";
    return em.createQuery(jpql).setParameter("itemId", itemId);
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
    return em.createQuery(jpql, LineItem.class).setParameter("orderId", orderId);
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
    String jpql = "select o from Order o where o.orderId = :orderId";
    return em.createQuery(jpql, Order.class).setParameter("orderId", orderId);
  }

}
```

FILE: GetOrder.jpql | JpqlQuery
```
select o from Order o where o.orderId = :orderId
```

FILE: GetOrdersByUsername.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrdersByUsername {

  public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
    String jpql = "select o from Order o where o.username = :username order by o.orderDate";
    return em.createQuery(jpql, Order.class).setParameter("username", username);
  }

}
```

FILE: GetOrdersByUsername.jpql | JpqlQuery
```
select o from Order o where o.username = :username order by o.orderDate
```

FILE: GetProduct.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProduct {

  public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
    String jpql = "select p from Product p where p.productId = :productId";
    return em.createQuery(jpql, Product.class).setParameter("productId", productId);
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
    return em.createQuery(jpql, Product.class).setParameter("categoryId", categoryId);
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
    return em.createQuery(jpql, Product.class).setParameter("keywords", keywords);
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
    return em.createQuery(jpql, Sequence.class).setParameter("name", sequence.getName());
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
  "model": "Claude (Anthropic), Claude Opus family model; exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: the input entities live in org.mybatis.jpetstore.domain, so entities, id classes and query classes all use that package instead of the example name Shop.",
    "Only the 14 select statements of the mapper XML files are translated as queries (the write statements of the mapper interfaces have no XML body in the excerpt). Query class names are the capitalised method names; JPQL parameter names equal the MyBatis parameter names (:name for getSequence, whose Java parameter is the Sequence object 'sequence' and whose name property is bound).",
    "Account is read-only and mapped with @Subselect over the inner join of account, signon, profile and bannerdata, because the MyBatis query is an inner join: accounts without signon, profile or bannerdata row are not returned. Boolean listOption/bannerOption are computed as cast(... as bit) from the int columns with null treated as false (MyBatis leaves a primitive boolean false on null).",
    "Account.password is mapped (needed by the where clause of getAccountByUsernameAndPassword), so it is filled on load, whereas the MyBatis result left it null.",
    "Order is read-only and mapped with @Subselect over orders inner join orderstatus. The MyBatis result is one Order per joined row, so an order with several orderstatus rows yields several Orders. To keep that, Order has the additional property statusLineNumber (orderstatus.linenum) forming a composite id (@IdClass OrderId) with orderId. Order.lineItems stays @Transient and empty, as the MyBatis queries do not fill it. orderdate (date column) maps to LocalDateTime at midnight.",
    "Cart and CartItem are not part of the input and do not compile without them, so Order.initOrder, Order.addLineItem(CartItem) and the constructor LineItem(int, CartItem) were left out; the rest of the classes is kept. Their unused imports were dropped.",
    "LineItem has a composite id (orderid, linenum) via @IdClass LineItemId (added class). LineItem.item and total are @Transient because the MyBatis query does not fill them (item stays null, total null).",
    "Category, Product and Item use property access (annotations on getters) so that the trimming setters of the id still run on load, like in MyBatis. Item.itemId etc. are trimmed; null ids do not occur as they are primary keys.",
    "Item.supplierId (nullable column supplier, primitive int) is read with coalesce(supplier, 0), as MyBatis leaves a primitive at 0 for null. Item.quantity is read from table inventory through @SecondaryTable (left join) with coalesce(qty, 0); getItem additionally requires an inventory row (exists on the added Inventory entity) to reproduce the inner join of the MyBatis query. getItemListByProduct has no inventory condition, but it fills quantity from inventory whereas MyBatis leaves it 0 there.",
    "Item.product is a @ManyToOne on productid; both item queries use join fetch, which matches the inner join to product of the MyBatis queries. Product.categoryId is a plain column (category), not an association.",
    "Inventory is an entity added to the input classes; it is needed for getInventoryQuantity (a projection, returned as Query) and for the exists test in getItem.",
    "Entity name Order is used in JPQL as 'Order o'; Hibernate 7 accepts it as an identifier. Entity Sequence maps the table named sequence, which is not reserved in T-SQL (the DDL uses it unquoted).",
    "{{schema}} is written in @Table/@SecondaryTable schema attributes and, bracketed as [{{schema}}], inside the @Subselect texts. No query uses native SQL, so there is no SqlQuery file.",
    "The queries have no ORDER BY in MyBatis except getOrdersByUsername (order by orderdate); the same holds here, so row order of the others is database-defined as before."
  ]
}
```