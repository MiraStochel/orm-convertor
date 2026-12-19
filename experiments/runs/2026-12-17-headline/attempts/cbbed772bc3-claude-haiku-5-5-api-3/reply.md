FILE: Account.java | JavaEntity
```java
package Shop;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Converter;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.PrimaryKeyJoinColumn;
import jakarta.persistence.SecondaryTable;
import jakarta.persistence.SecondaryTables;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

@Entity
@Table(name = "account", schema = "{{schema}}")
@SecondaryTables({
    @SecondaryTable(name = "signon", schema = "{{schema}}",
        pkJoinColumns = @PrimaryKeyJoinColumn(name = "username", referencedColumnName = "userid")),
    @SecondaryTable(name = "profile", schema = "{{schema}}",
        pkJoinColumns = @PrimaryKeyJoinColumn(name = "userid", referencedColumnName = "userid"))
})
public class Account {

    @Id
    @Column(name = "userid")
    private String username;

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

    @Column(name = "password", table = "signon")
    private String password;

    @Column(name = "langpref", table = "profile")
    private String languagePreference;

    @Column(name = "favcategory", table = "profile")
    private String favouriteCategoryId;

    @Convert(converter = Account.IntegerToBoolean.class)
    @Column(name = "mylistopt", table = "profile")
    private boolean listOption;

    @Convert(converter = Account.IntegerToBoolean.class)
    @Column(name = "banneropt", table = "profile")
    private boolean bannerOption;

    /** Not mapped: bannerdata is reached through profile.favcategory, which is not a key join. */
    @Transient
    private String bannerName;

    @Converter
    public static class IntegerToBoolean implements AttributeConverter<Boolean, Integer> {

        @Override
        public Integer convertToDatabaseColumn(Boolean value) {
            return Boolean.TRUE.equals(value) ? 1 : 0;
        }

        @Override
        public Boolean convertToEntityAttribute(Integer column) {
            return column != null && column != 0;
        }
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

FILE: BannerData.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "bannerdata", schema = "{{schema}}")
public class BannerData {

    @Id
    @Column(name = "favcategory")
    private String favouriteCategoryId;

    @Column(name = "bannername")
    private String bannerName;

    public String getFavouriteCategoryId() { return favouriteCategoryId; }

    public void setFavouriteCategoryId(String favouriteCategoryId) { this.favouriteCategoryId = favouriteCategoryId; }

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
    private int qty;

    public String getItemId() { return itemId; }

    public void setItemId(String itemId) { this.itemId = itemId; }

    public int getQty() { return qty; }

    public void setQty(int qty) { this.qty = qty; }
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
import jakarta.persistence.PrimaryKeyJoinColumn;
import jakarta.persistence.SecondaryTable;
import jakarta.persistence.Table;

@Entity
@Table(name = "item", schema = "{{schema}}")
@SecondaryTable(name = "inventory", schema = "{{schema}}",
    pkJoinColumns = @PrimaryKeyJoinColumn(name = "itemid", referencedColumnName = "itemid"))
public class Item {

    @Id
    @Column(name = "itemid")
    private String itemId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "productid", referencedColumnName = "productid")
    private Product product;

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

    @Column(name = "qty", table = "inventory")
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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

@Entity
@Table(name = "lineitem", schema = "{{schema}}")
@IdClass(LineItem.LineItemKey.class)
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

    @ManyToOne
    @JoinColumn(name = "itemid", referencedColumnName = "itemid", insertable = false, updatable = false)
    private Item item;

    /** Not persisted: derived from unit price and quantity. */
    @Transient
    private BigDecimal total;

    public LineItem() {
    }

    public static class LineItemKey implements Serializable {

        private int orderId;
        private int lineNumber;

        public LineItemKey() {
        }

        public LineItemKey(int orderId, int lineNumber) {
            this.orderId = orderId;
            this.lineNumber = lineNumber;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof LineItemKey)) {
                return false;
            }
            LineItemKey other = (LineItemKey) o;
            return orderId == other.orderId && lineNumber == other.lineNumber;
        }

        @Override
        public int hashCode() {
            return java.util.Objects.hash(orderId, lineNumber);
        }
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

    public void setTotal(BigDecimal total) { this.total = total; }

    public Item getItem() { return item; }

    public void setItem(Item item) { this.item = item; }

    public int getQuantity() { return quantity; }

    public void setQuantity(int quantity) { this.quantity = quantity; }
}
```

FILE: Order.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

/** Named Orders in JPQL, because ORDER is a reserved word of the JPQL grammar. */
@Entity(name = "Orders")
@Table(name = "orders", schema = "{{schema}}")
public class Order {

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

    /** Not mapped: the status comes from orderstatus, which has one row per line. */
    @Transient
    private String status;

    /** Read-only: lineitem rows of this order. Not filled by the queries. */
    @OneToMany(fetch = FetchType.LAZY)
    @JoinColumn(name = "orderid", referencedColumnName = "orderid", insertable = false, updatable = false)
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
}
```

FILE: OrderStatus.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.time.LocalDateTime;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "orderstatus", schema = "{{schema}}")
@IdClass(OrderStatus.OrderStatusKey.class)
public class OrderStatus {

    @Id
    @Column(name = "orderid")
    private int orderId;

    @Id
    @Column(name = "linenum")
    private int lineNumber;

    @Column(name = "timestamp")
    private LocalDateTime timestamp;

    @Column(name = "status")
    private String status;

    public static class OrderStatusKey implements Serializable {

        private int orderId;
        private int lineNumber;

        public OrderStatusKey() {
        }

        public OrderStatusKey(int orderId, int lineNumber) {
            this.orderId = orderId;
            this.lineNumber = lineNumber;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof OrderStatusKey)) {
                return false;
            }
            OrderStatusKey other = (OrderStatusKey) o;
            return orderId == other.orderId && lineNumber == other.lineNumber;
        }

        @Override
        public int hashCode() {
            return java.util.Objects.hash(orderId, lineNumber);
        }
    }

    public int getOrderId() { return orderId; }

    public void setOrderId(int orderId) { this.orderId = orderId; }

    public int getLineNumber() { return lineNumber; }

    public void setLineNumber(int lineNumber) { this.lineNumber = lineNumber; }

    public LocalDateTime getTimestamp() { return timestamp; }

    public void setTimestamp(LocalDateTime timestamp) { this.timestamp = timestamp; }

    public String getStatus() { return status; }

    public void setStatus(String status) { this.status = status; }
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
}
```

FILE: Profile.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "profile", schema = "{{schema}}")
public class Profile {

    @Id
    @Column(name = "userid")
    private String userId;

    @Column(name = "langpref")
    private String languagePreference;

    @Column(name = "favcategory")
    private String favouriteCategoryId;

    @Column(name = "mylistopt")
    private Integer listOption;

    @Column(name = "banneropt")
    private Integer bannerOption;

    public String getUserId() { return userId; }

    public void setUserId(String userId) { this.userId = userId; }

    public String getLanguagePreference() { return languagePreference; }

    public void setLanguagePreference(String languagePreference) { this.languagePreference = languagePreference; }

    public String getFavouriteCategoryId() { return favouriteCategoryId; }

    public void setFavouriteCategoryId(String favouriteCategoryId) { this.favouriteCategoryId = favouriteCategoryId; }

    public Integer getListOption() { return listOption; }

    public void setListOption(Integer listOption) { this.listOption = listOption; }

    public Integer getBannerOption() { return bannerOption; }

    public void setBannerOption(Integer bannerOption) { this.bannerOption = bannerOption; }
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

FILE: Signon.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "signon", schema = "{{schema}}")
public class Signon {

    @Id
    @Column(name = "username")
    private String username;

    @Column(name = "password")
    private String password;

    public String getUsername() { return username; }

    public void setUsername(String username) { this.username = username; }

    public String getPassword() { return password; }

    public void setPassword(String password) { this.password = password; }
}
```

FILE: GetAccountByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsername {

    private static final String JPQL = """
            SELECT a
            FROM Account a
            INNER JOIN Signon s ON s.username = a.username
            INNER JOIN Profile p ON p.userId = a.username
            INNER JOIN BannerData b ON b.favouriteCategoryId = p.favouriteCategoryId
            WHERE a.username = :username
            """;

    public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
        return em.createQuery(JPQL, Account.class)
                .setParameter("username", username);
    }
}
```

FILE: GetAccountByUsername.jpql | JpqlQuery
```
SELECT a
FROM Account a
INNER JOIN Signon s ON s.username = a.username
INNER JOIN Profile p ON p.userId = a.username
INNER JOIN BannerData b ON b.favouriteCategoryId = p.favouriteCategoryId
WHERE a.username = :username
```

FILE: GetAccountByUsernameAndPassword.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsernameAndPassword {

    private static final String JPQL = """
            SELECT a
            FROM Account a
            INNER JOIN Signon s ON s.username = a.username
            INNER JOIN Profile p ON p.userId = a.username
            INNER JOIN BannerData b ON b.favouriteCategoryId = p.favouriteCategoryId
            WHERE a.username = :username
              AND s.password = :password
            """;

    public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username, String password) {
        return em.createQuery(JPQL, Account.class)
                .setParameter("username", username)
                .setParameter("password", password);
    }
}
```

FILE: GetAccountByUsernameAndPassword.jpql | JpqlQuery
```
SELECT a
FROM Account a
INNER JOIN Signon s ON s.username = a.username
INNER JOIN Profile p ON p.userId = a.username
INNER JOIN BannerData b ON b.favouriteCategoryId = p.favouriteCategoryId
WHERE a.username = :username
  AND s.password = :password
```

FILE: GetCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategory {

    private static final String JPQL = """
            SELECT c
            FROM Category c
            WHERE c.categoryId = :categoryId
            """;

    public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
        return em.createQuery(JPQL, Category.class)
                .setParameter("categoryId", categoryId);
    }
}
```

FILE: GetCategory.jpql | JpqlQuery
```
SELECT c
FROM Category c
WHERE c.categoryId = :categoryId
```

FILE: GetCategoryList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategoryList {

    private static final String JPQL = """
            SELECT c
            FROM Category c
            """;

    public static TypedQuery<Category> getCategoryList(EntityManager em) {
        return em.createQuery(JPQL, Category.class);
    }
}
```

FILE: GetCategoryList.jpql | JpqlQuery
```
SELECT c
FROM Category c
```

FILE: GetItemListByProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItemListByProduct {

    private static final String JPQL = """
            SELECT i
            FROM Item i
            INNER JOIN i.product p
            WHERE p.productId = :productId
            """;

    public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
        return em.createQuery(JPQL, Item.class)
                .setParameter("productId", productId);
    }
}
```

FILE: GetItemListByProduct.jpql | JpqlQuery
```
SELECT i
FROM Item i
INNER JOIN i.product p
WHERE p.productId = :productId
```

FILE: GetItem.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItem {

    private static final String JPQL = """
            SELECT i
            FROM Item i
            INNER JOIN Inventory v ON v.itemId = i.itemId
            INNER JOIN i.product p
            WHERE i.itemId = :itemId
            """;

    public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
        return em.createQuery(JPQL, Item.class)
                .setParameter("itemId", itemId);
    }
}
```

FILE: GetItem.jpql | JpqlQuery
```
SELECT i
FROM Item i
INNER JOIN Inventory v ON v.itemId = i.itemId
INNER JOIN i.product p
WHERE i.itemId = :itemId
```

FILE: GetInventoryQuantity.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetInventoryQuantity {

    private static final String JPQL = """
            SELECT v.qty
            FROM Inventory v
            WHERE v.itemId = :itemId
            """;

    public static Query getInventoryQuantity(EntityManager em, String itemId) {
        return em.createQuery(JPQL)
                .setParameter("itemId", itemId);
    }
}
```

FILE: GetInventoryQuantity.jpql | JpqlQuery
```
SELECT v.qty
FROM Inventory v
WHERE v.itemId = :itemId
```

FILE: GetLineItemsByOrderId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetLineItemsByOrderId {

    private static final String JPQL = """
            SELECT l
            FROM LineItem l
            WHERE l.orderId = :orderId
            """;

    public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
        return em.createQuery(JPQL, LineItem.class)
                .setParameter("orderId", orderId);
    }
}
```

FILE: GetLineItemsByOrderId.jpql | JpqlQuery
```
SELECT l
FROM LineItem l
WHERE l.orderId = :orderId
```

FILE: GetOrder.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrder {

    private static final String JPQL = """
            SELECT o
            FROM Orders o
            INNER JOIN OrderStatus s ON s.orderId = o.orderId
            WHERE o.orderId = :orderId
            """;

    public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
        return em.createQuery(JPQL, Order.class)
                .setParameter("orderId", orderId);
    }
}
```

FILE: GetOrder.jpql | JpqlQuery
```
SELECT o
FROM Orders o
INNER JOIN OrderStatus s ON s.orderId = o.orderId
WHERE o.orderId = :orderId
```

FILE: GetOrdersByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrdersByUsername {

    private static final String JPQL = """
            SELECT o
            FROM Orders o
            INNER JOIN OrderStatus s ON s.orderId = o.orderId
            WHERE o.username = :username
            ORDER BY o.orderDate
            """;

    public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
        return em.createQuery(JPQL, Order.class)
                .setParameter("username", username);
    }
}
```

FILE: GetOrdersByUsername.jpql | JpqlQuery
```
SELECT o
FROM Orders o
INNER JOIN OrderStatus s ON s.orderId = o.orderId
WHERE o.username = :username
ORDER BY o.orderDate
```

FILE: GetProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProduct {

    private static final String JPQL = """
            SELECT p
            FROM Product p
            WHERE p.productId = :productId
            """;

    public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
        return em.createQuery(JPQL, Product.class)
                .setParameter("productId", productId);
    }
}
```

FILE: GetProduct.jpql | JpqlQuery
```
SELECT p
FROM Product p
WHERE p.productId = :productId
```

FILE: GetProductListByCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProductListByCategory {

    private static final String JPQL = """
            SELECT p
            FROM Product p
            WHERE p.categoryId = :categoryId
            """;

    public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
        return em.createQuery(JPQL, Product.class)
                .setParameter("categoryId", categoryId);
    }
}
```

FILE: GetProductListByCategory.jpql | JpqlQuery
```
SELECT p
FROM Product p
WHERE p.categoryId = :categoryId
```

FILE: SearchProductList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class SearchProductList {

    private static final String JPQL = """
            SELECT p
            FROM Product p
            WHERE LOWER(p.name) LIKE :keywords
            """;

    public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
        return em.createQuery(JPQL, Product.class)
                .setParameter("keywords", keywords);
    }
}
```

FILE: SearchProductList.jpql | JpqlQuery
```
SELECT p
FROM Product p
WHERE LOWER(p.name) LIKE :keywords
```

FILE: GetSequence.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetSequence {

    private static final String JPQL = """
            SELECT s
            FROM Sequence s
            WHERE s.name = :name
            """;

    public static TypedQuery<Sequence> getSequence(EntityManager em, Sequence sequence) {
        return em.createQuery(JPQL, Sequence.class)
                .setParameter("name", sequence.getName());
    }
}
```

FILE: GetSequence.jpql | JpqlQuery
```
SELECT s
FROM Sequence s
WHERE s.name = :name
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All queries are JPQL; none needs native SQL, so there are no SqlQuery files. Every table is written as {{schema}} in @Table, @SecondaryTable and the schema attribute, literally, for the later replacement.",
    "Entity classes are in package Shop; the Java classes keep the input names. The JPQL entity name of class Order is Orders (@Entity(name = \"Orders\")), because ORDER is a reserved word in JPQL; the table is orders.",
    "Each query file's Java class is named after its file (PascalCase, e.g. GetAccountByUsername) and holds the public static method named after the source method (e.g. getAccountByUsername). The JPQL text is kept in a private constant of the Java file and is identical to the .jpql file.",
    "Row sets follow the MyBatis joins: comma-separated and INNER JOIN tables become INNER JOIN with the same conditions in JPQL (entity joins with ON for unrelated tables, relationship joins for product). JPQL without DISTINCT yields one entity per joined row, as the SQL does, so getOrdersByUsername and getOrder return the same number of rows.",
    "Account fields from signon, profile are mapped through @SecondaryTable with primary-key joins, which EclipseLink reads as outer joins; the INNER JOINs in the JPQL keep the same rows as MyBatis. Account.password is mapped although the MyBatis select does not return it.",
    "Account.bannerName is @Transient: bannerdata is reached through profile.favcategory, which is not a primary-key join, so it cannot be mapped as a column of Account. The rows are the same, but bannerName is null in the returned entities.",
    "Account.listOption and bannerOption are boolean over the int columns mylistopt and banneropt through a nested AttributeConverter (0 is false, other values true, NULL is false). Profile keeps these as Integer.",
    "Order.status is @Transient: the status comes from orderstatus, which has one row per order line, so no single entity field can hold it per row. The orderstatus join is kept in the queries, so the rows are the same.",
    "Order.lineItems is a read-only one-to-many on lineitem.orderid (insertable and updatable false) and is not filled by the queries; LineItem.item is a read-only many-to-one on lineitem.itemid; LineItem.total is @Transient, derived in the input and not stored.",
    "Item.quantity is mapped through @SecondaryTable inventory (outer join), so the item list keeps items without an inventory row, as MyBatis does (its item-list query does not join inventory). GetItem adds INNER JOIN Inventory to keep the same rows as the original inner join.",
    "Item.product is a required many-to-one through productid, which gives the same product fields as the dotted aliases of the input. Item.supplierId stays an int over the nullable column supplier; the supplier table is not mapped, because no query uses it.",
    "LineItem and OrderStatus have composite keys: @IdClass with a nested public static key class holding the fields orderId and lineNumber.",
    "Order.orderDate (orders.orderdate) and OrderStatus.timestamp (orderstatus.timestamp) are LocalDateTime over SQL Server date columns, as in the input domain. This assumes EclipseLink converts the date values to LocalDateTime; this is not verified.",
    "The column named timestamp is written unbracketed in the mapping, as it is not a reserved word in T-SQL queries; the bracketed form is only needed in DDL. The entity Sequence maps the table sequence, and its query takes the Sequence object and binds its name property to :name, as the input's #{name} does.",
    "Projection query GetInventoryQuantity returns Query (em.createQuery(jpql) with the parameter set), because it returns the scalar qty value rather than an entity.",
    "Write statements and their mapper methods (updateAccount, insertAccount, updateProfile, insertProfile, updateSignon, insertSignon, updateInventoryQuantity, insertLineItem, insertOrder, insertOrderStatus, updateSequence) are not translated: the input XML already leaves them out and the task asks for the queries. Cart and CartItem are not in the input, so Order.initOrder, Order.addLineItem, LineItem's constructor with CartItem and the toString and formatting methods of the domain are not translated; they are not mapping.",
    "The Supplier table and its foreign keys are not mapped; no query uses them.",
    "Entity access is by annotated fields; the setters that trim keys (Category, Item, Product) keep the input behaviour, but the provider does not call them when loading.",
    "No persistence.xml, no configuration and no connection string are given. The caller must register the entity classes of package Shop and use a SQL Server platform in EclipseLink.",
    "No tool, search, file or context was used; the translation is written from the message alone."
  ]
}
```