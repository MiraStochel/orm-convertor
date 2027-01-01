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
    private Integer CustomerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @OneToOne(mappedBy = "Customer")
    private CustomerProfile Profile;

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer value) {
        CustomerId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }

    public CustomerProfile getProfile() {
        return Profile;
    }

    public void setProfile(CustomerProfile value) {
        Profile = value;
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
    private Integer CustomerId;

    @MapsId
    @OneToOne(optional = false)
    @JoinColumn(name = "CustomerId")
    private Customer Customer;

    @Column(name = "Nickname", nullable = false, length = 50)
    private String Nickname;

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer value) {
        CustomerId = value;
    }

    public Customer getCustomer() {
        return Customer;
    }

    public void setCustomer(Customer value) {
        Customer = value;
    }

    public String getNickname() {
        return Nickname;
    }

    public void setNickname(String value) {
        Nickname = value;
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
    private Integer OrderId;

    @ManyToOne
    @JoinColumn(name = "BuyerCustomerId")
    private Customer Buyer;

    @Column(name = "State", nullable = false)
    @Convert(converter = OrderStateConverter.class)
    private OrderState State;

    @Column(name = "Total", nullable = false, precision = 10, scale = 2)
    private BigDecimal Total;

    public Integer getOrderId() {
        return OrderId;
    }

    public void setOrderId(Integer value) {
        OrderId = value;
    }

    public Customer getBuyer() {
        return Buyer;
    }

    public void setBuyer(Customer value) {
        Buyer = value;
    }

    public OrderState getState() {
        return State;
    }

    public void setState(OrderState value) {
        State = value;
    }

    public BigDecimal getTotal() {
        return Total;
    }

    public void setTotal(BigDecimal value) {
        Total = value;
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

FILE: FindShippedOrdersQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindShippedOrdersQuery {

    public static Query findShippedOrders(EntityManager em) {
        return em.createQuery(
                "select o.OrderId, o.Total from Order o where o.State = :state")
                .setParameter("state", OrderState.Shipped);
    }
}
```

FILE: FindShippedOrders.jpql | JpqlQuery
```jpql
select o.OrderId, o.Total from Order o where o.State = :state
```

FILE: FindBuyerNamesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindBuyerNamesQuery {

    public static Query findBuyerNames(EntityManager em) {
        return em.createQuery(
                "select o.OrderId, b.Name from Order o left join o.Buyer b");
    }
}
```

FILE: FindBuyerNames.jpql | JpqlQuery
```jpql
select o.OrderId, b.Name from Order o left join o.Buyer b
```

FILE: FindNicknamesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindNicknamesQuery {

    public static Query findNicknames(EntityManager em) {
        return em.createQuery(
                "select c.CustomerId, p.Nickname from Customer c left join c.Profile p");
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery
```jpql
select c.CustomerId, p.Nickname from Customer c left join c.Profile p
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The OrderState enum is stored as int with the values 1, 2, 3 (EF Core's default for enums), not as ordinal 0, 1, 2. It is mapped with the AttributeConverter OrderStateConverter (role JavaEntity, as the enum and converter files are not entity classes but no other role fits).",
    "The filter o.State = OrderState.Shipped is written as a named parameter :state bound to OrderState.Shipped inside the query method, so the converter applies to the bound value.",
    "The entity name Order is used unquoted in JPQL, on the assumption that the Hibernate 6/7 HQL parser accepts it as an entity name.",
    "The primary keys Customers.CustomerId, Orders.OrderId and Profiles.CustomerId are not IDENTITY columns in the given tables, so no @GeneratedValue is declared.",
    "CustomerProfile uses @Id together with @MapsId on the Customer association, both on column CustomerId, which is the shared-primary-key pattern matching the EF Core [Key] and [ForeignKey] configuration.",
    "Customer.Profile is the inverse side of the one-to-one (mappedBy = Customer); Order.Buyer is a ManyToOne on BuyerCustomerId, which is nullable, so a left join is used in the projection as EF Core does for the optional navigation.",
    "Each query returns a projection, so each method returns Query and uses positional Object[] rows in the order of the source projection members: OrderId, Total; OrderId, BuyerName; CustomerId, Nickname.",
    "The query class names take the input's Query suffix (FindShippedOrdersQuery.java etc.), and the JPQL files are named after the method with an upper-case first letter (FindShippedOrders.jpql etc.).",
    "No ORDER BY is added, as the source queries have none; row order is therefore not guaranteed and the comparison is assumed to be order-insensitive.",
    "The String columns are mapped with the nullable and length attributes matching the input (NVARCHAR(100), NVARCHAR(50)); Total is mapped as BigDecimal with precision 10 and scale 2 to match DECIMAL(10,2).",
    "The fetch type of the one-to-one and many-to-one associations is left at the JPA default, which does not change the rows returned by the explicit joins.",
    "Column names STATE, NAME and TOTAL are not reserved words in SQL Server, so they are not quoted, and the schema placeholder {{schema}} is written on every table."
  ]
}
```