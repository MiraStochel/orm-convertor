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
    @Column(name = "CustomerId")
    private int customerId;

    @Column(name = "Name", length = 100)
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
    @Column(name = "CustomerId")
    private int customerId;

    @Column(name = "Nickname", length = 50)
    private String nickname;

    @OneToOne(optional = false)
    @MapsId
    @JoinColumn(name = "CustomerId")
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
    @Column(name = "OrderId")
    private int orderId;

    @ManyToOne
    @JoinColumn(name = "BuyerCustomerId")
    private Customer buyer;

    @Column(name = "State")
    @Convert(converter = OrderStateConverter.class)
    private OrderState state;

    @Column(name = "Total", precision = 10, scale = 2)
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

@Converter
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
        for (OrderState state : OrderState.values()) {
            if (state.getValue() == dbData) {
                return state;
            }
        }
        return null;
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
        return em.createNativeQuery("SELECT o.OrderId, o.Total FROM {{schema}}.Orders AS o WHERE o.State = 2");
    }
}
```

FILE: FindShippedOrders.sql | SqlQuery
```sql
SELECT o.OrderId, o.Total FROM {{schema}}.Orders AS o WHERE o.State = 2
```

FILE: FindBuyerNames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindBuyerNames {

    public static Query findBuyerNames(EntityManager em) {
        return em.createNativeQuery("SELECT o.OrderId, c.Name FROM {{schema}}.Orders AS o LEFT JOIN {{schema}}.Customers AS c ON o.BuyerCustomerId = c.CustomerId");
    }
}
```

FILE: FindBuyerNames.sql | SqlQuery
```sql
SELECT o.OrderId, c.Name FROM {{schema}}.Orders AS o LEFT JOIN {{schema}}.Customers AS c ON o.BuyerCustomerId = c.CustomerId
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindNicknames {

    public static Query findNicknames(EntityManager em) {
        return em.createNativeQuery("SELECT c.CustomerId, p.Nickname FROM {{schema}}.Customers AS c LEFT JOIN {{schema}}.Profiles AS p ON c.CustomerId = p.CustomerId");
    }
}
```

FILE: FindNicknames.sql | SqlQuery
```sql
SELECT c.CustomerId, p.Nickname FROM {{schema}}.Customers AS c LEFT JOIN {{schema}}.Profiles AS p ON c.CustomerId = p.CustomerId
```

REPORT:

```json
{
  "model": "Claude Sonnet 4.5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The three queries are written as native SQL via em.createNativeQuery so the emitted T-SQL matches the EF Core queries exactly (same {{schema}} tables, same LEFT JOINs for the optional navigations, and State = 2 for OrderState.Shipped). This also sidesteps any JPQL entity-name/keyword pitfalls around the entity named 'Order'. A native query selecting multiple columns returns each row as an Object[], matching the required projection shape.",
    "OrderState is mapped through the AttributeConverter OrderStateConverter with explicit values 1/2/3, because EF Core persists the enum as its underlying int while Java enum ordinals are 0-based and would not line up with the INT column. The native projection queries do not exercise this converter; it only keeps the Order entity mapping faithful.",
    "Order.Buyer and Customer.Profile correspond to nullable foreign keys (optional relationships); EF Core emits LEFT JOIN for optional reference navigations, so the native queries use LEFT JOIN to keep rows whose navigation value is NULL (Name / Nickname come back NULL).",
    "CustomerProfile uses a shared primary key: CustomerId is both the primary key and the foreign key, mapped with @MapsId plus @JoinColumn(name = \"CustomerId\") on the @OneToOne to Customer; Customer.Profile is the inverse side via mappedBy = \"customer\".",
    "OrderState (enum) and OrderStateConverter (converter) are tagged with the JavaEntity role because no more specific role exists among JavaEntity/JavaQuery/JpqlQuery/SqlQuery; they are Jakarta Persistence mapping types compiled in package Shop alongside the entities and are picked up by the persistence unit (@Converter).",
    "The {{schema}} placeholder is kept verbatim in every @Table schema attribute and in every SQL statement so the caller can substitute the real schema before compilation.",
    "No transaction is started and no query is executed inside the query methods; each method only builds and returns the Query for the caller to run."
  ]
}
```