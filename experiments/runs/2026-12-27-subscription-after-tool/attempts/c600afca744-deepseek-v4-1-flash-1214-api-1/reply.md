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
    @Column(name = "userid", length = 80, nullable = false)
    private String username;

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
        this.listOption = listOption != null && listOption != 0;
        this.bannerOption = bannerOption != null && bannerOption != 0;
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
    @Column(name = "favcategory", length = 80, nullable = false)
    private String favouriteCategoryId;

    @Column(name = "bannername", length = 255, nullable = true)
    private String bannerName;

    public BannerData() {
    }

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

@Entity
@Table(name = "inventory", schema = "{{schema}}")
public class Inventory {

    @Id
    @Column(name = "itemid", length = 10, nullable = false)
    private String itemId;

    @Column(name = "qty", nullable = false)
    private int quantity;

    public Inventory() {
    }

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
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.math.BigDecimal;

@Entity
@Table(name = "item", schema = "{{schema}}")
public class Item {

    @Id
    @Column(name = "itemid", length = 10, nullable = false)
    private String itemId;

    @Column(name = "listprice", precision = 10, scale = 2, nullable = true)
    private BigDecimal listPrice;

    @Column(name = "unitcost", precision = 10, scale = 2, nullable = true)
    private BigDecimal unitCost;

    @Column(name = "supplier", nullable = true)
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

    @ManyToOne
    @JoinColumn(name = "productid", referencedColumnName = "productid", nullable = false)
    private Product product;

    @Transient
    private int quantity;

    public Item() {
    }

    public Item(String itemId, BigDecimal listPrice, BigDecimal unitCost, Integer supplierId,
            String status, String attribute1, String attribute2, String attribute3,
            String attribute4, String attribute5, Integer quantity) {
        this.itemId = itemId;
        this.listPrice = listPrice;
        this.unitCost = unitCost;
        this.supplierId = supplierId == null ? 0 : supplierId;
        this.status = status;
        this.attribute1 = attribute1;
        this.attribute2 = attribute2;
        this.attribute3 = attribute3;
        this.attribute4 = attribute4;
        this.attribute5 = attribute5;
        this.quantity = quantity == null ? 0 : quantity;
    }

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

@Entity(name = "OrderEntity")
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

    @Transient
    private String status;

    @Transient
    private List<LineItem> lineItems = new ArrayList<>();

    public Order() {
    }

    public Order(String billAddress1, String billAddress2, String billCity, String billCountry,
            String billState, String billToFirstName, String billToLastName, String billZip,
            String shipAddress1, String shipAddress2, String shipCity, String shipCountry,
            String shipState, String shipToFirstName, String shipToLastName, String shipZip,
            String cardType, String courier, String creditCard, String expiryDate,
            String locale, LocalDateTime orderDate, Integer orderId, BigDecimal totalPrice,
            String username, String status) {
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
    @Column(name = "orderid", nullable = false)
    private int orderId;

    @Id
    @Column(name = "linenum", nullable = false)
    private int lineNumber;

    @Column(name = "status", length = 2, nullable = false)
    private String status;

    public static class OrderStatusId implements Serializable {
        private int orderId;
        private int lineNumber;

        public OrderStatusId() {
        }

        public OrderStatusId(int orderId, int lineNumber) {
            this.orderId = orderId;
            this.lineNumber = lineNumber;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof OrderStatusId other
                && orderId == other.orderId
                && lineNumber == other.lineNumber;
        }

        @Override
        public int hashCode() {
            return Objects.hash(orderId, lineNumber);
        }
    }

    public OrderStatus() {
    }

    public int getOrderId() {
        return orderId;
    }

    public void setOrderId(int value) {
        this.orderId = value;
    }

    public int getLineNumber() {
        return lineNumber;
    }

    public void setLineNumber(int value) {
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
import jakarta.persistence.Table;

@Entity
@Table(name = "profile", schema = "{{schema}}")
public class Profile {

    @Id
    @Column(name = "userid", length = 80, nullable = false)
    private String userId;

    @Column(name = "langpref", length = 80, nullable = false)
    private String languagePreference;

    @Column(name = "favcategory", length = 30, nullable = true)
    private String favouriteCategoryId;

    @Column(name = "mylistopt", nullable = true)
    private Integer listOption;

    @Column(name = "banneropt", nullable = true)
    private Integer bannerOption;

    public Profile() {
    }

    public String getUserId() {
        return userId;
    }

    public void setUserId(String value) {
        this.userId = value;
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
    @Column(name = "username", length = 25, nullable = false)
    private String username;

    @Column(name = "password", length = 25, nullable = false)
    private String password;

    public Signon() {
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
                select new org.mybatis.jpetstore.domain.Account(
                    a.username, a.email, a.firstName, a.lastName, a.status,
                    a.address1, a.address2, a.city, a.state, a.zip, a.country, a.phone,
                    p.languagePreference, p.favouriteCategoryId, p.listOption,
                    p.bannerOption, b.bannerName
                )
                from Account a, Signon s, Profile p, BannerData b
                where s.username = a.username
                  and p.userId = a.username
                  and b.favouriteCategoryId = p.favouriteCategoryId
                  and a.username = :username
                """, Account.class)
                .setParameter("username", username);
    }
}
```

FILE: getAccountByUsername.jpql | JpqlQuery
```jpql
select new org.mybatis.jpetstore.domain.Account(
    a.username, a.email, a.firstName, a.lastName, a.status,
    a.address1, a.address2, a.city, a.state, a.zip, a.country, a.phone,
    p.languagePreference, p.favouriteCategoryId, p.listOption,
    p.bannerOption, b.bannerName
)
from Account a, Signon s, Profile p, BannerData b
where s.username = a.username
  and p.userId = a.username
  and b.favouriteCategoryId = p.favouriteCategoryId
  and a.username = :username
```

FILE: GetAccountByUsernameAndPasswordQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAccountByUsernameAndPasswordQuery {
    public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em,
            String username, String password) {
        return em.createQuery("""
                select new org.mybatis.jpetstore.domain.Account(
                    a.username, a.email, a.firstName, a.lastName, a.status,
                    a.address1, a.address2, a.city, a.state, a.zip, a.country, a.phone,
                    p.languagePreference, p.favouriteCategoryId, p.listOption,
                    p.bannerOption, b.bannerName
                )
                from Account a, Signon s, Profile p, BannerData b
                where s.username = a.username
                  and p.userId = a.username
                  and b.favouriteCategoryId = p.favouriteCategoryId
                  and a.username = :username
                  and s.password = :password
                """, Account.class)
                .setParameter("username", username)
                .setParameter("password", password);
    }
}
```

FILE: getAccountByUsernameAndPassword.jpql | JpqlQuery
```jpql
select new org.mybatis.jpetstore.domain.Account(
    a.username, a.email, a.firstName, a.lastName, a.status,
    a.address1, a.address2, a.city, a.state, a.zip, a.country, a.phone,
    p.languagePreference, p.favouriteCategoryId, p.listOption,
    p.bannerOption, b.bannerName
)
from Account a, Signon s, Profile p, BannerData b
where s.username = a.username
  and p.userId = a.username
  and b.favouriteCategoryId = p.favouriteCategoryId
  and a.username = :username
  and s.password = :password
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

FILE: getCategory.jpql | JpqlQuery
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

FILE: getCategoryList.jpql | JpqlQuery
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
                select new org.mybatis.jpetstore.domain.Item(
                    i.itemId, i.listPrice, i.unitCost, i.supplierId, i.status,
                    i.attribute1, i.attribute2, i.attribute3, i.attribute4, i.attribute5, 0
                )
                from Item i
                where i.product.productId = :productId
                """, Item.class)
                .setParameter("productId", productId);
    }
}
```

FILE: getItemListByProduct.jpql | JpqlQuery
```jpql
select new org.mybatis.jpetstore.domain.Item(
    i.itemId, i.listPrice, i.unitCost, i.supplierId, i.status,
    i.attribute1, i.attribute2, i.attribute3, i.attribute4, i.attribute5, 0
)
from Item i
where i.product.productId = :productId
```

FILE: GetItemQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetItemQuery {
    public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
        return em.createQuery("""
                select new org.mybatis.jpetstore.domain.Item(
                    i.itemId, i.listPrice, i.unitCost, i.supplierId, i.status,
                    i.attribute1, i.attribute2, i.attribute3, i.attribute4, i.attribute5,
                    inv.quantity
                )
                from Item i, Inventory inv
                where inv.itemId = i.itemId
                  and i.itemId = :itemId
                """, Item.class)
                .setParameter("itemId", itemId);
    }
}
```

FILE: getItem.jpql | JpqlQuery
```jpql
select new org.mybatis.jpetstore.domain.Item(
    i.itemId, i.listPrice, i.unitCost, i.supplierId, i.status,
    i.attribute1, i.attribute2, i.attribute3, i.attribute4, i.attribute5,
    inv.quantity
)
from Item i, Inventory inv
where inv.itemId = i.itemId
  and i.itemId = :itemId
```

FILE: GetInventoryQuantityQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetInventoryQuantityQuery {
    public static Query getInventoryQuantity(EntityManager em, String itemId) {
        return em.createQuery("""
                select inv.quantity
                from Inventory inv
                where inv.itemId = :itemId
                """)
                .setParameter("itemId", itemId);
    }
}
```

FILE: getInventoryQuantity.jpql | JpqlQuery
```jpql
select inv.quantity
from Inventory inv
where inv.itemId = :itemId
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

FILE: getLineItemsByOrderId.jpql | JpqlQuery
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
                select new org.mybatis.jpetstore.domain.Order(
                    o.billAddress1, o.billAddress2, o.billCity, o.billCountry,
                    o.billState, o.billToFirstName, o.billToLastName, o.billZip,
                    o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry,
                    o.shipState, o.shipToFirstName, o.shipToLastName, o.shipZip,
                    o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale,
                    o.orderDate, o.orderId, o.totalPrice, o.username, os.status
                )
                from OrderEntity o, OrderStatus os
                where o.orderId = os.orderId
                  and o.orderId = :orderId
                """, Order.class)
                .setParameter("orderId", orderId);
    }
}
```

FILE: getOrder.jpql | JpqlQuery
```jpql
select new org.mybatis.jpetstore.domain.Order(
    o.billAddress1, o.billAddress2, o.billCity, o.billCountry,
    o.billState, o.billToFirstName, o.billToLastName, o.billZip,
    o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry,
    o.shipState, o.shipToFirstName, o.shipToLastName, o.shipZip,
    o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale,
    o.orderDate, o.orderId, o.totalPrice, o.username, os.status
)
from OrderEntity o, OrderStatus os
where o.orderId = os.orderId
  and o.orderId = :orderId
```

FILE: GetOrdersByUsernameQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetOrdersByUsernameQuery {
    public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
        return em.createQuery("""
                select new org.mybatis.jpetstore.domain.Order(
                    o.billAddress1, o.billAddress2, o.billCity, o.billCountry,
                    o.billState, o.billToFirstName, o.billToLastName, o.billZip,
                    o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry,
                    o.shipState, o.shipToFirstName, o.shipToLastName, o.shipZip,
                    o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale,
                    o.orderDate, o.orderId, o.totalPrice, o.username, os.status
                )
                from OrderEntity o, OrderStatus os
                where o.orderId = os.orderId
                  and o.username = :username
                order by o.orderDate
                """, Order.class)
                .setParameter("username", username);
    }
}
```

FILE: getOrdersByUsername.jpql | JpqlQuery
```jpql
select new org.mybatis.jpetstore.domain.Order(
    o.billAddress1, o.billAddress2, o.billCity, o.billCountry,
    o.billState, o.billToFirstName, o.billToLastName, o.billZip,
    o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry,
    o.shipState, o.shipToFirstName, o.shipToLastName, o.shipZip,
    o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale,
    o.orderDate, o.orderId, o.totalPrice, o.username, os.status
)
from OrderEntity o, OrderStatus os
where o.orderId = os.orderId
  and o.username = :username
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

FILE: getProduct.jpql | JpqlQuery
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

FILE: getProductListByCategory.jpql | JpqlQuery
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

FILE: searchProductList.jpql | JpqlQuery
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

FILE: getSequence.jpql | JpqlQuery
```jpql
select s
from Sequence s
where s.name = :name
```

REPORT:
```json
{
  "model": "OpenAI GPT-5.2 Thinking",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Auxiliary entities Signon, Profile, BannerData, Inventory and OrderStatus were added so that the source joins can be expressed in JPQL; no input class names or query names were changed.",
    "The entity name of the class Order is OrderEntity because ORDER is reserved in JPQL; the Java class name Order and all its property names are preserved.",
    "Account, Item and Order queries use JPQL constructor expressions that instantiate the corresponding entity class with the joined columns, because the source queries assemble results from more than one table and the caller reads whole entity-class instances.",
    "Account.profile and banner properties, Account.password, Item.quantity, Item.product population for constructor results, Order.status and Order.lineItems are transient where they do not belong to the entity's primary table or are not selected by the corresponding source query.",
    "Profile.mylistopt and banneropt are mapped as nullable Integer and converted to Account's primitive booleans as false for NULL and true for any nonzero value, matching the source's primitive boolean result properties.",
    "getItemListByProduct supplies quantity 0 because the source query does not join INVENTORY; getItem obtains quantity from Inventory. Item.product is not populated by the constructor results because the caller does not read product fields.",
    "getItem does not explicitly join Product in JPQL because ITEM.productid is NOT NULL with a foreign key to PRODUCT and the caller does not read product fields.",
    "getInventoryQuantity is expressed as a single-column JPQL projection of Inventory.quantity, corresponding to the source column aliased value.",
    "getSequence takes a String parameter named name, as referenced by the source XML #{name}; the caller description does not exercise this query.",
    "OrderStatus does not map the timestamp column because no translated query reads it.",
    "The source SELECT lists for getAccountByUsername and getAccountByUsernameAndPassword do not include password, so Account.password remains unset in those results."
  ]
}
```