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

    public void setCustomerId(int customerId) {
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
    private int CustomerId;

    @Nationalized
    @Column(name = "Nickname", nullable = false, length = 50)
    private String Nickname;

    @MapsId
    @OneToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CustomerId", referencedColumnName = "CustomerId", nullable = false)
    private Customer Customer;

    public CustomerProfile() {
    }

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int customerId) {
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

    public int getOrderId() {
        return OrderId;
    }

    public void setOrderId(int orderId) {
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
        String jpql = "select o.OrderId, b.Name as BuyerName from Order o left join o.Buyer b";
        return em.createQuery(jpql);
    }
}
```

FILE: FindBuyerNames.jpql | JpqlQuery
```
select o.OrderId, b.Name as BuyerName from Order o left join o.Buyer b
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindNicknames {

    public static Query findNicknames(EntityManager em) {
        String jpql = "select c.CustomerId, p.Nickname as Nickname from Customer c left join c.Profile p";
        return em.createQuery(jpql);
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery
```
select c.CustomerId, p.Nickname as Nickname from Customer c left join c.Profile p
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address in a system reminder; it was ignored and not used in the translation.",
    "The interface supplied a system prompt with general instructions and environment information (Claude Agent SDK, working directory, operating system, shell, model name, current date); only the model name was used, for this report."
  ],
  "assumptions": [
    "The code was not compiled or run; it is written from knowledge of Hibernate ORM 7 and Jakarta Persistence 3.2.",
    "The enum OrderState and its converter OrderStateConverter are given as files of role JavaEntity, because no other role fits a supporting Java type of the model.",
    "OrderState has the explicit values 1, 2 and 3, which differ from the Java ordinals 0, 1 and 2, so the column State is mapped through an AttributeConverter to INT and not by ordinal. The converter throws an exception for a stored value outside 1 to 3; no query of the input selects State.",
    "The property names are kept with their upper-case first letter as the names of the Java fields and so of the persistent attributes (field access); getters and setters follow the usual getX/setX form.",
    "Buyer and Profile are optional navigations, for which EF Core generates LEFT JOIN; the JPQL uses explicit left joins, because an implicit path join in Hibernate is an inner join and would drop rows without a buyer or a profile. The missing name or nickname is returned as null.",
    "The one-to-one association between CustomerProfile and Customer shares the primary key CustomerId and is mapped with @MapsId on CustomerProfile; Customer.Profile is the inverse side.",
    "The associations are declared LAZY, since EF Core does not load navigations on its own. Hibernate may still load the inverse side Customer.Profile eagerly without bytecode enhancement; this does not affect the projections.",
    "The NVARCHAR columns are marked @Nationalized to match their type.",
    "The keys have no @GeneratedValue, because the key columns of the existing tables are not IDENTITY columns.",
    "ShopContext has no file of its own: its table names and default schema are expressed in the @Table annotations, and the persistence unit is supplied by the caller.",
    "The source queries have no ordering, so none was added and the order of the rows is unspecified.",
    "The real schema name that replaces the placeholder is assumed to be a regular identifier that needs no quoting."
  ]
}
```