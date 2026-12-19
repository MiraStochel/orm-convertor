FILE: Account.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;
import org.hibernate.annotations.Synchronize;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;

@Entity
@Immutable
@Subselect("""
        SELECT s.username AS username,
               a.email AS email,
               a.firstname AS firstName,
               a.lastname AS lastName,
               a.status AS status,
               a.addr1 AS address1,
               a.addr2 AS address2,
               a.city AS city,
               a.state AS state,
               a.zip AS zip,
               a.country AS country,
               a.phone AS phone,
               s.password AS password,
               p.langpref AS languagePreference,
               p.favcategory AS favouriteCategoryId,
               p.mylistopt AS listOption,
               p.banneropt AS bannerOption,
               b.bannername AS bannerName
        FROM [{{schema}}].account a
        INNER JOIN [{{schema}}].signon s ON s.username = a.userid
        INNER JOIN [{{schema}}].profile p ON p.userid = a.userid
        INNER JOIN [{{schema}}].bannerdata b ON b.favcategory = p.favcategory
        """)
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

import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;
import org.hibernate.annotations.Synchronize;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;

@Entity
@Immutable
@Subselect("""
        SELECT i.itemid AS itemId,
               i.listprice AS listPrice,
               i.unitcost AS unitCost,
               COALESCE(i.supplier, 0) AS supplierId,
               i.status AS status,
               i.attr1 AS attribute1,
               i.attr2 AS attribute2,
               i.attr3 AS attribute3,
               i.attr4 AS attribute4,
               i.attr5 AS attribute5,
               i.productid AS productId,
               v.qty AS quantity
        FROM [{{schema}}].item i
        INNER JOIN [{{schema}}].inventory v ON i.itemid = v.itemid
        INNER JOIN [{{schema}}].product p ON p.productid = i.productid
        """)
@Synchronize({ "{{schema}}.item", "{{schema}}.inventory", "{{schema}}.product" })
public class Item implements Serializable {

    private static final long serialVersionUID = -2159121673445254631L;

    @Id
    @Column(name = "itemId")
    private String itemId;
    @Column(name = "listPrice")
    private BigDecimal listPrice;
    @Column(name = "unitCost")
    private BigDecimal unitCost;
    @Column(name = "supplierId")
    private int supplierId;
    @Column(name = "status")
    private String status;
    @Column(name = "attribute1")
    private String attribute1;
    @Column(name = "attribute2")
    private String attribute2;
    @Column(name = "attribute3")
    private String attribute3;
    @Column(name = "attribute4")
    private String attribute4;
    @Column(name = "attribute5")
    private String attribute5;
    @ManyToOne
    @JoinColumn(name = "productId", insertable = false, updatable = false)
    private Product product;
    @Column(name = "quantity")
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
@IdClass(LineItemKey.class)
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

FILE: LineItemKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class LineItemKey implements Serializable {

    private static final long serialVersionUID = 1L;

    private int orderId;
    private int lineNumber;

    public LineItemKey() {
    }

    public LineItemKey(int orderId, int lineNumber) {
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
        if (!(o instanceof LineItemKey)) {
            return false;
        }
        LineItemKey that = (LineItemKey) o;
        return orderId == that.orderId && lineNumber == that.lineNumber;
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
import org.hibernate.annotations.Synchronize;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Transient;

@Entity(name = "Orders")
@Immutable
@Subselect("""
        SELECT o.orderid AS orderId,
               o.userid AS username,
               o.orderdate AS orderDate,
               o.shipaddr1 AS shipAddress1,
               o.shipaddr2 AS shipAddress2,
               o.shipcity AS shipCity,
               o.shipstate AS shipState,
               o.shipzip AS shipZip,
               o.shipcountry AS shipCountry,
               o.billaddr1 AS billAddress1,
               o.billaddr2 AS billAddress2,
               o.billcity AS billCity,
               o.billstate AS billState,
               o.billzip AS billZip,
               o.billcountry AS billCountry,
               o.courier AS courier,
               o.totalprice AS totalPrice,
               o.billtofirstname AS billToFirstName,
               o.billtolastname AS billToLastName,
               o.shiptofirstname AS shipToFirstName,
               o.shiptolastname AS shipToLastName,
               o.creditcard AS creditCard,
               o.exprdate AS expiryDate,
               o.cardtype AS cardType,
               o.locale AS locale,
               s.status AS status
        FROM [{{schema}}].orders o
        INNER JOIN [{{schema}}].orderstatus s ON s.orderid = o.orderid
        """)
@Synchronize({ "{{schema}}.orders", "{{schema}}.orderstatus" })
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
    @Column(name = "productid")
    private String productId;
    @Column(name = "category")
    private String categoryId;
    @Column(name = "name")
    private String name;
    @Column(name = "descn")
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
        String jpql = """
                select a from Account a where a.username = :username
                """;
        return em.createQuery(jpql, Account.class)
                .setParameter("username", username);
    }

}
```

FILE: getAccountByUsername.jpql | JpqlQuery
```text
select a from Account a where a.username = :username
```

FILE: GetAccountByUsernameAndPassword.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsernameAndPassword {

    public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username, String password) {
        String jpql = """
                select a from Account a where a.username = :username and a.password = :password
                """;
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

FILE: GetCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategory {

    public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
        String jpql = """
                select c from Category c where c.categoryId = :categoryId
                """;
        return em.createQuery(jpql, Category.class)
                .setParameter("categoryId", categoryId);
    }

}
```

FILE: getCategory.jpql | JpqlQuery
```text
select c from Category c where c.categoryId = :categoryId
```

FILE: GetCategoryList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategoryList {

    public static TypedQuery<Category> getCategoryList(EntityManager em) {
        String jpql = """
                select c from Category c
                """;
        return em.createQuery(jpql, Category.class);
    }

}
```

FILE: getCategoryList.jpql | JpqlQuery
```text
select c from Category c
```

FILE: GetItem.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItem {

    public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
        String jpql = """
                select i from Item i where i.itemId = :itemId
                """;
        return em.createQuery(jpql, Item.class)
                .setParameter("itemId", itemId);
    }

}
```

FILE: getItem.jpql | JpqlQuery
```text
select i from Item i where i.itemId = :itemId
```

FILE: GetItemListByProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItemListByProduct {

    public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
        String jpql = """
                select i from Item i where i.product.productId = :productId
                """;
        return em.createQuery(jpql, Item.class)
                .setParameter("productId", productId);
    }

}
```

FILE: getItemListByProduct.jpql | JpqlQuery
```text
select i from Item i where i.product.productId = :productId
```

FILE: GetInventoryQuantity.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetInventoryQuantity {

    public static Query getInventoryQuantity(EntityManager em, String itemId) {
        String sql = """
                SELECT QTY AS value FROM [{{schema}}].inventory WHERE ITEMID = :itemId
                """;
        return em.createNativeQuery(sql)
                .setParameter("itemId", itemId);
    }

}
```

FILE: getInventoryQuantity.sql | SqlQuery
```sql
SELECT QTY AS value FROM [{{schema}}].inventory WHERE ITEMID = :itemId
```

FILE: GetLineItemsByOrderId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetLineItemsByOrderId {

    public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
        String jpql = """
                select l from LineItem l where l.orderId = :orderId
                """;
        return em.createQuery(jpql, LineItem.class)
                .setParameter("orderId", orderId);
    }

}
```

FILE: getLineItemsByOrderId.jpql | JpqlQuery
```text
select l from LineItem l where l.orderId = :orderId
```

FILE: GetOrder.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrder {

    public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
        String jpql = """
                select o from Orders o where o.orderId = :orderId
                """;
        return em.createQuery(jpql, Order.class)
                .setParameter("orderId", orderId);
    }

}
```

FILE: getOrder.jpql | JpqlQuery
```text
select o from Orders o where o.orderId = :orderId
```

FILE: GetOrdersByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrdersByUsername {

    public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
        String jpql = """
                select o from Orders o where o.username = :username order by o.orderDate
                """;
        return em.createQuery(jpql, Order.class)
                .setParameter("username", username);
    }

}
```

FILE: getOrdersByUsername.jpql | JpqlQuery
```text
select o from Orders o where o.username = :username order by o.orderDate
```

FILE: GetProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProduct {

    public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
        String jpql = """
                select p from Product p where p.productId = :productId
                """;
        return em.createQuery(jpql, Product.class)
                .setParameter("productId", productId);
    }

}
```

FILE: getProduct.jpql | JpqlQuery
```text
select p from Product p where p.productId = :productId
```

FILE: GetProductListByCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProductListByCategory {

    public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
        String jpql = """
                select p from Product p where p.categoryId = :categoryId
                """;
        return em.createQuery(jpql, Product.class)
                .setParameter("categoryId", categoryId);
    }

}
```

FILE: getProductListByCategory.jpql | JpqlQuery
```text
select p from Product p where p.categoryId = :categoryId
```

FILE: SearchProductList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class SearchProductList {

    public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
        String jpql = """
                select p from Product p where lower(p.name) like :keywords
                """;
        return em.createQuery(jpql, Product.class)
                .setParameter("keywords", keywords);
    }

}
```

FILE: searchProductList.jpql | JpqlQuery
```text
select p from Product p where lower(p.name) like :keywords
```

FILE: GetSequence.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetSequence {

    public static TypedQuery<Sequence> getSequence(EntityManager em, Sequence sequence) {
        String jpql = """
                select s from Sequence s where s.name = :name
                """;
        return em.createQuery(jpql, Sequence.class)
                .setParameter("name", sequence.getName());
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
  "model": "Claude, made by Anthropic (exact version not stated to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Shop, as the answer format example gives it; the input namespace org.mybatis.jpetstore.domain is replaced, not kept.",
    "Each MyBatis select that joins tables is mapped to an entity through a read-only Hibernate @Subselect (with @Immutable and @Synchronize) that holds the same inner joins and conditions; this is Hibernate-specific, beyond the plain jakarta.persistence annotations. Account covers ACCOUNT, SIGNON, PROFILE and BANNERDATA; Item covers ITEM, INVENTORY and PRODUCT; Order covers ORDERS and ORDERSTATUS.",
    "Entity Order is named Orders in JPQL (@Entity(name = \"Orders\")), because ORDER is a JPQL keyword; the class keeps the name Order.",
    "Account.password is populated from SIGNON.PASSWORD in every Account entity; the MyBatis selects leave password unset, so the translated objects carry a value where the input object had none. The rows returned are the same.",
    "Item.quantity is populated from INVENTORY in getItemListByProduct, where MyBatis leaves quantity at 0. Because the view inner-joins INVENTORY, getItemListByProduct would also omit an item that has no inventory row; the input's getItemListByProduct does not require one. The seeded data has an inventory row for every item.",
    "Item.supplierId uses COALESCE(supplier, 0) so that a NULL supplier is read as 0, as MyBatis reads it into an int.",
    "Account.listOption and Account.bannerOption are int columns mapped to Java boolean; this relies on the JDBC driver's getBoolean conversion of integers.",
    "Order.orderDate is a LocalDateTime read from a date column; this relies on the driver converting the date value.",
    "Order returns one object per joined ORDERSTATUS row, as the MyBatis select does; Hibernate also returns duplicates for entity queries without DISTINCT.",
    "Field access is used, so the setter logic that trims IDs (Category, Item, Product) is not run when Hibernate loads an entity; it runs for values set by application code. For varchar keys with trailing blanks, the loaded value differs from MyBatis.",
    "LineItemKey.java is an extra class not in the input, needed as the @IdClass for the composite key (orderid, linenum) of LINEITEM.",
    "The query methods for getInventoryQuantity is a native query (createNativeQuery) over INVENTORY, because no mapped entity covers INVENTORY alone; it returns Query, not TypedQuery, and its result is an Integer.",
    "getSequence takes the Sequence parameter as the source gives it and binds :name to sequence.getName(), as the MyBatis #{name} reads the property of that parameter object.",
    "The MyBatis write statements (insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, updateInventoryQuantity, insertLineItem, insertOrder, insertOrderStatus, updateSequence) are not translated, because the input XML leaves their statements out and there is no SQL to translate.",
    "The mapper interfaces are not translated as Java interfaces; each select becomes one query class with a static method, as the form requires.",
    "Domain methods that need Cart and CartItem, which are not in the input (Order.initOrder, Order.addLineItem(CartItem), and the LineItem(int, CartItem) constructor), are dropped because they cannot compile without those classes. The remaining domain methods are kept.",
    "License headers, excerpt notes and Javadoc of the input files are dropped.",
    "The SUPPLIER table is not mapped, since no input select reads it; Item.supplierId is read from ITEM.SUPPLIER only.",
    "The @Synchronize table names are written as {{schema}}.table, and the Hibernate table names use the schema {{schema}} in @Table; the SQL text of @Subselect and the native query uses [{{schema}}].table.",
    "The ITEM and ORDERSTATUS column [timestamp] is not mapped, since no entity uses it.",
    "Column names in @Column are the aliases of the @Subselect, the names of the tables for plain entities; no quoting is used, and the identifiers are case-insensitive in SQL Server.",
    "Mapping is not checked against the database, since the code was not compiled or run here."
  ]
}
```