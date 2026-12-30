FILE: Account.java | JavaEntity
```java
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
  @Column(name = "userid")
  private String username;

  @Transient
  private String password;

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

  @Column(name = "langpref")
  private String languagePreference;

  @Column(name = "favcategory")
  private String favouriteCategoryId;

  @Column(name = "mylistopt")
  private Integer listOption;

  @Column(name = "banneropt")
  private Integer bannerOption;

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
    return listOption != null && listOption != 0;
  }

  public void setListOption(boolean listOption) {
    this.listOption = listOption ? 1 : 0;
  }

  public boolean isBannerOption() {
    return bannerOption != null && bannerOption != 0;
  }

  public void setBannerOption(boolean bannerOption) {
    this.bannerOption = bannerOption ? 1 : 0;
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

  @PostLoad
  public void normalizeLoadedIds() {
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

  @Transient
  private Product product;

  @Column(name = "qty")
  private Integer quantity;

  public String getItemId() {
    return itemId;
  }

  public void setItemId(String itemId) {
    this.itemId = itemId == null ? null : itemId.trim();
  }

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

  @PostLoad
  public void normalizeLoadedIds() {
    if (itemId != null) {
      itemId = itemId.trim();
    }
  }

  @Override
  public String toString() {
    return "(" + getItemId() + "-" + (product == null ? null : product.getProductId()) + ")";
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
@IdClass(LineItem.LineItemId.class)
public class LineItem implements Serializable {

  private static final long serialVersionUID = 6804536240033522156L;

  @Id
  @Column(name = "orderid")
  private int orderId;

  @Id
  @Column(name = "linenum")
  private int lineNumber;

  @Column(name = "quantity")
  private int quantity;

  @Column(name = "itemid")
  private String itemId;

  @Column(name = "unitprice")
  private BigDecimal unitPrice;

  @Transient
  private Item item;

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

  public void setUnitPrice(BigDecimal unitPrice) {
    this.unitPrice = unitPrice;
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
    if (item != null && item.getListPrice() != null) {
      total = item.getListPrice().multiply(new BigDecimal(quantity));
    } else {
      total = null;
    }
  }

  public static class LineItemId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int orderId;
    private int lineNumber;

    public LineItemId() {
    }

    public LineItemId(int orderId, int lineNumber) {
      this.orderId = orderId;
      this.lineNumber = lineNumber;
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
      if (!(other instanceof LineItemId that)) {
        return false;
      }
      return orderId == that.orderId && lineNumber == that.lineNumber;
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
import jakarta.persistence.Table;
import jakarta.persistence.Transient;
import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.Objects;

@Entity
@Table(name = "orders", schema = "{{schema}}")
@IdClass(Order.OrderId.class)
public class Order implements Serializable {

  private static final long serialVersionUID = 6321792448424424931L;

  @Id
  @Column(name = "orderid")
  private int orderId;

  @Id
  @Column(name = "linenum")
  private int lineNumber;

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

  @Column(name = "status")
  private String status;

  @Transient
  private List<LineItem> lineItems = new ArrayList<>();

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

  public static class OrderId implements Serializable {

    private static final long serialVersionUID = 1L;

    private int orderId;
    private int lineNumber;

    public OrderId() {
    }

    public OrderId(int orderId, int lineNumber) {
      this.orderId = orderId;
      this.lineNumber = lineNumber;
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
      if (!(other instanceof OrderId that)) {
        return false;
      }
      return orderId == that.orderId && lineNumber == that.lineNumber;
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
import jakarta.persistence.PostLoad;
import jakarta.persistence.Table;
import java.io.Serializable;

@Entity
@Table(name = "product", schema = "{{schema}}")
public class Product implements Serializable {

  private static final long serialVersionUID = -7492639752670189553L;

  @Id
  @Column(name = "productid")
  private String productId;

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

  @PostLoad
  public void normalizeLoadedIds() {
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

FILE: getAccountByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getAccountByUsername {

  @SuppressWarnings("unchecked")
  public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
    String sql = """
        SELECT
          S.USERNAME AS userid,
          A.EMAIL AS email,
          A.FIRSTNAME AS firstname,
          A.LASTNAME AS lastname,
          A.STATUS AS status,
          A.ADDR1 AS addr1,
          A.ADDR2 AS addr2,
          A.CITY AS city,
          A.STATE AS state,
          A.ZIP AS zip,
          A.COUNTRY AS country,
          A.PHONE AS phone,
          P.LANGPREF AS langpref,
          P.FAVCATEGORY AS favcategory,
          P.MYLISTOPT AS mylistopt,
          P.BANNEROPT AS banneropt,
          B.BANNERNAME AS bannername
        FROM {{schema}}.ACCOUNT A
        INNER JOIN {{schema}}.SIGNON S ON S.USERNAME = A.USERID
        INNER JOIN {{schema}}.PROFILE P ON P.USERID = A.USERID
        INNER JOIN {{schema}}.BANNERDATA B ON P.FAVCATEGORY = B.FAVCATEGORY
        WHERE A.USERID = :username
        """;
    return (TypedQuery<Account>) em.createNativeQuery(sql, Account.class)
        .setParameter("username", username);
  }
}
```

FILE: getAccountByUsername.sql | SqlQuery
```sql
SELECT
  S.USERNAME AS userid,
  A.EMAIL AS email,
  A.FIRSTNAME AS firstname,
  A.LASTNAME AS lastname,
  A.STATUS AS status,
  A.ADDR1 AS addr1,
  A.ADDR2 AS addr2,
  A.CITY AS city,
  A.STATE AS state,
  A.ZIP AS zip,
  A.COUNTRY AS country,
  A.PHONE AS phone,
  P.LANGPREF AS langpref,
  P.FAVCATEGORY AS favcategory,
  P.MYLISTOPT AS mylistopt,
  P.BANNEROPT AS banneropt,
  B.BANNERNAME AS bannername
FROM {{schema}}.ACCOUNT A
INNER JOIN {{schema}}.SIGNON S ON S.USERNAME = A.USERID
INNER JOIN {{schema}}.PROFILE P ON P.USERID = A.USERID
INNER JOIN {{schema}}.BANNERDATA B ON P.FAVCATEGORY = B.FAVCATEGORY
WHERE A.USERID = :username
```

FILE: getAccountByUsernameAndPassword.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getAccountByUsernameAndPassword {

  @SuppressWarnings("unchecked")
  public static TypedQuery<Account> getAccountByUsernameAndPassword(
      EntityManager em, String username, String password) {
    String sql = """
        SELECT
          S.USERNAME AS userid,
          A.EMAIL AS email,
          A.FIRSTNAME AS firstname,
          A.LASTNAME AS lastname,
          A.STATUS AS status,
          A.ADDR1 AS addr1,
          A.ADDR2 AS addr2,
          A.CITY AS city,
          A.STATE AS state,
          A.ZIP AS zip,
          A.COUNTRY AS country,
          A.PHONE AS phone,
          P.LANGPREF AS langpref,
          P.FAVCATEGORY AS favcategory,
          P.MYLISTOPT AS mylistopt,
          P.BANNEROPT AS banneropt,
          B.BANNERNAME AS bannername
        FROM {{schema}}.ACCOUNT A
        INNER JOIN {{schema}}.SIGNON S ON S.USERNAME = A.USERID
        INNER JOIN {{schema}}.PROFILE P ON P.USERID = A.USERID
        INNER JOIN {{schema}}.BANNERDATA B ON P.FAVCATEGORY = B.FAVCATEGORY
        WHERE A.USERID = :username
          AND S.PASSWORD = :password
        """;
    return (TypedQuery<Account>) em.createNativeQuery(sql, Account.class)
        .setParameter("username", username)
        .setParameter("password", password);
  }
}
```

FILE: getAccountByUsernameAndPassword.sql | SqlQuery
```sql
SELECT
  S.USERNAME AS userid,
  A.EMAIL AS email,
  A.FIRSTNAME AS firstname,
  A.LASTNAME AS lastname,
  A.STATUS AS status,
  A.ADDR1 AS addr1,
  A.ADDR2 AS addr2,
  A.CITY AS city,
  A.STATE AS state,
  A.ZIP AS zip,
  A.COUNTRY AS country,
  A.PHONE AS phone,
  P.LANGPREF AS langpref,
  P.FAVCATEGORY AS favcategory,
  P.MYLISTOPT AS mylistopt,
  P.BANNEROPT AS banneropt,
  B.BANNERNAME AS bannername
FROM {{schema}}.ACCOUNT A
INNER JOIN {{schema}}.SIGNON S ON S.USERNAME = A.USERID
INNER JOIN {{schema}}.PROFILE P ON P.USERID = A.USERID
INNER JOIN {{schema}}.BANNERDATA B ON P.FAVCATEGORY = B.FAVCATEGORY
WHERE A.USERID = :username
  AND S.PASSWORD = :password
```

FILE: getCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getCategory {

  public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
    return em.createQuery(
            "select c from Category c where c.categoryId = :categoryId", Category.class)
        .setParameter("categoryId", categoryId);
  }
}
```

FILE: getCategory.jpql | JpqlQuery
```jpql
select c from Category c where c.categoryId = :categoryId
```

FILE: getCategoryList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getCategoryList {

  public static TypedQuery<Category> getCategoryList(EntityManager em) {
    return em.createQuery("select c from Category c", Category.class);
  }
}
```

FILE: getCategoryList.jpql | JpqlQuery
```jpql
select c from Category c
```

FILE: getItemListByProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getItemListByProduct {

  @SuppressWarnings("unchecked")
  public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
    String sql = """
        SELECT
          I.ITEMID AS itemid,
          I.LISTPRICE AS listprice,
          I.UNITCOST AS unitcost,
          I.SUPPLIER AS supplier,
          I.STATUS AS status,
          I.ATTR1 AS attr1,
          I.ATTR2 AS attr2,
          I.ATTR3 AS attr3,
          I.ATTR4 AS attr4,
          I.ATTR5 AS attr5,
          0 AS qty
        FROM {{schema}}.ITEM I
        INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
        WHERE I.PRODUCTID = :productId
        """;
    return (TypedQuery<Item>) em.createNativeQuery(sql, Item.class)
        .setParameter("productId", productId);
  }
}
```

FILE: getItemListByProduct.sql | SqlQuery
```sql
SELECT
  I.ITEMID AS itemid,
  I.LISTPRICE AS listprice,
  I.UNITCOST AS unitcost,
  I.SUPPLIER AS supplier,
  I.STATUS AS status,
  I.ATTR1 AS attr1,
  I.ATTR2 AS attr2,
  I.ATTR3 AS attr3,
  I.ATTR4 AS attr4,
  I.ATTR5 AS attr5,
  0 AS qty
FROM {{schema}}.ITEM I
INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
WHERE I.PRODUCTID = :productId
```

FILE: getItem.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getItem {

  @SuppressWarnings("unchecked")
  public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
    String sql = """
        SELECT
          I.ITEMID AS itemid,
          I.LISTPRICE AS listprice,
          I.UNITCOST AS unitcost,
          I.SUPPLIER AS supplier,
          I.STATUS AS status,
          I.ATTR1 AS attr1,
          I.ATTR2 AS attr2,
          I.ATTR3 AS attr3,
          I.ATTR4 AS attr4,
          I.ATTR5 AS attr5,
          V.QTY AS qty
        FROM {{schema}}.ITEM I
        INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID
        INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
        WHERE I.ITEMID = :itemId
        """;
    return (TypedQuery<Item>) em.createNativeQuery(sql, Item.class)
        .setParameter("itemId", itemId);
  }
}
```

FILE: getItem.sql | SqlQuery
```sql
SELECT
  I.ITEMID AS itemid,
  I.LISTPRICE AS listprice,
  I.UNITCOST AS unitcost,
  I.SUPPLIER AS supplier,
  I.STATUS AS status,
  I.ATTR1 AS attr1,
  I.ATTR2 AS attr2,
  I.ATTR3 AS attr3,
  I.ATTR4 AS attr4,
  I.ATTR5 AS attr5,
  V.QTY AS qty
FROM {{schema}}.ITEM I
INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID
INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
WHERE I.ITEMID = :itemId
```

FILE: getInventoryQuantity.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getInventoryQuantity {

  @SuppressWarnings("unchecked")
  public static Query getInventoryQuantity(EntityManager em, String itemId) {
    String sql = """
        SELECT QTY AS value
        FROM {{schema}}.INVENTORY
        WHERE ITEMID = :itemId
        """;
    org.hibernate.query.Query<Object[]> query =
        em.createNativeQuery(sql).unwrap(org.hibernate.query.Query.class);
    query.setTupleTransformer((tuple, aliases) -> new Object[] { tuple[0] });
    query.setParameter("itemId", itemId);
    return query;
  }
}
```

FILE: getInventoryQuantity.sql | SqlQuery
```sql
SELECT QTY AS value
FROM {{schema}}.INVENTORY
WHERE ITEMID = :itemId
```

FILE: getLineItemsByOrderId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getLineItemsByOrderId {

  public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
    return em.createQuery(
            "select l from LineItem l where l.orderId = :orderId", LineItem.class)
        .setParameter("orderId", orderId);
  }
}
```

FILE: getLineItemsByOrderId.jpql | JpqlQuery
```jpql
select l from LineItem l where l.orderId = :orderId
```

FILE: getOrder.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getOrder {

  @SuppressWarnings("unchecked")
  public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
    String sql = """
        SELECT
          O.BILLADDR1 AS billaddr1,
          O.BILLADDR2 AS billaddr2,
          O.BILLCITY AS billcity,
          O.BILLCOUNTRY AS billcountry,
          O.BILLSTATE AS billstate,
          O.BILLTOFIRSTNAME AS billtofirstname,
          O.BILLTOLASTNAME AS billtolastname,
          O.BILLZIP AS billzip,
          O.SHIPADDR1 AS shipaddr1,
          O.SHIPADDR2 AS shipaddr2,
          O.SHIPCITY AS shipcity,
          O.SHIPCOUNTRY AS shipcountry,
          O.SHIPSTATE AS shipstate,
          O.SHIPTOFIRSTNAME AS shiptofirstname,
          O.SHIPTOLASTNAME AS shiptolastname,
          O.SHIPZIP AS shipzip,
          O.CARDTYPE AS cardtype,
          O.COURIER AS courier,
          O.CREDITCARD AS creditcard,
          O.EXPRDATE AS exprdate,
          O.LOCALE AS locale,
          O.ORDERDATE AS orderdate,
          O.ORDERID AS orderid,
          OS.LINENUM AS linenum,
          O.TOTALPRICE AS totalprice,
          O.USERID AS userid,
          OS.STATUS AS status
        FROM {{schema}}.ORDERS O
        INNER JOIN {{schema}}.ORDERSTATUS OS ON O.ORDERID = OS.ORDERID
        WHERE O.ORDERID = :orderId
        """;
    return (TypedQuery<Order>) em.createNativeQuery(sql, Order.class)
        .setParameter("orderId", orderId);
  }
}
```

FILE: getOrder.sql | SqlQuery
```sql
SELECT
  O.BILLADDR1 AS billaddr1,
  O.BILLADDR2 AS billaddr2,
  O.BILLCITY AS billcity,
  O.BILLCOUNTRY AS billcountry,
  O.BILLSTATE AS billstate,
  O.BILLTOFIRSTNAME AS billtofirstname,
  O.BILLTOLASTNAME AS billtolastname,
  O.BILLZIP AS billzip,
  O.SHIPADDR1 AS shipaddr1,
  O.SHIPADDR2 AS shipaddr2,
  O.SHIPCITY AS shipcity,
  O.SHIPCOUNTRY AS shipcountry,
  O.SHIPSTATE AS shipstate,
  O.SHIPTOFIRSTNAME AS shiptofirstname,
  O.SHIPTOLASTNAME AS shiptolastname,
  O.SHIPZIP AS shipzip,
  O.CARDTYPE AS cardtype,
  O.COURIER AS courier,
  O.CREDITCARD AS creditcard,
  O.EXPRDATE AS exprdate,
  O.LOCALE AS locale,
  O.ORDERDATE AS orderdate,
  O.ORDERID AS orderid,
  OS.LINENUM AS linenum,
  O.TOTALPRICE AS totalprice,
  O.USERID AS userid,
  OS.STATUS AS status
FROM {{schema}}.ORDERS O
INNER JOIN {{schema}}.ORDERSTATUS OS ON O.ORDERID = OS.ORDERID
WHERE O.ORDERID = :orderId
```

FILE: getOrdersByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getOrdersByUsername {

  @SuppressWarnings("unchecked")
  public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
    String sql = """
        SELECT
          O.BILLADDR1 AS billaddr1,
          O.BILLADDR2 AS billaddr2,
          O.BILLCITY AS billcity,
          O.BILLCOUNTRY AS billcountry,
          O.BILLSTATE AS billstate,
          O.BILLTOFIRSTNAME AS billtofirstname,
          O.BILLTOLASTNAME AS billtolastname,
          O.BILLZIP AS billzip,
          O.SHIPADDR1 AS shipaddr1,
          O.SHIPADDR2 AS shipaddr2,
          O.SHIPCITY AS shipcity,
          O.SHIPCOUNTRY AS shipcountry,
          O.SHIPSTATE AS shipstate,
          O.SHIPTOFIRSTNAME AS shiptofirstname,
          O.SHIPTOLASTNAME AS shiptolastname,
          O.SHIPZIP AS shipzip,
          O.CARDTYPE AS cardtype,
          O.COURIER AS courier,
          O.CREDITCARD AS creditcard,
          O.EXPRDATE AS exprdate,
          O.LOCALE AS locale,
          O.ORDERDATE AS orderdate,
          O.ORDERID AS orderid,
          OS.LINENUM AS linenum,
          O.TOTALPRICE AS totalprice,
          O.USERID AS userid,
          OS.STATUS AS status
        FROM {{schema}}.ORDERS O
        INNER JOIN {{schema}}.ORDERSTATUS OS ON O.ORDERID = OS.ORDERID
        WHERE O.USERID = :username
        ORDER BY O.ORDERDATE
        """;
    return (TypedQuery<Order>) em.createNativeQuery(sql, Order.class)
        .setParameter("username", username);
  }
}
```

FILE: getOrdersByUsername.sql | SqlQuery
```sql
SELECT
  O.BILLADDR1 AS billaddr1,
  O.BILLADDR2 AS billaddr2,
  O.BILLCITY AS billcity,
  O.BILLCOUNTRY AS billcountry,
  O.BILLSTATE AS billstate,
  O.BILLTOFIRSTNAME AS billtofirstname,
  O.BILLTOLASTNAME AS billtolastname,
  O.BILLZIP AS billzip,
  O.SHIPADDR1 AS shipaddr1,
  O.SHIPADDR2 AS shipaddr2,
  O.SHIPCITY AS shipcity,
  O.SHIPCOUNTRY AS shipcountry,
  O.SHIPSTATE AS shipstate,
  O.SHIPTOFIRSTNAME AS shiptofirstname,
  O.SHIPTOLASTNAME AS shiptolastname,
  O.SHIPZIP AS shipzip,
  O.CARDTYPE AS cardtype,
  O.COURIER AS courier,
  O.CREDITCARD AS creditcard,
  O.EXPRDATE AS exprdate,
  O.LOCALE AS locale,
  O.ORDERDATE AS orderdate,
  O.ORDERID AS orderid,
  OS.LINENUM AS linenum,
  O.TOTALPRICE AS totalprice,
  O.USERID AS userid,
  OS.STATUS AS status
FROM {{schema}}.ORDERS O
INNER JOIN {{schema}}.ORDERSTATUS OS ON O.ORDERID = OS.ORDERID
WHERE O.USERID = :username
ORDER BY O.ORDERDATE
```

FILE: getProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getProduct {

  public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
    return em.createQuery(
            "select p from Product p where p.productId = :productId", Product.class)
        .setParameter("productId", productId);
  }
}
```

FILE: getProduct.jpql | JpqlQuery
```jpql
select p from Product p where p.productId = :productId
```

FILE: getProductListByCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getProductListByCategory {

  public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
    return em.createQuery(
            "select p from Product p where p.categoryId = :categoryId", Product.class)
        .setParameter("categoryId", categoryId);
  }
}
```

FILE: getProductListByCategory.jpql | JpqlQuery
```jpql
select p from Product p where p.categoryId = :categoryId
```

FILE: searchProductList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class searchProductList {

  public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
    return em.createQuery(
            "select p from Product p where lower(p.name) like :keywords", Product.class)
        .setParameter("keywords", keywords);
  }
}
```

FILE: searchProductList.jpql | JpqlQuery
```jpql
select p from Product p where lower(p.name) like :keywords
```

FILE: getSequence.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getSequence {

  public static TypedQuery<Sequence> getSequence(EntityManager em, String name) {
    return em.createQuery("select s from Sequence s where s.name = :name", Sequence.class)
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
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Only select statements are represented as query files; the input's insert/update mapper methods have no corresponding statement bodies and are outside the query-file roles.",
    "The getSequence select was translated in addition to the queries explicitly listed for execution, because it appears in the input mapper XML.",
    "Native SQL is used where the source query spans tables that do not fit a single entity table or returns a scalar projection.",
    "The JPA EntityManager API declares createNativeQuery with an entity result as returning Query rather than TypedQuery, so the returned Hibernate query object is cast to TypedQuery; at runtime Hibernate's native query implements both interfaces.",
    "The Order entity uses orderId together with the joined orderstatus line number as its identifier, so multiple orderstatus rows for one order remain distinct entity rows; the extra lineNumber property is not read by the caller.",
    "The single-column getInventoryQuantity projection uses a Hibernate tuple transformer so each result row is an Object[] of length one.",
    "Nullable numeric source columns mapped to primitive source properties use nullable mapped fields plus primitive-compatible getters that return zero or false for null, matching MyBatis primitive defaulting.",
    "The trimming performed by the source Category, Product, and Item setters is reproduced after entity loading with @PostLoad.",
    "Transient source-only properties such as Account.password, Item.product, LineItem.item/total, and Order.lineItems are retained as non-persistent fields."
  ]
}
```