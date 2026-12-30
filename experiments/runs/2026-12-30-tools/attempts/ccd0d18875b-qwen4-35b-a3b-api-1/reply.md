FILE: Account.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToOne;
import jakarta.persistence.PrimaryKeyJoinColumn;
import jakarta.persistence.Table;

@Entity
@Table(name = "account", schema = "{{schema}}")
public class Account implements Serializable {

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

    @OneToOne
    @PrimaryKeyJoinColumn(name = "username")
    private Signon signon;

    @OneToOne
    @PrimaryKeyJoinColumn(name = "userid")
    private Profile profile;

    public String getUsername() { return username; }
    public void setUsername(String username) { this.username = username; }

    public String getPassword() { return signon == null ? null : signon.getPassword(); }
    public void setPassword(String password) { }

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

    public String getLanguagePreference() { return profile == null ? null : profile.getLangpref(); }
    public void setLanguagePreference(String languagePreference) { }
    public String getFavouriteCategoryId() {
        return profile == null || profile.getBannerData() == null ? null : profile.getBannerData().getFavcategory();
    }
    public void setFavouriteCategoryId(String favouriteCategoryId) { }
    public boolean isListOption() { return profile != null && profile.isMylistopt(); }
    public void setListOption(boolean listOption) { }
    public boolean isBannerOption() { return profile != null && profile.isBanneropt(); }
    public void setBannerOption(boolean bannerOption) { }
    public String getBannerName() {
        return profile == null || profile.getBannerData() == null ? null : profile.getBannerData().getBannerName();
    }
    public void setBannerName(String bannerName) { }

    public Signon getSignon() { return signon; }
    public void setSignon(Signon signon) { this.signon = signon; }
    public Profile getProfile() { return profile; }
    public void setProfile(Profile profile) { this.profile = profile; }
}
```
FILE: Signon.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "signon", schema = "{{schema}}")
public class Signon implements Serializable {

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

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "profile", schema = "{{schema}}")
public class Profile implements Serializable {

    @Id
    @Column(name = "userid")
    private String userid;

    @Column(name = "langpref")
    private String langpref;

    @Convert(converter = IntegerBooleanConverter.class)
    @Column(name = "mylistopt")
    private boolean mylistopt;

    @Convert(converter = IntegerBooleanConverter.class)
    @Column(name = "banneropt")
    private boolean banneropt;

    @OneToOne
    @JoinColumn(name = "favcategory", referencedColumnName = "favcategory", insertable = false, updatable = false)
    private BannerData bannerData;

    public String getUserid() { return userid; }
    public void setUserid(String userid) { this.userid = userid; }
    public String getLangpref() { return langpref; }
    public void setLangpref(String langpref) { this.langpref = langpref; }
    public boolean isMylistopt() { return mylistopt; }
    public void setMylistopt(boolean mylistopt) { this.mylistopt = mylistopt; }
    public boolean isBanneropt() { return banneropt; }
    public void setBanneropt(boolean banneropt) { this.banneropt = banneropt; }
    public BannerData getBannerData() { return bannerData; }
    public void setBannerData(BannerData bannerData) { this.bannerData = bannerData; }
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

@Entity
@Table(name = "bannerdata", schema = "{{schema}}")
public class BannerData implements Serializable {

    @Id
    @Column(name = "favcategory")
    private String favcategory;

    @Column(name = "bannername")
    private String bannername;

    public String getFavcategory() { return favcategory; }
    public void setFavcategory(String favcategory) { this.favcategory = favcategory; }
    public String getBannerName() { return bannername; }
    public void setBannerName(String bannername) { this.bannername = bannername; }
}
```
FILE: IntegerBooleanConverter.java | JavaEntity
```java
package Shop;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Converter;

@Converter
public class IntegerBooleanConverter implements AttributeConverter<Boolean, Integer> {

    @Override
    public Integer convertToDatabaseColumn(Boolean attribute) {
        return attribute == null ? null : (attribute ? 1 : 0);
    }

    @Override
    public Boolean convertToEntityAttribute(Integer dbData) {
        return dbData != null && dbData != 0;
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
@Table(name = "category", schema = "{{schema}}")
public class Category implements Serializable {

    @Id
    @Column(name = "catid")
    private String categoryId;

    @Column(name = "name")
    private String name;

    @Column(name = "descn")
    private String description;

    public String getCategoryId() { return categoryId; }
    public void setCategoryId(String categoryId) { this.categoryId = categoryId == null ? null : categoryId.trim(); }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }

    @Override
    public String toString() { return getCategoryId(); }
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
    public void setProductId(String productId) { this.productId = productId == null ? null : productId.trim(); }
    public String getCategoryId() { return categoryId; }
    public void setCategoryId(String categoryId) { this.categoryId = categoryId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }

    @Override
    public String toString() { return getName(); }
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
        pkJoinColumns = @PrimaryKeyJoinColumn(name = "itemid"))
public class Item implements Serializable {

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

    @Column(table = "inventory", name = "qty")
    private int quantity;

    @ManyToOne
    @JoinColumn(name = "productid", referencedColumnName = "productid", insertable = false, updatable = false)
    private Product product;

    public String getItemId() { return itemId; }
    public void setItemId(String itemId) { this.itemId = itemId == null ? null : itemId.trim(); }
    public BigDecimal getListPrice() { return listPrice; }
    public void setListPrice(BigDecimal listPrice) { this.listPrice = listPrice; }
    public BigDecimal getUnitCost() { return unitCost; }
    public void setUnitCost(BigDecimal unitCost) { this.unitCost = unitCost; }
    public int getSupplierId() { return supplierId; }
    public void setSupplierId(int supplierId) { this.supplierId = supplierId; }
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
    public int getQuantity() { return quantity; }
    public void setQuantity(int quantity) { this.quantity = quantity; }
    public Product getProduct() { return product; }
    public void setProduct(Product product) { this.product = product; }

    @Override
    public String toString() {
        return "(" + getItemId() + "-" + (product == null ? null : product.getProductId()) + ")";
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
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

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

    private int orderId;
    private int lineNumber;

    public LineItemId() {
    }

    public int getOrderId() { return orderId; }
    public void setOrderId(int orderId) { this.orderId = orderId; }
    public int getLineNumber() { return lineNumber; }
    public void setLineNumber(int lineNumber) { this.lineNumber = lineNumber; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof LineItemId)) return false;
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
        pkJoinColumns = @PrimaryKeyJoinColumn(name = "orderid"))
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

    @Column(table = "orderstatus", name = "status")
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
        TypedQuery<Account> q = em.createQuery(
                "select a from Account a join fetch a.signon s join fetch a.profile p join fetch p.bannerData b "
                        + "where a.username = :username",
                Account.class);
        q.setParameter("username", username);
        return q;
    }
}
```
FILE: GetAccountByUsername.jpql | JpqlQuery
```
select a from Account a join fetch a.signon s join fetch a.profile p join fetch p.bannerData b where a.username = :username
```
FILE: GetAccountByUsernameAndPassword.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsernameAndPassword {

    public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username, String password) {
        TypedQuery<Account> q = em.createQuery(
                "select a from Account a join fetch a.signon s join fetch a.profile p join fetch p.bannerData b "
                        + "where a.username = :username and s.password = :password",
                Account.class);
        q.setParameter("username", username);
        q.setParameter("password", password);
        return q;
    }
}
```
FILE: GetAccountByUsernameAndPassword.jpql | JpqlQuery
```
select a from Account a join fetch a.signon s join fetch a.profile p join fetch p.bannerData b where a.username = :username and s.password = :password
```
FILE: GetCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategory {

    public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
        TypedQuery<Category> q = em.createQuery(
                "select c from Category c where c.categoryId = :categoryId", Category.class);
        q.setParameter("categoryId", categoryId);
        return q;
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
        TypedQuery<Category> q = em.createQuery("select c from Category c", Category.class);
        return q;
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
        TypedQuery<Item> q = em.createQuery(
                "select i from Item i where i.product.productId = :productId", Item.class);
        q.setParameter("productId", productId);
        return q;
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
        TypedQuery<Item> q = em.createQuery("select i from Item i where i.itemId = :itemId", Item.class);
        q.setParameter("itemId", itemId);
        return q;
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
        String sql = "select QTY as value from {{schema}}.INVENTORY where ITEMID = ?1";
        Query q = em.createNativeQuery(sql);
        q.setParameter(1, itemId);
        return q;
    }
}
```
FILE: GetInventoryQuantity.sql | SqlQuery
```sql
select QTY as value from {{schema}}.INVENTORY where ITEMID = ?1
```
FILE: GetLineItemsByOrderId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetLineItemsByOrderId {

    public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
        TypedQuery<LineItem> q = em.createQuery(
                "select l from LineItem l where l.orderId = :orderId", LineItem.class);
        q.setParameter("orderId", orderId);
        return q;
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
        TypedQuery<Order> q = em.createQuery("select o from Order o where o.orderId = :orderId", Order.class);
        q.setParameter("orderId", orderId);
        return q;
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
        TypedQuery<Order> q = em.createQuery(
                "select o from Order o where o.username = :username order by o.orderDate", Order.class);
        q.setParameter("username", username);
        return q;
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
        TypedQuery<Product> q = em.createQuery(
                "select p from Product p where p.productId = :productId", Product.class);
        q.setParameter("productId", productId);
        return q;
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
        TypedQuery<Product> q = em.createQuery(
                "select p from Product p where p.categoryId = :categoryId", Product.class);
        q.setParameter("categoryId", categoryId);
        return q;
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
        TypedQuery<Product> q = em.createQuery(
                "select p from Product p where lower(p.name) like :keywords", Product.class);
        q.setParameter("keywords", keywords);
        return q;
    }
}
```
FILE: SearchProductList.jpql | JpqlQuery
```
select p from Product p where lower(p.name) like :keywords
```
REPORT:
```json
{
  "model": "Claude",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The caller's 13 listed queries are the only ones translated into query files; the input's insert/update methods and SequenceMapper.getSequence have no counterpart in the caller's list, so no query file was produced for them (Sequence is still translated as an entity).",
    "Account spans account, signon, profile and bannerdata. Because a basic attribute cannot follow an association, the columns owned by the other tables (password, languagePreference, favouriteCategoryId, listOption, bannerOption, bannerName) are exposed as derived getters backed by the fetched Signon/Profile/BannerData associations; the real account columns remain mapped fields. The caller reads rows 'by its properties', so the getters are what is read. Setters for the derived properties are no-ops.",
    "Inner-join semantics of the source account queries are reproduced with join fetch (inner) to signon, profile and bannerData, so rows missing any of those are excluded exactly as in the source.",
    "Order.status comes from orderstatus via @SecondaryTable joined on orderid (pkJoinColumns), reproducing the source's INNER JOIN ORDERS.ORDERID = ORDERSTATUS.ORDERID; if orderstatus has several rows per order the result can contain repeated Order rows, mirroring the source.",
    "Item.quantity comes from inventory via @SecondaryTable joined on itemid. The source getItem inner-joins inventory, which this reproduces; getItemListByProduct in the source does NOT join inventory, so this translation assumes every item returned by getItemListByProduct has an inventory row (true for the JPetStore seed data). If an item lacked an inventory row this query would omit it.",
    "Item.product is mapped as a read-only @ManyToOne on item.productid; the caller never reads it for the item queries.",
    "Order.orderDate is java.time.LocalDateTime mapped to the SQL Server date column orderdate, matching the source which also maps ORDERDATE to LocalDateTime (time at midnight).",
    "listOption/bannerOption (and profile.mylistopt/banneropt) are boolean properties backed by int columns through an AttributeConverter (non-zero means true).",
    "getInventoryQuantity is a single-column projection, so it is written as a native query returning Object[] rows (each row's first element is the value), which is what the caller expects for projections.",
    "All table references carry the {{schema}} schema via the schema attribute of @Table or inside native SQL text.",
    "Supporting entities Signon, Profile, BannerData, LineItemId and the converter IntegerBooleanConverter were added because the input's joined-table result types cannot be mapped otherwise; they keep the input's property names on the translated classes."
  ]
}
```