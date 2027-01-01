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

    @OneToOne(optional = false)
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

import java.math.BigDecimal;

import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity(name = "OrderEntity")
@Table(name = "Orders", schema = "{{schema}}")
public class Order {

    @Id
    @Column(name = "OrderId", nullable = false)
    private int orderId;

    @ManyToOne
    @JoinColumn(name = "BuyerCustomerId")
    private Customer buyer;

    @Column(name = "State", nullable = false)
    @Convert(converter = OrderStateConverter.class)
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

    private final int code;

    OrderState(int code) {
        this.code = code;
    }

    public int getCode() {
        return code;
    }

    public static OrderState fromCode(int code) {
        for (OrderState s : values()) {
            if (s.code == code) {
                return s;
            }
        }
        throw new IllegalArgumentException("Unknown OrderState code: " + code);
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
        return attribute == null ? null : attribute.getCode();
    }

    @Override
    public OrderState convertToEntityAttribute(Integer dbData) {
        return dbData == null ? null : OrderState.fromCode(dbData);
    }
}
```

FILE: ShopContext.java | JavaEntity
```java
package Shop;

public final class ShopContext {

    public static final String DEFAULT_SCHEMA = "{{schema}}";

    private ShopContext() {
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
        String jpql = "select o.orderId, o.total from OrderEntity o where o.state = :state";
        Query query = em.createQuery(jpql);
        query.setParameter("state", OrderState.Shipped);
        return query;
    }
}
```

FILE: FindShippedOrders.jpql | JpqlQuery
```text
select o.orderId, o.total from OrderEntity o where o.state = :state
```

FILE: FindBuyerNames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindBuyerNames {

    public static Query findBuyerNames(EntityManager em) {
        String jpql = "select o.orderId, b.name from OrderEntity o left join o.buyer b";
        return em.createQuery(jpql);
    }
}
```

FILE: FindBuyerNames.jpql | JpqlQuery
```text
select o.orderId, b.name from OrderEntity o left join o.buyer b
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
```text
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
    "The JPQL entity name of Order is OrderEntity, because ORDER is a keyword that could clash with the entity name in JPQL; the Java class name Order is kept.",
    "OrderState keeps its constant names Open, Shipped and Closed, with codes 1, 2 and 3 as in the C# enum. It is mapped to the INT column State through the AttributeConverter OrderStateConverter, because the default ordinal mapping would give 0, 1 and 2.",
    "The parameter :state of FindShippedOrders is bound to OrderState.Shipped and is converted to 2 by the converter, which gives the same rows as the EF constant comparison.",
    "Customer.Profile and Order.Buyer are optional, so the projections use explicit left joins. This reproduces EF's behaviour of returning every row with null for a missing profile or buyer.",
    "CustomerProfile shares its primary key with Customer through @OneToOne with @MapsId on the CustomerId column, which matches the foreign key Profiles.CustomerId to Customers.CustomerId.",
    "Every table annotation names the schema {{schema}} literally. The ShopContext translation is a small class holding DEFAULT_SCHEMA = \"{{schema}}\", since Hibernate has no DbContext equivalent and the schema is carried by each @Table.",
    "The Hibernate mapping of String properties uses the default varchar type, since hibernate.use_nationalized_character_data is off. Read values are the same as from NVARCHAR columns.",
    "Column lengths and the decimal precision 10 and scale 2 of Order.Total are mapped as in the input; BigDecimal is used for Total and int for the identifiers.",
    "The source queries have no ORDER BY, so the translated queries add none either; the row order is left to the database, as in the source.",
    "The JPQL text is kept both in the .jpql file and as a string constant inside each query class, because a Java file cannot load a sibling file at run time.",
    "The query classes are named after their query files without the .query part (FindShippedOrders.java), and the methods are named with a lower-case first letter, as the task requires.",
    "No native SQL is used, so no SqlQuery files are written."
  ]
}
```