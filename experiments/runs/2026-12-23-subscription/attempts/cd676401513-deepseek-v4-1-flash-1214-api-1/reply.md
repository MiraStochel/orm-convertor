FILE: Account.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import java.io.Serializable;
import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;

@Entity
@Immutable
@Subselect("""
    select
      s.USERNAME as username,
      s.PASSWORD as password,
      a.EMAIL as email,
      a.FIRSTNAME as firstName,
      a.LASTNAME as lastName,
      a.STATUS as status,
      a.ADDR1 as address1,
      a.ADDR2 as address2,
      a.CITY as city,
      a.STATE as state,
      a.ZIP as zip,
      a.COUNTRY as country,
      a.PHONE as phone,
      p.LANGPREF as languagePreference,
      p.FAVCATEGORY as favouriteCategoryId,
      coalesce(p.MYLISTOPT, 0) as listOption,
      coalesce(p.BANNEROPT, 0) as bannerOption,
      b.BANNERNAME as bannerName
    from {{schema}}.ACCOUNT a
    inner join {{schema}}.SIGNON s on s.USERNAME = a.USERID
    inner join {{schema}}.PROFILE p on p.USERID = a.USERID
    inner join {{schema}}.BANNERDATA b on p.FAVCATEGORY = b.FAVCATEGORY
    """)
public class Account implements Serializable {

    private static final long serialVersionUID = 8751282105532159742L;

    private String username;
    private String password;
    private String email;
    private String firstName;
    private String lastName;
    private String status;
    private String address1;
    private String address2;
    private String city;
    private String state;
    private String zip;
    private String country;
    private String phone;
    private String favouriteCategoryId;
    private String languagePreference;
    private boolean listOption;
    private boolean bannerOption;
    private String bannerName;

    @Id
    @Column(name = "username")
    public String getUsername() {
        return username;
    }

    public void setUsername(String username) {
        this.username = username;
    }

    @Column(name = "password")
    public String getPassword() {
        return password;
    }

    public void setPassword(String password) {
        this.password = password;
    }

    @Column(name = "email")
    public String getEmail() {
        return email;
    }

    public void setEmail(String email) {
        this.email = email;
    }

    @Column(name = "firstName")
    public String getFirstName() {
        return firstName;
    }

    public void setFirstName(String firstName) {
        this.firstName = firstName;
    }

    @Column(name = "lastName")
    public String getLastName() {
        return lastName;
    }

    public void setLastName(String lastName) {
        this.lastName = lastName;
    }

    @Column(name = "status")
    public String getStatus() {
        return status;
    }

    public void setStatus(String status) {
        this.status = status;
    }

    @Column(name = "address1")
    public String getAddress1() {
        return address1;
    }

    public void setAddress1(String address1) {
        this.address1 = address1;
    }

    @Column(name = "address2")
    public String getAddress2() {
        return address2;
    }

    public void setAddress2(String address2) {
        this.address2 = address2;
    }

    @Column(name = "city")
    public String getCity() {
        return city;
    }

    public void setCity(String city) {
        this.city = city;
    }

    @Column(name = "state")
    public String getState() {
        return state;
    }

    public void setState(String state) {
        this.state = state;
    }

    @Column(name = "zip")
    public String getZip() {
        return zip;
    }

    public void setZip(String zip) {
        this.zip = zip;
    }

    @Column(name = "country")
    public String getCountry() {
        return country;
    }

    public void setCountry(String country) {
        this.country = country;
    }

    @Column(name = "phone")
    public String getPhone() {
        return phone;
    }

    public void setPhone(String phone) {
        this.phone = phone;
    }

    @Column(name = "favouriteCategoryId")
    public String getFavouriteCategoryId() {
        return favouriteCategoryId;
    }

    public void setFavouriteCategoryId(String favouriteCategoryId) {
        this.favouriteCategoryId = favouriteCategoryId;
    }

    @Column(name = "languagePreference")
    public String getLanguagePreference() {
        return languagePreference;
    }

    public void setLanguagePreference(String languagePreference) {
        this.languagePreference = languagePreference;
    }

    @Column(name = "listOption")
    public boolean isListOption() {
        return listOption;
    }

    public void setListOption(boolean listOption) {
        this.listOption = listOption;
    }

    @Column(name = "bannerOption")
    public boolean isBannerOption() {
        return bannerOption;
    }

    public void setBannerOption(boolean bannerOption) {
        this.bannerOption = bannerOption;
    }

    @Column(name = "bannerName")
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
@Table(name = "category", schema = "{{schema}}")
public class Category implements Serializable {

    private static final long serialVersionUID = 3992469837058393712L;

    private String categoryId;
    private String name;
    private String description;

    @Id
    @Column(name = "catid")
    public String getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(String categoryId) {
        this.categoryId = categoryId.trim();
    }

    @Column(name = "name")
    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    @Column(name = "descn")
    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }
}
```

FILE: Item.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Transient;
import java.io.Serializable;
import java.math.BigDecimal;
import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;

@Entity
@Immutable
@Subselect("""
    select
      i.ITEMID as itemId,
      i.LISTPRICE as listPrice,
      i.UNITCOST as unitCost,
      coalesce(i.SUPPLIER, 0) as supplierId,
      i.STATUS as status,
      i.ATTR1 as attribute1,
      i.ATTR2 as attribute2,
      i.ATTR3 as attribute3,
      i.ATTR4 as attribute4,
      i.ATTR5 as attribute5,
      coalesce(v.QTY, 0) as quantity,
      i.PRODUCTID as productId,
      v.ITEMID as inventoryItemId
    from {{schema}}.ITEM i
    left join {{schema}}.INVENTORY v on v.ITEMID = i.ITEMID
    """)
public class Item implements Serializable {

    private static final long serialVersionUID = -2159121673445254631L;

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
    private String productId;
    private String inventoryItemId;

    @Id
    @Column(name = "itemId")
    public String getItemId() {
        return itemId;
    }

    public void setItemId(String itemId) {
        this.itemId = itemId.trim();
    }

    @Column(name = "listPrice")
    public BigDecimal getListPrice() {
        return listPrice;
    }

    public void setListPrice(BigDecimal listPrice) {
        this.listPrice = listPrice;
    }

    @Column(name = "unitCost")
    public BigDecimal getUnitCost() {
        return unitCost;
    }

    public void setUnitCost(BigDecimal unitCost) {
        this.unitCost = unitCost;
    }

    @Column(name = "supplierId")
    public int getSupplierId() {
        return supplierId;
    }

    public void setSupplierId(int supplierId) {
        this.supplierId = supplierId;
    }

    @Column(name = "status")
    public String getStatus() {
        return status;
    }

    public void setStatus(String status) {
        this.status = status;
    }

    @Column(name = "attribute1")
    public String getAttribute1() {
        return attribute1;
    }

    public void setAttribute1(String attribute1) {
        this.attribute1 = attribute1;
    }

    @Column(name = "attribute2")
    public String getAttribute2() {
        return attribute2;
    }

    public void setAttribute2(String attribute2) {
        this.attribute2 = attribute2;
    }

    @Column(name = "attribute3")
    public String getAttribute3() {
        return attribute3;
    }

    public void setAttribute3(String attribute3) {
        this.attribute3 = attribute3;
    }

    @Column(name = "attribute4")
    public String getAttribute4() {
        return attribute4;
    }

    public void setAttribute4(String attribute4) {
        this.attribute4 = attribute4;
    }

    @Column(name = "attribute5")
    public String getAttribute5() {
        return attribute5;
    }

    public void setAttribute5(String attribute5) {
        this.attribute5 = attribute5;
    }

    @Transient
    public Product getProduct() {
        return product;
    }

    public void setProduct(Product product) {
        this.product = product;
    }

    @Column(name = "quantity")
    public int getQuantity() {
        return quantity;
    }

    public void setQuantity(int quantity) {
        this.quantity = quantity;
    }

    @Column(name = "productId")
    public String getProductId() {
        return productId;
    }

    public void setProductId(String productId) {
        this.productId = productId;
    }

    @Column(name = "inventoryItemId")
    public String getInventoryItemId() {
        return inventoryItemId;
    }

    public void setInventoryItemId(String inventoryItemId) {
        this.inventoryItemId = inventoryItemId;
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
import jakarta.persistence.Transient;
import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Objects;

@Entity
@Table(name = "lineitem", schema = "{{schema}}")
@IdClass(LineItem.LineItemKey.class)
public class LineItem implements Serializable {

    private static final long serialVersionUID = 6804536240033522156L;

    private int orderId;
    private int lineNumber;
    private int quantity;
    private String itemId;
    private BigDecimal unitPrice;
    private Item item;
    private BigDecimal total;

    @Id
    @Column(name = "orderid")
    public int getOrderId() {
        return orderId;
    }

    public void setOrderId(int orderId) {
        this.orderId = orderId;
    }

    @Id
    @Column(name = "linenum")
    public int getLineNumber() {
        return lineNumber;
    }

    public void setLineNumber(int lineNumber) {
        this.lineNumber = lineNumber;
    }

    @Column(name = "itemid")
    public String getItemId() {
        return itemId;
    }

    public void setItemId(String itemId) {
        this.itemId = itemId;
    }

    @Column(name = "quantity")
    public int getQuantity() {
        return quantity;
    }

    public void setQuantity(int quantity) {
        this.quantity = quantity;
    }

    @Column(name = "unitprice")
    public BigDecimal getUnitPrice() {
        return unitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        this.unitPrice = unitPrice;
    }

    @Transient
    public Item getItem() {
        return item;
    }

    public void setItem(Item item) {
        this.item = item;
    }

    @Transient
    public BigDecimal getTotal() {
        return total;
    }

    public static class LineItemKey implements Serializable {

        private static final long serialVersionUID = 1L;

        private int orderId;
        private int lineNumber;

        public LineItemKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof LineItemKey other
                && orderId == other.orderId
                && lineNumber == other.lineNumber;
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Transient;
import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.Objects;
import org.hibernate.annotations.Immutable;
import org.hibernate.annotations.Subselect;

@Entity(name = "ShopOrder")
@Immutable
@Subselect("""
    select
      o.BILLADDR1 as billAddress1,
      o.BILLADDR2 as billAddress2,
      o.BILLCITY as billCity,
      o.BILLCOUNTRY as billCountry,
      o.BILLSTATE as billState,
      o.BILLTOFIRSTNAME as billToFirstName,
      o.BILLTOLASTNAME as billToLastName,
      o.BILLZIP as billZip,
      o.SHIPADDR1 as shipAddress1,
      o.SHIPADDR2 as shipAddress2,
      o.SHIPCITY as shipCity,
      o.SHIPCOUNTRY as shipCountry,
      o.SHIPSTATE as shipState,
      o.SHIPTOFIRSTNAME as shipToFirstName,
      o.SHIPTOLASTNAME as shipToLastName,
      o.SHIPZIP as shipZip,
      o.CARDTYPE as cardType,
      o.COURIER as courier,
      o.CREDITCARD as creditCard,
      o.EXPRDATE as expiryDate,
      o.LOCALE as locale,
      o.ORDERDATE as orderDate,
      o.ORDERID as orderId,
      o.TOTALPRICE as totalPrice,
      o.USERID as username,
      os.STATUS as status,
      os.LINENUM as lineNumber
    from {{schema}}.ORDERS o
    inner join {{schema}}.ORDERSTATUS os on o.ORDERID = os.ORDERID
    """)
@IdClass(Order.OrderKey.class)
public class Order implements Serializable {

    private static final long serialVersionUID = 6321792448424424931L;

    private int orderId;
    private String username;
    private LocalDateTime orderDate;
    private String shipAddress1;
    private String shipAddress2;
    private String shipCity;
    private String shipState;
    private String shipZip;
    private String shipCountry;
    private String billAddress1;
    private String billAddress2;
    private String billCity;
    private String billState;
    private String billZip;
    private String billCountry;
    private String courier;
    private BigDecimal totalPrice;
    private String billToFirstName;
    private String billToLastName;
    private String shipToFirstName;
    private String shipToLastName;
    private String creditCard;
    private String expiryDate;
    private String cardType;
    private String locale;
    private String status;
    private List<LineItem> lineItems = new ArrayList<>();
    private int lineNumber;

    @Id
    @Column(name = "orderId")
    public int getOrderId() {
        return orderId;
    }

    public void setOrderId(int orderId) {
        this.orderId = orderId;
    }

    @Id
    @Column(name = "lineNumber")
    public int getLineNumber() {
        return lineNumber;
    }

    public void setLineNumber(int lineNumber) {
        this.lineNumber = lineNumber;
    }

    @Column(name = "username")
    public String getUsername() {
        return username;
    }

    public void setUsername(String username) {
        this.username = username;
    }

    @Column(name = "orderDate")
    public LocalDateTime getOrderDate() {
        return orderDate;
    }

    public void setOrderDate(LocalDateTime orderDate) {
        this.orderDate = orderDate;
    }

    @Column(name = "shipAddress1")
    public String getShipAddress1() {
        return shipAddress1;
    }

    public void setShipAddress1(String shipAddress1) {
        this.shipAddress1 = shipAddress1;
    }

    @Column(name = "shipAddress2")
    public String getShipAddress2() {
        return shipAddress2;
    }

    public void setShipAddress2(String shipAddress2) {
        this.shipAddress2 = shipAddress2;
    }

    @Column(name = "shipCity")
    public String getShipCity() {
        return shipCity;
    }

    public void setShipCity(String shipCity) {
        this.shipCity = shipCity;
    }

    @Column(name = "shipState")
    public String getShipState() {
        return shipState;
    }

    public void setShipState(String shipState) {
        this.shipState = shipState;
    }

    @Column(name = "shipZip")
    public String getShipZip() {
        return shipZip;
    }

    public void setShipZip(String shipZip) {
        this.shipZip = shipZip;
    }

    @Column(name = "shipCountry")
    public String getShipCountry() {
        return shipCountry;
    }

    public void setShipCountry(String shipCountry) {
        this.shipCountry = shipCountry;
    }

    @Column(name = "billAddress1")
    public String getBillAddress1() {
        return billAddress1;
    }

    public void setBillAddress1(String billAddress1) {
        this.billAddress1 = billAddress1;
    }

    @Column(name = "billAddress2")
    public String getBillAddress2() {
        return billAddress2;
    }

    public void setBillAddress2(String billAddress2) {
        this.billAddress2 = billAddress2;
    }

    @Column(name = "billCity")
    public String getBillCity() {
        return billCity;
    }

    public void setBillCity(String billCity) {
        this.billCity = billCity;
    }

    @Column(name = "billState")
    public String getBillState() {
        return billState;
    }

    public void setBillState(String billState) {
        this.billState = billState;
    }

    @Column(name = "billZip")
    public String getBillZip() {
        return billZip;
    }

    public void setBillZip(String billZip) {
        this.billZip = billZip;
    }

    @Column(name = "billCountry")
    public String getBillCountry() {
        return billCountry;
    }

    public void setBillCountry(String billCountry) {
        this.billCountry = billCountry;
    }

    @Column(name = "courier")
    public String getCourier() {
        return courier;
    }

    public void setCourier(String courier) {
        this.courier = courier;
    }

    @Column(name = "totalPrice")
    public BigDecimal getTotalPrice() {
        return totalPrice;
    }

    public void setTotalPrice(BigDecimal totalPrice) {
        this.totalPrice = totalPrice;
    }

    @Column(name = "billToFirstName")
    public String getBillToFirstName() {
        return billToFirstName;
    }

    public void setBillToFirstName(String billToFirstName) {
        this.billToFirstName = billToFirstName;
    }

    @Column(name = "billToLastName")
    public String getBillToLastName() {
        return billToLastName;
    }

    public void setBillToLastName(String billToLastName) {
        this.billToLastName = billToLastName;
    }

    @Column(name = "shipToFirstName")
    public String getShipToFirstName() {
        return shipToFirstName;
    }

    public void setShipToFirstName(String shipToFirstName) {
        this.shipToFirstName = shipToFirstName;
    }

    @Column(name = "shipToLastName")
    public String getShipToLastName() {
        return shipToLastName;
    }

    public void setShipToLastName(String shipToLastName) {
        this.shipToLastName = shipToLastName;
    }

    @Column(name = "creditCard")
    public String getCreditCard() {
        return creditCard;
    }

    public void setCreditCard(String creditCard) {
        this.creditCard = creditCard;
    }

    @Column(name = "expiryDate")
    public String getExpiryDate() {
        return expiryDate;
    }

    public void setExpiryDate(String expiryDate) {
        this.expiryDate = expiryDate;
    }

    @Column(name = "cardType")
    public String getCardType() {
        return cardType;
    }

    public void setCardType(String cardType) {
        this.cardType = cardType;
    }

    @Column(name = "locale")
    public String getLocale() {
        return locale;
    }

    public void setLocale(String locale) {
        this.locale = locale;
    }

    @Column(name = "status")
    public String getStatus() {
        return status;
    }

    public void setStatus(String status) {
        this.status = status;
    }

    @Transient
    public List<LineItem> getLineItems() {
        return lineItems;
    }

    public void setLineItems(List<LineItem> lineItems) {
        this.lineItems = lineItems;
    }

    public static class OrderKey implements Serializable {

        private static final long serialVersionUID = 1L;

        private int orderId;
        private int lineNumber;

        public OrderKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof OrderKey other
                && orderId == other.orderId
                && lineNumber == other.lineNumber;
        }

        @Override
        public int hashCode() {
            return Objects.hash(orderId, lineNumber);
        }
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
import java.io.Serializable;

@Entity
@Table(name = "product", schema = "{{schema}}")
public class Product implements Serializable {

    private static final long serialVersionUID = -7492639752670189553L;

    private String productId;
    private String categoryId;
    private String name;
    private String description;

    @Id
    @Column(name = "productid")
    public String getProductId() {
        return productId;
    }

    public void setProductId(String productId) {
        this.productId = productId.trim();
    }

    @Column(name = "category")
    public String getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(String categoryId) {
        this.categoryId = categoryId;
    }

    @Column(name = "name")
    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    @Column(name = "descn")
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
import java.io.Serializable;

@Entity
@Table(name = "sequence", schema = "{{schema}}")
public class Sequence implements Serializable {

    private static final long serialVersionUID = 8278780133180137281L;

    private String name;
    private int nextId;

    public Sequence() {
    }

    public Sequence(String name, int nextId) {
        this.name = name;
        this.nextId = nextId;
    }

    @Id
    @Column(name = "name")
    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    @Column(name = "nextid")
    public int getNextId() {
        return nextId;
    }

    public void setNextId(int nextId) {
        this.nextId = nextId;
    }
}
```

FILE: GetAccountByUsernameQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAccountByUsernameQuery {

    public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
        return em.createQuery(
                "select a from Account a where a.username = :username",
                Account.class)
            .setParameter("username", username);
    }
}
```

FILE: GetAccountByUsername.jpql | JpqlQuery
```jpql
select a from Account a where a.username = :username
```

FILE: GetAccountByUsernameAndPasswordQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAccountByUsernameAndPasswordQuery {

    public static TypedQuery<Account> getAccountByUsernameAndPassword(
            EntityManager em, String username, String password) {
        return em.createQuery(
                "select a from Account a where a.username = :username and a.password = :password",
                Account.class)
            .setParameter("username", username)
            .setParameter("password", password);
    }
}
```

FILE: GetAccountByUsernameAndPassword.jpql | JpqlQuery
```jpql
select a from Account a where a.username = :username and a.password = :password
```

FILE: GetCategoryQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetCategoryQuery {

    public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
        return em.createQuery(
                "select c from Category c where c.categoryId = :categoryId",
                Category.class)
            .setParameter("categoryId", categoryId);
    }
}
```

FILE: GetCategory.jpql | JpqlQuery
```jpql
select c from Category c where c.categoryId = :categoryId
```

FILE: GetCategoryListQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetCategoryListQuery {

    public static TypedQuery<Category> getCategoryList(EntityManager em) {
        return em.createQuery("select c from Category c", Category.class);
    }
}
```

FILE: GetCategoryList.jpql | JpqlQuery
```jpql
select c from Category c
```

FILE: GetItemListByProductQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetItemListByProductQuery {

    public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
        return em.createQuery(
                "select i from Item i where i.productId = :productId",
                Item.class)
            .setParameter("productId", productId);
    }
}
```

FILE: GetItemListByProduct.jpql | JpqlQuery
```jpql
select i from Item i where i.productId = :productId
```

FILE: GetItemQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetItemQuery {

    public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
        return em.createQuery(
                "select i from Item i where i.itemId = :itemId and i.inventoryItemId is not null",
                Item.class)
            .setParameter("itemId", itemId);
    }
}
```

FILE: GetItem.jpql | JpqlQuery
```jpql
select i from Item i where i.itemId = :itemId and i.inventoryItemId is not null
```

FILE: GetInventoryQuantityQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetInventoryQuantityQuery {

    public static Query getInventoryQuantity(EntityManager em, String itemId) {
        return em.createNativeQuery(
                "SELECT QTY AS value FROM {{schema}}.INVENTORY WHERE ITEMID = :itemId")
            .setParameter("itemId", itemId);
    }
}
```

FILE: GetInventoryQuantity.sql | SqlQuery
```sql
SELECT QTY AS value FROM {{schema}}.INVENTORY WHERE ITEMID = :itemId
```

FILE: GetLineItemsByOrderIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetLineItemsByOrderIdQuery {

    public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
        return em.createQuery(
                "select l from LineItem l where l.orderId = :orderId",
                LineItem.class)
            .setParameter("orderId", orderId);
    }
}
```

FILE: GetLineItemsByOrderId.jpql | JpqlQuery
```jpql
select l from LineItem l where l.orderId = :orderId
```

FILE: GetOrderQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetOrderQuery {

    public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
        return em.createQuery(
                "select o from ShopOrder o where o.orderId = :orderId",
                Order.class)
            .setParameter("orderId", orderId);
    }
}
```

FILE: GetOrder.jpql | JpqlQuery
```jpql
select o from ShopOrder o where o.orderId = :orderId
```

FILE: GetOrdersByUsernameQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetOrdersByUsernameQuery {

    public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
        return em.createQuery(
                "select o from ShopOrder o where o.username = :username order by o.orderDate",
                Order.class)
            .setParameter("username", username);
    }
}
```

FILE: GetOrdersByUsername.jpql | JpqlQuery
```jpql
select o from ShopOrder o where o.username = :username order by o.orderDate
```

FILE: GetProductQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetProductQuery {

    public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
        return em.createQuery(
                "select p from Product p where p.productId = :productId",
                Product.class)
            .setParameter("productId", productId);
    }
}
```

FILE: GetProduct.jpql | JpqlQuery
```jpql
select p from Product p where p.productId = :productId
```

FILE: GetProductListByCategoryQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetProductListByCategoryQuery {

    public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
        return em.createQuery(
                "select p from Product p where p.categoryId = :categoryId",
                Product.class)
            .setParameter("categoryId", categoryId);
    }
}
```

FILE: GetProductListByCategory.jpql | JpqlQuery
```jpql
select p from Product p where p.categoryId = :categoryId
```

FILE: SearchProductListQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class SearchProductListQuery {

    public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
        return em.createQuery(
                "select p from Product p where lower(p.name) like :keywords",
                Product.class)
            .setParameter("keywords", keywords);
    }
}
```

FILE: SearchProductList.jpql | JpqlQuery
```jpql
select p from Product p where lower(p.name) like :keywords
```

REPORT:

```json
{
  "model": "OpenAI GPT-5 (API model; exact build version not exposed)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only the select queries listed for execution by the caller are translated as query files; insert/update mapper methods and the unlisted SequenceMapper getSequence select are not translated as queries.",
    "The Account, Item and Order entities use Hibernate @Subselect mappings so that their joined row sets and multiplicities match the MyBatis statements. Order uses a hidden lineNumber identifier component so multiple orderstatus rows remain distinct entity instances.",
    "The Order entity is named ShopOrder because ORDER is a reserved word in JPQL; the Java class remains Order.",
    "COALESCE is used for nullable numeric columns read into primitive MyBatis properties, matching MyBatis's zero/false conversion for null values.",
    "Hibernate property access is used so the existing trimming setters for categoryId, productId and itemId also apply when entities are hydrated.",
    "The single-column inventory projection is selected exactly as QTY AS value; any normalization of a one-column JPA result into Object[] is left to the caller's projection reader."
  ]
}
```