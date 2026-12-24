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
    @Column(name = "CustomerId")
    private Integer CustomerId;

    @Nationalized
    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @OneToOne(mappedBy = "Customer", fetch = FetchType.LAZY)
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
    @Column(name = "CustomerId")
    private Integer CustomerId;

    @Nationalized
    @Column(name = "Nickname", nullable = false, length = 50)
    private String Nickname;

    @OneToOne(fetch = FetchType.LAZY, optional = false)
    @MapsId
    @JoinColumn(name = "CustomerId")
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
    @Column(name = "OrderId")
    private Integer OrderId;

    @ManyToOne(fetch = FetchType.LAZY)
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

FILE: FindShippedOrders.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindShippedOrders {

    public static Query findShippedOrders(EntityManager em) {
        return em.createQuery(
                "select o.OrderId as OrderId, o.Total as Total "
                + "from Order o "
                + "where o.State = Shop.OrderState.Shipped");
    }
}
```

FILE: FindShippedOrders.jpql | JpqlQuery
```jpql
select o.OrderId as OrderId, o.Total as Total
from Order o
where o.State = Shop.OrderState.Shipped
```

FILE: FindBuyerNames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindBuyerNames {

    public static Query findBuyerNames(EntityManager em) {
        return em.createQuery(
                "select o.OrderId as OrderId, b.Name as BuyerName "
                + "from Order o "
                + "left join o.Buyer b");
    }
}
```

FILE: FindBuyerNames.jpql | JpqlQuery
```jpql
select o.OrderId as OrderId, b.Name as BuyerName
from Order o
left join o.Buyer b
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindNicknames {

    public static Query findNicknames(EntityManager em) {
        return em.createQuery(
                "select c.CustomerId as CustomerId, p.Nickname as Nickname "
                + "from Customer c "
                + "left join c.Profile p");
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery
```jpql
select c.CustomerId as CustomerId, p.Nickname as Nickname
from Customer c
left join c.Profile p
```

REPORT:

```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface carrying the user's e-mail address; ignored and not used in the translation.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, model name); ignored except for naming the model in this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from the message and from prior knowledge of EF Core and Hibernate ORM only.",
    "The input query files are named X.query.cs, so each Java query file is named X.java with a public class X holding the static method x (e.g. FindShippedOrders.java, class FindShippedOrders, method findShippedOrders), and the JPQL file is X.jpql.",
    "EF Core conventions applied: CustomerProfile maps to the table Profiles (the DbSet name), Order to Orders, Customer to Customers; Order.Buyer uses the shadow foreign key column BuyerCustomerId; the enum OrderState is stored as its int value.",
    "The enum OrderState and its AttributeConverter OrderStateConverter are emitted with the role JavaEntity, because no other role fits; the converter maps Open=1, Shipped=2, Closed=3 and is applied explicitly with @Convert on Order.State, so it works whether or not the caller registers the @Converter class.",
    "The converter throws IllegalArgumentException for a State value outside 1..3; none of the three queries reads State into a result, so this does not affect them.",
    "The key columns have no IDENTITY in the given tables, so no @GeneratedValue is declared.",
    "CustomerProfile.CustomerId is both primary key and foreign key to Customers, mapped as @Id plus @OneToOne @MapsId; Customer.Profile is the inverse side (mappedBy = \"Customer\").",
    "The optional navigations o.Buyer!.Name and c.Profile!.Nickname translate in EF Core to LEFT JOINs, so the JPQL uses explicit left joins and yields NULL for orders without a buyer and customers without a profile.",
    "The source queries have no ORDER BY, so none is added; the order of rows is unspecified in both the source and the translation.",
    "Projection values are returned as Integer (INT), BigDecimal (DECIMAL(10,2)) and String (NVARCHAR), in the order of the members of the source projection.",
    "The filter State == OrderState.Shipped is written as the fully qualified enum literal Shop.OrderState.Shipped, which Hibernate renders through the converter as the integer 2.",
    "Field access is used (annotations on fields) with field names spelled as the C# properties, as in the worked example; string columns are marked @Nationalized to reflect NVARCHAR."
  ]
}
```