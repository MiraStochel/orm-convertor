FILE: Account.java | JavaEntity
```java
package Shop;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.PrimaryKeyJoinColumn;
import jakarta.persistence.SecondaryTable;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

/**
 * The Class Account.
 */
@Entity
@Table(name = "ACCOUNT", schema = "{{schema}}")
@SecondaryTable(name = "PROFILE", schema = "{{schema}}",
    pkJoinColumns = @PrimaryKeyJoinColumn(name = "USERID", referencedColumnName = "USERID"))
public class Account implements Serializable {

  private static final long serialVersionUID = 8751282105532159742L;

  @Id
  @Column(name = "USERID")
  private String username;
  @Transient
  private String password;
  @Column(name = "EMAIL")
  private String email;
  @Column(name = "FIRSTNAME")
  private String firstName;
  @Column(name = "LASTNAME")
  private String lastName;
  @Column(name = "STATUS")
  private String status;
  @Column(name = "ADDR1")
  private String address1;
  @Column(name = "ADDR2")
  private String address2;
  @Column(name = "CITY")
  private String city;
  @Column(name = "STATE")
  private String state;
  @Column(name = "ZIP")
  private String zip;
  @Column(name = "COUNTRY")
  private String country;
  @Column(name = "PHONE")
  private String phone;
  @Column(name = "FAVCATEGORY", table = "PROFILE")
  private String favouriteCategoryId;
  @Column(name = "LANGPREF", table = "PROFILE")
  private String languagePreference;
  @Column(name = "MYLISTOPT", table = "PROFILE")
  private boolean listOption;
  @Column(name = "BANNEROPT", table = "PROFILE")
  private boolean bannerOption;
  @Transient
  private String bannerName;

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

  public String getFavouriteCategoryId() { return favouriteCategoryId; }
  public void setFavouriteCategoryId(String favouriteCategoryId) { this.favouriteCategoryId = favouriteCategoryId; }

  public String getLanguagePreference() { return languagePreference; }
  public void setLanguagePreference(String languagePreference) { this.languagePreference = languagePreference; }

  public boolean isListOption() { return listOption; }
  public void setListOption(boolean listOption) { this.listOption = listOption; }

  public boolean isBannerOption() { return bannerOption; }
  public void setBannerOption(boolean bannerOption) { this.bannerOption = bannerOption; }

  public String getBannerName() { return bannerName; }
  public void setBannerName(String bannerName) { this.bannerName = bannerName; }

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
@Table(name = "CATEGORY", schema = "{{schema}}")
public class Category implements Serializable {

  private static final long serialVersionUID = 3992469837058393712L;

  @Id
  @Column(name = "CATID")
  private String categoryId;
  @Column(name = "NAME")
  private String name;
  @Column(name = "DESCN")
  private String description;

  public String getCategoryId() { return categoryId; }
  public void setCategoryId(String categoryId) { this.categoryId = categoryId.trim(); }

  public String getName() { return name; }
  public void setName(String name) { this.name = name; }

  public String getDescription() { return description; }
  public void setDescription(String description) { this.description = description; }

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
import jakarta.persistence.ManyToOne;
import jakarta.persistence.PrimaryKeyJoinColumn;
import jakarta.persistence.SecondaryTable;
import jakarta.persistence.Table;

/**
 * The Class Item.
 */
@Entity
@Table(name = "ITEM", schema = "{{schema}}")
@SecondaryTable(name = "INVENTORY", schema = "{{schema}}",
    pkJoinColumns = @PrimaryKeyJoinColumn(name = "ITEMID", referencedColumnName = "ITEMID"))
public class Item implements Serializable {

  private static final long serialVersionUID = -2159121673445254631L;

  @Id
  @Column(name = "ITEMID")
  private String itemId;
  @Column(name = "LISTPRICE")
  private BigDecimal listPrice;
  @Column(name = "UNITCOST")
  private BigDecimal unitCost;
  @Column(name = "SUPPLIER")
  private int supplierId;
  @Column(name = "STATUS")
  private String status;
  @Column(name = "ATTR1")
  private String attribute1;
  @Column(name = "ATTR2")
  private String attribute2;
  @Column(name = "ATTR3")
  private String attribute3;
  @Column(name = "ATTR4")
  private String attribute4;
  @Column(name = "ATTR5")
  private String attribute5;
  @ManyToOne(fetch = FetchType.LAZY)
  @JoinColumn(name = "PRODUCTID", referencedColumnName = "PRODUCTID")
  private Product product;
  @Column(name = "QTY", table = "INVENTORY")
  private int quantity;

  public String getItemId() { return itemId; }
  public void setItemId(String itemId) { this.itemId = itemId.trim(); }

  public int getQuantity() { return quantity; }
  public void setQuantity(int quantity) { this.quantity = quantity; }

  public Product getProduct() { return product; }
  public void setProduct(Product product) { this.product = product; }

  public int getSupplierId() { return supplierId; }
  public void setSupplierId(int supplierId) { this.supplierId = supplierId; }

  public BigDecimal getListPrice() { return listPrice; }
  public void setListPrice(BigDecimal listPrice) { this.listPrice = listPrice; }

  public BigDecimal getUnitCost() { return unitCost; }
  public void setUnitCost(BigDecimal unitCost) { this.unitCost = unitCost; }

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

  @Override
  public String toString() {
    return "(" + getItemId() + "-" + getProduct().getProductId() + ")";
  }

}
```

FILE: LineItem.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Objects;
import java.util.Optional;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

/**
 * The Class LineItem.
 */
@Entity
@Table(name = "LINEITEM", schema = "{{schema}}")
@IdClass(LineItem.LineItemId.class)
public class LineItem implements Serializable {

  private static final long serialVersionUID = 6804536240033522156L;

  @Id
  @Column(name = "ORDERID")
  private int orderId;
  @Id
  @Column(name = "LINENUM")
  private int lineNumber;
  @Column(name = "QUANTITY")
  private int quantity;
  @Column(name = "ITEMID")
  private String itemId;
  @Column(name = "UNITPRICE")
  private BigDecimal unitPrice;
  @ManyToOne(fetch = FetchType.LAZY)
  @JoinColumn(name = "ITEMID", referencedColumnName = "ITEMID", insertable = false, updatable = false)
  private Item item;
  @Transient
  private BigDecimal total;

  public LineItem() {
  }

  public int getOrderId() { return orderId; }
  public void setOrderId(int orderId) { this.orderId = orderId; }

  public int getLineNumber() { return lineNumber; }
  public void setLineNumber(int lineNumber) { this.lineNumber = lineNumber; }

  public String getItemId() { return itemId; }
  public void setItemId(String itemId) { this.itemId = itemId; }

  public BigDecimal getUnitPrice() { return unitPrice; }
  public void setUnitPrice(BigDecimal unitprice) { this.unitPrice = unitprice; }

  public BigDecimal getTotal() { return total; }

  public Item getItem() { return item; }
  public void setItem(Item item) {
    this.item = item;
    calculateTotal();
  }

  public int getQuantity() { return quantity; }
  public void setQuantity(int quantity) {
    this.quantity = quantity;
    calculateTotal();
  }

  private void calculateTotal() {
    total = Optional.ofNullable(item).map(Item::getListPrice).map(v -> v.multiply(new BigDecimal(quantity)))
        .orElse(null);
  }

  /**
   * Composite key of LineItem.
   */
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

    public int getOrderId() { return orderId; }
    public void setOrderId(int orderId) { this.orderId = orderId; }

    public int getLineNumber() { return lineNumber; }
    public void setLineNumber(int lineNumber) { this.lineNumber = lineNumber; }

    @Override
    public boolean equals(Object o) {
      if (this == o) {
        return true;
      }
      if (!(o instanceof LineItemId other)) {
        return false;
      }
      return orderId == other.orderId && lineNumber == other.lineNumber;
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

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.List;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.PrimaryKeyJoinColumn;
import jakarta.persistence.SecondaryTable;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

/**
 * The Class Order.
 */
@Entity
@Table(name = "ORDERS", schema = "{{schema}}")
@SecondaryTable(name = "ORDERSTATUS", schema = "{{schema}}",
    pkJoinColumns = @PrimaryKeyJoinColumn(name = "ORDERID", referencedColumnName = "ORDERID"))
public class Order implements Serializable {

  private static final long serialVersionUID = 6321792448424424931L;

  @Id
  @Column(name = "ORDERID")
  private int orderId;
  @Column(name = "USERID")
  private String username;
  @Column(name = "ORDERDATE")
  private LocalDateTime orderDate;
  @Column(name = "SHIPADDR1")
  private String shipAddress1;
  @Column(name = "SHIPADDR2")
  private String shipAddress2;
  @Column(name = "SHIPCITY")
  private String shipCity;
  @Column(name = "SHIPSTATE")
  private String shipState;
  @Column(name = "SHIPZIP")
  private String shipZip;
  @Column(name = "SHIPCOUNTRY")
  private String shipCountry;
  @Column(name = "BILLADDR1")
  private String billAddress1;
  @Column(name = "BILLADDR2")
  private String billAddress2;
  @Column(name = "BILLCITY")
  private String billCity;
  @Column(name = "BILLSTATE")
  private String billState;
  @Column(name = "BILLZIP")
  private String billZip;
  @Column(name = "BILLCOUNTRY")
  private String billCountry;
  @Column(name = "COURIER")
  private String courier;
  @Column(name = "TOTALPRICE")
  private BigDecimal totalPrice;
  @Column(name = "BILLTOFIRSTNAME")
  private String billToFirstName;
  @Column(name = "BILLTOLASTNAME")
  private String billToLastName;
  @Column(name = "SHIPTOFIRSTNAME")
  private String shipToFirstName;
  @Column(name = "SHIPTOLASTNAME")
  private String shipToLastName;
  @Column(name = "CREDITCARD")
  private String creditCard;
  @Column(name = "EXPRDATE")
  private String expiryDate;
  @Column(name = "CARDTYPE")
  private String cardType;
  @Column(name = "LOCALE")
  private String locale;
  @Column(name = "STATUS", table = "ORDERSTATUS")
  private String status;
  @Transient
  private List<LineItem> lineItems = new ArrayList<>();

  private static final DateTimeFormatter ORDER_DATE_FORMATTER = DateTimeFormatter.ofPattern("yyyy/MM/dd HH:mm:ss");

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
  public void setBillToFirstName(String billToFirstName) { this.billToFirstName = billToFirstName; }

  public String getBillToLastName() { return billToLastName; }
  public void setBillToLastName(String billToLastName) { this.billToLastName = billToLastName; }

  public String getShipToFirstName() { return shipToFirstName; }
  public void setShipToFirstName(String shipFoFirstName) { this.shipToFirstName = shipFoFirstName; }

  public String getShipToLastName() { return shipToLastName; }
  public void setShipToLastName(String shipToLastName) { this.shipToLastName = shipToLastName; }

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

  public void setLineItems(List<LineItem> lineItems) { this.lineItems = lineItems; }
  public List<LineItem> getLineItems() { return lineItems; }

  public void addLineItem(LineItem lineItem) {
    lineItems.add(lineItem);
  }

  public String getFormattedOrderDate() {
    return orderDate.format(ORDER_DATE_FORMATTER);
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
@Table(name = "PRODUCT", schema = "{{schema}}")
public class Product implements Serializable {

  private static final long serialVersionUID = -7492639752670189553L;

  @Id
  @Column(name = "PRODUCTID")
  private String productId;
  @Column(name = "CATEGORY")
  private String categoryId;
  @Column(name = "NAME")
  private String name;
  @Column(name = "DESCN")
  private String description;

  public String getProductId() { return productId; }
  public void setProductId(String productId) { this.productId = productId.trim(); }

  public String getCategoryId() { return categoryId; }
  public void setCategoryId(String categoryId) { this.categoryId = categoryId; }

  public String getName() { return name; }
  public void setName(String name) { this.name = name; }

  public String getDescription() { return description; }
  public void setDescription(String description) { this.description = description; }

  @Override
  public String toString() {
    return getName();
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
@Table(name = "SEQUENCE", schema = "{{schema}}")
public class Sequence implements Serializable {

  private static final long serialVersionUID = 8278780133180137281L;

  @Id
  @Column(name = "NAME")
  private String name;
  @Column(name = "NEXTID")
  private int nextId;

  public Sequence() {
  }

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

FILE: getCategoryList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getCategoryList {

    public static TypedQuery<Category> getCategoryList(EntityManager em) {
        String jpql = "SELECT c FROM Category c";
        return em.createQuery(jpql, Category.class);
    }
}
```

FILE: getCategoryList.jpql | JpqlQuery
```
SELECT c FROM Category c
```

FILE: getCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getCategory {

    public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
        String jpql = "SELECT c FROM Category c WHERE c.categoryId = :categoryId";
        return em.createQuery(jpql, Category.class).setParameter("categoryId", categoryId);
    }
}
```

FILE: getCategory.jpql | JpqlQuery
```
SELECT c FROM Category c WHERE c.categoryId = :categoryId
```

FILE: getProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getProduct {

    public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
        String jpql = "SELECT p FROM Product p WHERE p.productId = :productId";
        return em.createQuery(jpql, Product.class).setParameter("productId", productId);
    }
}
```

FILE: getProduct.jpql | JpqlQuery
```
SELECT p FROM Product p WHERE p.productId = :productId
```

FILE: getProductListByCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getProductListByCategory {

    public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
        String jpql = "SELECT p FROM Product p WHERE p.categoryId = :categoryId";
        return em.createQuery(jpql, Product.class).setParameter("categoryId", categoryId);
    }
}
```

FILE: getProductListByCategory.jpql | JpqlQuery
```
SELECT p FROM Product p WHERE p.categoryId = :categoryId
```

FILE: searchProductList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class searchProductList {

    public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
        String jpql = "SELECT p FROM Product p WHERE lower(p.name) LIKE :keywords";
        return em.createQuery(jpql, Product.class).setParameter("keywords", keywords);
    }
}
```

FILE: searchProductList.jpql | JpqlQuery
```
SELECT p FROM Product p WHERE lower(p.name) LIKE :keywords
```

FILE: getSequence.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getSequence {

    public static TypedQuery<Sequence> getSequence(EntityManager em, String name) {
        String jpql = "SELECT s FROM Sequence s WHERE s.name = :name";
        return em.createQuery(jpql, Sequence.class).setParameter("name", name);
    }
}
```

FILE: getSequence.jpql | JpqlQuery
```
SELECT s FROM Sequence s WHERE s.name = :name
```

FILE: getItemListByProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getItemListByProduct {

    public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
        String jpql = "SELECT i FROM Item i JOIN i.product p WHERE p.productId = :productId";
        return em.createQuery(jpql, Item.class).setParameter("productId", productId);
    }
}
```

FILE: getItemListByProduct.jpql | JpqlQuery
```
SELECT i FROM Item i JOIN i.product p WHERE p.productId = :productId
```

FILE: getLineItemsByOrderId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class getLineItemsByOrderId {

    public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
        String jpql = "SELECT l FROM LineItem l WHERE l.orderId = :orderId";
        return em.createQuery(jpql, LineItem.class).setParameter("orderId", orderId);
    }
}
```

FILE: getLineItemsByOrderId.jpql | JpqlQuery
```
SELECT l FROM LineItem l WHERE l.orderId = :orderId
```

FILE: getItem.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getItem {

    public static Query getItem(EntityManager em, String itemId) {
        String sql = """
            SELECT
              I.ITEMID,
              I.LISTPRICE,
              I.UNITCOST,
              I.SUPPLIER,
              I.PRODUCTID,
              I.STATUS,
              I.ATTR1,
              I.ATTR2,
              I.ATTR3,
              I.ATTR4,
              I.ATTR5,
              V.QTY
            FROM {{schema}}.ITEM I
            INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID
            INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
            WHERE I.ITEMID = :itemId
            """;
        return em.createNativeQuery(sql, Item.class).setParameter("itemId", itemId);
    }
}
```

FILE: getItem.sql | SqlQuery
```sql
SELECT
  I.ITEMID,
  I.LISTPRICE,
  I.UNITCOST,
  I.SUPPLIER,
  I.PRODUCTID,
  I.STATUS,
  I.ATTR1,
  I.ATTR2,
  I.ATTR3,
  I.ATTR4,
  I.ATTR5,
  V.QTY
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

    public static Query getInventoryQuantity(EntityManager em, String itemId) {
        String sql = """
            SELECT QTY AS value
            FROM {{schema}}.INVENTORY
            WHERE ITEMID = :itemId
            """;
        return em.createNativeQuery(sql).setParameter("itemId", itemId);
    }
}
```

FILE: getInventoryQuantity.sql | SqlQuery
```sql
SELECT QTY AS value
FROM {{schema}}.INVENTORY
WHERE ITEMID = :itemId
```

FILE: getOrder.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getOrder {

    public static Query getOrder(EntityManager em, int orderId) {
        String sql = """
            SELECT
              ORDERS.BILLADDR1, ORDERS.BILLADDR2, ORDERS.BILLCITY, ORDERS.BILLCOUNTRY,
              ORDERS.BILLSTATE, ORDERS.BILLTOFIRSTNAME, ORDERS.BILLTOLASTNAME, ORDERS.BILLZIP,
              ORDERS.SHIPADDR1, ORDERS.SHIPADDR2, ORDERS.SHIPCITY, ORDERS.SHIPCOUNTRY,
              ORDERS.SHIPSTATE, ORDERS.SHIPTOFIRSTNAME, ORDERS.SHIPTOLASTNAME, ORDERS.SHIPZIP,
              ORDERS.CARDTYPE, ORDERS.COURIER, ORDERS.CREDITCARD, ORDERS.EXPRDATE,
              ORDERS.LOCALE, ORDERS.ORDERDATE, ORDERS.ORDERID, ORDERS.TOTALPRICE,
              ORDERS.USERID, ORDERSTATUS.STATUS
            FROM {{schema}}.ORDERS
            INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
            WHERE ORDERS.ORDERID = :orderId
            """;
        return em.createNativeQuery(sql, Order.class).setParameter("orderId", orderId);
    }
}
```

FILE: getOrder.sql | SqlQuery
```sql
SELECT
  ORDERS.BILLADDR1, ORDERS.BILLADDR2, ORDERS.BILLCITY, ORDERS.BILLCOUNTRY,
  ORDERS.BILLSTATE, ORDERS.BILLTOFIRSTNAME, ORDERS.BILLTOLASTNAME, ORDERS.BILLZIP,
  ORDERS.SHIPADDR1, ORDERS.SHIPADDR2, ORDERS.SHIPCITY, ORDERS.SHIPCOUNTRY,
  ORDERS.SHIPSTATE, ORDERS.SHIPTOFIRSTNAME, ORDERS.SHIPTOLASTNAME, ORDERS.SHIPZIP,
  ORDERS.CARDTYPE, ORDERS.COURIER, ORDERS.CREDITCARD, ORDERS.EXPRDATE,
  ORDERS.LOCALE, ORDERS.ORDERDATE, ORDERS.ORDERID, ORDERS.TOTALPRICE,
  ORDERS.USERID, ORDERSTATUS.STATUS
FROM {{schema}}.ORDERS
INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
WHERE ORDERS.ORDERID = :orderId
```

FILE: getOrdersByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getOrdersByUsername {

    public static Query getOrdersByUsername(EntityManager em, String username) {
        String sql = """
            SELECT
              ORDERS.BILLADDR1, ORDERS.BILLADDR2, ORDERS.BILLCITY, ORDERS.BILLCOUNTRY,
              ORDERS.BILLSTATE, ORDERS.BILLTOFIRSTNAME, ORDERS.BILLTOLASTNAME, ORDERS.BILLZIP,
              ORDERS.SHIPADDR1, ORDERS.SHIPADDR2, ORDERS.SHIPCITY, ORDERS.SHIPCOUNTRY,
              ORDERS.SHIPSTATE, ORDERS.SHIPTOFIRSTNAME, ORDERS.SHIPTOLASTNAME, ORDERS.SHIPZIP,
              ORDERS.CARDTYPE, ORDERS.COURIER, ORDERS.CREDITCARD, ORDERS.EXPRDATE,
              ORDERS.LOCALE, ORDERS.ORDERDATE, ORDERS.ORDERID, ORDERS.TOTALPRICE,
              ORDERS.USERID, ORDERSTATUS.STATUS
            FROM {{schema}}.ORDERS
            INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
            WHERE ORDERS.USERID = :username
            ORDER BY ORDERS.ORDERDATE
            """;
        return em.createNativeQuery(sql, Order.class).setParameter("username", username);
    }
}
```

FILE: getOrdersByUsername.sql | SqlQuery
```sql
SELECT
  ORDERS.BILLADDR1, ORDERS.BILLADDR2, ORDERS.BILLCITY, ORDERS.BILLCOUNTRY,
  ORDERS.BILLSTATE, ORDERS.BILLTOFIRSTNAME, ORDERS.BILLTOLASTNAME, ORDERS.BILLZIP,
  ORDERS.SHIPADDR1, ORDERS.SHIPADDR2, ORDERS.SHIPCITY, ORDERS.SHIPCOUNTRY,
  ORDERS.SHIPSTATE, ORDERS.SHIPTOFIRSTNAME, ORDERS.SHIPTOLASTNAME, ORDERS.SHIPZIP,
  ORDERS.CARDTYPE, ORDERS.COURIER, ORDERS.CREDITCARD, ORDERS.EXPRDATE,
  ORDERS.LOCALE, ORDERS.ORDERDATE, ORDERS.ORDERID, ORDERS.TOTALPRICE,
  ORDERS.USERID, ORDERSTATUS.STATUS
FROM {{schema}}.ORDERS
INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
WHERE ORDERS.USERID = :username
ORDER BY ORDERS.ORDERDATE
```

FILE: getAccountByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getAccountByUsername {

    public static Query getAccountByUsername(EntityManager em, String username) {
        String sql = """
            SELECT
              SIGNON.USERNAME AS USERID,
              ACCOUNT.EMAIL,
              ACCOUNT.FIRSTNAME,
              ACCOUNT.LASTNAME,
              ACCOUNT.STATUS,
              ACCOUNT.ADDR1,
              ACCOUNT.ADDR2,
              ACCOUNT.CITY,
              ACCOUNT.STATE,
              ACCOUNT.ZIP,
              ACCOUNT.COUNTRY,
              ACCOUNT.PHONE,
              PROFILE.LANGPREF,
              PROFILE.FAVCATEGORY,
              PROFILE.MYLISTOPT,
              PROFILE.BANNEROPT,
              BANNERDATA.BANNERNAME
            FROM {{schema}}.ACCOUNT
            INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
            INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
            INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
            WHERE ACCOUNT.USERID = :username
            """;
        return em.createNativeQuery(sql, Account.class).setParameter("username", username);
    }
}
```

FILE: getAccountByUsername.sql | SqlQuery
```sql
SELECT
  SIGNON.USERNAME AS USERID,
  ACCOUNT.EMAIL,
  ACCOUNT.FIRSTNAME,
  ACCOUNT.LASTNAME,
  ACCOUNT.STATUS,
  ACCOUNT.ADDR1,
  ACCOUNT.ADDR2,
  ACCOUNT.CITY,
  ACCOUNT.STATE,
  ACCOUNT.ZIP,
  ACCOUNT.COUNTRY,
  ACCOUNT.PHONE,
  PROFILE.LANGPREF,
  PROFILE.FAVCATEGORY,
  PROFILE.MYLISTOPT,
  PROFILE.BANNEROPT,
  BANNERDATA.BANNERNAME
FROM {{schema}}.ACCOUNT
INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = :username
```

FILE: getAccountByUsernameAndPassword.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class getAccountByUsernameAndPassword {

    public static Query getAccountByUsernameAndPassword(EntityManager em, String username, String password) {
        String sql = """
            SELECT
              SIGNON.USERNAME AS USERID,
              ACCOUNT.EMAIL,
              ACCOUNT.FIRSTNAME,
              ACCOUNT.LASTNAME,
              ACCOUNT.STATUS,
              ACCOUNT.ADDR1,
              ACCOUNT.ADDR2,
              ACCOUNT.CITY,
              ACCOUNT.STATE,
              ACCOUNT.ZIP,
              ACCOUNT.COUNTRY,
              ACCOUNT.PHONE,
              PROFILE.LANGPREF,
              PROFILE.FAVCATEGORY,
              PROFILE.MYLISTOPT,
              PROFILE.BANNEROPT,
              BANNERDATA.BANNERNAME
            FROM {{schema}}.ACCOUNT
            INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
            INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
            INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
            WHERE ACCOUNT.USERID = :username
              AND SIGNON.PASSWORD = :password
            """;
        return em.createNativeQuery(sql, Account.class)
                .setParameter("username", username)
                .setParameter("password", password);
    }
}
```

FILE: getAccountByUsernameAndPassword.sql | SqlQuery
```sql
SELECT
  SIGNON.USERNAME AS USERID,
  ACCOUNT.EMAIL,
  ACCOUNT.FIRSTNAME,
  ACCOUNT.LASTNAME,
  ACCOUNT.STATUS,
  ACCOUNT.ADDR1,
  ACCOUNT.ADDR2,
  ACCOUNT.CITY,
  ACCOUNT.STATE,
  ACCOUNT.ZIP,
  ACCOUNT.COUNTRY,
  ACCOUNT.PHONE,
  PROFILE.LANGPREF,
  PROFILE.FAVCATEGORY,
  PROFILE.MYLISTOPT,
  PROFILE.BANNEROPT,
  BANNERDATA.BANNERNAME
FROM {{schema}}.ACCOUNT
INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
WHERE ACCOUNT.USERID = :username
  AND SIGNON.PASSWORD = :password
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The schema placeholder {{schema}} is written on every table in table annotations, secondary-table annotations and in every SQL text.",
    "Entities map their primary tables: ACCOUNT, ITEM, PRODUCT, CATEGORY, LINEITEM, ORDERS, SEQUENCE. PROFILE (keyed by USERID), INVENTORY (keyed by ITEMID) and ORDERSTATUS (joined on ORDERID) are mapped as @SecondaryTable with a primary-key join, so their columns are attributes of the owning entity.",
    "The multi-table selects of the MyBatis mappers are kept as native SQL with the same tables, the same INNER JOIN conditions and the same WHERE conditions, so the same rows are returned. Select-list aliases were replaced by the column names the entity maps; the native query result labels must match those column names.",
    "Single-table selects and LineItem queries are JPQL. getItemListByProduct keeps the inner join to PRODUCT as JOIN i.product; it does not join INVENTORY, as in the MyBatis original.",
    "getItemListByProduct loads Item.quantity from INVENTORY through the secondary table, while the MyBatis original left it at 0. The row set is unchanged; the quantity value differs.",
    "Item.quantity is a primitive int. It assumes every ITEM row has an INVENTORY row. A missing row would make the primitive null, which Hibernate cannot assign.",
    "Account.password is transient. No MyBatis select loaded SIGNON.PASSWORD, and mapping it would require the native queries to select it. The SIGNON join stays in the SQL, and the password-query still filters on SIGNON.PASSWORD.",
    "Account.bannerName is transient and is not populated. BANNERDATA joins through PROFILE.FAVCATEGORY, not through a primary key, so it cannot be a secondary table, and no other mapping was found that keeps the entity correct. The INNER JOIN to BANNERDATA is kept in every Account query, so the same rows are returned, but the banner name value is lost in the entity.",
    "Native queries returning entities are created with createNativeQuery(sql, Entity.class) and return jakarta.persistence.Query, since that is the type the framework gives for them. Scalar native query for getInventoryQuantity also returns Query.",
    "Order.lineItems is transient, because no MyBatis Order query loaded line items.",
    "LineItem.item is a lazy ManyToOne over ITEMID with insertable and updatable set to false, because the itemId column carries the same value. LineItem.total is transient and stays null, as the MyBatis result does, because no item is loaded.",
    "LineItem uses @IdClass with the nested public static class LineItem.LineItemId inside LineItem.java, for the composite key ORDERID and LINENUM.",
    "Item.product is a lazy ManyToOne over PRODUCTID. The product columns of the getItem select are not selected; the product is loaded through the association, so the same row values are obtained.",
    "Booleans (MYLISTOPT, BANNEROPT) are assumed to be BIT columns in SQL Server. Date columns (ORDERDATE) are assumed to be datetime, mapped to LocalDateTime.",
    "The methods initOrder(Account, Cart), addLineItem(CartItem) and the LineItem(int, CartItem) constructor were left out, because they need Cart and CartItem, which are not in the input. The input's Account is not used there either.",
    "Field access is used (annotations on fields), so the trim() calls in the setters of categoryId, itemId and productId are not run when Hibernate loads a row. The values are assumed not to be padded.",
    "The entity named Order is used only through native queries, so no JPQL has to name the keyword ORDER.",
    "Each query class is named after its method, as the file naming rule requires (for example getCategory.java declares class getCategory with method getCategory). The SQL and JPQL text is written inline in the Java file and also as its own SqlQuery or JpqlQuery file.",
    "The write statements of the MyBatis XML files were already left out in the input and are not translated. The license headers and excerpt notes of the input were not copied.",
    "The entity Sequence is mapped with the name column NAME as its key and NEXTID as nextId.",
    "The parameter names are the names given in the MyBatis source: username, password, categoryId, productId, itemId, orderId, keywords and name."
  ]
}
```