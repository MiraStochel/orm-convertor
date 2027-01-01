FILE: Account.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;

@Entity
@Immutable
@Subselect("""
    select a.userid as username, s.password as password, a.email as email,
           a.firstname as firstName, a.lastname as lastName, a.status as status,
           a.addr1 as address1, a.addr2 as address2, a.city as city, a.state as state,
           a.zip as zip, a.country as country, a.phone as phone,
           p.langpref as languagePreference, p.favcategory as favouriteCategoryId,
           cast(coalesce(p.mylistopt, 0) as bit) as listOption,
           cast(coalesce(p.banneropt, 0) as bit) as bannerOption,
           b.bannername as bannerName
    from {{schema}}.account a
    inner join {{schema}}.signon s on s.username = a.userid
    inner join {{schema}}.profile p on p.userid = a.userid
    inner join {{schema}}.bannerdata b on b.favcategory = p.favcategory
    """)
public class Account implements Serializable {

  private static final long serialVersionUID = 8751282105532159742L;

  @Id
  @Column(name = "username")
  private String username;
  @Column(name = "password")
  private String password;
  @Column(name = "email")
  private String email;
  @Column(name = "firstName")
  private String firstName;
  @Column(name = "lastName")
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
  @Column(name = "languagePreference")
  private String languagePreference;
  @Column(name = "favouriteCategoryId")
  private String favouriteCategoryId;
  @Column(name = "listOption")
  private boolean listOption;
  @Column(name = "bannerOption")
  private boolean bannerOption;
  @Column(name = "bannerName")
  private String bannerName;

  public Account() {
  }

  public String getUsername() { return username; }
  public void setUsername(String username) { this.username = username; }

  public String getPassword() { return password; }
  public void setPassword(String password) { this.password = password; }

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

  public String getLanguagePreference() { return languagePreference; }
  public void setLanguagePreference(String languagePreference) { this.languagePreference = languagePreference; }

  public String getFavouriteCategoryId() { return favouriteCategoryId; }
  public void setFavouriteCategoryId(String favouriteCategoryId) { this.favouriteCategoryId = favouriteCategoryId; }

  public boolean isListOption() { return listOption; }
  public void setListOption(boolean listOption) { this.listOption = listOption; }

  public boolean isBannerOption() { return bannerOption; }
  public void setBannerOption(boolean bannerOption) { this.bannerOption = bannerOption; }

  public String getBannerName() { return bannerName; }
  public void setBannerName(String bannerName) { this.bannerName = bannerName; }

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
@Table(name = "category", schema = "{{schema}}")
public class Category implements Serializable {

  private static final long serialVersionUID = 3992469837058393712L;

  private String categoryId;
  private String name;
  private String description;

  public Category() {
  }

  @Id
  @Column(name = "catid", nullable = false)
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
@Table(name = "inventory", schema = "{{schema}}")
public class Inventory implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "itemid", nullable = false)
  private String itemId;

  @Column(name = "qty", nullable = false)
  private int quantity;

  public Inventory() {
  }

  public String getItemId() { return itemId; }
  public void setItemId(String itemId) { this.itemId = itemId; }

  public int getQuantity() { return quantity; }
  public void setQuantity(int quantity) { this.quantity = quantity; }

}
```

FILE: Item.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.math.BigDecimal;

import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;

@Entity
@Immutable
@Subselect("""
    select i.itemid as itemId, i.listprice as listPrice, i.unitcost as unitCost,
           coalesce(i.supplier, 0) as supplierId, i.productid as productid,
           i.status as status, i.attr1 as attribute1, i.attr2 as attribute2,
           i.attr3 as attribute3, i.attr4 as attribute4, i.attr5 as attribute5,
           coalesce(v.qty, 0) as quantity
    from {{schema}}.item i
    left outer join {{schema}}.inventory v on v.itemid = i.itemid
    """)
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

  public Item() {
  }

  @Id
  @Column(name = "itemId", nullable = false)
  public String getItemId() {
    return itemId;
  }

  public void setItemId(String itemId) {
    this.itemId = itemId.trim();
  }

  @Column(name = "quantity")
  public int getQuantity() {
    return quantity;
  }

  public void setQuantity(int quantity) {
    this.quantity = quantity;
  }

  @ManyToOne(fetch = FetchType.LAZY)
  @JoinColumn(name = "productid", insertable = false, updatable = false)
  public Product getProduct() {
    return product;
  }

  public void setProduct(Product product) {
    this.product = product;
  }

  @Column(name = "supplierId")
  public int getSupplierId() {
    return supplierId;
  }

  public void setSupplierId(int supplierId) {
    this.supplierId = supplierId;
  }

  @Column(name = "listPrice")
  public BigDecimal getListPrice() {
    return listPrice;
  }

  public void setListPrice(BigDecimal listPrice) {
    this.listPrice = listPrice;
  }

  @Column(name = "unitCost")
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

  @Column(name = "attribute1")
  public String getAttribute1() {
    return attribute1;
  }

  public void setAttribute1(String attribute1) {
    this.attribute1 = attribute1;
  }

  @Column(name = "attribute2")
  public String getAttribute2() {
    return attribute2;
  }

  public void setAttribute2(String attribute2) {
    this.attribute2 = attribute2;
  }

  @Column(name = "attribute3")
  public String getAttribute3() {
    return attribute3;
  }

  public void setAttribute3(String attribute3) {
    this.attribute3 = attribute3;
  }

  @Column(name = "attribute4")
  public String getAttribute4() {
    return attribute4;
  }

  public void setAttribute4(String attribute4) {
    this.attribute4 = attribute4;
  }

  @Column(name = "attribute5")
  public String getAttribute5() {
    return attribute5;
  }

  public void setAttribute5(String attribute5) {
    this.attribute5 = attribute5;
  }

}
```

FILE: LineItem.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.math.BigDecimal;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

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

  @Column(name = "itemid", nullable = false)
  private String itemId;

  @Column(name = "quantity", nullable = false)
  private int quantity;

  @Column(name = "unitprice", nullable = false)
  private BigDecimal unitPrice;

  @ManyToOne(fetch = FetchType.LAZY)
  @JoinColumn(name = "itemid", insertable = false, updatable = false)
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
  public void setUnitPrice(BigDecimal unitPrice) { this.unitPrice = unitPrice; }

  public BigDecimal getTotal() { return total; }
  public void setTotal(BigDecimal total) { this.total = total; }

  public Item getItem() { return item; }
  public void setItem(Item item) { this.item = item; }

  public int getQuantity() { return quantity; }
  public void setQuantity(int quantity) { this.quantity = quantity; }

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

FILE: Order.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Transient;

@Entity(name = "CustomerOrder")
@Immutable
@Subselect("""
    select o.billaddr1 as billAddress1, o.billaddr2 as billAddress2, o.billcity as billCity,
           o.billcountry as billCountry, o.billstate as billState,
           o.billtofirstname as billToFirstName, o.billtolastname as billToLastName,
           o.billzip as billZip, o.shipaddr1 as shipAddress1, o.shipaddr2 as shipAddress2,
           o.shipcity as shipCity, o.shipcountry as shipCountry, o.shipstate as shipState,
           o.shiptofirstname as shipToFirstName, o.shiptolastname as shipToLastName,
           o.shipzip as shipZip, o.cardtype as cardType, o.courier as courier,
           o.creditcard as creditCard, o.exprdate as expiryDate, o.locale as locale,
           o.orderdate as orderDate, o.orderid as orderId, o.totalprice as totalPrice,
           o.userid as username, s.status as status
    from {{schema}}.orders o
    inner join {{schema}}.orderstatus s on s.orderid = o.orderid
    """)
public class Order implements Serializable {

  private static final long serialVersionUID = 6321792448424424931L;

  @Id
  @Column(name = "orderId")
  private int orderId;
  @Column(name = "username")
  private String username;
  @Column(name = "orderDate")
  private LocalDateTime orderDate;
  @Column(name = "shipAddress1")
  private String shipAddress1;
  @Column(name = "shipAddress2")
  private String shipAddress2;
  @Column(name = "shipCity")
  private String shipCity;
  @Column(name = "shipState")
  private String shipState;
  @Column(name = "shipZip")
  private String shipZip;
  @Column(name = "shipCountry")
  private String shipCountry;
  @Column(name = "billAddress1")
  private String billAddress1;
  @Column(name = "billAddress2")
  private String billAddress2;
  @Column(name = "billCity")
  private String billCity;
  @Column(name = "billState")
  private String billState;
  @Column(name = "billZip")
  private String billZip;
  @Column(name = "billCountry")
  private String billCountry;
  @Column(name = "courier")
  private String courier;
  @Column(name = "totalPrice")
  private BigDecimal totalPrice;
  @Column(name = "billToFirstName")
  private String billToFirstName;
  @Column(name = "billToLastName")
  private String billToLastName;
  @Column(name = "shipToFirstName")
  private String shipToFirstName;
  @Column(name = "shipToLastName")
  private String shipToLastName;
  @Column(name = "creditCard")
  private String creditCard;
  @Column(name = "expiryDate")
  private String expiryDate;
  @Column(name = "cardType")
  private String cardType;
  @Column(name = "locale")
  private String locale;
  @Column(name = "status")
  private String status;

  @Transient
  private List<LineItem> lineItems = new ArrayList<>();

  public Order() {
  }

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
  public void setShipToFirstName(String shipToFirstName) { this.shipToFirstName = shipToFirstName; }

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

  public List<LineItem> getLineItems() { return lineItems; }
  public void setLineItems(List<LineItem> lineItems) { this.lineItems = lineItems; }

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
@Table(name = "product", schema = "{{schema}}")
public class Product implements Serializable {

  private static final long serialVersionUID = -7492639752670189553L;

  private String productId;
  private String categoryId;
  private String name;
  private String description;

  public Product() {
  }

  @Id
  @Column(name = "productid", nullable = false)
  public String getProductId() {
    return productId;
  }

  public void setProductId(String productId) {
    this.productId = productId.trim();
  }

  @Column(name = "category", nullable = false)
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
@Table(name = "sequence", schema = "{{schema}}")
public class Sequence implements Serializable {

  private static final long serialVersionUID = 8278780133180137281L;

  @Id
  @Column(name = "name", nullable = false)
  private String name;

  @Column(name = "nextid", nullable = false)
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

FILE: getAccountByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getAccountByUsername {

  public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
    String jpql = "select a from Account a where a.username = :username";
    return em.createQuery(jpql, Account.class).setParameter("username", username);
  }

}
```

FILE: getAccountByUsername.jpql | JpqlQuery
```text
select a from Account a where a.username = :username
```

FILE: getAccountByUsernameAndPassword.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getAccountByUsernameAndPassword {

  public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username,
      String password) {
    String jpql = "select a from Account a where a.username = :username and a.password = :password";
    return em.createQuery(jpql, Account.class)
        .setParameter("username", username)
        .setParameter("password", password);
  }

}
```

FILE: getAccountByUsernameAndPassword.jpql | JpqlQuery
```text
select a from Account a where a.username = :username and a.password = :password
```

FILE: getCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getCategory {

  public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
    String jpql = "select c from Category c where c.categoryId = :categoryId";
    return em.createQuery(jpql, Category.class).setParameter("categoryId", categoryId);
  }

}
```

FILE: getCategory.jpql | JpqlQuery
```text
select c from Category c where c.categoryId = :categoryId
```

FILE: getCategoryList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getCategoryList {

  public static TypedQuery<Category> getCategoryList(EntityManager em) {
    String jpql = "select c from Category c";
    return em.createQuery(jpql, Category.class);
  }

}
```

FILE: getCategoryList.jpql | JpqlQuery
```text
select c from Category c
```

FILE: getItemListByProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getItemListByProduct {

  public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
    String jpql = "select i from Item i where i.product.productId = :productId";
    return em.createQuery(jpql, Item.class).setParameter("productId", productId);
  }

}
```

FILE: getItemListByProduct.jpql | JpqlQuery
```text
select i from Item i where i.product.productId = :productId
```

FILE: getItem.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getItem {

  public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
    String jpql = "select i from Item i, Inventory v where i.itemId = v.itemId and i.itemId = :itemId";
    return em.createQuery(jpql, Item.class).setParameter("itemId", itemId);
  }

}
```

FILE: getItem.jpql | JpqlQuery
```text
select i from Item i, Inventory v where i.itemId = v.itemId and i.itemId = :itemId
```

FILE: getInventoryQuantity.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getInventoryQuantity {

  public static Query getInventoryQuantity(EntityManager em, String itemId) {
    String jpql = "select v.quantity from Inventory v where v.itemId = :itemId";
    return em.createQuery(jpql).setParameter("itemId", itemId);
  }

}
```

FILE: getInventoryQuantity.jpql | JpqlQuery
```text
select v.quantity from Inventory v where v.itemId = :itemId
```

FILE: getLineItemsByOrderId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getLineItemsByOrderId {

  public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
    String jpql = "select l from LineItem l where l.orderId = :orderId";
    return em.createQuery(jpql, LineItem.class).setParameter("orderId", orderId);
  }

}
```

FILE: getLineItemsByOrderId.jpql | JpqlQuery
```text
select l from LineItem l where l.orderId = :orderId
```

FILE: getOrder.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getOrder {

  public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
    String jpql = "select o from CustomerOrder o where o.orderId = :orderId";
    return em.createQuery(jpql, Order.class).setParameter("orderId", orderId);
  }

}
```

FILE: getOrder.jpql | JpqlQuery
```text
select o from CustomerOrder o where o.orderId = :orderId
```

FILE: getOrdersByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getOrdersByUsername {

  public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
    String jpql = "select o from CustomerOrder o where o.username = :username order by o.orderDate";
    return em.createQuery(jpql, Order.class).setParameter("username", username);
  }

}
```

FILE: getOrdersByUsername.jpql | JpqlQuery
```text
select o from CustomerOrder o where o.username = :username order by o.orderDate
```

FILE: getProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getProduct {

  public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
    String jpql = "select p from Product p where p.productId = :productId";
    return em.createQuery(jpql, Product.class).setParameter("productId", productId);
  }

}
```

FILE: getProduct.jpql | JpqlQuery
```text
select p from Product p where p.productId = :productId
```

FILE: getProductListByCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getProductListByCategory {

  public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
    String jpql = "select p from Product p where p.categoryId = :categoryId";
    return em.createQuery(jpql, Product.class).setParameter("categoryId", categoryId);
  }

}
```

FILE: getProductListByCategory.jpql | JpqlQuery
```text
select p from Product p where p.categoryId = :categoryId
```

FILE: searchProductList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class searchProductList {

  public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
    String jpql = "select p from Product p where lower(p.name) like :keywords";
    return em.createQuery(jpql, Product.class).setParameter("keywords", keywords);
  }

}
```

FILE: searchProductList.jpql | JpqlQuery
```text
select p from Product p where lower(p.name) like :keywords
```

FILE: getSequence.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getSequence {

  public static TypedQuery<Sequence> getSequence(EntityManager em, Sequence sequence) {
    String jpql = "select s from Sequence s where s.name = :name";
    return em.createQuery(jpql, Sequence.class).setParameter("name", sequence.getName());
  }

}
```

FILE: getSequence.jpql | JpqlQuery
```text
select s from Sequence s where s.name = :name
```

REPORT:
```json
{
  "model": "Claude (Anthropic; exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All classes and queries are in package Shop, as the call spec gives it, although the input namespace is org.mybatis.jpetstore.domain / .mapper.",
    "Account, Item and CustomerOrder (Order) are read-only @Subselect entities holding the source SELECT joins, because the multi-table results cannot be mapped to one table with standard jakarta annotations. Hibernate's @Subselect and @Immutable are used alongside jakarta annotations. Their SQL text uses {{schema}}.",
    "The entity name of the class Order is CustomerOrder (@Entity(name = \"CustomerOrder\")), to avoid the JPQL keyword ORDER; the class name stays Order.",
    "Item's SQL is ITEM LEFT OUTER JOIN INVENTORY with coalesce(qty, 0) as quantity, so getItemListByProduct keeps items without inventory. getItem keeps the source inner join to INVENTORY through the theta join in JPQL.",
    "The inner join to PRODUCT in the item queries is dropped: FK fk_item_1 guarantees the product row, so the rows are the same.",
    "The inner joins to SIGNON, PROFILE and BANNERDATA in the account query and to ORDERSTATUS in the order query are kept in the @Subselect SQL.",
    "Nullable source columns mapped to primitive fields use coalesce to mirror MyBatis: supplier to 0, mylistopt and banneropt to false (cast to bit), and quantity to 0.",
    "The ints are read through SQL: listOption and bannerOption come from cast(coalesce(col,0) as bit) and are read as boolean.",
    "getInventoryQuantity returns Query with select v.quantity. Hibernate returns a single-expression select as a bare Integer per row, not Object[]. The translation does not wrap rows in Object[] and does not use an alias named value, which is a JPQL risk.",
    "getSequence is not in the call list but is in the input. Its parameter is the Sequence object (sequence), and the query binds name from sequence.getName().",
    "The insert and update methods of the mapper interfaces (insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, insertOrder, insertOrderStatus, insertLineItem, updateInventoryQuantity, updateSequence) have no SQL in the mapper XML files, so no query is translated for them.",
    "The <cache /> elements are ignored, since the caller uses shared cache mode NONE.",
    "Category, Item and Product use property access on their ids so the setters trim the id values as the MyBatis domain setters do.",
    "Domain behaviour not in the data access (Order.initOrder, addLineItem, getFormattedOrderDate, Item/LineItem/Product toString, LineItem.calculateTotal) is not translated, because it depends on Cart and CartItem, which are not supplied. LineItem.total is kept as a @Transient property.",
    "Order.lineItems is @Transient, since the MyBatis order query does not load line items.",
    "Item.product and LineItem.item are LAZY read-only @ManyToOne associations; they are not in the read lists.",
    "Account.password is mapped from SIGNON.PASSWORD, though it is not in the read list; it is needed for the password filter.",
    "ORDERSTATUS is assumed to hold at most one row per order. With more rows, Hibernate returns the same CustomerOrder instance for duplicate ids, so the values of later status rows would be lost.",
    "orderDate is a SQL date column mapped to LocalDateTime, as MyBatis does, which reads midnight of that date.",
    "Query classes are named after their methods (getAccountByUsername.java contains class getAccountByUsername), and each .jpql file holds the same JPQL text as its Java file.",
    "No native SQL query is written, so there are no SqlQuery files; the SQL text is only inside @Subselect mappings.",
    "Hibernate's SQLServerDialect sends strings as nvarchar while the columns are varchar; under the CI_AS collation this does not change the rows returned.",
    "Inventory is an extra entity, not in the input, needed for the inner-join semantics of getItem and the projection of getInventoryQuantity.",
    "LineItemId is an extra public class for the @IdClass of LineItem, which has the composite key (orderid, linenum).",
    "The table named sequence is used without quoting; it is not a reserved word in SQL Server."
  ]
}
```