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

@Entity(name = "Orders")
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
        for (OrderState state : OrderState.values()) {
            if (state.getValue() == dbData) {
                return state;
            }
        }
        throw new IllegalArgumentException("Unknown OrderState value: " + dbData);
    }
}
```

FILE: ShopContext.java | JavaEntity
```java
package Shop;

import jakarta.persistence.EntityManager;

public class ShopContext {

    private final EntityManager entityManager;

    public ShopContext(EntityManager entityManager) {
        this.entityManager = entityManager;
    }

    public EntityManager getEntityManager() {
        return entityManager;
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
        Query q = em.createQuery("SELECT o.orderId, o.total FROM Orders o WHERE o.state = :state");
        q.setParameter("state", OrderState.Shipped);
        return q;
    }
}
```

FILE: FindShippedOrders.jpql | JpqlQuery
```jpql
SELECT o.orderId, o.total FROM Orders o WHERE o.state = :state
```

FILE: FindBuyerNames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindBuyerNames {

    public static Query findBuyerNames(EntityManager em) {
        return em.createQuery("SELECT o.orderId, b.name FROM Orders o LEFT JOIN o.buyer b");
    }
}
```

FILE: FindBuyerNames.jpql | JpqlQuery
```jpql
SELECT o.orderId, b.name FROM Orders o LEFT JOIN o.buyer b
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindNicknames {

    public static Query findNicknames(EntityManager em) {
        return em.createQuery("SELECT c.customerId, p.nickname FROM Customer c LEFT JOIN c.profile p");
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery
```jpql
SELECT c.customerId, p.nickname FROM Customer c LEFT JOIN c.profile p
```

REPORT:

```json
{
  "model": "Claude, an Anthropic model (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity for class Order is named \"Orders\" (@Entity(name = \"Orders\")) so that JPQL does not depend on the reserved word ORDER; the Java class name Order is kept.",
    "OrderState is stored as int 1/2/3 as in EF Core's default enum mapping. Hibernate's ORDINAL mapping would yield 0/1/2, so the enum carries explicit values (Open=1, Shipped=2, Closed=3) and OrderStateConverter maps them to the State column. The enum constant names are kept as in the source.",
    "FindShippedOrders binds the enum value as parameter :state with setParameter inside the method, because the source query uses a constant and the method takes only EntityManager.",
    "Customer.Profile is the inverse side of a one-to-one (mappedBy on CustomerProfile.customer); CustomerProfile.CustomerId is both primary key and foreign key via @MapsId, matching the EF Core shared-key configuration.",
    "The optional navigations in the projections (o.Buyer!.Name and c.Profile!.Nickname) are translated to explicit LEFT JOINs, so rows without a buyer or profile yield null for the projected value, as EF Core's SQL does.",
    "Name is NVARCHAR(100) mapped to String with length 100; Nickname is NVARCHAR(50) mapped with length 50; Total is DECIMAL(10,2) mapped to BigDecimal with precision 10 and scale 2.",
    "ShopContext has no Hibernate counterpart to DbContext; it is translated as a plain class wrapping the EntityManager. The default schema is carried by the {{schema}} value on each @Table, so no configuration is needed.",
    "Each query returns Query and the rows are Object[] because the projections have several selected members without a constructor expression.",
    "The queries have no ORDER BY, as in the source, so row order is not defined by the translation.",
    "No native SQL is used, so no SqlQuery files are written.",
    "The package is Shop for all Java files, as the input namespace."
  ]
}
```