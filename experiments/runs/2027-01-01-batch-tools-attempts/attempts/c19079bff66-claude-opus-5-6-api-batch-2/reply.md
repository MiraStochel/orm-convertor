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
    private Integer customerId;

    @Nationalized
    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    @OneToOne(mappedBy = "customer", fetch = FetchType.LAZY)
    private CustomerProfile profile;

    public Integer getCustomerId() {
        return customerId;
    }

    public void setCustomerId(Integer customerId) {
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

    @OneToOne(fetch = FetchType.LAZY, optional = false)
    @MapsId
    @JoinColumn(name = "CustomerId", referencedColumnName = "CustomerId", nullable = false)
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
    private Integer orderId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "BuyerCustomerId", referencedColumnName = "CustomerId")
    private Customer buyer;

    @Enumerated(EnumType.ORDINAL)
    @Column(name = "State", nullable = false)
    private OrderState state;

    @Column(name = "Total", nullable = false, precision = 10, scale = 2)
    private BigDecimal total;

    public Integer getOrderId() {
        return orderId;
    }

    public void setOrderId(Integer orderId) {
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
        return em.createQuery(
            "select o.orderId, o.total from Order o where o.state = Shop.OrderState.Shipped");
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
        return em.createQuery(
            "select o.orderId, b.name as buyerName from Order o left join o.buyer b");
    }
}
```

FILE: FindBuyerNames.jpql | JpqlQuery
```jpql
select o.orderId, b.name as buyerName from Order o left join o.buyer b
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindNicknames {
    public static Query findNicknames(EntityManager em) {
        return em.createQuery(
            "select c.customerId, p.nickname as nickname from Customer c left join c.profile p");
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery
```jpql
select c.customerId, p.nickname as nickname from Customer c left join c.profile p
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Property names follow the Java convention with a lower-case first letter (CustomerId becomes customerId); the column names are written explicitly as in the database.",
    "The enum OrderState keeps its database values 1, 2 and 3 through @EnumeratedValue instead of the Java ordinals 0, 1 and 2; its file has the role JavaEntity because the form has no separate role for enums.",
    "The optional navigations Order.Buyer and Customer.Profile are read with explicit left joins, so that orders without a buyer and customers without a profile are returned with null, as Entity Framework Core does.",
    "CustomerProfile shares its primary key with Customer, mapped with @MapsId on the column CustomerId.",
    "Associations are declared lazy because Entity Framework Core does not load navigations unless asked; without bytecode enhancement Hibernate may still load the inverse side Customer.profile eagerly when a Customer entity is loaded, which none of the queries does.",
    "NVARCHAR columns are marked with Hibernate's @Nationalized.",
    "The source queries have no ordering, so no order of the rows is guaranteed in the translation either."
  ]
}
```