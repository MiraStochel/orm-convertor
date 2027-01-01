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

    @OneToOne(mappedBy = "Customer")
    private CustomerProfile Profile;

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
    @JoinColumn(name = "CustomerId", nullable = false)
    private Customer Customer;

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

@Entity
@Table(name = "Orders", schema = "{{schema}}")
public class Order {

    @Id
    @Column(name = "OrderId", nullable = false)
    private int OrderId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "BuyerCustomerId")
    private Customer Buyer;

    @Convert(converter = OrderStateConverter.class)
    @Column(name = "State", nullable = false)
    private OrderState State;

    @Column(name = "Total", nullable = false, precision = 10, scale = 2)
    private BigDecimal Total;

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
        String jpql = "select o.OrderId, o.Total from Order o where o.State = Shop.OrderState.Shipped";
        return em.createQuery(jpql);
    }
}
```

FILE: FindShippedOrders.jpql | JpqlQuery
```sql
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
```sql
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
```sql
select c.CustomerId, p.Nickname from Customer c left join c.Profile p
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction about how to state time estimates (my writing speed); it has no bearing on the translation and was not used"
  ],
  "assumptions": [
    "The persistent fields keep the exact spelling of the C# properties (OrderId, Name, Buyer, ...) and the entities use field access, so the attribute names in JPQL are the names of the input.",
    "OrderState is stored by its C# numeric values 1, 2 and 3. Java ordinals would start at 0, so an AttributeConverter (OrderStateConverter) maps the enum to the INT column. The enum and the converter are given the role JavaEntity, as no other role fits them.",
    "The converter throws an exception for a State value outside 1 to 3, where EF Core would keep the undefined number. No query of the input reads State into its result, so the rows are not affected.",
    "The optional navigations Buyer and Profile are read through explicit left joins, as EF Core does: orders without a buyer and customers without a profile stay in the result with null.",
    "The foreign key of Order.Buyer is the EF Core shadow property BuyerCustomerId; it is mapped only as the join column of the association.",
    "CustomerProfile shares its primary key with Customer, mapped with @MapsId on the column CustomerId.",
    "The ids carry no @GeneratedValue, because the key columns of the given tables are not IDENTITY columns.",
    "The NVARCHAR columns are marked with Hibernate's @Nationalized.",
    "ShopContext has no class of its own in the translation: its default schema is written into every @Table annotation, its DbSet names are the table names, and the EntityManager takes its place.",
    "The source queries have no ordering, so the translated queries have none either.",
    "The JPQL files carry the query name in the spelling of the query file (FindShippedOrders.jpql)."
  ]
}
```