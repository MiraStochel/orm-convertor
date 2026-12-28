FILE: Account.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

@Entity
@Table(name = "account", schema = "{{schema}}")
public class Account {

    @Id
    @Column(name = "userid", length = 80)
    private String username;

    // Lives in the table signon (entity Signon); not a column of account.
    @Transient
    private String password;

    @Column(name = "email", length = 80, nullable = false)
    private String email;

    @Column(name = "firstname", length = 80, nullable = false)
    private String firstName;

    @Column(name = "lastname", length = 80, nullable = false)
    private String lastName;

    @Column(name = "status", length = 2, nullable = true)
    private String status;

    @Column(name = "addr1", length = 80, nullable = false)
    private String address1;

    @Column(name = "addr2", length = 40, nullable = true)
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

    // The next four live in the table profile (entity Profile), the last one in bannerdata (entity BannerData).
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

    public Account() {
    }

    // Used by the constructor expressions of getAccountByUsername and getAccountByUsernameAndPassword.
    public Account(String username, String email, String firstName, String lastName, String status,
            String address1, String address2, String city, String state, String zip, String country,
            String phone, String languagePreference, String favouriteCategoryId, Integer listOption,
            Integer bannerOption, String bannerName) {
        this.username = username;
        this.email = email;
        this.firstName = firstName;
        this.lastName = lastName;
        this.status = status;
        this.address1 = address1;
        this.address2 = address2;
        this.city = city;
        this.state = state;
        this.zip = zip;
        this.country = country;
        this.phone = phone;
        this.languagePreference = languagePreference;
        this.favouriteCategoryId = favouriteCategoryId;
        this.listOption = listOption != null && listOption.intValue() != 0;
        this.bannerOption = bannerOption != null && bannerOption.intValue() != 0;
        this.bannerName = bannerName;
    }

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

    public String getFavouriteCategoryId() {
        return favouriteCategoryId;
    }

    public void setFavouriteCategoryId(String value) {
        this.favouriteCategoryId = value;
    }

    public String getLanguagePreference() {
        return languagePreference;
    }

    public void setLanguagePreference(String value) {
        this.languagePreference = value;
    }

    public boolean isListOption() {
        return listOption;
    }

    public void setListOption(boolean value) {
        this.listOption = value;
    }

    public boolean isBannerOption() {
        return bannerOption;
    }

    public void setBannerOption(boolean value) {
        this.bannerOption = value;
    }

    public String getBannerName() {
        return bannerName;
    }

    public void setBannerName(String value) {
        this.bannerName = value;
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

@Entity
@Table(name = "signon", schema = "{{schema}}")
public class Signon {

    @Id
    @Column(name = "username", length = 25)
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

FILE: Profile.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "profile", schema = "{{schema}}")
public class Profile {

    @Id
    @Column(name = "userid", length = 80)
    private String username;

    @Column(name = "langpref", length = 80, nullable = false)
    private String languagePreference;

    @Column(name = "favcategory", length = 30, nullable = true)
    private String favouriteCategoryId;

    @Column(name = "mylistopt", nullable = true)
    private Integer listOption;

    @Column(name = "banneropt", nullable = true)
    private Integer bannerOption;

    public String getUsername() {
        return username;
    }

    public void setUsername(String value) {
        this.username = value;
    }

    public String getLanguagePreference() {
        return languagePreference;
    }

    public void setLanguagePreference(String value) {
        this.languagePreference = value;
    }

    public String getFavouriteCategoryId() {
        return favouriteCategoryId;
    }

    public void setFavouriteCategoryId(String value) {
        this.favouriteCategoryId = value;
    }

    public Integer getListOption() {
        return listOption;
    }

    public void setListOption(Integer value) {
        this.listOption = value;
    }

    public Integer getBannerOption() {
        return bannerOption;
    }

    public void setBannerOption(Integer value) {
        this.bannerOption = value;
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

@Entity
@Table(name = "bannerdata", schema = "{{schema}}")
public class BannerData {

    @Id
    @Column(name = "favcategory", length = 80)
    private String favouriteCategoryId;

    @Column(name = "bannername", length = 255, nullable = true)
    private String bannerName;

    public String getFavouriteCategoryId() {
        return favouriteCategoryId;
    }

    public void setFavouriteCategoryId(String value) {
        this.favouriteCategoryId = value;
    }

    public String getBannerName() {
        return bannerName;
    }

    public void setBannerName(String value) {
        this.bannerName = value;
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

    // EclipseLink writes the field directly, so the trim of the source setter is applied on reading too.
    public String getCategoryId() {
        return categoryId == null ? null : categoryId.trim();
    }

    public void setCategoryId(String value) {
        this.categoryId = value == null ? null : value.trim();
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

    // EclipseLink writes the field directly, so the trim of the source setter is applied on reading too.
    public String getProductId() {
        return productId == null ? null : productId.trim();
    }

    public void setProductId(String value) {
        this.productId = value == null ? null : value.trim();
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

FILE: Item.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.math.BigDecimal;

@Entity
@Table(name = "item", schema = "{{schema}}")
public class Item {

    @Id
    @Column(name = "itemid", length = 10)
    private String itemId;

    @Column(name = "listprice", precision = 10, scale = 2, nullable = true)
    private BigDecimal listPrice;

    @Column(name = "unitcost", precision = 10, scale = 2, nullable = true)
    private BigDecimal unitCost;

    // The column allows NULL; the getter gives 0 for it, as the source leaves its int untouched.
    @Column(name = "supplier", nullable = true)
    private Integer supplierId;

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

    // Lives in the table inventory (entity Inventory); not a column of item.
    @Transient
    private int quantity;

    @ManyToOne
    @JoinColumn(name = "productid", referencedColumnName = "productid")
    private Product product;

    public Item() {
    }

    // Used by the constructor expression of getItem.
    public Item(String itemId, BigDecimal listPrice, BigDecimal unitCost, Integer supplierId, String status,
            String attribute1, String attribute2, String attribute3, String attribute4, String attribute5,
            Integer quantity) {
        this.itemId = itemId;
        this.listPrice = listPrice;
        this.unitCost = unitCost;
        this.supplierId = supplierId;
        this.status = status;
        this.attribute1 = attribute1;
        this.attribute2 = attribute2;
        this.attribute3 = attribute3;
        this.attribute4 = attribute4;
        this.attribute5 = attribute5;
        this.quantity = quantity == null ? 0 : quantity.intValue();
    }

    // EclipseLink writes the field directly, so the trim of the source setter is applied on reading too.
    public String getItemId() {
        return itemId == null ? null : itemId.trim();
    }

    public void setItemId(String value) {
        this.itemId = value == null ? null : value.trim();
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
        return supplierId == null ? 0 : supplierId.intValue();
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

FILE: Inventory.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "inventory", schema = "{{schema}}")
public class Inventory {

    @Id
    @Column(name = "itemid", length = 10)
    private String itemId;

    @Column(name = "qty", nullable = false)
    private Integer quantity;

    public String getItemId() {
        return itemId;
    }

    public void setItemId(String value) {
        this.itemId = value;
    }

    public Integer getQuantity() {
        return quantity;
    }

    public void setQuantity(Integer value) {
        this.quantity = value;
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

@Entity
@Table(name = "lineitem", schema = "{{schema}}")
@IdClass(LineItem.LineItemId.class)
public class LineItem {

    @Id
    @Column(name = "orderid")
    private Integer orderId;

    @Id
    @Column(name = "LINENUM")
    private Integer lineNumber;

    @Column(name = "quantity", nullable = false)
    private int quantity;

    @Column(name = "itemid", length = 10, nullable = false)
    private String itemId;

    @Column(name = "unitprice", precision = 10, scale = 2, nullable = false)
    private BigDecimal unitPrice;

    @Transient
    private Item item;

    // Computed in the source, and not a column of lineitem.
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
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "orders", schema = "{{schema}}")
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

    @Column(name = "shipaddr2", length = 80, nullable = true)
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

    @Column(name = "billaddr2", length = 80, nullable = true)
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

    // Lives in the table orderstatus (entity OrderStatus); not a column of orders.
    @Transient
    private String status;

    @Transient
    private List<LineItem> lineItems = new ArrayList<>();

    public Order() {
    }

    // Used by the constructor expressions of getOrder and getOrdersByUsername:
    // one instance per joined row of orders and orderstatus.
    public Order(String billAddress1, String billAddress2, String billCity, String billCountry, String billState,
            String billToFirstName, String billToLastName, String billZip, String shipAddress1, String shipAddress2,
            String shipCity, String shipCountry, String shipState, String shipToFirstName, String shipToLastName,
            String shipZip, String cardType, String courier, String creditCard, String expiryDate, String locale,
            LocalDateTime orderDate, Integer orderId, BigDecimal totalPrice, String username, String status) {
        this.billAddress1 = billAddress1;
        this.billAddress2 = billAddress2;
        this.billCity = billCity;
        this.billCountry = billCountry;
        this.billState = billState;
        this.billToFirstName = billToFirstName;
        this.billToLastName = billToLastName;
        this.billZip = billZip;
        this.shipAddress1 = shipAddress1;
        this.shipAddress2 = shipAddress2;
        this.shipCity = shipCity;
        this.shipCountry = shipCountry;
        this.shipState = shipState;
        this.shipToFirstName = shipToFirstName;
        this.shipToLastName = shipToLastName;
        this.shipZip = shipZip;
        this.cardType = cardType;
        this.courier = courier;
        this.creditCard = creditCard;
        this.expiryDate = expiryDate;
        this.locale = locale;
        this.orderDate = orderDate;
        this.orderId = orderId;
        this.totalPrice = totalPrice;
        this.username = username;
        this.status = status;
    }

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

FILE: OrderStatus.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "orderstatus", schema = "{{schema}}")
@IdClass(OrderStatus.OrderStatusId.class)
public class OrderStatus {

    @Id
    @Column(name = "orderid")
    private Integer orderId;

    @Id
    @Column(name = "linenum")
    private Integer lineNumber;

    @Column(name = "status", length = 2, nullable = false)
    private String status;

    public static class OrderStatusId implements Serializable {
        private Integer orderId;
        private Integer lineNumber;

        public OrderStatusId() {
        }

        public OrderStatusId(Integer orderId, Integer lineNumber) {
            this.orderId = orderId;
            this.lineNumber = lineNumber;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof OrderStatusId other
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

    public String getStatus() {
        return status;
    }

    public void setStatus(String value) {
        this.status = value;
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
            select new org.mybatis.jpetstore.domain.Account(s.username, a.email, a.firstName, a.lastName, a.status, a.address1, a.address2, a.city, a.state, a.zip, a.country, a.phone, p.languagePreference, p.favouriteCategoryId, p.listOption, p.bannerOption, b.bannerName)
            from Account a, Signon s, Profile p, BannerData b
            where s.username = a.username and p.username = a.username and p.favouriteCategoryId = b.favouriteCategoryId and a.username = :username
            """, Account.class)
            .setParameter("username", username);
    }
}
```

FILE: GetAccountByUsername.jpql | JpqlQuery
```jpql
select new org.mybatis.jpetstore.domain.Account(s.username, a.email, a.firstName, a.lastName, a.status, a.address1, a.address2, a.city, a.state, a.zip, a.country, a.phone, p.languagePreference, p.favouriteCategoryId, p.listOption, p.bannerOption, b.bannerName)
from Account a, Signon s, Profile p, BannerData b
where s.username = a.username and p.username = a.username and p.favouriteCategoryId = b.favouriteCategoryId and a.username = :username
```

FILE: GetAccountByUsernameAndPasswordQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAccountByUsernameAndPasswordQuery {
    public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username, String password) {
        return em.createQuery("""
            select new org.mybatis.jpetstore.domain.Account(s.username, a.email, a.firstName, a.lastName, a.status, a.address1, a.address2, a.city, a.state, a.zip, a.country, a.phone, p.languagePreference, p.favouriteCategoryId, p.listOption, p.bannerOption, b.bannerName)
            from Account a, Signon s, Profile p, BannerData b
            where s.username = a.username and p.username = a.username and p.favouriteCategoryId = b.favouriteCategoryId and a.username = :username and s.password = :password
            """, Account.class)
            .setParameter("username", username)
            .setParameter("password", password);
    }
}
```

FILE: GetAccountByUsernameAndPassword.jpql | JpqlQuery
```jpql
select new org.mybatis.jpetstore.domain.Account(s.username, a.email, a.firstName, a.lastName, a.status, a.address1, a.address2, a.city, a.state, a.zip, a.country, a.phone, p.languagePreference, p.favouriteCategoryId, p.listOption, p.bannerOption, b.bannerName)
from Account a, Signon s, Profile p, BannerData b
where s.username = a.username and p.username = a.username and p.favouriteCategoryId = b.favouriteCategoryId and a.username = :username and s.password = :password
```

FILE: GetCategoryQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetCategoryQuery {
    public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
        return em.createQuery("""
            select c
            from Category c
            where c.categoryId = :categoryId
            """, Category.class)
            .setParameter("categoryId", categoryId);
    }
}
```

FILE: GetCategory.jpql | JpqlQuery
```jpql
select c
from Category c
where c.categoryId = :categoryId
```

FILE: GetCategoryListQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetCategoryListQuery {
    public static TypedQuery<Category> getCategoryList(EntityManager em) {
        return em.createQuery("""
            select c
            from Category c
            """, Category.class);
    }
}
```

FILE: GetCategoryList.jpql | JpqlQuery
```jpql
select c
from Category c
```

FILE: GetItemListByProductQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetItemListByProductQuery {
    public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
        return em.createQuery("""
            select i
            from Item i join i.product p
            where p.productId = :productId
            """, Item.class)
            .setParameter("productId", productId);
    }
}
```

FILE: GetItemListByProduct.jpql | JpqlQuery
```jpql
select i
from Item i join i.product p
where p.productId = :productId
```

FILE: GetItemQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetItemQuery {
    public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
        return em.createQuery("""
            select new org.mybatis.jpetstore.domain.Item(i.itemId, i.listPrice, i.unitCost, i.supplierId, i.status, i.attribute1, i.attribute2, i.attribute3, i.attribute4, i.attribute5, v.quantity)
            from Item i join i.product p, Inventory v
            where i.itemId = v.itemId and i.itemId = :itemId
            """, Item.class)
            .setParameter("itemId", itemId);
    }
}
```

FILE: GetItem.jpql | JpqlQuery
```jpql
select new org.mybatis.jpetstore.domain.Item(i.itemId, i.listPrice, i.unitCost, i.supplierId, i.status, i.attribute1, i.attribute2, i.attribute3, i.attribute4, i.attribute5, v.quantity)
from Item i join i.product p, Inventory v
where i.itemId = v.itemId and i.itemId = :itemId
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

FILE: GetInventoryQuantity.sql | SqlQuery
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
            select li
            from LineItem li
            where li.orderId = :orderId
            """, LineItem.class)
            .setParameter("orderId", orderId);
    }
}
```

FILE: GetLineItemsByOrderId.jpql | JpqlQuery
```jpql
select li
from LineItem li
where li.orderId = :orderId
```

FILE: GetOrderQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetOrderQuery {
    public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
        return em.createQuery("""
            select new org.mybatis.jpetstore.domain.Order(o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState, o.billToFirstName, o.billToLastName, o.billZip, o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState, o.shipToFirstName, o.shipToLastName, o.shipZip, o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale, o.orderDate, o.orderId, o.totalPrice, o.username, s.status)
            from Order o, OrderStatus s
            where o.orderId = s.orderId and o.orderId = :orderId
            """, Order.class)
            .setParameter("orderId", orderId);
    }
}
```

FILE: GetOrder.jpql | JpqlQuery
```jpql
select new org.mybatis.jpetstore.domain.Order(o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState, o.billToFirstName, o.billToLastName, o.billZip, o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState, o.shipToFirstName, o.shipToLastName, o.shipZip, o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale, o.orderDate, o.orderId, o.totalPrice, o.username, s.status)
from Order o, OrderStatus s
where o.orderId = s.orderId and o.orderId = :orderId
```

FILE: GetOrdersByUsernameQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetOrdersByUsernameQuery {
    public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
        return em.createQuery("""
            select new org.mybatis.jpetstore.domain.Order(o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState, o.billToFirstName, o.billToLastName, o.billZip, o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState, o.shipToFirstName, o.shipToLastName, o.shipZip, o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale, o.orderDate, o.orderId, o.totalPrice, o.username, s.status)
            from Order o, OrderStatus s
            where o.orderId = s.orderId and o.username = :username
            order by o.orderDate
            """, Order.class)
            .setParameter("username", username);
    }
}
```

FILE: GetOrdersByUsername.jpql | JpqlQuery
```jpql
select new org.mybatis.jpetstore.domain.Order(o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState, o.billToFirstName, o.billToLastName, o.billZip, o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState, o.shipToFirstName, o.shipToLastName, o.shipZip, o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale, o.orderDate, o.orderId, o.totalPrice, o.username, s.status)
from Order o, OrderStatus s
where o.orderId = s.orderId and o.username = :username
order by o.orderDate
```

FILE: GetProductQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetProductQuery {
    public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
        return em.createQuery("""
            select p
            from Product p
            where p.productId = :productId
            """, Product.class)
            .setParameter("productId", productId);
    }
}
```

FILE: GetProduct.jpql | JpqlQuery
```jpql
select p
from Product p
where p.productId = :productId
```

FILE: GetProductListByCategoryQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetProductListByCategoryQuery {
    public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
        return em.createQuery("""
            select p
            from Product p
            where p.categoryId = :categoryId
            """, Product.class)
            .setParameter("categoryId", categoryId);
    }
}
```

FILE: GetProductListByCategory.jpql | JpqlQuery
```jpql
select p
from Product p
where p.categoryId = :categoryId
```

FILE: SearchProductListQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class SearchProductListQuery {
    public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
        return em.createQuery("""
            select p
            from Product p
            where lower(p.name) like :keywords
            """, Product.class)
            .setParameter("keywords", keywords);
    }
}
```

FILE: SearchProductList.jpql | JpqlQuery
```jpql
select p
from Product p
where lower(p.name) like :keywords
```

FILE: GetSequenceQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetSequenceQuery {
    public static TypedQuery<Sequence> getSequence(EntityManager em, String name) {
        return em.createQuery("""
            select s
            from Sequence s
            where s.name = :name
            """, Sequence.class)
            .setParameter("name", name);
    }
}
```

FILE: GetSequence.jpql | JpqlQuery
```jpql
select s
from Sequence s
where s.name = :name
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The message itself carried the translation of the rule-based program, its records and the note on how it was tested; they were the starting point of this answer.",
    "The interface supplied a system reminder with the e-mail address of the user; it was ignored and not used.",
    "The interface supplied a description of its environment (working directory, platform, shell, date, model name); apart from the model name reported above it was ignored and not used."
  ],
  "assumptions": [
    "Nothing in this answer was compiled or run; the changed and new files are unverified. No tool was used and no search was made.",
    "The package stays org.mybatis.jpetstore.domain, the namespace of the input, as the program wrote it and as it compiled; the constructor expressions name the classes with this package.",
    "Every query the task describes as returning whole entities now returns instances of the entity class through a TypedQuery. The program returned Object[] rows for them (JPQL column lists or native SQL), which cannot be read by properties and carried other Java types (int instead of boolean for listOption and bannerOption, java.sql.Date instead of LocalDateTime for orderDate), so getAccountByUsername, getAccountByUsernameAndPassword, getCategory, getCategoryList, getItemListByProduct, getItem, getLineItemsByOrderId, getOrder, getOrdersByUsername, getProduct, getProductListByCategory, searchProductList and getSequence were rewritten.",
    "getAccountByUsername, getAccountByUsernameAndPassword: the input holds no class for the tables signon, profile and bannerdata and states no key for Account. The entities Signon, Profile and BannerData were added from the DDL, and Account is mapped to the table account with username on userid as its key.",
    "getAccountByUsername, getAccountByUsernameAndPassword: the properties password, languagePreference, favouriteCategoryId, listOption, bannerOption and bannerName of Account are no columns of account, so they are @Transient and a JPQL constructor expression fills them (password excepted, which the source does not select). username is read from signon.username as in the source. The inner joins are written as conditions in the where clause.",
    "getAccountByUsername, getAccountByUsernameAndPassword: profile.mylistopt and profile.banneropt are int columns read into boolean properties; a value other than 0 gives true, 0 and NULL give false, as the JDBC getBoolean of the source does.",
    "getOrder, getOrdersByUsername: the input holds no class for the table orderstatus; the entity OrderStatus was added from the DDL with the key (orderid, linenum), and its column [timestamp] is not mapped because no query reads it. Order.status is @Transient.",
    "getOrder, getOrdersByUsername: a constructor expression creates one Order per joined row, so an order with several rows in orderstatus gives several rows, as in the source; a managed entity would be returned once per key.",
    "getOrdersByUsername: the rows are ordered by orderDate alone, as in the source. The column is a date, so the order of rows with the same date is not defined in the source either, and no further sort key was added.",
    "getOrder, getOrdersByUsername: Order.orderDate stays LocalDateTime over the date column; the value is the date at midnight, as MyBatis gives it.",
    "The columns of Order that the program named after the properties (username, shipAddress1, shipAddress2, billAddress1, billAddress2, expiryDate) were corrected to userid, shipaddr1, shipaddr2, billaddr1, billaddr2 and exprdate from the aliases of the source and the DDL.",
    "getItem, getInventoryQuantity: the input holds no class for the table inventory; the entity Inventory was added from the DDL.",
    "getItem: Item.quantity is no column of item, so it is @Transient and a constructor expression fills it from Inventory. The rows of getItem do not carry the nested product, which the caller does not read; the join to product is kept in the query.",
    "getItemListByProduct: returns managed Item entities, the product comes through the many-to-one on productid, and quantity stays 0 as in the source, which does not select it.",
    "The columns of Item that the program named after the properties were corrected to supplier and attr1 to attr5. The field supplierId became Integer because the column allows NULL and a constructor expression cannot pass NULL into an int; the getter still returns int and gives 0 for NULL, as the source does.",
    "getLineItemsByOrderId: LineItem.total was mapped by the program to a column 'total' that the table lineitem does not have; it is computed in the source, so it is @Transient now. Otherwise selecting the whole entity would fail.",
    "The source setters of Category.categoryId, Product.productId and Item.itemId trim the value. EclipseLink writes the fields directly, so the trim is also applied in the getters; the program had dropped it.",
    "getInventoryQuantity: left as the program wrote it, in native SQL; only its SQL file was renamed to GetInventoryQuantity.sql. It selects one column, so each row comes back as the single Integer value and not as an Object[].",
    "getSequence: the caller does not list it. The source passes a Sequence object and reads its property name; the method keeps the parameter 'name' of the program and now returns Sequence entities.",
    "The JPQL and SQL text files are named after the query methods (GetCategory.jpql and so on) instead of the numbered names of the program.",
    "The <cache/> element of each mapper is not translated; the caller switches the shared cache off.",
    "The mapper interfaces declare statements for which the XML files of the input hold no SQL (insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, updateInventoryQuantity, insertLineItem, insertOrder, insertOrderStatus, updateSequence); nothing was translated for them.",
    "The classes Cart and CartItem are not in the input, so LineItem(int, CartItem), Order.initOrder, Order.addLineItem, Order.getFormattedOrderDate and LineItem.calculateTotal are left out, as the program left them out. The Serializable markers and toString methods of the source classes are left out too."
  ]
}
```