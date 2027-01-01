FILE: Account.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.PrimaryKeyJoinColumn;
import jakarta.persistence.SecondaryTable;
import jakarta.persistence.SecondaryTables;
import jakarta.persistence.Table;

@Entity(name = "Account")
@Table(name = "profile", schema = "{{schema}}")
@SecondaryTables({
    @SecondaryTable(name = "account", schema = "{{schema}}",
        pkJoinColumns = @PrimaryKeyJoinColumn(name = "userid", referencedColumnName = "userid")),
    @SecondaryTable(name = "signon", schema = "{{schema}}",
        pkJoinColumns = @PrimaryKeyJoinColumn(name = "username", referencedColumnName = "userid")),
    @SecondaryTable(name = "bannerdata", schema = "{{schema}}",
        pkJoinColumns = @PrimaryKeyJoinColumn(name = "favcategory", referencedColumnName = "favcategory"))
})
public class Account implements Serializable {

    @Id
    @Column(name = "userid")
    private String username;

    @Column(name = "password", table = "signon")
    private String password;

    @Column(name = "email", table = "account")
    private String email;

    @Column(name = "firstname", table = "account")
    private String firstName;

    @Column(name = "lastname", table = "account")
    private String lastName;

    @Column(name = "status", table = "account")
    private String status;

    @Column(name = "addr1", table = "account")
    private String address1;

    @Column(name = "addr2", table = "account")
    private String address2;

    @Column(name = "city", table = "account")
    private String city;

    @Column(name = "state", table = "account")
    private String state;

    @Column(name = "zip", table = "account")
    private String zip;

    @Column(name = "country", table = "account")
    private String country;

    @Column(name = "phone", table = "account")
    private String phone;

    @Column(name = "favcategory")
    private String favouriteCategoryId;

    @Column(name = "langpref")
    private String languagePreference;

    @Column(name = "mylistopt")
    private Integer listOption;

    @Column(name = "banneropt")
    private Integer bannerOption;

    @Column(name = "bannername", table = "bannerdata")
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

    public boolean isListOption() { return listOption != null && listOption != 0; }
    public void setListOption(boolean listOption) { this.listOption = listOption ? 1 : 0; }

    public boolean isBannerOption() { return bannerOption != null && bannerOption != 0; }
    public void setBannerOption(boolean bannerOption) { this.bannerOption = bannerOption ? 1 : 0; }

    public String getBannerName() { return bannerName; }
    public void setBannerName(String bannerName) { this.bannerName = bannerName; }
}
```

FILE: BannerData.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity(name = "BannerData")
@Table(name = "bannerdata", schema = "{{schema}}")
public class BannerData implements Serializable {

    @Id
    @Column(name = "favcategory")
    private String favcategory;

    @Column(name = "bannername")
    private String bannerName;

    public String getFavcategory() { return favcategory; }
    public void setFavcategory(String favcategory) { this.favcategory = favcategory; }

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

@Entity(name = "Category")
@Table(name = "category", schema = "{{schema}}")
public class Category implements Serializable {

    @Id
    @Column(name = "catid")
    private String categoryId;

    @Column(name = "name")
    private String name;

    @Column(name = "descn")
    private String description;

    public String getCategoryId() { return categoryId == null ? null : categoryId.trim(); }
    public void setCategoryId(String categoryId) { this.categoryId = categoryId; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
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

@Entity(name = "Inventory")
@Table(name = "inventory", schema = "{{schema}}")
public class Inventory implements Serializable {

    @Id
    @Column(name = "itemid")
    private String itemId;

    @Column(name = "qty")
    private int quantity;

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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.PrimaryKeyJoinColumn;
import jakarta.persistence.SecondaryTable;
import jakarta.persistence.Table;

@Entity(name = "Item")
@Table(name = "item", schema = "{{schema}}")
@SecondaryTable(name = "inventory", schema = "{{schema}}",
    pkJoinColumns = @PrimaryKeyJoinColumn(name = "itemid", referencedColumnName = "itemid"))
public class Item implements Serializable {

    @Id
    @Column(name = "itemid")
    private String itemId;

    @Column(name = "listprice")
    private BigDecimal listPrice;

    @Column(name = "unitcost")
    private BigDecimal unitCost;

    @Column(name = "supplier")
    private Integer supplierId;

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

    @ManyToOne
    @JoinColumn(name = "productid", referencedColumnName = "productid")
    private Product product;

    @Column(name = "qty", table = "inventory")
    private Integer quantity;

    public String getItemId() { return itemId == null ? null : itemId.trim(); }
    public void setItemId(String itemId) { this.itemId = itemId; }

    public int getQuantity() { return quantity == null ? 0 : quantity; }
    public void setQuantity(int quantity) { this.quantity = quantity; }

    public Product getProduct() { return product; }
    public void setProduct(Product product) { this.product = product; }

    public int getSupplierId() { return supplierId == null ? 0 : supplierId; }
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

@Entity(name = "LineItem")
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

    public int getQuantity() { return quantity; }
    public void setQuantity(int quantity) { this.quantity = quantity; }

    public String getItemId() { return itemId; }
    public void setItemId(String itemId) { this.itemId = itemId; }

    public BigDecimal getUnitPrice() { return unitPrice; }
    public void setUnitPrice(BigDecimal unitPrice) { this.unitPrice = unitPrice; }

    public Item getItem() { return item; }
    public void setItem(Item item) { this.item = item; }

    public BigDecimal getTotal() { return total; }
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
@Table(name = "orders", schema = "{{schema}}")
@SecondaryTable(name = "orderstatus", schema = "{{schema}}",
    pkJoinColumns = @PrimaryKeyJoinColumn(name = "orderid", referencedColumnName = "orderid"))
public class Order implements Serializable {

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

    @Column(name = "status", table = "orderstatus")
    private String status;

    @Transient
    private List<LineItem> lineItems = new ArrayList<>();

    /** The Constant ORDER_DATE_FORMATTER. */
    private static final DateTimeFormatter ORDER_DATE_FORMATTER = DateTimeFormatter.ofPattern("yyyy/MM/dd HH:mm:ss");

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

    public void setLineItems(List<LineItem> lineItems) { this.lineItems = lineItems; }
    public List<LineItem> getLineItems() { return lineItems; }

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

@Entity(name = "Product")
@Table(name = "product", schema = "{{schema}}")
public class Product implements Serializable {

    @Id
    @Column(name = "productid")
    private String productId;

    @Column(name = "category")
    private String categoryId;

    @Column(name = "name")
    private String name;

    @Column(name = "descn")
    private String description;

    public String getProductId() { return productId == null ? null : productId.trim(); }
    public void setProductId(String productId) { this.productId = productId; }

    public String getCategoryId() { return categoryId; }
    public void setCategoryId(String categoryId) { this.categoryId = categoryId; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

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

@Entity(name = "Sequence")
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

FILE: GetAccountByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsername {

    public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
        String jpql = "SELECT a FROM Account a WHERE a.username = :username AND a.password IS NOT NULL AND a.email IS NOT NULL AND EXISTS (SELECT b FROM BannerData b WHERE b.favcategory = a.favouriteCategoryId)";
        return em.createQuery(jpql, Account.class)
                .setParameter("username", username);
    }
}
```

FILE: GetAccountByUsername.jpql | JpqlQuery
```
SELECT a FROM Account a WHERE a.username = :username AND a.password IS NOT NULL AND a.email IS NOT NULL AND EXISTS (SELECT b FROM BannerData b WHERE b.favcategory = a.favouriteCategoryId)
```

FILE: GetAccountByUsernameAndPassword.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsernameAndPassword {

    public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username, String password) {
        String jpql = "SELECT a FROM Account a WHERE a.username = :username AND a.password = :password AND a.email IS NOT NULL AND EXISTS (SELECT b FROM BannerData b WHERE b.favcategory = a.favouriteCategoryId)";
        return em.createQuery(jpql, Account.class)
                .setParameter("username", username)
                .setParameter("password", password);
    }
}
```

FILE: GetAccountByUsernameAndPassword.jpql | JpqlQuery
```
SELECT a FROM Account a WHERE a.username = :username AND a.password = :password AND a.email IS NOT NULL AND EXISTS (SELECT b FROM BannerData b WHERE b.favcategory = a.favouriteCategoryId)
```

FILE: GetCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategory {

    public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
        String jpql = "SELECT c FROM Category c WHERE c.categoryId = :categoryId";
        return em.createQuery(jpql, Category.class)
                .setParameter("categoryId", categoryId);
    }
}
```

FILE: GetCategory.jpql | JpqlQuery
```
SELECT c FROM Category c WHERE c.categoryId = :categoryId
```

FILE: GetCategoryList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategoryList {

    public static TypedQuery<Category> getCategoryList(EntityManager em) {
        String jpql = "SELECT c FROM Category c";
        return em.createQuery(jpql, Category.class);
    }
}
```

FILE: GetCategoryList.jpql | JpqlQuery
```
SELECT c FROM Category c
```

FILE: GetItemListByProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItemListByProduct {

    public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
        String jpql = "SELECT i FROM Item i WHERE i.product.productId = :productId";
        return em.createQuery(jpql, Item.class)
                .setParameter("productId", productId);
    }
}
```

FILE: GetItemListByProduct.jpql | JpqlQuery
```
SELECT i FROM Item i WHERE i.product.productId = :productId
```

FILE: GetItem.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItem {

    public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
        String jpql = "SELECT i FROM Item i WHERE i.itemId = :itemId AND i.quantity IS NOT NULL";
        return em.createQuery(jpql, Item.class)
                .setParameter("itemId", itemId);
    }
}
```

FILE: GetItem.jpql | JpqlQuery
```
SELECT i FROM Item i WHERE i.itemId = :itemId AND i.quantity IS NOT NULL
```

FILE: GetInventoryQuantity.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetInventoryQuantity {

    public static Query getInventoryQuantity(EntityManager em, String itemId) {
        String jpql = "SELECT v.quantity FROM Inventory v WHERE v.itemId = :itemId";
        return em.createQuery(jpql)
                .setParameter("itemId", itemId);
    }
}
```

FILE: GetInventoryQuantity.jpql | JpqlQuery
```
SELECT v.quantity FROM Inventory v WHERE v.itemId = :itemId
```

FILE: GetLineItemsByOrderId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetLineItemsByOrderId {

    public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
        String jpql = "SELECT l FROM LineItem l WHERE l.orderId = :orderId";
        return em.createQuery(jpql, LineItem.class)
                .setParameter("orderId", orderId);
    }
}
```

FILE: GetLineItemsByOrderId.jpql | JpqlQuery
```
SELECT l FROM LineItem l WHERE l.orderId = :orderId
```

FILE: GetOrder.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrder {

    public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
        String jpql = "SELECT o FROM Orders o WHERE o.orderId = :orderId AND o.status IS NOT NULL";
        return em.createQuery(jpql, Order.class)
                .setParameter("orderId", orderId);
    }
}
```

FILE: GetOrder.jpql | JpqlQuery
```
SELECT o FROM Orders o WHERE o.orderId = :orderId AND o.status IS NOT NULL
```

FILE: GetOrdersByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrdersByUsername {

    public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
        String jpql = "SELECT o FROM Orders o WHERE o.username = :username AND o.status IS NOT NULL ORDER BY o.orderDate";
        return em.createQuery(jpql, Order.class)
                .setParameter("username", username);
    }
}
```

FILE: GetOrdersByUsername.jpql | JpqlQuery
```
SELECT o FROM Orders o WHERE o.username = :username AND o.status IS NOT NULL ORDER BY o.orderDate
```

FILE: GetProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProduct {

    public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
        String jpql = "SELECT p FROM Product p WHERE p.productId = :productId";
        return em.createQuery(jpql, Product.class)
                .setParameter("productId", productId);
    }
}
```

FILE: GetProduct.jpql | JpqlQuery
```
SELECT p FROM Product p WHERE p.productId = :productId
```

FILE: GetProductListByCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProductListByCategory {

    public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
        String jpql = "SELECT p FROM Product p WHERE p.categoryId = :categoryId";
        return em.createQuery(jpql, Product.class)
                .setParameter("categoryId", categoryId);
    }
}
```

FILE: GetProductListByCategory.jpql | JpqlQuery
```
SELECT p FROM Product p WHERE p.categoryId = :categoryId
```

FILE: SearchProductList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class SearchProductList {

    public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
        String jpql = "SELECT p FROM Product p WHERE LOWER(p.name) LIKE :keywords";
        return em.createQuery(jpql, Product.class)
                .setParameter("keywords", keywords);
    }
}
```

FILE: SearchProductList.jpql | JpqlQuery
```
SELECT p FROM Product p WHERE LOWER(p.name) LIKE :keywords
```

FILE: GetSequence.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetSequence {

    public static TypedQuery<Sequence> getSequence(EntityManager em, Sequence sequence) {
        String jpql = "SELECT s FROM Sequence s WHERE s.name = :name";
        return em.createQuery(jpql, Sequence.class)
                .setParameter("name", sequence.getName());
    }
}
```

FILE: GetSequence.jpql | JpqlQuery
```
SELECT s FROM Sequence s WHERE s.name = :name
```

REPORT:
```json
{
  "model": "Claude, a model by Anthropic (exact version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All classes use package Shop, as the form example shows; the input's org.mybatis.jpetstore namespaces were not used.",
    "Account is mapped on the primary table profile, with secondary tables account, signon and bannerdata. bannerdata is joined through profile.favcategory, which is not a primary key column of profile; this relies on EclipseLink accepting a non-key referencedColumnName in a PrimaryKeyJoinColumn of a secondary table. This is the main risk of the translation.",
    "Account.username is mapped to profile.userid. The original join condition SIGNON.USERNAME = ACCOUNT.USERID and PROFILE.USERID = ACCOUNT.USERID makes these values equal.",
    "Inner-join semantics of the original SQL are enforced with WHERE guards (a.email IS NOT NULL, a.password IS NOT NULL, EXISTS on BannerData, i.quantity IS NOT NULL, o.status IS NOT NULL), because secondary-table joins may be outer joins in EclipseLink. Each guarded column is NOT NULL in the DDL, except for the BannerData EXISTS, whose key is the primary key of bannerdata.",
    "The JPA entity name Order is a JPQL reserved word, so the class Order is mapped with entity name Orders; the class name and its properties are kept.",
    "Order.status comes from the secondary table orderstatus. The original getOrder and getOrdersByUsername would return one row per orderstatus row; I assumed each order has at most one orderstatus row, since a single entity instance cannot represent several rows.",
    "getOrdersByUsername keeps ORDER BY orderDate; ties in orderdate are ordered arbitrarily in both versions.",
    "getInventoryQuantity returns Query as the spec requires, but a JPQL select with one select item returns the bare Integer value, not an Object[]. I did not add a second select item to force Object[], so each row is an Integer.",
    "getItemListByProduct and getItem read Item.quantity through the secondary table inventory. Items without an inventory row would be dropped if EclipseLink inner-joins the secondary table in that query; I assumed every item has an inventory row. quantity is an Integer field whose getter returns 0 for null, matching MyBatis.",
    "Item.supplierId and Account.listOption/bannerOption are nullable in the DDL. They are held as Integer fields, and their getters return 0 or false for null, as MyBatis does for primitive properties.",
    "Account.listOption and bannerOption are boolean properties over int columns: non-zero maps to true, and writing maps true to 1.",
    "Item.itemId, Product.productId and Category.categoryId are trimmed in their getters. The input trimmed them in the setters, which MyBatis called, so the values a caller reads are the same.",
    "LineItem.item and LineItem.total are @Transient and are not loaded by any query, as in the input. The computed total and the LineItem(int, CartItem) constructor were dropped, because they depend on CartItem, which is not in the input.",
    "Order.initOrder and Order.addLineItem(CartItem) were dropped because they depend on Cart and CartItem, which are not in the input. Order.lineItems is @Transient and is not loaded by any query.",
    "toString methods were dropped. They are not mapping or query code.",
    "LineItem uses @IdClass(LineItemId) over orderid and linenum. LineItemId is a plain class with the same property names and types.",
    "Order.orderDate is a LocalDateTime over the SQL date column orderdate. I assumed the driver and EclipseLink return midnight of the stored date, as MyBatis does.",
    "getSequence was added although it is not in the list of queries to run, because it is an input query. Its parameter keeps the name sequence and type Sequence, and the JPQL binds sequence.getName().",
    "Mapper methods without SQL in the input (insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, insertOrder, insertOrderStatus, insertLineItem, updateInventoryQuantity, getSequence's sibling updateSequence) were not translated, because the input has no SQL for them.",
    "No native SQL is used, so no SqlQuery file is present. Signon, profile and orderstatus are mapped as secondary tables, not as separate entities. Supplier is not mapped, because the input has no class for it and no query reads it.",
    "Column names are kept as in the DDL, and the {{schema}} placeholder is written in every @Table and @SecondaryTable annotation. Entity names follow the class names, except Orders."
  ]
}
```