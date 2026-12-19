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
    @Column(name = "CustomerId", nullable = false)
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
import jakarta.persistence.FetchType;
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

    @Column(name = "Nickname", length = 50, nullable = false)
    private String nickname;

    @OneToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CustomerId", referencedColumnName = "CustomerId", insertable = false, updatable = false)
    private Customer customer;

    public CustomerProfile() {
    }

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

import java.math.BigDecimal;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Converter;
import jakarta.persistence.Entity;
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
    @Column(name = "OrderId", nullable = false)
    private int orderId;

    @ManyToOne
    @JoinColumn(name = "BuyerCustomerId")
    private Customer buyer;

    @Convert(converter = Order.OrderStateConverter.class)
    @Column(name = "State", nullable = false)
    private OrderState state;

    @Column(name = "Total", nullable = false, precision = 10, scale = 2)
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

    @Converter
    public static class OrderStateConverter implements AttributeConverter<OrderState, Integer> {

        public OrderStateConverter() {
        }

        @Override
        public Integer convertToDatabaseColumn(OrderState attribute) {
            return attribute == null ? null : attribute.getValue();
        }

        @Override
        public OrderState convertToEntityAttribute(Integer dbData) {
            if (dbData == null) {
                return null;
            }
            for (OrderState s : OrderState.values()) {
                if (s.getValue() == dbData) {
                    return s;
                }
            }
            throw new IllegalArgumentException("Unknown OrderState code: " + dbData);
        }
    }
}
```

FILE: OrderState.java | JavaEntity
```java
package Shop;

public enum OrderState {
    Open(1),
    Shipped(2),
    Closed(3);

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

    public EntityManager getEm() {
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
        final String jpql = "select o.orderId, o.total from Order o where o.state = :state";
        return em.createQuery(jpql)
                .setParameter("state", OrderState.Shipped);
    }
}
```

FILE: FindShippedOrders.jpql | JpqlQuery
```jpql
select o.orderId, o.total from Order o where o.state = :state
```

FILE: FindBuyerNames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindBuyerNames {

    public static Query findBuyerNames(EntityManager em) {
        final String jpql = "select o.orderId, b.name from Order o left join o.buyer b";
        return em.createQuery(jpql);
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
        final String jpql = "select c.customerId, p.nickname from Customer c left join c.profile p";
        return em.createQuery(jpql);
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
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Tables are the EF Core DbSet names in the schema {{schema}}: Customers (Customer), Profiles (CustomerProfile), Orders (Order).",
    "Column names follow EF Core default conventions: CustomerId, Name, Nickname, OrderId, State, Total; the Order.Buyer reference uses the shadow foreign key BuyerCustomerId, which is nullable.",
    "Primary keys are identity columns for Customer and Order; CustomerProfile.CustomerId is both primary key and foreign key to Customers.CustomerId (one-to-one, Profile is the inverse side).",
    "OrderState is stored as int with the values 1, 2, 3 (EF Core default for enums). A Java enum with explicit values and a nested AttributeConverter (inside Order.java) maps it, because Hibernate's ordinal mapping would store 0, 1, 2.",
    "Total is decimal(10,2), mapped as BigDecimal with precision 10 and scale 2.",
    "Entity names equal the class names; JPQL uses the entity name Order, which Hibernate accepts unquoted in from clauses.",
    "FindShippedOrders filters on OrderState.Shipped. The source uses a constant, not a method parameter, so the value is bound inside the method with setParameter, and the JPQL text uses :state.",
    "FindBuyerNames and FindNicknames use left joins, because EF Core's translation of the optional navigations (Buyer!.Name and Profile!.Nickname) keeps rows whose navigation is null.",
    "The source queries have no ORDER BY, so none is added; row order is not guaranteed by either side.",
    "The DbContext's HasDefaultSchema is replaced by the schema attribute on each @Table annotation. ShopContext is translated as a thin wrapper class around EntityManager holding the schema constant, since no configuration or persistence.xml may be written.",
    "Query methods return a raw jakarta.persistence.Query (projection results as Object[]) and do not run the query.",
    "No native SQL is used, so no SqlQuery file is produced.",
    "The IDENTITY generation strategy on the Customer and Order ids is declared only to match the database; the translated code never inserts."
  ]
}
```