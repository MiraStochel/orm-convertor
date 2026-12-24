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

@Entity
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
        return CustomerId;
    }

    public void setCustomerId(int CustomerId) {
        this.CustomerId = CustomerId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public CustomerProfile getProfile() {
        return Profile;
    }

    public void setProfile(CustomerProfile Profile) {
        this.Profile = Profile;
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
        return CustomerId;
    }

    public void setCustomerId(int CustomerId) {
        this.CustomerId = CustomerId;
    }

    public String getNickname() {
        return Nickname;
    }

    public void setNickname(String Nickname) {
        this.Nickname = Nickname;
    }

    public Customer getCustomer() {
        return Customer;
    }

    public void setCustomer(Customer Customer) {
        this.Customer = Customer;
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

@Entity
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
        return OrderId;
    }

    public void setOrderId(int OrderId) {
        this.OrderId = OrderId;
    }

    public Customer getBuyer() {
        return Buyer;
    }

    public void setBuyer(Customer Buyer) {
        this.Buyer = Buyer;
    }

    public OrderState getState() {
        return State;
    }

    public void setState(OrderState State) {
        this.State = State;
    }

    public BigDecimal getTotal() {
        return Total;
    }

    public void setTotal(BigDecimal Total) {
        this.Total = Total;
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
```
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
        return em.createQuery(jpql);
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
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder supplied by the interface containing the user's e-mail address: ignored, not used anywhere in the translation.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, model name): ignored except for the model name reported above."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from the message and from prior knowledge of EF Core and Hibernate ORM only.",
    "ShopContext.cs has no Hibernate counterpart file: its DbSet names (Customers, Profiles, Orders) became the @Table names and HasDefaultSchema(\"{{schema}}\") became schema = \"{{schema}}\" on every @Table.",
    "The schema placeholder is written unquoted in @Table; it is assumed that the real schema name is a regular T-SQL identifier that needs no quoting.",
    "The Java fields keep the PascalCase names of the C# properties (OrderId, Buyer, State, Total, CustomerId, Name, Profile, Nickname, Customer) with field access, so the JPQL paths use exactly these names; getters and setters follow the usual getX/setX form.",
    "The primary keys are mapped as assigned identifiers without @GeneratedValue, because the given DDL declares no IDENTITY, although EF Core's convention would treat int keys as identity columns; this does not affect the queries.",
    "OrderState is stored as its explicit numeric value (Open=1, Shipped=2, Closed=3) through the AttributeConverter OrderStateConverter, since Hibernate's ordinal mapping would give 0, 1, 2. A stored value outside 1..3 would raise an exception when an Order entity is loaded, whereas EF Core would cast it; none of the queries reads State into the result.",
    "OrderState.java and OrderStateConverter.java are given the role JavaEntity because no other role fits a supporting enum or converter; the converter is marked @Converter and is also referenced explicitly with @Convert on Order.State.",
    "The shadow foreign key of Order.Buyer is the nullable column BuyerCustomerId, as the DDL shows, mapped with @ManyToOne and @JoinColumn(name = \"BuyerCustomerId\").",
    "CustomerProfile shares its primary key with Customer (@OneToOne with @MapsId on the column CustomerId); Customer.Profile is the inverse side (mappedBy = \"Customer\").",
    "EF Core translates the optional navigations o.Buyer!.Name and c.Profile!.Nickname into LEFT JOINs, so every order and every customer is returned with NULL where there is no buyer or profile. The JPQL therefore uses explicit left joins, because an implicit path join in JPQL would be an inner join and drop those rows.",
    "No ORDER BY is added because the source queries have none; the row order is whatever SQL Server returns for the equivalent SQL.",
    "The projected values are returned as Integer (OrderId, CustomerId), BigDecimal with scale 2 (Total) and String (Name, Nickname), which is assumed to compare equal to the int, decimal and string values of the source.",
    "The string columns are marked @Nationalized because they are NVARCHAR in the database.",
    "The enum literal in FindShippedOrders is written fully qualified (Shop.OrderState.Shipped) and is rendered by Hibernate through the converter as the SQL literal 2."
  ]
}
```