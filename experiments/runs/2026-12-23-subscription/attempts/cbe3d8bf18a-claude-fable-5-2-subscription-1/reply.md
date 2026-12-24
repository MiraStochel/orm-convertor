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
        return attribute == null ? null : Integer.valueOf(attribute.getValue());
    }

    @Override
    public OrderState convertToEntityAttribute(Integer dbData) {
        return dbData == null ? null : OrderState.fromValue(dbData.intValue());
    }
}
```

FILE: Customer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity(name = "Customer")
@Table(name = "Customers", schema = "{{schema}}")
public class Customer {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Nationalized
    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @OneToOne(mappedBy = "Customer", fetch = FetchType.LAZY)
    private CustomerProfile Profile;

    public Customer() {
    }

    public int getCustomerId() {
        return this.CustomerId;
    }

    public void setCustomerId(int customerId) {
        this.CustomerId = customerId;
    }

    public String getName() {
        return this.Name;
    }

    public void setName(String name) {
        this.Name = name;
    }

    public CustomerProfile getProfile() {
        return this.Profile;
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
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.MapsId;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity(name = "CustomerProfile")
@Table(name = "Profiles", schema = "{{schema}}")
public class CustomerProfile {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Nationalized
    @Column(name = "Nickname", nullable = false, length = 50)
    private String Nickname;

    @OneToOne(fetch = FetchType.LAZY, optional = false)
    @MapsId
    @JoinColumn(name = "CustomerId", nullable = false)
    private Customer Customer;

    public CustomerProfile() {
    }

    public int getCustomerId() {
        return this.CustomerId;
    }

    public void setCustomerId(int customerId) {
        this.CustomerId = customerId;
    }

    public String getNickname() {
        return this.Nickname;
    }

    public void setNickname(String nickname) {
        this.Nickname = nickname;
    }

    public Customer getCustomer() {
        return this.Customer;
    }

    public void setCustomer(Customer customer) {
        this.Customer = customer;
    }
}
```

FILE: Order.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity(name = "Order")
@Table(name = "Orders", schema = "{{schema}}")
public class Order {

    @Id
    @Column(name = "OrderId", nullable = false)
    private int OrderId;

    @ManyToOne(fetch = FetchType.LAZY, optional = true)
    @JoinColumn(name = "BuyerCustomerId", nullable = true)
    private Customer Buyer;

    @Convert(converter = OrderStateConverter.class)
    @Column(name = "State", nullable = false)
    private OrderState State;

    @Column(name = "Total", nullable = false, precision = 10, scale = 2)
    private BigDecimal Total;

    public Order() {
    }

    public int getOrderId() {
        return this.OrderId;
    }

    public void setOrderId(int orderId) {
        this.OrderId = orderId;
    }

    public Customer getBuyer() {
        return this.Buyer;
    }

    public void setBuyer(Customer buyer) {
        this.Buyer = buyer;
    }

    public OrderState getState() {
        return this.State;
    }

    public void setState(OrderState state) {
        this.State = state;
    }

    public BigDecimal getTotal() {
        return this.Total;
    }

    public void setTotal(BigDecimal total) {
        this.Total = total;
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
        String jpql = "select o.OrderId, o.Total from Order o where o.State = :state";
        Query query = em.createQuery(jpql);
        query.setParameter("state", OrderState.Shipped);
        return query;
    }
}
```

FILE: FindShippedOrders.jpql | JpqlQuery
```
select o.OrderId, o.Total from Order o where o.State = :state
```

FILE: FindBuyerNames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindBuyerNames {

    public static Query findBuyerNames(EntityManager em) {
        String jpql = "select o.OrderId, b.Name from Order o left join o.Buyer b";
        Query query = em.createQuery(jpql);
        return query;
    }
}
```

FILE: FindBuyerNames.jpql | JpqlQuery
```
select o.OrderId, b.Name from Order o left join o.Buyer b
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindNicknames {

    public static Query findNicknames(EntityManager em) {
        String jpql = "select c.CustomerId, p.Nickname from Customer c left join c.Profile p";
        Query query = em.createQuery(jpql);
        return query;
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery
```
select c.CustomerId, p.Nickname from Customer c left join c.Profile p
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder with the user's account e-mail address; it was ignored and is not reproduced here.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, handling rules for downloaded files); it was ignored.",
    "The interface supplied the model identity (agent framework, model name and ID), used only to fill the 'model' field of this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my knowledge of EF Core 10 conventions and Hibernate ORM 7 behaviour.",
    "Table names follow the EF Core DbSet property names: Customer -> Customers, CustomerProfile -> Profiles, Order -> Orders, all in schema {{schema}}, matching the given DDL.",
    "Order.Buyer has no foreign-key property in the source, so EF Core uses the shadow column BuyerCustomerId (nullable); it is mapped as an optional @ManyToOne with @JoinColumn(name = \"BuyerCustomerId\").",
    "CustomerProfile.CustomerId is both primary key and foreign key to Customers (shared-key one-to-one); it is mapped with @Id plus @OneToOne @MapsId @JoinColumn(name = \"CustomerId\"), and Customer.Profile is the inverse side (mappedBy = \"Customer\").",
    "EF Core stores OrderState as its explicit integer values (Open = 1, Shipped = 2, Closed = 3), which differ from Java ordinals, so State is mapped through OrderStateConverter instead of @Enumerated. The converter throws on integers outside 1..3; no query projects State, so this cannot affect the results.",
    "FindShippedOrders compares State with a named parameter 'state' that the method itself binds to OrderState.Shipped (the SQL compares the column with the integer 2). The source has no parameter and the method signature takes only the EntityManager. I chose a bound parameter over a JPQL enum literal so that the query does not depend on Hibernate resolving the enum class by name at query-parse time. FindShippedOrders.jpql therefore contains ':state' and needs that binding if executed on its own.",
    "EF Core translates o.Buyer!.Name and c.Profile!.Nickname into LEFT JOINs (the null-forgiving operator has no effect on the SQL), so orders without a buyer and customers without a profile are returned with NULL in the second column. The JPQL uses explicit 'left join' to keep those rows; an implicit path such as o.Buyer.Name would produce an inner join and drop them.",
    "The source queries have no ORDER BY, so none was added; row order is unspecified on both sides and I assume the comparison does not depend on it.",
    "Each row is an Object[] in the order of the source projection: {Integer OrderId, BigDecimal Total}, {Integer OrderId, String BuyerName}, {Integer CustomerId, String Nickname}. I assume C# int/decimal/string are compared with Java Integer/BigDecimal (scale 2)/String by value.",
    "Property names keep their C# PascalCase spelling as Java field names, with annotations on the fields (field access), so JPQL uses o.OrderId, o.State, b.Name and so on; getters and setters use the usual getX/setX form.",
    "The entity named Order is used as 'Order' in JPQL; Hibernate's HQL grammar accepts this soft keyword as an entity name.",
    "NVARCHAR columns are mapped as String with Hibernate's @Nationalized, since hibernate.use_nationalized_character_data is off.",
    "OrderState (enum) and OrderStateConverter (@Converter) are support types delivered with role JavaEntity, as the form offers no other role for Java sources that are not queries.",
    "ShopContext.cs has no Java file of its own, because the caller builds the persistence unit and no configuration is to be delivered; its content (DbSet table names, default schema {{schema}}) is carried by the @Table annotations.",
    "Associations are declared LAZY; the queries are scalar projections, so fetch settings and the absence of bytecode enhancement do not affect the results."
  ]
}
```