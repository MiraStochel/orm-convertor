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
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Customers", schema = "{{schema}}")
public class Customer {
    @Id
    @Column(name = "CustomerId", nullable = false)
    private int customerId;

    @Nationalized
    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    @OneToOne(mappedBy = "customer", fetch = FetchType.LAZY)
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
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.MapsId;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Profiles", schema = "{{schema}}")
public class CustomerProfile {
    @Id
    @Column(name = "CustomerId", nullable = false)
    private Integer customerId;

    @Nationalized
    @Column(name = "Nickname", nullable = false, length = 50)
    private String nickname;

    @MapsId
    @OneToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CustomerId", nullable = false)
    private Customer customer;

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

@Entity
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
        return em.createQuery("select o.orderId, o.total from Order o where o.state = Shop.OrderState.Shipped");
    }
}
```

FILE: FindShippedOrders.jpql | JpqlQuery
```jpql
select o.orderId, o.total from Order o where o.state = Shop.OrderState.Shipped
```

FILE: FindBuyerNames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindBuyerNames {
    public static Query findBuyerNames(EntityManager em) {
        return em.createQuery("select o.orderId, b.name from Order o left join o.buyer b");
    }
}
```

FILE: FindBuyerNames.jpql | JpqlQuery
```jpql
select o.orderId, b.name from Order o left join o.buyer b
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindNicknames {
    public static Query findNicknames(EntityManager em) {
        return em.createQuery("select c.customerId, p.nickname from Customer c left join c.profile p");
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery
```jpql
select c.customerId, p.nickname from Customer c left join c.profile p
```

REPORT:
```json
{
  "model": "Claude (made by Anthropic; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Property names are written in Java bean style (CustomerId becomes customerId); class and enum constant names are kept as in the input.",
    "The class ShopContext has no counterpart file: its entity sets and default schema are expressed by the @Entity and @Table annotations.",
    "OrderState is stored by its explicit numeric values 1, 2, 3 through @EnumeratedValue, not by the Java ordinal, and its file has the role JavaEntity because no other role fits an enum.",
    "The optional navigations Buyer and Profile are read with explicit left joins, so orders without a buyer and customers without a profile are returned with null, as in Entity Framework Core.",
    "The associations are declared lazy, because Entity Framework Core does not load navigations unless asked; without bytecode enhancement Hibernate may still load the inverse side Customer.profile eagerly when a Customer entity is loaded, which does not affect the projections.",
    "Keys are assigned by the application, because the key columns of the tables are not identity columns.",
    "The source queries have no ordering, so none was added and the row order is not guaranteed."
  ]
}
```