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
    private Integer customerId;

    @Column(name = "Nickname", length = 50, nullable = false)
    private String nickname;

    @MapsId
    @OneToOne(optional = false)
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
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.math.BigDecimal;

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

    @Convert(converter = OrderStateConverter.class)
    @Column(name = "State", nullable = false)
    private OrderState state;

    @Column(name = "Total", precision = 10, scale = 2, nullable = false)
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
    Open,
    Shipped,
    Closed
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
        if (attribute == null) {
            return null;
        }
        return switch (attribute) {
            case Open -> 1;
            case Shipped -> 2;
            case Closed -> 3;
        };
    }

    @Override
    public OrderState convertToEntityAttribute(Integer dbData) {
        if (dbData == null) {
            return null;
        }
        return switch (dbData) {
            case 1 -> OrderState.Open;
            case 2 -> OrderState.Shipped;
            case 3 -> OrderState.Closed;
            default -> throw new IllegalArgumentException("Unknown OrderState code: " + dbData);
        };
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
        Query q = em.createQuery(jpql);
        q.setParameter("shipped", OrderState.Shipped);
        return q;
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
  "model": "Claude (Anthropic large language model, version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names follow EF Core convention from the DbSet property names: Customers, Profiles, Orders, all in {{schema}}.",
    "The foreign key column of Order.Buyer is BuyerCustomerId (EF Core convention: navigation name plus principal key name), nullable int.",
    "Customer.CustomerId, CustomerProfile.CustomerId and Order.OrderId are identity-generated int keys (EF Core default); generation does not affect the queries.",
    "CustomerProfile is the dependent side of a one-to-one relation: its primary key CustomerId is also the foreign key to Customers.CustomerId, mapped with @MapsId and a @OneToOne to Customer; Customer.Profile is the inverse side (mappedBy).",
    "OrderState is stored as int codes Open=1, Shipped=2, Closed=3 (EF Core default for enums). Hibernate's ordinal mapping would give 0, 1, 2, so OrderStateConverter maps the codes explicitly and is applied to Order.state with @Convert.",
    "OrderState.java and OrderStateConverter.java are listed with role JavaEntity because they belong to the persistence unit (the converter is marked @Converter).",
    "ShopContext.cs has no counterpart file in the output: its DbSets are replaced by the entity classes and the entity manager, and its HasDefaultSchema is expressed by schema = \"{{schema}}\" on every @Table.",
    "Name and Nickname are NOT NULL (non-nullable strings in the source); Order.State and Order.Total are NOT NULL; Total is decimal(10,2).",
    "The source projections dereference optional navigations (o.Buyer!.Name, c.Profile!.Nickname). EF Core produces LEFT JOINs there, so the translations use explicit left joins: rows without a buyer or profile are returned with null values.",
    "The source queries have no ORDER BY, so the translations have none; row order is not defined by either side.",
    "FindShippedOrders binds the enum constant through the converter as the parameter shipped, which is equivalent to EF Core's parameterized comparison with State = 2.",
    "Entity names are the class names (Customer, CustomerProfile, Order, OrderState is not an entity); the JPQL uses the unquoted entity name Order, which Hibernate 7 is assumed to accept as an identifier in the from clause.",
    "Query methods return Query (projections), are static, and take EntityManager em as the only parameter; the method names are the query names with a lower-case first letter.",
    "The JPQL files are named after the query class (FindShippedOrders.jpql, etc.), not after the lower-case method name.",
    "No native SQL is used, so no SqlQuery file is supplied.",
    "The CustomerProfile id is declared Integer while Customer and Order ids are int; both map to int columns."
  ]
}
```