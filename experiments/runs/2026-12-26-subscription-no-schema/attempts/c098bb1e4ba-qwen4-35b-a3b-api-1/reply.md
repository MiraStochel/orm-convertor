FILE: Account.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

@Entity
@Table(name = "{{schema}}.ACCOUNT")
public class Account implements Serializable {

    @Id
    @Column(name = "username")
    private String username;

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
import java.io.Serializable;

@Entity
@Table(name = "{{schema}}.CATEGORY")
public class Category implements Serializable {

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
        return getCategoryId();
    }
}
```

FILE: Item.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.math.BigDecimal;

@Entity
@Table(name = "{{schema}}.ITEM")
public class Item implements Serializable {

    @Id
    @Column(name = "ITEMID")
    private String itemId;

    @Column(name = "LISTPRICE")
    private BigDecimal listPrice;

    @Column(name = "UNITCOST")
    private BigDecimal unitCost;

    @Column(name = "SUPPLIER")
    private int supplierId;

    @Column(name = "STATUS")
    private String status;

    @Column(name = "ATTR1")
    private String attribute1;

    @Column(name = "ATTR2")
    private String attribute2;

    @Column(name = "ATTR3")
    private String attribute3;

    @Column(name = "ATTR4")
    private String attribute4;

    @Column(name = "ATTR5")
    private String attribute5;

    @Column(name = "QTY")
    private int quantity;

    private Product product;

    public String getItemId() {
        return itemId;
    }

    public void setItemId(String itemId) {
        this.itemId = itemId;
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

    public int getSupplierId() {
        return supplierId;
    }

    public void setSupplierId(int supplierId) {
        this.supplierId = supplierId;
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

    @Override
    public String toString() {
        return "(" + getItemId() + "-" + (product == null ? null : product.getProductId()) + ")";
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
import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Optional;

@Entity
@Table(name = "{{schema}}.LINEITEM")
@IdClass(LineItem.LineItemId.class)
public class LineItem implements Serializable {

    @Id
    @Column(name = "ORDERID")
    private int orderId;

    @Id
    @Column(name = "LINENUM")
    private int lineNumber;

    @Column(name = "ITEMID")
    private String itemId;

    @Column(name = "QUANTITY")
    private int quantity;

    @Column(name = "UNITPRICE")
    private BigDecimal unitPrice;

    private Item item;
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

    public void setUnitPrice(BigDecimal unitprice) {
        this.unitPrice = unitprice;
    }

    public BigDecimal getTotal() {
        return total;
    }

    public Item getItem() {
        return item;
    }

    public void setItem(Item item) {
        this.item = item;
        calculateTotal();
    }

    public int getQuantity() {
        return quantity;
    }

    public void setQuantity(int quantity) {
        this.quantity = quantity;
        calculateTotal();
    }

    private void calculateTotal() {
        total = Optional.ofNullable(item).map(Item::getListPrice).map(v -> v.multiply(new BigDecimal(quantity)))
                .orElse(null);
    }

    public static class LineItemId implements Serializable {
        private int orderId;
        private int lineNumber;

        public LineItemId() {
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
        public boolean equals(Object obj) {
            if (this == obj) {
                return true;
            }
            if (!(obj instanceof LineItemId)) {
                return false;
            }
            LineItemId other = (LineItemId) obj;
            return orderId == other.orderId && lineNumber == other.lineNumber;
        }

        @Override
        public int hashCode() {
            int result = orderId;
            result = 31 * result + lineNumber;
            return result;
        }
    }
}
```

FILE: Order.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "{{schema}}.ORDERS")
public class Order implements Serializable {

    @Id
    @Column(name = "ORDERID")
    private int orderId;

    @Column(name = "USERID")
    private String username;

    @Column(name = "ORDERDATE")
    private LocalDateTime orderDate;

    @Column(name = "SHIPADDR1")
    private String shipAddress1;

    @Column(name = "SHIPADDR2")
    private String shipAddress2;

    @Column(name = "SHIPCITY")
    private String shipCity;

    @Column(name = "SHIPSTATE")
    private String shipState;

    @Column(name = "SHIPZIP")
    private String shipZip;

    @Column(name = "SHIPCOUNTRY")
    private String shipCountry;

    @Column(name = "BILLADDR1")
    private String billAddress1;

    @Column(name = "BILLADDR2")
    private String billAddress2;

    @Column(name = "BILLCITY")
    private String billCity;

    @Column(name = "BILLSTATE")
    private String billState;

    @Column(name = "BILLZIP")
    private String billZip;

    @Column(name = "BILLCOUNTRY")
    private String billCountry;

    @Column(name = "COURIER")
    private String courier;

    @Column(name = "TOTALPRICE")
    private BigDecimal totalPrice;

    @Column(name = "BILLTOFIRSTNAME")
    private String billToFirstName;

    @Column(name = "BILLTOLASTNAME")
    private String billToLastName;

    @Column(name = "SHIPTOFIRSTNAME")
    private String shipToFirstName;

    @Column(name = "SHIPTOLASTNAME")
    private String shipToLastName;

    @Column(name = "CREDITCARD")
    private String creditCard;

    @Column(name = "EXPRDATE")
    private String expiryDate;

    @Column(name = "CARDTYPE")
    private String cardType;

    @Column(name = "LOCALE")
    private String locale;

    @Column(name = "STATUS")
    private String status;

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

    public void setShipToFirstName(String shipFoFirstName) {
        this.shipToFirstName = shipFoFirstName;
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

@Entity
@Table(name = "{{schema}}.PRODUCT")
public class Product implements Serializable {

    @Id
    @Column(name = "PRODUCTID")
    private String productId;

    @Column(name = "NAME")
    private String name;

    @Column(name = "DESCN")
    private String description;

    @Column(name = "CATEGORY")
    private String categoryId;

    public String getProductId() {
        return productId;
    }

    public void setProductId(String productId) {
        this.productId = productId;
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

@Entity
@Table(name = "{{schema}}.SEQUENCE")
public class Sequence implements Serializable {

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

FILE: GetAccountByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsername {

    private static final String SQL = "SELECT S.USERNAME AS username, A.EMAIL AS email, A.FIRSTNAME AS firstName, A.LASTNAME AS lastName, A.STATUS AS status, A.ADDR1 AS address1, A.ADDR2 AS address2, A.CITY AS city, A.STATE AS state, A.ZIP AS zip, A.COUNTRY AS country, A.PHONE AS phone, P.LANGPREF AS languagePreference, P.FAVCATEGORY AS favouriteCategoryId, P.MYLISTOPT AS listOption, P.BANNEROPT AS bannerOption, B.BANNERNAME AS bannerName FROM {{schema}}.ACCOUNT A INNER JOIN {{schema}}.SIGNON S ON S.USERNAME = A.USERID INNER JOIN {{schema}}.PROFILE P ON P.USERID = A.USERID INNER JOIN {{schema}}.BANNERDATA B ON P.FAVCATEGORY = B.FAVCATEGORY WHERE A.USERID = :username";

    public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
        TypedQuery<Account> query = em.createNativeQuery(SQL, Account.class);
        query.setParameter("username", username);
        return query;
    }
}
```

FILE: getAccountByUsername.sql | SqlQuery
```sql
SELECT S.USERNAME AS username, A.EMAIL AS email, A.FIRSTNAME AS firstName, A.LASTNAME AS lastName, A.STATUS AS status, A.ADDR1 AS address1, A.ADDR2 AS address2, A.CITY AS city, A.STATE AS state, A.ZIP AS zip, A.COUNTRY AS country, A.PHONE AS phone, P.LANGPREF AS languagePreference, P.FAVCATEGORY AS favouriteCategoryId, P.MYLISTOPT AS listOption, P.BANNEROPT AS bannerOption, B.BANNERNAME AS bannerName
FROM {{schema}}.ACCOUNT A
INNER JOIN {{schema}}.SIGNON S ON S.USERNAME = A.USERID
INNER JOIN {{schema}}.PROFILE P ON P.USERID = A.USERID
INNER JOIN {{schema}}.BANNERDATA B ON P.FAVCATEGORY = B.FAVCATEGORY
WHERE A.USERID = :username
```

FILE: GetAccountByUsernameAndPassword.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsernameAndPassword {

    private static final String SQL = "SELECT S.USERNAME AS username, A.EMAIL AS email, A.FIRSTNAME AS firstName, A.LASTNAME AS lastName, A.STATUS AS status, A.ADDR1 AS address1, A.ADDR2 AS address2, A.CITY AS city, A.STATE AS state, A.ZIP AS zip, A.COUNTRY AS country, A.PHONE AS phone, P.LANGPREF AS languagePreference, P.FAVCATEGORY AS favouriteCategoryId, P.MYLISTOPT AS listOption, P.BANNEROPT AS bannerOption, B.BANNERNAME AS bannerName FROM {{schema}}.ACCOUNT A INNER JOIN {{schema}}.SIGNON S ON S.USERNAME = A.USERID INNER JOIN {{schema}}.PROFILE P ON P.USERID = A.USERID INNER JOIN {{schema}}.BANNERDATA B ON P.FAVCATEGORY = B.FAVCATEGORY WHERE A.USERID = :username AND S.PASSWORD = :password";

    public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username, String password) {
        TypedQuery<Account> query = em.createNativeQuery(SQL, Account.class);
        query.setParameter("username", username);
        query.setParameter("password", password);
        return query;
    }
}
```

FILE: getAccountByUsernameAndPassword.sql | SqlQuery
```sql
SELECT S.USERNAME AS username, A.EMAIL AS email, A.FIRSTNAME AS firstName, A.LASTNAME AS lastName, A.STATUS AS status, A.ADDR1 AS address1, A.ADDR2 AS address2, A.CITY AS city, A.STATE AS state, A.ZIP AS zip, A.COUNTRY AS country, A.PHONE AS phone, P.LANGPREF AS languagePreference, P.FAVCATEGORY AS favouriteCategoryId, P.MYLISTOPT AS listOption, P.BANNEROPT AS bannerOption, B.BANNERNAME AS bannerName
FROM {{schema}}.ACCOUNT A
INNER JOIN {{schema}}.SIGNON S ON S.USERNAME = A.USERID
INNER JOIN {{schema}}.PROFILE P ON P.USERID = A.USERID
INNER JOIN {{schema}}.BANNERDATA B ON P.FAVCATEGORY = B.FAVCATEGORY
WHERE A.USERID = :username
  AND S.PASSWORD = :password
```

FILE: GetCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategory {

    private static final String JPQL = "SELECT c FROM Category c WHERE c.categoryId = :categoryId";

    public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
        TypedQuery<Category> query = em.createQuery(JPQL, Category.class);
        query.setParameter("categoryId", categoryId);
        return query;
    }
}
```

FILE: getCategory.jpql | JpqlQuery
```sql
SELECT c FROM Category c WHERE c.categoryId = :categoryId
```

FILE: GetCategoryList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategoryList {

    private static final String JPQL = "SELECT c FROM Category c";

    public static TypedQuery<Category> getCategoryList(EntityManager em) {
        return em.createQuery(JPQL, Category.class);
    }
}
```

FILE: getCategoryList.jpql | JpqlQuery
```sql
SELECT c FROM Category c
```

FILE: GetItemListByProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItemListByProduct {

    private static final String SQL = "SELECT I.ITEMID, I.LISTPRICE, I.UNITCOST, I.SUPPLIER, I.STATUS, I.ATTR1, I.ATTR2, I.ATTR3, I.ATTR4, I.ATTR5 FROM {{schema}}.ITEM I INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID WHERE I.PRODUCTID = :productId";

    public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
        TypedQuery<Item> query = em.createNativeQuery(SQL, Item.class);
        query.setParameter("productId", productId);
        return query;
    }
}
```

FILE: getItemListByProduct.sql | SqlQuery
```sql
SELECT I.ITEMID, I.LISTPRICE, I.UNITCOST, I.SUPPLIER, I.STATUS, I.ATTR1, I.ATTR2, I.ATTR3, I.ATTR4, I.ATTR5
FROM {{schema}}.ITEM I
INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
WHERE I.PRODUCTID = :productId
```

FILE: GetItem.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItem {

    private static final String SQL = "SELECT I.ITEMID, I.LISTPRICE, I.UNITCOST, I.SUPPLIER, I.STATUS, I.ATTR1, I.ATTR2, I.ATTR3, I.ATTR4, I.ATTR5, V.QTY FROM {{schema}}.ITEM I INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID WHERE I.ITEMID = :itemId";

    public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
        TypedQuery<Item> query = em.createNativeQuery(SQL, Item.class);
        query.setParameter("itemId", itemId);
        return query;
    }
}
```

FILE: getItem.sql | SqlQuery
```sql
SELECT I.ITEMID, I.LISTPRICE, I.UNITCOST, I.SUPPLIER, I.STATUS, I.ATTR1, I.ATTR2, I.ATTR3, I.ATTR4, I.ATTR5, V.QTY
FROM {{schema}}.ITEM I
INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID
INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
WHERE I.ITEMID = :itemId
```

FILE: GetInventoryQuantity.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetInventoryQuantity {

    private static final String SQL = "SELECT QTY AS value FROM {{schema}}.INVENTORY WHERE ITEMID = :itemId";

    public static Query getInventoryQuantity(EntityManager em, String itemId) {
        Query query = em.createNativeQuery(SQL);
        query.setParameter("itemId", itemId);
        return query;
    }
}
```

FILE: getInventoryQuantity.sql | SqlQuery
```sql
SELECT QTY AS value
FROM {{schema}}.INVENTORY
WHERE ITEMID = :itemId
```

FILE: GetLineItemsByOrderId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetLineItemsByOrderId {

    private static final String JPQL = "SELECT l FROM LineItem l WHERE l.orderId = :orderId";

    public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
        TypedQuery<LineItem> query = em.createQuery(JPQL, LineItem.class);
        query.setParameter("orderId", orderId);
        return query;
    }
}
```

FILE: getLineItemsByOrderId.jpql | JpqlQuery
```sql
SELECT l FROM LineItem l WHERE l.orderId = :orderId
```

FILE: GetOrder.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrder {

    private static final String SQL = "SELECT O.BILLADDR1, O.BILLADDR2, O.BILLCITY, O.BILLCOUNTRY, O.BILLSTATE, O.BILLTOFIRSTNAME, O.BILLTOLASTNAME, O.BILLZIP, O.SHIPADDR1, O.SHIPADDR2, O.SHIPCITY, O.SHIPCOUNTRY, O.SHIPSTATE, O.SHIPTOFIRSTNAME, O.SHIPTOLASTNAME, O.SHIPZIP, O.CARDTYPE, O.COURIER, O.CREDITCARD, O.EXPRDATE, O.LOCALE, O.ORDERDATE, O.ORDERID, O.TOTALPRICE, O.USERID, O.STATUS FROM {{schema}}.ORDERS O INNER JOIN {{schema}}.ORDERSTATUS OS ON O.ORDERID = OS.ORDERID WHERE O.ORDERID = :orderId";

    public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
        TypedQuery<Order> query = em.createNativeQuery(SQL, Order.class);
        query.setParameter("orderId", orderId);
        return query;
    }
}
```

FILE: getOrder.sql | SqlQuery
```sql
SELECT O.BILLADDR1, O.BILLADDR2, O.BILLCITY, O.BILLCOUNTRY, O.BILLSTATE, O.BILLTOFIRSTNAME, O.BILLTOLASTNAME, O.BILLZIP, O.SHIPADDR1, O.SHIPADDR2, O.SHIPCITY, O.SHIPCOUNTRY, O.SHIPSTATE, O.SHIPTOFIRSTNAME, O.SHIPTOLASTNAME, O.SHIPZIP, O.CARDTYPE, O.COURIER, O.CREDITCARD, O.EXPRDATE, O.LOCALE, O.ORDERDATE, O.ORDERID, O.TOTALPRICE, O.USERID, O.STATUS
FROM {{schema}}.ORDERS O
INNER JOIN {{schema}}.ORDERSTATUS OS ON O.ORDERID = OS.ORDERID
WHERE O.ORDERID = :orderId
```

FILE: GetOrdersByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrdersByUsername {

    private static final String SQL = "SELECT O.BILLADDR1, O.BILLADDR2, O.BILLCITY, O.BILLCOUNTRY, O.BILLSTATE, O.BILLTOFIRSTNAME, O.BILLTOLASTNAME, O.BILLZIP, O.SHIPADDR1, O.SHIPADDR2, O.SHIPCITY, O.SHIPCOUNTRY, O.SHIPSTATE, O.SHIPTOFIRSTNAME, O.SHIPTOLASTNAME, O.SHIPZIP, O.CARDTYPE, O.COURIER, O.CREDITCARD, O.EXPRDATE, O.LOCALE, O.ORDERDATE, O.ORDERID, O.TOTALPRICE, O.USERID, O.STATUS FROM {{schema}}.ORDERS O INNER JOIN {{schema}}.ORDERSTATUS OS ON O.ORDERID = OS.ORDERID WHERE O.USERID = :username ORDER BY O.ORDERDATE";

    public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
        TypedQuery<Order> query = em.createNativeQuery(SQL, Order.class);
        query.setParameter("username", username);
        return query;
    }
}
```

FILE: getOrdersByUsername.sql | SqlQuery
```sql
SELECT O.BILLADDR1, O.BILLADDR2, O.BILLCITY, O.BILLCOUNTRY, O.BILLSTATE, O.BILLTOFIRSTNAME, O.BILLTOLASTNAME, O.BILLZIP, O.SHIPADDR1, O.SHIPADDR2, O.SHIPCITY, O.SHIPCOUNTRY, O.SHIPSTATE, O.SHIPTOFIRSTNAME, O.SHIPTOLASTNAME, O.SHIPZIP, O.CARDTYPE, O.COURIER, O.CREDITCARD, O.EXPRDATE, O.LOCALE, O.ORDERDATE, O.ORDERID, O.TOTALPRICE, O.USERID, O.STATUS
FROM {{schema}}.ORDERS O
INNER JOIN {{schema}}.ORDERSTATUS OS ON O.ORDERID = OS.ORDERID
WHERE O.USERID = :username
ORDER BY O.ORDERDATE
```

FILE: GetProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProduct {

    private static final String JPQL = "SELECT p FROM Product p WHERE p.productId = :productId";

    public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
        TypedQuery<Product> query = em.createQuery(JPQL, Product.class);
        query.setParameter("productId", productId);
        return query;
    }
}
```

FILE: getProduct.jpql | JpqlQuery
```sql
SELECT p FROM Product p WHERE p.productId = :productId
```

FILE: GetProductListByCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProductListByCategory {

    private static final String JPQL = "SELECT p FROM Product p WHERE p.categoryId = :categoryId";

    public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
        TypedQuery<Product> query = em.createQuery(JPQL, Product.class);
        query.setParameter("categoryId", categoryId);
        return query;
    }
}
```

FILE: getProductListByCategory.jpql | JpqlQuery
```sql
SELECT p FROM Product p WHERE p.categoryId = :categoryId
```

FILE: SearchProductList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class SearchProductList {

    private static final String JPQL = "SELECT p FROM Product p WHERE lower(p.name) LIKE :keywords";

    public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
        TypedQuery<Product> query = em.createQuery(JPQL, Product.class);
        query.setParameter("keywords", keywords);
        return query;
    }
}
```

FILE: searchProductList.jpql | JpqlQuery
```sql
SELECT p FROM Product p WHERE lower(p.name) LIKE :keywords
```

FILE: GetSequence.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetSequence {

    private static final String JPQL = "SELECT s FROM Sequence s WHERE s.name = :name";

    public static TypedQuery<Sequence> getSequence(EntityManager em, Sequence sequence) {
        TypedQuery<Sequence> query = em.createQuery(JPQL, Sequence.class);
        query.setParameter("name", sequence.getName());
        return query;
    }
}
```

FILE: getSequence.jpql | JpqlQuery
```sql
SELECT s FROM Sequence s WHERE s.name = :name
```

REPORT:

```json
{
  "model": "Grok (Grok 4.x), as a large language model",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Worked only from the prompt and prior knowledge; no web, repository, file, or external-context access was used.",
    "Single-table reads (Category, Product, LineItem, Sequence) are JPQL against entities mapped to their real tables. The multi-table reads (Account over ACCOUNT/SIGNON/PROFILE/BANNERDATA, Item over ITEM/INVENTORY/PRODUCT, Order over ORDERS/ORDERSTATUS) and the INVENTORY quantity projection are written as native SQL via em.createNativeQuery, reproducing the source joins and filters, and the entity result is hydrated by matching result-column labels to the entity @Column names (em.createNativeQuery(sql, Entity.class)).",
    "For the native-hydrated entities the @Column names were chosen to equal the native result labels: Account uses the source aliases (username, firstName, ...), while Order/Item use the real column names (ORDERID, BILLADDR1, ITEMID, ...). These entities are only read through the supplied native queries, never through JPQL, so the nominal @Table is never exercised against the database; the @Table values (ACCOUNT, ITEM, ORDERS) are kept only as metadata.",
    "Item.quantity is mapped to column QTY (an INVENTORY column) so getItem can hydrate it from the native query; no JPQL selects Item, so no SQL is generated that reads QTY from ITEM. getItemListByProduct does not select QTY, so quantity stays 0 there, which matches the source (it does not select QTY) and is not a compared field.",
    "Hibernate's default physical naming strategy is assumed not to rewrite explicit @Column names, so the native result labels match the mapped column names.",
    "PROFILE.MYLISTOPT/BANNEROPT are read as boolean: both MyBatis (BooleanTypeHandler) and Hibernate read them through JDBC getBoolean, so listOption/bannerOption are expected to agree between source and translation.",
    "The ORDERSTATUS inner join is retained for fidelity; it is assumed each ORDERS row has exactly one ORDERSTATUS row (as in jPetStore), so the join neither drops nor duplicates rows.",
    "Domain methods that reference Cart/CartItem (Order.initOrder, Order.addLineItem(CartItem), the LineItem(int, CartItem) constructor) were omitted because those types are not part of the input and the classes must compile standalone; all mapped fields and their accessors are retained. Order.lineItems, LineItem.item and LineItem.total are kept as unmapped (transient) fields because no query reads or populates them.",
    "The write operations in the mappers (insert*, update*) are not queries and have no query-method counterpart; they would be expressed via entity persist/merge in service code, so no files were produced for them. SequenceMapper.getSequence is a read and is translated as a JPQL query even though the caller does not run it.",
    "Query Java classes are named in PascalCase after the method (e.g. GetAccountByUsername); the companion text files use the method name as instructed (MethodName.jpql / MethodName.sql). The JPQL/SQL string embedded in each Java method is the authoritative text and matches the companion file.",
    "getInventoryQuantity is a single-column native projection; the caller is assumed to read the single 'value' (an Object[] wrapper for the one listed field is assumed, matching the source which returns the QTY value)."
  ]
}
```