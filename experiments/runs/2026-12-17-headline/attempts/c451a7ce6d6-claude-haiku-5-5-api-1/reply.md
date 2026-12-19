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
    private Integer CustomerId;

    @Column(name = "Name", length = 100, nullable = false)
    private String Name;

    @OneToOne(mappedBy = "Customer")
    private CustomerProfile Profile;

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer customerId) {
        this.CustomerId = customerId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        this.Name = name;
    }

    public CustomerProfile getProfile() {
        return Profile;
    }

    public void setProfile(CustomerProfile profile) {
        this.Profile = profile;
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
    private Integer CustomerId;

    @Column(name = "Nickname", length = 50, nullable = false)
    private String Nickname;

    @MapsId
    @OneToOne(optional = false)
    @JoinColumn(name = "CustomerId", referencedColumnName = "CustomerId", nullable = false)
    private Customer Customer;

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer customerId) {
        this.CustomerId = customerId;
    }

    public String getNickname() {
        return Nickname;
    }

    public void setNickname(String nickname) {
        this.Nickname = nickname;
    }

    public Customer getCustomer() {
        return Customer;
    }

    public void setCustomer(Customer customer) {
        this.Customer = customer;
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
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity(name = "ShopOrder")
@Table(name = "Orders", schema = "{{schema}}")
public class Order {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "OrderId", nullable = false)
    private Integer OrderId;

    @ManyToOne
    @JoinColumn(name = "BuyerCustomerId", referencedColumnName = "CustomerId")
    private Customer Buyer;

    @Convert(converter = OrderStateConverter.class)
    @Column(name = "State", nullable = false)
    private OrderState State;

    @Column(name = "Total", nullable = false, precision = 10, scale = 2)
    private BigDecimal Total;

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer orderId) {
        this.OrderId = orderId;
    }

    public Customer getBuyer() {
        return Buyer;
    }

    public void setBuyer(Customer buyer) {
        this.Buyer = buyer;
    }

    public OrderState getState() {
        return State;
    }

    public void setState(OrderState state) {
        this.State = state;
    }

    public BigDecimal getTotal() {
        return Total;
    }

    public void setTotal(BigDecimal total) {
        this.Total = total;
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
    public Integer convertToDatabaseColumn(OrderState state) {
        if (state == null) {
            return null;
        }
        return switch (state) {
            case Open -> 1;
            case Shipped -> 2;
            case Closed -> 3;
        };
    }

    @Override
    public OrderState convertToEntityAttribute(Integer value) {
        if (value == null) {
            return null;
        }
        return switch (value) {
            case 1 -> OrderState.Open;
            case 2 -> OrderState.Shipped;
            case 3 -> OrderState.Closed;
            default -> throw new IllegalArgumentException("Unknown OrderState value: " + value);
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

    private static final String JPQL =
            "select o.OrderId, o.Total from ShopOrder o where o.State = :state";

    public static Query findShippedOrders(EntityManager em) {
        return em.createQuery(JPQL).setParameter("state", OrderState.Shipped);
    }
}
```

FILE: FindShippedOrders.jpql | JpqlQuery
```text
select o.OrderId, o.Total from ShopOrder o where o.State = :state
```

FILE: FindBuyerNames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindBuyerNames {

    private static final String JPQL =
            "select o.OrderId, b.Name from ShopOrder o left join o.Buyer b";

    public static Query findBuyerNames(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindBuyerNames.jpql | JpqlQuery
```text
select o.OrderId, b.Name from ShopOrder o left join o.Buyer b
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindNicknames {

    private static final String JPQL =
            "select c.CustomerId, p.Nickname from Customer c left join c.Profile p";

    public static Query findNicknames(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery
```text
select c.CustomerId, p.Nickname from Customer c left join c.Profile p
```

REPORT:
```json
{
  "model": "Claude, large language model by Anthropic (exact version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "No table names are given in the input, so the EF default names from the DbSet properties are used: Customers, Profiles, Orders, all in schema {{schema}}.",
    "Column names are the property names (CustomerId, Name, Nickname, OrderId, State, Total). Order.Buyer uses the EF convention foreign key BuyerCustomerId, nullable, referencing Customers.CustomerId.",
    "Customer and Order ids are assumed to be identity columns (GenerationType.IDENTITY); the queries are read-only, so this does not affect them.",
    "CustomerProfile.CustomerId is both primary key and foreign key to Customers, mapped as a shared-key one-to-one with @MapsId; Customer.Profile is the inverse side (mappedBy).",
    "OrderState is stored as int with the C# values 1, 2, 3 (EF default for enums with explicit values). Hibernate's default ORDINAL mapping would store 0, 1, 2, so an AttributeConverter (OrderStateConverter) maps Open=1, Shipped=2, Closed=3. The converter is placed in the JavaEntity role.",
    "The entity name of Order is set to ShopOrder because ORDER is a keyword of JPQL; the class name stays Order. The JPQL uses ShopOrder.",
    "Enum constants keep the C# spelling (Open, Shipped, Closed) and property names keep the C# PascalCase, as rule 5 asks.",
    "The EF projection with Buyer!.Name and Profile!.Nickname is translated to a LEFT JOIN, because EF yields null for orders without a buyer and customers without a profile and keeps those rows; an implicit join would drop them.",
    "Shipped filter: o.State = :state, with the parameter set inside the method to OrderState.Shipped, so the converter maps it to 2 as EF does.",
    "Projection queries return raw Query (per the form for projections): em.createQuery(jpql) with the parameter set via setParameter, not executed. Rows are Object[] in projection order.",
    "The JPQL text is embedded as a constant in each Java query file and also written to the .jpql file; the .jpql files are named after the query file (FindShippedOrders.jpql), not after the lower-case method name.",
    "No ORDER BY is added, because the source queries have no ordering; row order is not guaranteed in either version.",
    "ShopContext.cs has no direct Hibernate counterpart: the EntityManager replaces the context, and HasDefaultSchema is realised by the schema attribute on each @Table. No file is produced for it, and no persistence.xml or configuration is produced.",
    "The source queries are void methods that build a list; the translation returns the query instead, so the caller can run it and compare rows.",
    "No native SQL is used, so no SqlQuery file is produced.",
    "Java types: id fields are Integer, Name/Nickname are String, Total is BigDecimal with precision 10 and scale 2.",
    "Nothing was run, compiled or checked against a database; the Hibernate 7.4.5 behaviour is assumed from knowledge of the API (the converter on an enum field, derived identity via @MapsId, and left join on an inverse one-to-one)."
  ]
}
```