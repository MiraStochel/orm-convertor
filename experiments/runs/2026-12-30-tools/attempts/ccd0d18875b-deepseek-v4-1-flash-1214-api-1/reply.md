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
import jakarta.persistence.PrimaryKeyJoinColumn;
import jakarta.persistence.SecondaryTable;
import jakarta.persistence.Table;

@Entity
@Table(name = "account", schema = "{{schema}}")
@SecondaryTable(name = "signon", schema = "{{schema}}",
        pkJoinColumns = @PrimaryKeyJoinColumn(name = "username", referencedColumnName = "userid"))
public class Account implements Serializable {

    private static final long serialVersionUID = 8751282105532159742L;

    @Id
    @Column(name = "userid")
    private String username;

    @Column(name = "password", table = "signon")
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

    @OneToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "userid", referencedColumnName = "userid", insertable = false, updatable = false)
    private Profile profile;

    public Account() {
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

    public Profile getProfile() {
        return profile;
    }

    public void setProfile(Profile profile) {
        this.profile = profile;
    }

    public String getLanguagePreference() {
        return profile != null ? profile.getLanguagePreference() : null;
    }

    public void setLanguagePreference(String languagePreference) {
        if (profile != null) {
            profile.setLanguagePreference(languagePreference);
        }
    }

    public String getFavouriteCategoryId() {
        return profile != null ? profile.getFavouriteCategoryId() : null;
    }

    public void setFavouriteCategoryId(String favouriteCategoryId) {
        if (profile != null) {
            profile.setFavouriteCategoryId(favouriteCategoryId);
        }
    }

    public boolean isListOption() {
        return profile != null && profile.getListOption() != null && profile.getListOption() != 0;
    }

    public boolean getListOption() {
        return isListOption();
    }

    public void setListOption(boolean listOption) {
        if (profile != null) {
            profile.setListOption(listOption ? 1 : 0);
        }
    }

    public boolean isBannerOption() {
        return profile != null && profile.getBannerOption() != null && profile.getBannerOption() != 0;
    }

    public boolean getBannerOption() {
        return isBannerOption();
    }

    public void setBannerOption(boolean bannerOption) {
        if (profile != null) {
            profile.setBannerOption(bannerOption ? 1 : 0);
        }
    }

    public String getBannerName() {
        return profile != null && profile.getBanner() != null ? profile.getBanner().getBannerName() : null;
    }

    public void setBannerName(String bannerName) {
        if (profile != null && profile.getBanner() != null) {
            profile.getBanner().setBannerName(bannerName);
        }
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

@Entity
@Table(name = "bannerdata", schema = "{{schema}}")
public class BannerData implements Serializable {

    private static final long serialVersionUID = 1L;

    @Id
    @Column(name = "favcategory")
    private String favcategory;

    @Column(name = "bannername")
    private String bannerName;

    public BannerData() {
    }

    public String getFavcategory() {
        return favcategory;
    }

    public void setFavcategory(String favcategory) {
        this.favcategory = favcategory;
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

@Entity
@Table(name = "inventory", schema = "{{schema}}")
public class Inventory implements Serializable {

    private static final long serialVersionUID = 1L;

    @Id
    @Column(name = "itemid")
    private String itemId;

    @Column(name = "qty")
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
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "productid", referencedColumnName = "productid")
    private Product product;

    @OneToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "itemid", referencedColumnName = "itemid", insertable = false, updatable = false)
    private Inventory inventory;

    public Item() {
    }

    public String getItemId() {
        return itemId;
    }

    public void setItemId(String itemId) {
        this.itemId = itemId;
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

    public int getSupplierId() {
        return supplierId;
    }

    public void setSupplierId(int supplierId) {
        this.supplierId = supplierId;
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

    public Product getProduct() {
        return product;
    }

    public void setProduct(Product product) {
        this.product = product;
    }

    public Inventory getInventory() {
        return inventory;
    }

    public void setInventory(Inventory inventory) {
        this.inventory = inventory;
    }

    public int getQuantity() {
        return inventory != null ? inventory.getQuantity() : 0;
    }

    public void setQuantity(int quantity) {
        if (inventory != null) {
            inventory.setQuantity(quantity);
        }
    }
}
```

FILE: LineItem.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Objects;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import jakarta.persistence.Transient;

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

    public int getQuantity() {
        return quantity;
    }

    public void setQuantity(int quantity) {
        this.quantity = quantity;
    }

    public BigDecimal getUnitPrice() {
        return unitPrice;
    }

    public void setUnitPrice(BigDecimal unitPrice) {
        this.unitPrice = unitPrice;
    }

    public Item getItem() {
        return item;
    }

    public void setItem(Item item) {
        this.item = item;
    }

    public BigDecimal getTotal() {
        return total;
    }

    public void setTotal(BigDecimal total) {
        this.total = total;
    }

    public static class LineItemId implements Serializable {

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
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof LineItemId)) {
                return false;
            }
            LineItemId that = (LineItemId) o;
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

import java.io.Serializable;
import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;
import java.util.Objects;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Transient;

import org.hibernate.annotations.Subselect;

@Entity
@Subselect("select o.orderid as orderid, s.linenum as linenum, s.status as status, o.userid as userid, o.orderdate as orderdate, o.shipaddr1 as shipaddr1, o.shipaddr2 as shipaddr2, o.shipcity as shipcity, o.shipstate as shipstate, o.shipzip as shipzip, o.shipcountry as shipcountry, o.billaddr1 as billaddr1, o.billaddr2 as billaddr2, o.billcity as billcity, o.billstate as billstate, o.billzip as billzip, o.billcountry as billcountry, o.courier as courier, o.totalprice as totalprice, o.billtofirstname as billtofirstname, o.billtolastname as billtolastname, o.shiptofirstname as shiptofirstname, o.shiptolastname as shiptolastname, o.creditcard as creditcard, o.exprdate as exprdate, o.cardtype as cardtype, o.locale as locale from {{schema}}.orders o inner join {{schema}}.orderstatus s on o.orderid = s.orderid")
@IdClass(Order.OrderId.class)
public class Order implements Serializable {

    private static final long serialVersionUID = 6321792448424424931L;

    @Id
    @Column(name = "orderid")
    private int orderId;

    @Id
    @Column(name = "linenum")
    private int lineNumber;

    @Column(name = "status")
    private String status;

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

    @Transient
    private List<LineItem> lineItems = new ArrayList<>();

    public Order() {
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

    public String getStatus() {
        return status;
    }

    public void setStatus(String status) {
        this.status = status;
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

    public List<LineItem> getLineItems() {
        return lineItems;
    }

    public void setLineItems(List<LineItem> lineItems) {
        this.lineItems = lineItems;
    }

    public static class OrderId implements Serializable {

        private static final long serialVersionUID = 1L;

        public int orderId;
        public int lineNumber;

        public OrderId() {
        }

        public OrderId(int orderId, int lineNumber) {
            this.orderId = orderId;
            this.lineNumber = lineNumber;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) {
                return true;
            }
            if (!(o instanceof OrderId)) {
                return false;
            }
            OrderId that = (OrderId) o;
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

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "product", schema = "{{schema}}")
public class Product implements Serializable {

    private static final long serialVersionUID = -7492639752670189553L;

    @Id
    @Column(name = "productid")
    private String productId;

    @Column(name = "name")
    private String name;

    @Column(name = "descn")
    private String description;

    @Column(name = "category")
    private String categoryId;

    public Product() {
    }

    public String getProductId() {
        return productId;
    }

    public void setProductId(String productId) {
        this.productId = productId;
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

    public String getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(String categoryId) {
        this.categoryId = categoryId;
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
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "profile", schema = "{{schema}}")
public class Profile implements Serializable {

    private static final long serialVersionUID = 1L;

    @Id
    @Column(name = "userid")
    private String userId;

    @Column(name = "langpref")
    private String languagePreference;

    @Column(name = "mylistopt")
    private Integer listOption;

    @Column(name = "banneropt")
    private Integer bannerOption;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "favcategory", referencedColumnName = "favcategory")
    private BannerData banner;

    public Profile() {
    }

    public String getUserId() {
        return userId;
    }

    public void setUserId(String userId) {
        this.userId = userId;
    }

    public String getLanguagePreference() {
        return languagePreference;
    }

    public void setLanguagePreference(String languagePreference) {
        this.languagePreference = languagePreference;
    }

    public String getFavouriteCategoryId() {
        return banner != null ? banner.getFavcategory() : null;
    }

    public void setFavouriteCategoryId(String favouriteCategoryId) {
        if (banner != null) {
            banner.setFavcategory(favouriteCategoryId);
        }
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

    public BannerData getBanner() {
        return banner;
    }

    public void setBanner(BannerData banner) {
        this.banner = banner;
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

public class GetAccountByUsername {

    public static TypedQuery<Account> getAccountByUsername(EntityManager em, String username) {
        return em.createQuery(
                "select a from Account a join fetch a.profile p join fetch p.banner b where a.username = :username and a.password is not null",
                Account.class)
                .setParameter("username", username);
    }
}
```

FILE: GetAccountByUsername.jpql | JpqlQuery
```jpql
select a from Account a join fetch a.profile p join fetch p.banner b where a.username = :username and a.password is not null
```

FILE: GetAccountByUsernameAndPassword.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAccountByUsernameAndPassword {

    public static TypedQuery<Account> getAccountByUsernameAndPassword(EntityManager em, String username, String password) {
        return em.createQuery(
                "select a from Account a join fetch a.profile p join fetch p.banner b where a.username = :username and a.password = :password",
                Account.class)
                .setParameter("username", username)
                .setParameter("password", password);
    }
}
```

FILE: GetAccountByUsernameAndPassword.jpql | JpqlQuery
```jpql
select a from Account a join fetch a.profile p join fetch p.banner b where a.username = :username and a.password = :password
```

FILE: GetCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategory {

    public static TypedQuery<Category> getCategory(EntityManager em, String categoryId) {
        return em.createQuery("select c from Category c where c.categoryId = :categoryId", Category.class)
                .setParameter("categoryId", categoryId);
    }
}
```

FILE: GetCategory.jpql | JpqlQuery
```jpql
select c from Category c where c.categoryId = :categoryId
```

FILE: GetCategoryList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetCategoryList {

    public static TypedQuery<Category> getCategoryList(EntityManager em) {
        return em.createQuery("select c from Category c", Category.class);
    }
}
```

FILE: GetCategoryList.jpql | JpqlQuery
```jpql
select c from Category c
```

FILE: GetItemListByProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItemListByProduct {

    public static TypedQuery<Item> getItemListByProduct(EntityManager em, String productId) {
        return em.createQuery(
                "select i from Item i join fetch i.product p where p.productId = :productId",
                Item.class)
                .setParameter("productId", productId);
    }
}
```

FILE: GetItemListByProduct.jpql | JpqlQuery
```jpql
select i from Item i join fetch i.product p where p.productId = :productId
```

FILE: GetItem.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetItem {

    public static TypedQuery<Item> getItem(EntityManager em, String itemId) {
        return em.createQuery(
                "select i from Item i join fetch i.product p join fetch i.inventory v where i.itemId = :itemId",
                Item.class)
                .setParameter("itemId", itemId);
    }
}
```

FILE: GetItem.jpql | JpqlQuery
```jpql
select i from Item i join fetch i.product p join fetch i.inventory v where i.itemId = :itemId
```

FILE: GetInventoryQuantity.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetInventoryQuantity {

    public static Query getInventoryQuantity(EntityManager em, String itemId) {
        return em.createQuery("select i.quantity as `value` from Inventory i where i.itemId = :itemId")
                .setParameter("itemId", itemId);
    }
}
```

FILE: GetInventoryQuantity.jpql | JpqlQuery
```jpql
select i.quantity as `value` from Inventory i where i.itemId = :itemId
```

FILE: GetLineItemsByOrderId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetLineItemsByOrderId {

    public static TypedQuery<LineItem> getLineItemsByOrderId(EntityManager em, int orderId) {
        return em.createQuery("select l from LineItem l where l.orderId = :orderId", LineItem.class)
                .setParameter("orderId", orderId);
    }
}
```

FILE: GetLineItemsByOrderId.jpql | JpqlQuery
```jpql
select l from LineItem l where l.orderId = :orderId
```

FILE: GetOrder.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrder {

    public static TypedQuery<Order> getOrder(EntityManager em, int orderId) {
        return em.createQuery("select o from Order o where o.orderId = :orderId", Order.class)
                .setParameter("orderId", orderId);
    }
}
```

FILE: GetOrder.jpql | JpqlQuery
```jpql
select o from Order o where o.orderId = :orderId
```

FILE: GetOrdersByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrdersByUsername {

    public static TypedQuery<Order> getOrdersByUsername(EntityManager em, String username) {
        return em.createQuery(
                "select o from Order o where o.username = :username order by o.orderDate",
                Order.class)
                .setParameter("username", username);
    }
}
```

FILE: GetOrdersByUsername.jpql | JpqlQuery
```jpql
select o from Order o where o.username = :username order by o.orderDate
```

FILE: GetProduct.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProduct {

    public static TypedQuery<Product> getProduct(EntityManager em, String productId) {
        return em.createQuery("select p from Product p where p.productId = :productId", Product.class)
                .setParameter("productId", productId);
    }
}
```

FILE: GetProduct.jpql | JpqlQuery
```jpql
select p from Product p where p.productId = :productId
```

FILE: GetProductListByCategory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetProductListByCategory {

    public static TypedQuery<Product> getProductListByCategory(EntityManager em, String categoryId) {
        return em.createQuery("select p from Product p where p.categoryId = :categoryId", Product.class)
                .setParameter("categoryId", categoryId);
    }
}
```

FILE: GetProductListByCategory.jpql | JpqlQuery
```jpql
select p from Product p where p.categoryId = :categoryId
```

FILE: SearchProductList.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class SearchProductList {

    public static TypedQuery<Product> searchProductList(EntityManager em, String keywords) {
        return em.createQuery("select p from Product p where lower(p.name) like :keywords", Product.class)
                .setParameter("keywords", keywords);
    }
}
```

FILE: SearchProductList.jpql | JpqlQuery
```jpql
select p from Product p where lower(p.name) like :keywords
```

REPORT:
```json
{
  "model": "OpenAI GPT-4.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All classes use package Shop as instructed.",
    "Account maps the account table with a secondary table for signon (password) and a read-only association to Profile; Profile maps to profile and has an association to BannerData; the Account queries use inner join fetch on profile and banner and filter signon existence by password is not null.",
    "Order is mapped with a Hibernate @Subselect over the inner join of orders and orderstatus and a composite identifier (orderid, linenum), so every orderstatus row produces its own Order row exactly like the source join, even when an order has several orderstatus rows.",
    "LineItem and Order use nested static IdClass classes; Order has an additional mapped lineNumber identifier property required by the composite identity.",
    "Inventory is mapped as its own entity; Item references it through a read-only shared-primary-key association and exposes quantity through a delegating getter.",
    "For getInventoryQuantity the JPQL projection selects Inventory.quantity aliased as `value`; the projection method returns jakarta.persistence.Query.",
    "Query Java files use PascalCase class/file names and camelCase method names matching the source query names, with matching PascalCase .jpql files."
  ]
}
```