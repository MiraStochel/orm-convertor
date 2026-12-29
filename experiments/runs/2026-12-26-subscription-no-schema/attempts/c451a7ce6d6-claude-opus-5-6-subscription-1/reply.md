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
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Customers", schema = "{{schema}}")
public class Customer {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "CustomerId", nullable = false)
    private Integer CustomerId;

    @Nationalized
    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @OneToOne(mappedBy = "Customer", fetch = FetchType.LAZY)
    private CustomerProfile Profile;

    public Customer() {
    }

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
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.MapsId;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import org.hibernate.annotations.Nationalized;

@Entity
@Table(name = "Profiles", schema = "{{schema}}")
public class CustomerProfile {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private Integer CustomerId;

    @Nationalized
    @Column(name = "Nickname", nullable = false, length = 50)
    private String Nickname;

    @MapsId
    @OneToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CustomerId", referencedColumnName = "CustomerId", nullable = false)
    private Customer Customer;

    public CustomerProfile() {
    }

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

import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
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
    private Integer OrderId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "BuyerCustomerId", referencedColumnName = "CustomerId")
    private Customer Buyer;

    @Convert(converter = OrderStateConverter.class)
    @Column(name = "State", nullable = false)
    private OrderState State;

    @Column(name = "Total", nullable = false, precision = 10, scale = 2)
    private BigDecimal Total;

    public Order() {
    }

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

FILE: FindShippedOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindShippedOrders {

    public static Query findShippedOrders(EntityManager em) {
        String jpql = "select o.OrderId, o.Total from Order o where o.State = Shop.OrderState.Shipped";
        return em.createQuery(jpql);
    }
}
```

FILE: FindShippedOrders.jpql | JpqlQuery
```jpql
select o.OrderId, o.Total from Order o where o.State = Shop.OrderState.Shipped
```

FILE: FindBuyerNames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindBuyerNames {

    public static Query findBuyerNames(EntityManager em) {
        String jpql = "select o.OrderId, b.Name from Order o left join o.Buyer b";
        return em.createQuery(jpql);
    }
}
```

FILE: FindBuyerNames.jpql | JpqlQuery
```jpql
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
        return em.createQuery(jpql);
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address as automatic context; it was ignored and not used in the translation.",
    "The interface supplied a system prompt with agent instructions and environment details (working directory, operating system, shell, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of EF Core and Hibernate ORM only.",
    "Table names follow the EF Core convention of the DbSet property names: Customers, Profiles (for CustomerProfile) and Orders, all in the schema {{schema}}.",
    "Order.Buyer has no declared foreign key property, so its column is the EF Core shadow foreign key BuyerCustomerId (navigation name plus principal key name), which is nullable because the navigation is optional.",
    "OrderState is stored as int with the values 1, 2 and 3, as EF Core does by default. Java ordinals start at 0, so an AttributeConverter (OrderStateConverter, an added class) maps the explicit values. The enum and the converter are given the role JavaEntity because no other role fits them.",
    "Customers.CustomerId and Orders.OrderId are identity columns by EF Core convention; Profiles.CustomerId is both primary key and foreign key and is not generated, so it is mapped with @MapsId.",
    "The string columns are nvarchar by EF Core convention and are marked @Nationalized.",
    "Rule 5 was read literally: the Java fields, and so the attribute names in JPQL, keep the PascalCase spelling of the C# properties. Getters and setters are named getX and setX, and field access is used because the annotations stand on the fields.",
    "The optional navigations Buyer and Profile are translated as explicit left joins, so orders without a buyer and customers without a profile are kept with a null value, as in EF Core.",
    "The source queries have no ordering, so none was added and the row order is unspecified.",
    "The .jpql files are named after the query with an upper-case first letter, like the query classes."
  ]
}
```