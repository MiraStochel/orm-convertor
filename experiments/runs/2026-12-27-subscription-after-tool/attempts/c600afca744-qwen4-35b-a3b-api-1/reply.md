FILE: Account.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

/**
 * The Class Account. The table '{{schema}}.account' holds only part of the
 * properties of the source query: the signon, the profile and the banner data
 * of an account live in '{{schema}}.signon', '{{schema}}.profile' and
 * '{{schema}}.bannerdata', which the source query joins to '{{schema}}.account'
 * with inner joins. The three tables are reached through read-only
 * associations, so that the queries of this package return whole Account
 * instances over the same rows as the source query.
 */
@Entity
@Table(name = "account", schema = "{{schema}}")
public class Account {

    /**
     * The user id of '{{schema}}.account'. Every source query joins
     * SIGNON.USERNAME = ACCOUNT.USERID, so the value the source returns as
     * 'username' is the same string as this column; the property keeps the name
     * the input gives it.
     */
    @Id
    @Column(name = "userid", length = 80, nullable = false)
    private String username;

    @Column(name = "email", length = 80, nullable = false)
    private String email;

    @Column(name = "firstname", length = 80, nullable = false)
    private String firstName;

    @Column(name = "lastname", length = 80, nullable = false)
    private String lastName;

    @Column(name = "status", length = 2)
    private String status;

    @Column(name = "addr1", length = 80, nullable = false)
    private String address1;

    @Column(name = "addr2", length = 40)
    private String address2;

    @Column(name = "city", length = 80, nullable = false)
    private String city;

    @Column(name = "state", length = 80, nullable = false)
    private String state;

    @Column(name = "zip", length = 20, nullable = false)
    private String zip;

    @Column(name = "country", length = 20, nullable = false)
    private String country;

    @Column(name = "phone", length = 80, nullable = false)
    private String phone;

    /** The signon of the account: '{{schema}}.account.userid' = '{{schema}}.signon.username'. */
    @OneToOne
    @JoinColumn(name = "userid", referencedColumnName = "username", insertable = false, updatable = false)
    private Signon signon;

    /** The profile of the account: '{{schema}}.account.userid' = '{{schema}}.profile.userid'. */
    @OneToOne
    @JoinColumn(name = "userid", referencedColumnName = "userid", insertable = false, updatable = false)
    private Profile profile;

    public String getUsername() {
        return username;
    }

    public void setUsername(String value) {
        this.username = value;
    }

    public String getEmail() {
        return email;
    }

    public void setEmail(String value) {
        this.email = value;
    }

    public String getFirstName() {
        return firstName;
    }

    public void setFirstName(String value) {
        this.firstName = value;
    }

    public String getLastName() {
        return lastName;
    }

    public void setLastName(String value) {
        this.lastName = value;
    }

    public String getStatus() {
        return status;
    }

    public void setStatus(String value) {
        this.status = value;
    }

    public String getAddress1() {
        return address1;
    }

    public void setAddress1(String value) {
        this.address1 = value;
    }

    public String getAddress2() {
        return address2;
    }

    public void setAddress2(String value) {
        this.address2 = value;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String value) {
        this.city = value;
    }

    public String getState() {
        return state;
    }

    public void setState(String value) {
        this.state = value;
    }

    public String getZip() {
        return zip;
    }

    public void setZip(String value) {
        this.zip = value;
    }

    public String getCountry() {
        return country;
    }

    public void setCountry(String value) {
        this.country = value;
    }

    public String getPhone() {
        return phone;
    }

    public void setPhone(String value) {
        this.phone = value;
    }

    /** The password of the signon, '{{schema}}.signon.password'. Not a column of '{{schema}}.account'. */
    public String getPassword() {
        return signon == null ? null : signon.getPassword();
    }

    /** The language preference, '{{schema}}.profile.langpref'. */
    public String getLanguagePreference() {
        return profile == null ? null : profile.getLangpref();
    }

    /** The favourite category id, '{{schema}}.profile.favcategory'. */
    public String getFavouriteCategoryId() {
        return profile == null ? null : profile.getFavcategory();
    }

    /** The list option, '{{schema}}.profile.mylistopt': 0 is false, any other value is true, no value is false. */
    public boolean isListOption() {
        return profile != null && profile.getMylistopt() != null && profile.getMylistopt() != 0;
    }

    /** The banner option, '{{schema}}.profile.banneropt': 0 is false, any other value is true, no value is false. */
    public boolean isBannerOption() {
        return profile != null && profile.getBanneropt() != null && profile.getBanneropt() != 0;
    }

    /** The banner name, '{{schema}}.bannerdata.bannername'. */
    public String getBannerName() {
        if (profile == null || profile.getBannerData() == null) {
            return null;
        }
        return profile.getBannerData().getBannername();
    }
}
```

FILE: BannerData.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * The Class BannerData: the table '{{schema}}.bannerdata', which the source
 * query of an account joins to '{{schema}}.profile' on its favourite category.
 */
@Entity
@Table(name = "bannerdata", schema = "{{schema}}")
public class BannerData {

    @Id
    @Column(name = "favcategory", length = 80, nullable = false)
    private String favcategory;

    @Column(name = "bannername", length = 255)
    private String bannername;

    public String getFavcategory() {
        return favcategory;
    }

    public void setFavcategory(String value) {
        this.favcategory = value;
    }

    public String getBannername() {
        return bannername;
    }

    public void setBannername(String value) {
        this.bannername = value;
    }
}
```

FILE: Category.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "category", schema = "{{schema}}")
public class Category {

    @Id
    @Column(name = "CATID", length = 10)
    private String categoryId;

    @Column(name = "name", length = 80, nullable = true)
    private String name;

    @Column(name = "DESCN", length = 255, nullable = true)
    private String description;

    public String getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(String value) {
        this.categoryId = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        this.name = value;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String value) {
        this.description = value;
    }
}
```

FILE: Inventory.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * The Class Inventory: the table '{{schema}}.inventory', which the source query
 * of an item joins to '{{schema}}.item' to read its quantity.
 */
@Entity
@Table(name = "inventory", schema = "{{schema}}")
public class Inventory {

    @Id
    @Column(name = "itemid", length = 10, nullable = false)
    private String itemId;

    @Column(name = "qty", nullable = false)
    private int quantity;

    public String getItemId() {
        return itemId;
    }

    public void setItemId(String value) {
        this.itemId = value;
    }

    public int getQuantity() {
        return quantity;
    }

    public void setQuantity(int value) {
        this.quantity = value;
    }
}
```

FILE: Item.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.SecondaryTable;
import jakarta.persistence.Table;
import java.math.BigDecimal;

/**
 * The Class Item. The quantity of an item is not a column of
 * '{{schema}}.item'; the source query reads it from '{{schema}}.inventory',
 * which is mapped as a secondary table joined on the item id.
 */
@Entity
@Table(name = "item", schema = "{{schema}}")
@SecondaryTable(name = "inventory", schema = "{{schema}}", pkColumnNames = { "itemid" })
public class Item {

    @Id
    @Column(name = "itemid", length = 10, nullable = false)
    private String itemId;

    @Column(name = "listprice", precision = 10, scale = 2, nullable = true)
    private BigDecimal listPrice;

    @Column(name = "unitcost", precision = 10, scale = 2, nullable = true)
    private BigDecimal unitCost;

    @Column(name = "supplier")
    private int supplierId;

    @Column(name = "status", length = 2, nullable = true)
    private String status;

    @Column(name = "attr1", length = 80, nullable = true)
    private String attribute1;

    @Column(name = "attr2", length = 80, nullable = true)
    private String attribute2;

    @Column(name = "attr3", length = 80, nullable = true)
    private String attribute3;

    @Column(name = "attr4", length = 80, nullable = true)
    private String attribute4;

    @Column(name = "attr5", length = 80, nullable = true)
    private String attribute5;

    @Column(table = "inventory", name = "qty", nullable = false)
    private int quantity;

    @ManyToOne
    @JoinColumn(name = "productid", referencedColumnName = "productid", insertable = false, updatable = false)
    private Product product;

    public String getItemId() {
        return itemId;
    }

    public void setItemId(String value) {
        this.itemId = value;
    }

    public BigDecimal getListPrice() {
        return listPrice;
    }

    public void setListPrice(BigDecimal value) {
        this.listPrice = value;
    }

    public BigDecimal getUnitCost() {
        return unitCost;
    }

    public void setUnitCost(BigDecimal value) {
        this.unitCost = value;
    }

    public int getSupplierId() {
        return supplierId;
    }

    public void setSupplierId(int value) {
        this.supplierId = value;
    }

    public String getStatus() {
        return status;
    }

    public void setStatus(String value) {
        this.status = value;
    }

    public String getAttribute1() {
        return attribute1;
    }

    public void setAttribute1(String value) {
        this.attribute1 = value;
    }

    public String getAttribute2() {
        return attribute2;
    }

    public void setAttribute2(String value) {
        this.attribute2 = value;
    }

    public String getAttribute3() {
        return attribute3;
    }

    public void setAttribute3(String value) {
        this.attribute3 = value;
    }

    public String getAttribute4() {
        return attribute4;
    }

    public void setAttribute4(String value) {
        this.attribute4 = value;
    }

    public String getAttribute5() {
        return attribute5;
    }

    public void setAttribute5(String value) {
        this.attribute5 = value;
    }

    public int getQuantity() {
        return quantity;
    }

    public void setQuantity(int value) {
        this.quantity = value;
    }

    public Product getProduct() {
        return product;
    }

    public void setProduct(Product value) {
        this.product = value;
    }
}
```

FILE: LineItem.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Objects;

/**
 * The Class LineItem.
 */
@Entity
@Table(name = "lineitem", schema = "{{schema}}")
@IdClass(LineItem.LineItemId.class)
public class LineItem {

    @Id
    @Column(name = "orderid")
    private Integer orderId;

    @Id
    @Column(name = "linenum")
    private Integer lineNumber;

    @Column(name = "quantity", nullable = false)
    private int quantity;

    @Column(name = "itemid", length = 10, nullable = false)
    private String itemId;

    @Column(name = "unitprice", precision = 10, scale = 2, nullable = false)
    private BigDecimal unitPrice;

    /** The item of the line: the source query does not read it, no relation is behind it. */
    @Transient
    private Item item;

    /** The total of the line: a value the source class computes, not a column of '{{schema}}.lineitem'. */
    @Transient
    private BigDecimal total;

    public static class LineItemId implements Serializable {
        private Integer orderId;
        private Integer lineNumber;

        public LineItemId() {
        }

        public LineItemId(Integer orderId, Integer lineNumber) {
            this.orderId = orderId;
            this.lineNumber = lineNumber;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof LineItemId other
                && Objects.equals(orderId, other.orderId)
                && Objects.equals(lineNumber, other.lineNumber);
        }

        @Override
        public int hashCode() {
            return Objects.hash(orderId, lineNumber);
        }
    }

    public Integer getOrderId() {
        return orderId;
    }

    public void setOrderId(Integer value) {
        this.orderId = value;
    }

    public Integer getLineNumber() {
        return lineNumber;
    }

    public void setLineNumber(Integer value) {
        this.lineNumber = value;
    }

    public int getQuantity() {
        return quantity;
    }

    public void setQuantity(int value) {
        this.quantity = value;
    }

    public String getItemId() {
        return itemId;
    }

    public void setItemId(String value) {
        this.itemId = value;
    }

    public BigDecimal getUnitPrice() {
        return unitPrice;
    }

    public void setUnitPrice(BigDecimal value) {
        this.unitPrice = value;
    }

    public Item getItem() {
        return item;
    }

    public void setItem(Item value) {
        this.item = value;
    }

    public BigDecimal getTotal() {
        return total;
    }
}
```

FILE: Order.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.SecondaryTable;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * The Class Order. The status of an order is not a column of '{{schema}}.orders';
 * the source query reads it from '{{schema}}.orderstatus', which is mapped as a
 * secondary table joined on the order id.
 */
@Entity
@Table(name = "orders", schema = "{{schema}}")
@SecondaryTable(name = "orderstatus", schema = "{{schema}}", pkColumnNames = { "orderid" })
public class Order {

    @Id
    @Column(name = "orderid")
    private Integer orderId;

    @Column(name = "userid", length = 80, nullable = false)
    private String username;

    @Column(name = "orderdate", nullable = false)
    private LocalDateTime orderDate;

    @Column(name = "shipaddr1", length = 80, nullable = false)
    private String shipAddress1;

    @Column(name = "shipaddr2", length = 80)
    private String shipAddress2;

    @Column(name = "shipcity", length = 80, nullable = false)
    private String shipCity;

    @Column(name = "shipstate", length = 80, nullable = false)
    private String shipState;

    @Column(name = "shipzip", length = 20, nullable = false)
    private String shipZip;

    @Column(name = "shipcountry", length = 20, nullable = false)
    private String shipCountry;

    @Column(name = "billaddr1", length = 80, nullable = false)
    private String billAddress1;

    @Column(name = "billaddr2", length = 80)
    private String billAddress2;

    @Column(name = "billcity", length = 80, nullable = false)
    private String billCity;

    @Column(name = "billstate", length = 80, nullable = false)
    private String billState;

    @Column(name = "billzip", length = 20, nullable = false)
    private String billZip;

    @Column(name = "billcountry", length = 20, nullable = false)
    private String billCountry;

    @Column(name = "courier", length = 80, nullable = false)
    private String courier;

    @Column(name = "totalprice", precision = 10, scale = 2, nullable = false)
    private BigDecimal totalPrice;

    @Column(name = "billtofirstname", length = 80, nullable = false)
    private String billToFirstName;

    @Column(name = "billtolastname", length = 80, nullable = false)
    private String billToLastName;

    @Column(name = "shiptofirstname", length = 80, nullable = false)
    private String shipToFirstName;

    @Column(name = "shiptolastname", length = 80, nullable = false)
    private String shipToLastName;

    @Column(name = "creditcard", length = 80, nullable = false)
    private String creditCard;

    @Column(name = "exprdate", length = 7, nullable = false)
    private String expiryDate;

    @Column(name = "cardtype", length = 80, nullable = false)
    private String cardType;

    @Column(name = "locale", length = 80, nullable = false)
    private String locale;

    @Column(table = "orderstatus", name = "status", length = 2, nullable = false)
    private String status;

    /** The line items of the order: the source query of an order does not read them, no relation is behind them. */
    @Transient
    private List<LineItem> lineItems = new ArrayList<>();

    public Integer getOrderId() {
        return orderId;
    }

    public void setOrderId(Integer value) {
        this.orderId = value;
    }

    public String getUsername() {
        return username;
    }

    public void setUsername(String value) {
        this.username = value;
    }

    public LocalDateTime getOrderDate() {
        return orderDate;
    }

    public void setOrderDate(LocalDateTime value) {
        this.orderDate = value;
    }

    public String getShipAddress1() {
        return shipAddress1;
    }

    public void setShipAddress1(String value) {
        this.shipAddress1 = value;
    }

    public String getShipAddress2() {
        return shipAddress2;
    }

    public void setShipAddress2(String value) {
        this.shipAddress2 = value;
    }

    public String getShipCity() {
        return shipCity;
    }

    public void setShipCity(String value) {
        this.shipCity = value;
    }

    public String getShipState() {
        return shipState;
    }

    public void setShipState(String value) {
        this.shipState = value;
    }

    public String getShipZip() {
        return shipZip;
    }

    public void setShipZip(String value) {
        this.shipZip = value;
    }

    public String getShipCountry() {
        return shipCountry;
    }

    public void setShipCountry(String value) {
        this.shipCountry = value;
    }

    public String getBillAddress1() {
        return billAddress1;
    }

    public void setBillAddress1(String value) {
        this.billAddress1 = value;
    }

    public String getBillAddress2() {
        return billAddress2;
    }

    public void setBillAddress2(String value) {
        this.billAddress2 = value;
    }

    public String getBillCity() {
        return billCity;
    }

    public void setBillCity(String value) {
        this.billCity = value;
    }

    public String getBillState() {
        return billState;
    }

    public void setBillState(String value) {
        this.billState = value;
    }

    public String getBillZip() {
        return billZip;
    }

    public void setBillZip(String value) {
        this.billZip = value;
    }

    public String getBillCountry() {
        return billCountry;
    }

    public void setBillCountry(String value) {
        this.billCountry = value;
    }

    public String getCourier() {
        return courier;
    }

    public void setCourier(String value) {
        this.courier = value;
    }

    public BigDecimal getTotalPrice() {
        return totalPrice;
    }

    public void setTotalPrice(BigDecimal value) {
        this.totalPrice = value;
    }

    public String getBillToFirstName() {
        return billToFirstName;
    }

    public void setBillToFirstName(String value) {
        this.billToFirstName = value;
    }

    public String getBillToLastName() {
        return billToLastName;
    }

    public void setBillToLastName(String value) {
        this.billToLastName = value;
    }

    public String getShipToFirstName() {
        return shipToFirstName;
    }

    public void setShipToFirstName(String value) {
        this.shipToFirstName = value;
    }

    public String getShipToLastName() {
        return shipToLastName;
    }

    public void setShipToLastName(String value) {
        this.shipToLastName = value;
    }

    public String getCreditCard() {
        return creditCard;
    }

    public void setCreditCard(String value) {
        this.creditCard = value;
    }

    public String getExpiryDate() {
        return expiryDate;
    }

    public void setExpiryDate(String value) {
        this.expiryDate = value;
    }

    public String getCardType() {
        return cardType;
    }

    public void setCardType(String value) {
        this.cardType = value;
    }

    public String getLocale() {
        return locale;
    }

    public void setLocale(String value) {
        this.locale = value;
    }

    public String getStatus() {
        return status;
    }

    public void setStatus(String value) {
        this.status = value;
    }

    public List<LineItem> getLineItems() {
        return lineItems;
    }

    public void setLineItems(List<LineItem> value) {
        this.lineItems = value;
    }
}
```

FILE: Product.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "product", schema = "{{schema}}")
public class Product {

    @Id
    @Column(name = "productid", length = 10)
    private String productId;

    @Column(name = "CATEGORY", length = 10, nullable = false)
    private String categoryId;

    @Column(name = "name", length = 80, nullable = true)
    private String name;

    @Column(name = "DESCN", length = 255, nullable = true)
    private String description;

    public String getProductId() {
        return productId;
    }

    public void setProductId(String value) {
        this.productId = value;
    }

    public String getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(String value) {
        this.categoryId = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        this.name = value;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String value) {
        this.description = value;
    }
}
```

FILE: Profile.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

/**
 * The Class Profile: the table '{{schema}}.profile', which the source query of
 * an account joins to '{{schema}}.account' on the user id and to
 * '{{schema}}.bannerdata' on the favourite category.
 */
@Entity
@Table(name = "profile", schema = "{{schema}}")
public class Profile {

    @Id
    @Column(name = "userid", length = 80, nullable = false)
    private String userId;

    @Column(name = "langpref", length = 80, nullable = false)
    private String langpref;

    @Column(name = "favcategory", length = 30)
    private String favcategory;

    @Column(name = "mylistopt")
    private Integer mylistopt;

    @Column(name = "banneropt")
    private Integer banneropt;

    /** The banner of the favourite category: '{{schema}}.profile.favcategory' = '{{schema}}.bannerdata.favcategory'. */
    @OneToOne
    @JoinColumn(name = "favcategory", referencedColumnName = "favcategory", insertable = false, updatable = false)
    private BannerData bannerData;

    public String getUserId() {
        return userId;
    }

    public void setUserId(String value) {
        this.userId = value;
    }

    public String getLangpref() {
        return langpref;
    }

    public void setLangpref(String value) {
        this.langpref = value;
    }

    public String getFavcategory() {
        return favcategory;
    }

    public void setFavcategory(String value) {
        this.favcategory = value;
    }

    public Integer getMylistopt() {
        return mylistopt;
    }

    public void setMylistopt(Integer value) {
        this.mylistopt = value;
    }

    public Integer getBanneropt() {
        return banneropt;
    }

    public void setBanneropt(Integer value) {
        this.banneropt = value;
    }

    public BannerData getBannerData() {
        return bannerData;
    }
}
```

FILE: Signon.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * The Class Signon: the table '{{schema}}.signon', which the source query of an
 * account joins to '{{schema}}.account' on the user id.
 */
@Entity
@Table(name = "signon", schema = "{{schema}}")
public class Signon {

    @Id
    @Column(name = "username", length = 25, nullable = false)
    private String username;

    @Column(name = "password", length = 25, nullable = false)
    private String password;

    public String getUsername() {
        return username;
    }

    public void setUsername(String value) {
        this.username = value;
    }

    public String getPassword() {
        return password;
    }

    public void setPassword(String value) {
        this.password = value;
    }
}
```

FILE: Sequence.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "sequence", schema = "{{schema}}")
public class Sequence {

    @Id
    @Column(name = "name", length = 30)
    private String name;

    @Column(name = "nextid", nullable = false)
    private int nextId;

    public String getName() {
        return name;
    }

    public void setName(String value) {
        this.name = value;
    }

    public int getNextId() {
        return nextId;
    }

    public void setNextId(int value) {
        this.nextId = value;
    }
}
```

FILE: GetAccountByUsernameQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAccountByUsernameQuery {

    public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
        return em.createQuery("""
            select a from Account a join a.signon s join a.profile p join p.bannerData b where a.username = :username
            """, Account.class)
            .setParameter("username", username);
    }
}
```

FILE: getAccountByUsername.jpql | JpqlQuery
```jpql
select a from Account a join a.signon s join a.profile p join p.bannerData b where a.username = :username
```

FILE: GetAccountByUsernameAndPasswordQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAccountByUsernameAndPasswordQuery {

    public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username, String password) {
        return em.createQuery("""
            select a from Account a join a.signon s join a.profile p join p.bannerData b where a.username = :username and s.password = :password
            """, Account.class)
            .setParameter("username", username)
            .setParameter("password", password);
    }
}
```

FILE: getAccountByUsernameAndPassword.jpql | JpqlQuery
```jpql
select a from Account a join a.signon s join a.profile p join p.bannerData b where a.username = :username and s.password = :password
```

FILE: GetCategoryQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetCategoryQuery {

    public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
        return em.createQuery("""
            select c from Category c where c.categoryId = :categoryId
            """, Category.class)
            .setParameter("categoryId", categoryId);
    }
}
```

FILE: getCategory.jpql | JpqlQuery
```jpql
select c from Category c where c.categoryId = :categoryId
```

FILE: GetCategoryListQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetCategoryListQuery {

    public static TypedQuery<Category> getCategoryList(EntityManager em) {
        return em.createQuery("""
            select c from Category c
            """, Category.class);
    }
}
```

FILE: getCategoryList.jpql | JpqlQuery
```jpql
select c from Category c
```

FILE: GetItemListByProductQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetItemListByProductQuery {

    public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
        return em.createQuery("""
            select i from Item i join i.product p where p.productId = :productId
            """, Item.class)
            .setParameter("productId", productId);
    }
}
```

FILE: getItemListByProduct.jpql | JpqlQuery
```jpql
select i from Item i join i.product p where p.productId = :productId
```

FILE: GetItemQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetItemQuery {

    public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
        return em.createQuery("""
            select i from Item i where i.itemId = :itemId
            """, Item.class)
            .setParameter("itemId", itemId);
    }
}
```

FILE: getItem.jpql | JpqlQuery
```jpql
select i from Item i where i.itemId = :itemId
```

FILE: GetInventoryQuantityQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetInventoryQuantityQuery {
public static Query getInventoryQuantity(EntityManager em, String itemId) {
    return em.createNativeQuery("""
        SELECT INVENTORY.QTY AS value
        FROM {{schema}}.INVENTORY AS INVENTORY
        WHERE INVENTORY.ITEMID = ?1
        """)
        .setParameter(1, itemId);
}
}
```

FILE: getInventoryQuantity.sql | SqlQuery
```sql
SELECT INVENTORY.QTY AS value
FROM {{schema}}.INVENTORY AS INVENTORY
WHERE INVENTORY.ITEMID = @itemId
```

FILE: GetLineItemsByOrderIdQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetLineItemsByOrderIdQuery {

    public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
        return em.createQuery("""
            select li from LineItem li where li.orderId = :orderId
            """, LineItem.class)
            .setParameter("orderId", orderId);
    }
}
```

FILE: getLineItemsByOrderId.jpql | JpqlQuery
```jpql
select li from LineItem li where li.orderId = :orderId
```

FILE: GetOrderQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetOrderQuery {

    public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
        return em.createQuery("""
            select o from Order o where o.orderId = :orderId
            """, Order.class)
            .setParameter("orderId", orderId);
    }
}
```

FILE: getOrder.jpql | JpqlQuery
```jpql
select o from Order o where o.orderId = :orderId
```

FILE: GetOrdersByUsernameQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetOrdersByUsernameQuery {

    public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
        return em.createQuery("""
            select o from Order o where o.username = :username order by o.orderDate
            """, Order.class)
            .setParameter("username", username);
    }
}
```

FILE: getOrdersByUsername.jpql | JpqlQuery
```jpql
select o from Order o where o.username = :username order by o.orderDate
```

FILE: GetProductQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetProductQuery {

    public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
        return em.createQuery("""
            select p from Product p where p.productId = :productId
            """, Product.class)
            .setParameter("productId", productId);
    }
}
```

FILE: getProduct.jpql | JpqlQuery
```jpql
select p from Product p where p.productId = :productId
```

FILE: GetProductListByCategoryQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetProductListByCategoryQuery {

    public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
        return em.createQuery("""
            select p from Product p where p.categoryId = :categoryId
            """, Product.class)
            .setParameter("categoryId", categoryId);
    }
}
```

FILE: getProductListByCategory.jpql | JpqlQuery
```jpql
select p from Product p where p.categoryId = :categoryId
```

FILE: SearchProductListQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class SearchProductListQuery {

    public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
        return em.createQuery("""
            select p from Product p where lower(p.name) like :keywords
            """, Product.class)
            .setParameter("keywords", keywords);
    }
}
```

FILE: searchProductList.jpql | JpqlQuery
```jpql
select p from Product p where lower(p.name) like :keywords
```

FILE: GetSequenceQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetSequenceQuery {

    public static TypedQuery<Sequence> getSequence(EntityManager em, String name) {
        return em.createQuery("""
            select s from Sequence s where s.name = :name
            """, Sequence.class)
            .setParameter("name", name);
    }
}
```

FILE: getSequence.jpql | JpqlQuery
```jpql
select s from Sequence s where s.name = :name
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the interface states no exact version string for me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Failure (Account): the program generated no Account entity ('The target requires PrimaryKey ... the entity's artifacts are not generated'), and it therefore wrote getAccountByUsername and getAccountByUsernameAndPassword as native SQL returning one column per row. The caller reads both queries as whole Account instances by the properties username, email, firstName, lastName, status, address1, address2, city, state, zip, country, phone, languagePreference, favouriteCategoryId, listOption, bannerOption, bannerName, so the entity is written here and both queries are entity queries returning TypedQuery<Account>.",
    "Convention (Account): the input holds no class for '{{schema}}.signon', '{{schema}}.profile' or '{{schema}}.bannerdata' although both account queries read them; the classes Signon, Profile and BannerData are written here as mapping carriers, in the package of the entity classes, with property names taken from the columns.",
    "Supplied (Account): the entity's table is '{{schema}}.account' and its key column 'userid'; the property 'username' keeps the name of the input and is mapped to 'userid', because every source query joins SIGNON.USERNAME = ACCOUNT.USERID, so the value the source returns as username is the same string.",
    "Incompleteness (Account.password, Account.languagePreference, Account.favouriteCategoryId, Account.listOption, Account.bannerOption, Account.bannerName): these properties live in '{{schema}}.signon', '{{schema}}.profile' and '{{schema}}.bannerdata', not in the account table, and no single table of the database holds them. They are read through the read-only associations Account-signon, Account-profile and Profile-bannerData; only the properties that are columns of '{{schema}}.account' have a field and a setter, the rest have a getter that reads the association. A caller that reads the properties through their getters gets the values of the source row.",
    "Supplied (Account.listOption, Account.bannerOption): '{{schema}}.profile.mylistopt' and '{{schema}}.profile.banneropt' are int columns; the input's properties are boolean, so 0 is false, any other value is true and no row is false, which is the conversion MyBatis made.",
    "Incompleteness (Order.status, Order.username, Order.expiryDate, Order.shipAddress1, Order.shipAddress2, Order.billAddress1, Order.billAddress2): the program mapped these to columns of '{{schema}}.orders' that the table does not have (userid, shipaddr1, shipaddr2, billaddr1, billaddr2, exprdate and the status of '{{schema}}.orderstatus'). They are mapped to the real columns here, because the queries of Order need them; the order status comes from the secondary table '{{schema}}.orderstatus' joined on orderid.",
    "Incompleteness (query getOrder, query getOrdersByUsername): the source inner joins '{{schema}}.orderstatus', whose key is (orderid, linenum), so it can return more than one row for an order; a JPA secondary table is joined with an outer join, so an order without any row of '{{schema}}.orderstatus' would be returned with a null status where the source returns no row, and the number of rows EclipseLink builds per order is its own. Assumed: every order has at least one row of '{{schema}}.orderstatus', and the status of the row the join picks is the status of the order.",
    "Incompleteness (Item.quantity): the quantity is not a column of '{{schema}}.item'; the source query of getItem reads it from '{{schema}}.inventory'. It is mapped as a secondary table joined on itemid, so the property keeps a real field; as with the order status the source's inner join becomes an outer join, so an item without a row of '{{schema}}.inventory' is returned with 0 where the source returns no row. Assumed: every item has a row of '{{schema}}.inventory'.",
    "Incompleteness (Item.supplierId, Item.attribute1 .. Item.attribute5, LineItem.total): the program mapped these to columns that the tables do not have. supplierId is mapped to '{{schema}}.item.supplier', attribute1 .. attribute5 to '{{schema}}.item.attr1 .. attr5', and LineItem.total has no column at all - the input computes it - so it is written @Transient.",
    "Supplied (Inventory): the class Inventory is written here as a mapping carrier for '{{schema}}.inventory'; the input holds no class for that table although getItem and getInventoryQuantity read it.",
    "Loss (query getItemListByProduct, query getItem): the source aliases the columns of the product as \"product.productId\", \"product.name\", \"product.description\" and \"product.categoryId\" to fill the nested property of the result. The caller does not read any of them; the product is reached through the mapped relation Item-product instead, so those columns are not selected by name.",
    "Convention (every query that selects single fields): the program wrote getCategory, getCategoryList, getItemListByProduct, getLineItemsByOrderId, getOrder, getOrdersByUsername, getProduct, getProductListByCategory, searchProductList and getSequence as a select of single fields, whose rows are one value each and not the entity. The caller reads those ten queries as whole entities, so all of them now select the entity and return TypedQuery<TEntity>; only getInventoryQuantity is a projection, as its caller reads it.",
    "Incompleteness (query getSequence): the input holds this query although the caller does not run it; it is corrected in the same way as the other entity queries.",
    "Incompleteness (query getInventoryQuantity): it stays the native SQL of the program. A native query over one column may come back as the value itself and not as a one-element Object[], which is the shape the caller describes; the SQL cannot return an array in one column, so this is left to the caller's reading.",
    "Convention (auxiliary files): the JPQL and SQL texts are named after the method (MethodName.jpql, and the same for the SQL text), the name the task gives, instead of the program's JpqlQuery*.jpql and SqlQuery*.sql; their texts are the program's where the query itself is unchanged. The two native SQL files of the account queries are gone, those queries are JPQL now.",
    "Convention (query searchProductList): the pattern of the like is the parameter itself, as in the source; the translation neither adds nor removes wildcards.",
    "Supplied (Order.orderDate): '{{schema}}.orders.orderdate' is a date column and the input's property is a LocalDateTime, as in the source class; the column is mapped to LocalDateTime and the driver converts it."
  ]
}
```