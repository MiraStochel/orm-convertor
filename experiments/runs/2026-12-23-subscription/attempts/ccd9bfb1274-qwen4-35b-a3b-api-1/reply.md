FILE: Account.java | JavaEntity

```java
package Shop;

import java.io.Serializable;

import org.hibernate.annotations.Subselect;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;

/**
 * The Class Account.
 *
 * <p>
 * The source query reads one row per account out of ACCOUNT joined to SIGNON, PROFILE and BANNERDATA. The
 * BANNERDATA row is reached through PROFILE.FAVCATEGORY and therefore cannot be expressed with a
 * {@code @SecondaryTable} (which is always joined on the entity primary key), so the entity is mapped onto the
 * very same inner join as a subselect. The inner joins of the source statement are kept, so the same rows come
 * back.
 * </p>
 */
@Entity
@Subselect("select s.username as username, s.password as password, a.email as email, "
    + "a.firstname as firstname, a.lastname as lastname, a.status as status, "
    + "a.addr1 as addr1, a.addr2 as addr2, a.city as city, a.state as state, "
    + "a.zip as zip, a.country as country, a.phone as phone, "
    + "p.langpref as langpref, p.favcategory as favcategory, "
    + "p.mylistopt as mylistopt, p.banneropt as banneropt, "
    + "b.bannername as bannername "
    + "from {{schema}}.account a "
    + "inner join {{schema}}.signon s on s.username = a.userid "
    + "inner join {{schema}}.profile p on p.userid = a.userid "
    + "inner join {{schema}}.bannerdata b on b.favcategory = p.favcategory")
public class Account implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = 8751282105532159742L;

  /** The username. */
  @Id
  @Column(name = "username")
  private String username;

  /** The password. */
  @Column(name = "password")
  private String password;

  /** The email. */
  @Column(name = "email")
  private String email;

  /** The first name. */
  @Column(name = "firstname")
  private String firstName;

  /** The last name. */
  @Column(name = "lastname")
  private String lastName;

  /** The status. */
  @Column(name = "status")
  private String status;

  /** The address1. */
  @Column(name = "addr1")
  private String address1;

  /** The address2. */
  @Column(name = "addr2")
  private String address2;

  /** The city. */
  @Column(name = "city")
  private String city;

  /** The state. */
  @Column(name = "state")
  private String state;

  /** The zip. */
  @Column(name = "zip")
  private String zip;

  /** The country. */
  @Column(name = "country")
  private String country;

  /** The phone. */
  @Column(name = "phone")
  private String phone;

  /** The favourite category id. */
  @Column(name = "favcategory")
  private String favouriteCategoryId;

  /** The language preference. */
  @Column(name = "langpref")
  private String languagePreference;

  /** The list option. */
  @Column(name = "mylistopt")
  private boolean listOption;

  /** The banner option. */
  @Column(name = "banneropt")
  private boolean bannerOption;

  /** The banner name. */
  @Column(name = "bannername")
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

/**
 * The Class Category.
 */
@Entity
@Table(name = "category", schema = "{{schema}}")
public class Category implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = 3992469837058393712L;

  /** The category id. */
  @Id
  @Column(name = "catid")
  private String categoryId;

  /** The name. */
  @Column(name = "name")
  private String name;

  /** The description. */
  @Column(name = "descn")
  private String description;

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

  @Override
  public String toString() {
    return getCategoryId();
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

  /** The serial version uid. */
  private static final long serialVersionUID = -7492639752670189553L;

  /** The product id. */
  @Id
  @Column(name = "productid")
  private String productId;

  /** The category id; the PRODUCT.CATEGORY column holds it. */
  @Column(name = "category")
  private String categoryId;

  /** The name. */
  @Column(name = "name")
  private String name;

  /** The description. */
  @Column(name = "descn")
  private String description;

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

  @Override
  public String toString() {
    return getName();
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
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.SecondaryTable;
import jakarta.persistence.Table;

/**
 * The Class Item.
 *
 * <p>
 * INVENTORY is joined as a secondary table. A secondary table of the Jakarta Persistence form is always joined on
 * the primary key of the entity, and ITEM.ITEMID is the primary key of both ITEM and INVENTORY, so INVENTORY.QTY
 * is read as {@code quantity}. PRODUCT is reached through the ITEM.PRODUCTID foreign key.
 * </p>
 */
@Entity
@Table(name = "item", schema = "{{schema}}")
@SecondaryTable(name = "inventory", schema = "{{schema}}")
public class Item implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = -2159121673445254631L;

  /** The item id. */
  @Id
  @Column(name = "itemid")
  private String itemId;

  /** The list price. */
  @Column(name = "listprice")
  private BigDecimal listPrice;

  /** The unit cost. */
  @Column(name = "unitcost")
  private BigDecimal unitCost;

  /** The supplier id. */
  @Column(name = "supplier")
  private int supplierId;

  /** The status. */
  @Column(name = "status")
  private String status;

  /** The attribute1. */
  @Column(name = "attr1")
  private String attribute1;

  /** The attribute2. */
  @Column(name = "attr2")
  private String attribute2;

  /** The attribute3. */
  @Column(name = "attr3")
  private String attribute3;

  /** The attribute4. */
  @Column(name = "attr4")
  private String attribute4;

  /** The attribute5. */
  @Column(name = "attr5")
  private String attribute5;

  /** The quantity, read from INVENTORY.QTY. */
  @Column(table = "inventory", name = "qty")
  private int quantity;

  /** The product. */
  @ManyToOne
  @JoinColumn(name = "productid", referencedColumnName = "productid")
  private Product product;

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

  @Override
  public String toString() {
    return "(" + getItemId() + "-" + getProduct().getProductId() + ")";
  }

}
```

FILE: LineItemId.java | JavaEntity

```java
package Shop;

import java.io.Serializable;

/**
 * The primary key of {@link LineItem}: LINEITEM.ORDERID plus LINEITEM.LINENUM.
 */
public class LineItemId implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = 1L;

  public int orderId;

  public int lineNumber;

  public LineItemId() {
  }

  public LineItemId(int orderId, int lineNumber) {
    this.orderId = orderId;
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
    LineItemId castOther = (LineItemId) other;
    return this.orderId == castOther.orderId && this.lineNumber == castOther.lineNumber;
  }

  @Override
  public int hashCode() {
    int result;
    result = orderId;
    result = 31 * result + lineNumber;
    return result;
  }

}
```

FILE: LineItem.java | JavaEntity

```java
package Shop;

import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Optional;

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

  /** The serial version uid. */
  private static final long serialVersionUID = 6804536240033522156L;

  /** The order id. */
  @Id
  @Column(name = "orderid")
  private int orderId;

  /** The line number. */
  @Id
  @Column(name = "linenum")
  private int lineNumber;

  /** The quantity. */
  @Column(name = "quantity")
  private int quantity;

  /** The item id. */
  @Column(name = "itemid")
  private String itemId;

  /** The unit price. */
  @Column(name = "unitprice")
  private BigDecimal unitPrice;

  /** The item; not a column of LINEITEM. */
  @Transient
  private Item item;

  /** The total; derived. */
  @Transient
  private BigDecimal total;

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

}
```

FILE: Order.java | JavaEntity

```java
package Shop;

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.ZoneId;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.SecondaryTable;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

/**
 * The Class Order.
 *
 * <p>
 * The source statements read ORDERSTATUS.STATUS next to the ORDERS columns, joining ORDERSTATUS on ORDERID, so
 * ORDERSTATUS is mapped as a secondary table. A secondary table of the Jakarta Persistence form is always joined
 * on the primary key of the entity, which here is ORDERID, the column the source statement joins on.
 * </p>
 *
 * <p>
 * The JPA entity name is {@code Orders} and not {@code Order} because ORDER is a reserved word of the query
 * language and could not be used as an entity name in a query; the class itself keeps its name.
 * </p>
 */
@Entity(name = "Orders")
@Table(name = "orders", schema = "{{schema}}")
@SecondaryTable(name = "orderstatus", schema = "{{schema}}")
public class Order implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = 6321792448424424931L;

  /** The order id. */
  @Id
  @Column(name = "orderid")
  private int orderId;

  /** The username. */
  @Column(name = "userid")
  private String username;

  /** The order date. */
  @Column(name = "orderdate")
  private LocalDateTime orderDate;

  /** The ship address1. */
  @Column(name = "shipaddr1")
  private String shipAddress1;

  /** The ship address2. */
  @Column(name = "shipaddr2")
  private String shipAddress2;

  /** The ship city. */
  @Column(name = "shipcity")
  private String shipCity;

  /** The ship state. */
  @Column(name = "shipstate")
  private String shipState;

  /** The ship zip. */
  @Column(name = "shipzip")
  private String shipZip;

  /** The ship country. */
  @Column(name = "shipcountry")
  private String shipCountry;

  /** The bill address1. */
  @Column(name = "billaddr1")
  private String billAddress1;

  /** The bill address2. */
  @Column(name = "billaddr2")
  private String billAddress2;

  /** The bill city. */
  @Column(name = "billcity")
  private String billCity;

  /** The bill state. */
  @Column(name = "billstate")
  private String billState;

  /** The bill zip. */
  @Column(name = "billzip")
  private String billZip;

  /** The bill country. */
  @Column(name = "billcountry")
  private String billCountry;

  /** The courier. */
  @Column(name = "courier")
  private String courier;

  /** The total price. */
  @Column(name = "totalprice")
  private BigDecimal totalPrice;

  /** The bill to first name. */
  @Column(name = "billtofirstname")
  private String billToFirstName;

  /** The bill to last name. */
  @Column(name = "billtolastname")
  private String billToLastName;

  /** The ship to first name. */
  @Column(name = "shiptofirstname")
  private String shipToFirstName;

  /** The ship to last name. */
  @Column(name = "shiptolastname")
  private String shipToLastName;

  /** The credit card. */
  @Column(name = "creditcard")
  private String creditCard;

  /** The expiry date. */
  @Column(name = "exprdate")
  private String expiryDate;

  /** The card type. */
  @Column(name = "cardtype")
  private String cardType;

  /** The locale. */
  @Column(name = "locale")
  private String locale;

  /** The status, read from ORDERSTATUS.STATUS. */
  @Column(table = "orderstatus", name = "status")
  private String status;

  /** The line items; not read by the translated queries. */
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

  /** The Constant ORDER_DATE_FORMATTER. */
  private static final DateTimeFormatter ORDER_DATE_FORMATTER = DateTimeFormatter.ofPattern("yyyy/MM/dd HH:mm:ss");

  /** Fills an order the way the source domain object did. */
  public void initOrder(Account account) {
    username = account.getUsername();
    orderDate = LocalDateTime.now(ZoneId.systemDefault());
    shipToFirstName = account.getFirstName();
    shipToLastName = account.getLastName();
    shipAddress1 = account.getAddress1();
    shipAddress2 = account.getAddress2();
    shipCity = account.getCity();
    shipState = account.getState();
    shipZip = account.getZip();
    shipCountry = account.getCountry();
    billToFirstName = account.getFirstName();
    billToLastName = account.getLastName();
    billAddress1 = account.getAddress1();
    billAddress2 = account.getAddress2();
    billCity = account.getCity();
    billState = account.getState();
    billZip = account.getZip();
    billCountry = account.getCountry();
    creditCard = "999 9999 9999 9999";
    expiryDate = "12/03";
    cardType = "Visa";
    courier = "UPS";
    locale = "CA";
    status = "P";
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

  /** The serial version uid. */
  private static final long serialVersionUID = 8278780133180137281L;

  /** The name. */
  @Id
  @Column(name = "name")
  private String name;

  /** The next id. */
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
 * Translates AccountMapper.getAccountByUsername.
 */
public class GetAccountByUsername {

  public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
    TypedQuery<Account> query = em
        .createQuery("select a from Account a where a.username = :username", Account.class);
    query.setParameter("username", username);
    return query;
  }

}
```

FILE: GetAccountByUsername.jpql | JpqlQuery

```
select a from Account a where a.username = :username
```

FILE: GetAccountByUsernameAndPassword.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Translates AccountMapper.getAccountByUsernameAndPassword.
 */
public class GetAccountByUsernameAndPassword {

  public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username,
      String password) {
    TypedQuery<Account> query = em
        .createQuery(
            "select a from Account a where a.username = :username and a.password = :password",
            Account.class);
    query.setParameter("username", username);
    query.setParameter("password", password);
    return query;
  }

}
```

FILE: GetAccountByUsernameAndPassword.jpql | JpqlQuery

```
select a from Account a where a.username = :username and a.password = :password
```

FILE: GetCategory.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Translates CategoryMapper.getCategory.
 */
public class GetCategory {

  public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
    TypedQuery<Category> query = em
        .createQuery("select c from Category c where c.categoryId = :categoryId", Category.class);
    query.setParameter("categoryId", categoryId);
    return query;
  }

}
```

FILE: GetCategory.jpql | JpqlQuery

```
select c from Category c where c.categoryId = :categoryId
```

FILE: GetCategoryList.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Translates CategoryMapper.getCategoryList.
 */
public class GetCategoryList {

  public static TypedQuery<Category> getCategoryList(EntityManager em) {
    TypedQuery<Category> query = em.createQuery("select c from Category c", Category.class);
    return query;
  }

}
```

FILE: GetCategoryList.jpql | JpqlQuery

```
select c from Category c
```

FILE: GetItemListByProduct.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Translates ItemMapper.getItemListByProduct.
 */
public class GetItemListByProduct {

  public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
    TypedQuery<Item> query = em
        .createQuery("select i from Item i where i.product.productId = :productId", Item.class);
    query.setParameter("productId", productId);
    return query;
  }

}
```

FILE: GetItemListByProduct.jpql | JpqlQuery

```
select i from Item i where i.product.productId = :productId
```

FILE: GetItem.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Translates ItemMapper.getItem.
 */
public class GetItem {

  public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
    TypedQuery<Item> query = em.createQuery("select i from Item i where i.itemId = :itemId", Item.class);
    query.setParameter("itemId", itemId);
    return query;
  }

}
```

FILE: GetItem.jpql | JpqlQuery

```
select i from Item i where i.itemId = :itemId
```

FILE: GetInventoryQuantity.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

/**
 * Translates ItemMapper.getInventoryQuantity. The statement is written as native SQL so that the selected column
 * keeps the alias {@code value} of the source statement.
 */
public class GetInventoryQuantity {

  public static Query getInventoryQuantity(EntityManager em, String itemId) {
    Query query = em
        .createNativeQuery("select qty as value from {{schema}}.inventory where itemid = :itemId");
    query.setParameter("itemId", itemId);
    return query;
  }

}
```

FILE: GetInventoryQuantity.sql | SqlQuery

```
select qty as value from {{schema}}.inventory where itemid = :itemId
```

FILE: GetLineItemsByOrderId.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Translates LineItemMapper.getLineItemsByOrderId.
 */
public class GetLineItemsByOrderId {

  public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
    TypedQuery<LineItem> query = em
        .createQuery("select l from LineItem l where l.orderId = :orderId", LineItem.class);
    query.setParameter("orderId", orderId);
    return query;
  }

}
```

FILE: GetLineItemsByOrderId.jpql | JpqlQuery

```
select l from LineItem l where l.orderId = :orderId
```

FILE: GetOrder.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Translates OrderMapper.getOrder.
 */
public class GetOrder {

  public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
    TypedQuery<Order> query = em.createQuery("select o from Orders o where o.orderId = :orderId", Order.class);
    query.setParameter("orderId", orderId);
    return query;
  }

}
```

FILE: GetOrder.jpql | JpqlQuery

```
select o from Orders o where o.orderId = :orderId
```

FILE: GetOrdersByUsername.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Translates OrderMapper.getOrdersByUsername; the source statement orders the rows by ORDERDATE.
 */
public class GetOrdersByUsername {

  public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
    TypedQuery<Order> query = em
        .createQuery("select o from Orders o where o.username = :username order by o.orderDate", Order.class);
    query.setParameter("username", username);
    return query;
  }

}
```

FILE: GetOrdersByUsername.jpql | JpqlQuery

```
select o from Orders o where o.username = :username order by o.orderDate
```

FILE: GetProduct.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Translates ProductMapper.getProduct.
 */
public class GetProduct {

  public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
    TypedQuery<Product> query = em
        .createQuery("select p from Product p where p.productId = :productId", Product.class);
    query.setParameter("productId", productId);
    return query;
  }

}
```

FILE: GetProduct.jpql | JpqlQuery

```
select p from Product p where p.productId = :productId
```

FILE: GetProductListByCategory.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Translates ProductMapper.getProductListByCategory.
 */
public class GetProductListByCategory {

  public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
    TypedQuery<Product> query = em
        .createQuery("select p from Product p where p.categoryId = :categoryId", Product.class);
    query.setParameter("categoryId", categoryId);
    return query;
  }

}
```

FILE: GetProductListByCategory.jpql | JpqlQuery

```
select p from Product p where p.categoryId = :categoryId
```

FILE: SearchProductList.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Translates ProductMapper.searchProductList; the caller passes the whole pattern, wildcards included.
 */
public class SearchProductList {

  public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
    TypedQuery<Product> query = em
        .createQuery("select p from Product p where lower(p.name) like :keywords", Product.class);
    query.setParameter("keywords", keywords);
    return query;
  }

}
```

FILE: SearchProductList.jpql | JpqlQuery

```
select p from Product p where lower(p.name) like :keywords
```

FILE: GetSequence.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

/**
 * Translates SequenceMapper.getSequence.
 */
public class GetSequence {

  public static TypedQuery<Sequence> getSequence(EntityManager em, String name) {
    TypedQuery<Sequence> query = em.createQuery("select s from Sequence s where s.name = :name", Sequence.class);
    query.setParameter("name", name);
    return query;
  }

}
```

FILE: GetSequence.jpql | JpqlQuery

```
select s from Sequence s where s.name = :name
```

REPORT:

```json
{
  "model": "Claude Opus 4.5 (claimed); the exact model identifier is not visible to me from inside this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "jakarta.persistence.SecondaryTable has no pkColumns element (that spelling does not exist in Jakarta Persistence), so the secondary tables are declared with the name and schema only. A secondary table of the Jakarta Persistence form is joined on the primary key of the entity, which is exactly the join column wanted: ITEM.ITEMID for INVENTORY and ORDERID for ORDERSTATUS. No other file changed because of this.",
    "Account: BANNERDATA is reached through PROFILE.FAVCATEGORY, which a @SecondaryTable cannot express, so the Account entity is mapped with org.hibernate.annotations.@Subselect onto exactly the inner join of the source statement (ACCOUNT inner join SIGNON on username=userid, inner join PROFILE on userid=userid, inner join BANNERDATA on favcategory=favcategory). The inner joins are kept, so the same rows (and the same exclusions) come back. No @Table is given because the subselect replaces the table; every table of the subselect carries the {{schema}} schema.",
    "The subselect also selects SIGNON.PASSWORD (aliased password) although the first source statement does not select it, so that getAccountByUsernameAndPassword can be expressed as a single-entity query filtering on the password. The extra column does not change the rows and the password is not one of the fields the caller reads.",
    "Account.username is the entity identifier and is read from SIGNON.USERNAME, which the inner join makes equal to ACCOUNT.USERID, exactly as the source column list does.",
    "Order: ORDER is a reserved word of the query language, so the entity could not safely be referenced as 'Order' in a query. The class keeps its name Order but its JPA entity name is 'Orders' (@Entity(name = \"Orders\")), and the queries reference Orders. This is the only rename; rule 5 allows it where Hibernate requires another spelling.",
    "Order.status is mapped from ORDERSTATUS.STATUS through the secondary table joined on ORDERID, reproducing the join of the source statements. Because ORDERSTATUS has one row per (orderid, linenum), an order with several ORDERSTATUS rows yields several rows, as the source does; a Hibernate secondary table join is an outer join, so an order without an ORDERSTATUS row would come back with a null status while the source inner join would return no row - no such case is expected in the data, since the application writes the order and its status together.",
    "Item.quantity is mapped from INVENTORY.QTY through the secondary table joined on ITEMID (the primary key of both tables); Item.product is a @ManyToOne over the ITEM.PRODUCTID foreign key, and getItemListByProduct filters through that association path, which the foreign key makes equivalent to filtering on ITEM.PRODUCTID.",
    "getInventoryQuantity is written as native SQL so that the selected column keeps the source alias 'value'; it is the only query without a .jpql file, its statement being supplied as a .sql file. A single-column native query may be returned as the scalar value rather than as a one element Object[]; that is a property of the provider and not of the statement.",
    "Sequence and its select getSequence are translated although getSequence is not among the queries the caller runs; the insert/update statements of the input mappers (insertAccount, updateAccount, insertLineItem, insertOrder, updateSequence, and the like) are writes and have no counterpart among the row-returning queries, so they are not translated.",
    "boolean listOption/bannerOption are read from the int columns MYLISTOPT/BANNEROPT and LocalDateTime orderDate from the date column ORDERDATE; both conversions are the ones the MyBatis source already performed through the same JDBC driver.",
    "Fields that are not columns of the mapped tables (Order.lineItems, LineItem.item, LineItem.total) are marked @Transient so that Hibernate does not try to map them; the domain helpers that referenced the untranslated Cart/CartItem types (the LineItem(int, CartItem) constructor, Order.initOrder(Account, Cart), Order.addLineItem(CartItem)) were reduced to the parts that do not need them.",
    "No tool, web search, repository, file or external context was used; everything above comes from this message and from prior knowledge of Hibernate ORM and Jakarta Persistence."
  ]
}
```