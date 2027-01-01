FILE: Account.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;

import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;
import org.hibernate.annotations.Synchronize;

@Entity
@Immutable
@Synchronize({ "account", "signon", "profile", "bannerdata" })
@Subselect("""
    SELECT SIGNON.USERNAME AS username,
           ACCOUNT.EMAIL AS email,
           ACCOUNT.FIRSTNAME AS firstName,
           ACCOUNT.LASTNAME AS lastName,
           ACCOUNT.STATUS AS status,
           ACCOUNT.ADDR1 AS address1,
           ACCOUNT.ADDR2 AS address2,
           ACCOUNT.CITY AS city,
           ACCOUNT.STATE AS state,
           ACCOUNT.ZIP AS zip,
           ACCOUNT.COUNTRY AS country,
           ACCOUNT.PHONE AS phone,
           SIGNON.PASSWORD AS password,
           PROFILE.LANGPREF AS languagePreference,
           PROFILE.FAVCATEGORY AS favouriteCategoryId,
           COALESCE(PROFILE.MYLISTOPT, 0) AS listOption,
           COALESCE(PROFILE.BANNEROPT, 0) AS bannerOption,
           BANNERDATA.BANNERNAME AS bannerName
    FROM {{schema}}.ACCOUNT
    INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
    INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
    INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
    """)
public class Account {

  @Id
  private String username;
  private String email;
  private String firstName;
  private String lastName;
  private String status;
  private String address1;
  private String address2;
  private String city;
  private String state;
  private String zip;
  private String country;
  private String phone;
  private String password;
  private String languagePreference;
  private String favouriteCategoryId;
  private boolean listOption;
  private boolean bannerOption;
  private String bannerName;

  public Account() {
  }

  public String getUsername() { return username; }
  public void setUsername(String username) { this.username = username; }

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

  public String getPassword() { return password; }
  public void setPassword(String password) { this.password = password; }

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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "category", schema = "{{schema}}")
public class Category {

  private String categoryId;
  private String name;
  private String description;

  public Category() {
  }

  @Id
  @Column(name = "catid")
  public String getCategoryId() { return categoryId; }
  public void setCategoryId(String categoryId) { this.categoryId = categoryId.trim(); }

  @Column(name = "name")
  public String getName() { return name; }
  public void setName(String name) { this.name = name; }

  @Column(name = "descn")
  public String getDescription() { return description; }
  public void setDescription(String description) { this.description = description; }

}
```

FILE: Inventory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "inventory", schema = "{{schema}}")
public class Inventory {

  @Id
  @Column(name = "itemid")
  private String itemId;

  @Column(name = "qty")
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

import java.math.BigDecimal;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

@Entity
@Table(name = "item", schema = "{{schema}}")
public class Item {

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
  private Inventory inventory;

  public Item() {
  }

  @Id
  @Column(name = "itemid")
  public String getItemId() { return itemId; }
  public void setItemId(String itemId) { this.itemId = itemId.trim(); }

  @Column(name = "listprice")
  public BigDecimal getListPrice() { return listPrice; }
  public void setListPrice(BigDecimal listPrice) { this.listPrice = listPrice; }

  @Column(name = "unitcost")
  public BigDecimal getUnitCost() { return unitCost; }
  public void setUnitCost(BigDecimal unitCost) { this.unitCost = unitCost; }

  @Column(name = "supplier")
  public int getSupplierId() { return supplierId; }
  public void setSupplierId(int supplierId) { this.supplierId = supplierId; }

  @Column(name = "status")
  public String getStatus() { return status; }
  public void setStatus(String status) { this.status = status; }

  @Column(name = "attr1")
  public String getAttribute1() { return attribute1; }
  public void setAttribute1(String attribute1) { this.attribute1 = attribute1; }

  @Column(name = "attr2")
  public String getAttribute2() { return attribute2; }
  public void setAttribute2(String attribute2) { this.attribute2 = attribute2; }

  @Column(name = "attr3")
  public String getAttribute3() { return attribute3; }
  public void setAttribute3(String attribute3) { this.attribute3 = attribute3; }

  @Column(name = "attr4")
  public String getAttribute4() { return attribute4; }
  public void setAttribute4(String attribute4) { this.attribute4 = attribute4; }

  @Column(name = "attr5")
  public String getAttribute5() { return attribute5; }
  public void setAttribute5(String attribute5) { this.attribute5 = attribute5; }

  @ManyToOne
  @JoinColumn(name = "productid", referencedColumnName = "productid")
  public Product getProduct() { return product; }
  public void setProduct(Product product) { this.product = product; }

  @OneToOne
  @JoinColumn(name = "itemid", referencedColumnName = "itemid", insertable = false, updatable = false)
  public Inventory getInventory() { return inventory; }
  public void setInventory(Inventory inventory) { this.inventory = inventory; }

  @Transient
  public int getQuantity() { return inventory == null ? 0 : inventory.getQuantity(); }

}
```

FILE: LineItem.java | JavaEntity
```java
package Shop;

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
public class LineItem {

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

  @ManyToOne(fetch = FetchType.LAZY)
  @JoinColumn(name = "itemid", referencedColumnName = "itemid", insertable = false, updatable = false)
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
    total = item == null || item.getListPrice() == null
        ? null
        : item.getListPrice().multiply(new BigDecimal(quantity));
  }

}
```

FILE: LineItemId.java | JavaEntity
```java
package Shop;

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

FILE: Order.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Transient;

import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;
import org.hibernate.annotations.Synchronize;

@Entity
@Immutable
@Synchronize({ "orders", "orderstatus" })
@Subselect("""
    SELECT ORDERS.BILLADDR1 AS billAddress1,
           ORDERS.BILLADDR2 AS billAddress2,
           ORDERS.BILLCITY AS billCity,
           ORDERS.BILLCOUNTRY AS billCountry,
           ORDERS.BILLSTATE AS billState,
           ORDERS.BILLTOFIRSTNAME AS billToFirstName,
           ORDERS.BILLTOLASTNAME AS billToLastName,
           ORDERS.BILLZIP AS billZip,
           ORDERS.SHIPADDR1 AS shipAddress1,
           ORDERS.SHIPADDR2 AS shipAddress2,
           ORDERS.SHIPCITY AS shipCity,
           ORDERS.SHIPCOUNTRY AS shipCountry,
           ORDERS.SHIPSTATE AS shipState,
           ORDERS.SHIPTOFIRSTNAME AS shipToFirstName,
           ORDERS.SHIPTOLASTNAME AS shipToLastName,
           ORDERS.SHIPZIP AS shipZip,
           ORDERS.CARDTYPE AS cardType,
           ORDERS.COURIER AS courier,
           ORDERS.CREDITCARD AS creditCard,
           ORDERS.EXPRDATE AS expiryDate,
           ORDERS.LOCALE AS locale,
           ORDERS.ORDERDATE AS orderDate,
           ORDERS.ORDERID AS orderId,
           ORDERS.TOTALPRICE AS totalPrice,
           ORDERS.USERID AS username,
           ORDERSTATUS.STATUS AS status
    FROM {{schema}}.ORDERS
    INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
    """)
public class Order {

  @Id
  private int orderId;
  private String username;
  private LocalDateTime orderDate;
  private String shipAddress1;
  private String shipAddress2;
  private String shipCity;
  private String shipState;
  private String shipZip;
  private String shipCountry;
  private String billAddress1;
  private String billAddress2;
  private String billCity;
  private String billState;
  private String billZip;
  private String billCountry;
  private String courier;
  private BigDecimal totalPrice;
  private String billToFirstName;
  private String billToLastName;
  private String shipToFirstName;
  private String shipToLastName;
  private String creditCard;
  private String expiryDate;
  private String cardType;
  private String locale;
  private String status;

  @Transient
  private List<LineItem> lineItems = new ArrayList<>();

  @Transient
  private static final DateTimeFormatter ORDER_DATE_FORMATTER = DateTimeFormatter.ofPattern("yyyy/MM/dd HH:mm:ss");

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

  public void addLineItem(LineItem lineItem) {
    lineItems.add(lineItem);
  }

  public String getFormattedOrderDate() {
    return orderDate.format(ORDER_DATE_FORMATTER);
  }

}
```

FILE: Product.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "product", schema = "{{schema}}")
public class Product {

  private String productId;
  private String categoryId;
  private String name;
  private String description;

  public Product() {
  }

  @Id
  @Column(name = "productid")
  public String getProductId() { return productId; }
  public void setProductId(String productId) { this.productId = productId.trim(); }

  @Column(name = "category")
  public String getCategoryId() { return categoryId; }
  public void setCategoryId(String categoryId) { this.categoryId = categoryId; }

  @Column(name = "name")
  public String getName() { return name; }
  public void setName(String name) { this.name = name; }

  @Column(name = "descn")
  public String getDescription() { return description; }
  public void setDescription(String description) { this.description = description; }

}
```

FILE: Sequence.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "sequence", schema = "{{schema}}")
public class Sequence {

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

  public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username, String password) {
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
    String jpql = "select i from Item i join i.product p where p.productId = :productId";
    return em.createQuery(jpql, Item.class).setParameter("productId", productId);
  }

}
```

FILE: getItemListByProduct.jpql | JpqlQuery
```text
select i from Item i join i.product p where p.productId = :productId
```

FILE: getItem.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getItem {

  public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
    String jpql = "select i from Item i join i.product p join i.inventory v where i.itemId = :itemId";
    return em.createQuery(jpql, Item.class).setParameter("itemId", itemId);
  }

}
```

FILE: getItem.jpql | JpqlQuery
```text
select i from Item i join i.product p join i.inventory v where i.itemId = :itemId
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
    String jpql = "select o from Order o where o.orderId = :orderId";
    return em.createQuery(jpql, Order.class).setParameter("orderId", orderId);
  }

}
```

FILE: getOrder.jpql | JpqlQuery
```text
select o from Order o where o.orderId = :orderId
```

FILE: getOrdersByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getOrdersByUsername {

  public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
    String jpql = "select o from Order o where o.username = :username order by o.orderDate, o.orderId";
    return em.createQuery(jpql, Order.class).setParameter("username", username);
  }

}
```

FILE: getOrdersByUsername.jpql | JpqlQuery
```text
select o from Order o where o.username = :username order by o.orderDate, o.orderId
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

  public static TypedQuery<Sequence> getSequence(EntityManager em, String name) {
    String jpql = "select s from Sequence s where s.name = :name";
    return em.createQuery(jpql, Sequence.class).setParameter("name", name);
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
  "model": "Claude, by Anthropic (exact model version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Account is a read-only @Subselect entity over the same inner-join SQL as the MyBatis query (ACCOUNT, SIGNON, PROFILE, BANNERDATA). JPA cannot express the BANNERDATA join, which is keyed on PROFILE.FAVCATEGORY, as a secondary table. The password column is included so getAccountByUsernameAndPassword can filter on it; the MyBatis result never returned it.",
    "Order is a read-only @Subselect entity over ORDERS INNER JOIN ORDERSTATUS, as in the MyBatis query. It assumes at most one ORDERSTATUS row per order. With several rows, the row count is preserved but the status values come from the first row Hibernate sees for that orderId.",
    "The entity name Order is used unquoted in JPQL (from Order o). I assumed the Hibernate 7 HQL grammar accepts this keyword as an identifier.",
    "getOrdersByUsername orders by orderDate and then orderId. The MyBatis query orders only by ORDERDATE, so the order among rows with equal dates is undefined there; the orderId tie-break is my addition.",
    "Account.listOption and Account.bannerOption use COALESCE(..., 0) in the subselect. A NULL flag then becomes false, as MyBatis yields for a primitive boolean on NULL. The boolean is read from an int column through JDBC getBoolean.",
    "Item.supplierId and LineItem.quantity/orderId/lineNumber stay primitive int, and the other numeric fields stay primitive. A NULL in SUPPLIER (nullable) or in any other NULL-able column that is read into a primitive would fail in Hibernate, while MyBatis would leave 0. I assumed no such NULLs in the data.",
    "Item.quantity is derived from the Inventory row through a read-only @OneToOne and returns 0 when there is no inventory row, as the MyBatis result does for items that do not select quantity. It has no setter because it is not a stored field. getItem uses an inner join to Inventory, which matches the MyBatis inner join.",
    "getInventoryQuantity is a projection that Hibernate returns as scalar Integer values, one per row, not as Object[]. A single-item select in JPQL cannot produce Object[] without adding a field the input does not list. The method returns jakarta.persistence.Query.",
    "Category, Item and Product use property access so that the setters that trim the identifiers run when Hibernate loads rows, as they do when MyBatis populates objects.",
    "getSequence takes String name, because the MyBatis SQL uses #{name}. The input method takes a Sequence object. The query is included although it is not in the caller's list.",
    "The mutating mapper methods (insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, updateInventoryQuantity, insertOrder, insertOrderStatus, insertLineItem, updateSequence) are not translated. They are not reads, the answer format defines query files as returning TypedQuery or Query, and the caller does not run them.",
    "Order.lineItems, Order.addLineItem(LineItem), Order.initOrder, LineItem.total, LineItem.item and Item.product are mapped or kept as the source describes. Order.lineItems is @Transient because no query fills it. LineItem.item is a lazy read-only @ManyToOne on itemid, and LineItem.total is a transient field recomputed only in the setters, as in the source. Order.initOrder and the LineItem(int, CartItem) constructor depend on Cart and CartItem, which are not in the input, so they are omitted.",
    "LineItem uses @IdClass(LineItemId.class). LineItemId is an extra helper class in the same package, as the composite key requires.",
    "Inventory is an extra entity class for the INVENTORY table. The input has no class for it, and getInventoryQuantity needs one to map to the table directly.",
    "Each query file is named after its method, and its public class has the same name as the method, as the instructions state. Every query text is repeated verbatim in its .jpql file.",
    "Entities do not implement Serializable and omit toString, which are not part of the persistence mapping. Column and table names keep the spelling of the DDL: lowercase names, bracketed names unbracketed.",
    "{{schema}} appears in every @Table, @Subselect SQL text and @Synchronize is given plain table names without schema, which Hibernate uses only for flush ordering.",
    "Sequence maps the table named sequence. The name is not reserved in T-SQL, and the DDL uses it unbracketed.",
    "The translation does not run any query, so the results were not checked against a database."
  ]
}
```