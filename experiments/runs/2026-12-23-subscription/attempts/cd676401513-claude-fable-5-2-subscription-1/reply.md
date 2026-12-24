FILE: Account.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.io.Serializable;

/**
 * The Class Account. Mapped to the table account; the values of the tables signon, profile and bannerdata are
 * filled by the account queries, which join the entities Signon, Profile and BannerData.
 */
@Entity
@Table(name = "account", schema = "{{schema}}")
public class Account implements Serializable {

  private static final long serialVersionUID = 8751282105532159742L;

  @Id
  @Column(name = "userid")
  private String username;

  @Transient
  private String password;

  @Column(name = "email", nullable = false)
  private String email;

  @Column(name = "firstname", nullable = false)
  private String firstName;

  @Column(name = "lastname", nullable = false)
  private String lastName;

  @Column(name = "status")
  private String status;

  @Column(name = "addr1", nullable = false)
  private String address1;

  @Column(name = "addr2")
  private String address2;

  @Column(name = "city", nullable = false)
  private String city;

  @Column(name = "state", nullable = false)
  private String state;

  @Column(name = "zip", nullable = false)
  private String zip;

  @Column(name = "country", nullable = false)
  private String country;

  @Column(name = "phone", nullable = false)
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

  /**
   * Used by the account queries (select new): one instance per joined row.
   */
  public Account(String username, String email, String firstName, String lastName, String status, String address1,
      String address2, String city, String state, String zip, String country, String phone,
      String languagePreference, String favouriteCategoryId, Integer listOption, Integer bannerOption,
      String bannerName) {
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

FILE: Signon.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * The table signon, joined by the account queries.
 */
@Entity
@Table(name = "signon", schema = "{{schema}}")
public class Signon implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "username")
  private String username;

  @Column(name = "password", nullable = false)
  private String password;

  public Signon() {
  }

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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * The table profile, joined by the account queries.
 */
@Entity
@Table(name = "profile", schema = "{{schema}}")
public class Profile implements Serializable {

  private static final long serialVersionUID = 1L;

  @Id
  @Column(name = "userid")
  private String username;

  @Column(name = "langpref", nullable = false)
  private String languagePreference;

  @Column(name = "favcategory")
  private String favouriteCategoryId;

  @Column(name = "mylistopt")
  private Integer listOption;

  @Column(name = "banneropt")
  private Integer bannerOption;

  public Profile() {
  }

  public String getUsername() {
    return username;
  }

  public void setUsername(String username) {
    this.username = username;
  }

  public String getLanguagePreference() {
    return languagePreference;
  }

  public void setLanguagePreference(String languagePreference) {
    this.languagePreference = languagePreference;
  }

  public String getFavouriteCategoryId() {
    return favouriteCategoryId;
  }

  public void setFavouriteCategoryId(String favouriteCategoryId) {
    this.favouriteCategoryId = favouriteCategoryId;
  }

  public Integer getListOption() {
    return listOption;
  }

  public void setListOption(Integer listOption) {
    this.listOption = listOption;
  }

  public Integer getBannerOption() {
    return bannerOption;
  }

  public void setBannerOption(Integer bannerOption) {
    this.bannerOption = bannerOption;
  }

}
```

FILE: BannerData.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * The table bannerdata, joined by the account queries.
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

  public BannerData() {
  }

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
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.PostLoad;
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

  public Category() {
  }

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

  /**
   * The source sets the identifier through setCategoryId, which trims it; the field access of Hibernate does not
   * call the setter, so the same trimming is applied after the load.
   */
  @PostLoad
  private void trimCategoryId() {
    if (categoryId != null) {
      categoryId = categoryId.trim();
    }
  }

  @Override
  public String toString() {
    return getCategoryId();
  }

}
```

FILE: Product.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.PostLoad;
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

  public Product() {
  }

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

  /**
   * The source sets the identifier through setProductId, which trims it; the field access of Hibernate does not
   * call the setter, so the same trimming is applied after the load.
   */
  @PostLoad
  private void trimProductId() {
    if (productId != null) {
      productId = productId.trim();
    }
  }

  @Override
  public String toString() {
    return getName();
  }

}
```

FILE: Item.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.PostLoad;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.io.Serializable;
import java.math.BigDecimal;

/**
 * The Class Item. Mapped to the table item; the product and the quantity are filled by the item queries, which
 * join the entities Product and Inventory.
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

  /** Nullable column: kept as Integer in the field, read as int (null is 0) through the getter. */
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

  /** The foreign key column item.productid, used to join the product. */
  @Column(name = "productid", nullable = false)
  private String productId;

  @Transient
  private Product product;

  @Transient
  private int quantity;

  public Item() {
  }

  /**
   * Used by getItemListByProduct (select new): one instance per joined row, with the nested product.
   */
  public Item(String itemId, BigDecimal listPrice, BigDecimal unitCost, Integer supplierId, String productId,
      String productName, String productDescription, String productCategoryId, String status, String attribute1,
      String attribute2, String attribute3, String attribute4, String attribute5) {
    if (itemId != null) {
      setItemId(itemId);
    }
    this.listPrice = listPrice;
    this.unitCost = unitCost;
    this.supplierId = supplierId == null ? 0 : supplierId;
    this.productId = productId;
    if (productId != null || productName != null || productDescription != null || productCategoryId != null) {
      Product joinedProduct = new Product();
      if (productId != null) {
        joinedProduct.setProductId(productId);
      }
      if (productName != null) {
        joinedProduct.setName(productName);
      }
      if (productDescription != null) {
        joinedProduct.setDescription(productDescription);
      }
      if (productCategoryId != null) {
        joinedProduct.setCategoryId(productCategoryId);
      }
      this.product = joinedProduct;
    }
    this.status = status;
    this.attribute1 = attribute1;
    this.attribute2 = attribute2;
    this.attribute3 = attribute3;
    this.attribute4 = attribute4;
    this.attribute5 = attribute5;
  }

  /**
   * Used by getItem (select new): as above, with the quantity of the inventory.
   */
  public Item(String itemId, BigDecimal listPrice, BigDecimal unitCost, Integer supplierId, String productId,
      String productName, String productDescription, String productCategoryId, String status, String attribute1,
      String attribute2, String attribute3, String attribute4, String attribute5, Integer quantity) {
    this(itemId, listPrice, unitCost, supplierId, productId, productName, productDescription, productCategoryId,
        status, attribute1, attribute2, attribute3, attribute4, attribute5);
    this.quantity = quantity == null ? 0 : quantity;
  }

  public String getItemId() {
    return itemId;
  }

  public void setItemId(String itemId) {
    this.itemId = itemId.trim();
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

  public String getProductId() {
    return productId;
  }

  public void setProductId(String productId) {
    this.productId = productId;
  }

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

  /**
   * The source sets the identifier through setItemId, which trims it; the same is applied when the entity is
   * loaded as a whole.
   */
  @PostLoad
  private void trimItemId() {
    if (itemId != null) {
      itemId = itemId.trim();
    }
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * The table inventory, read by getInventoryQuantity and joined by getItem.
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

  public Inventory() {
  }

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
import java.util.List;

/**
 * The Class Order. Mapped to the table orders; the status is filled by the order queries, which join the entity
 * OrderStatus and return one instance per joined row.
 */
@Entity
@Table(name = "orders", schema = "{{schema}}")
public class Order implements Serializable {

  private static final long serialVersionUID = 6321792448424424931L;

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

  /**
   * Used by the order queries (select new): one instance per joined row of orders and orderstatus.
   */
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
    this.orderId = orderId == null ? 0 : orderId;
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

/**
 * The table orderstatus, joined by the order queries.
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

  public OrderStatus() {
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
package Shop;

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
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAccountByUsernameQuery {

    public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
        return em.createQuery(
                "select new Shop.Account(s.username, a.email, a.firstName, a.lastName, a.status, "
                + "a.address1, a.address2, a.city, a.state, a.zip, a.country, a.phone, "
                + "p.languagePreference, p.favouriteCategoryId, p.listOption, p.bannerOption, b.bannerName) "
                + "from Account a "
                + "join Signon s on s.username = a.username "
                + "join Profile p on p.username = a.username "
                + "join BannerData b on p.favouriteCategoryId = b.favouriteCategoryId "
                + "where a.username = :username",
                Account.class)
            .setParameter("username", username);
    }
}
```

FILE: GetAccountByUsername.jpql | JpqlQuery
```jpql
select new Shop.Account(s.username, a.email, a.firstName, a.lastName, a.status, a.address1, a.address2, a.city, a.state, a.zip, a.country, a.phone, p.languagePreference, p.favouriteCategoryId, p.listOption, p.bannerOption, b.bannerName)
from Account a
join Signon s on s.username = a.username
join Profile p on p.username = a.username
join BannerData b on p.favouriteCategoryId = b.favouriteCategoryId
where a.username = :username
```

FILE: GetAccountByUsernameAndPasswordQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetAccountByUsernameAndPasswordQuery {

    public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username,
            String password) {
        return em.createQuery(
                "select new Shop.Account(s.username, a.email, a.firstName, a.lastName, a.status, "
                + "a.address1, a.address2, a.city, a.state, a.zip, a.country, a.phone, "
                + "p.languagePreference, p.favouriteCategoryId, p.listOption, p.bannerOption, b.bannerName) "
                + "from Account a "
                + "join Signon s on s.username = a.username "
                + "join Profile p on p.username = a.username "
                + "join BannerData b on p.favouriteCategoryId = b.favouriteCategoryId "
                + "where a.username = :username and s.password = :password",
                Account.class)
            .setParameter("username", username)
            .setParameter("password", password);
    }
}
```

FILE: GetAccountByUsernameAndPassword.jpql | JpqlQuery
```jpql
select new Shop.Account(s.username, a.email, a.firstName, a.lastName, a.status, a.address1, a.address2, a.city, a.state, a.zip, a.country, a.phone, p.languagePreference, p.favouriteCategoryId, p.listOption, p.bannerOption, b.bannerName)
from Account a
join Signon s on s.username = a.username
join Profile p on p.username = a.username
join BannerData b on p.favouriteCategoryId = b.favouriteCategoryId
where a.username = :username and s.password = :password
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
        return em.createQuery(
                "select c from Category c",
                Category.class);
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
                "select new Shop.Item(i.itemId, i.listPrice, i.unitCost, i.supplierId, i.productId, "
                + "p.name, p.description, p.categoryId, i.status, "
                + "i.attribute1, i.attribute2, i.attribute3, i.attribute4, i.attribute5) "
                + "from Item i "
                + "join Product p on p.productId = i.productId "
                + "where i.productId = :productId",
                Item.class)
            .setParameter("productId", productId);
    }
}
```

FILE: GetItemListByProduct.jpql | JpqlQuery
```jpql
select new Shop.Item(i.itemId, i.listPrice, i.unitCost, i.supplierId, i.productId, p.name, p.description, p.categoryId, i.status, i.attribute1, i.attribute2, i.attribute3, i.attribute4, i.attribute5)
from Item i
join Product p on p.productId = i.productId
where i.productId = :productId
```

FILE: GetItemQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetItemQuery {

    public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
        return em.createQuery(
                "select new Shop.Item(i.itemId, i.listPrice, i.unitCost, i.supplierId, i.productId, "
                + "p.name, p.description, p.categoryId, i.status, "
                + "i.attribute1, i.attribute2, i.attribute3, i.attribute4, i.attribute5, v.quantity) "
                + "from Item i "
                + "join Inventory v on i.itemId = v.itemId "
                + "join Product p on p.productId = i.productId "
                + "where i.itemId = :itemId",
                Item.class)
            .setParameter("itemId", itemId);
    }
}
```

FILE: GetItem.jpql | JpqlQuery
```jpql
select new Shop.Item(i.itemId, i.listPrice, i.unitCost, i.supplierId, i.productId, p.name, p.description, p.categoryId, i.status, i.attribute1, i.attribute2, i.attribute3, i.attribute4, i.attribute5, v.quantity)
from Item i
join Inventory v on i.itemId = v.itemId
join Product p on p.productId = i.productId
where i.itemId = :itemId
```

FILE: GetInventoryQuantityQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetInventoryQuantityQuery {

    public static Query getInventoryQuantity(EntityManager em, String itemId) {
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
                "select new Shop.Order(o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState, "
                + "o.billToFirstName, o.billToLastName, o.billZip, "
                + "o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState, "
                + "o.shipToFirstName, o.shipToLastName, o.shipZip, "
                + "o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale, o.orderDate, o.orderId, "
                + "o.totalPrice, o.username, s.status) "
                + "from Order o "
                + "join OrderStatus s on o.orderId = s.orderId "
                + "where o.orderId = :orderId",
                Order.class)
            .setParameter("orderId", orderId);
    }
}
```

FILE: GetOrder.jpql | JpqlQuery
```jpql
select new Shop.Order(o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState, o.billToFirstName, o.billToLastName, o.billZip, o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState, o.shipToFirstName, o.shipToLastName, o.shipZip, o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale, o.orderDate, o.orderId, o.totalPrice, o.username, s.status)
from Order o
join OrderStatus s on o.orderId = s.orderId
where o.orderId = :orderId
```

FILE: GetOrdersByUsernameQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetOrdersByUsernameQuery {

    public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
        return em.createQuery(
                "select new Shop.Order(o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState, "
                + "o.billToFirstName, o.billToLastName, o.billZip, "
                + "o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState, "
                + "o.shipToFirstName, o.shipToLastName, o.shipZip, "
                + "o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale, o.orderDate, o.orderId, "
                + "o.totalPrice, o.username, s.status) "
                + "from Order o "
                + "join OrderStatus s on o.orderId = s.orderId "
                + "where o.username = :username "
                + "order by o.orderDate",
                Order.class)
            .setParameter("username", username);
    }
}
```

FILE: GetOrdersByUsername.jpql | JpqlQuery
```jpql
select new Shop.Order(o.billAddress1, o.billAddress2, o.billCity, o.billCountry, o.billState, o.billToFirstName, o.billToLastName, o.billZip, o.shipAddress1, o.shipAddress2, o.shipCity, o.shipCountry, o.shipState, o.shipToFirstName, o.shipToLastName, o.shipZip, o.cardType, o.courier, o.creditCard, o.expiryDate, o.locale, o.orderDate, o.orderId, o.totalPrice, o.username, s.status)
from Order o
join OrderStatus s on o.orderId = s.orderId
where o.username = :username
order by o.orderDate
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

FILE: GetSequenceQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetSequenceQuery {

    public static TypedQuery<Sequence> getSequence(EntityManager em, Sequence sequence) {
        return em.createQuery(
                "select s from Sequence s where s.name = :name",
                Sequence.class)
            .setParameter("name", sequence.getName());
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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder with the e-mail address of the user account; it was ignored and is not repeated here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); it was ignored, except that the model name is the one reported above."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on what I know of Hibernate ORM 7 and MyBatis 3.5.",
    "All classes are in package Shop, as the task text names it, although the input uses org.mybatis.jpetstore.domain and org.mybatis.jpetstore.mapper. The select new expressions use the fully qualified names Shop.Account, Shop.Item and Shop.Order.",
    "The six queries that join several tables (both account queries, both item queries, both order queries) are written as JPQL constructor expressions (select new). Each row is a new, unmanaged instance of the entity class, as MyBatis builds one object per row. This keeps SIGNON.USERNAME as the returned username and keeps one Order per ORDERSTATUS row.",
    "The properties filled from joined tables are @Transient on the base entity: Account.password, favouriteCategoryId, languagePreference, listOption, bannerOption, bannerName; Item.product and quantity; Order.status and lineItems; LineItem.item and total.",
    "Entity classes that the input does not have were added so the joins can be written in JPQL: Signon, Profile, BannerData, Inventory and OrderStatus. The table supplier is used by no query and is not mapped.",
    "Item gained a mapped property productId (column item.productid) for the join to Product. The nested Item.product is built in the Item constructor from the selected columns, as MyBatis does for the \"product.*\" columns.",
    "MyBatis leaves a property at its default when the column is NULL. This is reproduced: profile.mylistopt and profile.banneropt become boolean (NULL is false, non-zero is true, as the driver's getBoolean does), and item.supplier NULL becomes 0. The field Item.supplierId is an Integer; its getter and setter keep int.",
    "The setters Category.setCategoryId, Product.setProductId and Item.setItemId trim the value, and MyBatis fills objects through setters. For entities loaded whole, a @PostLoad method applies the same trim to the identifier field; for select new rows the constructor calls the setter. This assumes no flush happens, which holds because the caller begins no transaction.",
    "Order.orderDate stays LocalDateTime over the date column orderdate; the value read is the date at 00:00, the same as MyBatis reads.",
    "The members that depend on Cart and CartItem were removed because those classes are not part of the input and the files would not compile: the constructor LineItem(int, CartItem), Order.initOrder(Account, Cart) and Order.addLineItem(CartItem).",
    "getInventoryQuantity uses em.createQuery(jpql, Object[].class), not em.createQuery(jpql), and is returned as Query. With a single select item the untyped form would return a bare Integer per row; this form returns an Object[] of length 1, as the task describes.",
    "getOrdersByUsername orders by orderDate only, as the source does; rows with the same order date have no defined order in the source either.",
    "getSequence was translated although the caller does not list it. It takes the Sequence object of the mapper method and binds its name to :name.",
    "The mapper methods without a statement in the given XML files (insertAccount, insertProfile, insertSignon, updateAccount, updateProfile, updateSignon, updateInventoryQuantity, insertLineItem, insertOrder, insertOrderStatus, updateSequence) were not translated. The mapper interfaces and XML files are represented by the query classes.",
    "Table and column names are written in lower case as in the DDL; the database collation is case-insensitive. The column orderstatus.timestamp is mapped quoted.",
    "The MyBatis <cache/> elements have no counterpart; the caller's shared cache mode is NONE."
  ]
}
```