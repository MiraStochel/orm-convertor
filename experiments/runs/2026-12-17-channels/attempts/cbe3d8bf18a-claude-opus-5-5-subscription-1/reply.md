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
    private Integer customerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    @OneToOne(mappedBy = "customer")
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

@Entity
@Table(name = "Profiles", schema = "{{schema}}")
public class CustomerProfile {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private Integer customerId;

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

    public static OrderState fromValue(int value) {
        for (OrderState state : values()) {
            if (state.value == value) {
                return state;
            }
        }
        throw new IllegalArgumentException("Unknown OrderState value: " + value);
    }
}
```

FILE: OrderStateConverter.java | JavaEntity
```java
package Shop;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Converter;

@Converter
public class OrderStateConverter implements AttributeConverter<OrderState, Integer> {

    @Override
    public Integer convertToDatabaseColumn(OrderState attribute) {
        return attribute == null ? null : attribute.getValue();
    }

    @Override
    public OrderState convertToEntityAttribute(Integer dbData) {
        return dbData == null ? null : OrderState.fromValue(dbData);
    }
}
```

FILE: Order.java | JavaEntity
```java
package Shop;

import java.math.BigDecimal;

import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "Orders", schema = "{{schema}}")
public class Order {

    @Id
    @Column(name = "OrderId", nullable = false)
    private Integer orderId;

    @ManyToOne(fetch = FetchType.LAZY, optional = true)
    @JoinColumn(name = "BuyerCustomerId", nullable = true)
    private Customer buyer;

    @Convert(converter = OrderStateConverter.class)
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
        String jpql = "select o.orderId, o.total from Order o where o.state = :state";
        Query query = em.createQuery(jpql);
        query.setParameter("state", OrderState.Shipped);
        return query;
    }
}
```

FILE: FindShippedOrders.jpql | JpqlQuery
```sql
select o.orderId, o.total from Order o where o.state = :state
```

FILE: FindBuyerNames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindBuyerNames {

    public static Query findBuyerNames(EntityManager em) {
        String jpql = "select o.orderId, b.name from Order o left join o.buyer b";
        return em.createQuery(jpql);
    }
}
```

FILE: FindBuyerNames.jpql | JpqlQuery
```sql
select o.orderId, b.name from Order o left join o.buyer b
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
```sql
select c.customerId, p.nickname from Customer c left join c.profile p
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a 'userEmail' context entry (the user's email address); it was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, date); it was ignored."
  ],
  "assumptions": [
    "Java fields and JPQL attribute names use Java camelCase (customerId, name, profile, nickname, customer, orderId, buyer, state, total); the getters/setters (getCustomerId, getName, ...) keep the input's property names in Java bean form. Class names and query names are unchanged.",
    "OrderState is stored as its explicit integer value (Open=1, Shipped=2, Closed=3), not as the 0-based ordinal, so it is mapped with an explicit AttributeConverter (OrderStateConverter) applied via @Convert. The enum and the converter are given as additional files of role JavaEntity in package Shop.",
    "FindShippedOrders compares the state to a bound parameter (set inside the method to OrderState.Shipped) rather than an enum literal, so the converter is reliably applied; the method itself still takes only the EntityManager.",
    "EF Core translates the optional navigations o.Buyer!.Name and c.Profile!.Nickname in a projection to LEFT JOINs (null when the related row is missing); the JPQL therefore uses explicit 'left join' instead of implicit path joins, which would be inner joins.",
    "The Order entity keeps its default entity name 'Order'; Hibernate 7 HQL accepts it as an entity name despite ORDER being a keyword.",
    "CustomerProfile shares its primary key with Customer: the @Id customerId is mapped together with a @MapsId @OneToOne to Customer on column CustomerId; Customer.profile is the inverse side (mappedBy = \"customer\").",
    "Order.buyer is an optional @ManyToOne on the nullable column BuyerCustomerId, matching the EF shadow foreign key named BuyerCustomerId.",
    "Total is mapped as java.math.BigDecimal with precision 10, scale 2.",
    "The source queries have no ORDER BY, so row order is not specified; the translations add none.",
    "Projection queries return jakarta.persistence.Query built with em.createQuery(jpql); each row is an Object[] in the order of the source projection members."
  ]
}
```