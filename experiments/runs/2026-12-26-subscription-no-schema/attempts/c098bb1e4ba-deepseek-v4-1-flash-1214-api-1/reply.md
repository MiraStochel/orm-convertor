FILE: Account.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;

import org.hibernate.annotations.Subselect;

@Entity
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

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "CATEGORY", schema = "{{schema}}")
public class Category implements Serializable {

    private static final long serialVersionUID = 3992469837058393712L;

    @Id
    @Column(name = "CATID")
    private String categoryId;

    @Column(name = "NAME")
    private String name;

    @Column(name = "DESCN")
    private String description;

    public String getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(String categoryId) {
        this.categoryId = categoryId == null ? null : categoryId.trim();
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
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;

import org.hibernate.annotations.Subselect;

@Entity
@Subselect("""
    SELECT
        I.ITEMID AS itemId,
        I.LISTPRICE AS listPrice,
        I.UNITCOST AS unitCost,
        I.SUPPLIER AS supplierId,
        I.PRODUCTID AS productId,
        I.STATUS AS status,
        I.ATTR1 AS attribute1,
        I.ATTR2 AS attribute2,
        I.ATTR3 AS attribute3,
        I.ATTR4 AS attribute4,
        I.ATTR5 AS attribute5,
        V.QTY AS quantity
    FROM {{schema}}.ITEM I
    LEFT OUTER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID
    """)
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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "productId", referencedColumnName = "PRODUCTID")
    private Product product;

    @Column(name = "quantity")
    private int quantity;

    public String getItemId() {
        return itemId;
    }

    public void setItemId(String itemId) {
        this.itemId = itemId == null ? null : itemId.trim();
    }

    public int getQuantity() {
        return quantity;
    }

    public void setQuantity(int quantity) {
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

import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Objects;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

@Entity
@Table(name = "LINEITEM", schema = "{{schema}}")
@IdClass(LineItem.LineItemId.class)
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

    public BigDecimal getTotal() {
        return total;
    }

    public void setTotal(BigDecimal total) {
        this.total = total;
    }

    public Item getItem() {
        return item;
    }

    public void setItem(Item item) {
        this.item = item;
    }

    public int getQuantity() {
        return quantity;
    }

    public void setQuantity(int quantity) {
        this.quantity = quantity;
    }

    public static class LineItemId implements Serializable {

        private static final long serialVersionUID = 1L;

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
import jakarta.persistence.Transient;

import org.hibernate.annotations.Subselect;

@Entity(name = "ShopOrder")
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

    public List<LineItem> getLineItems() {
        return lineItems;
    }

    public void setLineItems(List<LineItem> lineItems) {
        this.lineItems = lineItems;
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
@Table(name = "PRODUCT", schema = "{{schema}}")
public class Product implements Serializable {

    private static final long serialVersionUID = -7492639752670189553L;

    @Id
    @Column(name = "PRODUCTID")
    private String productId;

    @Column(name = "CATEGORY")
    private String categoryId;

    @Column(name = "NAME")
    private String name;

    @Column(name = "DESCN")
    private String description;

    public String getProductId() {
        return productId;
    }

    public void setProductId(String productId) {
        this.productId = productId == null ? null : productId.trim();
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

FILE: Inventory.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "INVENTORY", schema = "{{schema}}")
public class Inventory implements Serializable {

    private static final long serialVersionUID = 1L;

    @Id
    @Column(name = "ITEMID")
    private String itemId;

    @Column(name = "QTY")
    private int quantity;

    public String getItemId() {
        return itemId;
    }

    public void setItemId(String itemId) {
        this.itemId = itemId;
    }

    public int getQuantity() {
        return quantity;
    }

    public void setQuantity(int quantity) {
        this.quantity = quantity;
    }
}
```

FILE: getAccountByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getAccountByUsername {

    public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
        TypedQuery<Account> query = em.createQuery(
                "SELECT a FROM Account a WHERE a.username = :username", Account.class);
        query.setParameter("username", username);
        return query;
    }
}
```

FILE: getAccountByUsername.jpql | JpqlQuery
```text
SELECT a FROM Account a WHERE a.username = :username
```

FILE: getAccountByUsernameAndPassword.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getAccountByUsernameAndPassword {

    public static TypedQuery<Account> getAccountByUsernameAndPassword(
            EntityManager em, String username, String password) {
        TypedQuery<Account> query = em.createQuery(
                "SELECT a FROM Account a WHERE a.username = :username AND a.password = :password",
                Account.class);
        query.setParameter("username", username);
        query.setParameter("password", password);
        return query;
    }
}
```

FILE: getAccountByUsernameAndPassword.jpql | JpqlQuery
```text
SELECT a FROM Account a WHERE a.username = :username AND a.password = :password
```

FILE: getCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getCategory {

    public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
        TypedQuery<Category> query = em.createQuery(
                "SELECT c FROM Category c WHERE c.categoryId = :categoryId", Category.class);
        query.setParameter("categoryId", categoryId);
        return query;
    }
}
```

FILE: getCategory.jpql | JpqlQuery
```text
SELECT c FROM Category c WHERE c.categoryId = :categoryId
```

FILE: getCategoryList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getCategoryList {

    public static TypedQuery<Category> getCategoryList(EntityManager em) {
        return em.createQuery("SELECT c FROM Category c", Category.class);
    }
}
```

FILE: getCategoryList.jpql | JpqlQuery
```text
SELECT c FROM Category c
```

FILE: getItemListByProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getItemListByProduct {

    public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
        TypedQuery<Item> query = em.createQuery(
                "SELECT i FROM Item i JOIN i.product p WHERE p.productId = :productId",
                Item.class);
        query.setParameter("productId", productId);
        return query;
    }
}
```

FILE: getItemListByProduct.jpql | JpqlQuery
```text
SELECT i FROM Item i JOIN i.product p WHERE p.productId = :productId
```

FILE: getItem.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getItem {

    public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
        TypedQuery<Item> query = em.createQuery(
                "SELECT i FROM Item i JOIN i.product p WHERE i.itemId = :itemId "
                        + "AND EXISTS (SELECT v FROM Inventory v WHERE v.itemId = i.itemId)",
                Item.class);
        query.setParameter("itemId", itemId);
        return query;
    }
}
```

FILE: getItem.jpql | JpqlQuery
```text
SELECT i FROM Item i JOIN i.product p WHERE i.itemId = :itemId AND EXISTS (SELECT v FROM Inventory v WHERE v.itemId = i.itemId)
```

FILE: getInventoryQuantity.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getInventoryQuantity {

    public static Query getInventoryQuantity(EntityManager em, String itemId) {
        Query query = em.createQuery(
                "SELECT v.quantity FROM Inventory v WHERE v.itemId = :itemId");
        query.setParameter("itemId", itemId);
        return query;
    }
}
```

FILE: getInventoryQuantity.jpql | JpqlQuery
```text
SELECT v.quantity FROM Inventory v WHERE v.itemId = :itemId
```

FILE: getLineItemsByOrderId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getLineItemsByOrderId {

    public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
        TypedQuery<LineItem> query = em.createQuery(
                "SELECT l FROM LineItem l WHERE l.orderId = :orderId", LineItem.class);
        query.setParameter("orderId", orderId);
        return query;
    }
}
```

FILE: getLineItemsByOrderId.jpql | JpqlQuery
```text
SELECT l FROM LineItem l WHERE l.orderId = :orderId
```

FILE: getOrder.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getOrder {

    public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
        TypedQuery<Order> query = em.createQuery(
                "SELECT o FROM ShopOrder o WHERE o.orderId = :orderId", Order.class);
        query.setParameter("orderId", orderId);
        return query;
    }
}
```

FILE: getOrder.jpql | JpqlQuery
```text
SELECT o FROM ShopOrder o WHERE o.orderId = :orderId
```

FILE: getOrdersByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getOrdersByUsername {

    public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
        TypedQuery<Order> query = em.createQuery(
                "SELECT o FROM ShopOrder o WHERE o.username = :username ORDER BY o.orderDate",
                Order.class);
        query.setParameter("username", username);
        return query;
    }
}
```

FILE: getOrdersByUsername.jpql | JpqlQuery
```text
SELECT o FROM ShopOrder o WHERE o.username = :username ORDER BY o.orderDate
```

FILE: getProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getProduct {

    public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
        TypedQuery<Product> query = em.createQuery(
                "SELECT p FROM Product p WHERE p.productId = :productId", Product.class);
        query.setParameter("productId", productId);
        return query;
    }
}
```

FILE: getProduct.jpql | JpqlQuery
```text
SELECT p FROM Product p WHERE p.productId = :productId
```

FILE: getProductListByCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getProductListByCategory {

    public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
        TypedQuery<Product> query = em.createQuery(
                "SELECT p FROM Product p WHERE p.categoryId = :categoryId", Product.class);
        query.setParameter("categoryId", categoryId);
        return query;
    }
}
```

FILE: getProductListByCategory.jpql | JpqlQuery
```text
SELECT p FROM Product p WHERE p.categoryId = :categoryId
```

FILE: searchProductList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class searchProductList {

    public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
        TypedQuery<Product> query = em.createQuery(
                "SELECT p FROM Product p WHERE lower(p.name) LIKE :keywords", Product.class);
        query.setParameter("keywords", keywords);
        return query;
    }
}
```

FILE: searchProductList.jpql | JpqlQuery
```text
SELECT p FROM Product p WHERE lower(p.name) LIKE :keywords
```

FILE: getSequence.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getSequence {

    public static TypedQuery<Sequence> getSequence(EntityManager em, String name) {
        TypedQuery<Sequence> query = em.createQuery(
                "SELECT s FROM Sequence s WHERE s.name = :name", Sequence.class);
        query.setParameter("name", name);
        return query;
    }
}
```

FILE: getSequence.jpql | JpqlQuery
```text
SELECT s FROM Sequence s WHERE s.name = :name
```

REPORT:
```json
{
  "model": "OpenAI GPT-5.2",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All translated classes are placed in package Shop as required.",
    "Hibernate's @Subselect is used for Account, Item and Order so that their multi-table result shapes and inner/left join semantics match the MyBatis SELECT statements while still allowing JPQL entity queries.",
    "The Order entity is given the explicit JPQL entity name ShopOrder to avoid using ORDER as an entity identifier; the Java class remains Order.",
    "Inventory is added as a helper entity so that getInventoryQuantity and the inventory existence test in getItem can be expressed in JPQL without native SQL.",
    "LineItem uses a nested composite-id class named LineItemId for its ORDERID and LINENUM primary key.",
    "The item, total and lineItems properties are transient because the source SELECT statements do not populate them.",
    "Only SELECT statements are represented as query files; the mapper insert and update methods have no corresponding query-file role. getSequence is included in addition to the queries listed for comparison because it is a SELECT statement in the input."
  ]
}
```