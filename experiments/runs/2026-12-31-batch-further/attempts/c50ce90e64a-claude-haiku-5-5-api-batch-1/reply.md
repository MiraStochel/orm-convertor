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
 * The Class Account. Read-only view over ACCOUNT, SIGNON, PROFILE and BANNERDATA,
 * joined exactly as in the source AccountMapper.xml.
 */
@Entity
@Immutable
@Subselect("""
    SELECT SIGNON.USERNAME AS username,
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
           COALESCE(PROFILE.MYLISTOPT, 0) AS listOption,
           COALESCE(PROFILE.BANNEROPT, 0) AS bannerOption,
           BANNERDATA.BANNERNAME AS bannerName
    FROM {{schema}}.ACCOUNT AS ACCOUNT
    INNER JOIN {{schema}}.SIGNON AS SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
    INNER JOIN {{schema}}.PROFILE AS PROFILE ON PROFILE.USERID = ACCOUNT.USERID
    INNER JOIN {{schema}}.BANNERDATA AS BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
    """)
public class Account implements Serializable {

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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * The Class Category. Mapped to the CATEGORY table.
 * Property access keeps the trimming setter of the source class.
 */
@Entity
@Table(name = "category", schema = "{{schema}}")
@Access(AccessType.PROPERTY)
public class Category implements Serializable {

    private String categoryId;
    private String name;
    private String description;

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

FILE: Item.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.math.BigDecimal;

import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;

/**
 * The Class Item. Read-only view: ITEM joined with PRODUCT (inner) and INVENTORY (left outer).
 * Queries that need the inventory row filter on it explicitly.
 * Property access keeps the trimming setter of the source class.
 */
@Entity
@Immutable
@Access(AccessType.PROPERTY)
@Subselect("""
    SELECT I.ITEMID AS itemId,
           I.LISTPRICE AS listPrice,
           I.UNITCOST AS unitCost,
           COALESCE(I.SUPPLIER, 0) AS supplierId,
           I.PRODUCTID AS productid,
           I.STATUS AS status,
           I.ATTR1 AS attribute1,
           I.ATTR2 AS attribute2,
           I.ATTR3 AS attribute3,
           I.ATTR4 AS attribute4,
           I.ATTR5 AS attribute5,
           COALESCE(V.QTY, 0) AS quantity
    FROM {{schema}}.ITEM AS I
    INNER JOIN {{schema}}.PRODUCT AS P ON P.PRODUCTID = I.PRODUCTID
    LEFT OUTER JOIN {{schema}}.INVENTORY AS V ON V.ITEMID = I.ITEMID
    """)
public class Item implements Serializable {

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
    @Column(name = "itemId")
    public String getItemId() { return itemId; }
    public void setItemId(String itemId) { this.itemId = itemId.trim(); }

    @Column(name = "listPrice")
    public BigDecimal getListPrice() { return listPrice; }
    public void setListPrice(BigDecimal listPrice) { this.listPrice = listPrice; }

    @Column(name = "unitCost")
    public BigDecimal getUnitCost() { return unitCost; }
    public void setUnitCost(BigDecimal unitCost) { this.unitCost = unitCost; }

    @Column(name = "supplierId")
    public int getSupplierId() { return supplierId; }
    public void setSupplierId(int supplierId) { this.supplierId = supplierId; }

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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "productid", insertable = false, updatable = false)
    public Product getProduct() { return product; }
    public void setProduct(Product product) { this.product = product; }

    @Column(name = "quantity")
    public int getQuantity() { return quantity; }
    public void setQuantity(int quantity) { this.quantity = quantity; }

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
 * The Class Inventory. Mapped to the INVENTORY table (used by the inventory queries).
 */
@Entity
@Table(name = "inventory", schema = "{{schema}}")
public class Inventory implements Serializable {

    @Id
    @Column(name = "itemid")
    private String itemId;

    @Column(name = "qty")
    private int qty;

    public String getItemId() { return itemId; }
    public void setItemId(String itemId) { this.itemId = itemId; }

    public int getQty() { return qty; }
    public void setQty(int qty) { this.qty = qty; }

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

/**
 * The Class LineItem. Mapped to the LINEITEM table, composite key (orderId, lineNumber).
 */
@Entity
@Table(name = "lineitem", schema = "{{schema}}")
@IdClass(LineItemId.class)
public class LineItem implements Serializable {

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

    public LineItem() {
    }

    public int getOrderId() { return orderId; }
    public void setOrderId(int orderId) { this.orderId = orderId; }

    public int getLineNumber() { return lineNumber; }
    public void setLineNumber(int lineNumber) { this.lineNumber = lineNumber; }

    public int getQuantity() { return quantity; }
    public void setQuantity(int quantity) { this.quantity = quantity; }

    public String getItemId() { return itemId; }
    public void setItemId(String itemId) { this.itemId = itemId; }

    public BigDecimal getUnitPrice() { return unitPrice; }
    public void setUnitPrice(BigDecimal unitPrice) { this.unitPrice = unitPrice; }

}
```

FILE: LineItemId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

/**
 * The id class of LineItem: (orderId, lineNumber).
 */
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

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;

import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;

/**
 * The Class Order. Read-only view: ORDERS joined with ORDERSTATUS, as in the source OrderMapper.xml.
 * One row per status row, so the key is (orderId, lineNum).
 */
@Entity
@Immutable
@IdClass(OrderId.class)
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
           ORDERSTATUS.LINENUM AS lineNum,
           ORDERS.TOTALPRICE AS totalPrice,
           ORDERS.USERID AS username,
           ORDERSTATUS.STATUS AS status
    FROM {{schema}}.ORDERS AS ORDERS
    INNER JOIN {{schema}}.ORDERSTATUS AS ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
    """)
public class Order implements Serializable {

    @Id
    @Column(name = "orderId")
    private int orderId;

    @Id
    @Column(name = "lineNum")
    private int lineNum;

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

    public int getOrderId() { return orderId; }
    public void setOrderId(int orderId) { this.orderId = orderId; }

    public int getLineNum() { return lineNum; }
    public void setLineNum(int lineNum) { this.lineNum = lineNum; }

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

}
```

FILE: OrderId.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

/**
 * The id class of Order: (orderId, lineNum).
 */
public class OrderId implements Serializable {

    private int orderId;
    private int lineNum;

    public OrderId() {
    }

    public OrderId(int orderId, int lineNum) {
        this.orderId = orderId;
        this.lineNum = lineNum;
    }

    public int getOrderId() { return orderId; }
    public void setOrderId(int orderId) { this.orderId = orderId; }

    public int getLineNum() { return lineNum; }
    public void setLineNum(int lineNum) { this.lineNum = lineNum; }

    @Override
    public boolean equals(Object o) {
        if (this == o) {
            return true;
        }
        if (!(o instanceof OrderId other)) {
            return false;
        }
        return orderId == other.orderId && lineNum == other.lineNum;
    }

    @Override
    public int hashCode() {
        return Objects.hash(orderId, lineNum);
    }

}
```

FILE: Product.java | JavaEntity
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
 * The Class Product. Mapped to the PRODUCT table.
 * Property access keeps the trimming setter of the source class.
 */
@Entity
@Table(name = "product", schema = "{{schema}}")
@Access(AccessType.PROPERTY)
public class Product implements Serializable {

    private String productId;
    private String categoryId;
    private String name;
    private String description;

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

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * The Class Sequence. Mapped to the SEQUENCE table.
 */
@Entity
@Table(name = "sequence", schema = "{{schema}}")
public class Sequence implements Serializable {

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
        return em.createQuery("select a from Account a where a.username = :username", Account.class)
                .setParameter("username", username);
    }

}
```

FILE: getAccountByUsername.jpql | JpqlQuery
```jpql
select a from Account a where a.username = :username
```

FILE: getAccountByUsernameAndPassword.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getAccountByUsernameAndPassword {

    public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username, String password) {
        return em.createQuery(
                        "select a from Account a where a.username = :username and a.password = :password", Account.class)
                .setParameter("username", username)
                .setParameter("password", password);
    }

}
```

FILE: getAccountByUsernameAndPassword.jpql | JpqlQuery
```jpql
select a from Account a where a.username = :username and a.password = :password
```

FILE: getCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getCategory {

    public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
        return em.createQuery("select c from Category c where c.categoryId = :categoryId", Category.class)
                .setParameter("categoryId", categoryId);
    }

}
```

FILE: getCategory.jpql | JpqlQuery
```jpql
select c from Category c where c.categoryId = :categoryId
```

FILE: getCategoryList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getCategoryList {

    public static TypedQuery<Category> getCategoryList(EntityManager em) {
        return em.createQuery("select c from Category c", Category.class);
    }

}
```

FILE: getCategoryList.jpql | JpqlQuery
```jpql
select c from Category c
```

FILE: getItemListByProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getItemListByProduct {

    public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
        return em.createQuery("select i from Item i where i.product.productId = :productId", Item.class)
                .setParameter("productId", productId);
    }

}
```

FILE: getItemListByProduct.jpql | JpqlQuery
```jpql
select i from Item i where i.product.productId = :productId
```

FILE: getItem.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getItem {

    public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
        return em.createQuery(
                        "select i from Item i where i.itemId = :itemId "
                                + "and exists (select v.itemId from Inventory v where v.itemId = i.itemId)",
                        Item.class)
                .setParameter("itemId", itemId);
    }

}
```

FILE: getItem.jpql | JpqlQuery
```jpql
select i from Item i where i.itemId = :itemId and exists (select v.itemId from Inventory v where v.itemId = i.itemId)
```

FILE: getInventoryQuantity.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getInventoryQuantity {

    public static Query getInventoryQuantity(EntityManager em, String itemId) {
        return em.createQuery("select v.qty from Inventory v where v.itemId = :itemId")
                .setParameter("itemId", itemId);
    }

}
```

FILE: getInventoryQuantity.jpql | JpqlQuery
```jpql
select v.qty from Inventory v where v.itemId = :itemId
```

FILE: getLineItemsByOrderId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getLineItemsByOrderId {

    public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
        return em.createQuery("select l from LineItem l where l.orderId = :orderId", LineItem.class)
                .setParameter("orderId", orderId);
    }

}
```

FILE: getLineItemsByOrderId.jpql | JpqlQuery
```jpql
select l from LineItem l where l.orderId = :orderId
```

FILE: getOrder.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getOrder {

    public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
        return em.createQuery("select o from Order o where o.orderId = :orderId", Order.class)
                .setParameter("orderId", orderId);
    }

}
```

FILE: getOrder.jpql | JpqlQuery
```jpql
select o from Order o where o.orderId = :orderId
```

FILE: getOrdersByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getOrdersByUsername {

    public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
        return em.createQuery("select o from Order o where o.username = :username order by o.orderDate", Order.class)
                .setParameter("username", username);
    }

}
```

FILE: getOrdersByUsername.jpql | JpqlQuery
```jpql
select o from Order o where o.username = :username order by o.orderDate
```

FILE: getProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getProduct {

    public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
        return em.createQuery("select p from Product p where p.productId = :productId", Product.class)
                .setParameter("productId", productId);
    }

}
```

FILE: getProduct.jpql | JpqlQuery
```jpql
select p from Product p where p.productId = :productId
```

FILE: getProductListByCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getProductListByCategory {

    public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
        return em.createQuery("select p from Product p where p.categoryId = :categoryId", Product.class)
                .setParameter("categoryId", categoryId);
    }

}
```

FILE: getProductListByCategory.jpql | JpqlQuery
```jpql
select p from Product p where p.categoryId = :categoryId
```

FILE: searchProductList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class searchProductList {

    public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
        return em.createQuery("select p from Product p where lower(p.name) like :keywords", Product.class)
                .setParameter("keywords", keywords);
    }

}
```

FILE: searchProductList.jpql | JpqlQuery
```jpql
select p from Product p where lower(p.name) like :keywords
```

FILE: getSequence.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getSequence {

    public static TypedQuery<Sequence> getSequence(EntityManager em, Sequence sequence) {
        return em.createQuery("select s from Sequence s where s.name = :name", Sequence.class)
                .setParameter("name", sequence.getName());
    }

}
```

FILE: getSequence.jpql | JpqlQuery
```jpql
select s from Sequence s where s.name = :name
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact model version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Shop, as the form states, although the input namespace is org.mybatis.jpetstore.domain.",
    "Account, Item and Order are read-only @Subselect entities that repeat the source joins exactly; the source WHERE conditions become JPQL predicates on the subselect columns. No ORDER BY is placed inside a subselect.",
    "Account maps SIGNON.PASSWORD as password because getAccountByUsernameAndPassword filters on it. getAccountByUsername therefore also returns a password, which the source leaves null; password is not among the compared fields.",
    "Account.listOption and bannerOption come from COALESCE(..., 0) so that a NULL flag gives false, as MyBatis does for primitive booleans.",
    "Item.supplierId uses COALESCE(SUPPLIER, 0), mirroring MyBatis for a primitive int with NULL.",
    "Item uses a LEFT OUTER JOIN to INVENTORY with COALESCE(QTY, 0) so that getItemListByProduct keeps every item of the product, as the source does. getItem adds an EXISTS on Inventory to keep the source inner join. Items of getItemListByProduct without an inventory row get quantity 0, which equals the source default; quantity is not compared for that query.",
    "Item.product is a LAZY ManyToOne through productid (insertable and updatable false). The source fills product.productId, product.name, product.description and product.categoryId; these are not compared fields.",
    "Category, Product and Item use property access so that their setters trim the key as the source setters do.",
    "Order uses a composite key (orderId, lineNum) through the @IdClass OrderId, because ORDERSTATUS can hold several rows per order and each source row is a separate Order. This adds the property lineNum to Order.",
    "Order.lineItems and LineItem.item and LineItem.total have no column; they are not mapped.",
    "The source ORDERDATE is a SQL date mapped to LocalDateTime; it reads as midnight, as with MyBatis.",
    "getInventoryQuantity selects one field. Under JPA a single-item select returns a scalar per row, not an Object[]; the translation keeps the one field the source lists.",
    "An Inventory entity (table INVENTORY) was added, which is not an input class, to support getInventoryQuantity and the EXISTS in getItem.",
    "LineItemId and OrderId are helper id classes for @IdClass; they are not entities.",
    "getSequence was translated although it is not in the caller's list, so that SequenceMapper is covered; its parameter stays the Sequence object and its name is read from it.",
    "The insert and update methods of the mapper interfaces have no XML statements in the input, so none are translated.",
    "No native SQL is used, so there are no SqlQuery files.",
    "The entity name Order is used unquoted in JPQL, relying on Hibernate accepting it as an identifier.",
    "The query class names equal the method names, following the file naming rule; the methods carry the same names."
  ]
}
```