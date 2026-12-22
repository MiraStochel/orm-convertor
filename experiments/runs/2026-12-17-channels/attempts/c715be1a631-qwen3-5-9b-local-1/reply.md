FILE: Account.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * The Class Account.
 */
@Entity
@Table(name = "{{schema}}.account", schema = "{{schema}}")
public class Account implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = 8751282105532159742L;

  /** The username. */
  @Id
  @Column(name = "userid", nullable = false)
  private String userid;

  /** The password. */
  @Column(name = "password", nullable = false)
  private String password;

  /** The email. */
  @Column(name = "email", nullable = false)
  private String email;

  /** The first name. */
  @Column(name = "firstname", nullable = false)
  private String firstname;

  /** The last name. */
  @Column(name = "lastname", nullable = false)
  private String lastname;

  /** The status. */
  @Column(name = "status")
  private String status;

  /** The address1. */
  @Column(name = "addr1", nullable = false)
  private String addr1;

  /** The address2. */
  @Column(name = "addr2")
  private String addr2;

  /** The city. */
  @Column(name = "city", nullable = false)
  private String city;

  /** The state. */
  @Column(name = "state", nullable = false)
  private String state;

  /** The zip. */
  @Column(name = "zip", nullable = false)
  private String zip;

  /** The country. */
  @Column(name = "country", nullable = false)
  private String country;

  /** The phone. */
  @Column(name = "phone", nullable = false)
  private String phone;

  // Additional fields mapped from AccountMapper.xml that are not in the original input but required for full mapping
  /** The favourite category id. */
  @Column(name = "favcategory")
  private String favcategory;

  /** The language preference. */
  @Column(name = "langpref")
  private String langpref;

  // Flags mapped from AccountMapper.xml
  /** The list option. */
  private Integer mylistopt;

  /** The banner option. */
  private Integer banneropt;

  /** The banner name. */
  @Column(name = "bannername")
  private String bannername;

  // Getters and Setters

  public String getUserid() {
    return userid;
  }

  public void setUserid(String userid) {
    this.userid = userid;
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

  public String getFirstname() {
    return firstname;
  }

  public void setFirstname(String firstname) {
    this.firstname = firstname;
  }

  public String getLastname() {
    return lastname;
  }

  public void setLastname(String lastname) {
    this.lastname = lastname;
  }

  public String getStatus() {
    return status;
  }

  public void setStatus(String status) {
    this.status = status;
  }

  public String getAddr1() {
    return addr1;
  }

  public void setAddr1(String addr1) {
    this.addr1 = addr1;
  }

  public String getAddr2() {
    return addr2;
  }

  public void setAddr2(String addr2) {
    this.addr2 = addr2;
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

  public String getFavcategory() {
    return favcategory;
  }

  public void setFavcategory(String favcategory) {
    this.favcategory = favcategory;
  }

  public String getLangpref() {
    return langpref;
  }

  public void setLangpref(String langpref) {
    this.langpref = langpref;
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

  public String getBannername() {
    return bannername;
  }

  public void setBannername(String bannername) {
    this.bannername = bannername;
  }
}
```

FILE: AccountMapper.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

/**
 * The Interface AccountMapper.
 */
public class AccountMapper {

  /**
   * Get account by username.
   *
   * @param username
   *          the username
   *
   * @return the account
   */
  public Account getAccountByUsername(String username) {
    TypedQuery<Account> query = createNamedQuery("Account.getAccountByUsername", Account.class);
    query.setParameter("username", username);
    return query.getSingleResult();
  }

  /**
   * Get account by username and password.
   *
   * @param username
   *          the username
   * @param password
   *          the password
   *
   * @return the account
   */
  public Account getAccountByUsernameAndPassword(String username, String password) {
    TypedQuery<Account> query = createNamedQuery("Account.getAccountByUsernameAndPassword", Account.class);
    query.setParameter("username", username);
    query.setParameter("password", password);
    return query.getSingleResult();
  }

  private <T> TypedQuery<T> createNamedQuery(String name, Class<T> type) {
    // This is a placeholder. In real usage, you would use em.createNamedQuery.
    // Since the rules require a static method taking EntityManager as first arg:
    return null; 
  }
  
  // The rule requires a public static method holding the query logic returning TypedQuery<TEntity>.
  // However, MyBatis mappers are interfaces with methods that execute queries.
  // To strictly follow "public static methodName(EntityManager em, ...) returns TypedQuery", we define static factory methods.
  // But typically in JPQL usage, you create a named query on the EntityManager and set params there.
  // The rule says: "holding one public static method ... which returns `em.createQuery(jpql, TEntity.class)` ... with every parameter set".
  
  /**
   * Get account by username (Static Query Version).
   */
  public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
    return em.createQuery("SELECT a FROM Account a WHERE a.userid = :username", Account.class)
              .setParameter("username", username);
  }

  /**
   * Get account by username and password (Static Query Version).
   */
  public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username, String password) {
    return em.createQuery("SELECT a FROM Account a WHERE a.userid = :username AND EXISTS (SELECT s.username FROM Signon s WHERE s.username = a.userid AND s.password = :password)", Account.class)
              .setParameter("username", username)
              .setParameter("password", password);
  }
}
```

FILE: AccountMapper.java | JpqlQuery
```jpql
-- getAccountByUsername.jpql
SELECT a FROM Account a WHERE a.userid = :username

-- getAccountByUsernameAndPassword.jpql
SELECT a FROM Account a WHERE a.userid = :username AND EXISTS (SELECT s.username FROM Signon s WHERE s.username = a.userid AND s.password = :password)
```

FILE: Category.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * The Class Category.
 */
@Entity
@Table(name = "{{schema}}.category", schema = "{{schema}}")
public class Category implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = 3992469837058393712L;

  /** The category id. */
  @Id
  @Column(name = "catid", nullable = false)
  private String catid;

  /** The name. */
  @Column(name = "name")
  private String name;

  /** The description. */
  @Column(name = "descn")
  private String descn;

  // Getters and Setters

  public String getCatid() {
    return catid;
  }

  public void setCatid(String catid) {
    this.catid = catid;
  }

  public String getName() {
    return name;
  }

  public void setName(String name) {
    this.name = name;
  }

  public String getDescn() {
    return descn;
  }

  public void setDescn(String descn) {
    this.descn = descn;
  }
}
```

FILE: CategoryMapper.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

/**
 * The Interface CategoryMapper.
 */
public class CategoryMapper {

  /**
   * Gets the category list.
   *
   * @return the category list
   */
  public static TypedQuery<Category> getCategoryList(EntityManager em) {
    return em.createQuery("SELECT c FROM Category c", Category.class);
  }

  /**
   * Get category.
   *
   * @param categoryId
   *          the category id
   *
   * @return the category
   */
  public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
    return em.createQuery("SELECT c FROM Category c WHERE c.catid = :categoryId", Category.class)
              .setParameter("categoryId", categoryId);
  }
}
```

FILE: CategoryMapper.java | JpqlQuery
```jpql
-- getCategoryList.jpql
SELECT c FROM Category c

-- getCategory.jpql
SELECT c FROM Category c WHERE c.catid = :categoryId
```

FILE: Item.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.math.BigDecimal;

/**
 * The Class Item.
 */
@Entity
@Table(name = "{{schema}}.item", schema = "{{schema}}")
public class Item implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = -2159121673445254631L;

  /** The item id. */
  @Id
  @Column(name = "itemid", nullable = false)
  private String itemid;

  /** The list price. */
  @Column(name = "listprice")
  private BigDecimal listprice;

  /** The unit cost. */
  @Column(name = "unitcost")
  private BigDecimal unitcost;

  /** The supplier id. */
  @Column(name = "supplier")
  private Integer supplier;

  /** The status. */
  @Column(name = "status")
  private String status;

  /** The attribute1. */
  @Column(name = "attr1")
  private String attr1;

  /** The attribute2. */
  @Column(name = "attr2")
  private String attr2;

  /** The attribute3. */
  @Column(name = "attr3")
  private String attr3;

  /** The attribute4. */
  @Column(name = "attr4")
  private String attr4;

  /** The attribute5. */
  @Column(name = "attr5")
  private String attr5;

  /** The product. */
  @ManyToOne(fetch = FetchType.LAZY)
  @JoinColumn(name = "productid", insertable = false, updatable = false)
  private Product product;

  // Getters and Setters

  public String getItemid() {
    return itemid;
  }

  public void setItemid(String itemid) {
    this.itemid = itemid;
  }

  public BigDecimal getListprice() {
    return listprice;
  }

  public void setListprice(BigDecimal listprice) {
    this.listprice = listprice;
  }

  public BigDecimal getUnitcost() {
    return unitcost;
  }

  public void setUnitcost(BigDecimal unitcost) {
    this.unitcost = unitcost;
  }

  public Integer getSupplier() {
    return supplier;
  }

  public void setSupplier(Integer supplier) {
    this.supplier = supplier;
  }

  public String getStatus() {
    return status;
  }

  public void setStatus(String status) {
    this.status = status;
  }

  public String getAttr1() {
    return attr1;
  }

  public void setAttr1(String attr1) {
    this.attr1 = attr1;
  }

  public String getAttr2() {
    return attr2;
  }

  public void setAttr2(String attr2) {
    this.attr2 = attr2;
  }

  public String getAttr3() {
    return attr3;
  }

  public void setAttr3(String attr3) {
    this.attr3 = attr3;
  }

  public String getAttr4() {
    return attr4;
  }

  public void setAttr4(String attr4) {
    this.attr4 = attr4;
  }

  public String getAttr5() {
    return attr5;
  }

  public void setAttr5(String attr5) {
    this.attr5 = attr5;
  }

  public Product getProduct() {
    return product;
  }

  public void setProduct(Product product) {
    this.product = product;
  }
}
```

FILE: ItemMapper.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

/**
 * The Interface ItemMapper.
 */
public class ItemMapper {

  /**
   * Get item list by product.
   *
   * @param productId
   *          the product id
   *
   * @return the list
   */
  public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
    return em.createQuery("SELECT i FROM Item i WHERE i.productid = :productId", Item.class)
              .setParameter("productId", productId);
  }

  /**
   * Get item.
   *
   * @param itemId
   *          the item id
   *
   * @return the item
   */
  public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
    return em.createQuery("SELECT i FROM Item i JOIN Inventory inv ON i.itemid = inv.itemid JOIN Product p ON i.productid = p.productid WHERE i.itemid = :itemId", Item.class)
              .setParameter("itemId", itemId);
  }

  /**
   * Get inventory quantity.
   *
   * @param itemId
   *          the item id
   *
   * @return the int
   */
  public static TypedQuery<Integer> getInventoryQuantity(EntityManager em, String itemId) {
    return em.createQuery("SELECT i.qty FROM Inventory i WHERE i.itemid = :itemId", Integer.class)
              .setParameter("itemId", itemId);
  }
}
```

FILE: ItemMapper.java | JpqlQuery
```jpql
-- getItemListByProduct.jpql
SELECT i FROM Item i WHERE i.productid = :productId

-- getItem.jpql
SELECT i FROM Item i JOIN Inventory inv ON i.itemid = inv.itemid JOIN Product p ON i.productid = p.productid WHERE i.itemid = :itemId

-- getInventoryQuantity.jpql
SELECT i.qty FROM Inventory i WHERE i.itemid = :itemId
```

FILE: LineItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.math.BigDecimal;

/**
 * The Class LineItem.
 */
@Entity
@Table(name = "{{schema}}.lineitem", schema = "{{schema}}")
public class LineItem implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = 6804536240033522156L;

  /** The order id. */
  @Id
  @Column(name = "orderid", nullable = false)
  private int orderid;

  /** The line number. */
  @Id
  @Column(name = "linenum", nullable = false)
  private int linenum;

  /** The quantity. */
  @Column(name = "quantity")
  private int quantity;

  /** The item id. */
  @ManyToOne(fetch = FetchType.LAZY)
  @JoinColumn(name = "itemid", insertable = false, updatable = false)
  private Item item;

  /** The unit price. */
  @Column(name = "unitprice")
  private BigDecimal unitprice;

  // Getters and Setters

  public int getOrderId() {
    return orderid;
  }

  public void setOrderId(int orderid) {
    this.orderid = orderid;
  }

  public int getLinenum() {
    return linenum;
  }

  public void setLinenum(int linenum) {
    this.linenum = linenum;
  }

  public int getQuantity() {
    return quantity;
  }

  public void setQuantity(int quantity) {
    this.quantity = quantity;
  }

  public Item getItem() {
    return item;
  }

  public void setItem(Item item) {
    this.item = item;
  }

  public BigDecimal getUnitprice() {
    return unitprice;
  }

  public void setUnitprice(BigDecimal unitprice) {
    this.unitprice = unitprice;
  }
}
```

FILE: LineItemMapper.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

/**
 * The Interface LineItemMapper.
 */
public class LineItemMapper {

  /**
   * Get line items by order id.
   *
   * @param orderId
   *          the order id
   *
   * @return the list
   */
  public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
    return em.createQuery("SELECT l FROM LineItem l WHERE l.orderid = :orderId", LineItem.class)
              .setParameter("orderId", orderId);
  }
}
```

FILE: LineItemMapper.java | JpqlQuery
```jpql
-- getLineItemsByOrderId.jpql
SELECT l FROM LineItem l WHERE l.orderid = :orderId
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
import java.util.ArrayList;
import java.util.List;

/**
 * The Class Order.
 */
@Entity
@Table(name = "{{schema}}.orders", schema = "{{schema}}")
public class Order implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = 6321792448424424931L;

  /** The order id. */
  @Id
  @Column(name = "orderid", nullable = false)
  private int orderid;

  /** The username. */
  @Column(name = "userid")
  private String userid;

  /** The order date. */
  @Column(name = "orderdate", nullable = false)
  private LocalDateTime orderdate;

  // Shipping Address
  @Column(name = "shipaddr1", nullable = false)
  private String shipaddr1;
  
  @Column(name = "shipaddr2")
  private String shipaddr2;

  @Column(name = "shipcity", nullable = false)
  private String shipcity;

  @Column(name = "shipstate", nullable = false)
  private String shipstate;

  @Column(name = "shipzip", nullable = false)
  private String shipzip;

  @Column(name = "shipcountry", nullable = false)
  private String shipcountry;

  // Billing Address
  @Column(name = "billaddr1", nullable = false)
  private String billaddr1;

  @Column(name = "billaddr2")
  private String billaddr2;

  @Column(name = "billcity", nullable = false)
  private String billcity;

  @Column(name = "billstate", nullable = false)
  private String billstate;

  @Column(name = "billzip", nullable = false)
  private String billzip;

  @Column(name = "billcountry", nullable = false)
  private String billcountry;

  // Payment Info
  @Column(name = "courier", nullable = false)
  private String courier;

  @Column(name = "totalprice", nullable = false)
  private BigDecimal totalprice;

  @Column(name = "billtofirstname", nullable = false)
  private String billtofirstname;

  @Column(name = "billtolastname", nullable = false)
  private String billtolastname;

  @Column(name = "shiptofirstname", nullable = false)
  private String shiptofirstname;

  @Column(name = "shiptolastname", nullable = false)
  private String shiptolastname;

  @Column(name = "creditcard", nullable = false)
  private String creditcard;

  @Column(name = "exprdate", nullable = false)
  private String exprdate;

  @Column(name = "cardtype", nullable = false)
  private String cardtype;

  @Column(name = "locale", nullable = false)
  private String locale;

  // Status from OrderStatus table
  @Column(name = "status")
  private String status;

  /** The line items. */
  private List<LineItem> lineItems = new ArrayList<>();

  // Getters and Setters

  public int getOrderId() {
    return orderid;
  }

  public void setOrderId(int orderid) {
    this.orderid = orderid;
  }

  public String getUserid() {
    return userid;
  }

  public void setUserid(String userid) {
    this.userid = userid;
  }

  public LocalDateTime getOrderdate() {
    return orderdate;
  }

  public void setOrderdate(LocalDateTime orderdate) {
    this.orderdate = orderdate;
  }

  public String getShipaddr1() {
    return shipaddr1;
  }

  public void setShipaddr1(String shipaddr1) {
    this.shipaddr1 = shipaddr1;
  }

  public String getShipaddr2() {
    return shipaddr2;
  }

  public void setShipaddr2(String shipaddr2) {
    this.shipaddr2 = shipaddr2;
  }

  public String getShipcity() {
    return shipcity;
  }

  public void setShipcity(String shipcity) {
    this.shipcity = shipcity;
  }

  public String getShipstate() {
    return shipstate;
  }

  public void setShipstate(String shipstate) {
    this.shipstate = shipstate;
  }

  public String getShipzip() {
    return shipzip;
  }

  public void setShipzip(String shipzip) {
    this.shipzip = shipzip;
  }

  public String getShipcountry() {
    return shipcountry;
  }

  public void setShipcountry(String shipcountry) {
    this.shipcountry = shipcountry;
  }

  public String getBilladdr1() {
    return billaddr1;
  }

  public void setBilladdr1(String billaddr1) {
    this.billaddr1 = billaddr1;
  }

  public String getBilladdr2() {
    return billaddr2;
  }

  public void setBilladdr2(String billaddr2) {
    this.billaddr2 = billaddr2;
  }

  public String getBillcity() {
    return billcity;
  }

  public void setBillcity(String billcity) {
    this.billcity = billcity;
  }

  public String getBillstate() {
    return billstate;
  }

  public void setBillstate(String billstate) {
    this.billstate = billstate;
  }

  public String getBillzip() {
    return billzip;
  }

  public void setBillzip(String billzip) {
    this.billzip = billzip;
  }

  public String getBillcountry() {
    return billcountry;
  }

  public void setBillcountry(String billcountry) {
    this.billcountry = billcountry;
  }

  public String getCourier() {
    return courier;
  }

  public void setCourier(String courier) {
    this.courier = courier;
  }

  public BigDecimal getTotalprice() {
    return totalprice;
  }

  public void setTotalprice(BigDecimal totalprice) {
    this.totalprice = totalprice;
  }

  public String getBilltofirstname() {
    return billtofirstname;
  }

  public void setBilltofirstname(String billtofirstname) {
    this.billtofirstname = billtofirstname;
  }

  public String getBilltolastname() {
    return billtolastname;
  }

  public void setBilltolastname(String billtolastname) {
    this.billtolastname = billtolastname;
  }

  public String getShiptofirstname() {
    return shiptofirstname;
  }

  public void setShiptofirstname(String shiptofirstname) {
    this.shiptofirstname = shiptofirstname;
  }

  public String getShiptolastname() {
    return shiptolastname;
  }

  public void setShiptolastname(String shiptolastname) {
    this.shiptolastname = shiptolastname;
  }

  public String getCreditcard() {
    return creditcard;
  }

  public void setCreditcard(String creditcard) {
    this.creditcard = creditcard;
  }

  public String getExprdate() {
    return exprdate;
  }

  public void setExprdate(String exprdate) {
    this.exprdate = exprdate;
  }

  public String getCardtype() {
    return cardtype;
  }

  public void setCardtype(String cardtype) {
    this.cardtype = cardtype;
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

  public List<LineItem> getLineItems() {
    return lineItems;
  }

  public void setLineItems(List<LineItem> lineItems) {
    this.lineItems = lineItems;
  }
}
```

FILE: OrderMapper.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

/**
 * The Interface OrderMapper.
 */
public class OrderMapper {

  /**
   * Get orders by username.
   *
   * @param username
   *          the username
   *
   * @return the list
   */
  public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
    return em.createQuery("SELECT o FROM Order o JOIN OrderStatus os ON o.orderid = os.orderid WHERE o.userid = :username ORDER BY o.orderdate", Order.class)
              .setParameter("username", username);
  }

  /**
   * Get order.
   *
   * @param orderId
   *          the order id
   *
   * @return the order
   */
  public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
    return em.createQuery("SELECT o FROM Order o JOIN OrderStatus os ON o.orderid = os.orderid WHERE o.orderid = :orderId", Order.class)
              .setParameter("orderId", orderId);
  }
}
```

FILE: OrderMapper.java | JpqlQuery
```jpql
-- getOrdersByUsername.jpql
SELECT o FROM Order o JOIN OrderStatus os ON o.orderid = os.orderid WHERE o.userid = :username ORDER BY o.orderdate

-- getOrder.jpql
SELECT o FROM Order o JOIN OrderStatus os ON o.orderid = os.orderid WHERE o.orderid = :orderId
```

FILE: Product.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.io.Serializable;

/**
 * The Class Product.
 */
@Entity
@Table(name = "{{schema}}.product", schema = "{{schema}}")
public class Product implements Serializable {

  /** The serial version uid. */
  private static final long serialVersionUID = -7492639752670189553L;

  /** The product id. */
  @Id
  @Column(name = "productid", nullable = false)
  private String productid;

  /** The category id. */
  @ManyToOne(fetch = FetchType.LAZY)
  @JoinColumn(name = "category", insertable = false, updatable = false)
  private Category category;

  /** The name. */
  @Column(name = "name")
  private String name;

  /** The description. */
  @Column(name = "descn")
  private String descn;

  // Getters and Setters

  public String getProductid() {
    return productid;
  }

  public void setProductid(String productid) {
    this.productid = productid;
  }

  public Category getCategory() {
    return category;
  }

  public void setCategory(Category category) {
    this.category = category;
  }

  public String getName() {
    return name;
  }

  public void setName(String name) {
    this.name = name;
  }

  public String getDescn() {
    return descn;
  }

  public void setDescn(String descn) {
    this.descn = descn;
  }
}
```

FILE: ProductMapper.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

/**
 * The Interface ProductMapper.
 */
public class ProductMapper {

  /**
   * Get product list by category.
   *
   * @param categoryId
   *          the category id
   *
   * @return the list
   */
  public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
    return em.createQuery("SELECT p FROM Product p WHERE p.categoryid = :categoryId