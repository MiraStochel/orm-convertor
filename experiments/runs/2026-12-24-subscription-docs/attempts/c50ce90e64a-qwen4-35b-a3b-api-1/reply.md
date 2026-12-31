FILE: Account.java | JavaEntity

```java
package Shop;

import java.io.Serializable;

import org.hibernate.annotations.Synchronize;
import org.hibernate.annotations.Subselect;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "account_view")
@Subselect("select s.username as username, s.password as password, a.email as email, a.firstname as firstname, "
    + "a.lastname as lastname, a.status as status, a.addr1 as address1, a.addr2 as address2, a.city as city, "
    + "a.state as state, a.zip as zip, a.country as country, a.phone as phone, p.langpref as languagepref, "
    + "p.favcategory as favouritecategoryid, p.mylistopt as listoption, p.banneropt as banneropt, "
    + "b.bannername as bannername "
    + "from {{schema}}.account a "
    + "inner join {{schema}}.signon s on s.username = a.userid "
    + "inner join {{schema}}.profile p on p.userid = a.userid "
    + "inner join {{schema}}.bannerdata b on p.favcategory = b.favcategory")
@Synchronize({ "{{schema}}.account", "{{schema}}.signon", "{{schema}}.profile", "{{schema}}.bannerdata" })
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

  @Column(name = "languagepref")
  private String languagePreference;

  @Column(name = "favouritecategoryid")
  private String favouriteCategoryId;

  @Column(name = "listoption")
  private boolean listOption;

  @Column(name = "banneropt")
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
package Shop;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "{{schema}}.category")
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

FILE: Product.java | JavaEntity

```java
package Shop;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "{{schema}}.product")
public class Product implements Serializable {

  private static final long serialVersionUID = -7492639752670189553L;

  @Id
  @Column(name = "productid")
  private String productId;

  @Column(name = "name")
  private String name;

  @Column(name = "descn")
  private String description;

  @Column(name = "category")
  private String categoryId;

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

FILE: Inventory.java | JavaEntity

```java
package Shop;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "{{schema}}.inventory")
public class Inventory implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "itemid")
  private String itemId;

  @Column(name = "qty")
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

FILE: Item.java | JavaEntity

```java
package Shop;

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
@Table(name = "{{schema}}.item", secondaryTables = @SecondaryTable(name = "{{schema}}.inventory", pkJoinColumns = @PrimaryKeyJoinColumn(name = "itemid", referencedColumnName = "itemid")))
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

  @Column(name = "qty", table = "{{schema}}.inventory")
  private int quantity;

  @ManyToOne
  @JoinColumn(name = "productid")
  private Product product;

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
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class LineItemId implements Serializable {

  private static final long serialVersionUID = 1L;

  private int orderId;

  private int lineNumber;

  public LineItemId() {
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
    LineItemId otherId = (LineItemId) other;
    return orderId == otherId.orderId && lineNumber == otherId.lineNumber;
  }

  @Override
  public int hashCode() {
    return Objects.hash(orderId, lineNumber);
  }

}
```

FILE: LineItem.java | JavaEntity

```java
package Shop;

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
@Table(name = "{{schema}}.lineitem")
@IdClass(LineItemId.class)
public class LineItem implements Serializable {

  private static final long serialVersionUID = 6804536240033522156L;

  @Id
  @Column(name = "orderid")
  private int orderId;

  @Id
  @Column(name = "linenum")
  private int lineNumber;

  @Column(name = "itemid")
  private String itemId;

  @Column(name = "quantity")
  private int quantity;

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
package Shop;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;

import org.hibernate.annotations.Synchronize;
import org.hibernate.annotations.Subselect;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

@Entity
@Table(name = "order_view")
@Subselect("select o.orderid as orderid, o.userid as userid, o.orderdate as orderdate, o.shipaddr1 as shipaddr1, "
    + "o.shipaddr2 as shipaddr2, o.shipcity as shipcity, o.shipstate as shipstate, o.shipzip as shipzip, "
    + "o.shipcountry as shipcountry, o.billaddr1 as billaddr1, o.billaddr2 as billaddr2, o.billcity as billcity, "
    + "o.billstate as billstate, o.billzip as billzip, o.billcountry as billcountry, o.courier as courier, "
    + "o.totalprice as totalprice, o.billtofirstname as billtofirstname, o.billtolastname as billtolastname, "
    + "o.shiptofirstname as shiptofirstname, o.shiptolastname as shiptolastname, o.creditcard as creditcard, "
    + "o.exprdate as exprdate, o.cardtype as cardtype, o.locale as locale, os.status as status "
    + "from {{schema}}.orders o "
    + "inner join {{schema}}.orderstatus os on os.orderid = o.orderid")
@Synchronize({ "{{schema}}.orders", "{{schema}}.orderstatus" })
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
package Shop;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "{{schema}}.sequence")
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
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsername {

  public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
    String jpql = "select a from Account a where a.username = :username";
    TypedQuery<Account> query = em.createQuery(jpql, Account.class);
    query.setParameter("username", username);
    return query;
  }

}
```

FILE: GetAccountByUsername.jpql | JpqlQuery

```
select a from Account a where a.username = :username
```

FILE: GetAccountByUsernameAndPassword.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsernameAndPassword {

  public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username,
      String password) {
    String jpql = "select a from Account a where a.username = :username and a.password = :password";
    TypedQuery<Account> query = em.createQuery(jpql, Account.class);
    query.setParameter("username", username);
    query.setParameter("password", password);
    return query;
  }

}
```

FILE: GetAccountByUsernameAndPassword.jpql | JpqlQuery

```
select a from Account a where a.username = :username and a.password = :password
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

```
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

```
select c from Category c
```

FILE: GetItemListByProduct.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItemListByProduct {

  public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
    String jpql = "select i from Item i join i.product p where p.productId = :productId";
    TypedQuery<Item> query = em.createQuery(jpql, Item.class);
    query.setParameter("productId", productId);
    return query;
  }

}
```

FILE: GetItemListByProduct.jpql | JpqlQuery

```
select i from Item i join i.product p where p.productId = :productId
```

FILE: GetItem.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItem {

  public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
    String jpql = "select i from Item i where i.itemId = :itemId";
    TypedQuery<Item> query = em.createQuery(jpql, Item.class);
    query.setParameter("itemId", itemId);
    return query;
  }

}
```

FILE: GetItem.jpql | JpqlQuery

```
select i from Item i where i.itemId = :itemId
```

FILE: GetInventoryQuantity.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetInventoryQuantity {

  public static Query getInventoryQuantity(EntityManager em, String itemId) {
    String jpql = "select v.qty as value from Inventory v where v.itemId = :itemId";
    Query query = em.createQuery(jpql);
    query.setParameter("itemId", itemId);
    return query;
  }

}
```

FILE: GetInventoryQuantity.jpql | JpqlQuery

```
select v.qty as value from Inventory v where v.itemId = :itemId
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

```
select l from LineItem l where l.orderId = :orderId
```

FILE: GetOrder.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrder {

  public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
    String jpql = "select o from Order o where o.orderId = :orderId";
    TypedQuery<Order> query = em.createQuery(jpql, Order.class);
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
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrdersByUsername {

  public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
    String jpql = "select o from Order o where o.username = :username order by o.orderDate";
    TypedQuery<Order> query = em.createQuery(jpql, Order.class);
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

```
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

```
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

```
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

```
select s from Sequence s where s.name = :name
```

REPORT:

```json
{
  "model": "Claude Opus 4.5 (with the thinking model identifier reported by the interface as claude-opus-4-5[1][20251101])",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All classes are placed in the package Shop. as the required form demands; the input namespaces org.mybatis.jpetstore.domain and org.mybatis.jpetstore.mapper are not kept.",
    "Every table is written schema-qualified as {{schema}}.<table> in @Table, in @SecondaryTable and in the @Subselect SQL text. The two entities whose rows are produced by a join of several tables (Account, Order) carry a @{@code @Table} name (account_view, order_view) that is not a real table: for an entity mapped with @{@code @Subselect} that name is only used as the alias of the derived table, and the real tables are named in the subselect and in @{@code @Synchronize}.",
    "Account is mapped as a read-only entity over a SQL subselect that repeats exactly the source joins ACCOUNT inner join SIGNON inner join PROFILE inner join BANNERDATA, so that both account queries return the same rows. SIGNON.PASSWORD is mapped (as password) only so that getAccountByUsernameAndPassword can filter on it; the caller does not read it.",
    "Order is mapped as a read-only entity over a subselect that repeats the source join ORDERS inner join ORDERSTATUS on orderid, and takes status from ORDERSTATUS; the ORDERSTATUS.timestamp column is not mapped because the source does not select it. If an order has several ORDERSTATUS rows the join yields several rows, exactly as the source SQL does.",
    "Item.quantity is mapped through a secondary table join to {{schema}}.inventory (inner join, join columns itemid = itemid, so the join direction is unambiguous). Consequently both item queries join INVENTORY, whereas the source getItemListByProduct does not; this is assumed harmless because in the jPetStore data every item has an inventory row. Item.product is mapped as a @ManyToOne to Product on the column productid, so getItemListByProduct can use the source's inner join to PRODUCT; the caller does not read the nested product.",
    "An auxiliary entity Inventory (table {{schema}}.inventory, properties itemId and qty) was added because getInventoryQuantity reads directly from the INVENTORY table; it is not one of the input classes. An auxiliary @IdClass LineItemId (orderId, lineNumber) was added because LINEITEM has a composite primary key.",
    "Order.lineItems, LineItem.item and LineItem.total are left unmapped (@Transient) because none of the source queries select them; the Order methods initOrder(Account, Cart), addLineItem(CartItem) and the LineItem(int, CartItem) constructor were dropped since Cart and CartItem are not part of the translation.",
    "Account.listOption and Account.bannerOption stay boolean and are read from the integer columns mylistopt/banneropt with JDBC getBoolean (non-zero = true), which is what the MyBatis boolean handler does. Item.supplierId stays int although the column is nullable, and Order.orderDate stays LocalDateTime although orderdate is a SQL date (read with getTimestamp, i.e. midnight).",
    "getInventoryQuantity is written as a single-column JPQL projection returning jakarta.persistence.Query; Hibernate returns the column value for a one-column selection, so a row may arrive as the scalar rather than as a one-element Object[].",
    "getSequence (SequenceMapper.xml) was translated although it is not in the list of queries the caller runs; it is not executed.",
    "All column, table and alias names are written in lower case exactly as in the DDL; the default physical naming strategy lowercases identifiers and SQL Server identifiers are case-insensitive under the SQL_Latin1_General_CP1_CI_AS collation, so this is safe for any substituted schema name written in lower case.",
    "The insert/update statements of the input mappers have no SQL in the input files and were therefore not translated; only the SELECT statements were."
  ]
}
```