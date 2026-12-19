FILE: Customer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "Customers", schema = "{{schema}}")
public class Customer {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "CustomerId")
    private int customerId;

    @Column(name = "Name", length = 100, nullable = false)
    private String name;

    @OneToOne(mappedBy = "customer")
    private CustomerProfile profile;

    public Customer() {
    }

    public int getCustomerId() {
        return customerId;
    }

    public void setCustomerId(int customerId) {
        this.customerId = customerId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public CustomerProfile getProfile() {
        return profile;
    }

    public void setProfile(CustomerProfile profile) {
        this.profile = profile;
    }
}
```

FILE: CustomerProfile.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.MapsId;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "Profiles", schema = "{{schema}}")
public class CustomerProfile {

    @Id
    @Column(name = "CustomerId")
    private Integer customerId;

    @Column(name = "Nickname", length = 50, nullable = false)
    private String nickname;

    @OneToOne(optional = false)
    @MapsId
    @JoinColumn(name = "CustomerId")
    private Customer customer;

    public CustomerProfile() {
    }

    public Integer getCustomerId() {
        return customerId;
    }

    public void setCustomerId(Integer customerId) {
        this.customerId = customerId;
    }

    public String getNickname() {
        return nickname;
    }

    public void setNickname(String nickname) {
        this.nickname = nickname;
    }

    public Customer getCustomer() {
        return customer;
    }

    public void setCustomer(Customer customer) {
        this.customer = customer;
    }
}
```

FILE: Order.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.EnumType;
import jakarta.persistence.Enumerated;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "Orders", schema = "{{schema}}")
public class Order {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "OrderId")
    private int orderId;

    @ManyToOne
    @JoinColumn(name = "BuyerCustomerId")
    private Customer buyer;

    @Enumerated(EnumType.ORDINAL)
    @Column(name = "State", nullable = false)
    private OrderState state;

    @Column(name = "Total", precision = 10, scale = 2, nullable = false)
    private BigDecimal total;

    public Order() {
    }

    public int getOrderId() {
        return orderId;
    }

    public void setOrderId(int orderId) {
        this.orderId = orderId;
    }

    public Customer getBuyer() {
        return buyer;
    }

    public void setBuyer(Customer buyer) {
        this.buyer = buyer;
    }

    public OrderState getState() {
        return state;
    }

    public void setState(OrderState state) {
        this.state = state;
    }

    public BigDecimal getTotal() {
        return total;
    }

    public void setTotal(BigDecimal total) {
        this.total = total;
    }
}
```

FILE: OrderState.java | JavaEntity
```java
package Shop;

import org.hibernate.annotations.EnumeratedValue;

public enum OrderState {
    Open(1),
    Shipped(2),
    Closed(3);

    @EnumeratedValue
    private final int value;

    OrderState(int value) {
        this.value = value;
    }

    public int getValue() {
        return value;
    }
}
```

FILE: ShopContext.java | JavaEntity
```java
package Shop;

import jakarta.persistence.EntityManager;

public class ShopContext {

    public static final String DEFAULT_SCHEMA = "{{schema}}";

    private final EntityManager em;

    public ShopContext(EntityManager em) {
        this.em = em;
    }

    public EntityManager getEntityManager() {
        return em;
    }
}
```

FILE: FindShippedOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindShippedOrders {

    public static Query findShippedOrders(EntityManager em) {
        return em.createQuery(
                "SELECT o.orderId, o.total FROM Order o WHERE o.state = Shop.OrderState.Shipped");
    }
}
```

FILE: FindShippedOrders.jpql | JpqlQuery
```
SELECT o.orderId, o.total FROM Order o WHERE o.state = Shop.OrderState.Shipped
```

FILE: FindBuyerNames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindBuyerNames {

    public static Query findBuyerNames(EntityManager em) {
        return em.createQuery(
                "SELECT o.orderId, b.name FROM Order o LEFT JOIN o.buyer b");
    }
}
```

FILE: FindBuyerNames.jpql | JpqlQuery
```
SELECT o.orderId, b.name FROM Order o LEFT JOIN o.buyer b
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindNicknames {

    public static Query findNicknames(EntityManager em) {
        return em.createQuery(
                "SELECT c.customerId, p.nickname FROM Customer c LEFT JOIN c.profile p");
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery
```
SELECT c.customerId, p.nickname FROM Customer c LEFT JOIN c.profile p
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model); exact version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names follow the DbSet names: Customers, Profiles, Orders, all in schema {{schema}} given through @Table.",
    "Column names follow the property names: CustomerId, Name, Nickname, OrderId, State, Total. The foreign key from Orders to Customers is named BuyerCustomerId by EF Core's convention; Profiles.CustomerId is both primary key and foreign key to Customers.CustomerId.",
    "Customer.Profile is the inverse side of a one-to-one relation (mappedBy). CustomerProfile.Customer is mapped with @MapsId, so the primary key is shared with Customers.",
    "Keys are IDENTITY-generated for Customer and Order, as EF Core does for int keys by default. Generation is not used by the queries.",
    "OrderState is stored as its int value (Open=1, Shipped=2, Closed=3), as EF Core does by default. Plain Hibernate ordinal mapping would store 0, 1, 2, so the enum carries its value through @EnumeratedValue.",
    "The JPQL enum literal Shop.OrderState.Shipped relies on Hibernate rendering the enum through its mapped value.",
    "Optional navigations are read through LEFT JOIN, so Order.Buyer and Customer.Profile null cases yield null values, as EF Core's translation does. Hibernate's implicit path joins would drop those rows.",
    "The entity name Order is kept and used unquoted in JPQL, as in the source class name.",
    "ShopContext is translated to a small holder class around EntityManager. Its OnModelCreating default schema is replaced by an explicit schema on every @Table, since no persistence.xml or configuration is allowed.",
    "Total is decimal(10,2) mapped to BigDecimal with precision 10 and scale 2. Name is nvarchar(100) and Nickname is nvarchar(50), both assumed NOT NULL to match the non-nullable C# types.",
    "The source queries have no ORDER BY, so the translated queries have none either; row order is assumed not to matter for comparison.",
    "Each query class is named after its source file without the .query.cs suffix, and the method is that name with a lower-case first letter. The JPQL file is named after the class, FindShippedOrders.jpql, etc.",
    "No native SQL is used, so no SqlQuery file is produced.",
    "The compile target is Java 25 with hibernate-core 7.4.5.Final and jakarta.persistence on the class path, as specified."
  ]
}
```