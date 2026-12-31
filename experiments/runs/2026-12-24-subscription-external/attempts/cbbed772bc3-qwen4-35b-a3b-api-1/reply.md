FILE: Account.java | JavaEntity

```java
package Shop;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

/**
 * The Class Account.  The source query of this entity joins ACCOUNT, SIGNON,
 * PROFILE and BANNERDATA; the columns of PROFILE and BANNERDATA are reached
 * through the read only associations below, the column SIGNON.USERNAME is
 * ACCOUNT.USERID itself.
 */
@Entity
@Table(name = "account", schema = "{{schema}}")
public class Account implements Serializable {

    private static final long serialVersionUID = 8751282105532159742L;

    /** SIGNON.USERNAME equals ACCOUNT.USERID, so the user id is the user name. */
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

    /** PROFILE.USERID = ACCOUNT.USERID, read only, replaces the inner join on PROFILE. */
    @OneToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "userid", referencedColumnName = "userid", insertable = false, updatable = false)
    private Profile profile;

    /** Not a column of the account table and not read by any query, kept for the shape of the class. */
    @Transient
    private String password;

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

    public Profile getProfile() {
        return profile;
    }

    public void setProfile(Profile profile) {
        this.profile = profile;
    }

    /** PROFILE.LANGPREF. */
    public String getLanguagePreference() {
        return profile == null ? null : profile.getLangpref();
    }

    /** PROFILE.FAVCATEGORY. */
    public String getFavouriteCategoryId() {
        return profile == null ? null : profile.getFavcategory();
    }

    /** PROFILE.MYLISTOPT, a non zero value means true. */
    public boolean isListOption() {
        return profile != null && profile.getMylistopt() != null && profile.getMylistopt().intValue() != 0;
    }

    /** PROFILE.BANNEROPT, a non zero value means true. */
    public boolean isBannerOption() {
        return profile != null && profile.getBanneropt() != null && profile.getBanneropt().intValue() != 0;
    }

    /** BANNERDATA.BANNERNAME. */
    public String getBannerName() {
        return profile == null || profile.getBannerdata() == null ? null : profile.getBannerdata().getBannername();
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
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

/**
 * The Class Item.  The source queries join ITEM, PRODUCT and (for getItem)
 * INVENTORY; those columns are reached through the read only associations.
 */
@Entity
@Table(name = "item", schema = "{{schema}}")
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

    /** ITEM.PRODUCTID = PRODUCT.PRODUCTID, read only. */
    @OneToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "productid", referencedColumnName = "productid", insertable = false, updatable = false)
    private Product product;

    /** INVENTORY.ITEMID = ITEM.ITEMID, read only, gives the quantity. */
    @OneToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "itemid", referencedColumnName = "itemid", insertable = false, updatable = false)
    private Inventory inventory;

    public String getItemId() {
        return itemId;
    }

    public void setItemId(String itemId) {
        this.itemId = itemId == null ? null : itemId.trim();
    }

    /** INVENTORY.QTY. */
    public int getQuantity() {
        return inventory == null ? 0 : inventory.getQty();
    }

    /** Not a column of the item table, the quantity comes from INVENTORY.QTY. */
    public void setQuantity(int quantity) {
        // no mapped field to set: the quantity is read from the inventory row.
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

    public Inventory getInventory() {
        return inventory;
    }

    public void setInventory(Inventory inventory) {
        this.inventory = inventory;
    }

    @Override
    public String toString() {
        return "(" + getItemId() + "-" + getProduct().getProductId() + ")";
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

/**
 * The inventory row of an item; not a class of the input, it exists so that
 * the quantity of an item can be read through a mapping.
 */
@Entity
@Table(name = "inventory", schema = "{{schema}}")
public class Inventory implements Serializable {

    private static final long serialVersionUID = 1L;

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

FILE: Signon.java | JavaEntity

```java
package Shop;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * The signon row of an account; not a class of the input, it exists for the
 * password test of the account query.
 */
@Entity
@Table(name = "signon", schema = "{{schema}}")
public class Signon implements Serializable {

    private static final long serialVersionUID = 1L;

    @Id
    @Column(name = "username")
    private String username;

    @Column(name = "password")
    private String password;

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

}
```

FILE: Profile.java | JavaEntity

```java
package Shop;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

/**
 * The profile row of an account; not a class of the input, it exists so that
 * the language preference, the favourite category, the list option, the banner
 * option and the banner name of an account can be read.
 */
@Entity
@Table(name = "profile", schema = "{{schema}}")
public class Profile implements Serializable {

    private static final long serialVersionUID = 1L;

    @Id
    @Column(name = "userid")
    private String userid;

    @Column(name = "langpref")
    private String langpref;

    @Column(name = "favcategory")
    private String favcategory;

    @Column(name = "mylistopt")
    private Integer mylistopt;

    @Column(name = "banneropt")
    private Integer banneropt;

    /** PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY, read only. */
    @OneToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "favcategory", referencedColumnName = "favcategory", insertable = false, updatable = false)
    private BannerData bannerdata;

    public String getUserid() {
        return userid;
    }

    public void setUserid(String userid) {
        this.userid = userid;
    }

    public String getLangpref() {
        return langpref;
    }

    public void setLangpref(String langpref) {
        this.langpref = langpref;
    }

    public String getFavcategory() {
        return favcategory;
    }

    public void setFavcategory(String favcategory) {
        this.favcategory = favcategory;
    }

    public Integer getMylistopt() {
        return mylistopt;
    }

    public void setMylistopt(Integer mylistopt) {
        this.mylistopt = mylistopt;
    }

    public Integer getBanneropt() {
        return banneropt;
    }

    public void setBanneropt(Integer banneropt) {
        this.banneropt = banneropt;
    }

    public BannerData getBannerdata() {
        return bannerdata;
    }

    public void setBannerdata(BannerData bannerdata) {
        this.bannerdata = bannerdata;
    }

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

/**
 * The banner data of a category; not a class of the input, it exists so that
 * the banner name of an account can be read.
 */
@Entity
@Table(name = "bannerdata", schema = "{{schema}}")
public class BannerData implements Serializable {

    private static final long serialVersionUID = 1L;

    @Id
    @Column(name = "favcategory")
    private String favcategory;

    @Column(name = "bannername")
    private String bannername;

    public String getFavcategory() {
        return favcategory;
    }

    public void setFavcategory(String favcategory) {
        this.favcategory = favcategory;
    }

    public String getBannername() {
        return bannername;
    }

    public void setBannername(String bannername) {
        this.bannername = bannername;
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

    /** The column PRODUCT.CATEGORY holds the category id. */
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

/**
 * The Class LineItem.
 */
@Entity
@Table(name = "lineitem", schema = "{{schema}}")
@IdClass(LineItemId.class)
public class LineItem implements Serializable {

    private static final long serialVersionUID = 6804536240033522156L;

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

/**
 * The primary key of LineItem.
 */
public class LineItemId implements Serializable {

    private static final long serialVersionUID = 1L;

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
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof LineItemId)) {
            return false;
        }
        LineItemId otherId = (LineItemId) other;
        return orderId == otherId.orderId && lineNumber == otherId.lineNumber;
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
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

/**
 * The Class Order.  The status column of the source queries comes from
 * ORDERSTATUS, joined on the order id alone; the status is therefore read
 * through the orderStatuses association.
 */
@Entity
@Table(name = "orders", schema = "{{schema}}")
public class Order implements Serializable {

    private static final long serialVersionUID = 6321792448424424931L;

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

    /** ORDERSTATUS.ORDERID = ORDERS.ORDERID, read only. */
    @OneToMany
    @JoinColumn(name = "orderid", referencedColumnName = "orderid", insertable = false, updatable = false)
    private List<OrderStatus> orderStatuses = new ArrayList<>();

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

    public List<OrderStatus> getOrderStatuses() {
        return orderStatuses;
    }

    public void setOrderStatuses(List<OrderStatus> orderStatuses) {
        this.orderStatuses = orderStatuses;
    }

    /** ORDERSTATUS.STATUS of the first status row of the order. */
    public String getStatus() {
        if (orderStatuses == null || orderStatuses.isEmpty()) {
            return null;
        }
        return orderStatuses.get(0).getStatus();
    }

    public void setStatus(String status) {
        if (orderStatuses != null && !orderStatuses.isEmpty()) {
            orderStatuses.get(0).setStatus(status);
        }
    }

    public void setLineItems(List<LineItem> lineItems) {
        this.lineItems = lineItems;
    }

    public List<LineItem> getLineItems() {
        return lineItems;
    }

    public String getFormattedOrderDate() {
        return orderDate == null ? null : orderDate.format(ORDER_DATE_FORMATTER);
    }

    private static final DateTimeFormatter ORDER_DATE_FORMATTER = DateTimeFormatter.ofPattern("yyyy/MM/dd HH:mm:ss");

}
```

FILE: OrderStatus.java | JavaEntity

```java
package Shop;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

/**
 * The status row of an order; not a class of the input, it exists so that the
 * status of an order can be read.  The column TIMESTAMP of the table is not
 * mapped: it is a keyword of T-SQL and no query reads it.
 */
@Entity
@Table(name = "orderstatus", schema = "{{schema}}")
@IdClass(OrderStatusId.class)
public class OrderStatus implements Serializable {

    private static final long serialVersionUID = 1L;

    @Id
    @Column(name = "orderid")
    private int orderId;

    @Id
    @Column(name = "linenum")
    private int lineNumber;

    @Column(name = "status")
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

    public String getStatus() {
        return status;
    }

    public void setStatus(String status) {
        this.status = status;
    }

}
```

FILE: OrderStatusId.java | JavaEntity

```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

/**
 * The primary key of OrderStatus.
 */
public class OrderStatusId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int orderId;
    private int lineNumber;

    public OrderStatusId() {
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
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof OrderStatusId)) {
            return false;
        }
        OrderStatusId otherId = (OrderStatusId) other;
        return orderId == otherId.orderId && lineNumber == otherId.lineNumber;
    }

    @Override
    public int hashCode() {
        return Objects.hash(orderId, lineNumber);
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

/**
 * The query getAccountByUsername of AccountMapper.
 */
public class GetAccountByUsername {

    private static final String JPQL = "SELECT a FROM Account a WHERE a.username = :username"
            + " AND a.profile IS NOT NULL AND a.profile.bannerdata IS NOT NULL";

    public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
        TypedQuery<Account> query = em.createQuery(JPQL, Account.class);
        query.setParameter("username", username);
        return query;
    }

}
```

FILE: getAccountByUsername.jpql | JpqlQuery

```
SELECT a FROM Account a WHERE a.username = :username AND a.profile IS NOT NULL AND a.profile.bannerdata IS NOT NULL
```

FILE: GetAccountByUsernameAndPassword.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * The query getAccountByUsernameAndPassword of AccountMapper.
 */
public class GetAccountByUsernameAndPassword {

    private static final String JPQL = "SELECT a FROM Account a WHERE a.username = :username"
            + " AND a.username IN (SELECT s.username FROM Signon s WHERE s.password = :password)"
            + " AND a.profile IS NOT NULL AND a.profile.bannerdata IS NOT NULL";

    public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username,
            String password) {
        TypedQuery<Account> query = em.createQuery(JPQL, Account.class);
        query.setParameter("username", username);
        query.setParameter("password", password);
        return query;
    }

}
```

FILE: getAccountByUsernameAndPassword.jpql | JpqlQuery

```
SELECT a FROM Account a WHERE a.username = :username AND a.username IN (SELECT s.username FROM Signon s WHERE s.password = :password) AND a.profile IS NOT NULL AND a.profile.bannerdata IS NOT NULL
```

FILE: GetCategory.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * The query getCategory of CategoryMapper.
 */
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

```
SELECT c FROM Category c WHERE c.categoryId = :categoryId
```

FILE: GetCategoryList.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * The query getCategoryList of CategoryMapper.
 */
public class GetCategoryList {

    private static final String JPQL = "SELECT c FROM Category c";

    public static TypedQuery<Category> getCategoryList(EntityManager em) {
        return em.createQuery(JPQL, Category.class);
    }

}
```

FILE: getCategoryList.jpql | JpqlQuery

```
SELECT c FROM Category c
```

FILE: GetItemListByProduct.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * The query getItemListByProduct of ItemMapper.
 */
public class GetItemListByProduct {

    private static final String JPQL = "SELECT i FROM Item i WHERE i.product.productId = :productId";

    public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
        TypedQuery<Item> query = em.createQuery(JPQL, Item.class);
        query.setParameter("productId", productId);
        return query;
    }

}
```

FILE: getItemListByProduct.jpql | JpqlQuery

```
SELECT i FROM Item i WHERE i.product.productId = :productId
```

FILE: GetItem.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * The query getItem of ItemMapper.  The test on the inventory replaces the
 * inner join on INVENTORY of the source query.
 */
public class GetItem {

    private static final String JPQL = "SELECT i FROM Item i WHERE i.itemId = :itemId AND i.inventory IS NOT NULL";

    public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
        TypedQuery<Item> query = em.createQuery(JPQL, Item.class);
        query.setParameter("itemId", itemId);
        return query;
    }

}
```

FILE: getItem.jpql | JpqlQuery

```
SELECT i FROM Item i WHERE i.itemId = :itemId AND i.inventory IS NOT NULL
```

FILE: GetInventoryQuantity.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

/**
 * The query getInventoryQuantity of ItemMapper.  It is a projection of one
 * column, so it is written as a native SQL query and each row comes back as an
 * Object array.
 */
public class GetInventoryQuantity {

    private static final String SQL = "SELECT qty AS value FROM {{schema}}.inventory WHERE itemid = :itemId";

    public static Query getInventoryQuantity(EntityManager em, String itemId) {
        Query query = em.createNativeQuery(SQL);
        query.setParameter("itemId", itemId);
        return query;
    }

}
```

FILE: GetInventoryQuantity.sql | SqlQuery

```
SELECT qty AS value FROM {{schema}}.inventory WHERE itemid = :itemId
```

FILE: GetLineItemsByOrderId.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * The query getLineItemsByOrderId of LineItemMapper.
 */
public class GetLineItemsByOrderId {

    private static final String JPQL = "SELECT li FROM LineItem li WHERE li.orderId = :orderId";

    public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
        TypedQuery<LineItem> query = em.createQuery(JPQL, LineItem.class);
        query.setParameter("orderId", orderId);
        return query;
    }

}
```

FILE: getLineItemsByOrderId.jpql | JpqlQuery

```
SELECT li FROM LineItem li WHERE li.orderId = :orderId
```

FILE: GetOrder.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * The query getOrder of OrderMapper.  The join on ORDERSTATUS replaces the
 * inner join of the source query.
 */
public class GetOrder {

    private static final String JPQL = "SELECT o FROM Order o JOIN o.orderStatuses os WHERE o.orderId = :orderId";

    public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
        TypedQuery<Order> query = em.createQuery(JPQL, Order.class);
        query.setParameter("orderId", orderId);
        return query;
    }

}
```

FILE: getOrder.jpql | JpqlQuery

```
SELECT o FROM Order o JOIN o.orderStatuses os WHERE o.orderId = :orderId
```

FILE: GetOrdersByUsername.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * The query getOrdersByUsername of OrderMapper.
 */
public class GetOrdersByUsername {

    private static final String JPQL = "SELECT o FROM Order o JOIN o.orderStatuses os WHERE o.username = :username"
            + " ORDER BY o.orderDate";

    public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
        TypedQuery<Order> query = em.createQuery(JPQL, Order.class);
        query.setParameter("username", username);
        return query;
    }

}
```

FILE: getOrdersByUsername.jpql | JpqlQuery

```
SELECT o FROM Order o JOIN o.orderStatuses os WHERE o.username = :username ORDER BY o.orderDate
```

FILE: GetProduct.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * The query getProduct of ProductMapper.
 */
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

```
SELECT p FROM Product p WHERE p.productId = :productId
```

FILE: GetProductListByCategory.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * The query getProductListByCategory of ProductMapper.
 */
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

```
SELECT p FROM Product p WHERE p.categoryId = :categoryId
```

FILE: SearchProductList.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * The query searchProductList of ProductMapper.  The caller passes the whole
 * like pattern in keywords, as the source query does.
 */
public class SearchProductList {

    private static final String JPQL = "SELECT p FROM Product p WHERE LOWER(p.name) LIKE :keywords";

    public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
        TypedQuery<Product> query = em.createQuery(JPQL, Product.class);
        query.setParameter("keywords", keywords);
        return query;
    }

}
```

FILE: searchProductList.jpql | JpqlQuery

```
SELECT p FROM Product p WHERE LOWER(p.name) LIKE :keywords
```

FILE: GetSequence.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * The query getSequence of SequenceMapper.  The source method takes the whole
 * Sequence, the query needs its name only.
 */
public class GetSequence {

    private static final String JPQL = "SELECT s FROM Sequence s WHERE s.name = :name";

    public static TypedQuery<Sequence> getSequence(EntityManager em, String name) {
        TypedQuery<Sequence> query = em.createQuery(JPQL, Sequence.class);
        query.setParameter("name", name);
        return query;
    }

}
```

FILE: getSequence.jpql | JpqlQuery

```
SELECT s FROM Sequence s WHERE s.name = :name
```

REPORT:

```json
{
  "model": "Claude Opus 4.5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All classes are put in the single package Shop, as the instruction for the package of the entity and query files states; the two input namespaces (domain and mapper) are merged because every file has to live in one package.",
    "The schema is written as the schema attribute of every @Table (name = \"table\", schema = \"{{schema}}\"), so that EclipseLink qualifies each table with the real schema.",
    "The input domain classes depend on Cart and CartItem, which are not part of the input; the members that need them (Order.initOrder, Order.addLineItem, the LineItem(CartItem) constructor) are dropped, the entities are pure data classes.",
    "Tables whose columns a query reads but for which the input has no class are mapped by new helper entities: Signon, Profile, BannerData, Inventory, OrderStatus (plus the id classes LineItemId and OrderStatusId). The supplier table has no query and no class, so it is not mapped.",
    "Account: because the source joins SIGNON on SIGNON.USERNAME = ACCOUNT.USERID, the property username is mapped to the column account.userid; languagePreference, favouriteCategoryId, listOption, bannerOption and bannerName are read through the read only association to Profile (and from there to BannerData), which replaces the inner joins on PROFILE and BANNERDATA.",
    "The inner joins on PROFILE and BANNERDATA are reproduced with the null tests 'a.profile IS NOT NULL AND a.profile.bannerdata IS NOT NULL' over the eagerly fetched (outer joined) associations, which excludes exactly the rows the inner joins exclude, because the joined columns are keys of their tables.",
    "Account.password is not a column of any table the account queries read and no caller reads it, so it is @Transient; the password test of getAccountByUsernameAndPassword uses a subquery on Signon instead of a second association on the same column userid, to avoid mapping one column twice.",
    "Item: the quantity of getItem comes from the eagerly fetched read only association to Inventory, and the inner join on INVENTORY of the source query is reproduced with 'i.inventory IS NOT NULL'; the inner join on PRODUCT is reproduced by the path i.product.productId, which is safe because ITEM.PRODUCTID is a foreign key to PRODUCT.",
    "Item.supplierId is kept as the primitive int of the input, mapped to the nullable column item.supplier; listPrice/unitCost are BigDecimal, as in the input.",
    "Order: the source joins ORDERSTATUS on the order id alone, so the translation joins the orderStatuses collection of Order (read only, joined on orderid) with an inner join, which reproduces the row filtering; Order.status returns the status of the first related row. The orderStatuses collection is left at the default lazy fetch and is read inside the entity manager of the query.",
    "The column orderstatus.timestamp is not mapped: it is a T-SQL keyword and no query reads it.",
    "Order.orderDate keeps the LocalDateTime type of the input although the column is of type date; EclipseLink reads it as a timestamp at midnight.",
    "getInventoryQuantity is written as a native SQL query (the single column projection has to come back as an Object array, which a JPQL scalar selection would not); the SQL text is given in GetInventoryQuantity.sql and repeated in the query class, with the named parameter itemId.",
    "searchProductList keeps the semantics of the source: the keywords parameter is used as the whole LIKE pattern, only the column name is lower cased with the JPQL LOWER function.",
    "The non selecting methods of the mapper interfaces (insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, insertOrder, insertOrderStatus, insertLineItem, updateInventoryQuantity, updateSequence) have no query to translate and are omitted; getSequence of SequenceMapper is translated although it is not in the list of queries the caller runs.",
    "The query classes are named with an initial capital (GetOrder.java holding the class GetOrder) because a Java file name must equal its public class name, while the static method inside keeps the exact name of the source query (getOrder), and the JPQL file is named after the method.",
    "The @Transient members kept from the input classes (Order.lineItems, LineItem.item, LineItem.total) are not mapped and are no longer recalculated, since no mapped field feeds them in this translation."
  ]
}
```