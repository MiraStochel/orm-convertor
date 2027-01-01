FILE: Account.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;

/**
 * The Class Account. Read-only entity over the join of ACCOUNT, SIGNON, PROFILE and BANNERDATA.
 */
@Entity
@Immutable
@Subselect("""
    SELECT
      SIGNON.USERNAME AS username,
      SIGNON.PASSWORD AS password,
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
      PROFILE.LANGPREF AS languagePreference,
      PROFILE.FAVCATEGORY AS favouriteCategoryId,
      PROFILE.MYLISTOPT AS listOption,
      PROFILE.BANNEROPT AS bannerOption,
      BANNERDATA.BANNERNAME AS bannerName
    FROM {{schema}}.ACCOUNT
    INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
    INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
    INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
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
  @Column(name = "favouriteCategoryId")
  private String favouriteCategoryId;
  @Column(name = "languagePreference")
  private String languagePreference;
  @Column(name = "listOption")
  private boolean listOption;
  @Column(name = "bannerOption")
  private boolean bannerOption;
  @Column(name = "bannerName")
  private String bannerName;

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

FILE: Category.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * The Class Category.
 */
@Entity
@Table(name = "CATEGORY", schema = "{{schema}}")
public class Category implements Serializable {

  private static final long serialVersionUID = 3992469837058393712L;

  private String categoryId;
  private String name;
  private String description;

  @Id
  @Column(name = "CATID")
  public String getCategoryId() { return categoryId; }
  public void setCategoryId(String categoryId) { this.categoryId = categoryId.trim(); }

  @Column(name = "NAME")
  public String getName() { return name; }
  public void setName(String name) { this.name = name; }

  @Column(name = "DESCN")
  public String getDescription() { return description; }
  public void setDescription(String description) { this.description = description; }

  @Override
  public String toString() {
    return getCategoryId();
  }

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
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;

/**
 * The Class Item. Read-only entity over ITEM (inner join PRODUCT, left join INVENTORY).
 */
@Entity
@Immutable
@Subselect("""
    SELECT
      I.ITEMID AS itemId,
      I.LISTPRICE AS listPrice,
      I.UNITCOST AS unitCost,
      I.SUPPLIER AS supplierId,
      I.STATUS AS status,
      I.ATTR1 AS attribute1,
      I.ATTR2 AS attribute2,
      I.ATTR3 AS attribute3,
      I.ATTR4 AS attribute4,
      I.ATTR5 AS attribute5,
      I.PRODUCTID AS productId,
      COALESCE(V.QTY, 0) AS quantity
    FROM {{schema}}.ITEM I
    INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
    LEFT OUTER JOIN {{schema}}.INVENTORY V ON V.ITEMID = I.ITEMID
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

  @Id
  @Column(name = "itemId")
  public String getItemId() { return itemId; }
  public void setItemId(String itemId) { this.itemId = itemId.trim(); }

  @Column(name = "quantity")
  public int getQuantity() { return quantity; }
  public void setQuantity(int quantity) { this.quantity = quantity; }

  @ManyToOne
  @JoinColumn(name = "productId", insertable = false, updatable = false)
  public Product getProduct() { return product; }
  public void setProduct(Product product) { this.product = product; }

  @Column(name = "supplierId")
  public int getSupplierId() { return supplierId; }
  public void setSupplierId(int supplierId) { this.supplierId = supplierId; }

  @Column(name = "listPrice")
  public BigDecimal getListPrice() { return listPrice; }
  public void setListPrice(BigDecimal listPrice) { this.listPrice = listPrice; }

  @Column(name = "unitCost")
  public BigDecimal getUnitCost() { return unitCost; }
  public void setUnitCost(BigDecimal unitCost) { this.unitCost = unitCost; }

  @Column(name = "status")
  public String getStatus() { return status; }
  public void setStatus(String status) { this.status = status; }

  @Column(name = "attribute1")
  public String getAttribute1() { return attribute1; }
  public void setAttribute1(String attribute1) { this.attribute1 = attribute1; }

  @Column(name = "attribute2")
  public String getAttribute2() { return attribute2; }
  public void setAttribute2(String attribute2) { this.attribute2 = attribute2; }

  @Column(name = "attribute3")
  public String getAttribute3() { return attribute3; }
  public void setAttribute3(String attribute3) { this.attribute3 = attribute3; }

  @Column(name = "attribute4")
  public String getAttribute4() { return attribute4; }
  public void setAttribute4(String attribute4) { this.attribute4 = attribute4; }

  @Column(name = "attribute5")
  public String getAttribute5() { return attribute5; }
  public void setAttribute5(String attribute5) { this.attribute5 = attribute5; }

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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * The Class Inventory.
 */
@Entity
@Table(name = "INVENTORY", schema = "{{schema}}")
public class Inventory implements Serializable {

  private static final long serialVersionUID = 1L;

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

FILE: LineItem.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.math.BigDecimal;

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
  public void setUnitPrice(BigDecimal unitPrice) { this.unitPrice = unitPrice; }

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
    total = item == null || item.getListPrice() == null ? null : item.getListPrice().multiply(new BigDecimal(quantity));
  }

}
```

FILE: LineItemId.java | JavaEntity
```java
package Shop;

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

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;

import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Transient;

/**
 * The Class Order. Read-only entity over ORDERS joined with ORDERSTATUS.
 * The entity name is OrderEntity because ORDER is a keyword of JPQL.
 */
@Entity(name = "OrderEntity")
@Immutable
@Subselect("""
    SELECT
      ORDERS.BILLADDR1 AS billAddress1,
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
public class Order implements Serializable {

  private static final long serialVersionUID = 6321792448424424931L;

  private static final DateTimeFormatter ORDER_DATE_FORMATTER = DateTimeFormatter.ofPattern("yyyy/MM/dd HH:mm:ss");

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

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * The Class Product.
 */
@Entity
@Table(name = "PRODUCT", schema = "{{schema}}")
public class Product implements Serializable {

  private static final long serialVersionUID = -7492639752670189553L;

  private String productId;
  private String categoryId;
  private String name;
  private String description;

  @Id
  @Column(name = "PRODUCTID")
  public String getProductId() { return productId; }
  public void setProductId(String productId) { this.productId = productId.trim(); }

  @Column(name = "CATEGORY")
  public String getCategoryId() { return categoryId; }
  public void setCategoryId(String categoryId) { this.categoryId = categoryId; }

  @Column(name = "NAME")
  public String getName() { return name; }
  public void setName(String name) { this.name = name; }

  @Column(name = "DESCN")
  public String getDescription() { return description; }
  public void setDescription(String description) { this.description = description; }

  @Override
  public String toString() {
    return getName();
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
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsername {

    public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
        String jpql = "select a from Account a where a.username = :username";
        return em.createQuery(jpql, Account.class)
                .setParameter("username", username);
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

    public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username, String password) {
        String jpql = "select a from Account a where a.username = :username and a.password = :password";
        return em.createQuery(jpql, Account.class)
                .setParameter("username", username)
                .setParameter("password", password);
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
        return em.createQuery(jpql, Category.class)
                .setParameter("categoryId", categoryId);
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
        return em.createQuery(jpql, Category.class);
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
        String jpql = "select i from Item i where i.product.productId = :productId";
        return em.createQuery(jpql, Item.class)
                .setParameter("productId", productId);
    }

}
```

FILE: GetItemListByProduct.jpql | JpqlQuery
```
select i from Item i where i.product.productId = :productId
```

FILE: GetItem.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItem {

    public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
        String jpql = "select i from Item i join Inventory v on v.itemId = i.itemId where i.itemId = :itemId";
        return em.createQuery(jpql, Item.class)
                .setParameter("itemId", itemId);
    }

}
```

FILE: GetItem.jpql | JpqlQuery
```
select i from Item i join Inventory v on v.itemId = i.itemId where i.itemId = :itemId
```

FILE: GetInventoryQuantity.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetInventoryQuantity {

    public static Query getInventoryQuantity(EntityManager em, String itemId) {
        String jpql = "select v.quantity from Inventory v where v.itemId = :itemId";
        return em.createQuery(jpql)
                .setParameter("itemId", itemId);
    }

}
```

FILE: GetInventoryQuantity.jpql | JpqlQuery
```
select v.quantity from Inventory v where v.itemId = :itemId
```

FILE: GetLineItemsByOrderId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetLineItemsByOrderId {

    public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
        String jpql = "select l from LineItem l where l.orderId = :orderId";
        return em.createQuery(jpql, LineItem.class)
                .setParameter("orderId", orderId);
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
        String jpql = "select o from OrderEntity o where o.orderId = :orderId";
        return em.createQuery(jpql, Order.class)
                .setParameter("orderId", orderId);
    }

}
```

FILE: GetOrder.jpql | JpqlQuery
```
select o from OrderEntity o where o.orderId = :orderId
```

FILE: GetOrdersByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrdersByUsername {

    public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
        String jpql = "select o from OrderEntity o where o.username = :username order by o.orderDate";
        return em.createQuery(jpql, Order.class)
                .setParameter("username", username);
    }

}
```

FILE: GetOrdersByUsername.jpql | JpqlQuery
```
select o from OrderEntity o where o.username = :username order by o.orderDate
```

FILE: GetProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProduct {

    public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
        String jpql = "select p from Product p where p.productId = :productId";
        return em.createQuery(jpql, Product.class)
                .setParameter("productId", productId);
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
        return em.createQuery(jpql, Product.class)
                .setParameter("categoryId", categoryId);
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
        return em.createQuery(jpql, Product.class)
                .setParameter("keywords", keywords);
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
        return em.createQuery(jpql, Sequence.class)
                .setParameter("name", name);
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
  "model": "Claude, by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every table is in schema {{schema}}; the primary keys are assumed: ACCOUNT.USERID, SIGNON.USERNAME, PROFILE.USERID, BANNERDATA.FAVCATEGORY, CATEGORY.CATID, PRODUCT.PRODUCTID, ITEM.ITEMID, INVENTORY.ITEMID, ORDERS.ORDERID, LINEITEM (ORDERID, LINENUM), SEQUENCE.NAME. The input does not show the DDL.",
    "ORDERSTATUS is assumed to hold one row per order. If an order has several status rows, the MyBatis query returns several rows per order, while the JPA entity (one instance per identifier) collapses them.",
    "Account, Item and Order are read-only entities (@Immutable, @Subselect) whose SQL text repeats the original joins: Account = ACCOUNT inner join SIGNON, PROFILE, BANNERDATA; Item = ITEM inner join PRODUCT, left join INVENTORY with COALESCE(QTY, 0); Order = ORDERS inner join ORDERSTATUS. This keeps the row sets of the original queries; the @Subselect text is SQL inside an annotation, not a separate query file.",
    "getItem adds an inner join to INVENTORY in JPQL so that items without an inventory row are excluded as in the MyBatis query. getItemListByProduct does not join INVENTORY, so its rows match the original; its quantity is the COALESCE value and it is not among the compared fields.",
    "Order is mapped as entity name OrderEntity in JPQL (class name kept as Order) because ORDER is a JPQL keyword; the JPQL queries use OrderEntity.",
    "Account.password is selected from SIGNON.PASSWORD so that getAccountByUsernameAndPassword can filter by it. getAccountByUsername therefore also returns the password in the entity; password is not among the compared fields.",
    "getInventoryQuantity: the task asks that each row come back as Object[]. A single-expression projection in Hibernate returns the scalar value (Integer) per row, not an Object[]. The method returns a Query with the scalar select and does not wrap it, so the rows are scalars. This deviates from the stated contract.",
    "The query classes are named in PascalCase after the method (GetAccountByUsername etc.) because a public class must be named after its file. The method names are the input's names, unchanged.",
    "Category, Product and Item use property access so that Hibernate calls the trimming setters (setCategoryId, setProductId, setItemId) as MyBatis did through its setters. The other entities use field access.",
    "Item.product is a @ManyToOne to Product joined on the PRODUCTID column (alias productId in the subselect) with insertable and updatable off; it uses the default EAGER fetch, so product values are loaded by separate selects within the same session.",
    "LineItem uses a composite key (ORDERID, LINENUM) through @IdClass(LineItemId.class). LineItem.item and LineItem.total are @Transient because the MyBatis query does not fill the item; the constructor LineItem(int, CartItem) and Order.initOrder/addLineItem(CartItem) were omitted because Cart and CartItem are not part of the input.",
    "Order.lineItems is transient, as the MyBatis query does not fill it; Account, Cart and CartItem references from the domain classes were dropped where they depend on types outside the input.",
    "boolean properties listOption and bannerOption map to PROFILE.MYLISTOPT and PROFILE.BANNEROPT (bit in SQL Server); the LocalDateTime order date maps to ORDERS.ORDERDATE (datetime), with no time-zone conversion.",
    "The JPQL keeps the original searchProductList semantics: lower(name) like :keywords, with the keywords passed unchanged; the Account, Order and Item queries keep the original order, where only getOrdersByUsername has an ORDER BY (orderDate).",
    "Insert and update statements of the mapper XML files (insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, insertOrder, insertOrderStatus, insertLineItem, updateInventoryQuantity, updateSequence) are not translated, because they are not among the queries the caller runs. getSequence is translated with a name parameter although the caller does not list it.",
    "No native SQL query is used, so no SqlQuery file is produced. The @Subselect texts are the only SQL outside JPQL.",
    "The Java package is Shop, as the rules require. The entity names (Account, Category, Item, LineItem, Product, Sequence, Inventory) are the class names."
  ]
}
```