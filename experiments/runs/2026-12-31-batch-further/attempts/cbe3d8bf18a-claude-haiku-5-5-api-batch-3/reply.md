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
import jakarta.persistence.MapsId;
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

    @MapsId
    @OneToOne(optional = false)
    @JoinColumn(name = "CustomerId", nullable = false)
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

import java.math.BigDecimal;

import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "Orders", schema = "{{schema}}")
public class Order {

    @Id
    @Column(name = "OrderId", nullable = false)
    private int orderId;

    @ManyToOne
    @JoinColumn(name = "BuyerCustomerId")
    private Customer buyer;

    @Convert(converter = OrderStateConverter.class)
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

FILE: OrderStateConverter.java | JavaEntity
```java
package Shop;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Converter;

@Converter(autoApply = false)
public class OrderStateConverter implements AttributeConverter<OrderState, Integer> {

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
        throw new IllegalArgumentException("Unknown OrderState value: " + dbData);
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
        String jpql = "select o.orderId, o.total from Order o where o.state = :shipped";
        Query query = em.createQuery(jpql);
        query.setParameter("shipped", OrderState.Shipped);
        return query;
    }
}
```

FILE: FindShippedOrders.jpql | JpqlQuery
```jpql
select o.orderId, o.total from Order o where o.state = :shipped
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
        String jpql = "select c.customerId, p.nickname from Customer c left join c.profile p";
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
  "model": "Claude (Anthropic); the exact model version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every query is a projection and returns Query (raw) with rows as Object[]; the parameter of FindShippedOrders is set inside the method, since the method takes only EntityManager.",
    "OrderState keeps the EF values 1, 2, 3 through an AttributeConverter (OrderStateConverter, Integer column); a plain @Enumerated ordinal would store 0, 1, 2 and would not match the table.",
    "Total is mapped as BigDecimal with precision 10 and scale 2, matching DECIMAL(10,2).",
    "Customer.Profile is the inverse one-to-one side (mappedBy 'customer'); CustomerProfile.CustomerId is both its id and the @MapsId join column to Customers.CustomerId.",
    "Order.Buyer is a nullable many-to-one through BuyerCustomerId; FindBuyerNames and FindNicknames use left joins so that rows without a buyer or profile are kept with null values, as the EF navigation access with the null-forgiving operator produces.",
    "The entity name Order is used as written in JPQL; if the HQL parser rejects it, the entity name would need an explicit alias such as @Entity(name = \"Orders\"), which is not applied here.",
    "The enum constants keep the names Open, Shipped and Closed; the JPQL and the parameter refer to them through OrderState.Shipped.",
    "Column State is not quoted; it is not a reserved word in SQL Server, and auto-quoting is off.",
    "The query methods return the query without executing it and without setting a result type, because every query is a projection.",
    "The schema {{schema}} is written in every @Table annotation as instructed."
  ]
}
```