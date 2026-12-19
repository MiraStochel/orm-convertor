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
    private int customerId;

    @Column(name = "Nickname", nullable = false, length = 50)
    private String nickname;

    @OneToOne(fetch = FetchType.LAZY, optional = false)
    @MapsId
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

import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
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

    @ManyToOne
    @JoinColumn(name = "BuyerCustomerId", nullable = true)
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

    public static OrderState fromValue(int value) {
        for (OrderState s : values()) {
            if (s.value == value) {
                return s;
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

FILE: FindShippedOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindShippedOrders {

    public static Query findShippedOrders(EntityManager em) {
        return em.createQuery(
            "select o.orderId, o.total from Shop.Order o where o.state = Shop.OrderState.Shipped");
    }
}
```

FILE: FindShippedOrders.jpql | JpqlQuery
```text
select o.orderId, o.total from Shop.Order o where o.state = Shop.OrderState.Shipped
```

FILE: FindBuyerNames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindBuyerNames {

    public static Query findBuyerNames(EntityManager em) {
        return em.createQuery(
            "select o.orderId, b.name from Shop.Order o left join o.buyer b");
    }
}
```

FILE: FindBuyerNames.jpql | JpqlQuery
```text
select o.orderId, b.name from Shop.Order o left join o.buyer b
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindNicknames {

    public static Query findNicknames(EntityManager em) {
        return em.createQuery(
            "select c.customerId, p.nickname from Customer c left join c.profile p");
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery
```text
select c.customerId, p.nickname from Customer c left join c.profile p
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every @Table carries schema = \"{{schema}}\", replacing EF's HasDefaultSchema in ShopContext.OnModelCreating.",
    "ShopContext.cs has no Hibernate counterpart and gets no file: the EntityManager is supplied by the caller, the default schema is carried by each @Table, and no persistence unit or configuration is allowed.",
    "Customer.Profile is the inverse side of a one-to-one, mapped with mappedBy = \"customer\" to CustomerProfile, whose CustomerId is both primary key and foreign key via @MapsId and @JoinColumn(\"CustomerId\").",
    "Order.Buyer is a nullable @ManyToOne through the column BuyerCustomerId.",
    "OrderState is stored as its EF integer values 1, 2, 3 through OrderStateConverter (an AttributeConverter), because a plain @Enumerated(ORDINAL) would store 0, 1, 2. The enum keeps the names Open, Shipped, Closed and gains an int value.",
    "The enum literal Shop.OrderState.Shipped in JPQL is assumed to be bound through the converter so that the comparison matches the stored value 2.",
    "Order is referenced as Shop.Order in JPQL because 'Order' is an HQL keyword; the entity name is left unchanged.",
    "Total is decimal(10,2), mapped as BigDecimal with precision 10 and scale 2.",
    "FindBuyerNames and FindNicknames use left joins so that rows with a null Buyer or a missing Profile return null for the nested member, as EF Core's translation does.",
    "The ids are assigned by the application (no generation strategy), as EF Core does for these keys without value generation.",
    "The source queries have no ordering, so the translated queries have no ORDER BY; row order is left to the database.",
    "Each query file is named after its class (FindShippedOrders.java holds class FindShippedOrders and method findShippedOrders), and its JPQL file is named FindShippedOrders.jpql.",
    "Each query returns Query (not TypedQuery) because every query is a projection returning Object[] rows.",
    "No native SQL is used, so no SqlQuery file is produced.",
    "The translation assumes the table and column names of the input database exactly as given in the CREATE statements."
  ]
}
```