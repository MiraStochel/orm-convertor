FILE: Account.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;

@Entity
@Immutable
@Subselect("""
        SELECT SIGNON.USERNAME AS username,
               SIGNON.PASSWORD AS password,
               ACCOUNT.EMAIL AS email,
               ACCOUNT.FIRSTNAME AS firstname,
               ACCOUNT.LASTNAME AS lastname,
               ACCOUNT.STATUS AS status,
               ACCOUNT.ADDR1 AS address1,
               ACCOUNT.ADDR2 AS address2,
               ACCOUNT.CITY AS city,
               ACCOUNT.STATE AS state,
               ACCOUNT.ZIP AS zip,
               ACCOUNT.COUNTRY AS country,
               ACCOUNT.PHONE AS phone,
               PROFILE.LANGPREF AS languagepreference,
               PROFILE.FAVCATEGORY AS favouritecategoryid,
               COALESCE(PROFILE.MYLISTOPT, 0) AS listoption,
               COALESCE(PROFILE.BANNEROPT, 0) AS banneroption,
               BANNERDATA.BANNERNAME AS bannername
        FROM {{schema}}.ACCOUNT
        INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
        INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
        INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
        """)
public class Account {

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

    @Column(name = "favouritecategoryid")
    private String favouriteCategoryId;

    @Column(name = "languagepreference")
    private String languagePreference;

    @Column(name = "listoption")
    private boolean listOption;

    @Column(name = "banneroption")
    private boolean bannerOption;

    @Column(name = "bannername")
    private String bannerName;

    public String getUsername() {
        return username;
    }

    public void setUsername(String username) {
        this.username = username;
    }

    public String getPassword() {
        return password;
    }

    public void setPassword(String password) {
        this.password = password;
    }

    public String getEmail() {
        return email;
    }

    public void setEmail(String email) {
        this.email = email;
    }

    public String getFirstName() {
        return firstName;
    }

    public void setFirstName(String firstName) {
        this.firstName = firstName;
    }

    public String getLastName() {
        return lastName;
    }

    public void setLastName(String lastName) {
        this.lastName = lastName;
    }

    public String getStatus() {
        return status;
    }

    public void setStatus(String status) {
        this.status = status;
    }

    public String getAddress1() {
        return address1;
    }

    public void setAddress1(String address1) {
        this.address1 = address1;
    }

    public String getAddress2() {
        return address2;
    }

    public void setAddress2(String address2) {
        this.address2 = address2;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String city) {
        this.city = city;
    }

    public String getState() {
        return state;
    }

    public void setState(String state) {
        this.state = state;
    }

    public String getZip() {
        return zip;
    }

    public void setZip(String zip) {
        this.zip = zip;
    }

    public String getCountry() {
        return country;
    }

    public void setCountry(String country) {
        this.country = country;
    }

    public String getPhone() {
        return phone;
    }

    public void setPhone(String phone) {
        this.phone = phone;
    }

    public String getFavouriteCategoryId() {
        return favouriteCategoryId;
    }

    public void setFavouriteCategoryId(String favouriteCategoryId) {
        this.favouriteCategoryId = favouriteCategoryId;
    }

    public String getLanguagePreference() {
        return languagePreference;
    }

    public void setLanguagePreference(String languagePreference) {
        this.languagePreference = languagePreference;
    }

    public boolean isListOption() {
        return listOption;
    }

    public void setListOption(boolean listOption) {
        this.listOption = listOption;
    }

    public boolean isBannerOption() {
        return bannerOption;
    }

    public void setBannerOption(boolean bannerOption) {
        this.bannerOption = bannerOption;
    }

    public String getBannerName() {
        return bannerName;
    }

    public void setBannerName(String bannerName) {
        this.bannerName = bannerName;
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

    public String getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(String categoryId) {
        this.categoryId = categoryId.trim();
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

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

    public String getItemId() {
        return itemId;
    }

    public void setItemId(String itemId) {
        this.itemId = itemId;
    }

    public int getQty() {
        return qty;
    }

    public void setQty(int qty) {
        this.qty = qty;
    }
}
```

FILE: Item.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import java.math.BigDecimal;
import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;

@Entity
@Immutable
@Subselect("""
        SELECT I.ITEMID AS itemid,
               I.PRODUCTID AS productid,
               I.LISTPRICE AS listprice,
               I.UNITCOST AS unitcost,
               COALESCE(I.SUPPLIER, 0) AS supplier,
               I.STATUS AS status,
               I.ATTR1 AS attr1,
               I.ATTR2 AS attr2,
               I.ATTR3 AS attr3,
               I.ATTR4 AS attr4,
               I.ATTR5 AS attr5,
               V.QTY AS qty
        FROM {{schema}}.ITEM I
        LEFT OUTER JOIN {{schema}}.INVENTORY V ON V.ITEMID = I.ITEMID
        """)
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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "productid", referencedColumnName = "productid", insertable = false, updatable = false)
    private Product product;

    @Column(name = "qty")
    private Integer quantity;

    public String getItemId() {
        return itemId;
    }

    public void setItemId(String itemId) {
        this.itemId = itemId.trim();
    }

    public Integer getQuantity() {
        return quantity;
    }

    public void setQuantity(Integer quantity) {
        this.quantity = quantity;
    }

    public Product getProduct() {
        return product;
    }

    public void setProduct(Product product) {
        this.product = product;
    }

    public int getSupplierId() {
        return supplierId;
    }

    public void setSupplierId(int supplierId) {
        this.supplierId = supplierId;
    }

    public BigDecimal getListPrice() {
        return listPrice;
    }

    public void setListPrice(BigDecimal listPrice) {
        this.listPrice = listPrice;
    }

    public BigDecimal getUnitCost() {
        return unitCost;
    }

    public void setUnitCost(BigDecimal unitCost) {
        this.unitCost = unitCost;
    }

    public String getStatus() {
        return status;
    }

    public void setStatus(String status) {
        this.status = status;
    }

    public String getAttribute1() {
        return attribute1;
    }

    public void setAttribute1(String attribute1) {
        this.attribute1 = attribute1;
    }

    public String getAttribute2() {
        return attribute2;
    }

    public void setAttribute2(String attribute2) {
        this.attribute2 = attribute2;
    }

    public String getAttribute3() {
        return attribute3;
    }

    public void setAttribute3(String attribute3) {
        this.attribute3 = attribute3;
    }

    public String getAttribute4() {
        return attribute4;
    }

    public void setAttribute4(String attribute4) {
        this.attribute4 = attribute4;
    }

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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.math.BigDecimal;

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

    public int getOrderId() {
        return orderId;
    }

    public void setOrderId(int orderId) {
        this.orderId = orderId;
    }

    public int getLineNumber() {
        return lineNumber;
    }

    public void setLineNumber(int lineNumber) {
        this.lineNumber = lineNumber;
    }

    public String getItemId() {
        return itemId;
    }

    public void setItemId(String itemId) {
        this.itemId = itemId;
    }

    public BigDecimal getUnitPrice() {
        return unitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        this.unitPrice = unitPrice;
    }

    public int getQuantity() {
        return quantity;
    }

    public void setQuantity(int quantity) {
        this.quantity = quantity;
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

    public int getOrderId() {
        return orderId;
    }

    public void setOrderId(int orderId) {
        this.orderId = orderId;
    }

    public int getLineNumber() {
        return lineNumber;
    }

    public void setLineNumber(int lineNumber) {
        this.lineNumber = lineNumber;
    }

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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Transient;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;

@Entity(name = "OrderEntity")
@Immutable
@Subselect("""
        SELECT ORDERS.ORDERID AS orderid,
               ORDERS.USERID AS username,
               ORDERS.ORDERDATE AS orderdate,
               ORDERS.SHIPADDR1 AS shipaddr1,
               ORDERS.SHIPADDR2 AS shipaddr2,
               ORDERS.SHIPCITY AS shipcity,
               ORDERS.SHIPSTATE AS shipstate,
               ORDERS.SHIPZIP AS shipzip,
               ORDERS.SHIPCOUNTRY AS shipcountry,
               ORDERS.BILLADDR1 AS billaddr1,
               ORDERS.BILLADDR2 AS billaddr2,
               ORDERS.BILLCITY AS billcity,
               ORDERS.BILLSTATE AS billstate,
               ORDERS.BILLZIP AS billzip,
               ORDERS.BILLCOUNTRY AS billcountry,
               ORDERS.COURIER AS courier,
               ORDERS.TOTALPRICE AS totalprice,
               ORDERS.BILLTOFIRSTNAME AS billtofirstname,
               ORDERS.BILLTOLASTNAME AS billtolastname,
               ORDERS.SHIPTOFIRSTNAME AS shiptofirstname,
               ORDERS.SHIPTOLASTNAME AS shiptolastname,
               ORDERS.CREDITCARD AS creditcard,
               ORDERS.EXPRDATE AS exprdate,
               ORDERS.CARDTYPE AS cardtype,
               ORDERS.LOCALE AS locale,
               ORDERSTATUS.STATUS AS status
        FROM {{schema}}.ORDERS
        INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
        """)
public class Order {

    @Id
    @Column(name = "orderid")
    private int orderId;

    @Column(name = "username")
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

    @Column(name = "status")
    private String status;

    @Transient
    private List<LineItem> lineItems = new ArrayList<>();

    public int getOrderId() {
        return orderId;
    }

    public void setOrderId(int orderId) {
        this.orderId = orderId;
    }

    public String getUsername() {
        return username;
    }

    public void setUsername(String username) {
        this.username = username;
    }

    public LocalDateTime getOrderDate() {
        return orderDate;
    }

    public void setOrderDate(LocalDateTime orderDate) {
        this.orderDate = orderDate;
    }

    public String getShipAddress1() {
        return shipAddress1;
    }

    public void setShipAddress1(String shipAddress1) {
        this.shipAddress1 = shipAddress1;
    }

    public String getShipAddress2() {
        return shipAddress2;
    }

    public void setShipAddress2(String shipAddress2) {
        this.shipAddress2 = shipAddress2;
    }

    public String getShipCity() {
        return shipCity;
    }

    public void setShipCity(String shipCity) {
        this.shipCity = shipCity;
    }

    public String getShipState() {
        return shipState;
    }

    public void setShipState(String shipState) {
        this.shipState = shipState;
    }

    public String getShipZip() {
        return shipZip;
    }

    public void setShipZip(String shipZip) {
        this.shipZip = shipZip;
    }

    public String getShipCountry() {
        return shipCountry;
    }

    public void setShipCountry(String shipCountry) {
        this.shipCountry = shipCountry;
    }

    public String getBillAddress1() {
        return billAddress1;
    }

    public void setBillAddress1(String billAddress1) {
        this.billAddress1 = billAddress1;
    }

    public String getBillAddress2() {
        return billAddress2;
    }

    public void setBillAddress2(String billAddress2) {
        this.billAddress2 = billAddress2;
    }

    public String getBillCity() {
        return billCity;
    }

    public void setBillCity(String billCity) {
        this.billCity = billCity;
    }

    public String getBillState() {
        return billState;
    }

    public void setBillState(String billState) {
        this.billState = billState;
    }

    public String getBillZip() {
        return billZip;
    }

    public void setBillZip(String billZip) {
        this.billZip = billZip;
    }

    public String getBillCountry() {
        return billCountry;
    }

    public void setBillCountry(String billCountry) {
        this.billCountry = billCountry;
    }

    public String getCourier() {
        return courier;
    }

    public void setCourier(String courier) {
        this.courier = courier;
    }

    public BigDecimal getTotalPrice() {
        return totalPrice;
    }

    public void setTotalPrice(BigDecimal totalPrice) {
        this.totalPrice = totalPrice;
    }

    public String getBillToFirstName() {
        return billToFirstName;
    }

    public void setBillToFirstName(String billToFirstName) {
        this.billToFirstName = billToFirstName;
    }

    public String getBillToLastName() {
        return billToLastName;
    }

    public void setBillToLastName(String billToLastName) {
        this.billToLastName = billToLastName;
    }

    public String getShipToFirstName() {
        return shipToFirstName;
    }

    public void setShipToFirstName(String shipToFirstName) {
        this.shipToFirstName = shipToFirstName;
    }

    public String getShipToLastName() {
        return shipToLastName;
    }

    public void setShipToLastName(String shipToLastName) {
        this.shipToLastName = shipToLastName;
    }

    public String getCreditCard() {
        return creditCard;
    }

    public void setCreditCard(String creditCard) {
        this.creditCard = creditCard;
    }

    public String getExpiryDate() {
        return expiryDate;
    }

    public void setExpiryDate(String expiryDate) {
        this.expiryDate = expiryDate;
    }

    public String getCardType() {
        return cardType;
    }

    public void setCardType(String cardType) {
        this.cardType = cardType;
    }

    public String getLocale() {
        return locale;
    }

    public void setLocale(String locale) {
        this.locale = locale;
    }

    public String getStatus() {
        return status;
    }

    public void setStatus(String status) {
        this.status = status;
    }

    public void setLineItems(List<LineItem> lineItems) {
        this.lineItems = lineItems;
    }

    public List<LineItem> getLineItems() {
        return lineItems;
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

    public String getProductId() {
        return productId;
    }

    public void setProductId(String productId) {
        this.productId = productId.trim();
    }

    public String getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(String categoryId) {
        this.categoryId = categoryId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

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

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public int getNextId() {
        return nextId;
    }

    public void setNextId(int nextId) {
        this.nextId = nextId;
    }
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

    public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username,
            String password) {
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
        String jpql = "select i from Item i where i.itemId = :itemId and i.quantity is not null";
        return em.createQuery(jpql, Item.class)
                .setParameter("itemId", itemId);
    }
}
```

FILE: GetItem.jpql | JpqlQuery
```
select i from Item i where i.itemId = :itemId and i.quantity is not null
```

FILE: GetInventoryQuantity.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetInventoryQuantity {

    public static Query getInventoryQuantity(EntityManager em, String itemId) {
        String jpql = "select v.qty from Inventory v where v.itemId = :itemId";
        return em.createQuery(jpql)
                .setParameter("itemId", itemId);
    }
}
```

FILE: GetInventoryQuantity.jpql | JpqlQuery
```
select v.qty from Inventory v where v.itemId = :itemId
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

    public static TypedQuery<Sequence> getSequence(EntityManager em, Sequence sequence) {
        String jpql = "select s from Sequence s where s.name = :name";
        return em.createQuery(jpql, Sequence.class)
                .setParameter("name", sequence.getName());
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
  "model": "Claude, made by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is Shop for every class, as the example in the task states, although the input namespaces are org.mybatis.jpetstore.domain and org.mybatis.jpetstore.mapper.",
    "Translated: the 13 queries listed in the task, plus SequenceMapper.getSequence (a select not in the call list). Not translated: the write methods insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, insertLineItem, insertOrder, insertOrderStatus, updateInventoryQuantity and updateSequence, because they are not queries and the task defines the scope as queries.",
    "Account, Item and Order are mapped with Hibernate @Subselect and @Immutable, not @Table, because their queries join several tables and must return whole entities carrying the joined columns. The SQL text inside @Subselect carries {{schema}}. Field-level mappings use jakarta.persistence annotations. The other entities use @Table with schema {{schema}}.",
    "Account's subselect reproduces the original inner joins of ACCOUNT, SIGNON, PROFILE and BANNERDATA. The password property is mapped from SIGNON.PASSWORD although the field list does not read it. Both account queries are filtered in JPQL on username (and password for the second).",
    "PROFILE.MYLISTOPT and PROFILE.BANNEROPT are wrapped in COALESCE(..., 0), so a NULL becomes false, as MyBatis does for a primitive boolean. They are read into boolean fields.",
    "Item's subselect uses LEFT OUTER JOIN to INVENTORY. Item.quantity is therefore Integer (input: int) and is null for an item with no inventory row. getItem filters with quantity is not null to keep the original inner join on INVENTORY. getItemListByProduct returns items regardless of inventory, as the original does.",
    "Item.supplierId is COALESCE(SUPPLIER, 0), which matches MyBatis leaving a primitive int at 0 when the column is NULL. Item.product is a read-only lazy ManyToOne on productid. The original inner join to PRODUCT is guaranteed by the foreign key fk_item_1, so it is not repeated.",
    "Order is mapped as entity name OrderEntity in JPQL, because ORDER is an HQL keyword. The Java class keeps the name Order. The subselect keeps the inner join to ORDERSTATUS.",
    "ORDERSTATUS has a composite key, so an order with several status rows gives several rows in the original. Hibernate returns one instance per order id within a session, so those rows carry the status of the first row loaded. This differs from the original if an order has several status rows with different values.",
    "Order.orderDate is a LocalDateTime over a DATE column. The value is read at midnight, assuming the driver converts DATE to LocalDateTime.",
    "Order.lineItems is @Transient and is not loaded. The business methods initOrder, addLineItem and getFormattedOrderDate, and toString, are omitted. initOrder needs Cart and CartItem, which are not in the input. LineItem's item and total properties and its constructors are omitted, for the same reason.",
    "LineItem uses @IdClass(LineItemId.class) over orderid and linenum. LineItemId is a separate JavaEntity file.",
    "getInventoryQuantity returns a Query whose rows are the bare Integer of qty, not Object[]. Hibernate returns the value itself for a single select item, and dynamic instantiation offers no Object[] form for one item. This is a deviation from the task's stated row shape.",
    "Inventory is a new entity over the inventory table, needed for getInventoryQuantity. Its property is qty.",
    "The entity name Account stays as in the input. Category, Product, Sequence and LineItem are mapped to their tables with @Table(schema = \"{{schema}}\"). Product.categoryId is a plain column without a relation.",
    "Setters keep the input's trim() logic. Hibernate uses field access, because the annotations sit on fields, so the setters are not called while loading.",
    "Primitive int columns that are not nullable (orderid, linenum, qty, quantity, nextid) are assumed to hold no NULLs.",
    "getOrdersByUsername is ordered by orderDate, as in the original. The order of rows with equal dates is unspecified in both.",
    "searchProductList passes keywords as the caller supplies them, including any % wildcards, with lower(p.name) like :keywords, as in the input. The CI collation makes lower() redundant but harmless.",
    "The Subselect entities are read-only and no writes are performed, so no @Synchronize is declared.",
    "No native SQL is used, so no SqlQuery file is produced. The JPQL in each .jpql file is the same string as in the Java method.",
    "Table names are written as in the DDL. SQL Server identifiers are case-insensitive under the stated collation. Hibernate quoting is off, as the task specifies, and no column or table name is a reserved word in T-SQL."
  ]
}
```