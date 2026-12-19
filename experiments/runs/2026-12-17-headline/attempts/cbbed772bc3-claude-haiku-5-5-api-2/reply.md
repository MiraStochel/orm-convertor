FILE: Account.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToOne;
import jakarta.persistence.PostLoad;
import jakarta.persistence.PrimaryKeyJoinColumn;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

@Entity
@Table(name = "account", schema = "{{schema}}")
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

    @OneToOne(fetch = FetchType.EAGER)
    @PrimaryKeyJoinColumn(name = "userid", referencedColumnName = "username")
    private Signon signon;

    @OneToOne(fetch = FetchType.EAGER)
    @PrimaryKeyJoinColumn(name = "userid", referencedColumnName = "userid")
    private Profile profile;

    @Transient
    private String password;
    @Transient
    private String favouriteCategoryId;
    @Transient
    private String languagePreference;
    @Transient
    private boolean listOption;
    @Transient
    private boolean bannerOption;
    @Transient
    private String bannerName;

    @PostLoad
    void copyRelatedValues() {
        if (signon != null) {
            password = signon.getPassword();
        }
        if (profile != null) {
            languagePreference = profile.getLanguagePreference();
            favouriteCategoryId = profile.getFavouriteCategoryId();
            listOption = profile.isListOption();
            bannerOption = profile.isBannerOption();
            if (profile.getBanner() != null) {
                bannerName = profile.getBanner().getBannerName();
            }
        }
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
    public Signon getSignon() { return signon; }
    public void setSignon(Signon signon) { this.signon = signon; }
    public Profile getProfile() { return profile; }
    public void setProfile(Profile profile) { this.profile = profile; }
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

FILE: Profile.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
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

    @Convert(converter = IntBooleanConverter.class)
    @Column(name = "mylistopt")
    private boolean listOption;

    @Convert(converter = IntBooleanConverter.class)
    @Column(name = "banneropt")
    private boolean bannerOption;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "favcategory", referencedColumnName = "favcategory", insertable = false, updatable = false)
    private Bannerdata banner;

    public String getUserId() { return userId; }
    public void setUserId(String userId) { this.userId = userId; }
    public String getLanguagePreference() { return languagePreference; }
    public void setLanguagePreference(String languagePreference) { this.languagePreference = languagePreference; }
    public String getFavouriteCategoryId() { return favouriteCategoryId; }
    public void setFavouriteCategoryId(String favouriteCategoryId) { this.favouriteCategoryId = favouriteCategoryId; }
    public boolean isListOption() { return listOption; }
    public void setListOption(boolean listOption) { this.listOption = listOption; }
    public boolean isBannerOption() { return bannerOption; }
    public void setBannerOption(boolean bannerOption) { this.bannerOption = bannerOption; }
    public Bannerdata getBanner() { return banner; }
    public void setBanner(Bannerdata banner) { this.banner = banner; }
}
```

FILE: Bannerdata.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "bannerdata", schema = "{{schema}}")
public class Bannerdata {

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

FILE: IntBooleanConverter.java | JavaEntity
```java
package Shop;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Converter;

@Converter
public class IntBooleanConverter implements AttributeConverter<Boolean, Integer> {

    @Override
    public Integer convertToDatabaseColumn(Boolean value) {
        return Boolean.TRUE.equals(value) ? 1 : 0;
    }

    @Override
    public Boolean convertToEntityAttribute(Integer column) {
        return column != null && column != 0;
    }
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

    @Override
    public String toString() {
        return getCategoryId();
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

FILE: Item.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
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

    @ManyToOne(fetch = FetchType.EAGER, optional = false)
    @JoinColumn(name = "productid", referencedColumnName = "productid")
    private Product product;

    @Column(table = "inventory", name = "qty")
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
package Shop;

import java.math.BigDecimal;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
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
        if (item == null || item.getListPrice() == null) {
            total = null;
        } else {
            total = item.getListPrice().multiply(new BigDecimal(quantity));
        }
    }
}
```

FILE: OrderStatus.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "orderstatus", schema = "{{schema}}")
@IdClass(LineItemId.class)
public class OrderStatus {

    @Id
    @Column(name = "orderid")
    private int orderId;

    @Id
    @Column(name = "linenum")
    private int lineNumber;

    @Column(name = "status")
    private String status;

    public int getOrderId() { return orderId; }
    public void setOrderId(int orderId) { this.orderId = orderId; }
    public int getLineNumber() { return lineNumber; }
    public void setLineNumber(int lineNumber) { this.lineNumber = lineNumber; }
    public String getStatus() { return status; }
    public void setStatus(String status) { this.status = status; }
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToMany;
import jakarta.persistence.PostLoad;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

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

    @OneToMany(fetch = FetchType.EAGER)
    @JoinColumn(name = "orderid", referencedColumnName = "orderid", insertable = false, updatable = false)
    private List<OrderStatus> orderStatuses = new ArrayList<>();

    @Transient
    private String status;

    @Transient
    private List<LineItem> lineItems = new ArrayList<>();

    @PostLoad
    void copyStatus() {
        if (orderStatuses != null && !orderStatuses.isEmpty()) {
            status = orderStatuses.get(orderStatuses.size() - 1).getStatus();
        }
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
    public List<OrderStatus> getOrderStatuses() { return orderStatuses; }
    public void setOrderStatuses(List<OrderStatus> orderStatuses) { this.orderStatuses = orderStatuses; }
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

FILE: GetAccountByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsername {

    public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
        String jpql = "SELECT a FROM Account a, Signon s, Profile p, Bannerdata b WHERE s.username = a.username AND p.userId = a.username AND b.favouriteCategoryId = p.favouriteCategoryId AND a.username = :username";
        return em.createQuery(jpql, Account.class).setParameter("username", username);
    }
}
```

FILE: GetAccountByUsername.jpql | JpqlQuery
```text
SELECT a FROM Account a, Signon s, Profile p, Bannerdata b WHERE s.username = a.username AND p.userId = a.username AND b.favouriteCategoryId = p.favouriteCategoryId AND a.username = :username
```

FILE: GetAccountByUsernameAndPassword.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsernameAndPassword {

    public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username, String password) {
        String jpql = "SELECT a FROM Account a, Signon s, Profile p, Bannerdata b WHERE s.username = a.username AND p.userId = a.username AND b.favouriteCategoryId = p.favouriteCategoryId AND a.username = :username AND s.password = :password";
        return em.createQuery(jpql, Account.class)
                .setParameter("username", username)
                .setParameter("password", password);
    }
}
```

FILE: GetAccountByUsernameAndPassword.jpql | JpqlQuery
```text
SELECT a FROM Account a, Signon s, Profile p, Bannerdata b WHERE s.username = a.username AND p.userId = a.username AND b.favouriteCategoryId = p.favouriteCategoryId AND a.username = :username AND s.password = :password
```

FILE: GetCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategory {

    public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
        String jpql = "SELECT c FROM Category c WHERE c.categoryId = :categoryId";
        return em.createQuery(jpql, Category.class).setParameter("categoryId", categoryId);
    }
}
```

FILE: GetCategory.jpql | JpqlQuery
```text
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
```text
SELECT c FROM Category c
```

FILE: GetItemListByProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItemListByProduct {

    public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
        String jpql = "SELECT i FROM Item i JOIN i.product p WHERE p.productId = :productId";
        return em.createQuery(jpql, Item.class).setParameter("productId", productId);
    }
}
```

FILE: GetItemListByProduct.jpql | JpqlQuery
```text
SELECT i FROM Item i JOIN i.product p WHERE p.productId = :productId
```

FILE: GetItem.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItem {

    public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
        String jpql = "SELECT i FROM Item i JOIN i.product p, Inventory v WHERE v.itemId = i.itemId AND i.itemId = :itemId";
        return em.createQuery(jpql, Item.class).setParameter("itemId", itemId);
    }
}
```

FILE: GetItem.jpql | JpqlQuery
```text
SELECT i FROM Item i JOIN i.product p, Inventory v WHERE v.itemId = i.itemId AND i.itemId = :itemId
```

FILE: GetInventoryQuantity.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetInventoryQuantity {

    public static Query getInventoryQuantity(EntityManager em, String itemId) {
        String jpql = "SELECT v.qty FROM Inventory v WHERE v.itemId = :itemId";
        return em.createQuery(jpql).setParameter("itemId", itemId);
    }
}
```

FILE: GetInventoryQuantity.jpql | JpqlQuery
```text
SELECT v.qty FROM Inventory v WHERE v.itemId = :itemId
```

FILE: GetLineItemsByOrderId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetLineItemsByOrderId {

    public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
        String jpql = "SELECT l FROM LineItem l WHERE l.orderId = :orderId";
        return em.createQuery(jpql, LineItem.class).setParameter("orderId", orderId);
    }
}
```

FILE: GetLineItemsByOrderId.jpql | JpqlQuery
```text
SELECT l FROM LineItem l WHERE l.orderId = :orderId
```

FILE: GetOrder.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrder {

    public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
        String jpql = "SELECT o FROM Orders o, OrderStatus s WHERE s.orderId = o.orderId AND o.orderId = :orderId";
        return em.createQuery(jpql, Order.class).setParameter("orderId", orderId);
    }
}
```

FILE: GetOrder.jpql | JpqlQuery
```text
SELECT o FROM Orders o, OrderStatus s WHERE s.orderId = o.orderId AND o.orderId = :orderId
```

FILE: GetOrdersByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrdersByUsername {

    public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
        String jpql = "SELECT o FROM Orders o, OrderStatus s WHERE s.orderId = o.orderId AND o.username = :username ORDER BY o.orderDate";
        return em.createQuery(jpql, Order.class).setParameter("username", username);
    }
}
```

FILE: GetOrdersByUsername.jpql | JpqlQuery
```text
SELECT o FROM Orders o, OrderStatus s WHERE s.orderId = o.orderId AND o.username = :username ORDER BY o.orderDate
```

FILE: GetProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProduct {

    public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
        String jpql = "SELECT p FROM Product p WHERE p.productId = :productId";
        return em.createQuery(jpql, Product.class).setParameter("productId", productId);
    }
}
```

FILE: GetProduct.jpql | JpqlQuery
```text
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
        return em.createQuery(jpql, Product.class).setParameter("categoryId", categoryId);
    }
}
```

FILE: GetProductListByCategory.jpql | JpqlQuery
```text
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
        return em.createQuery(jpql, Product.class).setParameter("keywords", keywords);
    }
}
```

FILE: SearchProductList.jpql | JpqlQuery
```text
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
        return em.createQuery(jpql, Sequence.class).setParameter("name", sequence.getName());
    }
}
```

FILE: GetSequence.jpql | JpqlQuery
```text
SELECT s FROM Sequence s WHERE s.name = :name
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package is Shop, as the form states for entity and query files; the input's namespace org.mybatis.jpetstore.domain was not used.",
    "Every table is written as schema '{{schema}}' in the @Table or @SecondaryTable annotation; no native SQL is used, so no SqlQuery file exists.",
    "Entity field access is used (annotations on fields); getters and setters are written for every property.",
    "Account is keyed by username mapped to column userid. Signon and Profile are read through shared-primary-key OneToOne relations; the banner name is read through Profile.banner (ManyToOne to bannerdata on favcategory). Their values are copied into @Transient fields in @PostLoad, because bannerdata cannot be joined from account as a secondary table (it joins on profile.favcategory, not on a primary key).",
    "The comma-separated tables of the original Account selects are written in JPQL as entity joins in the WHERE clause; each of signon, profile and bannerdata has at most one row per account, so no rows are duplicated.",
    "Difference: the original getAccountByUsername does not select PASSWORD, so its password is null; the translation fills password from signon for both account queries. The same holds for the profile and banner values the original selects.",
    "Boolean properties listOption and bannerOption are mapped from int columns mylistopt and banneropt through IntBooleanConverter (1 or nonzero is true, null is false).",
    "Entity name of Order is 'Orders', because ORDER is a reserved word in JPQL; the Java class keeps the name Order.",
    "Item.quantity is read from inventory through a @SecondaryTable with the pk join on itemid. Difference: the original getItemListByProduct does not select QTY, so its quantity is 0; the translation loads it. Items without an inventory row would fail to load because the property is a primitive int.",
    "Item.supplierId is a primitive int over the nullable column supplier; a null supplier would fail to load. The same applies to the primitive int columns of the lineitem and orderstatus mappings only where the column is not null in the schema, which is the case there.",
    "Order.orderDate is java.time.LocalDateTime over a SQL Server date column, as the input type; the translation assumes EclipseLink converts the value. This is unverified.",
    "Order.status is taken from the orderstatus rows through the orderStatuses OneToMany (unidirectional, read-only on orderid) in @PostLoad, using the last row. The original status is per joined row; the JPQL join keeps one Order object per orderstatus row, so an order with several status rows appears several times with the same status value.",
    "Order.lineItems is @Transient, because no order query of the input loads line items; the line item query is separate.",
    "The orderstatus column timestamp is not mapped; no input query selects it, and avoiding it avoids the bracket quoting question.",
    "LineItemId is one IdClass shared by LineItem and OrderStatus, since both have the composite key (orderid, linenum).",
    "LineItem.item and LineItem.total are @Transient and keep their logic; the CartItem constructor, Order.initOrder and Order.addLineItem(CartItem) are dropped because Cart and CartItem are not in the input. Serializable, serialVersionUID and Javadoc are dropped.",
    "The mapper XML <cache/> elements are not translated; caching is a persistence-unit setting outside this answer.",
    "getInventoryQuantity is a projection (SELECT v.qty), so its method returns Query; the caller gets Integer values, where the original returned an int.",
    "getSequence keeps the source parameter 'sequence' and binds the JPQL parameter 'name' from sequence.getName(), since the source SQL reads sequence.name.",
    "The JPQL text is duplicated as a string constant in each Java query class, because the Java file cannot read the .jpql file.",
    "Query methods only build the query, set parameters and return it; they do not execute it.",
    "Category, Product and Item keep the trim calls of their setters from the input; EclipseLink uses field access, so it does not call them when loading.",
    "The entities need no hand-written constructor other than the no-argument one that the compiler generates, except Sequence, which keeps both constructors of the input.",
    "The converter is applied per attribute with @Convert, not auto-applied."
  ]
}
```