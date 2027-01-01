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

    @Column(name = "Name", length = 100, nullable = false)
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
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "Profiles", schema = "{{schema}}")
public class CustomerProfile {

    @Id
    @Column(name = "CustomerId")
    private Integer CustomerId;

    @Column(name = "Nickname", length = 50, nullable = false)
    private String Nickname;

    @OneToOne(optional = false)
    @JoinColumn(name = "CustomerId", insertable = false, updatable = false)
    private Customer Customer;

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer value) {
        CustomerId = value;
    }

    public String getNickname() {
        return Nickname;
    }

    public void setNickname(String value) {
        Nickname = value;
    }

    public Customer getCustomer() {
        return Customer;
    }

    public void setCustomer(Customer value) {
        Customer = value;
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

    @Convert(converter = OrderStateConverter.class)
    @Column(name = "State", nullable = false)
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

    private final int code;

    OrderState(int code) {
        this.code = code;
    }

    public int getCode() {
        return code;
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
        if (dbData == null) {
            return null;
        }
        for (OrderState state : OrderState.values()) {
            if (state.getCode() == dbData) {
                return state;
            }
        }
        throw new IllegalArgumentException("Unknown OrderState code: " + dbData);
    }
}
```

FILE: FindShippedOrdersQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindShippedOrdersQuery {

    public static Query findShippedOrders(EntityManager em) {
        return em.createQuery(
                "select o.OrderId as OrderId, o.Total as Total from Order o where o.State = :state")
                .setParameter("state", OrderState.Shipped);
    }
}
```

FILE: FindShippedOrders.jpql | JpqlQuery
```jpql
select o.OrderId as OrderId, o.Total as Total from Order o where o.State = :state
```

FILE: FindBuyerNamesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindBuyerNamesQuery {

    public static Query findBuyerNames(EntityManager em) {
        return em.createQuery(
                "select o.OrderId as OrderId, b.Name as BuyerName from Order o left join o.Buyer b");
    }
}
```

FILE: FindBuyerNames.jpql | JpqlQuery
```jpql
select o.OrderId as OrderId, b.Name as BuyerName from Order o left join o.Buyer b
```

FILE: FindNicknamesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindNicknamesQuery {

    public static Query findNicknames(EntityManager em) {
        return em.createQuery(
                "select c.CustomerId as CustomerId, p.Nickname as Nickname from Customer c left join c.Profile p");
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery
```jpql
select c.CustomerId as CustomerId, p.Nickname as Nickname from Customer c left join c.Profile p
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The {{schema}} placeholder is written unchanged in every @Table annotation.",
    "The package is Shop, the namespace of the input. The query classes are named FindShippedOrdersQuery, FindBuyerNamesQuery and FindNicknamesQuery (the input file stem FindX.query with the suffix Query, as in the worked example); the JPQL files are named FindShippedOrders.jpql, FindBuyerNames.jpql and FindNicknames.jpql, following the example's convention without the Query suffix.",
    "The enum OrderState is kept as a Java enum with codes 1, 2 and 3. It is mapped through the converter OrderStateConverter, because @Enumerated(ORDINAL) would store 0 to 2 instead of 1 to 3.",
    "The filter on State in FindShippedOrders is bound as a parameter named state, set inside the method to OrderState.Shipped, so the converter is applied to the value. This avoids relying on how Hibernate type-checks an integer or enum literal against a converted attribute. The caller's signature still takes only the entity manager.",
    "EF Core translates o.Buyer!.Name and c.Profile!.Nickname in a projection as LEFT JOINs, because the navigations are optional. Hence FindBuyerNames returns every order, with a null BuyerName when BuyerCustomerId is null, and FindNicknames returns every customer, with a null Nickname when there is no profile. The translations use left join for both.",
    "Customer.Profile is the inverse side of a one-to-one (mappedBy = \"Customer\"). CustomerProfile.Customer is the owning side, and its join column CustomerId is also the basic @Id. The join is insertable=false and updatable=false, so the column is written only through the basic id and is not mapped twice for writes.",
    "No @GeneratedValue is used for OrderId, CustomerId or the composite-free keys, because the tables declare no IDENTITY columns.",
    "The entity name Order is used unchanged in JPQL (from Order o). The assumption is that Hibernate 7 accepts the keyword ORDER as an identifier in this position. No ORDER BY clause is used.",
    "Length and precision are taken from the input: Name is 100 characters, Nickname is 50 characters, and Total is precision 10, scale 2. The String fields are mapped without the nationalized flag, which is off by default; the queries compare no strings, and the driver sends string parameters as Unicode.",
    "Relationship fetch types, cascades and other settings are left at the Jakarta Persistence defaults. Projection rows are Object[] with Integer, BigDecimal, String or null values in the order of the select lists.",
    "The translation was not compiled or run against a database; the correctness of the mapping rests on the reasoning above."
  ]
}
```