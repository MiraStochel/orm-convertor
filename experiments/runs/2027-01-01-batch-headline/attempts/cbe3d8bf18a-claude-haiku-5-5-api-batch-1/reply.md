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
        for (OrderState state : values()) {
            if (state.code == code) {
                return state;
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
    @JoinColumn(name = "CustomerId", referencedColumnName = "CustomerId", nullable = false)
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

FILE: FindShippedOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindShippedOrders {

    private static final String JPQL =
        "select o.orderId, o.total from Order o where o.state = :state";

    public static Query findShippedOrders(EntityManager em) {
        Query query = em.createQuery(JPQL);
        query.setParameter("state", OrderState.Shipped);
        return query;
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

    private static final String JPQL =
        "select o.orderId, b.name from Order o left join o.buyer b";

    public static Query findBuyerNames(EntityManager em) {
        return em.createQuery(JPQL);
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

    private static final String JPQL =
        "select c.customerId, p.nickname from Customer c left join c.profile p";

    public static Query findNicknames(EntityManager em) {
        return em.createQuery(JPQL);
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
  "model": "Claude (Anthropic large language model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs has no Java file: the persistence unit is built in code from the entity classes, and no configuration class is allowed, so the DbContext's role (including HasDefaultSchema) is carried by the {{schema}} value on each @Table.",
    "Shop.cs is split into one file per public type: OrderState (enum), Customer, CustomerProfile and Order.",
    "OrderState is an enum with explicit codes 1, 2, 3 (Open, Shipped, Closed), stored as int as EF Core does by default. Hibernate's ORDINAL mapping would store 0, 1, 2, so OrderStateConverter (an AttributeConverter, autoApply off) maps the codes. Enum constants keep the input spelling (Open, Shipped, Closed).",
    "The JPA converter class OrderStateConverter is a JavaEntity file because the persistence unit is built from classes marked @Converter.",
    "Customer.Profile is the inverse side of a one-to-one (mappedBy = customer); CustomerProfile.Customer is the owning side with @MapsId, so CustomerId is both the primary key and the foreign key, as in EF Core.",
    "Order.Buyer is a nullable many-to-one to Customer through BuyerCustomerId; EF Core's Buyer!.Name projection becomes an explicit left join, so orders without a buyer yield null, as in EF Core.",
    "Customer.Profile!.Nickname becomes an explicit left join, so customers without a profile yield null, as in EF Core.",
    "The entity name Order is used unquoted in JPQL, relying on Hibernate's HQL grammar accepting the keyword ORDER as an identifier in 'from Order o'.",
    "The state filter uses a named parameter :state bound to OrderState.Shipped inside the query method, so the converter applies to the bound value. The query method still takes only EntityManager, as required.",
    "Query methods return jakarta.persistence.Query (projections, Object[] rows); the JPQL text is inlined as a constant in each Java class and also given as a .jpql file with the same name as the class (FindShippedOrders.jpql, etc.), not as findShippedOrders.jpql.",
    "Strings are mapped without @JdbcTypeCode(NVARCHAR); with hibernate.use_nationalized_character_data off they are mapped as varchar for DDL purposes only. No schema validation or generation runs, and no string parameters are bound, so the read rows are unaffected.",
    "Identifiers are assigned (no @GeneratedValue), matching the EF Core model, which has no generated keys.",
    "The queries have no ORDER BY, as in the source, so row order is not defined by either side; the caller must compare rows as a multiset or accept the order the database returns.",
    "Decimal Total maps to BigDecimal with precision 10 and scale 2, matching DECIMAL(10,2)."
  ]
}
```