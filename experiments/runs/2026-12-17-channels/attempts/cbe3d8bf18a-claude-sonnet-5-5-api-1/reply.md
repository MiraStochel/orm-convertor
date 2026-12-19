FILE: OrderState.java | JavaEntity
```java
package Shop;

import jakarta.persistence.EnumeratedValue;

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

FILE: Customer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "Customers", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private int customerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    @OneToOne(mappedBy = "customer")
    private CustomerProfile profile;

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
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "Profiles", schema = "{{schema}}")
public class CustomerProfile {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private int customerId;

    @Column(name = "Nickname", nullable = false, length = 50)
    private String nickname;

    @OneToOne
    @JoinColumn(name = "CustomerId", insertable = false, updatable = false)
    private Customer customer;

    public int getCustomerId() {
        return customerId;
    }

    public void setCustomerId(int customerId) {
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.EnumType;
import jakarta.persistence.Enumerated;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity(name = "ShopOrder")
@Table(name = "Orders", schema = "{{schema}}")
public class Order {

    @Id
    @Column(name = "OrderId", nullable = false)
    private int orderId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "BuyerCustomerId")
    private Customer buyer;

    @Enumerated(EnumType.ORDINAL)
    @Column(name = "State", nullable = false)
    private OrderState state;

    @Column(name = "Total", nullable = false, precision = 10, scale = 2)
    private BigDecimal total;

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

FILE: FindShippedOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindShippedOrders {

    public static Query findShippedOrders(EntityManager em) {
        String jpql = "select o.orderId, o.total from ShopOrder o where o.state = Shop.OrderState.Shipped";
        return em.createQuery(jpql);
    }
}
```

FILE: FindShippedOrders.jpql | JpqlQuery
```
select o.orderId, o.total from ShopOrder o where o.state = Shop.OrderState.Shipped
```

FILE: FindBuyerNames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindBuyerNames {

    public static Query findBuyerNames(EntityManager em) {
        String jpql = "select o.orderId, b.name from ShopOrder o left join o.buyer b";
        return em.createQuery(jpql);
    }
}
```

FILE: FindBuyerNames.jpql | JpqlQuery
```
select o.orderId, b.name from ShopOrder o left join o.buyer b
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindNicknames {

    public static Query findNicknames(EntityManager em) {
        String jpql = "select c.customerId, p.nickname from Customer c left join c.profile p";
        return em.createQuery(jpql);
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery
```
select c.customerId, p.nickname from Customer c left join c.profile p
```

REPORT:
```json
{
  "model": "Claude (Anthropic), model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs holds only the schema setting and DbSets; it has no Java counterpart, since the schema is written in each @Table annotation and no configuration is allowed. No file is emitted for it.",
    "The C# enum OrderState becomes a Java enum file, delivered with the JavaEntity role. It keeps the constant names Open, Shipped and Closed. It is stored as an int with the values 1, 2 and 3, using @EnumeratedValue (Jakarta Persistence 3.2) together with @Enumerated(ORDINAL).",
    "Java fields use camelCase names (orderId, buyer, ...) with matching getters and setters. JPQL uses these attribute names.",
    "The Order entity is named ShopOrder (@Entity(name)) because 'Order' is a JPQL keyword. The Java class is still Order and the table is still Orders.",
    "The EF queries navigate optional relations (Buyer, Profile), which EF translates to left joins, so the JPQL uses explicit left joins. Orders without a buyer and customers without a profile are therefore kept, with null for the name or nickname.",
    "CustomerProfile maps CustomerId as the basic @Id and also as a read-only one-to-one to Customer on the same column. Customer.profile is the inverse side (mappedBy).",
    "The enum literal in the first query is written fully qualified (Shop.OrderState.Shipped), which Hibernate 7 accepts in JPQL.",
    "Projection queries return Query (not TypedQuery), and each row is an Object[] in the order of the source anonymous-type members."
  ]
}
```