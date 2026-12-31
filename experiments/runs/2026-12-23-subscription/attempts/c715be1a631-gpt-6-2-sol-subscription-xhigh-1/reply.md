FILE: Account.java | JavaEntity
```java
/*
 * Copyright 2010-2026 the original author or authors.
 * Licensed under the Apache License, Version 2.0.
 * Modified for Hibernate ORM and the supplied SQL Server schema.
 */
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.io.Serializable;

@Entity
@Table(name = "account", schema = "{{schema}}")
public class Account implements Serializable {
    private static final long serialVersionUID = 8751282105532159742L;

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

    public Account() {}

    public Account(String username, Account account, Profile profile, String bannerName) {
        this.username = username;
        email = account.email;
        firstName = account.firstName;
        lastName = account.lastName;
        status = account.status;
        address1 = account.address1;
        address2 = account.address2;
        city = account.city;
        state = account.state;
        zip = account.zip;
        country = account.country;
        phone = account.phone;
        languagePreference = profile.getLanguagePreference();
        favouriteCategoryId = profile.getFavouriteCategoryId();
        listOption = profile.isListOption();
        bannerOption = profile.isBannerOption();
        this.bannerName = bannerName;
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

    public String getLanguagePreference() { return languagePreference; }
    public void setLanguagePreference(String languagePreference) {
        this.languagePreference = languagePreference;
    }

    public String getFavouriteCategoryId() { return favouriteCategoryId; }
    public void setFavouriteCategoryId(String favouriteCategoryId) {
        this.favouriteCategoryId = favouriteCategoryId;
    }

    public boolean isListOption() { return listOption; }
    public void setListOption(boolean listOption) { this.listOption = listOption; }

    public boolean isBannerOption() { return bannerOption; }
    public void setBannerOption(boolean bannerOption) { this.bannerOption = bannerOption; }

    public String getBannerName() { return bannerName; }
    public void setBannerName(String bannerName) { this.bannerName = bannerName; }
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
    @Column(name = "username", length = 25, nullable = false)
    private String username;

    @Column(name = "password", length = 25, nullable = false)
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
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

@Entity
@Table(name = "profile", schema = "{{schema}}")
public class Profile implements Serializable {
    private static final long serialVersionUID = 1L;

    @Id
    @Column(name = "userid", length = 80, nullable = false)
    private String username;

    @Column(name = "langpref", length = 80, nullable = false)
    private String languagePreference;

    @Column(name = "favcategory", length = 30)
    private String favouriteCategoryId;

    @Column(name = "mylistopt")
    private Integer listOption;

    @Column(name = "banneropt")
    private Integer bannerOption;

    public String getUsername() { return username; }
    public void setUsername(String username) { this.username = username; }

    public String getLanguagePreference() { return languagePreference; }
    public void setLanguagePreference(String languagePreference) {
        this.languagePreference = languagePreference;
    }

    public String getFavouriteCategoryId() { return favouriteCategoryId; }
    public void setFavouriteCategoryId(String favouriteCategoryId) {
        this.favouriteCategoryId = favouriteCategoryId;
    }

    public Integer getListOption() { return listOption; }
    public void setListOption(Integer listOption) { this.listOption = listOption; }
    public boolean isListOption() { return listOption != null && listOption != 0; }

    public Integer getBannerOption() { return bannerOption; }
    public void setBannerOption(Integer bannerOption) { this.bannerOption = bannerOption; }
    public boolean isBannerOption() { return bannerOption != null && bannerOption != 0; }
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
    @Column(name = "favcategory", length = 80, nullable = false)
    private String favouriteCategoryId;

    @Column(name = "bannername", length = 255)
    private String bannerName;

    public String getFavouriteCategoryId() { return favouriteCategoryId; }
    public void setFavouriteCategoryId(String favouriteCategoryId) {
        this.favouriteCategoryId = favouriteCategoryId;
    }

    public String getBannerName() { return bannerName; }
    public void setBannerName(String bannerName) { this.bannerName = bannerName; }
}
```

FILE: Category.java | JavaEntity
```java
/*
 * Copyright 2010-2026 the original author or authors.
 * Licensed under the Apache License, Version 2.0.
 * Modified for Hibernate ORM and the supplied SQL Server schema.
 */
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

    @Id
    @Column(name = "catid", length = 10, nullable = false)
    private String categoryId;

    @Column(name = "name", length = 80)
    private String name;

    @Column(name = "descn", length = 255)
    private String description;

    public String getCategoryId() {
        return categoryId == null ? null : categoryId.trim();
    }

    public void setCategoryId(String categoryId) { this.categoryId = categoryId.trim(); }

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
/*
 * Copyright 2010-2026 the original author or authors.
 * Licensed under the Apache License, Version 2.0.
 * Modified for Hibernate ORM and the supplied SQL Server schema.
 */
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

    @Id
    @Column(name = "productid", length = 10, nullable = false)
    private String productId;

    @Column(name = "category", length = 10, nullable = false)
    private String categoryId;

    @Column(name = "name", length = 80)
    private String name;

    @Column(name = "descn", length = 255)
    private String description;

    public Product() {}

    public Product(String productId, String name, String description, String categoryId) {
        setProductId(productId);
        this.name = name;
        this.description = description;
        this.categoryId = categoryId;
    }

    public String getProductId() {
        return productId == null ? null : productId.trim();
    }

    public void setProductId(String productId) { this.productId = productId.trim(); }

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

FILE: Supplier.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "supplier", schema = "{{schema}}")
public class Supplier {
    @Id
    @Column(name = "suppid", nullable = false)
    private int supplierId;

    @Column(name = "name", length = 80)
    private String name;

    @Column(name = "status", length = 2, nullable = false)
    private String status;

    @Column(name = "addr1", length = 80)
    private String address1;

    @Column(name = "addr2", length = 80)
    private String address2;

    @Column(name = "city", length = 80)
    private String city;

    @Column(name = "state", length = 80)
    private String state;

    @Column(name = "zip", length = 5)
    private String zip;

    @Column(name = "phone", length = 80)
    private String phone;

    public int getSupplierId() { return supplierId; }
    public void setSupplierId(int supplierId) { this.supplierId = supplierId; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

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

    public String getPhone() { return phone; }
    public void setPhone(String phone) { this.phone = phone; }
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
    @Column(name = "itemid", length = 10, nullable = false)
    private String itemId;

    @Column(name = "qty", nullable = false)
    private int quantity;

    public String getItemId() { return itemId; }
    public void setItemId(String itemId) { this.itemId = itemId; }

    public int getQuantity() { return quantity; }
    public void setQuantity(int quantity) { this.quantity = quantity; }
}
```

FILE: Item.java | JavaEntity
```java
/*
 * Copyright 2010-2026 the original author or authors.
 * Licensed under the Apache License, Version 2.0.
 * Modified for Hibernate ORM and the supplied SQL Server schema.
 */
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.io.Serializable;
import java.math.BigDecimal;

@Entity
@Table(name = "item", schema = "{{schema}}")
public class Item implements Serializable {
    private static final long serialVersionUID = -2159121673445254631L;

    @Id
    @Column(name = "itemid", length = 10, nullable = false)
    private String itemId;

    @Column(name = "productid", length = 10, nullable = false)
    private String productId;

    @Column(name = "listprice", precision = 10, scale = 2)
    private BigDecimal listPrice;

    @Column(name = "unitcost", precision = 10, scale = 2)
    private BigDecimal unitCost;

    @Column(name = "supplier")
    private Integer supplierId;

    @Column(name = "status", length = 2)
    private String status;

    @Column(name = "attr1", length = 80)
    private String attribute1;

    @Column(name = "attr2", length = 80)
    private String attribute2;

    @Column(name = "attr3", length = 80)
    private String attribute3;

    @Column(name = "attr4", length = 80)
    private String attribute4;

    @Column(name = "attr5", length = 80)
    private String attribute5;

    @Transient
    private Product product;

    @Transient
    private int quantity;

    public Item() {}

    public Item(Item item, Product product) {
        itemId = item.itemId;
        productId = item.productId;
        listPrice = item.listPrice;
        unitCost = item.unitCost;
        supplierId = item.supplierId;
        status = item.status;
        attribute1 = item.attribute1;
        attribute2 = item.attribute2;
        attribute3 = item.attribute3;
        attribute4 = item.attribute4;
        attribute5 = item.attribute5;
        this.product = new Product(productId, product.getName(),
                product.getDescription(), product.getCategoryId());
    }

    public Item(Item item, Product product, int quantity) {
        this(item, product);
        this.quantity = quantity;
    }

    public String getItemId() { return itemId == null ? null : itemId.trim(); }
    public void setItemId(String itemId) { this.itemId = itemId.trim(); }

    public String getProductId() { return productId; }
    public void setProductId(String productId) { this.productId = productId; }

    public BigDecimal getListPrice() { return listPrice; }
    public void setListPrice(BigDecimal listPrice) { this.listPrice = listPrice; }

    public BigDecimal getUnitCost() { return unitCost; }
    public void setUnitCost(BigDecimal unitCost) { this.unitCost = unitCost; }

    public int getSupplierId() { return supplierId == null ? 0 : supplierId; }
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

    public Product getProduct() { return product; }
    public void setProduct(Product product) { this.product = product; }

    public int getQuantity() { return quantity; }
    public void setQuantity(int quantity) { this.quantity = quantity; }

    @Override
    public String toString() {
        return "(" + getItemId() + "-" + getProduct().getProductId() + ")";
    }
}
```

FILE: LineItem.java | JavaEntity
```java
/*
 * Copyright 2010-2026 the original author or authors.
 * Licensed under the Apache License, Version 2.0.
 * Modified for Hibernate ORM and the supplied SQL Server schema.
 */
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
import java.util.Optional;

@Entity
@Table(name = "lineitem", schema = "{{schema}}")
@IdClass(LineItem.Key.class)
public class LineItem implements Serializable {
    private static final long serialVersionUID = 6804536240033522156L;

    public static class Key implements Serializable {
        private static final long serialVersionUID = 1L;

        private int orderId;
        private int lineNumber;

        public Key() {}

        public Key(int orderId, int lineNumber) {
            this.orderId = orderId;
            this.lineNumber = lineNumber;
        }

        public int getOrderId() { return orderId; }
        public void setOrderId(int orderId) { this.orderId = orderId; }

        public int getLineNumber() { return lineNumber; }
        public void setLineNumber(int lineNumber) { this.lineNumber = lineNumber; }

        @Override
        public boolean equals(Object other) {
            return other instanceof Key key
                    && orderId == key.orderId && lineNumber == key.lineNumber;
        }

        @Override
        public int hashCode() { return Objects.hash(orderId, lineNumber); }
    }

    @Id
    @Column(name = "orderid", nullable = false)
    private int orderId;

    @Id
    @Column(name = "linenum", nullable = false)
    private int lineNumber;

    @Column(name = "itemid", length = 10, nullable = false)
    private String itemId;

    @Column(name = "quantity", nullable = false)
    private int quantity;

    @Column(name = "unitprice", precision = 10, scale = 2, nullable = false)
    private BigDecimal unitPrice;

    @Transient
    private Item item;

    @Transient
    private BigDecimal total;

    public LineItem() {}

    public LineItem(int lineNumber, CartItem cartItem) {
        this.lineNumber = lineNumber;
        quantity = cartItem.getQuantity();
        item = cartItem.getItem();
        itemId = item.getItemId();
        unitPrice = item.getListPrice();
        calculateTotal();
    }

    public int getOrderId() { return orderId; }
    public void setOrderId(int orderId) { this.orderId = orderId; }

    public int getLineNumber() { return lineNumber; }
    public void setLineNumber(int lineNumber) { this.lineNumber = lineNumber; }

    public String getItemId() { return itemId; }
    public void setItemId(String itemId) { this.itemId = itemId; }

    public BigDecimal getUnitPrice() { return unitPrice; }
    public void setUnitPrice(BigDecimal unitPrice) { this.unitPrice = unitPrice; }

    public int getQuantity() { return quantity; }
    public void setQuantity(int quantity) {
        this.quantity = quantity;
        calculateTotal();
    }

    public Item getItem() { return item; }
    public void setItem(Item item) {
        this.item = item;
        calculateTotal();
    }

    public BigDecimal getTotal() { return total; }

    private void calculateTotal() {
        total = Optional.ofNullable(item)
                .map(Item::getListPrice)
                .map(price -> price.multiply(BigDecimal.valueOf(quantity)))
                .orElse(null);
    }
}
```

FILE: CartItem.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

public interface CartItem extends Serializable {
    int getQuantity();
    Item getItem();
}
```

FILE: Cart.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;
import java.util.Iterator;

public interface Cart {
    BigDecimal getSubTotal();
    Iterator<CartItem> getAllCartItems();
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
import java.io.Serializable;
import java.time.LocalDate;
import java.util.Objects;

@Entity
@Table(name = "orderstatus", schema = "{{schema}}")
@IdClass(OrderStatus.Key.class)
public class OrderStatus {
    public static class Key implements Serializable {
        private static final long serialVersionUID = 1L;

        private int orderId;
        private int lineNumber;

        public Key() {}

        public Key(int orderId, int lineNumber) {
            this.orderId = orderId;
            this.lineNumber = lineNumber;
        }

        public int getOrderId() { return orderId; }
        public void setOrderId(int orderId) { this.orderId = orderId; }

        public int getLineNumber() { return lineNumber; }
        public void setLineNumber(int lineNumber) { this.lineNumber = lineNumber; }

        @Override
        public boolean equals(Object other) {
            return other instanceof Key key
                    && orderId == key.orderId && lineNumber == key.lineNumber;
        }

        @Override
        public int hashCode() { return Objects.hash(orderId, lineNumber); }
    }

    @Id
    @Column(name = "orderid", nullable = false)
    private int orderId;

    @Id
    @Column(name = "linenum", nullable = false)
    private int lineNumber;

    @Column(name = "`timestamp`", nullable = false)
    private LocalDate timestamp;

    @Column(name = "status", length = 2, nullable = false)
    private String status;

    public int getOrderId() { return orderId; }
    public void setOrderId(int orderId) { this.orderId = orderId; }

    public int getLineNumber() { return lineNumber; }
    public void setLineNumber(int lineNumber) { this.lineNumber = lineNumber; }

    public LocalDate getTimestamp() { return timestamp; }
    public void setTimestamp(LocalDate timestamp) { this.timestamp = timestamp; }

    public String getStatus() { return status; }
    public void setStatus(String status) { this.status = status; }
}
```

FILE: Order.java | JavaEntity
```java
/*
 * Copyright 2010-2026 the original author or authors.
 * Licensed under the Apache License, Version 2.0.
 * Modified for Hibernate ORM and the supplied SQL Server schema.
 */
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.Iterator;
import java.util.List;

@Entity(name = "ShopOrder")
@Table(name = "orders", schema = "{{schema}}")
public class Order implements Serializable {
    private static final long serialVersionUID = 6321792448424424931L;
    private static final DateTimeFormatter ORDER_DATE_FORMATTER =
            DateTimeFormatter.ofPattern("yyyy/MM/dd HH:mm:ss");

    @Id
    @Column(name = "orderid", nullable = false)
    private int orderId;

    @Column(name = "userid", length = 80, nullable = false)
    private String username;

    @Column(name = "orderdate", nullable = false, columnDefinition = "date")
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

    @Column(name = "shipcountry", length = 80, nullable = false)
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

    @Column(name = "billcountry", length = 80, nullable = false)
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

    public Order() {}

    public Order(Order order, String status) {
        orderId = order.orderId;
        username = order.username;
        orderDate = order.orderDate;
        shipAddress1 = order.shipAddress1;
        shipAddress2 = order.shipAddress2;
        shipCity = order.shipCity;
        shipState = order.shipState;
        shipZip = order.shipZip;
        shipCountry = order.shipCountry;
        billAddress1 = order.billAddress1;
        billAddress2 = order.billAddress2;
        billCity = order.billCity;
        billState = order.billState;
        billZip = order.billZip;
        billCountry = order.billCountry;
        courier = order.courier;
        totalPrice = order.totalPrice;
        billToFirstName = order.billToFirstName;
        billToLastName = order.billToLastName;
        shipToFirstName = order.shipToFirstName;
        shipToLastName = order.shipToLastName;
        creditCard = order.creditCard;
        expiryDate = order.expiryDate;
        cardType = order.cardType;
        locale = order.locale;
        this.status = status;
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
    public void setBillToFirstName(String billToFirstName) {
        this.billToFirstName = billToFirstName;
    }

    public String getBillToLastName() { return billToLastName; }
    public void setBillToLastName(String billToLastName) {
        this.billToLastName = billToLastName;
    }

    public String getShipToFirstName() { return shipToFirstName; }
    public void setShipToFirstName(String shipToFirstName) {
        this.shipToFirstName = shipToFirstName;
    }

    public String getShipToLastName() { return shipToLastName; }
    public void setShipToLastName(String shipToLastName) {
        this.shipToLastName = shipToLastName;
    }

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

    public void initOrder(Account account, Cart cart) {
        username = account.getUsername();
        orderDate = LocalDateTime.now();
        shipToFirstName = billToFirstName = account.getFirstName();
        shipToLastName = billToLastName = account.getLastName();
        shipAddress1 = billAddress1 = account.getAddress1();
        shipAddress2 = billAddress2 = account.getAddress2();
        shipCity = billCity = account.getCity();
        shipState = billState = account.getState();
        shipZip = billZip = account.getZip();
        shipCountry = billCountry = account.getCountry();
        totalPrice = cart.getSubTotal();
        creditCard = "999 9999 9999 9999";
        expiryDate = "12/03";
        cardType = "Visa";
        courier = "UPS";
        locale = "CA";
        status = "P";

        Iterator<CartItem> items = cart.getAllCartItems();
        while (items.hasNext()) {
            addLineItem(items.next());
        }
    }

    public void addLineItem(CartItem cartItem) {
        addLineItem(new LineItem(lineItems.size() + 1, cartItem));
    }

    public void addLineItem(LineItem lineItem) { lineItems.add(lineItem); }

    public String getFormattedOrderDate() {
        return orderDate.format(ORDER_DATE_FORMATTER);
    }
}
```

FILE: Sequence.java | JavaEntity
```java
/*
 * Copyright 2010-2026 the original author or authors.
 * Licensed under the Apache License, Version 2.0.
 * Modified for Hibernate ORM and the supplied SQL Server schema.
 */
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

@Entity
@Table(name = "`sequence`", schema = "{{schema}}")
public class Sequence implements Serializable {
    private static final long serialVersionUID = 8278780133180137281L;

    @Id
    @Column(name = "name", length = 30, nullable = false)
    private String name;

    @Column(name = "nextid", nullable = false)
    private int nextId;

    public Sequence() {}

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
        String jpql = """
                select new Shop.Account(s.username, a, p, b.bannerName)
                from Account a
                inner join Signon s on s.username = a.username
                inner join Profile p on p.username = a.username
                inner join BannerData b on b.favouriteCategoryId = p.favouriteCategoryId
                where a.username = :username
                """;
        return em.createQuery(jpql, Account.class)
                .setParameter("username", username);
    }
}
```

FILE: GetAccountByUsername.jpql | JpqlQuery
```jpql
select new Shop.Account(s.username, a, p, b.bannerName)
from Account a
inner join Signon s on s.username = a.username
inner join Profile p on p.username = a.username
inner join BannerData b on b.favouriteCategoryId = p.favouriteCategoryId
where a.username = :username
```

FILE: GetAccountByUsernameAndPassword.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsernameAndPassword {
    public static TypedQuery<Account> getAccountByUsernameAndPassword(
            EntityManager em, String username, String password) {
        String jpql = """
                select new Shop.Account(s.username, a, p, b.bannerName)
                from Account a
                inner join Signon s on s.username = a.username
                inner join Profile p on p.username = a.username
                inner join BannerData b on b.favouriteCategoryId = p.favouriteCategoryId
                where a.username = :username
                  and s.password = :password
                """;
        return em.createQuery(jpql, Account.class)
                .setParameter("username", username)
                .setParameter("password", password);
    }
}
```

FILE: GetAccountByUsernameAndPassword.jpql | JpqlQuery
```jpql
select new Shop.Account(s.username, a, p, b.bannerName)
from Account a
inner join Signon s on s.username = a.username
inner join Profile p on p.username = a.username
inner join BannerData b on b.favouriteCategoryId = p.favouriteCategoryId
where a.username = :username
  and s.password = :password
```

FILE: GetCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategory {
    public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
        String jpql = """
                select c
                from Category c
                where c.categoryId = :categoryId
                """;
        return em.createQuery(jpql, Category.class)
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

FILE: GetCategoryList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategoryList {
    public static TypedQuery<Category> getCategoryList(EntityManager em) {
        String jpql = """
                select c
                from Category c
                """;
        return em.createQuery(jpql, Category.class);
    }
}
```

FILE: GetCategoryList.jpql | JpqlQuery
```jpql
select c
from Category c
```

FILE: GetItemListByProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItemListByProduct {
    public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
        String jpql = """
                select new Shop.Item(i, p)
                from Item i
                inner join Product p on p.productId = i.productId
                where i.productId = :productId
                """;
        return em.createQuery(jpql, Item.class)
                .setParameter("productId", productId);
    }
}
```

FILE: GetItemListByProduct.jpql | JpqlQuery
```jpql
select new Shop.Item(i, p)
from Item i
inner join Product p on p.productId = i.productId
where i.productId = :productId
```

FILE: GetItem.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItem {
    public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
        String jpql = """
                select new Shop.Item(i, p, v.quantity)
                from Item i
                inner join Inventory v on i.itemId = v.itemId
                inner join Product p on p.productId = i.productId
                where i.itemId = :itemId
                """;
        return em.createQuery(jpql, Item.class)
                .setParameter("itemId", itemId);
    }
}
```

FILE: GetItem.jpql | JpqlQuery
```jpql
select new Shop.Item(i, p, v.quantity)
from Item i
inner join Inventory v on i.itemId = v.itemId
inner join Product p on p.productId = i.productId
where i.itemId = :itemId
```

FILE: GetInventoryQuantity.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetInventoryQuantity {
    public static Query getInventoryQuantity(EntityManager em, String itemId) {
        String jpql = """
                select v.quantity as value
                from Inventory v
                where v.itemId = :itemId
                """;
        org.hibernate.query.Query<?> query = em.createQuery(jpql)
                .unwrap(org.hibernate.query.Query.class);
        query.setParameter("itemId", itemId);
        return query.setTupleTransformer((tuple, aliases) -> tuple);
    }
}
```

FILE: GetInventoryQuantity.jpql | JpqlQuery
```jpql
select v.quantity as value
from Inventory v
where v.itemId = :itemId
```

FILE: GetLineItemsByOrderId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetLineItemsByOrderId {
    public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
        String jpql = """
                select li
                from LineItem li
                where li.orderId = :orderId
                """;
        return em.createQuery(jpql, LineItem.class)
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

FILE: GetOrder.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrder {
    public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
        String jpql = """
                select new Shop.Order(o, s.status)
                from ShopOrder o
                inner join OrderStatus s on o.orderId = s.orderId
                where o.orderId = :orderId
                """;
        return em.createQuery(jpql, Order.class)
                .setParameter("orderId", orderId);
    }
}
```

FILE: GetOrder.jpql | JpqlQuery
```jpql
select new Shop.Order(o, s.status)
from ShopOrder o
inner join OrderStatus s on o.orderId = s.orderId
where o.orderId = :orderId
```

FILE: GetOrdersByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrdersByUsername {
    public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
        String jpql = """
                select new Shop.Order(o, s.status)
                from ShopOrder o
                inner join OrderStatus s on o.orderId = s.orderId
                where o.username = :username
                order by o.orderDate asc
                """;
        return em.createQuery(jpql, Order.class)
                .setParameter("username", username);
    }
}
```

FILE: GetOrdersByUsername.jpql | JpqlQuery
```jpql
select new Shop.Order(o, s.status)
from ShopOrder o
inner join OrderStatus s on o.orderId = s.orderId
where o.username = :username
order by o.orderDate asc
```

FILE: GetProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProduct {
    public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
        String jpql = """
                select p
                from Product p
                where p.productId = :productId
                """;
        return em.createQuery(jpql, Product.class)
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

FILE: GetProductListByCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProductListByCategory {
    public static TypedQuery<Product> getProductListByCategory(
            EntityManager em, String categoryId) {
        String jpql = """
                select p
                from Product p
                where p.categoryId = :categoryId
                """;
        return em.createQuery(jpql, Product.class)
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

FILE: SearchProductList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class SearchProductList {
    public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
        String jpql = """
                select p
                from Product p
                where lower(p.name) like :keywords
                """;
        return em.createQuery(jpql, Product.class)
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

FILE: GetSequence.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetSequence {
    public static TypedQuery<Sequence> getSequence(EntityManager em, Sequence sequence) {
        String jpql = """
                select s
                from Sequence s
                where s.name = :name
                """;
        return em.createQuery(jpql, Sequence.class)
                .setParameter("name", sequence == null ? null : sequence.getName());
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
  "model": "GPT-6, Codex agent. The interface supplied no more specific model version.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied session instructions, a Windows project and working-directory context, shell and sandbox settings, command approval history, date and time-zone metadata, and tool and skill descriptions. I ignored that context as input to the translation. No project files, attachments, saved user facts or prior conversations were consulted."
  ],
  "assumptions": [
    "The supplied DDL and caller contract determine the physical names, public properties, query names and parameter names where they conflict with the mapper XML or Java source. Several original SQL statements refer to absent tables or columns and cannot run literally against this DDL. Row equivalence assumes the corresponding source statements use the supplied physical names and result properties.",
    "The mapper interfaces and XML are translated together into one Java method and one JPQL file per supplied select. I included getSequence because its XML contains a select, although the caller list omits it. Its Java argument is the source Sequence object and its named query parameter is the object's name. The interfaces declare write methods without corresponding SQL. I assumed the requested read-only query format covers the supplied selects only.",
    "Cart and CartItem were referenced without definitions. I supplied minimal interfaces for the methods the original domain code calls and used the JavaEntity file role for these supporting Java types. They have no persistence annotations.",
    "Account, Item and Order queries use JPQL constructor expressions to return instances of the mapped classes with the joined values populated. These constructed results are unmanaged. Each matching orderstatus row produces its own Order instance, including when several rows share an order ID and status. The account username comes from signon and the nested product ID comes from item, preserving the source spelling under case-insensitive joins.",
    "I used ShopOrder as the entity name to avoid the JPQL ORDER keyword. The Java class remains Order. Hibernate identifier quoting protects sequence and timestamp.",
    "The nullable supplier column maps to Integer internally and its primitive getter returns zero for SQL NULL. Nullable profile options map to false for NULL or zero and true for other integers. Item lists leave quantity at zero. The category, item and product ID getters reproduce the source trim behavior while field access retains the database keys for joins and filtering.",
    "I assumed the SQL Server driver reads a date through Hibernate's LocalDateTime mapping at midnight in the supplied UTC environment. The source order-date sort gives no tie-breaker, so SQL Server can return equal-date rows in different relative orders.",
    "The inventory query uses Hibernate's tuple transformer to retain a one-element Object[] for each scalar row. The search parameter is the complete SQL LIKE pattern supplied by the caller.",
    "No tools were used, and the code was neither compiled nor executed. Hibernate query parsing, JDBC conversion and row equivalence remain unverified."
  ]
}
```