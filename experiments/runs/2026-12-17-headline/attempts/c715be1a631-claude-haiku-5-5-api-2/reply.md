FILE: Account.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

import org.hibernate.annotations.Subselect;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;

@Entity
@Subselect("SELECT SIGNON.USERNAME AS username, SIGNON.PASSWORD AS password, ACCOUNT.EMAIL AS email, ACCOUNT.FIRSTNAME AS firstname, ACCOUNT.LASTNAME AS lastname, ACCOUNT.STATUS AS status, ACCOUNT.ADDR1 AS address1, ACCOUNT.ADDR2 AS address2, ACCOUNT.CITY AS city, ACCOUNT.STATE AS state, ACCOUNT.ZIP AS zip, ACCOUNT.COUNTRY AS country, ACCOUNT.PHONE AS phone, PROFILE.LANGPREF AS langpref, PROFILE.FAVCATEGORY AS favcategory, PROFILE.MYLISTOPT AS mylistopt, PROFILE.BANNEROPT AS banneropt, BANNERDATA.BANNERNAME AS bannername FROM [{{schema}}].ACCOUNT INNER JOIN [{{schema}}].SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID INNER JOIN [{{schema}}].PROFILE ON PROFILE.USERID = ACCOUNT.USERID INNER JOIN [{{schema}}].BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY")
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
    @Column(name = "langpref")
    private String languagePreference;
    @Column(name = "favcategory")
    private String favouriteCategoryId;
    @Column(name = "mylistopt")
    private boolean listOption;
    @Column(name = "banneropt")
    private boolean bannerOption;
    @Column(name = "bannername")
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

@Entity
@Table(name = "category", schema = "{{schema}}")
public class Category implements Serializable {

    private static final long serialVersionUID = 3992469837058393712L;

    @Id
    @Column(name = "catid", nullable = false, length = 10)
    private String categoryId;
    @Column(name = "name", length = 80)
    private String name;
    @Column(name = "descn", length = 255)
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
@Table(name = "item", schema = "{{schema}}")
@SecondaryTable(name = "inventory", schema = "{{schema}}",
        pkJoinColumns = @PrimaryKeyJoinColumn(name = "itemid", referencedColumnName = "itemid"))
public class Item implements Serializable {

    private static final long serialVersionUID = -2159121673445254631L;

    @Id
    @Column(name = "itemid", nullable = false, length = 10)
    private String itemId;
    @Column(name = "listprice", precision = 10, scale = 2)
    private BigDecimal listPrice;
    @Column(name = "unitcost", precision = 10, scale = 2)
    private BigDecimal unitCost;
    @Column(name = "supplier")
    private int supplierId;
    @Column(name = "status", length = 2)
    private String status;
    @Column(name = "attr1", length = 80)
    private String attribute1;
    @Column(name = "attr2", length = 80)
    private String attribute2;
    @Column(name = "attr3", length = 80)
    private String attribute3;
    @Column(name = "attr4", length = 80)
    private String attribute4;
    @Column(name = "attr5", length = 80)
    private String attribute5;
    @ManyToOne(optional = false)
    @JoinColumn(name = "productid", referencedColumnName = "productid", nullable = false)
    private Product product;
    @Column(table = "inventory", name = "qty", nullable = false)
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
    @Column(name = "quantity", nullable = false)
    private int quantity;
    @Column(name = "itemid", nullable = false, length = 10)
    private String itemId;
    @Column(name = "unitprice", nullable = false, precision = 10, scale = 2)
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

@Entity
@Table(name = "orders", schema = "{{schema}}")
@SecondaryTable(name = "orderstatus", schema = "{{schema}}",
        pkJoinColumns = @PrimaryKeyJoinColumn(name = "orderid", referencedColumnName = "orderid"))
public class Order implements Serializable {

    private static final long serialVersionUID = 6321792448424424931L;

    @Id
    @Column(name = "orderid", nullable = false)
    private int orderId;
    @Column(name = "userid", nullable = false, length = 80)
    private String username;
    @Column(name = "orderdate", nullable = false)
    private LocalDateTime orderDate;
    @Column(name = "shipaddr1", nullable = false, length = 80)
    private String shipAddress1;
    @Column(name = "shipaddr2", length = 80)
    private String shipAddress2;
    @Column(name = "shipcity", nullable = false, length = 80)
    private String shipCity;
    @Column(name = "shipstate", nullable = false, length = 80)
    private String shipState;
    @Column(name = "shipzip", nullable = false, length = 20)
    private String shipZip;
    @Column(name = "shipcountry", nullable = false, length = 20)
    private String shipCountry;
    @Column(name = "billaddr1", nullable = false, length = 80)
    private String billAddress1;
    @Column(name = "billaddr2", length = 80)
    private String billAddress2;
    @Column(name = "billcity", nullable = false, length = 80)
    private String billCity;
    @Column(name = "billstate", nullable = false, length = 80)
    private String billState;
    @Column(name = "billzip", nullable = false, length = 20)
    private String billZip;
    @Column(name = "billcountry", nullable = false, length = 20)
    private String billCountry;
    @Column(name = "courier", nullable = false, length = 80)
    private String courier;
    @Column(name = "totalprice", nullable = false, precision = 10, scale = 2)
    private BigDecimal totalPrice;
    @Column(name = "billtofirstname", nullable = false, length = 80)
    private String billToFirstName;
    @Column(name = "billtolastname", nullable = false, length = 80)
    private String billToLastName;
    @Column(name = "shiptofirstname", nullable = false, length = 80)
    private String shipToFirstName;
    @Column(name = "shiptolastname", nullable = false, length = 80)
    private String shipToLastName;
    @Column(name = "creditcard", nullable = false, length = 80)
    private String creditCard;
    @Column(name = "exprdate", nullable = false, length = 7)
    private String expiryDate;
    @Column(name = "cardtype", nullable = false, length = 80)
    private String cardType;
    @Column(name = "locale", nullable = false, length = 80)
    private String locale;
    @Column(table = "orderstatus", name = "status", length = 2)
    private String status;
    @Transient
    private List<LineItem> lineItems = new ArrayList<>();

    @Transient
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

@Entity
@Table(name = "product", schema = "{{schema}}")
public class Product implements Serializable {

    private static final long serialVersionUID = -7492639752670189553L;

    @Id
    @Column(name = "productid", nullable = false, length = 10)
    private String productId;
    @Column(name = "category", nullable = false, length = 10)
    private String categoryId;
    @Column(name = "name", length = 80)
    private String name;
    @Column(name = "descn", length = 255)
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
    @Column(name = "name", nullable = false, length = 30)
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

FILE: GetAccountByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsername {

    public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
        return em.createQuery("select a from Account a where a.username = :username", Account.class)
                .setParameter("username", username);
    }

}
```

FILE: getAccountByUsername.jpql | JpqlQuery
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
        return em.createQuery("select a from Account a where a.username = :username and a.password = :password", Account.class)
                .setParameter("username", username)
                .setParameter("password", password);
    }

}
```

FILE: getAccountByUsernameAndPassword.jpql | JpqlQuery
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
        return em.createQuery("select c from Category c where c.categoryId = :categoryId", Category.class)
                .setParameter("categoryId", categoryId);
    }

}
```

FILE: getCategory.jpql | JpqlQuery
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
        return em.createQuery("select c from Category c", Category.class);
    }

}
```

FILE: getCategoryList.jpql | JpqlQuery
```
select c from Category c
```

FILE: GetItem.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItem {

    public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
        return em.createQuery("select i from Item i where i.itemId = :itemId and i.quantity is not null", Item.class)
                .setParameter("itemId", itemId);
    }

}
```

FILE: getItem.jpql | JpqlQuery
```
select i from Item i where i.itemId = :itemId and i.quantity is not null
```

FILE: GetItemListByProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItemListByProduct {

    public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
        return em.createQuery("select i from Item i where i.product.productId = :productId", Item.class)
                .setParameter("productId", productId);
    }

}
```

FILE: getItemListByProduct.jpql | JpqlQuery
```
select i from Item i where i.product.productId = :productId
```

FILE: GetInventoryQuantity.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetInventoryQuantity {

    public static Query getInventoryQuantity(EntityManager em, String itemId) {
        return em.createNativeQuery("SELECT QTY FROM [{{schema}}].INVENTORY WHERE ITEMID = :itemId")
                .setParameter("itemId", itemId);
    }

}
```

FILE: getInventoryQuantity.sql | SqlQuery
```sql
SELECT QTY FROM [{{schema}}].INVENTORY WHERE ITEMID = :itemId
```

FILE: GetLineItemsByOrderId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetLineItemsByOrderId {

    public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
        return em.createQuery("select l from LineItem l where l.orderId = :orderId", LineItem.class)
                .setParameter("orderId", orderId);
    }

}
```

FILE: getLineItemsByOrderId.jpql | JpqlQuery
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
        return em.createQuery("select o from Order o where o.orderId = :orderId and o.status is not null", Order.class)
                .setParameter("orderId", orderId);
    }

}
```

FILE: getOrder.jpql | JpqlQuery
```
select o from Order o where o.orderId = :orderId and o.status is not null
```

FILE: GetOrdersByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrdersByUsername {

    public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
        return em.createQuery("select o from Order o where o.username = :username and o.status is not null order by o.orderDate", Order.class)
                .setParameter("username", username);
    }

}
```

FILE: getOrdersByUsername.jpql | JpqlQuery
```
select o from Order o where o.username = :username and o.status is not null order by o.orderDate
```

FILE: GetProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProduct {

    public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
        return em.createQuery("select p from Product p where p.productId = :productId", Product.class)
                .setParameter("productId", productId);
    }

}
```

FILE: getProduct.jpql | JpqlQuery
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
        return em.createQuery("select p from Product p where p.categoryId = :categoryId", Product.class)
                .setParameter("categoryId", categoryId);
    }

}
```

FILE: getProductListByCategory.jpql | JpqlQuery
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
        return em.createQuery("select p from Product p where lower(p.name) like :keywords", Product.class)
                .setParameter("keywords", keywords);
    }

}
```

FILE: searchProductList.jpql | JpqlQuery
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
        return em.createQuery("select s from Sequence s where s.name = :name", Sequence.class)
                .setParameter("name", name);
    }

}
```

FILE: getSequence.jpql | JpqlQuery
```
select s from Sequence s where s.name = :name
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not reported by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity and query classes use the package Shop, as the instructions require, not the input namespace org.mybatis.jpetstore.",
    "Every table and every SQL text carries the schema placeholder in the form [{{schema}}]. The placeholder is not replaced by me.",
    "Account is mapped as a read-only @Subselect over the same four-table INNER JOIN as the MyBatis select (ACCOUNT, SIGNON, PROFILE, BANNERDATA). The join therefore filters rows exactly as before. The subselect is needed because bannerdata has no key that joins to the profile key, so it cannot be a secondary table.",
    "Account.password is loaded from SIGNON.PASSWORD, which the MyBatis result map leaves null. It is loaded so that the password predicate of getAccountByUsernameAndPassword can use it. The row set is unchanged, but the field is populated.",
    "Item uses the table item with inventory as a secondary table joined on itemid. In getItem the predicate quantity is not null emulates the INNER JOIN to inventory. In getItemListByProduct the quantity is populated where MyBatis leaves it at 0, because that query does not select QTY.",
    "Item.product is a ManyToOne to Product through productid. This replaces the MyBatis dotted aliases product.productId, product.name, product.description and product.categoryId. The INNER JOIN to PRODUCT in the two MyBatis item queries is guaranteed by the foreign key fk_item_1, so it is not repeated in JPQL.",
    "Order uses the table orders with orderstatus as a secondary table joined on orderid. The predicate status is not null in getOrder and getOrdersByUsername emulates the INNER JOIN to ORDERSTATUS. Several orderstatus rows for one order give several result rows, as in MyBatis. Hibernate returns the same managed instance for each of them, so the status field holds the value of the first row, whereas MyBatis gives each row its own object.",
    "getOrder: MyBatis selectOne fails when more than one row matches. The Hibernate query returns a list, and the caller should use getSingleResult, which fails in the same case.",
    "Order.lineItems is transient and starts as an empty list, because the MyBatis result map does not load line items.",
    "The Order entity name is the class name Order. I assumed that Hibernate 7 HQL accepts Order as an entity name in the from clause, although it is also a keyword.",
    "LineItem uses the composite key (orderid, linenum) through @IdClass(LineItemId). LineItemId is a new JavaEntity file. LineItem.item and LineItem.total are transient, because the MyBatis result does not set the item, so the total stays null.",
    "The constructor LineItem(int, CartItem) and the method Order.initOrder(Account, Cart), and Order.addLineItem(CartItem) that depends on it, are left out. They depend on the classes Cart and CartItem, which are not in the input and therefore cannot be translated. The methods of Order and LineItem that remain are kept.",
    "Primitive mapped fields (Item.supplierId from the nullable column supplier, Item.quantity from the left-joined inventory row, Account.listOption and bannerOption from nullable int columns) fail in Hibernate on a NULL value, whereas MyBatis yields 0 or false. The translation assumes that the data has no NULL there, as the sample data does.",
    "getInventoryQuantity is a native T-SQL query with a named parameter, because INVENTORY is not mapped to an entity. It returns a jakarta.persistence.Query whose scalar result is an Integer. Its SQL is also in getInventoryQuantity.sql.",
    "getSequence takes the parameter name, the value the SQL binds as #{name}, and not the Sequence object that the MyBatis mapper method declares.",
    "The insert and update methods of the mapper interfaces (AccountMapper insert and update methods, ItemMapper.updateInventoryQuantity, LineItemMapper.insertLineItem, OrderMapper.insertOrder and insertOrderStatus, SequenceMapper.updateSequence) have no SQL in the input, because the excerpt removed those statements. No query is translated for them.",
    "The <cache /> elements of the mapper files, and the ORDERSTATUS column timestamp (not mapped), are not translated. Entities map only the columns the input queries use, plus the key columns.",
    "Java query files are named after their class, which uses the method name with a capital first letter. The JPQL files and the SQL file use the method name in lower case. For searchProductList the class is SearchProductList, because the name GetSearchProductList would not describe the method.",
    "The LineItem.quantity and Item.attributes and the other value fields keep their Java types from the input. The database types map as follows: decimal(10,2) to BigDecimal with precision 10 and scale 2, date to LocalDateTime, and varchar(n) to String with length n.",
    "The entity classes implement Serializable and keep their serialVersionUID values, as the input does. The primary-key-less Java types are kept as they are.",
    "No persistence.xml, configuration or connection string is provided, as the instructions require. The translation relies on Hibernate 7 auto-detecting the SQL Server dialect from the caller's configuration."
  ]
}
```