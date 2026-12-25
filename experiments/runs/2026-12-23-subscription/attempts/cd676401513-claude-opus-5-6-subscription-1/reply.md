FILE: Account.java | JavaEntity
```java
/*
 * Copyright 2010-2026 the original author or authors.
 * Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
 * This file was modified from its original: it is mapped for Hibernate ORM.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.PrimaryKeyJoinColumn;
import jakarta.persistence.SecondaryTable;
import jakarta.persistence.Table;
import java.io.Serializable;
import org.hibernate.annotations.Formula;
import org.hibernate.annotations.SecondaryRow;

/**
 * An account: the row of signon (the source reads the user name from it) joined with its rows of account and profile.
 */
@Entity
@Table(name = "signon", schema = "{{schema}}")
@SecondaryTable(name = "account", schema = "{{schema}}", pkJoinColumns = @PrimaryKeyJoinColumn(name = "userid"))
@SecondaryTable(name = "profile", schema = "{{schema}}", pkJoinColumns = @PrimaryKeyJoinColumn(name = "userid"))
@SecondaryRow(table = "account", optional = false)
@SecondaryRow(table = "profile", optional = false)
public class Account implements Serializable {

    private static final long serialVersionUID = 8751282105532159742L;

    @Id
    @Column(name = "username")
    private String username;

    @Column(name = "password", nullable = false)
    private String password;

    @Column(name = "email", table = "account", nullable = false)
    private String email;

    @Column(name = "firstname", table = "account", nullable = false)
    private String firstName;

    @Column(name = "lastname", table = "account", nullable = false)
    private String lastName;

    @Column(name = "status", table = "account")
    private String status;

    @Column(name = "addr1", table = "account", nullable = false)
    private String address1;

    @Column(name = "addr2", table = "account")
    private String address2;

    @Column(name = "city", table = "account", nullable = false)
    private String city;

    @Column(name = "state", table = "account", nullable = false)
    private String state;

    @Column(name = "zip", table = "account", nullable = false)
    private String zip;

    @Column(name = "country", table = "account", nullable = false)
    private String country;

    @Column(name = "phone", table = "account", nullable = false)
    private String phone;

    @Column(name = "favcategory", table = "profile")
    private String favouriteCategoryId;

    @Column(name = "langpref", table = "profile", nullable = false)
    private String languagePreference;

    @Convert(converter = IntegerBooleanConverter.class)
    @Column(name = "mylistopt", table = "profile")
    private boolean listOption;

    @Convert(converter = IntegerBooleanConverter.class)
    @Column(name = "banneropt", table = "profile")
    private boolean bannerOption;

    @Formula("(select b.bannername from {{schema}}.profile p inner join {{schema}}.bannerdata b on b.favcategory = p.favcategory where p.userid = username)")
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

FILE: IntegerBooleanConverter.java | JavaEntity
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Converter;

/**
 * Reads a nullable int column as a boolean: NULL and 0 are false, every other value is true.
 */
@Converter
public class IntegerBooleanConverter implements AttributeConverter<Boolean, Integer> {

    @Override
    public Integer convertToDatabaseColumn(Boolean attribute) {
        return attribute != null && attribute ? 1 : 0;
    }

    @Override
    public Boolean convertToEntityAttribute(Integer dbData) {
        return dbData != null && dbData != 0;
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
import java.io.Serializable;

/**
 * The banner of a favourite category.
 */
@Entity
@Table(name = "bannerdata", schema = "{{schema}}")
public class BannerData implements Serializable {

    private static final long serialVersionUID = 1L;

    @Id
    @Column(name = "favcategory")
    private String favouriteCategoryId;

    @Column(name = "bannername")
    private String bannerName;

    public String getFavouriteCategoryId() {
        return favouriteCategoryId;
    }

    public void setFavouriteCategoryId(String favouriteCategoryId) {
        this.favouriteCategoryId = favouriteCategoryId;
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
/*
 * Copyright 2010-2026 the original author or authors.
 * Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
 * This file was modified from its original: it is mapped for Hibernate ORM.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * The Class Category.
 */
@Entity
@Table(name = "category", schema = "{{schema}}")
public class Category implements Serializable {

    private static final long serialVersionUID = 3992469837058393712L;

    @Id
    @Column(name = "catid")
    private String categoryId;

    @Column(name = "name")
    private String name;

    @Column(name = "descn")
    private String description;

    /** Trims here as well: Hibernate fills the field without calling the setter. */
    public String getCategoryId() {
        return categoryId == null ? null : categoryId.trim();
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

    @Override
    public String toString() {
        return getCategoryId();
    }
}
```

FILE: Product.java | JavaEntity
```java
/*
 * Copyright 2010-2026 the original author or authors.
 * Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
 * This file was modified from its original: it is mapped for Hibernate ORM.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * The Class Product.
 */
@Entity
@Table(name = "product", schema = "{{schema}}")
public class Product implements Serializable {

    private static final long serialVersionUID = -7492639752670189553L;

    @Id
    @Column(name = "productid")
    private String productId;

    @Column(name = "category", nullable = false)
    private String categoryId;

    @Column(name = "name")
    private String name;

    @Column(name = "descn")
    private String description;

    /** Trims here as well: Hibernate fills the field without calling the setter. */
    public String getProductId() {
        return productId == null ? null : productId.trim();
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

    @Override
    public String toString() {
        return getName();
    }
}
```

FILE: Item.java | JavaEntity
```java
/*
 * Copyright 2010-2026 the original author or authors.
 * Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
 * This file was modified from its original: it is mapped for Hibernate ORM.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.PrimaryKeyJoinColumn;
import jakarta.persistence.SecondaryTable;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.math.BigDecimal;

/**
 * The Class Item. Its quantity comes from the row of inventory, which an item may lack.
 */
@Entity
@Table(name = "item", schema = "{{schema}}")
@SecondaryTable(name = "inventory", schema = "{{schema}}", pkJoinColumns = @PrimaryKeyJoinColumn(name = "itemid"))
public class Item implements Serializable {

    private static final long serialVersionUID = -2159121673445254631L;

    @Id
    @Column(name = "itemid")
    private String itemId;

    @Column(name = "listprice")
    private BigDecimal listPrice;

    @Column(name = "unitcost")
    private BigDecimal unitCost;

    @Column(name = "supplier")
    private Integer supplierId;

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

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "productid", nullable = false)
    private Product product;

    @Column(name = "qty", table = "inventory")
    private Integer quantity;

    /** Trims here as well: Hibernate fills the field without calling the setter. */
    public String getItemId() {
        return itemId == null ? null : itemId.trim();
    }

    public void setItemId(String itemId) {
        this.itemId = itemId.trim();
    }

    /** 0 where the item has no row in inventory. */
    public int getQuantity() {
        return quantity == null ? 0 : quantity;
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

    /** 0 where the column is NULL, as in the source class. */
    public int getSupplierId() {
        return supplierId == null ? 0 : supplierId;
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

    @Override
    public String toString() {
        return "(" + getItemId() + "-" + getProduct().getProductId() + ")";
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
import java.io.Serializable;

/**
 * The stock of an item.
 */
@Entity
@Table(name = "inventory", schema = "{{schema}}")
public class Inventory implements Serializable {

    private static final long serialVersionUID = 1L;

    @Id
    @Column(name = "itemid")
    private String itemId;

    @Column(name = "qty", nullable = false)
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

FILE: LineItem.java | JavaEntity
```java
/*
 * Copyright 2010-2026 the original author or authors.
 * Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
 * This file was modified from its original: it is mapped for Hibernate ORM.
 */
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
import java.util.Optional;

/**
 * The Class LineItem.
 */
@Entity
@Table(name = "lineitem", schema = "{{schema}}")
@IdClass(LineItem.LineItemKey.class)
public class LineItem implements Serializable {

    private static final long serialVersionUID = 6804536240033522156L;

    @Id
    @Column(name = "orderid")
    private int orderId;

    @Id
    @Column(name = "linenum")
    private int lineNumber;

    @Column(name = "quantity", nullable = false)
    private int quantity;

    @Column(name = "itemid", nullable = false)
    private String itemId;

    @Column(name = "unitprice", nullable = false)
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
/*
 * Copyright 2010-2026 the original author or authors.
 * Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
 * This file was modified from its original: it is mapped for Hibernate ORM.
 */
package org.mybatis.jpetstore.domain;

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
import java.util.List;

/**
 * The Class Order. Its status is a value of orderstatus, which may hold several rows for one order; the queries pass it
 * to the constructor, one instance per joined row.
 */
@Entity
@Table(name = "orders", schema = "{{schema}}")
public class Order implements Serializable {

    private static final long serialVersionUID = 6321792448424424931L;

    private static final DateTimeFormatter ORDER_DATE_FORMATTER = DateTimeFormatter.ofPattern("yyyy/MM/dd HH:mm:ss");

    @Id
    @Column(name = "orderid")
    private int orderId;

    @Column(name = "userid", nullable = false)
    private String username;

    @Column(name = "orderdate", nullable = false)
    private LocalDateTime orderDate;

    @Column(name = "shipaddr1", nullable = false)
    private String shipAddress1;

    @Column(name = "shipaddr2")
    private String shipAddress2;

    @Column(name = "shipcity", nullable = false)
    private String shipCity;

    @Column(name = "shipstate", nullable = false)
    private String shipState;

    @Column(name = "shipzip", nullable = false)
    private String shipZip;

    @Column(name = "shipcountry", nullable = false)
    private String shipCountry;

    @Column(name = "billaddr1", nullable = false)
    private String billAddress1;

    @Column(name = "billaddr2")
    private String billAddress2;

    @Column(name = "billcity", nullable = false)
    private String billCity;

    @Column(name = "billstate", nullable = false)
    private String billState;

    @Column(name = "billzip", nullable = false)
    private String billZip;

    @Column(name = "billcountry", nullable = false)
    private String billCountry;

    @Column(name = "courier", nullable = false)
    private String courier;

    @Column(name = "totalprice", nullable = false)
    private BigDecimal totalPrice;

    @Column(name = "billtofirstname", nullable = false)
    private String billToFirstName;

    @Column(name = "billtolastname", nullable = false)
    private String billToLastName;

    @Column(name = "shiptofirstname", nullable = false)
    private String shipToFirstName;

    @Column(name = "shiptolastname", nullable = false)
    private String shipToLastName;

    @Column(name = "creditcard", nullable = false)
    private String creditCard;

    @Column(name = "exprdate", nullable = false)
    private String expiryDate;

    @Column(name = "cardtype", nullable = false)
    private String cardType;

    @Column(name = "locale", nullable = false)
    private String locale;

    @Transient
    private String status;

    @Transient
    private List<LineItem> lineItems = new ArrayList<>();

    public Order() {
    }

    /** Used by the queries getOrder and getOrdersByUsername. */
    public Order(String billAddress1, String billAddress2, String billCity, String billCountry, String billState,
            String billToFirstName, String billToLastName, String billZip,
            String shipAddress1, String shipAddress2, String shipCity, String shipCountry, String shipState,
            String shipToFirstName, String shipToLastName, String shipZip,
            String cardType, String courier, String creditCard, String expiryDate, String locale,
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

    public void addLineItem(LineItem lineItem) {
        lineItems.add(lineItem);
    }

    public String getFormattedOrderDate() {
        return orderDate.format(ORDER_DATE_FORMATTER);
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
import java.time.LocalDate;
import java.util.Objects;

/**
 * One status row of an order.
 */
@Entity
@Table(name = "orderstatus", schema = "{{schema}}")
@IdClass(OrderStatus.OrderStatusKey.class)
public class OrderStatus implements Serializable {

    private static final long serialVersionUID = 1L;

    @Id
    @Column(name = "orderid")
    private int orderId;

    @Id
    @Column(name = "linenum")
    private int lineNumber;

    @Column(name = "`timestamp`", nullable = false)
    private LocalDate timestamp;

    @Column(name = "status", nullable = false)
    private String status;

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

    public LocalDate getTimestamp() {
        return timestamp;
    }

    public void setTimestamp(LocalDate timestamp) {
        this.timestamp = timestamp;
    }

    public String getStatus() {
        return status;
    }

    public void setStatus(String status) {
        this.status = status;
    }

    public static class OrderStatusKey implements Serializable {

        private static final long serialVersionUID = 1L;

        private int orderId;
        private int lineNumber;

        public OrderStatusKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof OrderStatusKey other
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

FILE: Sequence.java | JavaEntity
```java
/*
 * Copyright 2010-2026 the original author or authors.
 * Licensed under the Apache License, Version 2.0 (https://www.apache.org/licenses/LICENSE-2.0).
 * This file was modified from its original: it is mapped for Hibernate ORM.
 */
package org.mybatis.jpetstore.domain;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * The Class Sequence.
 */
@Entity
@Table(name = "sequence", schema = "{{schema}}")
public class Sequence implements Serializable {

    private static final long serialVersionUID = 8278780133180137281L;

    @Id
    @Column(name = "name")
    private String name;

    @Column(name = "nextid", nullable = false)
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

FILE: GetAccountByUsernameQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAccountByUsernameQuery {

    public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
        return em.createQuery(
                "select a "
                + "from Account a "
                + "inner join BannerData b on b.favouriteCategoryId = a.favouriteCategoryId "
                + "where a.username = :username",
                Account.class)
            .setParameter("username", username);
    }
}
```

FILE: GetAccountByUsername.jpql | JpqlQuery
```jpql
select a
from Account a
inner join BannerData b on b.favouriteCategoryId = a.favouriteCategoryId
where a.username = :username
```

FILE: GetAccountByUsernameAndPasswordQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAccountByUsernameAndPasswordQuery {

    public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username, String password) {
        return em.createQuery(
                "select a "
                + "from Account a "
                + "inner join BannerData b on b.favouriteCategoryId = a.favouriteCategoryId "
                + "where a.username = :username and a.password = :password",
                Account.class)
            .setParameter("username", username)
            .setParameter("password", password);
    }
}
```

FILE: GetAccountByUsernameAndPassword.jpql | JpqlQuery
```jpql
select a
from Account a
inner join BannerData b on b.favouriteCategoryId = a.favouriteCategoryId
where a.username = :username and a.password = :password
```

FILE: GetCategoryQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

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
package org.mybatis.jpetstore.domain;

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
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetItemListByProductQuery {

    public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
        return em.createQuery(
                "select i "
                + "from Item i "
                + "inner join fetch i.product "
                + "where i.product.productId = :productId",
                Item.class)
            .setParameter("productId", productId);
    }
}
```

FILE: GetItemListByProduct.jpql | JpqlQuery
```jpql
select i
from Item i
inner join fetch i.product
where i.product.productId = :productId
```

FILE: GetItemQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetItemQuery {

    public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
        return em.createQuery(
                "select i "
                + "from Item i "
                + "inner join fetch i.product "
                + "inner join Inventory v on v.itemId = i.itemId "
                + "where i.itemId = :itemId",
                Item.class)
            .setParameter("itemId", itemId);
    }
}
```

FILE: GetItem.jpql | JpqlQuery
```jpql
select i
from Item i
inner join fetch i.product
inner join Inventory v on v.itemId = i.itemId
where i.itemId = :itemId
```

FILE: GetInventoryQuantityQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetInventoryQuantityQuery {

    public static Query getInventoryQuantity(EntityManager em, String itemId) {
        // Object[].class makes Hibernate return the single selected value as an array too.
        return em.createQuery(
                "select v.quantity as value from Inventory v where v.itemId = :itemId",
                Object[].class)
            .setParameter("itemId", itemId);
    }
}
```

FILE: GetInventoryQuantity.jpql | JpqlQuery
```jpql
select v.quantity as value from Inventory v where v.itemId = :itemId
```

FILE: GetLineItemsByOrderIdQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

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
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetOrderQuery {

    public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
        return em.createQuery(
                "select new org.mybatis.jpetstore.domain.Order("
                + "o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState, "
                + "o.billToFirstName, o.billToLastName, o.billZip, "
                + "o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState, "
                + "o.shipToFirstName, o.shipToLastName, o.shipZip, "
                + "o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale, "
                + "o.orderDate, o.orderId, o.totalPrice, o.username, s.status) "
                + "from Order o "
                + "inner join OrderStatus s on o.orderId = s.orderId "
                + "where o.orderId = :orderId",
                Order.class)
            .setParameter("orderId", orderId);
    }
}
```

FILE: GetOrder.jpql | JpqlQuery
```jpql
select new org.mybatis.jpetstore.domain.Order(
o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState,
o.billToFirstName, o.billToLastName, o.billZip,
o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState,
o.shipToFirstName, o.shipToLastName, o.shipZip,
o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale,
o.orderDate, o.orderId, o.totalPrice, o.username, s.status)
from Order o
inner join OrderStatus s on o.orderId = s.orderId
where o.orderId = :orderId
```

FILE: GetOrdersByUsernameQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetOrdersByUsernameQuery {

    public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
        return em.createQuery(
                "select new org.mybatis.jpetstore.domain.Order("
                + "o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState, "
                + "o.billToFirstName, o.billToLastName, o.billZip, "
                + "o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState, "
                + "o.shipToFirstName, o.shipToLastName, o.shipZip, "
                + "o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale, "
                + "o.orderDate, o.orderId, o.totalPrice, o.username, s.status) "
                + "from Order o "
                + "inner join OrderStatus s on o.orderId = s.orderId "
                + "where o.username = :username "
                + "order by o.orderDate",
                Order.class)
            .setParameter("username", username);
    }
}
```

FILE: GetOrdersByUsername.jpql | JpqlQuery
```jpql
select new org.mybatis.jpetstore.domain.Order(
o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState,
o.billToFirstName, o.billToLastName, o.billZip,
o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState,
o.shipToFirstName, o.shipToLastName, o.shipZip,
o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale,
o.orderDate, o.orderId, o.totalPrice, o.username, s.status)
from Order o
inner join OrderStatus s on o.orderId = s.orderId
where o.username = :username
order by o.orderDate
```

FILE: GetProductQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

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
package org.mybatis.jpetstore.domain;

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
package org.mybatis.jpetstore.domain;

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

FILE: GetSequenceQuery.java | JavaQuery
```java
package org.mybatis.jpetstore.domain;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetSequenceQuery {

    public static TypedQuery<Sequence> getSequence(EntityManager em, String name) {
        return em.createQuery(
                "select s from Sequence s where s.name = :name",
                Sequence.class)
            .setParameter("name", name);
    }
}
```

FILE: GetSequence.jpql | JpqlQuery
```jpql
select s from Sequence s where s.name = :name
```

REPORT:

```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the e-mail address of the user's account; it was ignored.",
    "The interface supplied a system prompt with environment details (working directory, platform, shell, OS version, current date), the model name, and general instructions on time estimates and file handling; only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of Hibernate ORM, MyBatis and the SQL Server driver only.",
    "Account: the source reads the user name from SIGNON.USERNAME, which may differ in case from ACCOUNT.USERID under the case-insensitive collation. Therefore signon is the primary table of the entity, and account and profile are secondary tables with mandatory rows (inner joins). The filter on ACCOUNT.USERID becomes a filter on signon.username, which the join makes equal.",
    "Account.bannerName is a read-only @Formula over profile and bannerdata, because bannerdata is not joined by the key of the account. The added entity BannerData supplies the inner join that drops accounts without a bannerdata row.",
    "Account.listOption and Account.bannerOption: the nullable int columns are read through the added converter IntegerBooleanConverter; NULL and 0 are false, any other value is true, as with MyBatis and the driver.",
    "Item.supplierId and Item.quantity are held as Integer and their getters return 0 for NULL, because MyBatis leaves a primitive property at its default when the column is NULL.",
    "Category.categoryId, Product.productId and Item.itemId: the source setters trim the value and MyBatis calls them. Hibernate fills the fields directly, so the getters trim as well. The caller is assumed to read the rows through the getters.",
    "Item.quantity is mapped through inventory as an optional secondary table, so getItemListByProduct also fills the quantity, which the source leaves at 0 there; that field is not in its compared list. getItem keeps the inner join to inventory through the added entity Inventory.",
    "Order.status: orderstatus may hold several rows per order and the source returns one row for each. One managed entity per order id could not carry different statuses, so getOrder and getOrdersByUsername use a JPQL constructor expression that returns a new, unmanaged Order instance per joined row. Order.status is therefore @Transient, and the entity OrderStatus was added.",
    "Order.orderDate stays a LocalDateTime over the date column and is read as midnight of that day.",
    "getOrdersByUsername orders by the order date only, as the source does; the order among equal dates is undefined in both versions.",
    "getInventoryQuantity passes Object[].class to createQuery, because Hibernate would otherwise return a single selected value as a bare Integer instead of the Object[] the caller expects.",
    "getSequence is in the input but not in the list of called queries; it was translated with the one parameter its SQL uses, name (a string), in place of the Sequence object of the mapper method.",
    "The mapper interfaces declare insert and update methods, but the XML files hold no statements for them, so they were not translated.",
    "The classes Cart and CartItem are not in the input. The members that need them were left out so that the code compiles: the constructor LineItem(int, CartItem), Order.initOrder(Account, Cart) and Order.addLineItem(CartItem).",
    "LineItem.item, LineItem.total and Order.lineItems are filled by no source query and are @Transient.",
    "The MyBatis <cache /> elements were not translated, since the caller sets the shared cache mode to NONE.",
    "The query classes are in the package of the entity classes, org.mybatis.jpetstore.domain. The converter is given the role JavaEntity, as no other role fits it.",
    "The tables supplier and the unread columns are not mapped as entities of their own, because no input class or query uses them."
  ]
}
```